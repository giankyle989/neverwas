using UnityEngine;
using static UnityEngine.Mathf;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        const float DoorCentre=3.065f, PierSpacing=2.09f;
        static readonly float[] DoorDepths={4,14};

        // Two nested circuits per side. Sample the distance and elapsed time
        // once so seeking, holding a frame and looping all use the same walk.
        sealed class Circuit
        {
            struct Sample
            {
                public Vector3 point;
                public Quaternion rotation;
                public float metres,seconds;
            }

            const int N=2048;
            readonly Sample[] route=new Sample[N+1];
            public float Period => route[N].seconds;
            public readonly float inspection;

            public Circuit(int side,bool outer)
            {
                const float straight=24;
                float radius=outer?1.665f:.665f;
                float half=straight+PI*radius;
                float lastSpeed=0;
                for(int i=0;i<=N;i++)
                {
                    bool inbound=i<N/2 || i==N;
                    float d=(i%(N/2))*(half/(N/2));
                    int direction=inbound?-1:1;
                    float a=Max(0,d-straight)/radius;
                    float z=9+direction*(Min(d,straight)-12+radius*Sin(a));
                    float x=DoorCentre+direction*radius*Cos(a);
                    float open=Ease(0,2,Min(d,straight-d));
                    float speed=Lerp(outer?1.15f:.91f,1.36f,open);
                    // Gentle lateral variation on the open floor. Each pair
                    // draws closer at the lintel then fans out on departure.
                    x+=.051f*open*Sin(z*1.06f+side+direction);
                    foreach(float door in DoorDepths)
                    {
                        float offset=(z-door)*direction;
                        float throat=1-Ease(.3f,2.85f,Abs(offset));
                        x+=direction*(outer?-.087f:.087f)*throat;
                        // Compress headways on approach. Start to pick up
                        // speed again as the front of the queue passes through.
                        speed=Min(speed,Lerp(.68f,1.36f,Ease(.7f,3,Abs(offset+.85f))));
                    }
                    ref var s=ref route[i];
                    s.point=V(side*x,0,z);
                    if(i>0)
                    {
                        var prev=route[i-1];
                        float step=Vector3.Distance(s.point,prev.point);
                        s.metres=prev.metres+step;
                        s.seconds=prev.seconds+2*step/(lastSpeed+speed);
                        if(inbound && prev.point.z>1.55f && z<=1.55f) inspection=s.seconds;
                    }
                    lastSpeed=speed;
                }
                for(int i=0;i<N;i++)
                    route[i].rotation=Quaternion.LookRotation(route[i+1].point-route[(i+N-1)%N].point);
                route[N].rotation=route[0].rotation;
            }

            public void Place(Guest guest,float t,float start)
            {
                float elapsed=t+start;
                int lap=FloorToInt(elapsed/Period);
                float local=elapsed-lap*Period;
                int lo=0,hi=N;
                while(hi-lo>1)
                {
                    int mid=(hi+lo)/2;
                    if(route[mid].seconds<=local) lo=mid;
                    else hi=mid;
                }
                var a=route[lo];
                var b=route[hi];
                float f=InverseLerp(a.seconds,b.seconds,local);
                var at=Vector3.LerpUnclamped(a.point,b.point,f);
                guest.travel=lap*route[N].metres+LerpUnclamped(a.metres,b.metres,f);
                guest.pivot.SetPositionAndRotation(at,Quaternion.LerpUnclamped(a.rotation,b.rotation,f));
            }
        }

        (Circuit path,float start,Pose standing)[] routes;

        void PrepareFlow()
        {
            if(evacuation)
            {
                PrepareEvacuationRoutes();
                return;
            }
            routes=new (Circuit,float,Pose)[ScaleCount];
            var paths=new[]{new Circuit(-1,true),new Circuit(-1,false),new Circuit(1,true),new Circuit(1,false)};
            for(int i=0;i<ScaleCount;i++)
            {
                // 35 inside, 40 outside. Spread the lower density tiers
                // around each circuit. 13 is coprime to both counts.
                int lane=i<140?i%4:2*(i%2);
                int count=lane%2==0?40:35;
                int order=i<140?i/4:35+(i-140)/2;
                var path=paths[lane];
                float slot=(order*13)%count+.048f*Sin(i*4.7f);
                float start=path.inspection-4.6f+lane*3.71f+slot*path.Period/count;
                var pivot=guests[i].pivot;
                routes[i]=(path,start,new Pose(pivot.position,pivot.rotation));
            }
        }

        void SyncFlow()
        {
            if(!flowStudy) return;
            flowDoors.gameObject.SetActive(Moving);
            if(Moving) return;
            foreach(var guest in guests)
            {
                var pose=routes[guest.id].standing;
                guest.pivot.SetPositionAndRotation(pose.position,pose.rotation);
                guest.travel=0;
            }
        }

        void PlaceFlow(float t)
        {
            if(evacuation)
            {
                PlaceEvacuation();
                return;
            }
            for(int i=0;i<guestCount;i++)
                routes[i].path.Place(guests[i],t,routes[i].start);
        }

        static Vector3 InAisle(Vector3 p) => V(Clamp(p.x,-.68f,.68f),p.y,Clamp(p.z,-5.25f,23.25f));

        void GuardFlowCamera()
        {
            if(!flowStudy || inspecting) return;
            var p=eye.transform.position;
            // On return to 08, a walker can be passing the edge of the rug.
            var safe=Moving?InAisle(p):ClearGuests(p,p);
            if(p==safe) return;
            eye.transform.position=safe;
            PoseReception();
        }
    }
}
