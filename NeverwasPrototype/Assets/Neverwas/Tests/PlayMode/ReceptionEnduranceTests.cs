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
    public sealed class ReceptionEnduranceTests
    {
        const int Count=150;
        const BindingFlags Instance=BindingFlags.NonPublic | BindingFlags.Instance;
        static Type Study => Type.GetType("Neverwas.Study.Passage, Assembly-CSharp",true);
        MonoBehaviour game;
        Camera eye;
        readonly Transform[] guests=new Transform[Count],left=new Transform[Count],right=new Transform[Count];
        readonly SkinnedMeshRenderer[] skins=new SkinnedMeshRenderer[Count];

        T Read<T>(string name) => (T)Study.GetField(name,Instance).GetValue(game);
        void Call(string name,params object[] args) => Study.GetMethod(name,Instance).Invoke(game,args);
        void Step(float dt,Vector2 move=default,Vector2 look=default) => Call("Tick",dt,false,false,move,look);
        static Vector3[] Positions(Transform[] group) => Array.ConvertAll(group,t=>t.position);

        [UnitySetUp]
        public IEnumerator Load()
        {
            var preview=Study.GetField("previewEndurance",BindingFlags.NonPublic | BindingFlags.Static);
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
            Assert.IsTrue(Read<bool>("enduranceStudy"));
            Assert.IsTrue(Read<bool>("menuOpen"));
            Assert.AreEqual(2,Read<int>("detailIndex"));
            Assert.AreEqual(Count,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
            for(int i=0;i<Count;i++)
            {
                guests[i]=game.transform.Find("Guest "+i);
                skins[i]=guests[i].GetComponentInChildren<SkinnedMeshRenderer>();
                var bones=skins[i].bones;
                left[i]=Array.Find(bones,b=>b.name=="LeftFoot");
                right[i]=Array.Find(bones,b=>b.name=="RightFoot");
            }
        }

        [TearDown]
        public void Restore()
        {
            if(game) game.enabled=false;
        }

        [UnityTest]
        public IEnumerator AllPresetsKeepEveryOffscreenStrideThroughTheTenMinuteMark()
        {
            Call("SetMenu",false);
            foreach(int preset in new[]{0,1,2,3})
            {
                Call("SetDetail",preset);
                Call("Begin");
                // Seek near the ten-minute mark and face away from the hall.
                Step(597.5f,Vector2.up,Vector2.right*(180/1.65f));
                Assert.AreEqual(preset,Read<int>("detailIndex"));
                var last=Positions(guests);
                var feet=new int[Count];
                for(int tick=0;tick<48;tick++)
                {
                    Step(.0625f);
                    for(int i=0;i<Count;i++)
                    {
                        var at=guests[i].position;
                        if(Vector3.Dot(at-eye.transform.position,eye.transform.forward)>=0)
                            Assert.Fail($"Guest {i} entered the view during the offscreen exercise");
                        float speed=Vector3.Distance(at,last[i])*16;
                        if(!skins[i].enabled || !skins[i].gameObject.activeInHierarchy || !(speed>.60f && speed<1.45f))
                            Assert.Fail($"Preset {preset}, guest {i}, step {tick}, speed {speed} m/s");
                        last[i]=at;
                        // A fixed pose gliding along the path fails even on a bend.
                        float lead=Vector3.Dot(left[i].position-right[i].position,guests[i].forward);
                        if(lead>.15f) feet[i]|=1;
                        if(lead<-.15f) feet[i]|=2;
                    }
                }
                Assert.AreEqual(600.5f,Read<float>("time"));
                for(int i=0;i<Count;i++) Assert.AreEqual(3,feet[i],$"Preset {preset}, guest {i}");
            }
            yield break;
        }

        [UnityTest]
        public IEnumerator NativeAndReferenceKeepTheSameHeldCameraGeometryAndFeet()
        {
            Call("Begin");
            Call("SetDetail",0);
            Call("CloseUp");
            var view=new Pose(eye.transform.position,eye.transform.rotation);
            var at=Positions(guests);
            var feet=Positions(left);
            var meshes=Array.ConvertAll(skins,s=>s.sharedMesh);
            var pipeline=GraphicsSettings.currentRenderPipeline;
            var scale=pipeline.GetType().GetProperty("renderScale");
            Assert.AreEqual(25966,meshes[0].vertexCount);
            Assert.AreEqual(8,meshes[0].blendShapeCount);
            foreach(int preset in new[]{0,1,0,1})
            {
                Call("SetDetail",preset);
                Step(.5f,Vector2.up,Vector2.right);
                Assert.AreEqual(preset,Read<int>("detailIndex"));
                Assert.AreEqual(1f,scale.GetValue(pipeline));
                Assert.AreEqual(4.6f,Read<float>("time"));
                Assert.AreEqual(36f,eye.fieldOfView,.001f);
                Assert.AreEqual(view.position,eye.transform.position);
                Assert.Less(Quaternion.Angle(view.rotation,eye.transform.rotation),.1f);
                Assert.IsTrue(game.transform.Find("Reception gallery/Queue doorways").gameObject.activeInHierarchy);
                Assert.IsTrue(skins[0].sharedMaterial.IsKeywordEnabled(preset==0?"PASSAGE_CLOSE":"PASSAGE_TUNED_CLOSE"));
                CollectionAssert.AreEqual(at,Positions(guests));
                for(int i=0;i<Count;i++)
                {
                    Assert.AreSame(meshes[i],skins[i].sharedMesh);
                    Assert.Less(Vector3.Distance(feet[i],left[i].position),.001f,"Guest "+i);
                    var contact=guests[i].Find("Contact").GetComponent<MeshRenderer>();
                    Assert.IsTrue(contact.enabled && contact.gameObject.activeInHierarchy);
                }
            }
            yield break;
        }

        [UnityTest]
        public IEnumerator RepeatedStressInterruptionsRecoverTheSelectedWalkWithoutAResult()
        {
            Call("SetDensity",12);
            Call("SetMenu",false);
            Step(.875f,Vector2.up,Vector2.left);
            var view=new Pose(eye.transform.position,eye.transform.rotation);
            var at=Positions(guests);
            var feet=Positions(right);
            Call("StartStress");
            Assert.IsNull(Read<Coroutine>("benchmark"));
            Call("SetMenu",true);
            Call("CloseUp");
            Call("StartStress");
            Assert.IsNull(Read<Coroutine>("benchmark"));
            Call("CloseUp");
            foreach(int preset in new[]{3,0,1})
            {
                Call("SetDetail",preset);
                Call("StartStress");
                var run=Read<Coroutine>("benchmark");
                Assert.IsNotNull(run);
                Call("StartStress");
                Assert.AreSame(run,Read<Coroutine>("benchmark"));
                Assert.AreEqual(preset,Read<int>("detailIndex"));
                Assert.AreEqual(Count,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
                if(preset==3) Call("OnApplicationPause",true);
                else if(preset==0) Call("OnApplicationFocus",false);
                else Call("CancelBenchmark");
                Assert.IsNull(Read<Coroutine>("benchmark"));
                Assert.IsNull(Read<string>("benchmarkFile"));
                StringAssert.Contains("cancelled",Read<string>("benchmarkSummary"));
                Assert.IsTrue(Read<bool>("menuOpen"));
                Assert.AreEqual(preset,Read<int>("detailIndex"));
                Assert.AreEqual(.875f,Read<float>("time"));
                Assert.AreEqual(view.position,eye.transform.position);
                Assert.Less(Quaternion.Angle(view.rotation,eye.transform.rotation),.1f);
                Assert.AreEqual(12,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
                Assert.AreEqual(.55f,Read<AudioSource>("room").volume,.001f);
                for(int i=0;i<12;i++)
                {
                    Assert.AreEqual(at[i],guests[i].position);
                    Assert.Less(Vector3.Distance(feet[i],right[i].position),.001f,"Guest "+i);
                }
                Call("OnApplicationPause",false);
                Call("OnApplicationFocus",true);
            }
            Step(.125f);
            Assert.AreEqual(1f,Read<float>("time"));
            Assert.AreNotEqual(at[0],guests[0].position);
            yield break;
        }
    }

    public sealed class ReceptionPowerTests
    {
        [Test]
        public void ExportDistinguishesMissingBatteryUnknownReadingsAndRoundTripTransitions()
        {
            var type=Type.GetType("Neverwas.Study.Passage, Assembly-CSharp",true);
            var reading=type.GetNestedType("PowerReading",BindingFlags.NonPublic);
            var interval=type.GetNestedType("IntervalPower",BindingFlags.NonPublic);
            object Sample(byte ac,byte battery,byte percent,byte saver)
            {
                object value=Activator.CreateInstance(reading);
                const BindingFlags field=BindingFlags.Instance | BindingFlags.NonPublic;
                reading.GetField("acLineStatus",field).SetValue(value,ac);
                reading.GetField("batteryFlag",field).SetValue(value,battery);
                reading.GetField("batteryLifePercent",field).SetValue(value,percent);
                reading.GetField("systemStatusFlag",field).SetValue(value,saver);
                return value;
            }
            string Columns(params object[] samples)
            {
                object row=Activator.CreateInstance(interval);
                foreach(object sample in samples) interval.GetMethod("Sample").Invoke(row,new[]{sample});
                return (string)interval.GetProperty("Columns").GetValue(row);
            }
            Assert.AreEqual(",AC,AC,N/A,N/A,Off,Off,0,0,1",Columns(Sample(1,128,100,0)));
            Assert.AreEqual(",Unknown,Unknown,N/A,N/A,Unknown,Unknown,0,0,1",Columns(Sample(255,255,255,255)));
            Assert.AreEqual(",Battery,Battery,72,71,On,On,2,2,4",Columns(
                Sample(0,1,72,1),Sample(1,8,72,0),Sample(1,8,72,0),Sample(0,1,71,1)));
        }
    }
}
#endif
