#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Neverwas.Tests
{
    public sealed class ReceptionFinishTests
    {
        const BindingFlags Instance=BindingFlags.NonPublic | BindingFlags.Instance;
        static Type Study => Type.GetType("Neverwas.Study.Passage, Assembly-CSharp",true);
        MonoBehaviour game;
        Camera eye;
        readonly Transform[] guests=new Transform[150];
        MeshRenderer hall;

        void Call(string name,params object[] args) => Study.GetMethod(name,Instance).Invoke(game,args);
        T Read<T>(string name) => (T)Study.GetField(name,Instance).GetValue(game);
        T Property<T>(string name) => (T)Study.GetProperty(name,Instance).GetValue(game);
        float Scale => (float)GraphicsSettings.currentRenderPipeline.GetType()
            .GetProperty("renderScale").GetValue(GraphicsSettings.currentRenderPipeline);

        [UnitySetUp]
        public IEnumerator Load()
        {
            var preview=Study.GetField("previewFinish",BindingFlags.NonPublic | BindingFlags.Static);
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
            Assert.IsFalse(Read<bool>("autoRunning"));
            Assert.AreEqual(1,Read<int>("detailIndex"));
            Assert.AreEqual(1f,Scale);
            for(int i=0;i<guests.Length;i++) guests[i]=game.transform.Find("Guest "+i);
            hall=Array.Find(game.transform.Find("Reception gallery").GetComponentsInChildren<MeshRenderer>(),
                r=>r.sharedMaterial.IsKeywordEnabled("PASSAGE_FINISH"));
            Assert.IsNotNull(hall);
        }

        [TearDown]
        public void Restore()
        {
            if(game) game.enabled=false;
        }

        // A disabled per-guest draw is safe only when the batch has exactly one
        // replacement at the current position, orientation and scale of each shoe mark.
        void Contacts(int count,bool batch)
        {
            Assert.AreEqual(count,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
            var layer=Read<MeshRenderer>("contactBatch");
            Assert.AreEqual(batch && count>0,layer.enabled && layer.gameObject.activeInHierarchy && !layer.forceRenderingOff);
            if(count==0) return;
            var marks=layer.GetComponent<MeshFilter>().sharedMesh;
            var matrices=layer.sharedMaterial.GetMatrixArray("_ShoeMatrices");
            var single=guests[0].Find("Contact").GetComponent<MeshFilter>().sharedMesh;
            if(batch)
            {
                Assert.AreEqual(single.GetIndexCount(0)*(uint)count,marks.GetIndexCount(0));
                Assert.GreaterOrEqual(matrices.Length,count);
            }
            for(int i=0;i<count;i++)
            {
                var contact=guests[i].Find("Contact").GetComponent<MeshRenderer>();
                Assert.AreEqual(!batch,contact.enabled && contact.gameObject.activeInHierarchy && !contact.forceRenderingOff,"Guest "+i);
                if(batch) Assert.AreEqual(contact.transform.localToWorldMatrix,matrices[i],"Guest "+i);
            }
        }

        [UnityTest]
        public IEnumerator ReferenceAndNativeKeepTheHeldFaceShadowCastersAndMovingContacts()
        {
            Call("CloseUp");
            var shot=new Pose(eye.transform.position,eye.transform.rotation);
            var skins=Array.ConvertAll(guests,g=>g.GetComponentInChildren<SkinnedMeshRenderer>());
            var meshes=Array.ConvertAll(skins,s=>s.sharedMesh);
            var shadows=Array.ConvertAll(skins,s=>s.shadowCastingMode);
            var held=Array.ConvertAll(guests,g=>g.position);
            Assert.AreEqual(25966,meshes[0].vertexCount);
            Assert.AreEqual(8,meshes[0].blendShapeCount);
            foreach(int preset in new[]{0,1,2,3,0,1})
            {
                Call("SetDetail",preset);
                Assert.AreEqual(preset,Read<int>("detailIndex"));
                float t=Mathf.InverseLerp(720,1080,Screen.height);
                Assert.AreEqual(preset<2?1f:preset==2?Mathf.Lerp(.85f,.75f,t):Mathf.Lerp(2f/3f,.5f,t),Scale,.0001f);
                string keyword=preset==0?"PASSAGE_GALLERY":"PASSAGE_FINISH";
                Assert.IsTrue(hall.sharedMaterial.IsKeywordEnabled(keyword));
                Assert.IsTrue(skins[0].sharedMaterial.IsKeywordEnabled(keyword+"_CLOSE"));
                Assert.IsTrue(skins[0].sharedMaterials[1].GetShaderPassEnabled("ShadowCaster"));
                Assert.IsTrue(Property<bool>("Primed"));
                Assert.AreEqual(4.6f,Read<float>("time"));
                Assert.AreEqual(shot.position,eye.transform.position);
                Assert.Less(Quaternion.Angle(shot.rotation,eye.transform.rotation),.1f);
                Assert.AreEqual(36f,eye.fieldOfView,.001f);
                for(int i=0;i<150;i++)
                {
                    Assert.AreEqual(held[i],guests[i].position);
                    Assert.AreSame(meshes[i],skins[i].sharedMesh);
                    Assert.AreEqual(shadows[i],skins[i].shadowCastingMode);
                    Assert.IsTrue(skins[i].enabled && !skins[i].forceRenderingOff);
                }
                Contacts(150,preset!=0);
            }
            Call("CloseUp");
            foreach(int preset in new[]{0,1})
            {
                Call("SetDetail",preset);
                Call("Tour",19.9f);
                var before=Array.ConvertAll(guests,g=>g.position);
                Call("Tour",20.1f);
                for(int i=0;i<150;i++)
                    Assert.That(Vector3.Distance(before[i],guests[i].position),Is.InRange(.10f,.30f),"Guest "+i);
                Contacts(150,preset!=0);
            }
            yield break;
        }

        [UnityTest]
        public IEnumerator DiagnosticsAreIndependentAndFocusLossRestoresTheSelectedWalk()
        {
            CollectionAssert.AreEqual(ReceptionFinishReportTests.Profiles,Property<string[]>("Profiles"));
            var data=eye.GetComponent("UniversalAdditionalCameraData");
            var bloom=Read<object>("studyBloom");
            void Check(string mode)
            {
                Assert.AreEqual(mode!="Unprimed",Property<bool>("Primed"));
                Assert.AreEqual(mode!="NoShadows",data.GetType().GetProperty("renderShadows").GetValue(data));
                Assert.AreEqual(mode!="NoBloom",bloom.GetType().GetField("active").GetValue(bloom));
                Assert.AreEqual(mode!="NoPost",Property<bool>("StudyPost"));
                Assert.AreEqual(mode=="Post11",Read<bool>("referencePost12"));
                if(SystemInfo.graphicsDeviceType!=GraphicsDeviceType.Null)
                    Assert.AreEqual(mode!="Post11" && mode!="NoPost",Property<bool>("PostFast12"));
                Assert.AreEqual(mode!="NoHall",hall.enabled);
                Assert.IsTrue(hall.sharedMaterial.IsKeywordEnabled(mode=="Hall11"?"PASSAGE_GALLERY":"PASSAGE_FINISH"));
                Assert.AreEqual(mode=="Crowd11",Read<bool>("referenceCrowd12"));
            }
            Call("SetDetail",3);
            Call("SetDensity",12);
            Call("Tour",2.5f);
            var scale=Scale;
            var start=guests[0].position;
            var position=eye.transform.position;
            foreach(string mode in ReceptionFinishReportTests.Profiles)
            {
                Call("StartProfile");
                Assert.IsNotNull(Read<Coroutine>("benchmark"));
                Assert.AreEqual(1,Read<int>("detailIndex"));
                Assert.AreEqual(1f,Scale);
                Call("ConfigureProfile",data,mode);
                int count=mode=="NoCrowd"?0:150;
                Call("SetDensity",count);
                Check(mode);
                Contacts(count,mode!="Crowd11");
                Call("OnApplicationFocus",false);
                Assert.IsNull(Read<Coroutine>("benchmark"));
                Assert.IsNull(Read<string>("benchmarkFile"));
                StringAssert.Contains("cancelled",Read<string>("benchmarkSummary"));
                Assert.AreEqual(3,Read<int>("detailIndex"));
                Assert.AreEqual(scale,Scale);
                Assert.AreEqual(2.5f,Read<float>("time"));
                Assert.AreEqual(start,guests[0].position);
                Assert.AreEqual(position,eye.transform.position);
                Check("Native");
                Contacts(12,true);
                Call("OnApplicationFocus",true);
            }
            yield break;
        }
    }

    public sealed class ReceptionFinishReportTests
    {
        internal static readonly string[] Profiles={"Native","Unprimed","NoCrowd","NoShadows","NoPost",
            "NoHall","NoBloom","Hall11","Post11","Crowd11"};

        [Test]
        public void UpgradeArchivesElevenRejectsItsProfileOrderAndPublishesOnlyFourCompleteStages()
        {
            var type=Type.GetType("Neverwas.Study.Passage+AutoReport, Assembly-CSharp",true);
            string folder=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"Passage-"+Guid.NewGuid().ToString("N"))).FullName;
            string path=Path.Combine(folder,"data.csv");
            const string prefix="Build,RunId,Stage,Test,";
            const string old=prefix+"Preset\nPassage-11-Auto,previous,1,Stress,Native\n";
            const string header="Width,Height,Preset,Interval,AvgTourMs";
            object Begin()
            {
                var report=Activator.CreateInstance(type,new object[]{true});
                type.GetMethod("Prepare").Invoke(report,new object[]{folder,null});
                return report;
            }
            try
            {
                File.WriteAllText(path,old);
                var report=Begin();
                Assert.IsFalse(File.Exists(path));
                string history=Path.Combine(folder,"history");
                Assert.AreEqual(old,File.ReadAllText(Directory.GetFiles(history,"*.csv")[0]));
                void Save(bool complete)
                {
                    object[] args={folder,null,null,null};
                    Assert.AreEqual(complete,type.GetMethod("TrySave").Invoke(report,args));
                    Assert.AreEqual(complete?path:null,args[2]);
                    Assert.AreEqual(complete,File.Exists(path));
                }
                var comparison=new[]{"Reference","Native","Balanced","Speed"};
                var expected=new string[74];
                for(int i=0;i<74;i++)
                {
                    int stage=i<30?1:i<60?2:i<64?3:4;
                    string name=stage<3?"Native":stage==3?comparison[i-60]:Profiles[i-64];
                    int width=stage==2?1280:1920, height=stage==2?720:1080, interval=stage<3?i%30+1:1;
                    string test=stage<3?"Stress":stage==3?"Comparison":"Profile";
                    string row=$"{width},{height},{name},{interval},1.250";
                    void Add(string preset) => type.GetMethod("Add").Invoke(report,
                        new object[]{stage,width,height,preset,interval,header,row});
                    if(i==67)
                    {
                        var error=Assert.Throws<TargetInvocationException>(()=>Add("Empty10"));
                        Assert.IsInstanceOf<InvalidOperationException>(error.InnerException);
                    }
                    if(i==73) Save(false);
                    Add(name);
                    expected[i]=$"{stage},{test},{row}";
                }
                Save(true);
                var lines=File.ReadAllLines(path);
                Assert.AreEqual(75,lines.Length);
                Assert.AreEqual(prefix+header,lines[0]);
                string id=lines[1].Split(',')[1];
                Assert.IsNotEmpty(id);
                for(int i=0;i<74;i++) Assert.AreEqual($"Passage-12,{id},"+expected[i],lines[i+1]);
                var published=File.ReadAllText(path);
                report=Begin();
                Save(false);
                var files=Directory.GetFiles(history,"*.csv");
                Assert.AreEqual(2,files.Length);
                CollectionAssert.AreEquivalent(new[]{old,published},Array.ConvertAll(files,File.ReadAllText));
            }
            finally { Directory.Delete(folder,true); }
        }
    }
}
#endif
