#if UNITY_EDITOR
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Neverwas.Tests
{
    public sealed class ReceptionMenuTests
    {
        const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;
        MonoBehaviour game;
        Camera eye;
        int sync,cap;
        Transform Guest(int id) => game.transform.Find("Guest "+id);
        SkinnedMeshRenderer Skin(int id) => Guest(id).GetComponentInChildren<SkinnedMeshRenderer>();
        T Read<T>(string name) => (T)game.GetType().GetField(name,Instance).GetValue(game);
        void Call(string name,params object[] args) => game.GetType().GetMethod(name,Instance).Invoke(game,args);
        void Step(float seconds,Vector2 move=default,float degrees=0) =>
            Call("Tick",seconds,false,false,move,Vector2.right*(degrees/1.65f));

        [UnitySetUp]
        public IEnumerator Load()
        {
            sync=QualitySettings.vSyncCount;
            cap=Application.targetFrameRate;
            var type=System.Type.GetType("Neverwas.Study.Passage, Assembly-CSharp",true);
            var preview=type.GetField("previewMenu",BindingFlags.NonPublic | BindingFlags.Static);
            preview.SetValue(null,true);
            try
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Neverwas/Passage/Passage.unity",
                    new LoadSceneParameters(LoadSceneMode.Single));
                yield return null;
            }
            finally { preview.SetValue(null,false); }
            game=(MonoBehaviour)GameObject.Find("Passage 03").GetComponent(type);
            game.enabled=false;
            eye=Camera.main;
            Assert.IsTrue(Read<bool>("menuOpen"));
            Assert.AreEqual(2,Read<int>("detailIndex"));
            Assert.AreEqual(150,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
            Call("OnApplicationFocus",true);
            Call("Begin");
        }

        [TearDown]
        public void Restore()
        {
            if(game) Call("CancelBenchmark");
            QualitySettings.vSyncCount=sync;
            Application.targetFrameRate=cap;
        }

        [UnityTest]
        public IEnumerator CyclingHeldBlinkReducesBothMeshesWithoutLosingExpression()
        {
            Call("SetMenu",false);
            Step(2.3f,Vector2.up);
            Step(.915f,degrees:-40);
            Call("SetHold",true);
            var speaker=Skin(0);
            var listener=Skin(1);
            var distant=Skin(149);
            var compact=speaker.sharedMesh;
            var walker=Guest(10).position;
            var view=eye.transform.position;
            var facing=eye.transform.forward;
            var block=new MaterialPropertyBlock();
            speaker.GetPropertyBlock(block);
            var coat=block.GetVector("_ReceptionCoat");
            Assert.AreNotEqual(Vector4.zero,coat);
            Call("SetDetail",0);
            int nearLimit=int.MaxValue,farLimit=int.MaxValue;
            for(int i=0;i<4;i++)
            {
                Step(1,Vector2.up,90);
                Assert.AreEqual(i,Read<int>("detailIndex"));
                Assert.AreEqual(view,eye.transform.position);
                Assert.AreEqual(facing,eye.transform.forward);
                Assert.AreEqual(walker,Guest(10).position);
                var near=speaker.sharedMesh;
                var far=distant.sharedMesh;
                Assert.AreSame(near,listener.sharedMesh);
                Assert.Less(near.vertexCount,nearLimit);
                Assert.Less(far.vertexCount,farLimit);
                Assert.Greater(near.vertexCount,far.vertexCount);
                Assert.Greater(far.GetIndexCount(0),0u);
                nearLimit=near.vertexCount;
                farLimit=far.vertexCount;
                if(i==2) Assert.AreSame(compact,near);
                int lids=near.GetBlendShapeIndex("Close lids");
                Assert.GreaterOrEqual(lids,0);
                var deltas=new Vector3[near.vertexCount];
                near.GetBlendShapeFrameVertices(lids,0,deltas,null,null);
                Assert.IsTrue(System.Array.Exists(deltas,d=>d.sqrMagnitude>0));
                Assert.Greater(speaker.GetBlendShapeWeight(lids),95);
                Assert.Less(listener.GetBlendShapeWeight(lids),5);
                speaker.GetPropertyBlock(block);
                Assert.AreEqual(coat,block.GetVector("_ReceptionCoat"));
                Assert.Greater(block.GetVector("_Gaze").z,.95f);
                Call("ToggleDetail");
            }
            Assert.AreEqual(0,Read<int>("detailIndex"));
            Call("SetHold",false);
            Step(.5f);
            Assert.AreNotEqual(walker,Guest(10).position);
            yield return null;
        }

        [UnityTest]
        public IEnumerator LiveMenuBlocksSteeringAndCloseUpReturnsToTheSameWalk()
        {
            var home=eye.transform.position;
            var start=Guest(10).position;
            Step(1,Vector2.up,45);
            Assert.AreEqual(home,eye.transform.position);
            Assert.AreEqual(Vector3.forward,eye.transform.forward);
            Assert.AreNotEqual(start,Guest(10).position);
            Call("SetMenu",false);
            Step(.5f,Vector2.up,20);
            var view=eye.transform.position;
            var facing=eye.transform.forward;
            var walker=Guest(10).position;
            var fov=eye.fieldOfView;
            Assert.AreNotEqual(home,view);
            Call("CloseUp");
            Assert.Less(eye.fieldOfView,fov);
            Call("SetDetail",3);
            Call("OnApplicationFocus",false);
            Call("SetDetail",1);
            Call("SetHold",false);
            Call("OnApplicationFocus",true);
            Assert.IsTrue(Read<bool>("menuOpen"));
            Assert.IsTrue(Read<bool>("holdPose"));
            Assert.AreEqual(CursorLockMode.None,Cursor.lockState);
            Call("StartBenchmark");
            Assert.IsNull(Read<Coroutine>("benchmark"));
            Call("SetHold",false);
            Step(0);
            Assert.AreEqual(3,Read<int>("detailIndex"));
            Assert.AreEqual(view,eye.transform.position);
            Assert.AreEqual(facing,eye.transform.forward);
            Assert.AreEqual(walker,Guest(10).position);
            Assert.AreEqual(fov,eye.fieldOfView);
            yield return null;
        }

        [UnityTest]
        public IEnumerator ResetAndEmptyRoomRetainDetailAndReleaseTheHold()
        {
            var pool=game.GetComponentsInChildren<SkinnedMeshRenderer>();
            var room=game.GetComponent<AudioSource>();
            var playing=room.isPlaying;
            Call("SetDetail",3);
            var low=Skin(149).sharedMesh;
            Call("CloseUp");
            Call("Begin");
            Assert.IsFalse(Read<bool>("holdPose"));
            Assert.AreEqual(57f,eye.fieldOfView);
            if(playing) Assert.IsTrue(room.isPlaying);
            Call("SetDetail",0);
            Call("SetHold",true);
            Call("SetDensity",0);
            Assert.IsFalse(Read<bool>("holdPose"));
            Assert.AreEqual("C32Hull",room.clip.name);
            if(playing) Assert.IsTrue(room.isPlaying);
            Call("CloseUp");
            Assert.IsFalse(Read<bool>("holdPose"));
            Call("SetDetail",3);
            Call("SetDensity",150);
            CollectionAssert.AreEquivalent(pool,game.GetComponentsInChildren<SkinnedMeshRenderer>());
            Assert.AreSame(low,Skin(149).sharedMesh);
            var target=Guest(73).position;
            var offset=target-eye.transform.position;
            var move=new Vector2(offset.x,offset.z);
            Call("SetMenu",false);
            foreach(int count in new[]{150,72})
            {
                Call("SetDensity",count);
                Step(move.magnitude/1.65f,move.normalized);
                var ground=Vector3.ProjectOnPlane(eye.transform.position,Vector3.up);
                Assert.That(Vector3.Distance(target,ground),Is.EqualTo(count==150?.66f:0).Within(.01f));
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator ManualAndFocusCancellationRestoreThePreviousCrowdAndCamera()
        {
            Call("SetDensity",12);
            Call("SetDetail",3);
            Call("SetMenu",false);
            Step(.8f,Vector2.up,28);
            Call("SetMenu",true);
            var pool=game.GetComponentsInChildren<SkinnedMeshRenderer>();
            var view=eye.transform.position;
            var facing=eye.transform.forward;
            var walker=Guest(10).position;
            var time=Read<float>("time");
            foreach(bool loseFocus in new[]{false,true})
            {
                Call("StartBenchmark");
                Assert.IsNotNull(Read<Coroutine>("benchmark"));
                Assert.AreEqual(150,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
                Assert.AreEqual(0,Read<int>("detailIndex"));
                if(loseFocus) Call("OnApplicationFocus",false);
                else Call("CancelBenchmark");
                Assert.IsNull(Read<Coroutine>("benchmark"));
                StringAssert.Contains("cancelled",Read<string>("benchmarkSummary"));
                Assert.IsNull(Read<string>("benchmarkFile"));
                if(loseFocus) Call("OnApplicationFocus",true);
                yield return null;
                Step(0);
                Assert.IsTrue(Read<bool>("menuOpen"));
                Assert.AreEqual(3,Read<int>("detailIndex"));
                CollectionAssert.AreEquivalent(pool,game.GetComponentsInChildren<SkinnedMeshRenderer>());
                Assert.AreEqual(time,Read<float>("time"));
                Assert.AreEqual(walker,Guest(10).position);
                Assert.AreEqual(view,eye.transform.position);
                Assert.AreEqual(facing,eye.transform.forward);
            }
        }
    }
}
#endif
