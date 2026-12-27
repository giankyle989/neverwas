#if DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.IO;
using System.Linq;
using Neverwas.Simulation;
using UnityEngine;

namespace Neverwas
{
    // Private development player only. Never install a test callback in the release.
    public sealed partial class AttemptController
    {
        static bool checking;
        bool realTime;
        static int retries, errors;
        static double reloadedAt, slowest;
        static string output;
        static readonly Vector3 W = Vector3.zero, M = new Vector3(-12,0,38),
            Y = new Vector3(52,0,38), E = new Vector3(104,0,-14);

        void Start()
        {
            var args = Environment.GetCommandLineArgs();
            if (ExerciseProfile(args)) return;
            int route = Array.IndexOf(args, "-nwwalk");
            if (route >= 0 && (route + 1 == args.Length ||
                !new[]{"baseline","nell","cart","cover","tie"}.Contains(args[route+1])))
            {
                Debug.LogError("NW FAIL unknown keyboard route");
                Application.Quit(1);
                return;
            }
            realTime = args.Contains("-nwrealtime") || route >= 0;
            if (!realTime && !args.Contains("-nwcheck")) return;
            checking = true;
            Application.runInBackground = true;
            int index = Array.IndexOf(args, "-nwdir");
            if (index >= 0 && index + 1 < args.Length)
            {
                output = args[index + 1];
                Directory.CreateDirectory(output);
            }
            if (route >= 0) StartCoroutine(KeyboardWalk(args[route+1]));
            else StartCoroutine(realTime ? FullDays() : Exercise());
        }

        static string initial;
        string Opening()
        {
            Physics.SyncTransforms();
            var actors = FindObjectsByType<FocusPoint>(FindObjectsSortMode.None)
                .Select(p => p.Id + " " + p.transform.position.ToString("F3")).OrderBy(text => text);
            return string.Join(", ", actors) + " / " + walker.Position.ToString("F3")
                + " / " + walker.Focus() + " / " + district.Cue(day, walker.Position);
        }

        // Let the ordinary Update clock run unattended. No waits or injected ticks.
        IEnumerator FullDays()
        {
            if (retries == 0) Begin();
            var opening = Opening();
            if (retries == 0) initial = opening;
            Debug.Log("NW opening " + opening);
            Expect(opening == initial && walker.Focus() == Target.Nell && day.Trace.Count == 1
                && day.Seconds == 0 && fraction == 0 && Free && !day.CanAccept, "same morning");
            bool rescue = retries == 1;
            while (openingFrame) yield return null;
            Expect(day.Seconds == 0 && fraction == 0 && focus == Target.Nell, "first control is free");
            var start = Time.realtimeSinceStartupAsDouble;
            if (rescue)
            {
                Visit(Target.Nell, Intent.Warn, 0, 1.35f, 1);
                while (walker.Position.x > -1.22f && day.Seconds < 20)
                {
                    walker.Move(Vector2.left, false, Mathf.Min(.05f, Time.unscaledDeltaTime));
                    yield return null;
                }
                Visit(Target.Shirts, Intent.Bind, -1.26f, 1.18f, 1.4f);
                Expect(day.A && !day.B, "Nell committed");
            }
            while (!day.Ended) yield return null;
            var elapsed = Time.realtimeSinceStartupAsDouble - start;
            Debug.Log($"NW normal day {retries} elapsed={elapsed:F3}s {district.Cue(day,walker.Position)}");
            Expect(Math.Abs(elapsed - (rescue ? 665 : 720)) < .25, "wall clock agrees");
            Expect(day.A == rescue && !day.B && day.CanAccept == rescue &&
                Count(Target.Nell) == (rescue ? 1 : 0) && Count(Target.Joan) + Count(Target.Will) == 0,
                "normal day survivors and decision");
            while (page == Page.Event) yield return null;
            yield return null;
            Switch(Page.Decision);
            yield return null;
            if (++retries < 3) Choose(1);
            else
            {
                Debug.Log($"NW full days complete failures={errors}");
                Application.Quit(errors == 0 ? 0 : 1);
            }
        }

        static void Expect(bool value, string label)
        {
            if (!value)
            {
                errors++;
                Debug.LogError("NW FAIL " + label);
            }
            else Debug.Log("NW PASS " + label);
        }

        IEnumerator Capture(string name)
        {
            if (string.IsNullOrEmpty(output)) yield break;
            yield return null;
            ScreenCapture.CaptureScreenshot(Path.Combine(output, name + ".png"));
            yield return new WaitForEndOfFrame();
            yield return null;
        }

        void Aim(Vector3 here, Vector3 there)
        {
            Vector3 d = there - (here + Vector3.up * 1.65f);
            walker.Place(here, Mathf.Atan2(d.x,d.z) * Mathf.Rad2Deg,
                -Mathf.Asin(d.normalized.y) * Mathf.Rad2Deg);
            Physics.SyncTransforms();
            focus = walker.Focus();
        }

        void Probe(Target expected, float x, float z, float tx, float ty, float tz)
        {
            Aim(new Vector3(x,0,z), new Vector3(tx,ty,tz));
            Expect(focus == expected, $"focus {expected} from {walker.Position} hit {focus}");
            if (focus != expected) return;
            story.Interact(focus, day);
            Expect(story.Open, "open " + expected);
            story.Reset();
        }

        void BlockRay()
        {
            var wall = new GameObject("Temporary wall");
            wall.transform.position = new Vector3(0,1.5f,0);
            wall.AddComponent<BoxCollider>();
            Physics.SyncTransforms();
            Expect(walker.Focus() == Target.None, "wall blocks Nell");
            wall.SetActive(false);
            Physics.SyncTransforms();
            Expect(walker.Focus() == Target.Nell, "Nell clear again");
            Destroy(wall);
        }

        static int Count(Target target) =>
            FindObjectsByType<FocusPoint>(FindObjectsSortMode.None).Count(p => p.Id == target);

        // Use the game's actual CharacterController and collision at 20 fixed steps/sec.
        // These are movement costs without human turns, reading or wayfinding delays.
        float Route(string name, bool run, params Vector3[] path)
        {
            const float dt = .05f;
            int ticks = 0;
            walker.Place(path[0], 0);
            Physics.SyncTransforms();
            for (int i = 1; i < path.Length; i++)
            {
                int startTick = ticks;
                while (true)
                {
                    var d = path[i] - walker.Position;
                    var offset = new Vector2(d.x,d.z);
                    if (offset.magnitude <= .145f) break;
                    if (ticks - startTick > 850 || walker.Position.y < -1)
                    {
                        Expect(false,$"blocked {name} at {walker.Position} toward {path[i]}");
                        return 0;
                    }
                    walker.Move(offset.normalized, run, dt);
                    ticks++;
                }
                Debug.Log($"NW leg {name} {path[i]} {(ticks - startTick)*dt:F2}s");
            }
            Debug.Log($"NW route {name} {(run ? "run" : "walk")} {ticks*dt:F2}s");
            return ticks * dt;
        }

        IEnumerator InspectTown()
        {
            Debug.Log($"NW device {SystemInfo.processorType}, {SystemInfo.graphicsDeviceName}, {SystemInfo.systemMemorySize}MB, {Screen.width}x{Screen.height}");
            yield return Capture("title");
            Begin();
            focus = walker.Focus();
            Expect(focus == Target.Nell, "opening prompt");
            yield return Capture("opening");
            story.Interact(focus, day);
            yield return Capture("encounter");
            story.Reset();
            BlockRay();
            walker.Place(new Vector3(-30.4f,0,-17.45f), 0);
            for (int step=0; step<30; step++) walker.Move(Vector2.down,false,.05f);
            Expect(walker.Position.z > -18.65f && walker.Position.y > -.15f, "west quay perimeter");
            options.size = 1.35f;
            options.muted = options.contrast = ambience.mute = true;
            Aim(new Vector3(51,0,38), new Vector3(51,1.45f,40));
            story.Interact(focus, day);
            yield return Capture("large");
            story.Reset();
            Probe(Target.Shirts, -1.26f, -.5f, -1.26f, 1.1f, 1.4f);
            Probe(Target.Will, 51, 38, 51, 1.4f, 40);
            Probe(Target.Joan, -12, 38.6f, -12, 1.35f, 41);
            Probe(Target.Tally, 53.64f, 37.5f, 53.64f, 1.14f, 39.43f);
            Probe(Target.Freight, 54.6f, 38, 54.6f, 1.1f, 40.58f);
            Probe(Target.Tie, 102.16f, -15.5f, 102.16f, 1.18f, -17.69f);
            Probe(Target.Cover, 55, 37, 55, 1.5f, 35);

            Aim(new Vector3(-18,0,38), M+new Vector3(2,2,1));
            yield return Capture("arch");
            Aim(new Vector3(47,0,36), Y + new Vector3(1,2,2));
            yield return Capture("yard");
            Aim(new Vector3(104,0,-11), E + new Vector3(0,1,-4));
            yield return Capture("river");
            Aim(new Vector3(20,0,14.6f), new Vector3(26,1.6f,19));
            yield return Capture("gate");

            var west = new [] { W, new Vector3(-26,0,0), new Vector3(-26,0,38), M, Y };
            var east = new [] { W, new Vector3(0,0,-14), E, new Vector3(104,0,38), Y };
            // The pedestrian gate lies on the clear centerline between workshop and yard.
            var gate = new [] { W, Y };
            foreach (bool run in new[] {false, true})
            {
                foreach (var path in new[] {west, east, gate})
                {
                    var name = path == west ? "arch" : path == east ? "quay" : "gate";
                    float there = Route(name + " W-Y", run, path);
                    float back = Route(name + " Y-W", run, Enumerable.Reverse(path).ToArray());
                    Expect(there > 0 && back > 0 && Mathf.Abs(there-back) < 1, name + " both ways");
                }
            }

            Aim(new Vector3(-16,0,38), new Vector3(-11,1.3f,40));
            day.Advance(120);
            RefreshWorld();
            yield return Capture("meeting");
            day.Advance(120);
            RefreshWorld();
            Expect(district.Cue(day, M).Contains("rail"), "recovery after missing meeting");
            Probe(Target.Joan, 49, 38.6f, 49, 1.35f, 41);
            Aim(new Vector3(48,0,37), Y + new Vector3(1,1,2));
            yield return Capture("later");
            day.Commit(Intent.Take);
            RefreshWorld();
            Aim(new Vector3(51,0,38), new Vector3(51,1.45f,40));
            story.Interact(focus, day);
            yield return Capture("six-rows");
            story.Reset();
            Switch(Page.Pause);
            yield return Capture("pause");
            Switch(Page.Explore);
            // Measure frame intervals during moving actor and lighting updates after warmup.
            float total = 0, worst = 0;
            for (int i=0; i<125; i++)
            {
                day.Advance(3);
                RefreshWorld();
                yield return null;
                if (i < 5) continue;
                float ms = 1000 * Time.unscaledDeltaTime;
                total += ms;
                worst = Mathf.Max(ms, worst);
            }
            Debug.Log($"NW render 120 frames mean {total/120:F2}ms worst {worst:F2}ms");
            day.Advance(45);
            RefreshWorld();
            yield return Capture("smoke");
        }

        IEnumerator Exercise()
        {
            var actions = UnityEngine.InputSystem.InputSystem.ListEnabledActions();
            Expect(new[]{"Walk", "Look", "Run"}.All(name => actions.Count(a => a.name == name) == 1),
                "one set of movement actions");
            Expect(FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Length == 1 &&
                ambience.clip == wind && ambience.loop && ambience.mute == options.muted &&
                Mathf.Approximately(ambience.volume,.16f), "one fresh sound source");
            if (retries > 0)
            {
                yield return null;
                var morning = Opening();
                if (retries == 1) initial = morning;
                Expect(morning == initial && fraction == 0 && !day.CanAccept, "identical opening and cue");
                var elapsed = Time.realtimeSinceStartupAsDouble - reloadedAt;
                slowest = Math.Max(elapsed, slowest);
                Debug.Log($"NW retry {retries} {elapsed:F3}s");
                Expect(page == Page.Explore && !story.Open && !loading, "exploration restored");
            }
            Expect(day.Seconds == 0 && !day.HasTie && !day.Warned && !day.Requested &&
                !day.Staged && !day.Bound && !day.Believes && !day.Ended, "fresh state");
            Expect(Count(Target.Nell)==1 && Count(Target.Will)==1 && Count(Target.Joan)==1 &&
                Count(Target.Tie)==1 && FindObjectsByType<CharacterController>(FindObjectsSortMode.None).Length==1,
                "one cast and one player");
            Expect((page == Page.Title || Vector3.Distance(walker.Position,district.Start)<.2f) && RenderSettings.fogDensity < .01f,
                "opening position and light");

            if (retries == 10)
            {
                Debug.Log($"NW DONE failures={errors} retries={retries} worst={slowest:F3}s");
                Application.Quit(errors == 0 ? 0 : 1);
                yield break;
            }

            if (retries == 0) yield return InspectTown();
            int result = retries % 2 == 0 ? 0 : 1 + (retries/2)%3;
            bool personal = (result & 1) != 0, coordinated = (result & 2) != 0;
            if (retries == 5 || retries == 9)
            {
                options.size = 1.35f;
                options.muted = options.contrast = ambience.mute = true;
                personal = coordinated = true;
                result = 3;
                WholeWalk(retries == 5);
            }
            else if (coordinated)
            {
                if (retries == 3)
                {
                    day.Advance(240);
                    day.Commit(Intent.Inspect);
                }
                else
                {
                    day.Advance(37);
                    day.Commit(Intent.Take);
                    day.Advance(33);
                    day.Commit(Intent.Show);
                }
                day.Commit(Intent.Request);
                day.Commit(Intent.Stage);
                Debug.Log("NW B at " + day.Seconds);
            }
            if (personal && retries != 5 && retries != 9)
            {
                if (coordinated) day.Advance(21);
                day.Commit(Intent.Bind);
                day.Commit(Intent.Warn);
                Debug.Log("NW A at " + day.Seconds);
            }
            if (retries >= 6 && retries <= 8)
            {
                Elapse(0); // This accelerated probe skips Update, including first control.
                int start = day.Seconds;
                for (float elapsed = 0; elapsed < 2;)
                {
                    yield return null;
                    elapsed += Time.unscaledDeltaTime;
                    Elapse(Time.unscaledDeltaTime);
                }
                Expect(day.Seconds == start + 2, "normal clock before waits");
                while (!day.Ended)
                {
                    day.Wait();
                    RefreshWorld();
                    yield return null;
                }
            }
            else
            {
                day.Advance(720);
                RefreshWorld();
            }
            Expect(day.Ended && day.A == personal && day.B == coordinated && day.CanAccept == (result != 0),
                "frozen result " + result);
            Expect(Count(Target.Nell) == (personal ? 1 : 0) && Count(Target.Will) == (coordinated ? 1 : 0)
                && Count(Target.Joan) == (coordinated ? 1 : 0), "visible survivors " + result);
            Switch(Page.Explore);
            if (retries == 0 || (retries <= 5 && result > 0)) yield return Capture("after-" + result);
            Switch(Page.Decision);
            if (retries == 5) yield return Capture("decision");
            retries++;
            reloadedAt = Time.realtimeSinceStartupAsDouble;
            Retry();
        }
    }
}
#endif
