using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        // Build-only switch. Keep the saved Passage scene and editor default on 03.
#if UNITY_EDITOR
        static bool previewReception,previewScale,previewMenu,previewPerformance,previewEfficiency,previewFlow;
        static bool previewEndurance,previewGallery,previewFinish,previewEvacuation;
        static bool PreviewFinish => previewFinish || previewEvacuation;
        static bool PreviewWalking => previewFlow || previewEndurance || previewGallery || PreviewFinish;
        readonly bool evacuation=previewEvacuation;
        readonly bool finishStudy=PreviewFinish;
        readonly bool galleryStudy=previewGallery || PreviewFinish;
        readonly bool enduranceStudy=previewEndurance || previewGallery || PreviewFinish;
        readonly bool flowStudy=PreviewWalking;
        readonly bool efficiencyStudy=previewEfficiency || PreviewWalking;
        readonly bool performanceStudy=previewPerformance || previewEfficiency || PreviewWalking;
        readonly bool reception=previewReception || previewScale || previewMenu || previewPerformance || previewEfficiency || PreviewWalking;
        readonly bool scaleStudy=previewScale || previewMenu || previewPerformance || previewEfficiency || PreviewWalking;
        readonly bool menuStudy=previewMenu || previewPerformance || previewEfficiency || PreviewWalking;
#elif NW_PERFORMANCE
        readonly bool reception=true,scaleStudy=true,menuStudy=true,performanceStudy=true;
#elif NW_MENU
        readonly bool reception=true,scaleStudy=true,menuStudy=true,performanceStudy=false;
#elif NW_SCALE
        readonly bool reception=true,scaleStudy=true,menuStudy=false,performanceStudy=false;
#elif NW_RECEPTION
        readonly bool reception=true,scaleStudy=false,menuStudy=false,performanceStudy=false;
#else
        readonly bool reception=false,scaleStudy=false,menuStudy=false,performanceStudy=false;
#endif
#if !UNITY_EDITOR
#if NW_EVACUATION
        readonly bool evacuation=true;
#else
        readonly bool evacuation=false;
#endif
#if NW_FINISH
        readonly bool finishStudy=true;
#else
        readonly bool finishStudy=false;
#endif
#if NW_GALLERY
        readonly bool galleryStudy=true;
#else
        readonly bool galleryStudy=false;
#endif
#if NW_ENDURANCE
        readonly bool enduranceStudy=true;
#else
        readonly bool enduranceStudy=false;
#endif
#if NW_FLOW
        readonly bool flowStudy=true;
#else
        readonly bool flowStudy=false;
#endif
#if NW_EFFICIENCY
        readonly bool efficiencyStudy=true;
#else
        readonly bool efficiencyStudy=false;
#endif
#endif
        bool Optimized => efficiencyStudy || (performanceStudy && detailIndex!=0);
        bool Efficient => efficiencyStudy && (flowStudy || detailIndex!=0);
        bool Tuned => galleryStudy || (enduranceStudy && detailIndex!=0);
        bool GalleryFast => finishStudy || (galleryStudy && detailIndex!=0);
        bool Fast12 => finishStudy && detailIndex!=0;
        bool Moving => flowStudy && (enduranceStudy || detailIndex!=0);
        const int ScaleCount=150;
        bool lightGuests;
        float detailLabelUntil;
        int guestCount=36;
        Guest[] guests;
        Mesh contact;
        Material contactInk;
        const float Clearance=.66f;

        void PrepareReception()
        {
            guests=new Guest[scaleStudy?ScaleCount:72];
            lightGuests=scaleStudy;
            if(scaleStudy) guestCount=ScaleCount;
            if(menuStudy)
            {
                menuOpen=!evacuation;
                detailIndex=galleryStudy ? 1 : 2;
                if(performanceStudy) ApplyRenderPreset();
            }
            PrepareDress();
            ContactShadow();
            // One shared neutral standing pose with planted feet. Clone it once.
            Perform(29);
            actor.SetParent(transform);
            actor.localPosition=V(0,.008f,0);
            actor.localRotation=Quaternion.Euler(0,26,0);
            int next=0;
            Guest Add(Vector3 point,float heading,float path=-1)
            {
                int id=next++;
                var pivot=new GameObject("Guest "+id).transform;
                pivot.SetParent(transform,false);
                pivot.SetPositionAndRotation(point,Quaternion.Euler(0,heading,0));
                var body=id==0?actor:Instantiate(actor,pivot,false);
                body.SetParent(pivot,false);
                var shade=new GameObject("Contact",typeof(MeshFilter),typeof(MeshRenderer));
                shade.transform.SetParent(pivot,false);
                shade.GetComponent<MeshFilter>().sharedMesh=contact;
                var layer=shade.GetComponent<MeshRenderer>();
                layer.sharedMaterial=contactInk;
                layer.shadowCastingMode=ShadowCastingMode.Off;
                var guest=new Guest(id,pivot,body,path);
                guests[id]=guest;
                return guest;
            }
            void Group(float x,float z,float start,int size=3)
            {
                float beat=next*.721f;
                for(int i=0;i<size;i++)
                {
                    float angle=start+i*360f/size;
                    float radius=next<72 ? .74f+.075f*Sin(next*1.6f) : .625f+.03f*Sin(next*1.6f);
                    var offset=Quaternion.Euler(0,angle,0)*Vector3.forward*radius;
                    // The first speaker opens his stance toward the aisle.
                    var g=Add(V(x,0,z)+offset,angle+180+(next==0?-29:Sin(next*3.7f)*9));
                    g.turn=i;
                    g.members=size;
                    g.beat=beat;
                }
            }
            // Each tier adds complete conversations. Leave an aisle between them.
            Group(-1.95f,.73f,48);
            Group(2.45f,-.48f,-43);
            Group(-2.67f,9.35f,12,2);
            Group(2.72f,14.4f,66,2);
            Add(Vector3.zero,0,12);
            Add(Vector3.zero,0,31);

            Group(-2.75f,4.32f,-15);
            Group(2.71f,5.15f,70);
            Group(2.67f,10.05f,5);
            Group(-2.75f,15.2f,110);
            Group(-2.73f,20.6f,68);
            Group(2.76f,19.18f,194);
            Group(-4.52f,6.04f,-33);
            Group(4.60f,16.42f,10,2);
            Add(Vector3.zero,0,24);

            Group(-2.7f,6.92f,68);
            Group(-2.78f,12.28f,-13);
            Group(-2.65f,17.8f,40);
            Group(2.64f,2.25f,32);
            Group(2.79f,7.58f,-17);
            Group(3.03f,12.43f,11);
            Group(2.7f,16.81f,152);
            Group(2.78f,21.66f,58);
            Group(-4.48f,2.29f,-23);
            Group(-4.34f,13.7f,79);
            Group(4.37f,3.57f,56);
            Add(Vector3.zero,0,5.7f);
            Add(Vector3.zero,0,18.55f);
            Add(Vector3.zero,0,38.3f);

            // Tighter conversations by the entrance and along the settees.
            // Keep the full original circuit and the approach to guest 0 clear.
            if(!scaleStudy) return;
            Group(-2.21f,-4.45f,-40);
            Group(-2.42f,-2.2f,-35);
            Group(-2.22f,2.5f,-15);
            Group(-2.44f,22.59f,55);
            Group(-4.3f,-4.3f,-50);
            Group(-4.22f,-2.12f,30);
            Group(-4.36f,-0.02f,-45);
            Group(-4.52f,8.4f,-45);
            Group(-4.34f,10.81f,-20);
            Group(-4.24f,16.19f,35);
            Group(-4.45f,18.62f,65);
            Group(-4.42f,20.41f,-5);
            Group(-4.32f,22.32f,5);
            Group(2.32f,-4.36f,-35);
            Group(2.58f,-2.61f,35);
            Group(4.29f,-4.42f,-30);
            Group(4.33f,-2.23f,-35);
            Group(4.26f,-0.04f,-45);
            Group(4.46f,1.69f,55);
            Group(4.46f,6.14f,50);
            Group(4.5f,8.3f,45);
            Group(4.37f,10.3f,60);
            Group(4.49f,12.48f,55);
            Group(4.41f,14.14f,0);
            Group(4.47f,18.61f,10);
            Group(4.49f,21.2f,10);
            if(flowStudy) PrepareFlow();
        }

        void ContactShadow()
        {
            // Feathered ambient contact below the shoes, including at the edge
            // of the spotlights. Plate's transparent pass accepts vertex alpha.
            contactInk=new Material(plateShader);
            const int n=24;
            var vertices=new Vector3[n+1];
            var colors=new Color[n+1];
            var indices=new int[3*n];
            vertices[0]=V(0,.003f,.06f);
            colors[0]=new Color(.015f,.009f,.006f,.52f);
            for(int i=0;i<n;i++)
            {
                float a=i*PI*2/n;
                vertices[i+1]=vertices[0]+V(.5f*Cos(a),0,.42f*Sin(a));
                indices[3*i+1]=i+1;
                indices[3*i+2]=1+(i+1)%n;
            }
            contact=new Mesh { name="Shoe contact",vertices=vertices,colors=colors,triangles=indices };
        }

        void SetDensity(int count)
        {
            if (Frozen || count<0 || count>guests.Length) return;
            guestCount=count;
            Begin();
        }

        void ToggleDetail()
        {
            if(!scaleStudy || Frozen) return;
            if(menuStudy) { SetDetail((detailIndex+1)%DetailNames.Length); return; }
            lightGuests=!lightGuests;
            detailLabelUntil=time+3;
            // Redress even guests that stay in the same distance band.
            for(int i=0;i<guestCount;i++) guests[i].lastPose=-1;
            PoseReception();
        }

        void ResetReception()
        {
            detailLabelUntil=0;
            yaw=pitch=0;
            lens.active=false;
            eye.fieldOfView=57;
            eye.transform.SetPositionAndRotation(V(0,1.61f,-4),Quaternion.identity);
            if(flowStudy) SyncFlow();
            foreach(var g in guests)
            {
                g.pivot.gameObject.SetActive(g.id<guestCount);
                g.bands=default;
                g.lastPose=-1;
            }
            PoseReception();
        }

        Vector3 ClearGuests(Vector3 p,Vector3 previous)
        {
            int contactId=-1;
            for(int i=0;i<guestCount;i++)
            {
                var centre=guests[i].pivot.position;
                centre.y=p.y;
                var offset=p-centre;
                if (offset.sqrMagnitude>=Clearance*Clearance-.00001f) continue;
                if (contactId>=0)
                {
                    // A pedestrian can close the gap against a standing guest.
                    // Use the intersection of the two clearance circles on the
                    // side we approached, so neither projection undoes the other.
                    var half=(guests[contactId].pivot.position-guests[i].pivot.position)*.5f;
                    float margin=Clearance*Clearance-half.sqrMagnitude;
                    if(margin>0)
                    {
                        var mid=centre+half;
                        var side=V(half.z,0,-half.x).normalized;
                        p=mid+side*(Sign(Vector3.Dot(previous-mid,side))*Sqrt(margin));
                        contactId=i;
                        continue;
                    }
                }
                if (offset.sqrMagnitude<.000001f) offset=Vector3.right;
                p=centre+offset.normalized*Clearance;
                contactId=i;
            }
            p.x=Clamp(p.x,-5.25f,5.25f);
            p.z=Clamp(p.z,-5.25f,23.25f);
            return p;
        }

        void WalkReception(float dt,Vector2 move,Vector2 look)
        {
            yaw+=look.x*1.65f;
            pitch=Clamp(pitch-look.y*1.65f,-75,75);
            eye.transform.rotation=Quaternion.Euler(pitch,yaw,0);
            var step=Vector2.ClampMagnitude(move,1)*1.65f;
            var velocity=Quaternion.Euler(0,yaw,0)*V(step.x,0,step.y);
            if(Moving)
            {
                // Guests stay outside the handrails. A straight translation
                // can be clamped to the aisle once, even on a long frame.
                time=evacuation?(float)rescue.Seconds:time+dt;
                eye.transform.position=InAisle(eye.transform.position+velocity*dt);
                PoseReception();
                return;
            }
            // Short substeps also keep an oncoming pedestrian from crossing
            // the eye during a long frame. Resolve the second side of a gap.
            int steps=Max(1,CeilToInt(dt/.08f));
            var p=eye.transform.position;
            for(int s=0;s<steps;s++)
            {
                var previous=p;
                time+=dt/steps;
                p+=velocity*(dt/steps);
                for(int i=0;i<guestCount;i++) guests[i].PlaceWalker(time);
                for(int pass=0;pass<4;pass++)
                {
                    var before=p;
                    p=ClearGuests(p,previous);
                    if (p==before) break;
                }
            }
            eye.transform.position=p;
            PoseReception();
        }
    }
}
