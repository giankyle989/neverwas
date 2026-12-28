using UnityEngine;
using static UnityEngine.Mathf;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        // Walker's 25 authored poses at 24 Hz have distinct endpoints.
        // Reserve one more key interval to carry the swing back to pose 0.
        // The planted toe retreats about 66 mm per key on a straight path.
        const int GaitSamples=24*4+1, GaitPeriod=25*4;
        const float GaitMetres=.066f*25;
        Pose[] gait,stance;
        Pose standingBody;
        int[] gaitBones,legBones;
        Pose[] neckFrames;

        static Pose LocalPose(Transform joint)
        {
            joint.GetLocalPositionAndRotation(out var p,out var q);
            return new Pose(p,q);
        }

        // All guests were cloned from the same planted pose. Sample the
        // one-second walk on the first rig before its first conversation.
        // Include the hip displacement and the same elbow and wrist work
        // as the original walkers. Each guest still aims his own head.
        void PrepareGait()
        {
            var g=guests[0];
            standingBody=LocalPose(g.body);
            stance=System.Array.ConvertAll(g.bones,LocalPose);
            int count=stance.Length;
            gait=new Pose[GaitSamples*count];
            if(enduranceStudy) neckFrames=new Pose[GaitSamples];
            var active=new bool[count];
            var scale=g.pivot.localScale;
            var headScale=g.head.localScale;
            g.pivot.localScale=Vector3.one;
            for(int frame=0;frame<GaitSamples;frame++)
            {
                Stride(g,frame/(float)(GaitSamples-1));
                for(int j=0;j<count;j++)
                {
                    var pose=LocalPose(g.bones[j]);
                    gait[frame*count+j]=pose;
                    if(g.bones[j]!=g.head && (pose.position!=stance[j].position ||
                        pose.rotation!=stance[j].rotation)) active[j]=true;
                }
                if(enduranceStudy)
                {
                    // Cache the direction from the neck to headfront and
                    // the parent rotation, both in unscaled walker space.
                    g.head.localRotation=g.neck;
                    neckFrames[frame]=new Pose(
                        g.pivot.InverseTransformVector(g.front.position-g.head.position),
                        Quaternion.Inverse(g.pivot.rotation)*g.head.parent.rotation);
                }
            }
            g.pivot.localScale=scale;
            g.head.localScale=headScale;
            RestoreStance(g);
            var indices=new System.Collections.Generic.List<int>();
            for(int j=0;j<count;j++)
                if(active[j]) indices.Add(j);
            gaitBones=indices.ToArray();
            if(enduranceStudy)
                legBones=indices.FindAll(j=>limbs[0].toe.IsChildOf(g.bones[j]) ||
                    limbs[1].toe.IsChildOf(g.bones[j])).ToArray();
        }

        void RestoreStance(Guest g)
        {
            g.body.SetLocalPositionAndRotation(standingBody.position,standingBody.rotation);
            for(int j=0;j<stance.Length;j++)
                g.bones[j].SetLocalPositionAndRotation(stance[j].position,stance[j].rotation);
            g.inFlow=false;
        }

        void FlowStride(Guest g,bool legsOnly,bool distant)
        {
            if(!g.inFlow)
            {
                g.body.SetLocalPositionAndRotation(V(0,.008f,0),Quaternion.identity);
                g.inFlow=true;
            }
            // Distance is continuous through the doorway and the lap seam.
            // Offset the starting foot so neighbours don't march in step.
            float frame=Repeat(g.travel/(GaitMetres*g.strideScale)+g.id*.618034f,1)*GaitPeriod;
            int index=Min(FloorToInt(frame),GaitSamples-1);
            float blend=frame-index;
            if(index==GaitSamples-1) blend/=GaitPeriod-index;
            int a=index*stance.Length;
            int b=(index+1)%GaitSamples*stance.Length;
            foreach(int j in legsOnly?legBones:gaitBones)
            {
                ref var first=ref gait[a+j];
                ref var second=ref gait[b+j];
                g.bones[j].SetLocalPositionAndRotation(
                    Vector3.LerpUnclamped(first.position,second.position,blend),
                    Quaternion.LerpUnclamped(first.rotation,second.rotation,blend));
            }
            if(!distant || legsOnly) return;

            // Beyond notice range the glance depends only on the walker's
            // orientation. Work in pivot space to avoid repeated propagation
            // from the moving hips to the eyes and back through the rig.
            var firstNeck=neckFrames[index];
            var secondNeck=neckFrames[(index+1)%GaitSamples];
            var axis=Vector3.LerpUnclamped(firstNeck.position,secondNeck.position,blend);
            var parent=Quaternion.LerpUnclamped(firstNeck.rotation,secondNeck.rotation,blend);
            float phase=g.id*2.716f;
            var glance=Quaternion.Euler(3+2*Sin(time*1.87f+phase),Sin(phase+time)*5,0)*Vector3.forward;
            var turn=Quaternion.FromToRotation(Vector3.Scale(axis,g.scale),glance);
            var tilt=Quaternion.AngleAxis(3.4f*Sin(time*.82f+phase),glance);
            g.head.localRotation=Quaternion.Inverse(parent)*tilt*turn*parent*g.neck;
        }
    }
}
