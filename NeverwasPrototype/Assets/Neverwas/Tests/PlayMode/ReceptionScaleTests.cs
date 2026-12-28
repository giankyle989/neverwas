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
    public sealed class ReceptionScaleTests
    {
        MonoBehaviour game;
        Transform eye;
        Transform Guest(int id) => game.transform.Find("Guest "+id);
        SkinnedMeshRenderer Skin(int id) => Guest(id).GetComponentInChildren<SkinnedMeshRenderer>();
        void Call(string name, params object[] args) =>
            game.GetType().GetMethod(name,BindingFlags.Instance | BindingFlags.NonPublic).Invoke(game,args);
        void Step(float seconds,Vector2 move=default,float degrees=0) =>
            Call("Tick",seconds,false,false,move,Vector2.right*(degrees/1.65f));

        [UnitySetUp]
        public IEnumerator Load()
        {
            var type=System.Type.GetType("Neverwas.Study.Passage, Assembly-CSharp",true);
            var preview=type.GetField("previewScale",BindingFlags.NonPublic | BindingFlags.Static);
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
            Assert.AreEqual(150,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
            Call("Begin");
        }

        [UnityTest]
        public IEnumerator ChangingDetailMidBlinkPreservesTheSpeakerAndWalker()
        {
            var speaker=Skin(0);
            var listener=Skin(1);
            var distant=Skin(149);
            var lightFar=distant.sharedMesh;
            var walker=Guest(10);
            var start=walker.position;
            Step(2.3f,Vector2.up);
            Step(.915f,degrees:-40);
            var lightNear=speaker.sharedMesh;
            var pose=walker.position;
            var view=eye.position;
            var direction=eye.forward;
            Assert.Greater(Vector3.Distance(start,pose),1);
            Assert.Less(lightFar.vertexCount,lightNear.vertexCount);
            // A nonzero weight alone would pass with an empty reduced shape.
            int blink=lightNear.GetBlendShapeIndex("Close lids");
            Assert.GreaterOrEqual(blink,0);
            var deltas=new Vector3[lightNear.vertexCount];
            lightNear.GetBlendShapeFrameVertices(blink,0,deltas,null,null);
            Assert.IsTrue(System.Array.Exists(deltas,d=>d.sqrMagnitude>0));

            var block=new MaterialPropertyBlock();
            Vector4 Read(SkinnedMeshRenderer skin,string key)
            {
                skin.GetPropertyBlock(block);
                return block.GetVector(key);
            }
            var keys=new[]{"_ReceptionCoat","_ReceptionSilk","_ReceptionHair","_ReceptionSkin"};
            var dress=System.Array.ConvertAll(keys,key=>Read(speaker,key));
            CollectionAssert.DoesNotContain(dress,Vector4.zero);
            Assert.AreNotEqual(dress[0],Read(listener,keys[0]));
            for(int i=0;i<=4;i++)
            {
                if(i!=0) Call("ToggleDetail");
                Assert.AreEqual(view,eye.position);
                Assert.AreEqual(direction,eye.forward);
                Assert.AreEqual(pose,walker.position);
                if(i%2==0)
                {
                    Assert.AreSame(lightNear,speaker.sharedMesh);
                    Assert.AreSame(lightFar,distant.sharedMesh);
                }
                else
                {
                    Assert.Greater(speaker.sharedMesh.vertexCount,lightNear.vertexCount);
                    Assert.Greater(distant.sharedMesh.vertexCount,lightFar.vertexCount);
                }
                Assert.AreSame(speaker.sharedMesh,listener.sharedMesh);
                int lids=speaker.sharedMesh.GetBlendShapeIndex("Close lids");
                Assert.GreaterOrEqual(lids,0);
                Assert.Greater(speaker.GetBlendShapeWeight(lids),95);
                Assert.Less(listener.GetBlendShapeWeight(lids),5);
                Assert.Greater(Read(speaker,"_Gaze").z,.95f);
                CollectionAssert.AreEqual(dress,System.Array.ConvertAll(keys,key=>Read(speaker,key)));
            }
            Step(0,degrees:180);
            Assert.AreSame(lightFar,speaker.sharedMesh);
            Assert.AreEqual(Vector4.zero,Read(speaker,"_Gaze"));
            Step(.5f,degrees:-180);
            Assert.AreSame(lightNear,speaker.sharedMesh);
            Assert.Less(speaker.GetBlendShapeWeight(lightNear.GetBlendShapeIndex("Close lids")),5);
            CollectionAssert.AreEqual(dress,System.Array.ConvertAll(keys,key=>Read(speaker,key)));
            yield return null;
        }

        [UnityTest]
        public IEnumerator InactiveGuestsTakeCurrentDetailAndFocusLossFreezesSwitches()
        {
            var pool=game.GetComponentsInChildren<SkinnedMeshRenderer>();
            var light=Skin(149).sharedMesh;
            var home=eye.position;
            var start=Guest(10).position;
            Call("SetDensity",0);
            Call("ToggleDetail");
            foreach(int count in new[]{12,36,72,150})
            {
                Step(.5f,Vector2.up,5);
                Call("SetDensity",count);
                Assert.AreEqual(home,eye.position);
                Assert.AreEqual(start,Guest(10).position);
                Assert.AreEqual(count,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
                CollectionAssert.AreEquivalent(pool,game.GetComponentsInChildren<SkinnedMeshRenderer>(true));
            }
            var original=Skin(149).sharedMesh;
            Assert.Greater(original.vertexCount,light.vertexCount);
            Step(1,Vector2.up);
            var view=eye.position;
            var moved=Guest(10).position;
            Call("OnApplicationFocus",false);
            Call("ToggleDetail");
            Call("SetDensity",72);
            Step(1,Vector2.up);
            Assert.AreSame(original,Skin(149).sharedMesh);
            Assert.AreEqual(moved,Guest(10).position);
            Assert.AreEqual(view,eye.position);
            Call("OnApplicationFocus",true);
            Call("Begin");
            Assert.AreSame(original,Skin(149).sharedMesh);
            Assert.AreEqual(start,Guest(10).position);
            Call("ToggleDetail");
            Assert.AreSame(light,Skin(149).sharedMesh);
            yield return null;
        }

        [UnityTest]
        public IEnumerator AddedGuestBlocksBothDetailsAndLeavesTheSameSpotOpenAt72()
        {
            var target=Guest(73).position;
            var offset=target-eye.position;
            var move=new Vector2(offset.x,offset.z);
            float Gap() => Vector3.Distance(target,Vector3.ProjectOnPlane(eye.position,Vector3.up));
            for(int i=0;i<2;i++)
            {
                Call("SetDensity",150);
                Step(move.magnitude/1.65f,move.normalized);
                Assert.That(Gap(),Is.EqualTo(.66f).Within(.01f));
                Call("SetDensity",72);
                Step(move.magnitude/1.65f,move.normalized);
                Assert.Less(Gap(),.01f);
                Call("ToggleDetail");
            }
            yield return null;
        }
    }
}
#endif
