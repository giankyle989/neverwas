using UnityEngine;
using System.Collections.Generic;

namespace Neverwas
{
    // One shared pigment atlas, one draw per articulated part or building.
    public sealed partial class District
    {
        readonly List<Object> allocated = new List<Object>();
        readonly Dictionary<int,Vector2> pigments = new Dictionary<int,Vector2>();
        readonly Texture2D swatches = new Texture2D(32,32,TextureFormat.RGBA32,false);
        readonly List<Vector3> points = new List<Vector3>(16000);
        readonly List<Vector2> uv = new List<Vector2>(16000);
        readonly List<int> indices = new List<int>(24000);
        readonly System.Random random = new System.Random(1666);
        Material paint;
        Transform part;
        const int Oak = 0x744832, Timber = 0x412F2B, Ebony = 0x241E20, Brass = 0xDEAB53,
            Chalk = 0xF0D9AD, Rope = 0xBF9560, Brick = 0x9C4D37, Teal = 0x306569, Iron = 0x434445;

        static Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
        float Range(float lo,float hi) => lo + (float)random.NextDouble() * (hi-lo);
        static Color32 Tint(int c) => new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
        Vector2 Pigment(int c)
        {
            if (!pigments.TryGetValue(c,out Vector2 tex))
            {
                int i = pigments.Count;
                swatches.SetPixel(i%32,i/32,Tint(c));
                tex = new Vector2((i%32+.5f)/32,(i/32+.5f)/32);
                pigments.Add(c,tex);
            }
            return tex;
        }

        void Face(int c,Vector3 a,Vector3 b,Vector3 d,Vector3 e)
        {
            int n = points.Count;
            points.Add(a); points.Add(b); points.Add(d); points.Add(e);
            var t = Pigment(c);
            uv.Add(t); uv.Add(t); uv.Add(t); uv.Add(t);
            indices.Add(n); indices.Add(n+1); indices.Add(n+2);
            indices.Add(n+2); indices.Add(n+3); indices.Add(n);
        }

        static readonly Vector3[] corners =
        {
            V(-1,-1,-1),V(-1,1,-1),V(1,1,-1),V(1,-1,-1),
            V(-1,-1,1),V(-1,1,1),V(1,1,1),V(1,-1,1)
        };
        readonly Vector3[] p = new Vector3[8];

        void Block(int c,Vector3 center, Vector3 size,Quaternion q)
        {
            for(int i=0;i<8;i++) p[i]=center+q*Vector3.Scale(corners[i],size*.5f);
            Face(c,p[0],p[1],p[2],p[3]);
            Face(c,p[7],p[6],p[5],p[4]);
            Face(c,p[4],p[5],p[1],p[0]);
            Face(c,p[3],p[2],p[6],p[7]);
            Face(c,p[1],p[5],p[6],p[2]);
            Face(c,p[4],p[0],p[3],p[7]);
        }

        void Box(int c,float x,float y,float z,float w,float h,float d,float tilt=0) =>
            Block(c,V(x,y,z),V(w,h,d),Quaternion.Euler(0,0,tilt));

        void Beam(int c,Vector3 a, Vector3 b,float w,float d=0) =>
            Block(c,(a+b)*.5f,V(w,(b-a).magnitude,d==0?w:d),Quaternion.FromToRotation(Vector3.up,b-a));

        // Elliptic truncated cones, radii in local X and Z.
        void Round(int c,float x,float y,float z,float r,float h,float top,float aspect=1,int count=12)
        {
            var low = V(x,y,z);
            var high = low + Vector3.up*h;
            var prev = V(r,0,0);
            var prevTop = V(top,0,0);
            for(int i=1;i<=count;i++)
            {
                float a = i * (2*Mathf.PI/count);
                var radial = V(Mathf.Cos(a),0,Mathf.Sin(a)*aspect);
                Face(c,low+prev,high+prevTop,high+radial*top,low+radial*r);
                Face(c,high,high+radial*top,high+prevTop,high);
                Face(c,low,low+prev,low+radial*r,low);
                prev = radial*r;
                prevTop = radial*top;
            }
        }

        void Hoop(int c,float x,float y,float z,float r,float thickness=0.04f,int steps=16)
        {
            Vector3 a=V(x+r,y,z);
            for(int i=1;i<=steps;i++)
            {
                float angle = i*2*Mathf.PI/steps;
                Vector3 b=V(x+r*Mathf.Cos(angle),y+r*Mathf.Sin(angle),z);
                Beam(c,a,b,thickness);
                a=b;
            }
        }

        Transform Group(string name,Vector3 pos,float yaw=0,Transform parent=null)
        {
            Flush();
            part = new GameObject(name).transform;
            part.SetParent(parent==null?root:parent,false);
            part.localPosition=pos;
            part.localRotation=Quaternion.Euler(0,yaw,0);
            return part;
        }

        void Flush()
        {
            if(points.Count==0) return;
            var mesh = new Mesh { name=part.name };
            allocated.Add(mesh);
            if(points.Count>65535) mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(points);
            mesh.SetUVs(0,uv);
            mesh.SetTriangles(indices,0);
            mesh.RecalculateNormals();
            mesh.UploadMeshData(true);
            part.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            part.gameObject.AddComponent<MeshRenderer>().sharedMaterial=paint;
            points.Clear(); uv.Clear(); indices.Clear();
        }

        void Solid(float x,float y,float z,float w,float h,float d,Target id=Target.None)
        {
            var box = part.gameObject.AddComponent<BoxCollider>();
            box.center=V(x,y,z);
            box.size=V(w,h,d);
            if(id!=Target.None) part.gameObject.AddComponent<FocusPoint>().Id=id;
        }

        void InitPaint()
        {
            var source=Resources.Load<Material>("DistrictLit");
            paint=source ? new Material(source) : new Material(Shader.Find("Universal Render Pipeline/Lit"));
            paint.name="Hand mixed pigments";
            swatches.filterMode=FilterMode.Point;
            swatches.wrapMode=TextureWrapMode.Clamp;
            paint.SetTexture("_BaseMap",swatches);
            paint.SetColor("_BaseColor",Color.white);
            paint.SetFloat("_Smoothness",.09f);
            allocated.Add(swatches);
            allocated.Add(paint);
        }

        public void Dispose()
        {
            foreach(var o in allocated) Object.Destroy(o);
            allocated.Clear();
        }
    }
}
