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
    public sealed class ReceptionFlowTests
    {
        const int Count=150;
        const BindingFlags Instance=BindingFlags.NonPublic | BindingFlags.Instance;
        MonoBehaviour game;
        Camera eye;
        Transform doors;
        readonly Transform[] guests=new Transform[Count], left=new Transform[Count], right=new Transform[Count];

        T Read<T>(string field) => (T)game.GetType().GetField(field,Instance).GetValue(game);
        void Call(string name,params object[] args) => game.GetType().GetMethod(name,Instance).Invoke(game,args);
        void Step(float dt,Vector2 move=default,Vector2 look=default) => Call("Tick",dt,false,false,move,look);
        Vector3[] Positions() => System.Array.ConvertAll(guests,g=>g.position);
        float Lead(int i) => Vector3.Dot(left[i].position-right[i].position,guests[i].forward);

        [UnitySetUp]
        public IEnumerator Load()
        {
            var type=System.Type.GetType("Neverwas.Study.Passage, Assembly-CSharp",true);
            var preview=type.GetField("previewFlow",BindingFlags.NonPublic | BindingFlags.Static);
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
            Assert.AreEqual(Count,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
            doors=game.transform.Find("Reception gallery/Queue doorways");
            Assert.IsNotEmpty(doors.GetComponentsInChildren<MeshRenderer>());
            for(int i=0;i<Count;i++)
            {
                guests[i]=game.transform.Find("Guest "+i);
                var bones=guests[i].GetComponentInChildren<SkinnedMeshRenderer>().bones;
                left[i]=System.Array.Find(bones,b=>b.name=="LeftFoot");
                right[i]=System.Array.Find(bones,b=>b.name=="RightFoot");
            }
        }

        [TearDown]
        public void Restore()
        {
            if(game) game.enabled=false;
        }

        [UnityTest]
        public IEnumerator EveryGuestTraversesBothDoorsBothWaysWithoutStoppingOrJumpingAtTheSeams()
        {
            // An Update can run between UnitySetUp and the first test step.
            Call("Begin");
            // Outlast the longer circuit and cross two 20 s camera wraps.
            // Cache the transforms and compare the actual floor positions in pairs.
            const int hz=16;
            var prev=Positions();
            var crossings=new int[Count];
            var fastest=new float[Count];
            var lead=new float[Count];
            for(int i=0;i<Count;i++) lead[i]=Lead(i);
            float minSquared=float.PositiveInfinity;
            for(int frame=1;frame<=56*hz;frame++)
            {
                float t=frame/(float)hz;
                Call("Tour",t);
                for(int i=0;i<Count;i++)
                {
                    var at=guests[i].position;
                    var delta=at-prev[i];
                    float speed=delta.magnitude*hz;
                    float next=Lead(i);
                    if(!guests[i].gameObject.activeInHierarchy || !(speed>.60f && speed<1.45f) ||
                        Vector3.Dot(guests[i].forward,delta)<.97f*delta.magnitude || Mathf.Abs(at.x)<1.34f ||
                        Mathf.Abs(next-lead[i])>.65f)
                        Assert.Fail($"Guest {i} at {t}s, {speed} m/s, {prev[i]} to {at}, foot lead {lead[i]} to {next}");
                    fastest[i]=Mathf.Max(fastest[i],speed);
                    lead[i]=next;
                    for(int d=0;d<2;d++)
                    {
                        float depth=d==0?4:14;
                        if((prev[i].z<depth)==(at.z<depth)) continue;
                        // Each pair of openings is centred at |x| = 3.065 m.
                        // Slow through a clear opening and accelerate outside.
                        float offset=Mathf.Abs(Mathf.Abs(at.x)-3.065f);
                        if(offset<.42f || offset>1.67f || speed>.85f)
                            Assert.Fail($"Guest {i} crossed z={depth} at x={at.x}, {speed} m/s");
                        crossings[i]|=1<<(2*d+(delta.z>0?1:0));
                    }
                    // Lower indices already have their position for this frame.
                    for(int j=0;j<i;j++)
                    {
                        float dx=at.x-prev[j].x, dz=at.z-prev[j].z;
                        float squared=dx*dx+dz*dz;
                        if(squared<minSquared) minSquared=squared;
                        if(squared<.82f*.82f)
                            Assert.Fail($"Guests {i} and {j} at {t}s only {Mathf.Sqrt(squared)} m apart");
                    }
                    prev[i]=at;
                }
            }
            for(int i=0;i<Count;i++)
            {
                Assert.AreEqual(15,crossings[i],"Missing crossing for guest "+i);
                Assert.Greater(fastest[i],1.2f,"Guest never left queue speed "+i);
            }
            Debug.Log($"56 s at {hz} Hz, minimum guest separation {Mathf.Sqrt(minSquared):F5} m");
            yield break;
        }

        [UnityTest]
        public IEnumerator OffscreenFeetAlternateAndHeldPresetSwitchesRecoverTheSameWalk()
        {
            Call("Begin");
            var start=Positions();
            var home=eye.transform.position;
            Call("SetMenu",false);
            Step(1,Vector2.up,Vector2.right*(180/1.65f));
            // At the rear rail facing away, every pivot remains behind the eye.
            // A rigid passenger sliding on a moving pivot must fail this test.
            var first=Positions();
            var feet=new int[Count];
            for(int tick=0;tick<48;tick++)
            {
                Step(.0625f);
                for(int i=0;i<Count;i++)
                {
                    if(Vector3.Dot(guests[i].position-eye.transform.position,eye.transform.forward)>=0)
                        Assert.Fail($"Guest {i} entered view during offscreen exercise");
                    float lead=Lead(i);
                    if(lead>.15f) feet[i]|=1;
                    if(lead<-.15f) feet[i]|=2;
                }
            }
            var held=Positions();
            var foot=new Vector3[Count];
            for(int i=0;i<Count;i++)
            {
                Assert.AreEqual(3,feet[i],"No alternating stride on guest "+i);
                Assert.Greater(Vector3.Distance(first[i],held[i]),1,"Offscreen guest "+i);
                foot[i]=left[i].position;
            }
            var view=eye.transform.position;
            Call("SetHold",true);
            foreach(int preset in new[]{3,0,1,2})
            {
                Call("ToggleDetail");
                Step(.5f,Vector2.up,Vector2.right);
                Assert.AreEqual(preset,Read<int>("detailIndex"));
                Assert.AreEqual(preset!=0,doors.gameObject.activeInHierarchy);
                Assert.AreEqual(4,Read<float>("time"));
                Assert.AreEqual(view,eye.transform.position);
                if(preset==0) continue;
                CollectionAssert.AreEqual(held,Positions());
                for(int i=0;i<Count;i++)
                    Assert.Less(Vector3.Distance(foot[i],left[i].position),.001f,"Foot drift on guest "+i);
            }
            Call("SetDetail",0);
            Call("SetHold",false);
            var reference=Positions();
            Step(.5f);
            int walkers=0;
            for(int i=0;i<Count;i++) if(reference[i]!=guests[i].position) walkers++;
            Assert.AreEqual(6,walkers);
            Call("SetDetail",2);
            Call("SetHold",true);
            Call("Begin");
            Assert.IsFalse(Read<bool>("holdPose"));
            Assert.AreEqual(0,Read<float>("time"));
            Assert.AreEqual(home,eye.transform.position);
            CollectionAssert.AreEqual(start,Positions());
            Step(4,Vector2.right);
            CollectionAssert.AreEqual(held,Positions());
            Assert.That(eye.transform.position.x,Is.InRange(.5f,.69f));
            yield break;
        }

        [UnityTest]
        public IEnumerator InterruptedTrialsRestoreTheReducedCrowdClockAndFeetWithoutExport()
        {
            Call("Begin");
            Call("SetDensity",12);
            Call("SetDetail",3);
            Call("SetMenu",false);
            Step(.875f,Vector2.up,Vector2.left);
            Call("SetMenu",true);
            var view=eye.transform.position;
            var at=Positions();
            var foot=right[11].position;
            Call("CloseUp");
            Call("StartLong");
            Assert.IsNull(Read<Coroutine>("benchmark"));
            Call("CloseUp");
            foreach(var (run,detail) in new[]{("StartLong",3),("StartBenchmark",0),("StartProfile",1),("StartLong",3)})
            {
                Call(run);
                Assert.IsNotNull(Read<Coroutine>("benchmark"));
                Assert.AreEqual(detail,Read<int>("detailIndex"));
                Assert.AreEqual(Count,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
                if(run=="StartLong") Call("OnApplicationFocus",false);
                else Call("CancelBenchmark");
                Assert.IsNull(Read<Coroutine>("benchmark"));
                Assert.IsNull(Read<string>("benchmarkFile"));
                Assert.IsTrue(Read<bool>("menuOpen"));
                Assert.AreEqual(3,Read<int>("detailIndex"));
                Assert.IsTrue(doors.gameObject.activeInHierarchy);
                Assert.AreEqual(.875f,Read<float>("time"));
                Assert.AreEqual(view,eye.transform.position);
                Assert.AreEqual(12,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
                for(int i=0;i<12;i++) Assert.AreEqual(at[i],guests[i].position);
                Assert.Less(Vector3.Distance(foot,right[11].position),.001f);
                Call("OnApplicationFocus",true);
            }
            yield break;
        }
    }
}
#endif
