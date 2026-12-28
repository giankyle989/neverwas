using UnityEngine;
using static UnityEngine.Mathf;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        sealed class Side
        {
            public Transform thigh, shin, foot, toe, arm, elbow, hand;
            public Quaternion sole, toes, wrist;
            public float height;
        }

        readonly Side[] limbs = { new Side(), new Side() };
        Transform[] joints;
        Quaternion[] rest;
        Transform hips, sight;
        int relaxed;

        void BindBody(Mesh mesh, Vector3[] points, System.Func<int,Vector3,Vector3> toMesh)
        {
            joints = suit.bones;
            rest = System.Array.ConvertAll(joints,b => b.localRotation);
            Transform Bone(string name) => System.Array.Find(joints,b => b.name == name);
            hips = Bone("Hips");
            sight = Bone("headfront");
            var curl = new Vector3[points.Length];
            var weights = mesh.boneWeights;
            for (int i=0;i<2;i++)
            {
                var side = limbs[i];
                Transform Joint(string name) => Bone((i==0?"Left":"Right")+name);
                side.thigh = Joint("UpLeg");
                side.shin = Joint("Leg");
                side.foot = Joint("Foot");
                side.toe = Joint("ToeBase");
                side.arm = Joint("Arm");
                side.elbow = Joint("ForeArm");
                side.hand = Joint("Hand");

                // This rig ends at the wrist. Bend the fingers in the plane of
                // each palm, measured in metres in the original unsampled pose.
                bool left = i==0;
                var down = left?V(.101f,-.927f,-.362f):V(.012f,-.978f,.207f);
                var across = left?V(.795f,-.153f,.587f):V(.866f,.108f,.483f);
                var inward = Vector3.Cross(down,across);
                Vector3 Unmirror(Vector3 v) => left?V(-v.x,v.y,v.z):v;
                var palm = Quaternion.LookRotation(Unmirror(down),Unmirror(inward));
                side.wrist = Quaternion.Inverse(palm)*side.hand.rotation;
                for (int j=0;j<points.Length;j++)
                    if (joints[weights[j].boneIndex0] == side.hand)
                        curl[j] = toMesh(j,Curl(points[j],left,down,across,inward));
            }

            // Sample only after measuring both wrists in the unsampled pose.
            var sample = new Mesh();
            for (int i=0;i<2;i++)
            {
                var side = limbs[i];
                walk.SampleAnimation(actor.gameObject,.25f+.5f*i);
                side.sole = Quaternion.Inverse(actor.rotation)*side.foot.rotation;
                side.toes = side.toe.localRotation;
                suit.BakeMesh(sample);
                var vertices = sample.vertices;
                for (int j=0;j<vertices.Length;j++)
                {
                    var bone = joints[weights[j].boneIndex0];
                    if (bone==side.foot || bone==side.toe)
                        side.height = Max(side.height,side.foot.position.y-suit.transform.TransformPoint(vertices[j]).y);
                }
            }
            Destroy(sample);
            relaxed = mesh.blendShapeCount;
            mesh.AddBlendShapeFrame("Loose fingers",100,curl,null,null);
        }

        static Vector3 Curl(Vector3 point, bool left, Vector3 down, Vector3 across, Vector3 inward)
        {
            if (left) point.x = -point.x;
            var p = point-(left?V(.296f,.927f,-.008f):V(.291f,.914f,.061f));
            float length = Vector3.Dot(p,down);
            float width = Vector3.Dot(p,across)+(left?.009f:.021f);
            float thumb = Ease(.032f,.055f,Vector3.Dot(p,inward))*Ease(.012f,.05f,width);
            var bent = p;
            void Bend(float at,float degrees)
            {
                var joint = down*at+inward*(left?.01f:0);
                bent = joint+Quaternion.AngleAxis(-degrees*Ease(at-.012f,at+.012f,length),across)*(bent-joint);
            }
            Bend(.166f,16);
            Bend(.133f,27);
            Bend(.093f,24-100*width);
            bent -= across*width*(.34f*Ease(.086f,.18f,length));
            var delta = Vector3.Lerp(bent-p,(down*.019f-across*.026f)*Ease(.03f,.09f,length),thumb);
            if (left) delta.x = -delta.x;
            return delta;
        }

        // Integrate a linear deceleration into the last, shorter step.
        float Travel(float t)
        {
            float remaining = Max(0,7.5f-t);
            return 1.42f*(remaining>.96f ? remaining-.48f : remaining*remaining/1.92f);
        }

        static void Aim(Transform joint, Transform end, Vector3 direction, float amount)
        {
            var turn = Quaternion.FromToRotation(end.position-joint.position,direction);
            joint.rotation = Quaternion.Slerp(Quaternion.identity,turn,amount)*joint.rotation;
        }

        static void Plant(Side leg, Vector3 ankle, float yaw, float amount)
        {
            if (amount<=0) return;
            ankle.y = leg.height+.001f;
            var start = leg.thigh.position;
            float a = Vector3.Distance(start,leg.shin.position);
            float b = Vector3.Distance(leg.shin.position,leg.foot.position);
            var axis = (ankle-start).normalized;
            var forward = Quaternion.Euler(0,yaw,0);
            var pole = Vector3.ProjectOnPlane(forward*Vector3.forward,axis).normalized;
            float d = Min(Vector3.Distance(start,ankle),a+b);
            float along = (a*a-b*b+d*d)/(2*d);
            var knee = start+axis*along+pole*Sqrt(Max(0,a*a-along*along));
            var shoe = leg.foot.rotation;
            Aim(leg.thigh,leg.shin,knee-start,amount);
            Aim(leg.shin,leg.foot,ankle-leg.shin.position,amount);
            leg.foot.rotation = Quaternion.Slerp(shoe,forward*leg.sole,amount);
            leg.toe.localRotation = Quaternion.Slerp(leg.toe.localRotation,leg.toes,amount);
        }

        void Perform(float t)
        {
            if (!actor) return;
            // Restore even joints with constant curves stripped by the importer.
            for (int i=0;i<joints.Length;i++) joints[i].localRotation = rest[i];
            float tail = Clamp(7.5f-t,0,.514f);
            float sample = Min(t,6.986f)+.257f-tail*tail/1.028f;
            // Start on the right heel so it carries the pivot at 6.63.
            // The left shoe then lands toward the door at 7.50.
            walk.SampleAnimation(actor.gameObject,Repeat(.575f+(sample-.5f)/1.226f,1));
            float z = Travel(t);
            float stop = Ease(6.94f,7.54f,t);
            float hear = Ease(7.1f,7.66f,t);
            // Begin under the door insert. The chin dips on the second pair,
            // then the body follows the ear into the returning profile.
            float dip = Ease(12.36f,13.23f,t)-Ease(14.45f,16.55f,t);
            float listen = .3f*Ease(12.74f,14.48f,t)+.7f*Ease(14.3f,16.55f,t)-Ease(19.92f,20.92f,t);
            float glance = Ease(20.25f,21.03f,t)-Ease(24.25f,25.96f,t);
            float follow = Ease(20.53f,21.54f,t)-Ease(24.57f,26.18f,t);
            float breath = Sin(t*1.82f)*(1-.75f*listen);
            actor.SetPositionAndRotation(V(.62f-.33f*Clamp01(z/6),.008f,.16f+z),
                Quaternion.Euler(0,180-22*stop,0));
            // Catch the weight on the left foot, then ease back between the
            // shoes. The chest and the two arms finish at different times.
            float sink = Ease(7.26f,7.61f,t)-Ease(7.61f,8.29f,t);
            float balance = Ease(7.58f,8.56f,t);
            var centre = V(.62f+.024f*sink+.01f*balance+.024f*listen-.018f*follow,
                .979f-.021f*sink+.003f*breath,.16f+.053f*balance);
            hips.position = Vector3.Lerp(hips.position,centre,stop);
            Plant(limbs[1],V(.49f,0,.325f),174,Ease(6.63f,6.92f,t));
            Plant(limbs[0],V(.75f,0,.165f),141,Ease(7.15f,7.5f,t));

            float settle = Ease(7.21f,8.24f,t);
            float release = Ease(7.75f,8.17f,t)-Ease(8.17f,8.82f,t);
            waist.Rotate(Vector3.up,-14*settle+8*follow,Space.World);
            chest.Rotate(Vector3.up,-12*Ease(7.34f,8.36f,t)-2.4f*release+10*follow,Space.World);
            chest.Rotate(Vector3.forward,-2*sink-.9f*release-7*listen-.7f*breath,Space.World);
            var facing = Quaternion.Euler(0,180-22*stop-26*settle+18*follow,0);
            for (int i=0;i<2;i++)
            {
                var limb = limbs[i];
                float sign = i==0?-1:1;
                float swing = sign*(Ease(7.39f,7.72f,t)-Ease(7.72f,8.2f,t)-.32f*release);
                float restArm = Ease(7.24f,8.31f+.15f*i,t);
                Aim(limb.arm,limb.elbow,facing*V(.25f*sign,-1,-.235f+.12f*swing),restArm);
                Aim(limb.elbow,limb.hand,facing*V(.12f*sign,-1,.22f+.14f*swing+.06f*listen),restArm);
                Aim(limb.elbow,limb.hand,actor.rotation*V(.14f*sign,-1,.1f),.46f*(1-restArm));

                // Let the knuckles hang below the cuff through the forward
                // swing. Keep some of the original wrist motion on each side.
                var forearm = (limb.hand.position-limb.elbow.position).normalized;
                var palm = Quaternion.LookRotation(Vector3.down+.55f*forearm,facing*V(-sign,0,.13f));
                limb.hand.rotation = Quaternion.Slerp(limb.hand.rotation,palm*limb.wrist,.79f);
            }
            suit.SetBlendShapeWeight(relaxed,94+5*hear-6*glance);

            var door = Quaternion.Euler(7+3*listen+3*dip,86+10*listen+.7f*breath,0)*Vector3.forward;
            var viewer = V(.96f-.05f*(t-20),1.655f,-.88f);
            // Keep a slight three-quarter angle. His gaze completes the turn.
            var aim = Quaternion.Euler(3,-9+2*breath,0)*(viewer-skull.position).normalized;
            var look = Vector3.Slerp(door,aim,glance);
            Aim(skull,sight,look,hear);
            skull.Rotate(look,hear*(3+5*listen-8*glance),Space.World);
            ActFace(t);
        }
    }
}
