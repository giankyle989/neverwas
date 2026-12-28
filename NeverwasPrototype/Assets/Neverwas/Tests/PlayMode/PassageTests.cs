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
    public sealed class PassageTests
    {
        const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;
        MonoBehaviour game;
        T Read<T>(string name) => (T)game.GetType().GetField(name, Instance).GetValue(game);
        void Call(string name, params object[] args) =>
            game.GetType().GetMethod(name, Instance).Invoke(game, args);
        void Step(float dt, bool skip=false, bool answer=false, float forward=0) =>
            Call("Tick",dt,skip,answer,Vector2.up*forward,Vector2.zero);

        [UnitySetUp]
        public IEnumerator Load()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Neverwas/Passage/Passage.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            game = GameObject.Find("Passage 03").GetComponent<MonoBehaviour>();
            Assert.IsNotNull(game);
            game.enabled=false;
            Call("OnApplicationFocus",true);
            Call("Begin");
        }

        [UnityTest]
        public IEnumerator T07_ResumeAndSkipReturnToSameDoorWithAnOptionalAnswer()
        {
            for (int i=0;i<120;i++) Step(.25f);
            var eye=Camera.main.transform;
            var position=eye.position;
            var direction=eye.forward;
            var skull=Read<Transform>("skull");
            Vector3 Gaze() => (skull.Find("headfront").position-skull.position).normalized;
            var looking=Gaze();
            var skin=Read<SkinnedMeshRenderer>("suit");
            var n=skin.sharedMesh.blendShapeCount;
            Assert.That(n,Is.GreaterThanOrEqualTo(3));
            var weights=new float[n];
            for(int i=0;i<n;i++) weights[i]=skin.GetBlendShapeWeight(i);
            Assert.Greater(Vector3.Dot(looking,Vector3.right),.6f);
            foreach(float moment in new[]{0,7.15f,14,20.42f,22.58f,24.4f,29.98f})
            {
                Call("Begin");
                Step(moment);
                Call("OnApplicationFocus",false);
                Step(1,true,true,1);
                Assert.AreEqual(moment,Read<float>("time"));
                Call("OnApplicationFocus",true);
                Step(.05f,true,true,1);
                Assert.AreEqual(30,Read<float>("time"));
                Assert.AreEqual(position,eye.position);
                Assert.AreEqual(direction,eye.forward);
                Assert.Less(Vector3.Angle(looking,Gaze()),.1f);
                for(int i=0;i<n;i++)
                    Assert.That(skin.GetBlendShapeWeight(i),Is.EqualTo(weights[i]).Within(.001f),
                        skin.sharedMesh.GetBlendShapeName(i));
                Assert.Less(Read<float>("answered"),0);
                Assert.IsFalse(Read<AudioSource>("reel").isPlaying);
                Assert.IsFalse(Read<AudioSource>("response").isPlaying);
                Call("Tick",.01f,false,true,Vector2.zero,new Vector2(0,32));
                Assert.Less(Read<float>("answered"),0);
                Call("Tick",.01f,false,false,Vector2.zero,new Vector2(0,-32));
                Step(.02f,false,true);
                var answer=Read<float>("answered");
                Assert.Greater(answer,30);
                Step(.02f,false,true);
                Assert.AreEqual(answer,Read<float>("answered"));
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator T09_MutedReactionAndReplayKeepTheFeetAndFaceInSync()
        {
            var skin=Read<SkinnedMeshRenderer>("suit");
            var mesh=skin.sharedMesh;
            var face=new MaterialPropertyBlock();
            Vector4 Gaze()
            {
                skin.GetPropertyBlock(face);
                return face.GetVector("_Gaze");
            }
            float Channel(string name) => skin.GetBlendShapeWeight(mesh.GetBlendShapeIndex(name));
            var left=System.Array.Find(skin.bones,t=>t.name=="LeftFoot");
            var right=System.Array.Find(skin.bones,t=>t.name=="RightFoot");
            var start=left.position;
            game.GetType().GetField("silent",Instance).SetValue(game,true);
            Call("PauseSound");
            foreach(string source in new[]{"room","reel","response"})
                Assert.IsTrue(Read<AudioSource>(source).mute);
            Step(6.89f);
            Assert.That(Channel("Startle"),Is.Zero);
            Step(.25f);
            Assert.That(Channel("Startle"),Is.GreaterThan(60));
            Step(1.2f);
            var l=left.position;
            var r=right.position;
            Step(11.95f);
            Assert.That(Channel("Look right"),Is.GreaterThan(75));
            Assert.Greater(Gaze().x,2);
            Step(1.5f);
            Assert.That(Channel("Gather brows"),Is.GreaterThan(75));
            Assert.That(Channel("Press lips"),Is.GreaterThan(75));
            Assert.That(Channel("Loose fingers"),Is.GreaterThan(75));
            Step(.81f);
            Assert.That(Channel("Close lids"),Is.GreaterThan(95));
            Assert.That(Gaze().z,Is.EqualTo(1).Within(.001));
            Assert.That(Vector3.Distance(l,left.position),Is.LessThan(.015f));
            Assert.That(Vector3.Distance(r,right.position),Is.LessThan(.015f));
            Call("Begin");
            Assert.That(Vector3.Distance(start,left.position),Is.LessThan(.001f));
            Assert.That(Channel("Close lids"),Is.Zero);
            Assert.AreEqual(Vector4.zero,Gaze());
            Assert.That(Channel("Gather brows"),Is.Zero);
            Assert.That(Channel("Press lips"),Is.Zero);
            yield return null;
        }

        [UnityTest]
        public IEnumerator KnocksCarryInMonoOverTheCarpetAndLeavePeakHeadroom()
        {
            float[] Samples(string source)
            {
                var clip=Read<AudioSource>(source).clip;
                Assert.AreEqual(32000,clip.frequency);
                Assert.AreEqual(2,clip.channels);
                var data=new float[clip.samples*2];
                Assert.IsTrue(clip.GetData(data,0));
                return data;
            }
            var foley=Samples("reel");
            var bed=Samples("room");
            var reply=Samples("response");
            Assert.IsTrue(Read<AudioSource>("room").loop);
            Assert.AreEqual(2*32000*30,bed.Length);
            Assert.AreEqual(foley.Length,bed.Length);
            for(int ch=0;ch<2;ch++)
                Assert.Less(Mathf.Abs(bed[ch]-bed[bed.Length-2+ch]),.01f,"loop splice");
            float peak=0,replyPeak=0,bedPeak=0;
            for(int i=0;i<foley.Length;i++)
            {
                peak=Mathf.Max(peak,Mathf.Abs(foley[i]));
                bedPeak=Mathf.Max(bedPeak,Mathf.Abs(bed[i]));
            }
            foreach(float sample in reply) replyPeak=Mathf.Max(replyPeak,Mathf.Abs(sample));
            Assert.Less(peak+bedPeak,1);
            Assert.Less(replyPeak+bedPeak,1);
            float Mono(float[] data,float at)
            {
                float level=0;
                int first=2*Mathf.RoundToInt(32000*at);
                for(int i=first;i<first+6400;i+=2)
                    level=Mathf.Max(level,Mathf.Abs(data[i]+data[i+1])*.5f);
                return level;
            }
            var steps=Mathf.Max(Mono(foley,6.63f),Mono(foley,7.5f));
            var soft=Mono(foley,19.92f);
            Assert.Greater(soft,Mathf.Max(.04f,steps));
            foreach(float at in new[]{6.89f,7.22f,12.2f,12.59f})
                Assert.Greater(Mono(foley,at),soft);
            foreach(float at in new[]{.03f,.32f,1.87f,2.38f})
                Assert.Greater(Mono(reply,at),.04f);

            // Replay leaves the water running. Compare the quiet knock to every
            // possible 100 ms window in the loop, including across the splice.
            const int window=3200;
            double Power(float[] data,int frame)
            {
                int i=frame*2%data.Length;
                double mono=.5*(data[i]+data[i+1]);
                return mono*mono;
            }
            double Energy(float[] data,float at)
            {
                int first=Mathf.RoundToInt(32000*at);
                double sum=0;
                for(int i=0;i<window;i++) sum+=Power(data,first+i);
                return sum;
            }
            double current=Energy(bed,0), loudest=current;
            for(int i=0;i<bed.Length/2;i++)
            {
                current+=Power(bed,i+window)-Power(bed,i);
                loudest=System.Math.Max(loudest,current);
            }
            Assert.Greater(Energy(bed,19.92f),0);
            Assert.Less(Energy(bed,19.92f),loudest*.25);
            Assert.Greater(Energy(foley,19.92f),loudest*1.5);
            foreach(float at in new[]{.03f,.32f,1.87f,2.38f})
                Assert.Greater(Energy(reply,at),loudest*1.5);
            for(int i=0;i<10;i++)
                Assert.Greater(Energy(foley,.5f+i*.613f),.1,"missing step "+i);
            yield return null;
        }

        [UnityTest]
        public IEnumerator T08_WalkPastThePassengerAndReplayMidReply()
        {
            Step(0,true);
            Step(.02f,false,true);
            for(int i=0;i<120;i++) Step(.02f,false,false,1);
            Assert.Greater(Camera.main.transform.position.z,1);
            Call("Begin");
            Assert.AreEqual(0,Read<float>("time"));
            Assert.Less(Read<float>("answered"),0);
            Assert.IsFalse(Read<AudioSource>("response").isPlaying);
            yield return null;
        }
    }
}
#endif
