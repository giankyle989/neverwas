using System.Collections.Generic;
using UnityEngine;

namespace Neverwas
{
    // A self-contained lighting and scale study. Retry moves existing objects only.
    internal static class LetterArt
    {
        const int Gold = 0xCC9146, Ivory = 0xF9E9C2;
        const int BakedPigment = -1;
        const int Wax = 16, EnvelopePaper = 17;
        static Transform root, letter, clerk, head;
        static Texture2D clerkSurfaces, officeSurfaces;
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
            mat.SetFloat("_BakedPigment", hex == BakedPigment ? 1 : 0);
            mat.SetFloat("_FacePart", facePart);
            if (facePart == 0 && (finish <= 9 || finish is Wax or EnvelopePaper))
            {
                if (!officeSurfaces) officeSurfaces = Resources.Load<Texture2D>("OfficeSurfaces");
                if (!officeSurfaces) throw new System.InvalidOperationException("Missing office material atlas");
                mat.SetTexture("_OfficeSurfaces",officeSurfaces);
            }
            else
            {
                if (!clerkSurfaces) clerkSurfaces = Resources.Load<Texture2D>("ClerkSurfaces");
                if (!clerkSurfaces) throw new System.InvalidOperationException("Missing clerk material atlas");
                mat.SetTexture("_ClerkSurfaces",clerkSurfaces);
            }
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
            // The window frames are part of the painted room shell. Let daylight
            // through its opaque panes and cast real shadows from the furniture.
            var daylight = Part("Sash daylight",root,Vector3.zero).gameObject.AddComponent<Light>();
            daylight.type=LightType.Directional;
            daylight.transform.rotation=Quaternion.LookRotation(new Vector3(1,-.55f,.68f));
            daylight.shadows=LightShadows.Soft;
            daylight.shadowBias=.22f;
            daylight.shadowNormalBias=.38f;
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
                string token=part.name.Substring(marker+2,6);
                int pigment=token=="Vertex" ? BakedPigment : System.Convert.ToInt32(token,16);
                int finish=int.Parse(part.name.Substring(marker+9),System.Globalization.CultureInfo.InvariantCulture);
                part.sharedMaterial=Paint(pigment,finish);
                part.name=part.name.Substring(0,marker);
                if (part.name is "Shell" or "Architecture" or "Ceiling" or "Window")
                    part.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }

        static void Envelope()
        {
            letter=Part("Registered letter",root,Vector3.zero);
            Box(letter,Ivory,0,0,0,.277f,.008f,.168f,EnvelopePaper);
            foreach(int side in new[]{-1,1})
                Box(letter,0xB49465,.066f*side,.0045f,.031f,.155f,.001f,.002f)
                    .localRotation=Quaternion.Euler(0,-side*31,0);
            Round(letter,0x9E1E20,0,.008f,-.009f,.047f,.009f,Wax);
            Round(letter,0xD84230,0,.013f,-.009f,.036f,.002f,Wax);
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
                    "Body" => Paint(0xBF7D5A,0,1),
                    "Nails" => Paint(0xE9A486,13),
                    "HairWisps" => Paint(0x40271D,12),
                    "Eyelashes" => Paint(0x281916,0,6),
                    "Lapels" => Paint(0x222D3D,10),
                    "ShirtPlacket" => Paint(0xEEDCBD,11),
                    "ShirtButtons" => Paint(0xCDB791,14),
                    "EyeL" or "EyeR" => Paint(0xE6D4C4,0,2),
                    "FaceIris" => Paint(0x67452F,0,3),
                    "FacePupil" => Paint(0x130F11,0,3),
                    "FaceGlint" => Paint(Ivory,3,3),
                    "FaceBrows" => Paint(0x301F19,0,4),
                    "FaceHair" => Paint(0x2A1914,12),
                    "FaceFringe" => Paint(0x362119,12),
                    "FaceLocks" => Paint(0x40261B,12),
                    "FaceMouth" => Paint(0x5F2A21,0,5),
                    "UniformButtons" => Paint(Gold,2),
                    "UniformBow" => Paint(0x761E19,15),
                    "UniformKnot" => Paint(0x611714,15),
                    "Waistcoat" => Paint(0x192230,10),
                    "Shirt" or "UnderShirt" or "Cuffs" or "UniformCollar" => Paint(0xF3E4C8,11),
                    "Sleeves" => Paint(0xE4D2B5,11),
                    "Piping" => Paint(0x2B3541,10),
                    "Soles" => Paint(0x241713,0),
                    "Trousers" => Paint(0x263138,10),
                    "Boots" => Paint(0x3F251E,8),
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
