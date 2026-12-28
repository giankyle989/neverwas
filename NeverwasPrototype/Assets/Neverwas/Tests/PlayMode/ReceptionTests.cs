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
    public sealed class ReceptionTests
    {
        const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;
        MonoBehaviour game;
        Transform eye;
        Transform Guest(int id) => game.transform.Find("Guest "+id);
        void Call(string name, params object[] args) =>
            game.GetType().GetMethod(name,Instance).Invoke(game,args);
        void Step(float dt, Vector2 move=default, float turn=0) =>
            Call("Tick",dt,false,false,move,Vector2.right*turn);

        [UnitySetUp]
        public IEnumerator Load()
        {
            var type=System.Type.GetType("Neverwas.Study.Passage, Assembly-CSharp",true);
            var preview=type.GetField("previewReception",BindingFlags.NonPublic | BindingFlags.Static);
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
            eye=Camera.main.transform;
            Call("OnApplicationFocus",true);
            Call("Begin");
            Assert.AreEqual(36,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
        }

        [UnityTest]
        public IEnumerator SwitchingCrowdsReusesGuestsAndResetsWalkersEvenAfterLosingFocus()
        {
            var pool=game.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            Assert.AreEqual(72,pool.Length);
            var walker=Guest(10);
            var start=walker.position;
            var room=game.GetComponent<AudioSource>();
            Assert.IsTrue(room.loop);
            game.GetType().GetField("silent",Instance).SetValue(game,true);
            Call("PauseSound");
            foreach(int count in new[]{72,12,0,36,72,0,12})
            {
                Step(.75f,Vector2.up,5);
                Call("SetDensity",count);
                CollectionAssert.AreEquivalent(pool,game.GetComponentsInChildren<SkinnedMeshRenderer>(true));
                Assert.AreEqual(count,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
                Assert.AreEqual(new Vector3(0,1.61f,-4),eye.position);
                Assert.AreEqual(Vector3.forward,eye.forward);
                if(count>0) Assert.AreEqual(start,walker.position);
                Assert.AreEqual(count==0?"C32Hull":"ReceptionRoom",room.clip.name);
                Assert.IsTrue(room.mute);
            }
            Step(1,Vector2.up,3);
            var position=eye.position;
            var direction=eye.forward;
            var moving=walker.position;
            Assert.Greater(Vector3.Distance(start,moving),1);
            Call("OnApplicationFocus",false);
            Step(1,Vector2.up,8);
            Call("SetDensity",72);
            Assert.AreEqual(position,eye.position);
            Assert.AreEqual(direction,eye.forward);
            Assert.AreEqual(moving,walker.position);
            Assert.AreEqual(12,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
            Call("OnApplicationFocus",true);
            Step(.5f,Vector2.up);
            Assert.Greater(Vector3.Distance(moving,walker.position),.5f);
            Call("Begin");
            Assert.AreEqual(start,walker.position);
            Assert.IsTrue(room.mute);
            yield return null;
        }

        [UnityTest]
        public IEnumerator StressWalkKeepsClearOfMovingGuestsAndTheirNeighbours()
        {
            Call("SetDensity",72);
            var guests=new Transform[72];
            for(int i=0;i<guests.Length;i++) guests[i]=Guest(i);
            // Walk straight, then repeat slightly to the right. At about seven
            // seconds a pedestrian passes between the viewer and a group.
            foreach(float turn in new[]{0f,4f})
            {
                Call("Begin");
                for(int tick=1;tick<=100;tick++)
                {
                    Step(.08f,Vector2.up,tick==1?turn:0);
                    var viewer=eye.position;
                    viewer.y=0;
                    for(int i=0;i<guests.Length;i++)
                    {
                        float gap=Vector3.Distance(viewer,guests[i].position);
                        if(gap<.64f) Assert.Fail($"Turn {turn}, tick {tick}, guest {i}, gap {gap:F3} m");
                    }
                }
                if(turn==0) Assert.Greater(eye.position.z,8,"main aisle blocked");
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator OccupiedSpotBecomesWalkableWithAnEmptyRoom()
        {
            var target=Guest(5).position;
            var offset=target-eye.position;
            var move=new Vector2(offset.x,offset.z);
            float duration=move.magnitude/1.65f;
            float Gap() => Vector3.Distance(target,Vector3.ProjectOnPlane(eye.position,Vector3.up));
            Step(duration,move.normalized);
            Assert.That(Gap(),Is.EqualTo(.66f).Within(.01f));
            Call("SetDensity",0);
            Step(duration,move.normalized);
            Assert.Less(Gap(),.01f);
            yield return null;
        }

        [UnityTest]
        public IEnumerator ApproachingAndLeavingRestoresDressAndIndependentExpressions()
        {
            var speaker=Guest(0).GetComponentInChildren<SkinnedMeshRenderer>();
            var listener=Guest(1).GetComponentInChildren<SkinnedMeshRenderer>();
            var far=speaker.sharedMesh;
            var near=listener.sharedMesh;
            Assert.Less(far.vertexCount,near.vertexCount);
            var block=new MaterialPropertyBlock();
            Vector4 Read(SkinnedMeshRenderer skin,string key)
            {
                skin.GetPropertyBlock(block);
                return block.GetVector(key);
            }
            var coat=Read(speaker,"_ReceptionCoat");
            Assert.AreNotEqual(Vector4.zero,coat);
            Assert.AreNotEqual(Read(listener,"_ReceptionCoat"),coat);
            Step(1,Vector2.up);
            Assert.AreSame(near,speaker.sharedMesh);
            Assert.AreSame(listener.sharedMaterial,speaker.sharedMaterial);
            Step(2.215f);
            int lids=near.GetBlendShapeIndex("Close lids");
            Assert.GreaterOrEqual(lids,0);
            Assert.Greater(speaker.GetBlendShapeWeight(lids),95);
            Assert.Less(listener.GetBlendShapeWeight(lids),5);
            Assert.Greater(Read(speaker,"_Gaze").z,.95f);
            Assert.AreEqual(coat,Read(speaker,"_ReceptionCoat"));
            Step(6,Vector2.up);
            Assert.AreSame(far,speaker.sharedMesh);
            Assert.AreEqual(Vector4.zero,Read(speaker,"_Gaze"));
            Step(6,Vector2.down);
            Assert.AreSame(near,speaker.sharedMesh);
            Assert.AreEqual(coat,Read(speaker,"_ReceptionCoat"));
            Assert.Less(speaker.GetBlendShapeWeight(lids),5);
            Assert.AreNotEqual(Vector4.zero,Read(speaker,"_Gaze"));
            yield return null;
        }
    }
}
#endif
