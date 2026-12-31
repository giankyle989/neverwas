using Neverwas.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace Neverwas
{
    public sealed class LetterRoom : MonoBehaviour
    {
        static readonly Vector3 Spawn = new Vector3(0, 1.56f, -2.25f);
        const float StartPitch = 6;
        ClerkLod lod;
        void LateUpdate() => lod.Update(eye.position);

        LetterAttempt attempt;
        Transform eye;
        float yaw, pitch;
        bool paused, skipLook;
        LetterHud hud;
        float elapsed;

        void Awake()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            var args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-vfSmoke") >= 0) smoke = Smoke();
            else if (System.Array.IndexOf(args, "-lodWalk") >= 0) smoke = LodWalk();
            else if (System.Array.IndexOf(args, "-vfTour") >= 0) smoke = Tour();
            else if (System.Array.IndexOf(args, "-vfBenchmark") >= 0)
                smoke = Benchmark(System.Array.IndexOf(args, "-vf1080") >= 0);
            if (smoke != null) Application.runInBackground = true;
            try { OpenRoom(); }
            catch (System.Exception e)
            {
                if (smoke == null) throw;
                FailSmoke(e);
            }
#else
            OpenRoom();
#endif
        }

        void OpenRoom()
        {
            Application.targetFrameRate = 60;
            var camera = new GameObject("The counter", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
            camera.tag = "MainCamera";
            camera.fieldOfView = 51;
            camera.nearClipPlane = .04f;
            camera.farClipPlane = 50;
            var data = camera.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            data.antialiasingQuality = AntialiasingQuality.High;
            data.requiresColorTexture = false;
            data.requiresDepthTexture = false;
            eye = camera.transform;
            LetterArt.Build();
            lod = new ClerkLod(GameObject.Find("Clerk").transform);
            hud = new LetterHud(camera, transform);
            Retry();
            Pause(false);
        }

        void Retry()
        {
            attempt = new LetterAttempt();
            yaw = 0;
            pitch = StartPitch;
            eye.SetPositionAndRotation(Spawn, Quaternion.Euler(pitch, yaw, 0));
            lod.Update(eye.position);
            skipLook = true;
            elapsed = 0;
            LetterArt.Present((int)attempt.Outcome, elapsed);
            hud.Present(attempt.Outcome, paused, elapsed);
        }

        bool Decide(LetterOutcome choice)
        {
            if (paused || !attempt.Decide(choice)) return false;
            elapsed = 0;
            LetterArt.Present((int)attempt.Outcome, elapsed);
            hud.Present(attempt.Outcome, paused, elapsed);
            return true;
        }

        void Pause(bool value)
        {
            paused = value;
            hud?.Present(attempt.Outcome, paused, elapsed);
            skipLook = true;
            bool capture = !paused && Application.isFocused;
            Cursor.lockState = capture ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !capture;
        }

        void OnApplicationFocus(bool focused)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (smoke != null) return;
#endif
            if (!focused && eye) Pause(true);
        }

        void OnDisable() => Pause(true);

        void OnDestroy()
        {
            hud?.Dispose();
        }

        void Update()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (smoke != null)
            {
                try
                {
                    if (!smoke.MoveNext())
                    {
                        Debug.Log("VF01 smoke passed");
                        enabled = false;
                        Application.Quit(0);
                    }
                }
                catch (System.Exception e) { FailSmoke(e); }
                return;
            }
#endif
            if (Application.isFocused)
            {
                Advance(Mathf.Min(Time.unscaledDeltaTime, .08f));
                ReadControls();
            }
        }

        void Advance(float seconds)
        {
            if (paused) return;
            bool arriving = elapsed < .94f && elapsed + seconds >= .94f;
            elapsed += seconds;
            if (arriving && attempt.Outcome != LetterOutcome.Waiting)
                hud.Present(attempt.Outcome, false, elapsed);
            LetterArt.Present((int)attempt.Outcome, elapsed);
        }

        void ReadControls()
        {
            var keys = Keyboard.current;
            var mouse = Mouse.current;
            if (keys?.escapeKey.wasPressedThisFrame == true)
            {
                Pause(!paused);
                return;
            }
            if (paused)
            {
                if (mouse?.leftButton.wasPressedThisFrame == true) Pause(false);
                return;
            }
            if (keys?.rKey.wasPressedThisFrame == true)
            {
                Retry();
                return;
            }
            bool dispatch = keys?.digit1Key.wasPressedThisFrame == true;
            bool giveBack = keys?.digit2Key.wasPressedThisFrame == true;
            if (dispatch != giveBack)
                Decide(dispatch ? LetterOutcome.Dispatched : LetterOutcome.Returned);

            float dt = Mathf.Min(.08f, Time.unscaledDeltaTime);
            int Axis(Key positive, Key negative) => keys == null ? 0 :
                (keys[positive].isPressed ? 1 : 0) - (keys[negative].isPressed ? 1 : 0);
            var look = new Vector2(Axis(Key.RightArrow, Key.LeftArrow), Axis(Key.UpArrow, Key.DownArrow)) * (80 * dt);
            if (!skipLook && mouse != null) look += mouse.delta.ReadValue() * .095f;
            skipLook = false;
            var walk = new Vector3(Axis(Key.D, Key.A), 0, Axis(Key.W, Key.S));
            Move(walk.normalized * (1.65f * dt), look);
        }

        void Move(Vector3 step, Vector2 look)
        {
            yaw += look.x;
            pitch = Mathf.Clamp(pitch - look.y, -77, 77);
            Vector3 p = eye.position + Quaternion.Euler(0, yaw, 0) * step;
            p.x = Mathf.Clamp(p.x, -2.15f, 2.15f);
            p.z = Mathf.Clamp(p.z, -3.1f, -.48f);
            eye.SetPositionAndRotation(p, Quaternion.Euler(pitch, yaw, 0));
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        System.Collections.IEnumerator smoke;

        void FailSmoke(System.Exception error)
        {
            Debug.LogException(error);
            enabled = false;
            Application.Quit(1);
        }

        // A hidden window has no reliable swap chain. Read the actual room camera
        // directly, with an optional screen-space camera canvas.
        void CaptureRoom(string path, int width=1280, int height=720, bool withHud=false)
        {
            Camera camera = eye.GetComponent<Camera>();
            var original = RenderTexture.active;
            var target = RenderTexture.GetTemporary(width, height, 24);
            var pixels = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            try
            {
                camera.targetTexture = target;
                hud.SetVisible(withHud);
                Canvas.ForceUpdateCanvases();
                camera.Render();
                RenderTexture.active = target;
                pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
                pixels.Apply();
                var colors = pixels.GetPixels32();
                int min = 765, max = 0;
                foreach (var c in colors)
                {
                    int luminance = c.r+c.g+c.b;
                    min = Mathf.Min(min,luminance);
                    max = Mathf.Max(max,luminance);
                }
                if (max-min < 100) throw new System.IO.IOException("Blank frame " + path);
                if (path.EndsWith(".jpg", System.StringComparison.Ordinal))
                {
                    System.IO.File.WriteAllBytes(path, pixels.EncodeToJPG(96));
                    return;
                }
                System.IO.File.WriteAllBytes(path, pixels.EncodeToPNG());
                // Matched value studies at the doorway and at conversational distance.
                string stem = System.IO.Path.GetFileNameWithoutExtension(path);
                if (stem is "vf01-room" or "clerk-counter")
                {
                    for (int i = 0; i < colors.Length; i++)
                    {
                        byte value = (byte)((54 * colors[i].r + 183 * colors[i].g + 19 * colors[i].b) >> 8);
                        colors[i] = new Color32(value, value, value, 255);
                    }
                    pixels.SetPixels32(colors);
                    pixels.Apply();
                    System.IO.File.WriteAllBytes(System.IO.Path.ChangeExtension(path, "gray.png"), pixels.EncodeToPNG());
                }
            }
            finally
            {
                hud.SetVisible(true);
                camera.targetTexture = null;
                RenderTexture.active = original;
                RenderTexture.ReleaseTemporary(target);
                Destroy(pixels);
            }
        }

        // A reproducible walkthrough at 24 fps. Capture frames from the player,
        // keeping the gameplay transitions and the camera-space HUD together.
        System.Collections.IEnumerator Tour()
        {
            const int fps = 24;
            System.IO.Directory.CreateDirectory("frames");
            for (int i = 0; i < 15*fps; i++)
            {
                if (i == 0 || i == 7*fps || i == 14*fps) Retry();
                if (i == 4*fps) Decide(LetterOutcome.Dispatched);
                if (i == 11*fps) Decide(LetterOutcome.Returned);
                float time = i/(float)fps;
                bool second = time >= 7 && time < 14;
                float t = time % 7;
                float approach = Mathf.SmoothStep(0,1,Mathf.InverseLerp(.68f,3.86f,t));
                var target = second ? new Vector3(-.13f,1.56f,-.91f) : new Vector3(.33f,1.56f,-1.36f);
                eye.position = Vector3.Lerp(Spawn,target,approach);
                eye.rotation = Quaternion.Euler(Mathf.Lerp(StartPitch,second?12:9,approach),
                    approach*(second?12:3),0);
                Advance(1f/fps);
                yield return null;
                CaptureRoom($"frames/{i:0000}.jpg", withHud:true);
            }
        }

        // The standalone development player can run without a visible swap chain.
        // Hidden windows can suppress automatic rendering and clamp window size.
        // Request each render explicitly and synchronize a single pixel. Track
        // this cost separately from the host's background frame cadence.
        System.Collections.IEnumerator Benchmark(bool fullHD)
        {
            var camera = eye.GetComponent<Camera>();
            int width = fullHD ? 1920 : 1280, height = fullHD ? 1080 : 720;
            camera.enabled = false;
            var pixel = new Texture2D(1,1,TextureFormat.RGB24,false);
            var target = RenderTexture.GetTemporary(width,height,24);
            camera.targetTexture = target;
            int vsync = QualitySettings.vSyncCount;
            int limit = Application.targetFrameRate;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            const int count = 600;
            var samples = new double[count];
            var sync = new double[count];
            var gpu = new double[count];
            var cpu = new double[count];
            var timings = new FrameTiming[1];
            try
            {
                void Draw()
                {
                    Canvas.ForceUpdateCanvases();
                    camera.Render();
                    var previous = RenderTexture.active;
                    RenderTexture.active = target;
                    pixel.ReadPixels(new Rect(width / 2,height / 2,1,1),0,0,false);
                    RenderTexture.active = previous;
                }
                for (int i = 0; i < 120; i++)
                {
                    Draw();
                    yield return null;
                }
                double last = Time.realtimeSinceStartupAsDouble;
                for (int i = 0; i < count; i++)
                {
                    double start = Time.realtimeSinceStartupAsDouble;
                    Draw(); // Render the pose and LOD completed on the prior engine tick.
                    if (i % 300 == 0) Retry();
                    if (i % 300 == 150)
                        Decide(i < 300 ? LetterOutcome.Dispatched : LetterOutcome.Returned);
                    float t = i % 300 / 300f;
                    float step = Mathf.Sin(t * Mathf.PI);
                    eye.position = Vector3.Lerp(Spawn,new Vector3(.24f,1.56f,-1.08f),step);
                    eye.rotation = Quaternion.Euler(StartPitch+step*6, 13*Mathf.Sin(t*2*Mathf.PI),0);
                    Advance(1f/60);
                    sync[i] = (Time.realtimeSinceStartupAsDouble - start)*1000;
                    FrameTimingManager.CaptureFrameTimings();
                    yield return null;
                    double now = Time.realtimeSinceStartupAsDouble;
                    samples[i] = (now-last)*1000;
                    last = now;
                    if (FrameTimingManager.GetLatestTimings(1,timings) > 0)
                    {
                        cpu[i] = timings[0].cpuFrameTime;
                        gpu[i] = timings[0].gpuFrameTime;
                    }
                }
                var data = new System.Text.StringBuilder("frame,ms,cpuMs,gpuMs,syncMs\n");
                for (int i = 0; i < count; i++)
                    data.AppendFormat(System.Globalization.CultureInfo.InvariantCulture,
                        "{0},{1:F4},{2:F4},{3:F4},{4:F4}\n", i,samples[i],cpu[i],gpu[i],sync[i]);
                Debug.Log($"VF07 measured {width}x{height} using {SystemInfo.graphicsDeviceName}, " +
                    $"{SystemInfo.processorType}, {QualitySettings.names[QualitySettings.GetQualityLevel()]}, " +
                    $"scale {UniversalRenderPipeline.asset.renderScale}, " +
                    $"allocated {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()} bytes");
                // Prove the timed camera target received the expected room.
                RenderTexture.active = target;
                var image = new Texture2D(width,height,TextureFormat.RGB24,false);
                image.ReadPixels(new Rect(0,0,width,height),0,0);
                image.Apply();
                var colors = image.GetPixels32();
                if (!System.Array.Exists(colors, c => c.r > 200 && c.g > 150) ||
                    !System.Array.Exists(colors, c => c.r < 60 && c.g < 60))
                    throw new System.InvalidOperationException("Benchmark target was blank");
                System.IO.File.WriteAllBytes("benchmark.png",image.EncodeToPNG());
                System.IO.File.WriteAllText("frames.csv", data.ToString());
                Destroy(image);
                RenderTexture.active = null;
            }
            finally
            {
                camera.targetTexture = null;
                RenderTexture.ReleaseTemporary(target);
                camera.enabled = true;
                Destroy(pixel);
                QualitySettings.vSyncCount = vsync;
                Application.targetFrameRate = limit;
            }
        }

        System.Collections.IEnumerator LodWalk()
        {
            var actor = GameObject.Find("Clerk").transform;
            var parts = actor.GetComponentsInChildren<SkinnedMeshRenderer>();
            var totals = new[] {34995,14997,9997};
            var folder = System.IO.Directory.CreateDirectory("walk").FullName;
            var csv = new System.Text.StringBuilder("frame,metres,level,triangles,x,z\n");
            int Actual()
            {
                int count = 0;
                foreach (var p in parts)
                {
                    if (!p.enabled || !p.gameObject.activeInHierarchy || !p.sharedMesh)
                        throw new System.Exception("Disabled part " + p.name);
                    count += (int)p.sharedMesh.GetIndexCount(0)/3;
                }
                if (parts.Length != 30 || count != totals[lod.Level])
                    throw new System.Exception("Unexpected clerk geometry " + count);
                return count;
            }
            void Place(float radius)
            {
                eye.position = new Vector3(actor.position.x, 1.56f, actor.position.z - radius);
                eye.LookAt(new Vector3(actor.position.x,1.39f,.60f));
            }
            // Check the same camera, pose and materials on each side of each hysteresis band.
            foreach (var pair in new[] { (near:2.72f,outer:3.1f,inner:2.4f,level:0), (near:3.63f,outer:3.94f,inner:3.2f,level:1) })
            {
                foreach (bool inside in new[]{false,true})
                {
                    Retry();
                    Place(inside ? pair.inner : pair.outer);
                    yield return null;
                    Place(pair.near);
                    yield return null;
                    if(lod.Level != pair.level + (inside ? 0 : 1)) throw new System.Exception("Band selection");
                    CaptureRoom($"band-{pair.level}-{Actual()}.png",1920,1080);
                }
            }
            Retry();
            int previous = -1;
            for (int frame=0; frame<270; frame++)
            {
                float t = frame/30f;
                float fraction = Mathf.SmoothStep(0,1,Mathf.InverseLerp(.55f,3.65f,t))
                    - Mathf.SmoothStep(0,1,Mathf.InverseLerp(5.35f,8.45f,t));
                float radius = Mathf.Lerp(3.95f,1.34f,fraction);
                Place(radius);
                Advance(1f/30);
                yield return null;
                int count = Actual();
                if (previous != lod.Level) Debug.Log($"LOD switch {frame} at {radius:F3} m to {count}");
                previous = lod.Level;
                csv.AppendLine(System.FormattableString.Invariant($"{frame},{radius:F5},{lod.Level},{count},{eye.position.x:F4},{eye.position.z:F4}"));
                CaptureRoom(System.IO.Path.Combine(folder,$"{frame:D4}.jpg"),1600,900);
                if (frame == 5 || frame == 52 || frame == 126)
                    CaptureRoom($"approach-{count}.png",1920,1080);
            }
            System.IO.File.WriteAllText("walk.csv",csv.ToString());
            Retry();
            yield return null;
            if(Actual()!=14997) throw new System.Exception("Reset LOD");
        }


        System.Collections.IEnumerator Smoke()
        {
            void Check(bool passed, string name)
            {
                if (!passed) throw new System.InvalidOperationException("VF01 failed " + name);
                Debug.Log($"VF01 {name} outcome={attempt.Outcome} position={eye.position}");
            }
            bool Fresh() => attempt.Outcome == LetterOutcome.Waiting && !paused &&
                eye.position == Spawn && eye.rotation == Quaternion.Euler(StartPitch, 0, 0);
            foreach (string view in new[] { "room", "close", "dispatch", "return", "hands-left", "hands-right", "retry" })
            {
                switch (view)
                {
                    case "room":
                        Check(Fresh(), "entry");
                        break;
                    case "close":
                        Move(new Vector3(.32f, 0, 3), new Vector2(0, StartPitch));
                        Check(Mathf.Approximately(eye.position.z, -.48f), "counter");
                        break;
                    case "dispatch":
                        Retry();
                        Pause(true);
                        Check(!Decide(LetterOutcome.Returned) && attempt.Outcome == LetterOutcome.Waiting, "paused input ignored");
                        Pause(false);
                        Check(Fresh() && Decide(LetterOutcome.Dispatched), "dispatch");
                        Check(!Decide(LetterOutcome.Dispatched) && !Decide(LetterOutcome.Returned) &&
                            attempt.Outcome == LetterOutcome.Dispatched, "repeat ignored");
                        break;
                    case "return":
                        Retry();
                        Check(Fresh() && Decide(LetterOutcome.Returned), "retry and give back");
                        Check(!Decide(LetterOutcome.Dispatched) && attempt.Outcome == LetterOutcome.Returned, "dispatch ignored");
                        break;
                    case "hands-left":
                    case "hands-right":
                        eye.position = new Vector3(view == "hands-left" ? -.16f : .8f, 1.56f, -.48f);
                        eye.LookAt(new Vector3(.32f, 1.15f, .42f));
                        break;
                    case "retry":
                        Retry();
                        Check(Fresh(), "reset");
                        break;
                }
                if (view is "dispatch" or "return")
                {
                    Advance(.52f);
                    yield return null;
                    CaptureRoom(System.IO.Path.GetFullPath($"acting-{view}.png"), withHud:true);
                    Advance(.88f);
                }
                for (int i = 0; i < 8; i++) yield return null;
                string path = System.IO.Path.GetFullPath($"vf01-{view}.png");
                CaptureRoom(path);
                CaptureRoom(System.IO.Path.GetFullPath($"hud-{view}.png"), withHud:true);
                if (view == "room")
                {
                    var withHud = System.IO.Path.GetFullPath("hud-room.png");
                    Check(new System.IO.FileInfo(withHud).Length != new System.IO.FileInfo(path).Length ||
                        !System.Linq.Enumerable.SequenceEqual(System.IO.File.ReadAllBytes(withHud), System.IO.File.ReadAllBytes(path)),
                        "HUD visible");
                    Pause(true);
                    CaptureRoom(System.IO.Path.GetFullPath("hud-pause.png"), withHud:true);
                    Pause(false);
                    CaptureRoom(System.IO.Path.GetFullPath("office.png"),1920,1080);
                    foreach (int turn in new[] { -70, 65, 165 })
                    {
                        eye.rotation = Quaternion.Euler(0, turn, 0);
                        CaptureRoom(System.IO.Path.GetFullPath($"office-{turn}.png"));
                    }
                    Retry();
                }
                Debug.Log("VF01 captured " + path);
            }
            // The development player advances Smoke manually in Update.
            // Drive this iterator here so the player also renders every pose.
            var poses = CaptureClerk();
            while (poses.MoveNext()) yield return poses.Current;
        }

        // A developer-only character inspection. Keep the gameplay camera and lighting
        // unchanged for the room views above.
        System.Collections.IEnumerator CaptureClerk()
        {
            var camera = eye.GetComponent<Camera>();
            var position = eye.position;
            var rotation = eye.rotation;
            float field = camera.fieldOfView;
            var clear = camera.clearFlags;
            var color = camera.backgroundColor;
            int mask = camera.cullingMask;
            var actor = GameObject.Find("Clerk").transform;
            var pieces = actor.GetComponentsInChildren<Transform>();
            var originalLayers = System.Array.ConvertAll(pieces, t => t.gameObject.layer);
            try
            {
                // A closer portrait in the actual room, including both hands.
                eye.position = new Vector3(.15f,1.54f,-.72f);
                eye.LookAt(new Vector3(.32f,1.355f,.74f));
                camera.fieldOfView = 39;
                yield return null;
                CaptureRoom(System.IO.Path.GetFullPath("clerk-counter.png"),1620,1080);

                // Inspect the physical mesh, materials and contact at a second distance.
                var counter = (eye.position, eye.rotation);
                eye.position = new Vector3(.06f,1.61f,-.026f);
                eye.LookAt(new Vector3(.32f,1.58f,.75f));
                camera.fieldOfView = 27;
                CaptureRoom(System.IO.Path.GetFullPath("portrait-detail.png"),1440,1200);
                eye.position = new Vector3(.225f,1.31f,-.16f);
                eye.LookAt(new Vector3(.32f,1.04f,.46f));
                camera.fieldOfView = 32;
                CaptureRoom(System.IO.Path.GetFullPath("tailoring-detail.png"),1620,900);
                eye.SetPositionAndRotation(counter.position,counter.rotation);
                camera.fieldOfView = 39;
                Advance(2.2425f);
                yield return null;
                CaptureRoom(System.IO.Path.GetFullPath("acting-half.png"),1620,1080);
                Advance(.0375f);
                yield return null;
                CaptureRoom(System.IO.Path.GetFullPath("acting-blink.png"),1620,1080);
                foreach (var choice in new[] { LetterOutcome.Dispatched, LetterOutcome.Returned })
                {
                    Retry();
                    Decide(choice);
                    Advance(.215f);
                    eye.position = new Vector3(.15f,1.54f,-.72f);
                    eye.LookAt(new Vector3(.32f,1.355f,.74f));
                    yield return null;
                    CaptureRoom(System.IO.Path.GetFullPath($"acting-{choice}-notice.png"),1620,1080);
                    Advance(1.185f);
                    yield return null;
                    CaptureRoom(System.IO.Path.GetFullPath($"acting-{choice}.png"),1620,1080);
                }
                Retry();
                // Let the skinned pose catch up with the reset face uniforms.
                yield return null;
                foreach (var part in pieces) part.gameObject.layer = 31;
                camera.cullingMask = 1 << 31;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color32(65, 88, 91, 255);
                var target = actor.position + Vector3.up * .9f;
                camera.fieldOfView = 21;
                eye.position = target + new Vector3(-2.12f,.77f,-5.06f);
                eye.LookAt(target);
                yield return null;
                CaptureRoom(System.IO.Path.GetFullPath("clerk-portrait.png"),1000,1440);

                eye.position = target + Vector3.back * 5.55f;
                eye.LookAt(target);
                foreach (int percent in new[] { 0, 25, 50, 75 })
                {
                    LetterArt.SampleClerk(percent / 100f);
                    yield return null;
                    string name = percent == 0 ? "apose" : $"bend-{percent}";
                    CaptureRoom(System.IO.Path.GetFullPath($"clerk-{name}.png"),1200,1440);
                }
                LetterArt.SampleClerk(1);
                LetterArt.Present((int)attempt.Outcome, elapsed);
                yield return null;

                camera.fieldOfView = field;
                foreach (int angle in new[] { 0, 45, 90, 180 })
                {
                    eye.position = target + Quaternion.Euler(0,angle,0) * Vector3.back * 2.35f;
                    eye.LookAt(target);
                    yield return null;
                    CaptureRoom(System.IO.Path.GetFullPath($"clerk-{angle}.png"), 800, 1200);
                }
            }
            finally
            {
                LetterArt.SampleClerk(1);
                LetterArt.Present((int)attempt.Outcome, elapsed);
                for (int i = 0; i < pieces.Length; i++) pieces[i].gameObject.layer = originalLayers[i];
                camera.fieldOfView = field;
                camera.cullingMask = mask;
                camera.clearFlags = clear;
                camera.backgroundColor = color;
                eye.SetPositionAndRotation(position,rotation);
            }
        }
#endif
    }
}
