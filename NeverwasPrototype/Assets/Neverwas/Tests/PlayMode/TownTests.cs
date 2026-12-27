using System.Collections;
using System.Linq;
using System.Reflection;
using Neverwas.Simulation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Neverwas.Tests
{
    public sealed class TownTests
    {
        const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;
        AttemptController game;
        Day day;
        StoryUI story;
        Walker walker;
        District district;

        // Exercise the actual adapter without adding public test controls to the player.
        static T Field<T>(object receiver, string name) =>
            (T)receiver.GetType().GetField(name, Private).GetValue(receiver);
        static void Call(object receiver, string method, params object[] args) =>
            receiver.GetType().GetMethod(method, Private).Invoke(receiver, args);

        void Attach()
        {
            game = Object.FindFirstObjectByType<AttemptController>();
            Assert.That(game, Is.Not.Null);
            day = Field<Day>(game, "day");
            walker = Field<Walker>(game, "walker");
            district = Field<District>(game, "district");
            story = Field<StoryUI>(game, "story");
        }

        static FocusPoint[] Active(Target subject) =>
            Object.FindObjectsByType<FocusPoint>(FindObjectsSortMode.None)
                .Where(p => p.Id == subject).ToArray();

        [UnitySetUp]
        public IEnumerator StartDay()
        {
            yield return SceneManager.LoadSceneAsync("Prototype");
            Attach();
            Call(game, "Begin");
            Physics.SyncTransforms();
        }

        void Approach(Target subject)
        {
            Assert.AreEqual(subject, walker.Focus(), "Position the camera in range before opening");
            typeof(AttemptController).GetField("speaking", Private).SetValue(game, subject);
            story.Interact(subject, day);
            Assert.IsTrue(story.Open);
        }

        [UnityTest]
        public IEnumerator T07_HeldMovementAndReleaseUseBoundActions()
        {
            var settings = InputSystem.settings;
            var background = settings.backgroundBehavior;
            var editorInput = settings.editorInputBehaviorInPlayMode;
            var updateMode = settings.updateMode;
            Keyboard keyboard = null;
            try
            {
                // Step the actual input adapter at a fixed interval in the headless editor.
                game.enabled = false;
                settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                settings.editorInputBehaviorInPlayMode =
                    InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
                keyboard = InputSystem.AddDevice<Keyboard>();
                var start = walker.Position;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.S));
                InputSystem.Update();
                Assert.IsTrue(keyboard.sKey.isPressed, "The test keyboard must reach the player");
                for (int i = 0; i < 10; i++) walker.Step(.05f, 1);
                var walking = walker.Position;
                Assert.AreEqual(1.6f, start.z - walking.z, .05f);
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.S, Key.LeftShift));
                InputSystem.Update();
                for (int i = 0; i < 10; i++) walker.Step(.05f, 1);
                var running = walker.Position;
                Assert.AreEqual(2.8f, walking.z - running.z, .05f);
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                InputSystem.Update();
                walker.Step(.05f, 1);
                Assert.AreEqual(running.z, walker.Position.z, .001f);
            }
            finally
            {
                if (keyboard != null) InputSystem.RemoveDevice(keyboard);
                settings.updateMode = updateMode;
                settings.editorInputBehaviorInPlayMode = editorInput;
                settings.backgroundBehavior = background;
                game.enabled = true;
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator T07_TapsRepeatsAndNestedPause()
        {
            yield return null;
            void Key(KeyCode key, EventType type) =>
                Call(game, "Command", new Event { type = type, keyCode = key });
            void Tap(KeyCode key)
            {
                Key(key, EventType.KeyDown);
                Key(key, EventType.KeyUp);
            }

            Key(KeyCode.T, EventType.KeyDown);
            Key(KeyCode.LeftShift, EventType.KeyUp);
            Key(KeyCode.T, EventType.KeyDown);
            Assert.AreEqual(30, day.Seconds, "A held key only waits once");
            Key(KeyCode.T, EventType.KeyUp);
            Tap(KeyCode.T);
            Assert.AreEqual(60, day.Seconds);
            yield return null;
            Approach(Target.Nell);
            Call(story, "Choose", 1, day);
            Tap(KeyCode.P);
            Assert.AreEqual("Pause", Field<object>(game, "page").ToString());
            yield return null;
            Key(KeyCode.Return, EventType.KeyDown);
            Assert.AreEqual("Explore", Field<object>(game, "page").ToString());
            yield return null;
            var repeat = new Event { type = EventType.KeyDown, keyCode = KeyCode.Return };
            Assert.IsTrue((bool)game.GetType().GetMethod("Command", Private)
                .Invoke(game, new object[] { repeat }), "Resume cannot confirm a preview");
            Key(KeyCode.Return, EventType.KeyUp);
            Tap(KeyCode.Escape);
            Assert.IsTrue(story.Open);
            Tap(KeyCode.Escape);
            Assert.IsFalse(story.Open);
            Assert.IsFalse(day.Warned);
            Assert.AreEqual(60, day.Seconds);
        }

        [UnityTest]
        public IEnumerator T07_LongReadFocusLossCancelAndOneCommit()
        {
            Approach(Target.Nell);
            Call(story, "Choose", 1, day);
            Call(game, "OnApplicationFocus", false);
            Assert.AreEqual("Pause", Field<object>(game, "page").ToString());
            Call(game, "OnApplicationFocus", true);
            Call(game, "Switch", System.Enum.Parse(Field<object>(game, "page").GetType(), "Explore"));
            Assert.IsTrue(story.Open);
            yield return new WaitForSecondsRealtime(1.15f);
            Assert.AreEqual(0, day.Seconds);
            story.Back();
            story.Back();
            Assert.IsFalse(story.Open);
            Assert.IsFalse(day.Warned);
            Approach(Target.Nell);
            Call(story, "Choose", 1, day);
            Call(story, "Choose", 0, day);
            Assert.IsTrue(day.Warned);
            Assert.AreEqual(10, day.Seconds);
            Call(story, "Choose", 0, day);
            Assert.AreEqual(10, day.Seconds);
            Assert.IsFalse(story.Open);
        }

        [UnityTest]
        public IEnumerator T08_ConversationCrossingMoveClearsOldTargetAndMeetingCanBeMissed()
        {
            day.Advance(95);
            Call(game, "RefreshWorld");
            walker.Place(new Vector3(51, 0, 38), 0);
            Physics.SyncTransforms();
            Approach(Target.Will);
            Call(story, "Choose", 1, day);
            Call(story, "Choose", 0, day);
            Assert.AreEqual(105, day.Seconds);
            Assert.IsTrue(day.Requested);
            Assert.AreNotEqual(Target.Will, walker.Focus());
            Assert.AreEqual(Target.None, Field<Target>(game, "focus"));
            day.Advance(15);
            Call(game, "RefreshWorld");
            Assert.That(Active(Target.Will).Single().transform.position.x, Is.LessThan(0));
            day.Advance(120);
            Call(game, "RefreshWorld");
            Assert.That(Active(Target.Will).Single().transform.position.x, Is.GreaterThan(45));
            Assert.That(Active(Target.Joan).Single().transform.position.x, Is.GreaterThan(45));
            StringAssert.Contains("rail", district.Cue(day, new Vector3(-12,0,38)));
            Assert.AreEqual(1, Active(Target.Tie).Length);
            day.Commit(Intent.Take);
            Call(game, "RefreshWorld");
            Assert.AreEqual(0, Active(Target.Tie).Length);
            yield return null;
        }

        [UnityTest]
        public IEnumerator T09_ReloadDiscardsDialogueAndProofFromPreviousDay()
        {
            var oldDay = day;
            day.Commit(Intent.Take);
            day.Commit(Intent.Request);
            day.Advance(270);
            Call(game, "RefreshWorld");
            story.Interact(Target.Shirts, day);
            Call(game, "OnApplicationFocus", false);
            Call(game, "Retry");
            yield return null;
            yield return null;
            Attach();
            Assert.AreNotSame(oldDay, day);
            Assert.AreEqual(0, day.Seconds);
            Assert.IsFalse(story.Open || day.HasTie || day.Requested || day.Ended);
            Assert.AreEqual(1, Active(Target.Tie).Length);
            Assert.AreEqual(1, Active(Target.Nell).Length);
            Assert.AreEqual(1, Object.FindObjectsByType<CharacterController>(FindObjectsSortMode.None).Length);
            Assert.That(Vector3.Distance(walker.Position, district.Start), Is.LessThan(.2f));
            Assert.That(RenderSettings.fogDensity, Is.LessThan(.01f));
        }

        [UnityTest]
        public IEnumerator T09_OpeningFrameDoesNotChargeLoadTime()
        {
            // The first unscaled delta after loading includes the previous scene.
            Call(game, "Begin");
            Call(game, "Elapse", 2.75f);
            Assert.AreEqual(0, day.Seconds);
            Assert.AreEqual(0d, Field<double>(game,"fraction"));
            Call(game, "Elapse", 2.75f);
            Assert.AreEqual(2, day.Seconds);
            Assert.AreEqual(.75d, Field<double>(game,"fraction"));
            yield return null;
        }

        [UnityTest]
        public IEnumerator T09_TravelRefusalReadingAndEveryAftermathRestoreTheSameMorning()
        {
            string cue = district.Cue(day, walker.Position);
            var start = walker.Position;
            var light = RenderSettings.fogColor;
            var cursor = Cursor.lockState;
            var visible = Cursor.visible;
            var cast = new[] {Target.Nell, Target.Will, Target.Joan};
            var positions = cast.Select(t => Active(t).Single().transform.position).ToArray();
            var sound = Field<AudioSource>(game, "ambience");
            var volume = sound.volume;
            var mute = sound.mute;
            for (int scenario = -3; scenario <= 3; scenario++)
            {
                yield return null;
                if (scenario < 0)
                {
                    if (scenario == -3)
                    {
                        walker.Move(Vector2.down, false, .1f);
                        Assert.Greater(Vector3.Distance(walker.Position, start), .25f);
                    }
                    else
                    {
                        Approach(Target.Nell);
                        Call(story, "Choose", 1, day);
                        if (scenario == -2)
                        {
                            Call(story, "Choose", 0, day);
                            Assert.IsTrue(day.Warned && !day.A);
                        }
                    }
                    Call(game, "Command", new Event {type = EventType.KeyDown, keyCode = KeyCode.P});
                    yield return null;
                    Call(game, "Choose", 2, 1);
                    Assert.AreEqual("Restart", Field<object>(game, "page").ToString());
                }
                else
                {
                    if ((scenario & 1) != 0) { day.Commit(Intent.Warn); day.Commit(Intent.Bind); }
                    if ((scenario & 2) != 0)
                    {
                        day.Commit(Intent.Take);
                        day.Commit(Intent.Show);
                        day.Commit(Intent.Request);
                        day.Commit(Intent.Stage);
                    }
                    day.Advance(Day.DisasterAt);
                    Call(game, "RefreshWorld");
                    Assert.AreEqual(scenario != 0, day.CanAccept);
                    Assert.AreEqual((scenario & 1) != 0, day.A);
                    Assert.AreEqual((scenario & 2) != 0, day.B);
                    yield return new WaitForSecondsRealtime(2.6f);
                    Call(game, "Command", new Event {type = EventType.KeyDown, keyCode = KeyCode.R});
                    Assert.AreEqual("Decision", Field<object>(game, "page").ToString());
                }
                yield return null;
                var old = day;
                Call(game, "Choose", 1, 1);
                yield return null;
                yield return null;
                Attach();
                Assert.AreNotSame(old, day);
                Assert.AreEqual("Explore", Field<object>(game, "page").ToString());
                Assert.IsFalse(story.Open || day.CanAccept || day.Ended);
                Assert.AreEqual(1, day.Trace.Count);
                Assert.AreEqual(0, day.Seconds);
                Assert.AreEqual(cue, district.Cue(day, walker.Position));
                Assert.AreEqual(Target.Nell, walker.Focus());
                Assert.Less(Vector3.Distance(start, walker.Position), .1f);
                CollectionAssert.AreEqual(positions, cast.Select(t => Active(t).Single().transform.position));
                Assert.AreEqual(light, RenderSettings.fogColor);
                Assert.AreEqual(cursor, Cursor.lockState);
                Assert.AreEqual(visible, Cursor.visible);
                sound = Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Single();
                Assert.AreEqual("River wind", sound.clip.name);
                Assert.IsTrue(sound.loop);
                Assert.AreEqual(mute, sound.mute);
                Assert.AreEqual(volume, sound.volume);
            }
        }

        [UnityTest]
        public IEnumerator T13_VisibleDepartureCueMatchesWhoLeft()
        {
            foreach (bool bound in new[]{false, true})
            {
                var state = new Day();
                state.Commit(Intent.Warn);
                if (bound) state.Commit(Intent.Bind);
                state.Advance(Day.NellDeparture - state.Seconds);
                district.Sync(state);
                Assert.AreEqual(bound ? 0 : 1, Active(Target.Nell).Length);
                StringAssert.Contains(bound ? "footsteps" : "stays", district.Cue(state, district.Start));
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator T08_FirstHitBlocksAVisibleTargetAndRangeIsLimited()
        {
            var wall = new GameObject("Temporary obstruction");
            try
            {
                Assert.AreEqual(Target.Nell, walker.Focus());
                wall.transform.position = new Vector3(0, 1.5f, 0);
                wall.AddComponent<BoxCollider>();
                Physics.SyncTransforms();
                Assert.AreEqual(Target.None, walker.Focus());
                wall.SetActive(false);
                Physics.SyncTransforms();
                Assert.AreEqual(Target.Nell, walker.Focus());
                walker.Place(new Vector3(0,0,-4), 0);
                Assert.AreEqual(Target.None, walker.Focus());
            }
            finally { Object.Destroy(wall); }
            yield return null;
        }
    }
}
