#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using System.Reflection;
using Neverwas.Simulation;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Neverwas.Tests
{
    public sealed class EvacuationTests
    {
        const BindingFlags Instance=BindingFlags.NonPublic | BindingFlags.Instance;
        const int Count=150, First=2;
        readonly Transform[] guests=new Transform[Count];
        MonoBehaviour game;
        Transform eye;
        EvacuationAttempt Run => Read<EvacuationAttempt>("rescue");
        T Read<T>(string field) => (T)game.GetType().GetField(field,Instance).GetValue(game);
        void Call(string name,params object[] args) => game.GetType().GetMethod(name,Instance).Invoke(game,args);
        void Key(KeyCode key) => Call("EvacuationKey",key);
        void Step(double dt,Vector2 move=default,Vector2 look=default) => Call("EvacuationStep",dt,move,look);
        Vector3[] Positions() => System.Array.ConvertAll(guests,g=>g.position);

        [UnitySetUp]
        public IEnumerator Load()
        {
            var type=System.Type.GetType("Neverwas.Study.Passage, Assembly-CSharp",true);
            var preview=type.GetField("previewEvacuation",BindingFlags.NonPublic | BindingFlags.Static);
            preview.SetValue(null,true);
            try
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Neverwas/Passage/Passage.unity",
                    new LoadSceneParameters(LoadSceneMode.Single));
                yield return null;
            }
            finally { preview.SetValue(null,false); }
            game=(MonoBehaviour)GameObject.Find("Passage 03").GetComponent(type);
            eye=Camera.main.transform;
            Call("OnApplicationFocus",true);
            Assert.IsTrue(Read<bool>("evacuation"));
            Assert.IsFalse(Read<bool>("autoRunning"));
            Assert.IsFalse(Read<bool>("rescueStarted"));
            Assert.IsTrue(Read<bool>("finishStudy"));
            Assert.AreEqual(1,Read<int>("detailIndex"));
            var pipeline=GraphicsSettings.currentRenderPipeline;
            Assert.AreEqual(1f,pipeline.GetType().GetProperty("renderScale").GetValue(pipeline));
            Assert.AreEqual(Count,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
            for(int i=0;i<Count;i++) guests[i]=game.transform.Find("Guest "+i);
        }

        [TearDown]
        public void Restore()
        {
            if(game) game.enabled=false;
        }

        // Predict the actual identities using the queues at launch, independently of
        // the final flags. Each side has 60 seats. A packed pair leaves every 1.05 s.
        void CheckManifest(int pairs)
        {
            Assert.IsTrue(Run.Finished);
            var control=Read<EvacuationAttempt>("control");
            Assert.IsTrue(control.Finished);
            var start=new EvacuationAttempt();
            var ids=Enumerable.Range(0,Count).ToArray();
            var port=ids.Where(i=>start.Side(i)==0).OrderBy(start.Remaining).Take(60).ToArray();
            var changed=ids.Where(i=>start.Side(i)==1).GroupBy(start.Lane)
                .SelectMany(lane=>lane.OrderBy(start.Remaining).Take(pairs)).ToArray();
            var saved=port.Concat(changed).ToArray();
            Call("PrepareManifest");
            var lists=Read<int[][]>("manifestIDs");
            CollectionAssert.AreEqual(ids,lists[0]);
            CollectionAssert.AreEquivalent(saved,lists[1]);
            CollectionAssert.AreEquivalent(ids.Except(saved),lists[2]);
            CollectionAssert.AreEquivalent(changed,lists[3]);
            Assert.AreEqual(60,Run.Boarded(0));
            Assert.AreEqual(2*pairs,Run.Boarded(1));
            Assert.AreEqual(Count,ids.Select(Run.Name).Distinct().Count());
            foreach(int i in ids)
            {
                Assert.AreEqual(start.Name(i),Run.Name(i));
                Assert.AreEqual(start.Name(i),control.Name(i));
                Assert.AreEqual(port.Contains(i),control.Saved(i));
                Assert.AreEqual(saved.Contains(i),Run.Saved(i));
                if(Run.Saved(i)) Assert.AreEqual(Run.ExitedAt(i)+12,Run.BoardedAt(i),1e-8);
                else Assert.IsNotEmpty(Run.Reason(i));
            }
            Call("FilterManifest",3);
            Call("SelectRow",Count);
            Assert.AreEqual(Mathf.Max(0,changed.Length-1),Read<int>("manifestRow"));
            Assert.AreEqual(Mathf.Max(0,changed.Length-10),Read<int>("manifestTop"));
        }

        [UnityTest]
        public IEnumerator FirstWalkFocusLossWaitAndRetryKeepOneClockAndOneManifest()
        {
            var home=eye.position;
            var start=Positions();
            Step(4,Vector2.up);
            Assert.AreEqual(0,Run.Seconds);
            Key(KeyCode.Return);
            Key(KeyCode.E);
            Assert.IsFalse(Run.Open,"Reached the lever from spawn");
            Step(10,Vector2.up);
            Assert.IsTrue(Read<bool>("inReach"));
            var view=eye.position;
            var held=Positions();
            Key(KeyCode.Tab);
            Assert.IsTrue(Read<bool>("confirmDeparture"));
            Step(30,Vector2.up);
            Key(KeyCode.Escape);
            Assert.IsFalse(Read<bool>("confirmDeparture"));
            Assert.IsFalse(Read<bool>("rescuePaused"));
            Call("OnApplicationFocus",false);
            Step(30,Vector2.up);
            Call("OnApplicationFocus",true);
            Assert.IsTrue(Read<bool>("rescuePaused"));
            Step(30,Vector2.down);
            Key(KeyCode.E);
            Assert.IsFalse(Run.Open);
            Assert.AreEqual(10,Run.Seconds);
            Assert.AreEqual(view,eye.position);
            CollectionAssert.AreEqual(held,Positions());
            Key(KeyCode.Escape);
            var run=Run;
            int passenger=Enumerable.Range(0,Count).Where(i=>run.Side(i)==1)
                .OrderBy(i=>(guests[i].position-eye.position).sqrMagnitude).First();
            var chest=guests[passenger].GetComponentInChildren<SkinnedMeshRenderer>().bones.Single(b=>b.name=="Spine01");
            var angle=Quaternion.LookRotation(chest.position-eye.position).eulerAngles;
            Step(0,default,new Vector2(angle.y,-Mathf.DeltaAngle(0,angle.x))/1.65f);
            Assert.AreEqual(passenger,Read<int>("focusGuest"));
            Call("RememberPassenger");
            Assert.AreEqual(passenger,Read<int>("rememberedGuest"));
            Call("RememberPassenger");
            Assert.AreEqual(-1,Read<int>("rememberedGuest"));
            Call("RememberPassenger");
            Key(KeyCode.E);
            Step(1);
            Key(KeyCode.E);
            Assert.AreEqual(10,Run.OpenedAt);
            Key(KeyCode.Tab);
            Call("PrepareManifest");
            Assert.AreEqual(passenger,Read<int>("rememberedGuest"));
            Assert.AreEqual(passenger,Read<int[][]>("manifestIDs")[0][Read<int>("manifestRow")]);
            Assert.IsTrue(Run.Saved(passenger));
            Assert.IsFalse(Read<EvacuationAttempt>("control").Saved(passenger));
            Call("FilterManifest",3);
            Assert.AreEqual(passenger,Read<int[][]>("manifestIDs")[3][Read<int>("manifestRow")]);
            CheckManifest(30);
            Assert.AreEqual("Boat full",Run.Reason(23));
            Key(KeyCode.R);
            Assert.IsTrue(Read<bool>("rescueStarted"));
            Assert.IsFalse(Run.Open);
            Assert.AreEqual(0,Run.Seconds);
            Assert.AreEqual(-1,Read<int>("rememberedGuest"));
            Assert.IsNull(Read<int[][]>("manifestIDs"));
            Assert.AreEqual(1f,Read<AudioSource>("room").volume);
            Assert.AreEqual(home,eye.position);
            Assert.AreEqual(Vector3.forward,eye.forward);
            CollectionAssert.AreEqual(start,Positions());
            Assert.AreEqual(Count,game.GetComponentsInChildren<SkinnedMeshRenderer>().Length);
            Step(10,Vector2.up);
            Key(KeyCode.E);
            Key(KeyCode.Escape);
            Assert.IsTrue(Read<bool>("rescuePaused"));
            Key(KeyCode.R);
            Assert.IsFalse(Read<bool>("rescuePaused"));
            Assert.IsFalse(Run.Open);
            Assert.AreEqual(0,Run.Seconds);
            Key(KeyCode.Tab);
            Key(KeyCode.Tab);
            Step(20,Vector2.up);
            Key(KeyCode.E);
            Assert.AreEqual(75,Run.Seconds);
            Assert.IsFalse(Run.Open);
            CheckManifest(0);
            Assert.AreEqual("Door stayed closed",Run.Reason(First));
            yield break;
        }

        [UnityTest]
        public IEnumerator WalkFromBothDirectionsAndTestTheLastBoardingTick()
        {
            Key(KeyCode.Return);
            foreach(var (release,pairs) in new[]{(40d,21),(60.999,1),(61d,1),(61.001,0)})
            {
                Step(12,Vector2.up);
                Assert.IsFalse(Read<bool>("inReach"));
                Key(KeyCode.E);
                Assert.IsFalse(Run.Open);
                Step(1,Vector2.down);
                Assert.IsTrue(Read<bool>("inReach"));
                Step(release-13);
                Key(KeyCode.E);
                Assert.AreEqual(release,Run.OpenedAt,1e-8);
                Step(2);
                Assert.IsTrue(Run.Departed(First));
                Assert.AreEqual(23.7f,guests[First].position.z,.001f);
                Assert.IsFalse(Run.Saved(First));
                Step(11.999);
                Assert.IsFalse(Run.Saved(First));
                Step(80);
                CheckManifest(pairs);
                if(pairs==0) Assert.AreEqual("On the stairs",Run.Reason(First));
                Key(KeyCode.R);
            }
            yield break;
        }

        [UnityTest]
        public IEnumerator WaitingFeetPlantThenEveryPassengerWalksThroughTheCorrectDoor()
        {
            const int hz=8, release=18;
            var run=Run;
            var previous=Positions();
            var travel=new float[Count];
            var crossed=new bool[Count];
            var stride=new int[Count];
            var left=new Transform[Count];
            var right=new Transform[Count];
            for(int i=0;i<Count;i++)
            {
                var bones=guests[i].GetComponentInChildren<SkinnedMeshRenderer>().bones;
                left[i]=bones.Single(b=>b.name=="LeftFoot");
                right[i]=bones.Single(b=>b.name=="RightFoot");
            }
            var planted=left[First].position;
            var lever=Read<Transform>("releaseLever");
            var closed=lever.localRotation;
            float minGap=float.PositiveInfinity;
            Key(KeyCode.Return);
            for(int frame=0;frame<=70*hz;frame++)
            {
                if(frame>0) Step(1d/hz,frame<=10*hz?Vector2.up:Vector2.zero);
                if(frame==release*hz)
                {
                    Assert.AreEqual(75,Enumerable.Range(0,Count).Count(i=>run.Side(i)==1 && run.Speed(i)==0));
                    Assert.AreEqual(closed,lever.localRotation);
                    Key(KeyCode.E);
                    Assert.IsTrue(run.Open);
                }
                if(frame<=release*hz && Vector3.Distance(left[First].position,planted)>.001f)
                    Assert.Fail($"Idle foot moved at {run.Seconds}s");
                if(frame==(release+1.25)*hz)
                {
                    Assert.Greater(Quaternion.Angle(closed,lever.localRotation),80);
                    foreach(string door in new[]{"starboardLeft","starboardRight"})
                        Assert.AreEqual(90,Quaternion.Angle(Quaternion.identity,Read<Transform>(door).localRotation),.1);
                    Assert.Greater(guests[First].position.z,22.5f);
                }
                if(frame%hz==0)
                {
                    var layer=Read<MeshRenderer>("contactBatch");
                    Assert.IsTrue(layer.enabled);
                    var marks=layer.sharedMaterial.GetMatrixArray("_ShoeMatrices");
                    for(int i=0;i<Count;i++)
                        if(marks[i]!=guests[i].localToWorldMatrix)
                            Assert.Fail($"Stale contact on guest {i} at {run.Seconds}s");
                }
                for(int i=0;i<Count;i++)
                {
                    var at=guests[i].position;
                    if(!guests[i].gameObject.activeInHierarchy)
                    {
                        if(!crossed[i] || at.y>=0) Assert.Fail($"Guest {i} disappeared before clearing the door");
                        previous[i]=at;
                        continue;
                    }
                    int side=run.Side(i)==0?-1:1;
                    bool through=run.Departed(i);
                    float distance=run.Travel(i)+(through?(float)(run.Seconds-run.ExitedAt(i))*1.2f:0);
                    var delta=at-previous[i];
                    if(Mathf.Abs(delta.magnitude-(distance-travel[i]))>.002f ||
                        Vector3.Dot(guests[i].forward,delta)<.97f*delta.magnitude-.0001f)
                        Assert.Fail($"Guest {i} at {run.Seconds}s moved {delta} for {distance-travel[i]} m travel");
                    if(!through && (side*at.x<1.34f || at.z>23.701f))
                        Assert.Fail($"Guest {i} outside their lane at {at}");
                    if(through && !crossed[i])
                    {
                        float x=run.Lane(i)==0?3.695f:2.795f;
                        Assert.AreEqual(x,side*at.x,.001f);
                        Assert.That(at.z,Is.InRange(23.699f,23.851f));
                        crossed[i]=true;
                    }
                    float lead=Vector3.Dot(left[i].position-right[i].position,guests[i].forward);
                    if(lead>.15f) stride[i]|=1;
                    if(lead<-.15f) stride[i]|=2;
                    for(int j=0;j<i;j++)
                    {
                        float gap=(at-previous[j]).sqrMagnitude;
                        if(gap<.82f*.82f)
                            Assert.Fail($"Guests {i} and {j} at {run.Seconds}s are {Mathf.Sqrt(gap)} m apart");
                        minGap=Mathf.Min(gap,minGap);
                    }
                    previous[i]=at;
                    travel[i]=distance;
                }
            }
            for(int i=0;i<Count;i++)
            {
                Assert.IsTrue(crossed[i],"Never left the hall "+i);
                Assert.AreEqual(3,stride[i],"No alternating footsteps "+i);
                Assert.IsFalse(guests[i].gameObject.activeSelf,"Still visible "+i);
            }
            Debug.Log($"Evacuation 70 s at {hz} Hz, minimum pivot separation {Mathf.Sqrt(minGap):F5} m");
            Step(5);
            CheckManifest(30);
            yield break;
        }
    }
}
#endif
