using UnityEngine;
using static UnityEngine.Mathf;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        int faceStart = -1;
        MaterialPropertyBlock expression;

        // Walker's unsampled pose, in millimetres. The eyes, moustache and lips
        // are part of the scan. Move coincident vertices together across UV seams.
        void BindFace(Mesh mesh, Vector3[] points, System.Func<int,Vector3,Vector3> toMesh)
        {
            faceStart = mesh.blendShapeCount;
            expression = new MaterialPropertyBlock();
            var delta = new Vector3[points.Length];
            void Shape(string id, System.Func<float,float,Vector3> movement)
            {
                for (int i = 0; i < points.Length; ++i)
                {
                    var p = points[i] * 1000;
                    if (p.z <= 125 || p.y <= 1530 || p.y >= 1730 || Abs(p.x-9) >= 80) continue;
                    float mask = Ease(125,170,p.z) * Ease(1530,1560,p.y) *
                        (1-Ease(1700,1730,p.y)) * (1-Ease(55,80,Abs(p.x-9)));
                    var mm = movement(p.x-9,p.y);
                    delta[i] = toMesh(i, mm * (.001f * mask));
                }
                mesh.AddBlendShapeFrame(id,100,delta,null,null);
            }

            float Falloff(float d, float radius) => Exp(-d*d/(radius*radius));
            float Corner(float x, float y) => Falloff(Abs(x)-36,20) * Falloff(y-1601,22);
            float Brow(float x, float y) => Falloff(y-1679,12) * Falloff(Abs(x)-31,27);

            Shape("At rest", (x,y) =>
            {
                // Relax the raised corners, narrow the grin, soften the heavy
                // brows and give the jaw a little more width below the cheeks.
                float mouth = Falloff(x,45) * Falloff(y-1597,21);
                float jaw = Falloff(Abs(x)-49,22) * Falloff(y-1579,28);
                float brow = Brow(x,y);
                float cheek = Falloff(Abs(x)-39,20)*Falloff(y-1637,26);
                float nose = Falloff(x,13)*Falloff(y-1638,25);
                return V(-.20f*x*mouth + 3.7f*Sign(x)*jaw + .08f*x*nose,
                    -7.1f*Corner(x,y) + 1.15f*mouth - .34f*(y-1679)*brow,
                    -2.8f*mouth + 3.6f*cheek - 4.2f*nose);
            });

            // The lid follows the moving globe slightly. The material controls
            // the aperture so neither gaze nor a blink collapses the eye mesh.
            float EyeX(float x) => x - (x < 0 ? -30.8f : 31.4f);
            float EyeY(float x, float y) => y - (x < 0 ? 1665.6f : 1664.4f);
            float Iris(float x, float y) => (1-Ease(5,16,Abs(EyeX(x)))) *
                (1-Ease(3,9,Abs(EyeY(x,y))));
            Shape("Look left", (x,y) => V(-.4f,-.35f,0)*Iris(x,y));
            Shape("Look right", (x,y) => V(.4f,.23f,0)*Iris(x,y));
            Shape("Close lids", (x,y) =>
            {
                float u = EyeX(x), v = EyeY(x,y);
                float lid = (1-Ease(6,16,Abs(u))) * (1-Ease(4,9,Abs(v)));
                return V(0,-.68f*lid,.91f*lid);
            });
            Shape("Startle", (x,y) =>
            {
                float upper = Falloff(EyeX(x),13)*Falloff(EyeY(x,y)-5,4);
                return V(0, 3.1f*Brow(x,y) + 1.1f*upper,0);
            });
            Shape("Gather brows", (x,y) =>
            {
                float inner = Falloff(Abs(x)-16,16)*Falloff(y-1679,12)*Ease(1,11,Abs(x));
                float lower = Falloff(EyeX(x),14)*Falloff(EyeY(x,y)+6,5);
                return V(-2.9f*Sign(x)*inner, (3.3f+1.12f*Sign(x))*inner -
                    1.5f*Brow(x,y) + 1.45f*lower, 1.1f*inner);
            });
            Shape("Press lips", (x,y) =>
            {
                float lip = Falloff(x,30)*Falloff(y-1594,10);
                return V(.05f*x*lip, -.43f*(y-1595)*lip - 1.9f*Corner(x,y), -1.3f*lip);
            });
        }

        // Absolute presentation time. A skip halfway through a blink or turn
        // sets every channel to exactly the same pose as watching through.
        void ActFace(float t)
        {
            if (faceStart < 0 || !suit) return;
            float Beat(float a, float b, float c, float d) => Ease(a,b,t)-Ease(c,d,t);
            float Blink(float at) => Beat(at,at+.068f,at+.121f,at+.254f);
            float blink = Blink(2.16f)+Blink(5.36f)+Blink(9.72f)+Blink(13.1f)+
                Blink(16.71f)+Blink(22.51f)+Blink(26.56f);
            if (t >= End) blink = Blink(End + 2.7f + 4.85f*Floor((t-End)/4.85f));

            // Eyes lead the turn, then recenter as the head catches up.
            float door = Beat(6.99f,7.08f,7.19f,7.66f)+Beat(24.03f,24.13f,24.47f,25.96f);
            float viewer = Beat(20.07f,20.17f,20.45f,21.03f);
            float alert = Beat(6.96f,7.16f,7.34f,8.1f)+.6f*Beat(20.01f,20.19f,20.28f,20.76f);
            float listen = Ease(7.42f,8.27f,t);
            float lean = Beat(14.6f,16.28f,19.98f,20.42f);
            float worry = .34f*listen + .24f*lean + .66f*Beat(20.48f,21.17f,22.39f,24.93f);
            float press = .24f*listen + .76f*Beat(20.92f,21.54f,23.43f,25.4f);
            float closure = blink + (1-blink)*(.065f*listen + .14f*lean);
            void Set(int index, float weight) => suit.SetBlendShapeWeight(faceStart+index,weight*100);
            float gaze = viewer+.35f*Beat(20.45f,21.07f,23.78f,24.03f);
            Set(0,1);
            Set(1,door);
            Set(2,gaze);
            Set(3,closure);
            Set(4,alert);
            Set(5,worry);
            Set(6,press);
            expression.SetVector("_Gaze",new Vector4(3.65f*(gaze-door),.8f*gaze-1.25f*door,closure,alert));
            suit.SetPropertyBlock(expression);
        }
    }
}
