using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;

namespace Neverwas.Study
{
    // A single presentation clock. No reference to chapter state or profiles.
    public sealed partial class Passage : MonoBehaviour
    {
        public GameObject passenger;
        public AnimationClip walk;
        public Material[] finishes;
        Camera eye;
        Transform actor, skull, chest, waist;
        DepthOfField lens;
        Vector3 home = new Vector3(-.38f,1.61f,-2.18f);
        Vector3 mark = new Vector3(.02f,1.55f,.12f);
        float time, yaw, pitch;
        bool paused, lost, silent;
        const float End = 30;
        bool Playing => !reception && time < End;
        bool Frozen => paused || lost || (evacuation && (rescuePaused || confirmDeparture || rescue.Finished));

        void Start()
        {
            eye = Camera.main;
            if (menuStudy) QualitySettings.vSyncCount=0;
            Application.targetFrameRate = menuStudy ? -1 : 60;
            eye.nearClipPlane = .035f;
            eye.farClipPlane = 50;
            eye.backgroundColor = new Color(.022f,.04f,.07f);
            eye.clearFlags = CameraClearFlags.SolidColor;
            SetLens();
            if (reception) ReceptionHall();
            else Corridor();
            if (passenger && walk)
            {
                actor = Instantiate(passenger).transform;
                var animator = actor.GetComponent<Animator>();
                if (animator) animator.enabled = false;
                if (actor.TryGetComponent<Animation>(out var legacy)) legacy.enabled = false;
                actor.GetComponentInChildren<SkinnedMeshRenderer>().sharedMaterial = finishes[0];
                Transform Bone(string id) => actor.GetComponentsInChildren<Transform>().FirstOrDefault(t => t.name == id);
                skull = Bone("Head");
                chest = Bone("Spine01");
                waist = Bone("Spine02");
            }
            if (!skull || !chest || !waist)
            {
                Debug.LogError("Passage passenger binding missing");
                if (actor) actor.gameObject.SetActive(false);
                actor = null;
            }
            if (actor) BindActing();
            if (evacuation) ResetEvacuation();
            if (reception) PrepareReception();
            InitAudio();
            Begin();
            if (!reception) SetupProbe();
            else if (evacuation) SetupEvacuationProbe();
            else
            {
                SetupReceptionProbe();
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
                if (galleryStudy && !testing && !Environment.GetCommandLineArgs().Contains("-passage-manual"))
                    StartAuto();
#endif
            }
        }

        void SetLens()
        {
            var data = studyCamera = eye.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            data.antialiasingQuality = AntialiasingQuality.High;
            var volume = gameObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 50;
            var v = volume.profile;
            v.Add<Tonemapping>().mode.Override(TonemappingMode.ACES);
            var bloom = v.Add<Bloom>();
            if(performanceStudy) studyBloom=bloom;
            bloom.intensity.Override(.22f);
            bloom.threshold.Override(1.03f);
            bloom.scatter.Override(.63f);
            v.Add<Vignette>().intensity.Override(.34f);
            var grade = v.Add<ColorAdjustments>();
            grade.saturation.Override(-13);
            grade.postExposure.Override(-.08f);
            var grain = v.Add<FilmGrain>();
            grain.intensity.Override(.16f);
            if(efficiencyStudy) studyGrain=grain;
            lens = v.Add<DepthOfField>();
            lens.mode.Override(DepthOfFieldMode.Bokeh);
            lens.aperture.Override(2.8f);
        }

        void Begin()
        {
            time = 0;
            paused = false;
            if (menuStudy)
            {
                holdPose=inspecting=false;
                ResetSample();
            }
            ResetSound();
            if (reception) ResetReception();
            else if (actor) Frame(0);
            else Handoff();
            Lock();
        }

        void Handoff()
        {
            time = End;
            Frame(time);
            lens.active = false;
            yaw = eye.transform.eulerAngles.y;
            pitch = Mathf.DeltaAngle(0,eye.transform.eulerAngles.x);
            ResetSound();
            Debug.Log("Passage control " + eye.transform.position.ToString("F3") + " " +
                eye.transform.eulerAngles.ToString("F2") + " head " + (skull ? skull.forward.ToString("F3") : "none"));
        }

        void Lock()
        {
            if (testing) return;
            bool free=Frozen || menuOpen || (evacuation && !rescueStarted);
            Cursor.visible = free;
            Cursor.lockState = free || Playing ? CursorLockMode.None : CursorLockMode.Locked;
            if(menuStudy && !free) ignoreLookThrough=Time.frameCount+1;
        }

        void OnApplicationFocus(bool focus)
        {
            if (testing || !eye) return;
            if (evacuation)
            {
                lost=!focus;
                if(lost) PauseEvacuation();
                Lock();
                PauseSound();
                return;
            }
            if (autoRunning)
            {
                if (focus) autoHadFocus=true;
                else if (benchmarking) StopAuto("Window lost focus.");
                else if (!autoHadFocus) return;
            }
            if (!focus && benchmarking) CancelBenchmark();
            lost = !focus;
            if(menuStudy)
            {
                if(lost) menuOpen=true;
                ResetSample();
            }
            Lock();
            PauseSound();
        }

        void OnApplicationPause(bool suspended)
        {
            if (!suspended || !enduranceStudy || testing) return;
            if (evacuation)
            {
                PauseEvacuation();
                Lock();
                PauseSound();
                return;
            }
            if (autoRunning) StopAuto("Application suspended.");
            else CancelBenchmark();
        }

        void Update()
        {
            if(performanceStudy && renderHeight!=Screen.height) ApplyRenderPreset();
            if (testing) return;
            if (evacuation) { UpdateEvacuation(); return; }
            if (autoRunning || autoPath!=null) { UpdateAuto(); return; }
            if (benchmarking)
            {
                if(Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.B) ||
                    (efficiencyStudy && Input.GetKeyDown(KeyCode.G)) ||
                    (flowStudy && Input.GetKeyDown(KeyCode.L)) ||
                    (enduranceStudy && Input.GetKeyDown(KeyCode.T))) CancelBenchmark();
                return;
            }
            if (Input.GetKeyDown(KeyCode.Escape)) { Application.Quit(); return; }
            if (menuStudy && lost) return;
            if (Input.GetKeyDown(KeyCode.P))
            {
                paused = !paused;
                if(menuStudy) ResetSample();
                Lock();
                PauseSound();
                return;
            }
            if (Frozen) return;
            if (menuStudy)
            {
                if (!clean) SampleMenu(Time.unscaledDeltaTime);
                if (MenuInput()) return;
            }
            if (Input.GetKeyDown(KeyCode.M)) { silent = !silent; PauseSound(); }
            if (Input.GetKeyDown(KeyCode.R)) { Begin(); return; }
            if (reception)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1)) SetDensity(0);
                if (Input.GetKeyDown(KeyCode.Alpha2)) SetDensity(12);
                if (Input.GetKeyDown(KeyCode.Alpha3)) SetDensity(36);
                if (Input.GetKeyDown(KeyCode.Alpha4)) SetDensity(72);
                if (scaleStudy && Input.GetKeyDown(KeyCode.Alpha5)) SetDensity(ScaleCount);
                if (scaleStudy && Input.GetKeyDown(KeyCode.Q)) ToggleDetail();
            }
            Tick(Min(.08f,Time.unscaledDeltaTime), Input.GetKeyDown(KeyCode.Space),
                Input.GetKeyDown(KeyCode.E), new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical")),
                menuStudy && Time.frameCount<=ignoreLookThrough ? Vector2.zero :
                new Vector2(Input.GetAxisRaw("Mouse X"),Input.GetAxisRaw("Mouse Y")));
        }

        void Tick(float dt, bool skip, bool answer, Vector2 move, Vector2 look)
        {
            if (Frozen || holdPose) return;
            if (reception)
            {
                if(menuOpen) move=look=Vector2.zero;
                WalkReception(dt,move,look);
                return;
            }
            if (Playing)
            {
                if (skip || time+dt >= End) { Handoff(); Lock(); return; }
                time += dt;
                Frame(time);
            }
            else
            {
                time += dt;
                yaw += look.x*1.65f;
                pitch = Clamp(pitch-look.y*1.65f,-75,75);
                var pose = eye.transform;
                pose.rotation = Quaternion.Euler(pitch,yaw,0);
                var step = Vector2.ClampMagnitude(move,1)*dt*1.65f;
                var p = pose.position + Quaternion.Euler(0,yaw,0)*new Vector3(step.x,0,step.y);
                if (Abs(p.z-.18f)<.53f && p.x>.06f)
                {
                    if (pose.position.x<=.06f) p.x=.06f;
                    else p.z=pose.position.z;
                }
                p.x=Clamp(p.x,-.91f,.91f);
                p.z=Clamp(p.z,-5.4f,12.4f);
                pose.position=p;
                if (answer && CanAnswer) Answer();
                Perform(time);
            }
            SoundTick();
        }

        static float Ease(float a, float b, float t) => SmoothStep(0,1,InverseLerp(a,b,t));
        static Vector3 V(float x,float y,float z) => new Vector3(x,y,z);

        void Frame(float t)
        {
            Perform(t);
            float z=Travel(t);
            var face=V(.59f,1.65f,.11f+z);
            lens.active = t < 25;
            void Shot(Vector3 from, Vector3 at, float fov, Vector3 focus, float focal)
            {
                eye.transform.SetPositionAndRotation(from,Quaternion.LookRotation(at-from));
                eye.fieldOfView=fov;
                lens.focusDistance.Override(Vector3.Distance(from,focus));
                lens.focalLength.Override(focal);
            }
            if (t<4.6f)
                Shot(V(-.32f,1.14f,-3.2f+t*.43f),V(.13f,1.37f,5),49,face,34);
            else if (t<10.45f)
                Shot(V(-.19f+.045f*(t-4.6f),1.58f,-1.38f+.52f*z),face+V(.035f+.255f*Ease(6,7.4f,t),-.10f,0),31,face,54);
            else if (t<14.2f)
                Shot(V(.28f+t*.025f,1.48f,-.6f),V(1.24f,1.51f,.015f),24,V(1.24f,1.51f,0),50);
            else if (t<20)
                Shot(V(-.19f+.08f*(t-14.2f),1.43f,-1.21f),V(.83f,1.49f,.13f),32,face,45);
            else if (t<25)
                Shot(V(.96f-.05f*(t-20),1.655f,-.88f),V(.695f,1.63f,.08f),29,face,47);
            else
                Shot(home+V(0,0,-.4f*(1-Ease(25,30,t))),mark,57,face,35);
        }
    }
}
