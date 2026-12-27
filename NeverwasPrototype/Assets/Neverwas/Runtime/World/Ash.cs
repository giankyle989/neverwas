using UnityEngine;
using UnityEngine.Rendering;

namespace Neverwas
{
    public sealed partial class District
    {
        // Small windblown flakes share the district palette. The day clock also
        // freezes their motion while a reader is choosing a line.
        readonly Transform[] ash = new Transform[12];

        void ScatterAsh()
        {
            for (int i = 0; i < ash.Length; i++)
            {
                ash[i] = Group("River ash",Vector3.zero);
                for (int j = 0; j < 210; j++)
                {
                    float r = Range(.012f,.046f);
                    int c = i>5 && j%6==0 ? 0xff7632 : j%3==0 ? 0xc9af94 : 0x4e4037;
                    Block(c,V(Range(-55,133),Range(0,.46f),Range(-50,80)),V(r,.008f,r*.8f),
                        Quaternion.Euler(Range(10,80),Range(0,180),Range(-60,60)));
                }
                Flush();
                ash[i].GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            }
        }

        void Drift(float seconds, bool after)
        {
            int active = after ? 4 : seconds >= 660 ? 12 : seconds >= 240 ? 7 : 3;
            for (int i=0; i<ash.Length; i++)
            {
                Show(ash[i],i<active);
                if(i>=active) continue;
                float age = Mathf.Repeat(seconds * (.041f + i*.0016f) + i*.382f,1);
                float gust = Mathf.Sin(seconds * 1.37f + i);
                ash[i].position = V(age*18-9,6.7f-7.4f*age + .12f*gust, age*23-11+gust*.35f);
            }
        }
    }
}
