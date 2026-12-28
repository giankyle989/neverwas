#if UNITY_EDITOR
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Neverwas.Tests
{
    public sealed class ReceptionPerformanceTests
    {
        const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;
        MonoBehaviour game;
        Camera eye;
        int sync, cap;
        bool probes, background;
        float scale, distance;
        object filter;

        Transform Guest(int id) => game.transform.Find("Guest "+id);
        SkinnedMeshRenderer Skin(int id) => Guest(id).GetComponentInChildren<SkinnedMeshRenderer>();
        T Read<T>(string field) => (T)game.GetType().GetField(field,Instance).GetValue(game);
        void Call(string method,params object[] args) => game.GetType().GetMethod(method,Instance).Invoke(game,args);
        void Step(float seconds, Vector2 move) => Call("Tick",seconds,false,false,move,Vector2.zero);

        // The test assembly has no URP package reference. Inspect the live asset directly.
        static T Pipeline<T>(string property)
        {
            var asset=GraphicsSettings.currentRenderPipeline;
            return (T)asset.GetType().GetProperty(property).GetValue(asset);
        }

        bool Occlusion()
        {
            var feature=Read<Object>("occlusion");
            return (bool)feature.GetType().GetProperty("isActive").GetValue(feature);
        }

        [UnitySetUp]
        public IEnumerator Load()
        {
            sync=QualitySettings.vSyncCount;
            cap=Application.targetFrameRate;
            probes=QualitySettings.realtimeReflectionProbes;
            background=Application.runInBackground;
            scale=Pipeline<float>("renderScale");
            distance=Pipeline<float>("shadowDistance");
            filter=Pipeline<object>("upscalingFilter");
            var type=System.Type.GetType("Neverwas.Study.Passage, Assembly-CSharp",true);
            var preview=type.GetField("previewPerformance",BindingFlags.NonPublic | BindingFlags.Static);
            preview.SetValue(null,true);
            try
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Neverwas/Passage/Passage.unity",
                    new LoadSceneParameters(LoadSceneMode.Single));
                yield return null;
            }
            finally { preview.SetValue(null,false); }
            game=(MonoBehaviour)GameObject.Find("Passage 03").GetComponent(type);
            eye=Camera.main;
            Call("OnApplicationFocus",true);
            Call("Begin");
            Assert.AreEqual(2,Read<int>("detailIndex"));
            Assert.AreEqual(150,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
        }

        [TearDown]
        public void Restore()
        {
            if(game) game.enabled=false;
        }

        [UnityTest]
        public IEnumerator SwitchingDuringHeldBlinkKeepsTheRetainedFaceUntilReset()
        {
            Call("SetMenu",false);
            // Update can advance the walker between UnitySetUp and this frame.
            Call("Begin");
            Assert.AreEqual(0f,Read<float>("time"));
            var speaker=Skin(0);
            var start=eye.transform.position;
            var walker=Guest(10);
            var origin=walker.position;
            void View(float metres)
            {
                eye.transform.position=Guest(0).position+new Vector3(0,1.5f,-metres);
                Call("PoseReception");
            }
            // Begin inside the close tier, then back into its exit margin.
            Call("Tour",3.215f);
            eye.transform.rotation=Quaternion.identity;
            View(2.2f);
            var compact=speaker.sharedMesh;
            View(2.65f);
            Assert.AreSame(compact,speaker.sharedMesh);
            var pose=walker.position;
            Assert.AreNotEqual(origin,pose);
            var view=eye.transform.position;
            var block=new MaterialPropertyBlock();
            speaker.GetPropertyBlock(block);
            var coat=block.GetVector("_ReceptionCoat");
            Assert.AreNotEqual(Vector4.zero,coat);
            Call("SetHold",true);
            foreach(int detail in new[]{3,0,1,2})
            {
                Call("ToggleDetail");
                Step(1,Vector2.up);
                Assert.AreEqual(detail,Read<int>("detailIndex"));
                Assert.AreEqual(view,eye.transform.position);
                Assert.AreEqual(pose,walker.position);
                var mesh=speaker.sharedMesh;
                if(detail==0) Assert.Less(mesh.vertexCount,compact.vertexCount);
                else Assert.AreSame(compact,mesh);
                int blink=mesh.GetBlendShapeIndex("Close lids");
                Assert.GreaterOrEqual(blink,0);
                Assert.Greater(speaker.GetBlendShapeWeight(blink),95);
                speaker.GetPropertyBlock(block);
                Assert.Greater(block.GetVector("_Gaze").z,.95f);
                Assert.AreEqual(coat,block.GetVector("_ReceptionCoat"));
            }
            Call("Begin");
            Assert.IsFalse(Read<bool>("holdPose"));
            Assert.AreEqual(0f,Read<float>("time"));
            Assert.AreEqual(start,eye.transform.position);
            Assert.AreEqual(origin,walker.position);
            Assert.AreEqual(57,eye.fieldOfView);
            View(2.65f);
            Assert.AreNotSame(compact,speaker.sharedMesh);
            yield return null;
        }

        [UnityTest]
        public IEnumerator FarTierKeepsContactsAndReferenceRestoresCasting()
        {
            var pool=game.GetComponentsInChildren<SkinnedMeshRenderer>();
            var speaker=Skin(0);
            var middle=speaker.sharedMesh;
            void View(float metres)
            {
                eye.transform.position=Guest(0).position+new Vector3(0,1.5f,-metres);
                Call("PoseReception");
            }
            View(7.4f);
            Assert.AreSame(middle,speaker.sharedMesh);
            View(7.6f);
            var far=speaker.sharedMesh;
            Assert.Greater(far.GetIndexCount(0),0u);
            Assert.Less(far.vertexCount,middle.vertexCount);
            View(7);
            Assert.AreSame(far,speaker.sharedMesh);
            View(6.6f);
            Assert.AreSame(middle,speaker.sharedMesh);
            Call("Begin");
            var distant=Skin(149);
            Assert.AreEqual(ShadowCastingMode.Off,distant.shadowCastingMode);
            Call("SetDetail",0);
            Assert.AreSame(middle,distant.sharedMesh);
            Assert.AreEqual(ShadowCastingMode.On,distant.shadowCastingMode);
            Call("SetDensity",12);
            Call("SetDetail",1);
            Call("SetDensity",150);
            CollectionAssert.AreEquivalent(pool,game.GetComponentsInChildren<SkinnedMeshRenderer>());
            Assert.AreSame(far,distant.sharedMesh);
            Assert.AreEqual(ShadowCastingMode.Off,distant.shadowCastingMode);
            for(int i=0;i<150;i++)
            {
                Assert.IsTrue(Skin(i).enabled);
                var contact=Guest(i).Find("Contact").GetComponent<MeshRenderer>();
                Assert.IsTrue(contact.enabled && contact.gameObject.activeInHierarchy);
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator FocusLossRestoresWalkAndDisableRestoresRendering()
        {
            float balanced=Pipeline<float>("renderScale");
            Assert.That(balanced,Is.InRange(.75f,.85f));
            Assert.IsFalse(Occlusion());
            Call("SetDetail",1);
            Assert.AreEqual(1f,Pipeline<float>("renderScale"));
            Assert.IsFalse(Occlusion());
            Call("SetDensity",12);
            Call("SetDetail",3);
            float speed=Pipeline<float>("renderScale");
            Assert.That(speed,Is.InRange(.5f,.667f));
            Call("SetMenu",false);
            Step(.8f,Vector2.up);
            Call("SetMenu",true);
            var position=eye.transform.position;
            var walker=Guest(10).position;
            float time=Read<float>("time");
            Call("StartBenchmark");
            Assert.IsNotNull(Read<Coroutine>("benchmark"));
            Assert.AreEqual(150,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
            Assert.AreEqual(0,Read<int>("detailIndex"));
            Assert.AreEqual(1f,Pipeline<float>("renderScale"));
            Assert.IsTrue(Occlusion());
            Assert.AreEqual(distance,Pipeline<float>("shadowDistance"));
            Call("OnApplicationFocus",false);
            yield return null;
            Assert.IsNull(Read<Coroutine>("benchmark"));
            Assert.IsNull(Read<string>("benchmarkFile"));
            Assert.AreEqual(12,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
            Assert.AreEqual(3,Read<int>("detailIndex"));
            Assert.AreEqual(speed,Pipeline<float>("renderScale"));
            Assert.AreEqual(position,eye.transform.position);
            Assert.AreEqual(walker,Guest(10).position);
            Assert.AreEqual(time,Read<float>("time"));
            Call("OnApplicationFocus",true);
            game.enabled=false;
            Assert.AreEqual(scale,Pipeline<float>("renderScale"));
            Assert.AreEqual(filter,Pipeline<object>("upscalingFilter"));
            Assert.AreEqual(distance,Pipeline<float>("shadowDistance"));
            Assert.IsTrue(Occlusion());
            Assert.AreEqual(sync,QualitySettings.vSyncCount);
            Assert.AreEqual(cap,Application.targetFrameRate);
            Assert.AreEqual(probes,QualitySettings.realtimeReflectionProbes);
            Assert.AreEqual(background,Application.runInBackground);
            game.enabled=true;
            Assert.AreEqual(speed,Pipeline<float>("renderScale"));
            Assert.IsFalse(Occlusion());
        }
    }
}
#endif
