using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Neverwas.Simulation;
using System.IO;

namespace Neverwas
{
    public sealed partial class AttemptController : MonoBehaviour
    {
        enum Page { Title, Explore, Pause, Restart, Settings, Event, Decision, Confirm, End }
        static bool startOnLoad;
        Page page, settingsReturn;
        Day day;
        Walker walker;
        District district;
        StoryUI story;
        ProfileStore store;
        Preferences options => store.Options;
        Target focus, speaking;
        double fraction;
        float transition;
        int selected, entered;
        string failure;
        bool loading, openingFrame;
        static readonly bool measure = System.Environment.GetEnvironmentVariable("NEVERWAS_TIMING") == "1";
        static double restartTime;
        int samples;
        float frameTotal, worstFrame;
        bool Free => page == Page.Explore && !story.Open && !loading;
        string Survivors => day.A ? (day.B ? "Nell, Will and Joan" : "Nell") : day.B ? "Will and Joan" : "";

        void Awake()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
            string path = Application.persistentDataPath;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            path = Path.Combine(path, "Development");
#else
            try { path = ProfileStore.VisitFolder(path, System.Environment.GetEnvironmentVariable("NEVERWAS_VISIT")); }
            catch (System.FormatException)
            {
                Debug.LogError("Invalid visit ID. No profile was opened.");
                enabled = false;
                Application.Quit(1);
                return;
            }
#endif
            store = new ProfileStore(path);
            day = new Day();
            story = new StoryUI { Commit = Spend };
            district = new District(transform);
            var camera = Camera.main;
            walker = new Walker(camera);
            InitAtmosphere(camera);
            RefreshWorld();
            if (startOnLoad)
            {
                startOnLoad = false;
                Begin();
            }
            else
            {
                walker.Place(district.Start + new Vector3(-.68f,0,-.94f), district.StartYaw - 8, 1);
                Switch(Page.Title);
            }
            Debug.Log("NEVERWAS ready " + Application.version);
        }

        void Begin()
        {
            openingFrame = true;
            walker.Place(district.Start, district.StartYaw, 3);
            Switch(Page.Explore);
        }

        void Retry()
        {
            if (loading) return;
            loading = startOnLoad = true;
            if (measure) restartTime = Time.realtimeSinceStartupAsDouble;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        void Switch(Page next)
        {
            page = next;
            entered = Time.frameCount;
            selected = 0;
            failure = null;
            SetCursor();
        }

        void SetCursor()
        {
            bool capture = Free && Application.isFocused;
            Cursor.lockState = capture ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !capture;
        }

        void OnApplicationFocus(bool focused)
        {
#if DEVELOPMENT_BUILD
            if (checking) return;
#endif
            if (story == null || loading) return;
            if (!focused) held.Clear();
            if (!focused && page == Page.Explore) Switch(Page.Pause);
            SetCursor();
        }

        void Update()
        {
#if DEVELOPMENT_BUILD
            if (checking && !realTime) return;
#endif
            if (loading) return;
            if (page == Page.Event)
            {
                transition -= Time.unscaledDeltaTime;
                if (transition <= 0) Switch(Page.Explore);
                return;
            }
            if (!Free || entered == Time.frameCount) return;
            bool liveInput = Application.isFocused;
#if DEVELOPMENT_BUILD
            liveInput |= realTime;
#endif
            if (!liveInput) return;
            SetCursor();
            float motion = openingFrame ? 0 : Mathf.Min(.1f, Time.unscaledDeltaTime);
            float dt = Time.unscaledDeltaTime;
            if (!day.Ended)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                var k = Keyboard.current;
                if (k != null && k.f8Key.wasPressedThisFrame) fraction += 1;
                if (k != null && k.f9Key.isPressed) dt *= 30;
#endif
                Elapse(dt);
                if (day.Ended) return;
            }
#if DEVELOPMENT_BUILD
            if (!checking || testKeyboard != null)
#endif
                walker.Step(motion, options.sensitivity);
            district.Sync(day, (float)fraction);
            Physics.SyncTransforms();
            focus = walker.Focus();
            if (measure) MeasureFrame(motion > 0);
        }

        // Opt-in local timings only. Never log inputs, locations or decisions.
        void MeasureFrame(bool activeInterval)
        {
            if (restartTime > 0)
            {
                Debug.Log($"Reset to control {(Time.realtimeSinceStartupAsDouble-restartTime)*1000:F1} ms");
                restartTime = 0;
            }
            if (!activeInterval) return;
            float ms = Time.unscaledDeltaTime * 1000;
            frameTotal += ms;
            worstFrame = Mathf.Max(worstFrame, ms);
            if (++samples < 120) return;
            Debug.Log($"120 frames {Screen.width}x{Screen.height} mean {frameTotal/samples:F2} ms worst {worstFrame:F2} ms");
            samples = 0;
            frameTotal = worstFrame = 0;
        }

        // Discrete commands use the same event stream as dialogue. A tap can
        // start and finish between two Update calls. Consume it exactly once.
        readonly System.Collections.Generic.HashSet<KeyCode> held = new System.Collections.Generic.HashSet<KeyCode>();

        bool Command(Event e)
        {
            var key = e.keyCode;
            if (e.type == EventType.KeyUp) held.Remove(key);
            if (e.type != EventType.KeyDown) return false;
            if (key == KeyCode.None || e.alt || e.control || !held.Add(key) ||
                page == Page.Event || entered == Time.frameCount) return true;
            if (page != Page.Explore) MenuInput(key);
            else if (key == KeyCode.P) Switch(Page.Pause);
            else if (key == KeyCode.Escape)
            {
                if (story.Open) { story.Back(); SetCursor(); }
                else Switch(Page.Pause);
            }
            else if (story.Open) return false;
            else if (day.Ended && key == KeyCode.R) Switch(Page.Decision);
            else if (!day.Ended && key == KeyCode.T)
            {
                day.Wait();
                RefreshWorld();
            }
            else if (focus != Target.None && key == KeyCode.E)
            {
                speaking = focus;
                story.Interact(focus, day);
                SetCursor();
            }
            return true;
        }

        void Elapse(float dt)
        {
            // The interval ending at first control includes scene construction.
            // Subsequent frames must still pay their full duration, even on a stall.
            if (openingFrame)
            {
                openingFrame = false;
                return;
            }
            fraction += dt;
            int ticks = (int)fraction;
            if (ticks <= 0) return;
            fraction -= ticks;
            day.Advance(ticks);
            RefreshWorld();
        }

        void Spend(Intent action)
        {
            if (page != Page.Explore || day.Ended || speaking == Target.None || walker.Focus() != speaking) return;
            if (day.Commit(action)) RefreshWorld();
        }

        void RefreshWorld()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            while (lastLog < day.Trace.Count) Debug.Log("Day " + day.Trace[lastLog++]);
#endif
            if (day.Ended && page != Page.Event)
            {
                story.Reset();
                walker.Place(district.After, district.AfterYaw, 7);
                transition = 2.4f;
                Switch(Page.Event);
            }
            district.Sync(day, (float)fraction);
            Physics.SyncTransforms();
            focus = Target.None;
            UpdateAtmosphere();
        }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        int lastLog;
#endif
        void OnDestroy()
        {
            walker?.Dispose();
            district?.Dispose();
            if (wind) Destroy(wind);
            if (collapse) Destroy(collapse);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
