#if DEVELOPMENT_BUILD && !UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace Neverwas
{
    public sealed partial class TitanicController
    {
        bool probing, pictures;
        int failures;
        double worstHandoff;
        string folder;

        void StartProbe()
        {
            var args = Environment.GetCommandLineArgs();
            int profile = Array.IndexOf(args, "-titanicProfile");
            if (profile >= 0 && profile + 2 < args.Length && Guid.TryParse(args[profile + 1], out var id))
            {
                probing = true;
                Application.runInBackground = true;
                StartCoroutine(CheckProfile(Path.Combine(Application.persistentDataPath, "QA", id.ToString("N")), args[profile + 2]));
                return;
            }
            if (Array.IndexOf(args, "-titanicCheck") < 0) return;
            store = new TitanicStore(Path.Combine(Application.temporaryCachePath, Guid.NewGuid().ToString("N")));
            probing = true;
            Application.runInBackground = true;
            folder = Environment.GetEnvironmentVariable("NW_M4_CAPTURES");
            pictures = !string.IsNullOrEmpty(folder);
            if (pictures) Directory.CreateDirectory(folder);
            StartCoroutine(Compare());
        }

        IEnumerator Capture(string file)
        {
            if (!pictures) yield break;
            yield return null;
            yield return new WaitForEndOfFrame();
            var frame = ScreenCapture.CaptureScreenshotAsTexture();
            if (!frame) { Require(false, "No player surface for " + file); yield break; }
            Require(frame.GetPixel(30,30).maxColorComponent > .01f ||
                    frame.GetPixel(frame.width / 2,frame.height / 2).maxColorComponent > .01f,
                    "empty frame " + file);
            File.WriteAllBytes(Path.Combine(folder, file + ".png"), frame.EncodeToPNG());
            Destroy(frame);
        }

        void Require(bool condition, string reason)
        {
            if (condition) return;
            failures++;
            Debug.LogError("Titanic M4 " + reason + " stage=" + stage + " clock=" + attempt.Seconds + " nearby=" + Nearby());
        }

        void Look(Vector3 target) => walker.Face(target + Vector3.up * 1.2f - eye.transform.position);

        // Fixed input intervals with automatic steering, normal walking speed and real scene collision.
        float Walk(params Vector3[] points)
        {
            const float dt = .02f;
            int frames = 0;
            foreach (var point in points)
            {
                while (frames < 800 && Free)
                {
                    var before = walker.Position;
                    var delta = point - before;
                    delta.y = 0;
                    if (delta.magnitude < .045f) break;
                    walker.Face(delta);
                    if (!WalkTime(dt)) break;
                    walker.Move(Vector2.up, false, dt);
                    if (stage == Stage.Deck) WalkDeck(before);
                    frames++;
                }
                Require(Vector3.Distance(point, walker.Position) < .25f,
                    $"walk stopped at {walker.Position} heading to {point}");
            }
            return frames * dt;
        }

        float Flight(bool upper, bool up)
        {
            var end = upper ? TitanicStair.Landing : TitanicStair.Foot;
            var corner = TitanicStair.Turn;
            corner.x = end.x;
            return up == upper ? Walk(corner, end) : Walk(corner, TitanicStair.Turn);
        }

        void Choose(Place place, int index = 0)
        {
            Command(KeyCode.E);
            Require(stage == Stage.Offer && speaker == place, "interaction " + place + " from " + walker.Position);
            for (int i = 0; i < index; i++) Command(KeyCode.S);
            Command(KeyCode.Return);
        }

        // Render real player frames separately from the accelerated state checks.
        IEnumerator Measure(string label, int count)
        {
            if (!pictures) yield break;
            for (int i = 0; i < 10; i++) yield return null;
            var samples = new double[count];
            var audio = new float[1024];
            float peak = 0;
            for (int i = 0; i < count; i++)
            {
                double begin = Time.realtimeSinceStartupAsDouble;
                if (Duration > 0) Step(Time.unscaledDeltaTime);
                else sound.Update();
                yield return null;
                samples[i] = (Time.realtimeSinceStartupAsDouble - begin) * 1000;
                AudioListener.GetOutputData(audio,0);
                foreach (float v in audio) peak = Mathf.Max(peak, Mathf.Abs(v));
            }
            Array.Sort(samples);
            Debug.Log($"M4 perf {label} frames={count} median={samples[count/2]:F2} p95={samples[count*95/100]:F2} worst={samples[count-1]:F2} ms peak={peak:F5} muted={muted}");
            if (muted) Require(peak < .001f, "mute");
        }

        IEnumerator Compare()
        {
            yield return null;
            yield return Capture("title");
            Command(KeyCode.Return);
            foreach (int at in new[]{2,16,29,38,49})
            {
                Step(at-elapsed);
                yield return Capture("opening-" + at);
            }
            Step(Duration);
            yield return Measure("foot",90);
            Command(KeyCode.E);
            yield return Capture("onboarding");
            Command(KeyCode.Escape);
            Command(KeyCode.Escape);
            yield return Capture("pause");
            Command(KeyCode.Escape);
            foreach (bool fast in new[]{false,true})
            {
                Choose(Place.Foot,2);
                Step(4);
                if (!fast) yield return Capture("coat");
                Watch(fast);
                Require(stage == Stage.Stair && attempt.Seconds == 10 && Nearby()==Place.Foot,"coat return");
                Walk(new Vector3(-1.65f,0,-1.4f),new Vector3(-4.75f,0,-1.4f));
                Look(rescues.Bell);
                int cost = attempt.Seconds;
                Choose(Place.Ivy,1);
                Step(5);
                if (!fast) yield return Capture("sleeve");
                Watch(fast);
                Require(stage == Stage.Stair && attempt.Seconds == cost+10 && Nearby()==Place.Ivy,"sleeve return");
                Until(480);
                Until(360);
                if (!fast)
                {
                    yield return Measure("sea",90);
                    Step(7-elapsed);
                    yield return Capture("oars");
                    Step(13);
                    yield return Capture("dark");
                    Step(10);
                    yield return Capture("gone");
                }
                Watch(fast);
                if (!fast)
                {
                    yield return Measure("china",60);
                    Step(3-elapsed);
                    yield return Capture("china");
                    Step(15);
                    yield return Capture("hands");
                }
                Watch(fast);
                Command(KeyCode.R);
                RetryAccount();
            }
            Command(KeyCode.F2);
            Walk(new Vector3(-1.65f,0,-1.4f),new Vector3(-8.6f,0,-1.4f));
            Look(TitanicRescueView.Door(0));
            Until(150);
            Choose(Place.First);
            Watch(true);
            Require(stage == Stage.Stair && attempt.Seconds == 210 && previousReply.Contains("HELPER")
                && reply.Contains("PASSENGER"), "paired helper");
            yield return Capture("pair-stair");
            yield return Measure("voices",360);
            Until(480);
            Until(109);
            Command(KeyCode.Y);
            Require(previousReply.Contains("STEWARD") && reply.Contains("HELPER"), "paired deck calls");
            yield return Capture("pair-deck");
            yield return Measure("deck",250);
            CheckRoom(0,true);
            RetryAccount();
            Command(KeyCode.M);
            Command(KeyCode.F3);
            yield return Measure("muted",60);
            foreach (int start in new[]{150,151})
            foreach (bool skipShot in new[]{false,true})
            {
                StartRescue(false,false,false,false);
                Until(start);
                Look(rescues.Bell);
                Choose(Place.Ivy);
                if (!skipShot && start==150)
                {
                    Step(2);
                    yield return Capture("steady");
                    Step(6);
                    yield return Capture("steady-lamp");
                }
                Watch(skipShot);
                Step(1.8f);
                int clock = attempt.Seconds;
                var hand = deck.Find("Seat and rail/Ivy Bell/Left hand");
                var other = deck.Find("Seat and rail/Officer/Right hand");
                float distance = Vector3.Distance(hand.position, other.position);
                Debug.Log($"M4 lamp {clock} skip={skipShot} grip={distance:F3} screen={eye.WorldToViewportPoint(hand.position)}");
                Require(clock == start+60 && stage == Stage.IvyReceived && (distance < .12f) == (start == 150), "Ivy contact");
                yield return Capture("lamp-" + clock + "-" + skipShot);
                Watch(skipShot);
                Require(stage == Stage.Deck && body.enabled && attempt.Seconds == clock && Nearby() == Place.Officer, "return L");
                if (!skipShot) yield return Capture("return-" + clock);
                CheckRoom(start == 150 ? 2 : 0,true);
                RetryAccount();
            }
            Command(KeyCode.F2);
            Command(KeyCode.M);
            Command(KeyCode.F3);
            foreach (bool skip in new[]{false,true})
            {
                // An early escort leaves the seat available before the first party retires.
                StartRescue(false,true,false,skip);
                Until(60);
                Look(rescues.Bell);
                Choose(Place.Ivy);
                Watch(skip);
                Require(stage==Stage.IvyReceived && attempt.Seconds==120 && !deck.Find("Ada Finch").gameObject.activeInHierarchy
                    && !deck.Find("Passenger in line").gameObject.activeInHierarchy, "stale party at Ivy receipt");
                Step(1.8f);
                yield return Capture("early-grip-" + skip);
                Watch(skip);
                CheckRoom(2,skip);
                RetryAccount();
                Until(205);
                Choose(Place.Foot,2);
                Require(stage==Stage.Coat && helperAfterInsert, "defer voice under coat");
                Watch(skip);
                Require(!helperAfterInsert && reply.Contains("HELPER") && previousReply.Contains("ADA")
                    && attempt.Seconds==215, "deferred helper on return");
                if (!skip) yield return Capture("deferred");
                Until(480);
                CheckRoom(0,true);
                RetryAccount();
            }
            foreach (var (route, start) in new[] { ("witness",50), ("witness",51), ("witness",49),
                ("signal",80), ("report",81), ("relay",79), ("resume",79), ("idle",80) })
            foreach (bool skip in new[] { false, true })
            {
                bool separated = route == "witness";
                bool idle = route == "idle";
                Require(stage == Stage.Stair && attempt.Seconds == 0 && Nearby() == Place.Foot
                    && !attempt.SignalOffered && !attempt.WaitPromised && !attempt.WitnessInvited
                    && !attempt.Guided && !attempt.MeetingSecured && attempt.ClimbStart < 0, "fresh stair");
                if (separated && start == 50 && !skip) yield return Capture("foot");
                if (route == "signal") Choose(Place.Foot);
                float lower = Flight(false,true);
                if (separated && start == 50 && !skip)
                {
                    Look(TitanicStair.Ada);
                    yield return Capture("look-down");
                    Look(TitanicStair.Alf);
                    yield return Capture("look-up");
                }
                if (route == "relay" || route == "resume" || idle)
                {
                    int at = attempt.Seconds;
                    Choose(Place.Turn);
                    Require(attempt.Seconds == at + 45, "relay time");
                }
                float upper = Flight(true,true);
                Look(TitanicStair.Alf);
                if (separated && start == 50 && !skip) yield return Capture("landing");
                if (route == "signal") Choose(Place.Landing);
                if (route == "report")
                {
                    Choose(Place.Landing,1);
                    float downUpper = Flight(true,false);
                    float downLower = Flight(false,false);
                    Debug.Log($"M2 walk H-T={lower:F2} T-D={upper:F2} D-T={downUpper:F2} T-H={downLower:F2}");
                    Look(TitanicStair.Ada);
                    Choose(Place.Foot,1);
                    Flight(false,true);
                    Flight(true,true);
                }
                Require(attempt.MeetingSecured == !separated, "reunion method " + route);
                Walk(TitanicStair.Exit);
                Command(KeyCode.E);
                int cost = attempt.Seconds;
                Step(50);
                Command(KeyCode.Escape);
                Require(stage == Stage.Stair && attempt.Seconds == cost, "cancel ascent");
                Choose(Place.Exit);
                Require(stage == Stage.Deck && attempt.Seconds == 0 && Nearby() == Place.Ada
                    && attempt.Reunited == !separated, "full interval on ascent");
                if (separated && start == 50 && !skip) yield return Capture("entrance");
                bool lateral = separated && start == 51 && skip;
                if (lateral)
                {
                    Walk(new Vector3(-.8f,0,-2.5f), new Vector3(-.8f,0,.88f));
                    Step(50 - attempt.Seconds);
                    Walk(new Vector3(.8f,0,.88f), new Vector3(-.8f,0,.88f));
                    Require(attempt.Seconds == 51 && leftEntrance == 51, "lateral movement at X");
                }
                else Step(start);
                if (separated)
                {
                    float outward = lateral ? Walk(new Vector3(-.8f,0,8.25f))
                        : Walk(new Vector3(-.8f,0,-2.5f),new Vector3(-.8f,0,8.25f));
                    Look(TitanicCast.Husband);
                    if (!skip && start == 50) yield return Capture("husband");
                    Choose(Place.Husband);
                    Require(attempt.WitnessInvited && !attempt.CanGuide && attempt.Seconds == start + 20, "invitation");
                    float back = Walk(new Vector3(-.8f,0,.88f));
                    Require(attempt.WitnessHere && stage == Stage.Offer && attempt.Seconds == start + 30, "returned to Ada");
                    Debug.Log($"M2 walk X-L={outward:F2} L-X={back:F2} paid={attempt.Seconds-start} start={start}");
                    Command(KeyCode.Return);
                }
                else if (!idle)
                {
                    Command(KeyCode.E);
                    Step(40);
                    Command(KeyCode.Escape);
                    Require(attempt.Seconds == start && stage == Stage.Deck, "offer cancellation");
                    Choose(Place.Ada);
                }
                bool saved = !idle && start <= (separated ? 50 : 80);
                if (!idle)
                {
                    Require(stage == Stage.Crossing, "committed");
                    if (route == "resume")
                    {
                        Step(2.2f);
                        Command(KeyCode.E);
                        Require(attempt.GuideProgress == 11 && stage == Stage.Deck, "interruption");
                        Step(1);
                        Choose(Place.Ada);
                    }
                    if (skip) Command(KeyCode.Space);
                    else Step(6);
                    Require(stage == Stage.Receiving && attempt.AdaBoarded == saved && !attempt.Resolved, "boarding");
                    if (skip) Command(KeyCode.Space);
                    else
                    {
                        Step(1.8f);
                        if (route == "signal" || route == "report") yield return Capture("receive-" + route);
                        Step(1.3f);
                    }
                }
                int arrival = attempt.Seconds;
                Require(idle || arrival == start + (separated ? 60 : route == "resume" ? 31 : 30), "arrival time");
                Require(stage == Stage.Deck && !attempt.Resolved, "return to deck");
                Step(359 - arrival);
                Require(stage == Stage.Deck && attempt.Seconds == 359, "last playable second");
                Step(1);
                Require(stage == Stage.Sea && attempt.Resolved, "sinking");
                foreach (var shot in new[] { Stage.Sea, Stage.Greeting })
                {
                    Require(stage == shot, "expected " + shot);
                    Command(KeyCode.P);
                    Step(30);
                    Require(stage == shot, "paused");
                    Command(KeyCode.P);
                    if (skip) Command(KeyCode.Space);
                    else Step(Duration);
                }
                Require(stage == Stage.Room && body.enabled && Facing(Vector3.zero) && attempt.Seconds == 360, "return");
                Require(room.Find("Ada Finch").gameObject.activeInHierarchy == saved, "cast");
                Command(KeyCode.E);
                Require(stage == Stage.Talk, "speak to Alf");
                Command(KeyCode.Escape);
                Walk(new Vector3(-1,0,-1.55f));
                Command(KeyCode.R);
                Require(stage == Stage.Account && attempt.CanAccept == saved, "eligibility");
                foreach (var name in new[] { "Ada Finch", "Alf Finch", "Ellis Ward", "Ivy Bell", "George Reed" })
                    Require(Account.Contains(name), "missing " + name);
                Require(Account.Contains(saved ? "Ivy Bell and George Reed died" : "Ada Finch, Ivy Bell and George Reed died"), "losses");
                Debug.Log($"M2 route={route} skip={skip} start={start} arrival={arrival} saved={attempt.AdaBoarded} clock={attempt.Seconds} view={stage}");
                if (!saved) Command(KeyCode.Return);
                Require(stage == Stage.Account, "retry only");
                Command(KeyCode.R);
                Command(KeyCode.Return);
                yield return null;
            }
            yield return RescueMatrix();
            Debug.Log($"M4 perf max control bind {worstHandoff*1000:F3} ms");
            Debug.Log("Titanic M4 DONE failures=" + failures);
            Application.Quit(failures == 0 ? 0 : 1);
        }
    }
}
#endif
