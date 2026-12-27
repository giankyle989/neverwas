using UnityEngine;

namespace Neverwas
{
    public sealed partial class District
    {
        static readonly int[] render = {0xD5B88F,0xD4C5A6,0xB89376,0xDBC49A,0xC69C7D,0xB0A28E};
        static readonly int[] tiles = {0x875144,0x6C3930,0x90503A,0x594842};
        static readonly int[] stones = {0x938776,0x817C72,0x867768,0x93836F,0x948470,0x908278,0x807464,0x998D7A};
        int Pick(int[] colors) => colors[random.Next(colors.Length)];

        void House(float x,float z,float yaw,float w)
        {
            // Entrance on local -Z. Keep the jettied floor above pedestrian headroom.
            Group("Jetty house",V(x,0,z),yaw);
            int stucco=Pick(render),roof=Pick(tiles);
            float e=Range(5.3f,7.8f),rise=w*.32f;
            Solid(0,2.4f,3.3f,w,5,6.7f);
            Box(stucco,0,1.45f,3.35f,w,2.9f,6.7f);
            Box(stucco,0,(e+2.9f)/2,3,w,e-2.9f,7.1f);
            Box(0x675954,0,.28f,3.22f,w+.1f,.56f,6.76f);
            Box(Timber,0,2.89f,2.93f,w+.2f,.32f,7.36f);
            Box(Timber,0,e,2.93f,w+.2f,.25f,7.36f);
            float half=w/2;
            for(int i=-2;i<=2;i++)
            {
                float a=i*(half-.09f)/2;
                Box(Timber,a,1.4f,-.08f,.19f,2.8f,.18f);
                Box(Timber,a,(e+2.86f)/2,-.61f,.16f,e-2.85f,.16f);
                Beam(Oak,V(a,2,-.06f),V(a,2.82f,-.78f),.14f);
                if(i!=0) Beam(Timber,V(a,e,-.61f),V(a-Mathf.Sign(i)*w/4,e+rise*(1-(Mathf.Abs(i)-1)/2f),-.61f),.14f);
            }
            // Gable, verge boards and ridge.
            Face(stucco,V(-half,e,-.55f),V(0,e+rise,-.55f),V(half,e,-.55f),V(half,e,-.55f));
            Face(stucco,V(half,e,6.5f),V(0,e+rise,6.5f),V(-half,e,6.5f),V(-half,e,6.5f));
            Box(Timber,0,e+rise/2,-.6f,.15f,rise,.16f);
            Box(Timber,0,e+rise+.14f,3,.24f,.25f,7.9f);
            for(int i=-1;i<=1;i+=2)
            {
                Beam(roof,V(i*(half+.14f),e,3),V(0,e+rise,3),.25f,7.82f);
                Beam(Timber,V(i*(half+.23f),e-.09f,-.95f),V(0,e+rise+.14f,-.95f),.21f);
                Box(Timber,i*half,3.4f,3,.18f,.2f,7.4f);
                for(int j=0;j<4;j++)
                    Box(Timber,i*half,e/2,j*2+.12f,.17f,e,.17f);
                for(int j=0;j<2;j++)
                {
                    float sx=i*w*(.125f+.25f*j);
                    float yy=Range(4.24f,e-1);
                    Box(Ebony,sx,yy,-.6f,1.16f,1.65f,.15f);
                    Box(random.Next(6)==0?0xD59853:0x4A5351,sx,yy,-.698f,.97f,1.42f,.07f);
                    Box(Oak,sx,yy,-.754f,.08f,1.5f,.06f);
                    Box(Oak,sx,yy+.18f,-.754f,1.02f,.08f,.07f);
                    Box(Oak,sx,yy-.87f,-.8f,1.3f,.14f,.45f);
                }
                float sign=i*w*.32f;
                Box(Timber,sign,1.65f,-.1f,1.6f,1.6f,.11f);
                for(int k=-2;k<=2;k++) Box(Oak,sign+k*.29f,1.65f,-.18f,.27f,1.45f,.09f);
                Box(Timber,sign,1.65f,-.26f,1.52f,.1f,.09f);
                Box(Oak,sign,.88f,-.22f,1.94f,.15f,.53f);
            }
            float high=e+rise+.8f;
            Box(Brick,1.57f,high-1.5f,3,.86f,3,.94f);
            Box(0x5E3E35,1.57f,high,3,.98f,.21f,1.06f);
            Box(Ebony,0,1.24f,-.12f,1.64f,2.48f,.2f);
            for(int i=-3;i<=3;i++) Box(Oak,i*.195f,1.15f,-.24f,.186f,2.3f,.09f);
            Box(Timber,0,2.3f,-.26f,1.53f,.12f,.19f);
            Box(Timber,0,.25f,-.26f,1.53f,.12f,.19f);
            Hoop(Brass,.44f,1.1f,-.34f,.09f,.023f,8);
        }

        void Road(float x,float z,float yaw,float length,float width,bool ruts=false)
        {
            Group("Setts",V(x,0,z),yaw);
            int n=Mathf.RoundToInt(width/.53f);
            float step=width/n;
            int rows=Mathf.RoundToInt(length/.32f);
            for(int j=0;j<rows;j++)
            {
                float y=.003f+Range(0,.003f);
                float v=j*(length/rows), v2=v+length/rows-.009f;
                for(int i=0;i<n;i++)
                {
                    float a=(i-n*.5f+(j%2)*.5f)*step;
                    float b=a+step-.013f;
                    Face(Pick(stones),V(a,y,v),V(a,y,v2),V(b,y,v2),V(b,y,v));
                }
            }
            for(int i=-1;i<=1;i+=2)
            {
                Box(0x796C57,i*width*.5f,.005f,length/2,.27f,.02f,length);
                if(ruts) Box(0x584536,i*.78f,.006f,length/2,.14f,.02f,length);
            }
        }

        void StreetPlan()
        {
            Group("Quayside ground",V(0,0,0));
            Solid(35,-.5f,18,164,1,75);
            Box(0x7F7060,35,-.51f,18,164,1,75);
            // Continuous district perimeter. Rails above the water make the edge legible.
            foreach(int x in new[]{-31,109})
            {
                Box(0x856654,x,1.7f,17,.42f,3.4f,71);
                Solid(x,1.7f,17,.42f,3.4f,71);
            }
            Box(0x765649,39,1.9f,53,140,3.8f,.5f);
            Solid(39,1.9f,53,140,3.8f,.5f);
            for(int i=0;i<18;i++) if(i!=10) House(-27+i*8,43,0,8);
            // Leave an open inland lane past the cart, bounded by houses either side.
            for(int i=0;i<7;i++) { House(-30,-12+8*i,-90,8); House(108,-10+8*i,90,8); }
            House(0,4,0,8); for(int i=0;i<2;i++) House(-16+8*i,4,0,8); for(int i=0;i<3;i++) House(-22+8*i,-5,180,8);
            for(int i=0;i<7;i++) House(-18+8*i,34,180,8);
            for(int i=0;i<5;i++) House(64+8*i,34,180,8);
            for(int i=0;i<12;i++) House(9+8*i,-9,0,8);
            for(int i=0;i<5;i++) { House(-22,7+i*6,90,6); House(99,0+i*7,-90,7); }
            // The upper and lower facades follow the diagonal sightline.
            for(int i=0;i<6;i++)
            {
                Vector3 v=V(52,0,38).normalized*(13+i*7.7f);
                if(i<5) House(v.x-2.5f,v.z+3.42f,-36.158f,7.7f);
                House(v.x+2.5f,v.z-3.42f,143.842f,7.7f);
            }
            Road(-26,0,90,26,6);
            Road(-26,0,0,38,6);
            Road(-26,38,90,78,6);
            Road(52,38,90,52,6,true);
            Road(104,-14,0,52,6,true);
            Road(0,-14,90,104,6);
            Road(0,-14,0,14,6);
            Road(0,0,53.842f,64.4f,6);
            Road(52,38,0,15,6);
            Quay();
        }

        void Quay()
        {
            Group("Thames",V(0,0,0));
            Box(0x526F70,34,-1.4f,-90,360,.35f,142);
            for(int i=0;i<520;i++)
                Box(i%2==0?0x7F998F:0x3C6264,Range(-30,112),-1.22f,Range(-72,-19.6f),Range(.7f,3.5f),.02f,.075f);
            for(int i=0;i<20;i++)
            {
                float x=-30+i*8;
                Box(0x67534E,x,1,-78,7.7f,Range(8,15),10);
            }
            for(int i=0;i<6;i++)
            {
                float x=-7+i*21;
                float z=-30-i%3*9;
                Box(Timber,x,-.35f,z,15,1.8f,3.6f);
                Box(Oak,x,.48f,z,15.4f,.29f,3.86f);
                Round(Oak,x,0,z,.17f,12,.09f);
                Box(Oak,x,10,z,7,.16f,.16f);
                for(int j=0;j<4;j++)
                    Beam(Rope,V(x,10,z),V(x+(j-1.5f)*4,.56f,z),.04f);
                Box(i%2==0?Brick:Chalk,x+1.26f,11.45f,z,2.48f,.78f,.053f);
                Box(Chalk,x,9.6f,z,6.6f,.7f,.57f);
            }
            for(int x=-30;x<102;x+=3)
            {
                Box(Timber,x,.65f,-18.6f,.24f,1.4f,.24f);
                Box(Oak,x+1.5f,1,-18.6f,3,.18f,.16f);
                Box(Oak,x+1.5f,.44f,-18.6f,3,.13f,.14f);
            }
            Solid(35.25f,1,-18.6f,133.5f,2,.27f);
            for(int x=-27;x<-4;x+=7) House(x,-10,180,7);
            Group("Landing",V(104,0,-18.6f));
            Solid(1.5f,.72f,0,8,1.5f,.3f,Target.Water);
            for(int i=0;i<8;i++) Box(0x6B5645,0,-.15f-i*.17f,-.22f-i*.38f,3.55f,.3f,.4f);
            for(int j=-1;j<=1;j+=2)
            {
                float x=1.84f*j;
                Round(Timber,x,-1,.52f,.26f,3.9f,.24f);
                Round(Oak,x,2.89f,.52f,.29f,.13f,.29f);
                for(int i=0;i<5;i++) Round(Rope,x,1.48f+i*.064f,.52f,.32f,.06f,.32f);
                Solid(x,1.4f,.52f,.54f,2.8f,.54f);
            }
            tie=Group("Singed tie",V(102.16f,0,-17.69f));
            Box(Brick,0,1.17f,0,.27f,.97f,.09f,5);
            Box(Ebony,.035f,.74f,0,.28f,.21f,.1f,5);
            for(int j=0;j<2;j++) Box(Chalk,.07f,1.32f+j*.11f,.052f,.15f,.039f,.02f,-15);
            Solid(0,1.18f,0,.46f,1.15f,.21f,Target.Tie);
        }
    }
}
