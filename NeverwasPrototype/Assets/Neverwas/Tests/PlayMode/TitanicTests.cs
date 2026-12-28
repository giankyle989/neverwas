#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Reflection;
using Neverwas.Simulation;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Neverwas.Tests
{
    public sealed class TitanicTests
    {
        const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;
        TitanicController game;
        T Read<T>(string name) => (T)game.GetType().GetField(name, Private).GetValue(game);
        void Call(string name, params object[] args) =>
            game.GetType().GetMethod(name, Private).Invoke(game, args);
        TitanicAttempt Night => Read<TitanicAttempt>("attempt");
        string View => Read<object>("stage").ToString();
        void Key(KeyCode key) => Call("Command", key);
        void Step(float seconds) => Call("Step", seconds);

        [UnitySetUp]
        public IEnumerator Load()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Neverwas/Scenes/Titanic.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            game = Object.FindFirstObjectByType<TitanicController>();
            Assert.IsNotNull(game);
            game.enabled = false; // Drive the same clock with controlled input intervals.
            Assert.AreEqual("Title", View);
        }

        void Begin()
        {
            Key(KeyCode.Return);
            Key(KeyCode.Space);
            Assert.AreEqual("Stair", View);
        }

        [UnityTest]
        public IEnumerator T07_OpeningAndVoluntaryExchangesHaveOneReturn()
        {
            Key(KeyCode.F2);
            Key(KeyCode.M);
            Key(KeyCode.Return);
            Step(38);
            Call("OnApplicationFocus",false);
            Step(55);
            Assert.AreEqual("Opening", View);
            Assert.AreEqual(38, Read<float>("elapsed"));
            Key(KeyCode.P);
            Step(17);
            Assert.Zero(Night.Seconds);
            var camera = Read<Camera>("eye");
            foreach (bool skip in new[]{true,false})
            {
                var position = camera.transform.position;
                var facing = camera.transform.rotation;
                int start = Night.Seconds;
                Key(KeyCode.E);
                Key(KeyCode.S);
                Key(KeyCode.S);
                Key(KeyCode.Return);
                Assert.AreEqual("Coat",View);
                Step(4);
                Key(KeyCode.Escape);
                Step(20);
                Assert.AreEqual("Coat",View);
                Key(KeyCode.Escape);
                if (skip) Key(KeyCode.Space); else Step(3);
                Assert.AreEqual("Stair",View);
                Assert.AreEqual(start+10,Night.Seconds);
                Assert.Less(Vector3.Distance(camera.transform.position,position),.002f);
                Assert.Less(Quaternion.Angle(camera.transform.rotation,facing),.05f);
                Assert.IsTrue(Read<CharacterController>("body").enabled);
            }
            Step(345);
            Key(KeyCode.E);
            Key(KeyCode.S);
            Key(KeyCode.S);
            Key(KeyCode.Return);
            Assert.AreEqual("Stair",View);
            Assert.AreEqual(375,Night.Seconds);
            Assert.IsFalse(Night.AdaAtFoot);
            yield return null;
        }

        [UnityTest]
        public IEnumerator T08_MissingSleeveAndDepartedSpeakerCannotRepeatPayment()
        {
            Begin();
            var walker = Read<Walker>("walker");
            walker.Place(new Vector3(-4.75f,0,-1.4f),180);
            Object.DestroyImmediate(Read<Transform>("forearm").gameObject);
            LogAssert.Expect(LogType.Warning,"Missing offered arm. Returning to the paid exchange.");
            Key(KeyCode.E);
            Key(KeyCode.S);
            Key(KeyCode.Return);
            Assert.AreEqual("Stair",View);
            Assert.AreEqual(10,Night.Seconds);
            Assert.IsTrue(Read<CharacterController>("body").enabled);
            Step(225);
            walker.Place(new Vector3(-2.95f,0,-1.4f),180);
            Key(KeyCode.E);
            Key(KeyCode.S);
            Key(KeyCode.Return);
            Assert.AreEqual("Stair",View);
            Assert.AreEqual(245,Night.Seconds);
            Assert.IsFalse(Night.IvyWaiting);
            StringAssert.Contains("moved on",Read<string>("reply"));
            yield return null;
        }

        [UnityTest]
        public IEnumerator T13_ReplyAndCallShareAScreenEvenOnSkip()
        {
            Begin();
            Read<Walker>("walker").Place(new Vector3(-8.6f,0,-1.5f),0);
            Step(150);
            Key(KeyCode.E);
            Key(KeyCode.Return);
            Key(KeyCode.Space);
            Assert.AreEqual(210,Night.Seconds);
            StringAssert.Contains("HELPER",Read<string>("previousReply"));
            StringAssert.Contains("PASSENGER",Read<string>("reply"));
            Assert.IsTrue(Night.Answered(0));
            Step(270);
            Step(109);
            Key(KeyCode.Y);
            Assert.AreEqual(139,Night.Seconds);
            StringAssert.Contains("STEWARD",Read<string>("previousReply"));
            StringAssert.Contains("HELPER",Read<string>("reply"));
            yield return null;
        }

        [UnityTest]
        public IEnumerator T08_IvyContactAndOfficerOnBothSidesOfDeadline()
        {
            foreach (bool skip in new[]{true,false})
            foreach (int start in new[]{150,151})
            {
                if (View=="Title") Begin();
                Step(480);
                Step(start);
                var walker = Read<Walker>("walker");
                walker.Place(new Vector3(0,0,-2.5f),-113,7);
                Key(KeyCode.E);
                Key(KeyCode.Return);
                Assert.AreEqual("Assisting",View);
                if (skip) Key(KeyCode.Space); else Step(12);
                Assert.AreEqual("IvyReceived",View);
                var deck = Read<Transform>("deck");
                var hand = deck.Find("Seat and rail/Ivy Bell/Left hand");
                var other = deck.Find("Seat and rail/Officer/Right hand");
                float Gap() => Vector3.Distance(hand.position, other.position);
                Assert.Greater(Gap(),.16f);
                Step(1.8f);
                Assert.AreEqual(start == 150,Gap() < .12f);
                Call("OnApplicationFocus",false);
                Step(20);
                Assert.AreEqual("IvyReceived",View);
                Key(KeyCode.P);
                Step(1.19f);
                Assert.AreEqual(start == 150,Gap() < .12f);
                if (skip) Key(KeyCode.Space); else Step(.02f);
                Assert.AreEqual(start+60,Night.Seconds);
                Assert.AreEqual("Deck",View);
                Assert.IsTrue(Read<CharacterController>("body").enabled);
                Key(KeyCode.E);
                Assert.AreEqual("Offer",View);
                Assert.AreEqual("Officer", Read<object>("speaker").ToString());
                Key(KeyCode.Escape);
                Step(360-Night.Seconds);
                Key(KeyCode.Space);
                Key(KeyCode.Space);
                Key(KeyCode.R);
                Key(KeyCode.R);
                Key(KeyCode.Return);
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator T11_ReturnFromRecordedNightToTitleStartsANewAttempt()
        {
            string folder = Path.Combine(Path.GetTempPath(), "titanic-" + System.Guid.NewGuid().ToString("N"));
            try
            {
                var slot = new TitanicStore(folder);
                game.GetType().GetField("store", Private).SetValue(game, slot);
                Begin();
                Night.Relay();
                Step(435);
                Night.GuideAda();
                Step(330);
                Key(KeyCode.Space);
                Key(KeyCode.Space);
                Key(KeyCode.R);
                Key(KeyCode.Return);
                Assert.AreEqual("Letter", View);
                Key(KeyCode.Space);
                Key(KeyCode.L);
                Assert.AreEqual("Recorded", View);
                Key(KeyCode.Escape);
                Assert.AreEqual("Title", View);
                Begin();
                Assert.Zero(Night.Seconds);
                Assert.IsFalse(Night.OnDeck || Night.Resolved || Night.MeetingSecured || Night.Answered(0));
                Assert.IsTrue(slot.Accepted.Ada);
                Key(KeyCode.E);
                Assert.AreEqual("Offer", View);
                yield return null;
            }
            finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
        }

        [UnityTest]
        public IEnumerator T08_TheSpareWaitsAtTheEntranceWhenEllisLeavesTheRoute()
        {
            Begin();
            Step(480);
            var walker = Read<Walker>("walker");
            void Move(float x, float z, float yaw)
            {
                walker.Place(new Vector3(x,0,z),yaw);
                Step(.1f);
            }
            Move(-.65f,8.25f,0);
            Step(175);
            Key(KeyCode.E);
            Key(KeyCode.Return);
            Assert.AreEqual(Relief.None, Night.Order);
            Assert.AreEqual(185, Night.Seconds);
            Key(KeyCode.E);
            Key(KeyCode.Return);
            Assert.AreEqual(205, Night.OrderAt);
            Move(0,0,180);
            Move(-2,-3,180);
            Assert.IsTrue(Read<bool>("reliefWaiting"));
            Move(1.5f,-2.5f,135);
            Key(KeyCode.E);
            Key(KeyCode.Return);
            Assert.AreEqual(-1, Night.GeorgeDeparture);
            Move(0,0,180);
            Assert.IsFalse(Read<bool>("reliefWaiting"));
            Move(1.5f,-2.5f,135);
            Key(KeyCode.E);
            Key(KeyCode.Return);
            Assert.AreEqual(245, Night.GeorgeDeparture);
            Step(20);
            Assert.IsTrue(Night.GeorgeBoarded);
            yield return null;
        }

        [UnityTest]
        public IEnumerator T08_WitnessRegroupsAtTheLampAfterADetour()
        {
            Begin();
            Step(480);
            var walker = Read<Walker>("walker");
            walker.Place(new Vector3(-.8f,0,8.25f),0);
            Step(3);
            Key(KeyCode.E);
            Key(KeyCode.Return);
            Assert.IsTrue(Night.WitnessInvited);
            walker.Place(new Vector3(-.8f,0,12),180);
            Step(1);
            Assert.IsTrue(Read<bool>("witnessWaiting"));
            Step(.1f);
            Assert.IsTrue(Read<bool>("witnessWaiting"), "Standing beyond the lamp must not count as rejoining");
            walker.Place(new Vector3(0,0,0),180);
            Step(4);
            Assert.IsFalse(Night.WitnessHere);
            walker.Place(new Vector3(-.8f,0,8.25f),0);
            Step(4);
            walker.Place(new Vector3(-.8f,0,.88f),180);
            Step(3);
            Assert.IsTrue(Night.WitnessHere);
            Assert.AreEqual(32, Night.Seconds);
            yield return null;
        }

        [UnityTest]
        public IEnumerator T08_IncompleteCallReleasesItsThresholdAndKeepsElapsedTime()
        {
            Begin();
            var walker = Read<Walker>("walker");
            walker.Place(new Vector3(-8.6f,0,-1.5f), 0);
            Step(200);
            Key(KeyCode.E);
            Step(90);
            Assert.AreEqual(200, Night.Seconds);
            Key(KeyCode.Return);
            Assert.AreEqual("Calling", View);
            Key(KeyCode.Space);
            Assert.AreEqual(210, Night.Seconds);
            Step(30);
            Assert.AreEqual(210, Night.Seconds);
            Assert.IsTrue(Read<bool>("helperCall"));
            Key(KeyCode.Return);
            Step(5);
            Assert.AreEqual(250, Night.Seconds);
            Assert.AreEqual(0, Night.EllisDoor);
            Assert.AreEqual(1, Night.GeorgeDoor);
            Key(KeyCode.E);
            Assert.AreEqual("Stair", View);
            Assert.IsFalse(Night.Answered(0));
            Assert.AreEqual(-1, Night.EllisDoor);
            Assert.IsTrue(Read<CharacterController>("body").enabled);
            Key(KeyCode.E);
            Key(KeyCode.Return);
            Key(KeyCode.Space);
            Assert.AreEqual(310, Night.Seconds);
            Assert.IsTrue(Night.Answered(0) && Night.Answered(1));
            yield return null;
        }

        [UnityTest]
        public IEnumerator T09_11_12_AccountsRetryFailureAndReadOnlyReplay()
        {
            var letters = new System.Collections.Generic.HashSet<string>();
            string root = Path.Combine(Path.GetTempPath(), "titanic-" + System.Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            try
            {
                Begin();
                for (int mask = 0; mask < 8; mask++)
                {
                    string folder = Path.Combine(root, mask.ToString());
                    var slot = new TitanicStore(folder);
                    game.GetType().GetField("store", Private).SetValue(game, slot);
                    Assert.IsFalse(Night.Answered(0) || Night.Answered(1) || Night.EscortRequested || Night.WitnessHere);
                    Assert.Zero(Night.IvyProgress);
                    Assert.AreEqual(Relief.None, Night.Order);
                    bool ada = (mask & 1) != 0, ivy = (mask & 2) != 0, george = (mask & 4) != 0;
                    Assert.IsTrue(Night.Relay());
                    Step(435);
                    if (ada) Night.GuideAda();
                    Night.Advance(135 - Night.Seconds);
                    if (ivy) Night.AssistIvy();
                    if (Night.Seconds < 180) Night.Advance(180 - Night.Seconds);
                    if (george)
                    {
                        Night.CollectOrder(Relief.Steward);
                        Night.BringRelief();
                        Night.Handover();
                    }
                    Step(360 - Night.Seconds);
                    Key(KeyCode.Space);
                    Key(KeyCode.Space);
                    Assert.AreEqual("Room", View);
                    var room = Read<Transform>("room");
                    Assert.AreEqual(ada, room.Find("Ada Finch").gameObject.activeInHierarchy);
                    Assert.AreEqual(ivy, room.Find("Ivy Bell").gameObject.activeInHierarchy);
                    Assert.AreEqual(george, room.Find("George Reed").gameObject.activeInHierarchy);
                    Key(KeyCode.R);
                    Key(KeyCode.Escape);
                    Assert.IsNull(slot.Accepted);
                    Key(KeyCode.R);
                    if (mask == 0)
                    {
                        Key(KeyCode.Return);
                        Assert.AreEqual("Account", View);
                        Key(KeyCode.R);
                    }
                    else
                    {
                        string file = Path.Combine(folder, "titanic.v1");
                        Directory.CreateDirectory(file);
                        var original = Night;
                        Key(KeyCode.Return);
                        Assert.AreEqual("Account", View);
                        Assert.IsTrue(Read<bool>("saveFailed"));
                        Assert.AreSame(original, Night);
                        Assert.IsNull(slot.Accepted);
                        Directory.Delete(file);
                        Key(KeyCode.Return);
                        Assert.AreEqual("Letter", View);
                        string letter = (string)game.GetType().GetProperty("Letter", Private).GetValue(game);
                        Assert.IsTrue(letters.Add(letter));
                        Assert.IsNotEmpty(letter);
                        Key(KeyCode.Space);
                        Assert.AreEqual("End", View);
                        var result = new TitanicStore(folder).Accepted;
                        Assert.AreEqual(ada, result.Ada);
                        Assert.AreEqual(ivy, result.Ivy);
                        Assert.AreEqual(george, result.George);
                        Key(KeyCode.L);
                        Assert.AreEqual("Recorded", View);
                        Key(KeyCode.Return);
                        Key(KeyCode.Return);
                    }
                    Key(mask == 0 ? KeyCode.Return : KeyCode.R);
                    Assert.AreEqual("Stair", View);
                    yield return null;
                }
                Assert.AreEqual(7, letters.Count);
                Night.Relay();
                Step(435);
                Night.GuideAda();
                Step(330);
                Key(KeyCode.Space);
                Key(KeyCode.Space);
                Key(KeyCode.R);
                Key(KeyCode.Return);
                Assert.AreEqual("End", View);
                var saved = new TitanicStore(Path.Combine(root, "7")).Accepted;
                Assert.IsTrue(saved.Ada && saved.George && saved.Ivy);
            }
            finally { Directory.Delete(root, true); }
        }

        [UnityTest]
        public IEnumerator T07_08_09_CompareTransitionsAndRetry()
        {
            foreach (bool skip in new[] { false, true })
            foreach (int start in new[] { 80, 81, 79 })
            {
                if (View == "Title") { Key(KeyCode.Return); Key(KeyCode.Space); }
                Assert.AreEqual("Stair", View);
                Assert.Zero(Night.Seconds);
                Assert.IsFalse(Night.SignalOffered || Night.WaitPromised || Night.WitnessHere || Night.Guided);
                Assert.IsTrue(Night.Relay());
                Step(435);
                Assert.AreEqual("Deck", View);
                Assert.Zero(Night.Seconds);
                Assert.IsFalse(Night.AdaBoarded);
                Step(start);
                Key(KeyCode.E);
                Assert.AreEqual("Offer", View);
                Step(120);
                Key(KeyCode.Escape);
                Assert.AreEqual(start, Night.Seconds);
                Key(KeyCode.E);
                Key(KeyCode.Return);
                bool saved = start <= 80;
                Assert.AreEqual("Crossing", View);
                Assert.IsFalse(Night.AdaBoarded);
                foreach (var stage in new[] { "Crossing", "Receiving", "Sea", "Greeting" })
                {
                    if (stage == "Sea")
                    {
                        Assert.AreEqual("Deck", View);
                        Assert.AreEqual(saved, Night.AdaBoarded);
                        Assert.AreEqual(start + 30, Night.Seconds);
                        Step(359 - Night.Seconds);
                        Assert.IsFalse(Night.Resolved);
                        Step(1);
                    }
                    Assert.AreEqual(stage, View);
                    if (stage == "Receiving")
                    {
                        var deck = Read<Transform>("deck");
                        var ada = deck.Find("Ada Finch/Left hand");
                        var steward = deck.Find("Receiving steward/Left hand");
                        Assert.Greater(Vector3.Distance(ada.position, steward.position), .16f);
                        Step(1.8f);
                        Assert.AreEqual(saved, Vector3.Distance(ada.position, steward.position) < .12f);
                    }
                    Step(.75f);
                    Call("OnApplicationFocus", false);
                    Step(20);
                    Assert.AreEqual(stage == "Receiving" ? 2.55f : .75f, Read<float>("elapsed"), .001f);
                    Assert.AreEqual(stage, View);
                    Key(KeyCode.P);
                    if (skip) Key(KeyCode.Space);
                    else Step(36);
                }
                Assert.AreEqual("Room", View);
                Assert.AreEqual(360, Night.Seconds);
                Assert.AreEqual(saved, Night.CanAccept);
                Assert.AreEqual(saved, Read<Transform>("room").Find("Ada Finch").gameObject.activeInHierarchy);
                Assert.IsFalse(Read<Transform>("room").Find("Ellis offers his hands").gameObject.activeInHierarchy);
                Assert.IsTrue(Read<CharacterController>("body").enabled);
                Key(KeyCode.E);
                Assert.AreEqual("Talk", View);
                Key(KeyCode.Escape);
                Key(KeyCode.R);
                Assert.AreEqual("Account", View);
                if (!saved) { Key(KeyCode.Return); Assert.AreEqual("Account", View); }
                Key(KeyCode.R);
                Key(KeyCode.Return);
                Assert.AreEqual("Stair", View);
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator WitnessRoundTripStartsAtTheEntrance()
        {
            Key(KeyCode.Return);
            Key(KeyCode.Space);
            foreach (int start in new[] { 50, 51 })
            {
                Step(480);
                Step(start);
                Assert.AreEqual(start, Read<int>("leftEntrance"));
                var walker = Read<Walker>("walker");
                walker.Place(new Vector3(-.8f,0,8.25f),0);
                Step(3);
                Key(KeyCode.E);
                Assert.AreEqual("Offer", View);
                Key(KeyCode.Return);
                Assert.IsTrue(Night.WitnessInvited);
                Assert.AreEqual(start + 20, Night.Seconds);
                Assert.IsFalse(Night.CanGuide);
                walker.Place(new Vector3(-.8f,0,.88f),180);
                Step(3);
                Assert.IsTrue(Night.WitnessHere);
                Assert.AreEqual("Offer", View);
                Assert.AreEqual(start + 30, Night.Seconds);
                Key(KeyCode.Return);
                Key(KeyCode.Space);
                Assert.AreEqual(start + 60, Night.Seconds);
                Assert.AreEqual(start == 50, Night.AdaBoarded);
                Key(KeyCode.Space);
                Step(360 - Night.Seconds);
                Key(KeyCode.Space);
                Key(KeyCode.Space);
                Key(KeyCode.R);
                Key(KeyCode.R);
                Key(KeyCode.Return);
                Assert.AreEqual("Stair", View);
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator TimedRoundAndInterruptedGuide()
        {
            Key(KeyCode.Return);
            Step(55);
            Step(480);
            Assert.AreEqual("Deck", View);
            Key(KeyCode.E);
            Key(KeyCode.Return);
            Assert.AreEqual(10, Night.Seconds);
            Assert.IsFalse(Night.CanGuide);
            Step(101);
            Assert.AreEqual("Deck", View);
            Assert.IsFalse(Read<Transform>("deck").Find("Ada Finch").gameObject.activeInHierarchy);
            Step(249);
            Assert.AreEqual("Sea", View);
            Key(KeyCode.Space);
            Key(KeyCode.Space);
            Key(KeyCode.R);
            Key(KeyCode.R);
            Key(KeyCode.Return);
            Assert.AreEqual("Stair", View);
            Assert.IsTrue(Night.Relay());
            Step(435);
            Step(79);
            Key(KeyCode.E);
            Key(KeyCode.Return);
            Step(2.2f);
            Key(KeyCode.E);
            Assert.AreEqual("Deck", View);
            Assert.AreEqual(11, Night.GuideProgress);
            Step(1);
            Key(KeyCode.E);
            Key(KeyCode.Return);
            Key(KeyCode.Space);
            Assert.IsTrue(Night.AdaBoarded);
            Assert.AreEqual(110, Night.Seconds);
            yield return null;
        }

        [UnityTest]
        public IEnumerator T07_HeldSkipAndFirstDiscreteInput()
        {
            void Press(KeyCode key, EventType type) =>
                Call("InputEvent", new Event { type = type, keyCode = key });
            Key(KeyCode.Return);
            yield return null;
            Press(KeyCode.Space, EventType.KeyDown);
            Assert.AreEqual("Stair", View);
            Press(KeyCode.E, EventType.KeyDown);
            Assert.AreEqual("Stair", View);
            yield return null;
            Press(KeyCode.E, EventType.KeyDown);
            Assert.AreEqual("Stair", View);
            Press(KeyCode.E, EventType.KeyUp);
            Press(KeyCode.E, EventType.KeyDown);
            Assert.AreEqual("Offer", View);
            Key(KeyCode.Return);
            Assert.IsTrue(Night.SignalOffered);
            Night.AnswerSignal();
            Step(460);
            Key(KeyCode.E);
            Key(KeyCode.Return);
            yield return null;
            Press(KeyCode.Space, EventType.KeyDown);
            Assert.AreEqual("Crossing", View);
            Press(KeyCode.Space, EventType.KeyUp);
            Press(KeyCode.Space, EventType.KeyDown);
            Assert.AreEqual("Receiving", View);
            Key(KeyCode.Space);
            Step(330);
            Key(KeyCode.Space);
            Assert.AreEqual("Greeting", View);
            Step(4.999f);
            yield return null;
            Press(KeyCode.Space, EventType.KeyUp);
            Press(KeyCode.Space, EventType.KeyDown);
            Assert.AreEqual("Room", View);
            yield return null;
            Press(KeyCode.Space, EventType.KeyUp);
            Press(KeyCode.E, EventType.KeyUp);
            Press(KeyCode.E, EventType.KeyDown);
            Assert.AreEqual("Talk", View);
        }
    }
}
#endif
