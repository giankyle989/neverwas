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
    public sealed class ReceptionEfficiencyTests
    {
        const BindingFlags Instance=BindingFlags.NonPublic | BindingFlags.Instance;
        MonoBehaviour game;
        Camera eye;
        float priorScale,priorDistance;

        Transform Guest(int id) => game.transform.Find("Guest "+id);
        SkinnedMeshRenderer Skin(int id) => Guest(id).GetComponentInChildren<SkinnedMeshRenderer>();
        T Read<T>(string field) => (T)game.GetType().GetField(field,Instance).GetValue(game);
        void Call(string name,params object[] args) => game.GetType().GetMethod(name,Instance).Invoke(game,args);
        void Step(float dt) => Call("Tick",dt,false,false,Vector2.up,Vector2.right);

        static float Pipeline(string name)
        {
            var asset=GraphicsSettings.currentRenderPipeline;
            return (float)asset.GetType().GetProperty(name).GetValue(asset);
        }

        [UnitySetUp]
        public IEnumerator Load()
        {
            priorScale=Pipeline("renderScale");
            priorDistance=Pipeline("shadowDistance");
            var type=System.Type.GetType("Neverwas.Study.Passage, Assembly-CSharp",true);
            var preview=type.GetField("previewEfficiency",BindingFlags.NonPublic | BindingFlags.Static);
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
            Assert.IsTrue(Read<bool>("menuOpen"));
            Assert.AreEqual(2,Read<int>("detailIndex"));
            Assert.AreEqual(150,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
            Assert.That(Pipeline("renderScale"),Is.InRange(.75f,.85f));
        }

        [TearDown]
        public void Restore()
        {
            if(game) game.enabled=false;
        }

        Mesh View(float distance)
        {
            eye.transform.SetPositionAndRotation(Guest(0).position+new Vector3(0,1.5f,-distance),Quaternion.identity);
            Call("PoseReception");
            return Skin(0).sharedMesh;
        }

        [UnityTest]
        public IEnumerator ReferenceMatches07NativeAndNativeReducesAllDistancesAtFullScale()
        {
            var gallery=game.transform.Find("Reception gallery");
            var points=System.Array.FindAll(gallery.GetComponentsInChildren<Light>(),l=>l.type==LightType.Point);
            Assert.IsNotEmpty(points);
            Call("SetDetail",0);
            // Recorded in the 07 player. Comparing against DetailMesh itself would miss a wrong mapping.
            Assert.AreEqual(1f,Pipeline("renderScale"));
            Assert.AreEqual(10f,Pipeline("shadowDistance"));
            Assert.IsTrue(System.Array.TrueForAll(points,l=>l.enabled));
            // The recorded total excludes separately drawn portlight discs.
            uint triangles=0;
            foreach(var filter in gallery.GetComponentsInChildren<MeshFilter>())
                if(filter.name.Contains(" / ")) triangles+=filter.sharedMesh.GetIndexCount(0)/3;
            Assert.AreEqual(242900u,triangles);
            var reference=new[]{View(2),View(5),View(10),View(15)};
            CollectionAssert.AreEqual(new[]{30609,5614,1760,1760},System.Array.ConvertAll(reference,m=>m.vertexCount));
            Assert.AreSame(reference[2],reference[3]);
            View(10);
            Assert.AreEqual(ShadowCastingMode.On,Skin(0).shadowCastingMode);

            Call("SetDetail",1);
            Assert.AreEqual(1f,Pipeline("renderScale"));
            Assert.Less(Pipeline("shadowDistance"),10f);
            Assert.AreEqual(ShadowCastingMode.Off,Skin(0).shadowCastingMode);
            Assert.IsTrue(System.Array.TrueForAll(points,l=>!l.enabled));
            var reduced=new[]{View(2),View(5),View(10),View(15)};
            for(int i=0;i<reduced.Length;i++)
            {
                Assert.Greater(reduced[i].GetIndexCount(0),0u);
                Assert.Less(reduced[i].vertexCount,reference[i].vertexCount);
                if(i>0) Assert.Less(reduced[i].vertexCount,reduced[i-1].vertexCount);
            }
            Assert.AreSame(reduced[3],View(13));
            Assert.AreSame(reduced[2],View(12));
            Assert.AreSame(reduced[2],View(13));
            for(int i=0;i<150;i++)
            {
                var contact=Guest(i).Find("Contact").GetComponent<MeshRenderer>();
                Assert.IsTrue(contact.enabled && contact.gameObject.activeInHierarchy);
            }
            Call("SetDetail",0);
            Assert.AreSame(reference[2],View(10));
            Assert.AreEqual(ShadowCastingMode.On,Skin(0).shadowCastingMode);
            Assert.IsTrue(System.Array.TrueForAll(points,l=>l.enabled));
            yield return null;
        }

        [UnityTest]
        public IEnumerator HeldSwitchKeepsBlinkAndCoatUntilResetClearsTheDistanceHistory()
        {
            Call("Begin");
            var home=eye.transform.position;
            var start=Guest(10).position;
            Call("Tour",3.215f);
            var near=View(2.2f);
            Assert.AreSame(near,View(2.65f));
            var speaker=Skin(0);
            var walker=Guest(10).position;
            var view=eye.transform.position;
            var block=new MaterialPropertyBlock();
            speaker.GetPropertyBlock(block);
            var coat=block.GetVector("_ReceptionCoat");
            Assert.AreNotEqual(Vector4.zero,coat);
            Call("SetHold",true);
            foreach(int preset in new[]{3,0,1,2})
            {
                Call("ToggleDetail");
                Step(1);
                Assert.AreEqual(preset,Read<int>("detailIndex"));
                Assert.AreEqual(view,eye.transform.position);
                Assert.AreEqual(walker,Guest(10).position);
                var mesh=speaker.sharedMesh;
                if(preset==0) Assert.AreEqual(30609,mesh.vertexCount);
                else Assert.AreSame(near,mesh);
                int blink=mesh.GetBlendShapeIndex("Close lids");
                Assert.GreaterOrEqual(blink,0);
                var delta=new Vector3[mesh.vertexCount];
                mesh.GetBlendShapeFrameVertices(blink,0,delta,null,null);
                Assert.IsTrue(System.Array.Exists(delta,d=>d.sqrMagnitude>0));
                Assert.Greater(speaker.GetBlendShapeWeight(blink),95);
                speaker.GetPropertyBlock(block);
                Assert.Greater(block.GetVector("_Gaze").z,.95f);
                Assert.AreEqual(coat,block.GetVector("_ReceptionCoat"));
            }
            Call("Begin");
            Assert.IsFalse(Read<bool>("holdPose"));
            Assert.AreEqual(0f,Read<float>("time"));
            Assert.AreEqual(home,eye.transform.position);
            Assert.AreEqual(start,Guest(10).position);
            Assert.AreNotSame(near,View(2.65f));
            yield return null;
        }

        [UnityTest]
        public IEnumerator ProfileAndBenchmarkCancellationRestoreTheWalkAndOriginalCameraEffects()
        {
            Call("SetDetail",3);
            float speed=Pipeline("renderScale");
            Assert.That(speed,Is.InRange(.5f,.667f));
            Call("SetDensity",12);
            var home=eye.transform.position;
            Step(.5f);
            Assert.AreEqual(home,eye.transform.position);
            Call("SetMenu",false);
            Step(.8f);
            var view=eye.transform.position;
            Assert.AreNotEqual(home,view);
            var facing=eye.transform.rotation;
            var walker=Guest(10).position;
            float instant=Read<float>("time");
            Call("StartProfile");
            Assert.IsNull(Read<Coroutine>("benchmark"));
            Call("SetMenu",true);
            Call("CloseUp");
            Assert.Less(eye.fieldOfView,57);
            Call("StartProfile");
            Assert.IsNull(Read<Coroutine>("benchmark"));
            Call("CloseUp");
            Assert.AreEqual(view,eye.transform.position);

            // A hardcoded return to both effects on would pass with the default camera.
            var data=eye.GetComponent("UniversalAdditionalCameraData");
            var shadows=data.GetType().GetProperty("renderShadows");
            var post=data.GetType().GetProperty("renderPostProcessing");
            foreach(var (run,loseFocus) in new[]{("StartProfile",true),("StartBenchmark",false),("StartProfile",false)})
            {
                bool profile=run=="StartProfile";
                shadows.SetValue(data,!profile);
                post.SetValue(data,!profile);
                Call(run);
                Assert.IsNotNull(Read<Coroutine>("benchmark"));
                Assert.AreEqual(profile?1:0,Read<int>("detailIndex"));
                Assert.AreEqual(1f,Pipeline("renderScale"));
                Assert.AreEqual(150,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
                Assert.AreEqual(true,shadows.GetValue(data));
                Assert.AreEqual(true,post.GetValue(data));
                if(loseFocus) Call("OnApplicationFocus",false);
                else Call("CancelBenchmark");
                Assert.IsNull(Read<Coroutine>("benchmark"));
                Assert.IsNull(Read<string>("benchmarkFile"));
                Assert.AreEqual(!profile,shadows.GetValue(data));
                Assert.AreEqual(!profile,post.GetValue(data));
                Assert.IsTrue(Read<bool>("menuOpen"));
                Assert.AreEqual(3,Read<int>("detailIndex"));
                Assert.AreEqual(speed,Pipeline("renderScale"));
                Assert.AreEqual(12,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
                Assert.AreEqual(instant,Read<float>("time"));
                Assert.AreEqual(walker,Guest(10).position);
                Assert.AreEqual(view,eye.transform.position);
                Assert.Less(Quaternion.Angle(facing,eye.transform.rotation),.05f);
                Call("OnApplicationFocus",true);
            }
            shadows.SetValue(data,true);
            post.SetValue(data,true);
            game.enabled=false;
            Assert.AreEqual(priorScale,Pipeline("renderScale"));
            Assert.AreEqual(priorDistance,Pipeline("shadowDistance"));
            game.enabled=true;
            Assert.AreEqual(speed,Pipeline("renderScale"));
            yield return null;
        }
    }
}
#endif
