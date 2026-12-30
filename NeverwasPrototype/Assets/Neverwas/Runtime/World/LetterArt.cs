using System.Collections.Generic;
using UnityEngine;

namespace Neverwas
{
    // A self-contained lighting and scale study. Retry moves existing objects only.
    internal static class LetterArt
    {
        const int Gold = 0xCC9146, Ivory = 0xF9E9C2;
        static Transform root, letter, clerk, head;
        static readonly Dictionary<(int, int, int), Material> paints = new();

        static Transform Part(string name, Transform parent, Vector3 position)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = position;
            return t;
        }

        static Material Paint(int hex, int finish, int facePart=0)
        {
            if (paints.TryGetValue((hex,finish,facePart), out var existing) && existing) return existing;
            var mat = new Material(Resources.Load<Shader>("LetterLight"));
            mat.SetColor("_Tint", new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255));
            mat.SetFloat("_Finish", finish);
            mat.SetFloat("_FacePart", facePart);
            paints[(hex,finish,facePart)] = mat;
            return mat;
        }

        static Transform Shape(PrimitiveType type, Transform parent, int color, Vector3 p, Vector3 size, int finish)
        {
            var obj = GameObject.CreatePrimitive(type);
            var t = obj.transform;
            t.SetParent(parent, false);
            t.localPosition = p;
            t.localScale = size;
            var col = obj.GetComponent<Collider>();
            col.enabled = false;
            Object.Destroy(col);
            obj.GetComponent<Renderer>().sharedMaterial = Paint(color,finish);
            return t;
        }

        static Transform Box(Transform t, int c, float x,float y,float z, float a,float b,float d, int f=0)
            => Shape(PrimitiveType.Cube,t,c,new(x,y,z),new(a,b,d),f);
        static Transform Round(Transform t, int c, float x,float y,float z, float diameter,float height, int f=2)
            => Shape(PrimitiveType.Cylinder,t,c,new(x,y,z),new(diameter,height*.5f,diameter),f);

        internal static void Build()
        {
            root = Part("The Last Letter",null,Vector3.zero);
            Interior();
            Envelope();
            Clerk();

        }

        // Each static batch carries the pigment and finish chosen in Blender.
        // Keep the three contact meshes separate so the play tests measure them.
        static void Interior()
        {
            var office=Object.Instantiate(Resources.Load<GameObject>("PostOffice"),root,false);
            office.name="Post office";
            office.transform.localRotation=Quaternion.Euler(0,180,0);
            foreach (var part in office.GetComponentsInChildren<MeshRenderer>())
            {
                int marker=part.name.LastIndexOf("__",System.StringComparison.Ordinal);
                if (marker < 1) throw new System.InvalidOperationException("Missing finish on " + part.name);
                string pigment=part.name.Substring(marker+2,6);
                int finish=int.Parse(part.name.Substring(marker+9),System.Globalization.CultureInfo.InvariantCulture);
                part.sharedMaterial=Paint(System.Convert.ToInt32(pigment,16),finish);
                part.name=part.name.Substring(0,marker);
            }
        }

        static void Envelope()
        {
            letter=Part("Registered letter",root,Vector3.zero);
            Box(letter,Ivory,0,0,0,.277f,.008f,.168f,5);
            foreach(int side in new[]{-1,1})
                Box(letter,0xB49465,.066f*side,.0045f,.031f,.155f,.001f,.002f)
                    .localRotation=Quaternion.Euler(0,-side*31,0);
            Round(letter,0x9E1E20,0,.008f,-.009f,.047f,.009f,5);
            Round(letter,0xD84230,0,.013f,-.009f,.036f,.002f);
            Box(letter,Gold,0,.015f,-.009f,.013f,.002f,.013f,2).localRotation=Quaternion.Euler(0,45,0);
        }

        static GameObject figure;
        static AnimationClip desk;
        static LetterPerformance performance;

        static void Clerk()
        {
            clerk=Part("Clerk",root,new(.32f,0,.855f));
            // The FBX faces local +Z. The player stands on the -Z side of the desk.
            clerk.localRotation=Quaternion.Euler(0,180,0);
            figure=Object.Instantiate(Resources.Load<GameObject>("ClerkRig"),clerk,false);
            // Sample the single authored transition explicitly. Autoplay would
            // put the clerk through the counter on every load.
            var animation=figure.GetComponent<Animation>();
            animation.enabled=false;
            desk=animation.clip;
            head=System.Array.Find(figure.GetComponentsInChildren<Transform>(), t => t.name=="Head");
            foreach (var group in figure.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                group.sharedMaterial=group.name switch
                {
                    "Body" => Paint(0xCB8260,0,1),
                    "EyeL" or "EyeR" => Paint(0xF4E1C6,0,2),
                    "FaceIris" => Paint(0x455547,0,3),
                    "FacePupil" => Paint(0x211721,0,3),
                    "FaceGlint" => Paint(Ivory,3,3),
                    "FaceBrows" => Paint(0x38211D,0,4),
                    "FaceHair" => Paint(0x38211D,0),
                    "FaceFringe" => Paint(0x48281F,0),
                    "FaceLocks" => Paint(0x512E23,0),
                    "FaceMouth" => Paint(0x672C26,0,5),
                    "UniformButtons" => Paint(Gold,2),
                    "UniformBow" => Paint(0x902E22,0),
                    "UniformKnot" => Paint(0x65201E,0),
                    "Waistcoat" => Paint(0x203541,0),
                    "Shirt" or "UnderShirt" or "Cuffs" or "UniformCollar" => Paint(Ivory,0),
                    "Sleeves" => Paint(0xE8D2B0,0),
                    "Piping" => Paint(0x425967,0),
                    "Soles" => Paint(0x241713,0),
                    "Trousers" => Paint(0x263138,0),
                    "Boots" => Paint(0x3F251E,1),
                    _ => throw new System.InvalidOperationException("Unassigned clerk part: " + group.name)
                };
            }
            SampleClerk(1);
            performance=new LetterPerformance(figure,head);
        }

        internal static void SampleClerk(float progress)
        {
            desk.SampleAnimation(figure,progress * desk.length);
        }

        internal static void Present(int state, float seconds)
        {
            performance.Pose(state,seconds);
            bool sent=state==1;
            float t=state==0 ? 0 : Mathf.InverseLerp(.12f,.94f,seconds);
            // Carry outgoing mail over the side rail, then lower it into the tray.
            // A returned letter stays on the leather and slides between the hands.
            float slide=sent ? Mathf.SmoothStep(0,1,Mathf.InverseLerp(.06f,.85f,t)) : Mathf.SmoothStep(0,1,t);
            Vector3 position=Vector3.Lerp(new(0,1.001f,.055f),
                sent ? new(.932f,1.059f,.08f) : new(.32f,1.004f,.41f), slide);
            if (sent)
                position.y=1.001f+.165f*Mathf.SmoothStep(0,1,t/.44f)
                    -.107f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.78f,1,t));
            // Align the narrow edges between the fingertips before the far
            // edge of the envelope reaches them.
            else
            {
                slide=Mathf.SmoothStep(0,1,t/.57f);
                position.x=.32f*slide;
            }
            letter.localPosition=position;
            float tilt=sent ? Mathf.Sin(Mathf.PI*t)*5 : 0;
            letter.localRotation=Quaternion.Euler(tilt,Mathf.Lerp(-9,sent?5:0,slide),tilt*.65f);
            Shader.SetGlobalVector("_LetterCenter",letter.position);
        }
    }
}
