#if UNITY_EDITOR
using System;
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
    public sealed class ReceptionGalleryTests
    {
        const BindingFlags Instance=BindingFlags.NonPublic | BindingFlags.Instance;
        static Type Study => Type.GetType("Neverwas.Study.Passage, Assembly-CSharp",true);
        MonoBehaviour game;
        Camera eye;

        void Call(string name,params object[] args) => Study.GetMethod(name,Instance).Invoke(game,args);
        T Read<T>(string name) => (T)Study.GetField(name,Instance).GetValue(game);
        void Step() => Call("Tick",.25f,false,false,Vector2.up,Vector2.right);
        Component CameraData => eye.GetComponent("UniversalAdditionalCameraData");
        // Construction templates in the startup cache are destroyed at frame end.
        // Query the live hierarchy independently, including disabled portlights.
        MeshRenderer[] HallSurfaces() =>
            game.transform.Find("Reception gallery").GetComponentsInChildren<MeshRenderer>(true);

        void CheckPriming(bool expected)
        {
            var data=CameraData;
            var renderer=data.GetType().GetProperty("scriptableRenderer").GetValue(data);
            var mode=renderer.GetType().GetProperty("depthPrimingMode").GetValue(renderer);
            Assert.AreEqual(expected?"Forced":"Disabled",mode.ToString());
        }

        float Scale
        {
            get
            {
                var pipeline=GraphicsSettings.currentRenderPipeline;
                return (float)pipeline.GetType().GetProperty("renderScale").GetValue(pipeline);
            }
        }

        [UnitySetUp]
        public IEnumerator Load()
        {
            var preview=Study.GetField("previewGallery",BindingFlags.NonPublic | BindingFlags.Static);
            preview.SetValue(null,true);
            try
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Neverwas/Passage/Passage.unity",
                    new LoadSceneParameters(LoadSceneMode.Single));
                yield return null;
            }
            finally { preview.SetValue(null,false); }
            game=(MonoBehaviour)GameObject.Find("Passage 03").GetComponent(Study);
            eye=Camera.main;
            Call("OnApplicationFocus",true);
            Assert.IsTrue(Read<bool>("menuOpen"));
            Assert.AreEqual(1,Read<int>("detailIndex"));
            Assert.AreEqual(1f,Scale);
            CheckPriming(true);
            Assert.AreEqual(150,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
        }

        [TearDown]
        public void Restore()
        {
            if(game) game.enabled=false;
        }

        [UnityTest]
        public IEnumerator HeldReferenceAndNativePreserveAllWalkersAndReturnToTheSameView()
        {
            Call("Begin");
            Step();
            var entry=eye.transform.position;
            Call("CloseUp");
            var shot=new Pose(eye.transform.position,eye.transform.rotation);
            var guests=new Transform[150];
            for(int i=0;i<guests.Length;i++) guests[i]=game.transform.Find("Guest "+i);
            var skins=Array.ConvertAll(guests,g=>g.GetComponentInChildren<SkinnedMeshRenderer>());
            var bodies=Array.ConvertAll(skins,s=>s.sharedMesh);
            var at=Array.ConvertAll(guests,g=>g.position);
            var hall=Array.Find(HallSurfaces(),
                r=>r.sharedMaterial.IsKeywordEnabled("PASSAGE_GALLERY"));
            Assert.IsNotNull(hall);
            Assert.AreEqual(25966,bodies[0].vertexCount);
            Assert.AreEqual(8,bodies[0].blendShapeCount);
            foreach(string start in new[]{"StartBenchmark","StartProfile","StartLong","StartStress"})
            {
                Call(start);
                Assert.IsNull(Read<Coroutine>("benchmark"),start);
            }
            foreach(int preset in new[]{0,1,0,1})
            {
                Call("SetDetail",preset);
                Step();
                string variant=preset==0?"PASSAGE_TUNED":"PASSAGE_GALLERY";
                Assert.AreEqual(preset,Read<int>("detailIndex"));
                Assert.AreEqual(1f,Scale);
                CheckPriming(preset!=0);
                Assert.IsTrue(hall.sharedMaterial.IsKeywordEnabled(variant));
                Assert.IsTrue(skins[0].sharedMaterial.IsKeywordEnabled(variant+"_CLOSE"));
                Assert.AreEqual(4.6f,Read<float>("time"));
                Assert.AreEqual(shot.position,eye.transform.position);
                Assert.Less(Quaternion.Angle(shot.rotation,eye.transform.rotation),.1f);
                Assert.AreEqual(36f,eye.fieldOfView,.001f);
                for(int i=0;i<guests.Length;i++)
                {
                    Assert.AreEqual(at[i],guests[i].position);
                    Assert.AreSame(bodies[i],skins[i].sharedMesh);
                    Assert.IsTrue(skins[i].enabled && skins[i].gameObject.activeInHierarchy);
                    Assert.IsTrue(guests[i].Find("Contact").GetComponent<MeshRenderer>().enabled);
                }
            }
            Call("CloseUp");
            Assert.AreEqual(.25f,Read<float>("time"));
            Assert.AreEqual(entry,eye.transform.position);
            foreach(int preset in new[]{0,1})
            {
                Call("SetDetail",preset);
                var before=Array.ConvertAll(guests,g=>g.position);
                Step();
                for(int i=0;i<guests.Length;i++)
                    Assert.Greater(Vector3.Distance(before[i],guests[i].position),.01f,"Guest "+i);
            }
            yield break;
        }

        [UnityTest]
        public IEnumerator CancellingProfileRestoresReferenceAndNativeDepthPriming()
        {
            var profiles=(string[])Study.GetProperty("Profiles",Instance).GetValue(game);
            Assert.AreEqual("Native",profiles[0]);
            Assert.AreEqual("Unprimed",profiles[1]);
            foreach(int preset in new[]{0,1,2,3})
            {
                Call("SetDetail",preset);
                CheckPriming(preset!=0);
                Call("StartProfile");
                Assert.IsNotNull(Read<Coroutine>("benchmark"));
                CheckPriming(true);
                // Cancel F2 during Native. F3 must recover even though the
                // diagnostic left the preset index unchanged during Unprimed.
                if(preset!=0)
                {
                    Call("ConfigureProfile",CameraData,profiles[1]);
                    CheckPriming(false);
                }
                Call("CancelBenchmark");
                Assert.AreEqual(preset,Read<int>("detailIndex"));
                Assert.IsNull(Read<string>("benchmarkFile"));
                CheckPriming(preset!=0);
            }
            game.enabled=false;
            CheckPriming(false);
            game.enabled=true;
            CheckPriming(true);
            yield break;
        }

        [UnityTest]
        public IEnumerator FocusLossDuringEachOverrideRestoresTheSelectedWalkAndRenderer()
        {
            Call("SetDetail",3);
            Call("SetDensity",12);
            Step();
            float scale=Scale;
            Assert.Less(scale,1f);
            var guest=game.transform.Find("Guest 0");
            var start=guest.position;
            var data=CameraData;
            var bloom=Read<object>("studyBloom");
            var surfaces=HallSurfaces();
            var hall=Array.Find(surfaces,r=>r.sharedMaterial.IsKeywordEnabled("PASSAGE_GALLERY"));
            Assert.IsNotNull(hall);
            void Check(string mode)
            {
                Assert.AreEqual(mode!="NoShadows",data.GetType().GetProperty("renderShadows").GetValue(data));
                Assert.AreEqual(mode!="NoPost",data.GetType().GetProperty("renderPostProcessing").GetValue(data));
                Assert.AreEqual(mode!="NoBloom",bloom.GetType().GetField("active").GetValue(bloom));
                Assert.AreEqual(mode=="ReferenceCrowd",Read<bool>("referenceCrowd"));
                var current=HallSurfaces();
                CollectionAssert.AreEquivalent(surfaces,current);
                foreach(var surface in current)
                    Assert.AreEqual(mode!="NoHall",surface.enabled,surface.name);
                Assert.IsTrue(hall.sharedMaterial.IsKeywordEnabled(mode=="ReferenceHall"?"PASSAGE_TUNED":"PASSAGE_GALLERY"));
                CheckPriming(mode!="Unprimed");
            }

            foreach(string mode in new[]{"NoHall","ReferenceHall","ReferenceCrowd","NoBloom","NoShadows","NoPost","Unprimed"})
            {
                Call("StartProfile");
                Assert.IsNotNull(Read<Coroutine>("benchmark"));
                Assert.AreEqual(1f,Scale);
                // Advance to the diagnostic switch without waiting through every timed route.
                Call("ConfigureProfile",data,mode);
                Call("SetDensity",150);
                Check(mode);
                Call("OnApplicationFocus",false);
                Assert.IsNull(Read<Coroutine>("benchmark"));
                Assert.IsNull(Read<string>("benchmarkFile"));
                StringAssert.Contains("cancelled",Read<string>("benchmarkSummary"));
                Assert.AreEqual(3,Read<int>("detailIndex"));
                Assert.AreEqual(scale,Scale);
                Assert.AreEqual(.25f,Read<float>("time"));
                Assert.AreEqual(start,guest.position);
                Assert.AreEqual(12,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
                Check("Native");
                Call("OnApplicationFocus",true);
            }
            yield break;
        }
    }

    public sealed class ReceptionGalleryTimingTests
    {
        [Test]
        public void InvalidDelayedGpuReportsStayOutOfTheMeanAndAppearInTheAudit()
        {
            var study=Type.GetType("Neverwas.Study.Passage, Assembly-CSharp",true);
            var costs=study.GetNestedType("FrameCosts",BindingFlags.NonPublic);
            var capture=Activator.CreateInstance(costs,1,false);
            var rows=(Array)costs.GetField("totals",BindingFlags.NonPublic | BindingFlags.Instance).GetValue(capture);
            var row=rows.GetValue(0);
            void Feed(string channel,params double[] readings)
            {
                var field=row.GetType().GetField(channel);
                var mean=field.GetValue(row);
                foreach(double ms in readings) mean.GetType().GetMethod("Add").Invoke(mean,new object[]{ms});
                field.SetValue(row,mean);
                rows.SetValue(row,0);
            }
            string Summary(bool audit) => (string)costs.GetMethod("Summary").Invoke(capture,new object[]{0,audit});

            Feed("cpu",30,50);
            Feed("gpu",20226689155.888,double.NaN,double.PositiveInfinity,-1,0,20000.001);
            Assert.AreEqual(",40.000,2,N/A,0,N/A,0,N/A,0,0,0,0,6",Summary(true));
            Feed("gpu",12,18,20000);
            const string columns=",40.000,2,N/A,0,N/A,0,6676.667,3";
            Assert.AreEqual(columns+",0,0,0,6",Summary(true));
            Assert.AreEqual(columns,Summary(false));
        }
    }
}
#endif
