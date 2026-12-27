#if DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.IO;
using Neverwas.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Neverwas
{
    // Only the internal player registers a virtual keyboard. Use normal time, menu
    // selection, raycasts and costs. Record what was visible before each input.
    public sealed partial class AttemptController
    {
        Keyboard testKeyboard;
        KeyCode pending;
        Transform eye;

        void DispatchProbeKey()
        {
            if (pending == KeyCode.None) return;
            var prior = Event.current;
            var press = new Event { type = EventType.KeyDown, keyCode = pending };
            try
            {
                Event.current = press;
                if (!Command(press)) story.Draw(day, focus, district.Cue(day, walker.Position));
                Command(new Event { type = EventType.KeyUp, keyCode = pending });
            }
            finally
            {
                Event.current = prior;
                pending = KeyCode.None;
            }
        }

        IEnumerator Tap(params KeyCode[] keys)
        {
            foreach (var key in keys)
            {
                yield return null;
                pending = key;
                yield return null;
                Expect(pending == KeyCode.None, "key " + key);
            }
        }

        void Hold(params Key[] keys) =>
            InputSystem.QueueStateEvent(testKeyboard, new KeyboardState(keys));

        IEnumerator Steer(Vector3 goal, bool walk)
        {
            var started = Time.realtimeSinceStartupAsDouble;
            while (true)
            {
                var delta = goal - eye.position;
                if (walk) delta.y = 0;
                if (walk && delta.magnitude < .14f) break;
                float yaw = Mathf.DeltaAngle(eye.eulerAngles.y, Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg);
                float pitch = Mathf.DeltaAngle(eye.eulerAngles.x, -Mathf.Asin(delta.normalized.y)*Mathf.Rad2Deg);
                if (Time.realtimeSinceStartupAsDouble-started > 50 || day.Ended)
                {
                    Expect(false, $"walk timeout at {walker.Position} to {goal}");
                    Application.Quit(1);
                    yield break;
                }
                if (Mathf.Abs(yaw) > 1.4f)
                    Hold(yaw > 0 ? Key.RightArrow : Key.LeftArrow);
                else if (Mathf.Abs(pitch) > 1.1f)
                    Hold(pitch > 0 ? Key.DownArrow : Key.UpArrow);
                else if (walk) Hold(Key.W);
                else break;
                yield return null;
            }
            Hold();
            yield return null;
            Debug.Log($"NW walk {day.Seconds} at {walker.Position} cue {district.Cue(day,walker.Position)}");
        }

        IEnumerator Exchange(Target who, Vector3 point, int row, Intent action)
        {
            yield return Steer(point,false);
            if (focus != who)
            {
                Expect(false, $"at {walker.Position} expected {who} saw {focus}");
                Application.Quit(1);
                yield break;
            }
            yield return Capture(action+"-prompt");
            yield return Tap(KeyCode.E);
            int start = day.Seconds;
            yield return Capture(action+"-topics");
            yield return Tap((KeyCode)((int)KeyCode.Alpha1+row-1));
            yield return Capture(action+"-preview");
            if (action == Intent.Warn)
            {
                yield return Tap(KeyCode.P);
                yield return new WaitForSecondsRealtime(2);
                yield return Tap(KeyCode.Return);
                yield return Capture("resumed");
            }
            Expect(story.Open && day.Seconds==start,"preview holds time " + action);
            yield return Tap(KeyCode.Return);
            Expect(day.Seconds-start == Day.Cost(action),"one charge " + action);
            yield return Capture(action+"-reply");
            yield return Tap(KeyCode.Escape);
            Expect(Free,"direction control after " + action);
        }

        IEnumerator WaitUntilClock(int seconds)
        {
            for (int i=0; day.Seconds<seconds && i<40; ++i) yield return Tap(KeyCode.T);
            Expect(day.Seconds>=seconds, "wait to " + seconds);
        }

        IEnumerator KeyboardWalk(string route)
        {
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            testKeyboard = InputSystem.AddDevice<Keyboard>();
            eye = Camera.main.transform;
            store = new ProfileStore(Path.Combine(Application.persistentDataPath,"QA",Guid.NewGuid().ToString("N")));
            Expect(page==Page.Title && store.Accepted==null, "clean start " + route);
            const KeyCode down = KeyCode.DownArrow, enter = KeyCode.Return, right = KeyCode.RightArrow;
            yield return Tap(down,enter,right,right,down,right,down,right,down,right);
            yield return Capture("settings");
            Expect(options.size>1.34f && options.contrast && ambience.mute && options.sensitivity>1, "access settings");
            yield return Tap(KeyCode.Escape, enter);
            yield return Capture("morning");
            bool cart = route == "tie" || route == "cover" || route == "cart";
            bool nell = route == "tie" || route == "cover" || route == "nell";
            if (cart)
            {
                bool tie = route == "tie";
                if (tie)
                {
                    yield return Steer(new Vector3(0,0,-14),true);
                    yield return Steer(new Vector3(102.16f,0,-14),true);
                    yield return Steer(new Vector3(102.16f,0,-15.7f),true);
                    yield return Exchange(Target.Tie,new Vector3(102.16f,1.18f,-17.69f),1,Intent.Take);
                    yield return Steer(E,true);
                    yield return Steer(new Vector3(104,0,38),true);
                }
                else
                {
                    yield return WaitUntilClock(170);
                    yield return Steer(W,true);
                    yield return Steer(new Vector3(-26,0,0),true);
                    yield return Steer(new Vector3(-26,0,38),true);
                    yield return Steer(M,true);
                    Expect(district.Cue(day,walker.Position).Contains("rail"),"missed meeting still gives direction");
                    yield return Capture("rail");
                }
                yield return Steer(new Vector3(54.55f,0,38),true);
                yield return Exchange(Target.Freight,new Vector3(54.55f,1.1f,40.58f),1,Intent.Stage);
                yield return WaitUntilClock(tie ? Day.WillReturns : Day.InspectionAt);
                yield return Steer(new Vector3(51,0,38),true);
                Vector3 will = new Vector3(51,1.4f,40);
                yield return Exchange(Target.Will,will,4,tie ? Intent.Show : Intent.Inspect);
                yield return Exchange(Target.Will,will,2,Intent.Request);
                Expect(day.B,"keyboard cart at " + day.Seconds);
                if (nell)
                {
                    yield return Steer(Y,true);
                    yield return Steer(W,true);
                }
            }
            if (nell)
            {
                yield return Exchange(Target.Nell,new Vector3(0,1.35f,day.Seconds<240 ? 1 : 2.45f),2,Intent.Warn);
                yield return Steer(new Vector3(-1.26f,0,0),true);
                yield return Exchange(Target.Shirts,new Vector3(-1.26f,1.18f,day.Seconds<240 ? 1.4f : 2.77f),1,Intent.Bind);
                Expect(day.A,"keyboard Nell at " + day.Seconds);
            }
            yield return WaitUntilClock(Day.NellDeparture);
            yield return Capture("departure");
            yield return WaitUntilClock(Day.SmokeAt);
            yield return Capture("smoke");
            yield return WaitUntilClock(Day.DisasterAt);
            yield return new WaitForSecondsRealtime(2.7f);
            yield return Capture("aftermath");
            Expect(day.A==nell && day.B==cart && day.Ended && Free && ambience.mute, "muted result " + route);
            yield return Tap(KeyCode.R);
            yield return Capture("decision");
            Expect(page==Page.Decision && Labels().Length==((cart||nell)?3:2), "eligible choices " + route);
            if (cart||nell)
            {
                yield return Tap(down,down,enter);
                yield return Capture("confirm");
                yield return Tap(KeyCode.Escape);
                Expect(page==Page.Decision && store.Accepted==null, "canceled acceptance");
            }
            yield return Tap(KeyCode.Escape,KeyCode.P,KeyCode.UpArrow);
            Expect(page==Page.Pause && Labels()[selected]=="Quit","keyboard quit selected");
            Debug.Log($"NW keyboard {route} failures={errors}");
            yield return Tap(enter);
        }
    }
}
#endif
