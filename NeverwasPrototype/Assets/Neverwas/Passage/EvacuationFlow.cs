using Neverwas.Simulation;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        const float ExitX=3.245f, ExitZ=23.7f, LaneOffset=.45f;
        EvacuationRoute[] evacuationRoutes;

        // Sample backwards from the threshold. The bends, small deviations
        // around the piers and final approach all consume real stride length.
        sealed class EvacuationRoute
        {
            const int Steps=2048;
            readonly Pose[] route=new Pose[Steps+1];
            readonly float[] metres=new float[Steps+1];
            readonly int side;
            readonly float doorX;

            public EvacuationRoute(int side,bool outer)
            {
                this.side=side;
                doorX=ExitX+(outer?LaneOffset:-LaneOffset);
                const float straight=ExitZ+3;
                float radius=outer?1.665f:.665f;
                float bend=PI*radius;
                for(int i=0;i<=Steps;i++)
                {
                    float d=i*((straight*2+bend)/Steps);
                    float angle=Clamp(d-straight,0,bend)/radius;
                    float z=ExitZ-Min(d,straight)-radius*Sin(angle)+Max(0,d-straight-bend);
                    float x=DoorCentre+radius*Cos(angle);
                    if(z>-3)
                    {
                        int direction=d<straight?1:-1;
                        x+=.043f*Ease(-3,-1,z)*Sin(z*1.06f+side+direction);
                        foreach(float door in DoorDepths)
                        {
                            // Keep both shoulders clear even when a line
                            // comes to rest beside the projecting woodwork.
                            float lane=DoorCentre+direction*(outer?1.47f:.62f);
                            x=Lerp(lane,x,Ease(.32f,2.85f,Abs(z-door)));
                        }
                        if(direction==1) x=Lerp(x,doorX,Ease(16,22.4f,z));
                    }
                    var point=V(side*x,0,z);
                    route[i].position=point;
                    if(i>0) metres[i]=metres[i-1]+Vector3.Distance(route[i-1].position,point);
                }
                for(int i=0;i<=Steps;i++)
                    route[i].rotation=Quaternion.LookRotation(route[Max(0,i-1)].position-route[Min(i+1,Steps)].position);
            }

            public Pose Approach(float remaining)
            {
                int lo=0,hi=Steps;
                while(hi-lo>1)
                {
                    int mid=(lo+hi)/2;
                    if(metres[mid]<=remaining) lo=mid;
                    else hi=mid;
                }
                float f=InverseLerp(metres[lo],metres[hi],remaining);
                return new Pose(Vector3.LerpUnclamped(route[lo].position,route[hi].position,f),
                    Quaternion.LerpUnclamped(route[lo].rotation,route[hi].rotation,f));
            }

            // Continue into the passage and turn behind the clock wall.
            // From every point on the central promenade both lanes are out
            // of sight before x reaches one metre. Boarding belongs to rescue.
            public Pose BeyondDoor(float distance)
            {
                const float straight=1.75f, centre=2;
                float radius=doorX-centre;
                float angle=Clamp((distance-straight)/radius,0,PI*.5f);
                float x=centre+radius*Cos(angle)-Max(0,distance-straight-radius*PI*.5f);
                float z=ExitZ+Min(distance,straight)+radius*Sin(angle);
                // The batched shoe layer reads even disabled transforms.
                return new Pose(V(side*Max(x,1),x<1?-3:0,z),Quaternion.Euler(0,-side*angle*Rad2Deg,0));
            }
        }

        void PrepareEvacuationRoutes()
        {
            evacuationRoutes=new[]{new EvacuationRoute(-1,true),new EvacuationRoute(-1,false),
                new EvacuationRoute(1,true),new EvacuationRoute(1,false)};
        }

        void PlaceEvacuation()
        {
            PoseRelease();
            for(int i=0;i<guestCount;i++)
            {
                var guest=guests[i];
                var route=evacuationRoutes[2*rescue.Side(i)+rescue.Lane(i)];
                bool through=rescue.Departed(i);
                float beyond=through?(float)(rescue.Seconds-rescue.ExitedAt(i))*EvacuationAttempt.WalkSpeed:0;
                var pose=through?route.BeyondDoor(beyond):route.Approach(rescue.Remaining(i));
                var root=guest.pivot;
                bool visible=pose.position.y==0;
                if(visible!=root.gameObject.activeSelf) root.gameObject.SetActive(visible);
                if(!visible && root.position.y<0) continue;
                root.SetPositionAndRotation(pose.position,pose.rotation);
                guest.travel=rescue.Travel(i)+beyond;
                float waiting=through?0:1-Ease(.02f,.9f,rescue.Speed(i));
                if(guest.waiting>0 && waiting==0) RestoreStance(guest);
                guest.waiting=waiting;
            }
        }

        // Compress the last step into the planted stance sampled by PrepareGait.
        // Keep the idle motion above the waist so a long wait never slides.
        void QueueStance(Guest g)
        {
            float weight=g.waiting;
            if(weight<1)
            {
                FlowStride(g,false,false);
                g.body.localRotation=Quaternion.Lerp(Quaternion.identity,standingBody.rotation,weight);
                foreach(int j in gaitBones)
                {
                    var bone=g.bones[j];
                    bone.SetLocalPositionAndRotation(Vector3.Lerp(bone.localPosition,stance[j].position,weight),
                        Quaternion.Lerp(bone.localRotation,stance[j].rotation,weight));
                }
            }
            else if(g.inFlow) RestoreStance(g);

            float t=time+g.id*2.716f;
            float shift=Sin(t*.94f);
            var lean=Quaternion.Euler(Sin(t*1.82f)*2,shift*9,Sin(t*.67f)*2);
            g.spine.localRotation=Quaternion.Lerp(g.spine.localRotation,g.torso*lean,weight);
            int hand=g.id%2;
            var elbow=g.arms[hand].elbow;
            float lift=Ease(.18f,.96f,Sin(t*1.24f));
            var flex=Quaternion.Euler(-19*lift,0,shift*4);
            elbow.localRotation=Quaternion.Lerp(elbow.localRotation,g.lowerRest[hand]*flex,weight);
        }
    }
}
