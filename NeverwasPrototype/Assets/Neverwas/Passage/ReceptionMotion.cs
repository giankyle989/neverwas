using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        // A new mesh invalidates the sampled pose, but it doesn't move the
        // viewer across an entry or exit distance. Track those separately.
        struct ViewBands
        {
            public bool near,far,remote,shadowOff,shortShadowOff;
        }

        sealed class Guest
        {
            public readonly int id;
            public readonly Transform pivot,body,head,front,spine;
            public readonly Transform[] bones;
            public readonly SkinnedMeshRenderer skin;
            public readonly bool motionVectors;
            public readonly MeshRenderer contactLayer;
            public readonly Side[] arms = { new Side(), new Side() };
            public readonly Quaternion torso, neck;
            public readonly Quaternion[] upperRest=new Quaternion[2], lowerRest=new Quaternion[2];
            public readonly float path,height,strideScale;
            public readonly Vector3 scale;
            public int turn,members,lastPose;
            public float beat,travel,waiting;
            public bool near,far,remote,shadowOff,inFlow,dressed,skipCaster;
            public ViewBands bands,savedBands;

            public Guest(int id,Transform pivot,Transform body,float path)
            {
                this.id=id;
                this.pivot=pivot;
                this.body=body;
                this.path=path;
                height=1+.058f*Sin(id*8.27f);
                scale=V(1+.103f*Cos(1.3f+id*4.42f),height,1+.06f*Cos(id*2.54f));
                pivot.localScale=scale;
                strideScale=scale.z;
                skin=body.GetComponentInChildren<SkinnedMeshRenderer>();
                motionVectors=skin.skinnedMotionVectors;
                contactLayer=pivot.Find("Contact").GetComponent<MeshRenderer>();
                bones=skin.bones;
                Transform Bone(string name) => System.Array.Find(bones,b=>b.name==name);
                head=Bone("Head");
                if(path<0)
                    head.localScale=Vector3.Scale(head.localScale,
                        V(1+.054f*Sin(id*2.45f),1+.034f*Sin(id*5.08f),1+.019f*Sin(id*1.65f)));
                front=Bone("headfront");
                spine=Bone("Spine01");
                torso=spine.localRotation;
                neck=head.localRotation;
                for(int i=0;i<2;i++)
                {
                    var arm=arms[i];
                    var prefix=i==0?"Left":"Right";
                    arm.arm=Bone(prefix+"Arm");
                    arm.elbow=Bone(prefix+"ForeArm");
                    arm.hand=Bone(prefix+"Hand");
                    upperRest[i]=arm.arm.localRotation;
                    lowerRest[i]=arm.elbow.localRotation;
                }
            }

            public const float Speed=1.24f;

            // Two straight stretches joined by semicircles. Arc length drives
            // the walk cycle through the bends as well as on the straights.
            public void PlaceWalker(float t)
            {
                if(path<0) return;
                const float radius=.99f, bottom=3.75f, top=20.6f;
                const float length=top-bottom, half=length+PI*radius;
                float d=Repeat(path+Speed*t,2*half);
                bool returning=d>=half;
                if(returning) d-=half;
                float a=Max(0,d-length)/radius;
                float z=Min(d,length)+radius*Sin(a);
                float x=radius*Cos(a);
                pivot.SetPositionAndRotation(returning?V(-x,0,bottom+z):V(x,0,top-z),
                    Quaternion.Euler(0,(returning?0:180)+a*Rad2Deg,0));
            }
        }

        readonly Plane[] receptionPlanes=new Plane[6];
        (Vector3 position,float rangeSquared)[] pendantLights;
        int probeFrame;

        void PrepareCasterVisibility()
        {
            probeFrame=Time.frameCount;
            pendantLights=new (Vector3,float)[gallerySpots.Count];
            for(int i=0;i<pendantLights.Length;i++)
            {
                var spot=gallerySpots[i].GetComponent<Light>();
                float reach=spot.range+.2f;
                pendantLights[i]=(spot.transform.position,reach*reach);
            }
            RenderPipelineManager.beginCameraRendering+=SelectVisibleCasters;
        }

        void SelectVisibleCasters(ScriptableRenderContext context,Camera camera)
        {
            if(!CrowdFast12 || !isActiveAndEnabled || guestCount==0 || shoeTransforms==null) return;
            // Only the main eye uses this test. Restore every caster for
            // the probe and editor. Recheck the projection even on a held
            // pose as the window can change size while a face is frozen.
            bool cull=camera==eye && Time.frameCount>probeFrame+1 && pendantLights.Length>0;
            if(cull) GeometryUtility.CalculateFrustumPlanes(camera,receptionPlanes);
            for(int i=0;i<guestCount;i++)
            {
                var g=guests[i];
                bool skip=cull && !g.near && !g.shadowOff && ShadowOutsideView(shoeTransforms[i].GetColumn(3));
                if(g.skipCaster==skip) continue;
                g.skipCaster=skip;
                ApplyCrowdMaterial(g.skin,CrowdMaterial(g.near,g.far,true,g.shadowOff),skip);
            }
        }

        bool ShadowOutsideView(Vector3 pivot)
        {
            // Use the full stride envelope, including margin for the shadow
            // bias and filter footprint. Reject only when a single plane
            // separates the camera from the guest AND every possible shadow.
            var box=new Bounds(pivot+Vector3.up,V(2.2f,2.8f,2.2f));
            foreach(var plane in receptionPlanes)
            {
                var n=plane.normal;
                float edge=plane.GetDistanceToPoint(box.center)+
                    1.1f*(Abs(n.x)+Abs(n.z))+1.4f*Abs(n.y);
                if(edge>=0) continue;
                bool reaches=false;
                foreach(var lamp in pendantLights)
                {
                    // At the box the ray's signed distance is at most edge.
                    // Past it only a lamp farther outside can shine back in.
                    // Crossing requires travel of at least
                    // |source| * distanceToBox / (edge - source).
                    float source=plane.GetDistanceToPoint(lamp.position);
                    if(source>=edge) continue;
                    float toward=edge-source;
                    if(source*source*box.SqrDistance(lamp.position)>toward*toward*lamp.rangeSquared) continue;
                    reaches=true;
                    break;
                }
                if(!reaches) return true;
            }
            return false;
        }

        // A close-up holds the pose, so a benchmark and an inspection cannot
        // nest. Both can reuse one snapshot per guest.
        void SaveViewBands()
        {
            for(int i=0;i<guestCount;i++)
            {
                var guest=guests[i];
                guest.savedBands=guest.bands;
                guest.bands=default;
                guest.lastPose=-1;
            }
        }

        void RestoreViewBands()
        {
            for(int i=0;i<guestCount;i++)
            {
                var guest=guests[i];
                guest.bands=guest.savedBands;
                guest.lastPose=-1;
            }
            PoseReception();
        }

        void PoseReception()
        {
            var viewer=eye.transform.position;
            GeometryUtility.CalculateFrustumPlanes(eye,receptionPlanes);
            float nearDistance=lightGuests?2.4f:5.25f;
            bool optimize=Optimized;
            bool efficient=Efficient;
            bool moving=Moving;
            bool tuned=Tuned;
            bool fastCrowd=CrowdFast12;
            if(moving)
            {
                if(gait==null) PrepareGait();
                PlaceFlow(time);
                if(finishStudy) UpdateContacts(CrowdFast12);
            }
            for(int i=0;i<guestCount;i++)
            {
                var g=guests[i];
                if(evacuation && !g.pivot.gameObject.activeSelf) continue;
                if(!moving)
                {
                    if(g.inFlow) RestoreStance(g);
                    g.PlaceWalker(time);
                }
                // The contact batch has already read these pivot transforms.
                Vector3 p=fastCrowd ? (Vector3)shoeTransforms[i].GetColumn(3) : g.pivot.position;
                float distance=Vector3.Distance(viewer,p+Vector3.up*1.5f);
                // Keep a full stride and outstretched hands inside the margin.
                // The wider exit bounds prevent rapid swaps at the frame edge.
                bool retain=performanceStudy ? g.bands.near : g.near && g.lastPose>=0;
                float width=retain?2.2f:1.7f;
                bool close=distance<nearDistance+(retain?.6f:0) && GeometryUtility.TestPlanesAABB(
                    receptionPlanes,new Bounds(p+Vector3.up,V(width,retain?2.8f:2.3f,width)));
                // Track exits even when a preset doesn't use that mesh.
                if(performanceStudy)
                {
                    g.bands.near=close;
                    g.bands.far=distance>(g.bands.far?6.75f:7.5f);
                    g.bands.remote=efficiencyStudy && distance>(g.bands.remote?12.5f:14);
                    g.bands.shadowOff=distance>OptimizedShadowDistance+(g.bands.shadowOff?1:2);
                    g.bands.shortShadowOff=efficiencyStudy &&
                        distance>EfficientShadowDistance+(g.bands.shortShadowOff?1:2);
                }
                // Let URP finish fading the shadows before retiring casters.
                // A metre of extra reach covers the stride and hand movement.
                // Every guest retains the independent shadow at their shoes.
                bool shadowOff=efficient ? g.bands.shortShadowOff : optimize && g.bands.shadowOff;
                bool shadowChange=shadowOff!=g.shadowOff;
                if(shadowChange)
                {
                    g.skin.shadowCastingMode=shadowOff?ShadowCastingMode.Off:ShadowCastingMode.On;
                    g.shadowOff=shadowOff;
                }
                bool far=optimize && g.bands.far;
                bool remote=efficient && g.bands.remote;
                if(g.lastPose<0 || close!=g.near || far!=g.far || remote!=g.remote)
                {
                    DressGuest(g.skin,g.id,close,far,remote);
                    if(!close && (!fastCrowd || g.near))
                    {
                        g.skin.GetPropertyBlock(expression);
                        expression.SetVector("_Gaze",Vector4.zero);
                        g.skin.SetPropertyBlock(expression);
                    }
                    g.near=close;
                    g.far=far;
                    g.remote=remote;
                    g.lastPose=-1;
                }
                else if(tuned && far && shadowChange)
                {
                    g.skipCaster=false;
                    g.skin.sharedMaterial=CrowdMaterial(close,far,true,shadowOff);
                }

                // Stagger distant conversations across frames. Never undersample
                // a nearby face or a walking foot.
                bool standing=!moving && g.path<0;
                if(!close && standing)
                {
                    int rate=remote?8:efficient && far?12:15;
                    int frame=FloorToInt(time*rate+Repeat(i*.618f,1));
                    if(frame==g.lastPose) continue;
                    // Once outside both the view and shadow range, hold
                    // the pose until just before the guest can reappear.
                    // Keep the old frame stamp so re-entry updates at once.
                    if(efficient && shadowOff && g.lastPose>=0 && !GeometryUtility.TestPlanesAABB(
                        receptionPlanes,new Bounds(p+Vector3.up,V(2.2f,2.8f,2.2f)))) continue;
                    g.lastPose=frame;
                }
                else g.lastPose=0;
                if(moving)
                {
                    // Every foot keeps stepping, even behind the camera.
                    // Restore arms and head before the silhouette or its
                    // shadow can enter the view, including after a cut.
                    bool distant=tuned && far;
                    bool legsOnly=distant && shadowOff && !GeometryUtility.TestPlanesAABB(
                        receptionPlanes,new Bounds(p+Vector3.up,V(2.2f,2.8f,2.2f)));
                    if(evacuation && g.waiting>0) QueueStance(g);
                    else
                    {
                        FlowStride(g,legsOnly,distant);
                        if(distant) continue;
                    }
                }
                else if(!standing) Stride(g,Repeat((time*Guest.Speed+g.path)/(1.42f*1.226f*g.strideScale),1));
                float phase=g.id*2.716f;
                float speaking=0, nod=0, turn=0;
                if(evacuation && g.waiting>0)
                {
                    float glanceTime=time*(.82f+.17f*Sin(phase))+phase;
                    turn=g.waiting*Sin(glanceTime)*29;
                    nod=g.waiting*Ease(.3f,1,Sin(glanceTime*2.7f));
                    speaking=g.waiting*Ease(.52f,.98f,Cos(glanceTime*1.57f));
                }
                if(standing)
                {
                    float round=Repeat(time/(3.05f+.36f*Sin(g.beat))+g.beat,g.members);
                    float phrase=Repeat(round-g.turn,g.members);
                    speaking=Ease(0,.14f,phrase)-Ease(.79f,1,phrase);
                    float listen=Repeat(phrase-1,g.members);
                    nod=Ease(.04f,.12f,listen)-Ease(.12f,.23f,listen);
                    if(g.members==3)
                    {
                        float handoff=Ease(1.84f,2.09f,phrase);
                        turn=(g.id==0?-24:24)*(1-2*handoff)*Ease(.02f,.31f,phrase)*(1-Ease(2.72f,3,phrase));
                    }
                    Converse(g,speaking,nod,phase);
                }

                var facing=g.pivot.rotation;
                float breath=Sin(time*1.87f+phase);
                var glance=facing*Quaternion.Euler(3+8*nod+2*breath,turn+Sin(phase+time)*5,0)*Vector3.forward;
                var toEye=(viewer-g.head.position).normalized;
                float notice=(1-Ease(1.02f,2.25f,distance))*Ease(.31f,.84f,Vector3.Dot(g.pivot.forward,toEye));
                var direction=Vector3.Slerp(glance,toEye,.92f*notice);
                // Start each head turn from a known orientation. The scan's
                // headfront joint defines its anatomical line of sight.
                g.head.localRotation=g.neck;
                Aim(g.head,g.front,direction,1);
                g.head.Rotate(direction,3.4f*Sin(time*.82f+phase)-3*nod,Space.World);
                if(close) Express(g,speaking,notice,breath);
            }
        }

        void Stride(Guest g,float phase)
        {
            for(int i=0;i<rest.Length;i++) g.bones[i].localRotation=rest[i];
            walk.SampleAnimation(g.body.gameObject,phase);
            g.body.SetLocalPositionAndRotation(V(0,.008f,0),Quaternion.identity);
            for(int i=0;i<2;i++)
            {
                var arm=g.arms[i];
                float side=i==0?-1:1;
                Aim(arm.elbow,arm.hand,g.pivot.rotation*V(side*.14f,-1,.1f),.46f);
                Wrist(arm,i,g.pivot.rotation,0);
            }
        }

        void Converse(Guest g,float speaking,float nod,float phase)
        {
            float t=time+phase;
            float pulse=.5f+.5f*Sin(t*5.1f+Sin(t*2));
            var facing=g.pivot.rotation;
            var spine=g.spine;
            spine.localRotation=g.torso;
            spine.Rotate(g.pivot.right,nod*3+speaking*(1+2*pulse)+Sin(t*1.7f),Space.World);
            spine.Rotate(Vector3.up,Sin(.92f*t)*5+Sin(phase)*6,Space.World);
            for(int i=0;i<2;i++)
            {
                float side=i==0?-1:1;
                bool dominant=i==(g.id%2);
                float lift=dominant?speaking:speaking*(g.id%3==0?.62f:.08f);
                float hold=!dominant && g.id%4==2?.79f:0;
                var arm=g.arms[i];
                arm.arm.localRotation=g.upperRest[i];
                arm.elbow.localRotation=g.lowerRest[i];
                var upper=V(side*(.22f+.18f*lift),-1,-.19f+lift*(.52f+.31f*pulse));
                var lower=Vector3.Slerp(V(side*.09f,-1,.23f),V(-side*.51f,.36f+.69f*pulse,1),lift+hold);
                Aim(arm.arm,arm.elbow,facing*upper,1);
                Aim(arm.elbow,arm.hand,facing*lower,1);
                Wrist(arm,i,facing,lift+hold);
            }
        }

        void Wrist(Side arm,int i,Quaternion facing,float lift)
        {
            float side=i==0?-1:1;
            var forearm=(arm.hand.position-arm.elbow.position).normalized;
            var along=Vector3.Slerp(Vector3.down,forearm,.35f+.58f*lift);
            var palm=Quaternion.LookRotation(along,facing*V(-side,.5f*lift,.13f));
            arm.hand.rotation=palm*limbs[i].wrist;
        }

        void Express(Guest g,float speaking,float notice,float breath)
        {
            float t=time+g.id*.918f;
            float blinkTime=Repeat(t+.31f,3.43f+.88f*Sin(g.id*5f));
            float blink=Ease(0,.075f,blinkTime)-Ease(.115f,.242f,blinkTime);
            float gaze=Sin(2*t)*(.27f+.21f*speaking)*(1-notice);
            float stress=speaking*(.58f+.38f*Sin(4*t))+.37f*notice;
            void Weight(int index,float weight) => g.skin.SetBlendShapeWeight(faceStart+index,100*weight);
            Weight(0,.82f+.16f*breath);
            Weight(1,Max(0,-gaze));
            Weight(2,Max(0,gaze));
            Weight(3,blink);
            Weight(4,stress);
            Weight(5,.41f*(1-speaking)*(.5f+.5f*breath));
            Weight(6,.16f+speaking*(.4f+.38f*Sin(18*t)));
            g.skin.SetBlendShapeWeight(relaxed,94-42*speaking);
            g.skin.GetPropertyBlock(expression);
            expression.SetVector("_Gaze",new Vector4(gaze*3.65f,breath*.61f,blink,stress));
            g.skin.SetPropertyBlock(expression);
        }
    }
}
