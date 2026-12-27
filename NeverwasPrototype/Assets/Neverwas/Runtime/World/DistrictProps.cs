using UnityEngine;

namespace Neverwas
{
    public sealed partial class District
    {
        Transform tie, shirts, sling, cart, load, brace, scorch, jam;
        void Workshop()
        {
            Group("Hanging shears",V(0,0,3.3f));
            Box(Timber,0,4,0,5,.22f,.38f);
            for(int j=-1;j<=1;j+=2)
            {
                Hoop(Brass,j*.3f,3.55f,0,.27f,.09f);
                Beam(Brass,V(j*.2f,3.33f,0),V(-j*.51f,2.04f,0),.13f);
                Box(Brick,j*1.75f,2.93f,0,.65f,2.4f,.1f);
                Box(Brass,j*1.75f,1.91f,-.06f,.66f,.09f,.08f);
                Box(Brass,j*1.75f,1.91f,.06f,.66f,.09f,.08f);
            }
            Group("Work benches",Vector3.zero);
            for(int i=0;i<2;i++)
            {
                float z=1.4f+i*1.37f;
                Box(Oak,-1.26f,.8f,z,1.52f,.12f,1);
                for(int k=-1;k<=1;k+=2)
                    Box(Timber,-1.26f+k*.58f,.4f,z,.15f,.8f,.66f);
                Solid(-1.26f,.42f,z,1.52f,.85f,1);
            }
            Group("Chest",V(1.44f,0,2.85f));
            Box(Oak,0,.37f,0,1.1f,.74f,.69f);
            Box(Timber,0,.69f,0,1.18f,.13f,.73f);
            for(int j=-1;j<=1;j+=2) Box(Brass,.39f*j,.4f,0,.064f,.77f,.75f);
            Box(Brass,0,.55f,-.381f,.1f,.16f,.04f);
            Solid(0,.4f,0,1.16f,.8f,.75f,Target.Box);

            shirts=Group("Ash on cloth",V(-1.26f,0,1.4f));
            for(int i=0;i<4;i++)
            {
                Box(i%2==0?Chalk:0xFFF5DD,i*.09f-.14f,.91f+i*.095f,0,1.05f,.091f,.78f);
                Box(i%2==0?Teal:Brick,i*.21f-.34f,.92f+i*.095f,-.401f,.12f,.08f,.02f);
            }
            Box(Chalk,-.42f,.74f,-.51f,.34f,.48f,.045f,3);
            for(int i=0;i<17;i++) Box(Iron,Range(-.31f,.54f),1.246f,Range(-.32f,.3f),.037f,.009f,.045f);
            Solid(0,1.05f,0,1.26f,.55f,.98f,Target.Shirts);
            sling=Group("Knot",V(-1.26f,0,1.4f));
            Round(Chalk,0,.87f,0,.42f,.31f,.52f,.72f);
            Round(Chalk,0,1.18f,0,.52f,.25f,.14f,.72f);
            Round(Brick,0,1.4f,0,.15f,.1f,.19f);
            Hoop(Chalk,0,1.62f,0,.21f,.09f);
            Solid(0,1.22f,0,1.06f,.81f,.75f,Target.Shirts);
        }

        void Rail()
        {
            Group("Brick arch",V(-10,0,39.3f),90);
            for(int j=-1;j<=1;j+=2)
            {
                float x=3.62f*j;
                Solid(x,1.85f,0,.94f,3.7f,1.25f);
                for(int k=0;k<16;k++) Box(k%3==0?0xAD5F46:Brick,x,.115f+k*.23f,0,.94f,.226f,1.25f);
                Box(Chalk,x,3.65f,0,1.14f,.32f,1.42f);
            }
            for(int k=0;k<=30;k++)
            {
                float a=k*Mathf.PI/30;
                Box(k==15?Chalk:k%2==0?Brick:0xAD5F46,3.62f*Mathf.Cos(a),3.73f+3.62f*Mathf.Sin(a),0,.95f,.37f,1.25f,k*6);
            }
            Group("Fixed rail",V(0,0,0));
            Box(Oak,19.5f,1,42,63,.14f,.15f);
            for(int x=-12;x<=51;x+=3) Box(Timber,x,.49f,42,.13f,1,.15f);
            Solid(19.5f,.57f,42,63,1.14f,.18f);
            foreach(float x in new[]{-12,49})
            {
                Group("Rest bench",V(x,0,41.58f));
                Box(Teal,0,.51f,0,1.76f,.14f,.55f);
                for(int j=-1;j<=1;j+=2) Box(Oak,j*.68f,.25f,0,.16f,.5f,.44f);
                Solid(0,.32f,0,1.8f,.64f,.55f,Target.Seat);
            }
            foreach(int j in new[]{-1,1})
            {
                Group("Split gate",V(26,0,19),53.84f);
                float x=2.7f*j;
                Box(Timber,x,1.7f,0,.42f,3.4f,.44f);
                Box(Brass,x,3.4f,0,.48f,.13f,.48f);
                for(int i=0;i<8;i++) Box(Teal,x+(i-3.5f)*.35f,.97f,0,.32f,1.96f,.21f);
                Beam(Oak,V(x-1.36f,.21f,-.14f),V(x+1.36f,1.82f,-.14f),.18f);
                Solid(x,1.56f,0,2.8f,3.12f,.45f,Target.Gate);
            }
        }

        void Yard()
        {
            Group("Hoist",V(54,0,40));
            Box(Timber,2,3.8f,0,.45f,7.6f,.45f);
            Box(Oak,0,7.4f,0,8,.36f,.36f);
            Beam(Timber,V(2,4.35f,0),V(-1,7.4f,0),.28f);
            Beam(Rope,V(-3,7.4f,0),V(-3,3.5f,0),.06f);
            Hoop(Iron,-3,3.42f,0,.22f,.076f);
            Solid(2,3.8f,0,.45f,7.6f,.45f);
            Box(Oak,3.85f,.33f,.38f,2.76f,.65f,1.66f);
            Solid(3.85f,.33f,.38f,2.76f,.65f,1.66f);

            Group("Yard cloth",V(55,0,35));
            Box(Teal,0,1.75f,0,3,2.25f,.09f);
            Box(Oak,0,2.95f,0,3.6f,.16f,.16f);
            for(int j=-1;j<=1;j+=2) Box(Oak,j*1.64f,1.5f,0,.14f,3,.14f);
            Solid(0,1.5f,0,3.54f,3,.17f,Target.Cover);
            scorch=Group("Embers",V(55,0,35));
            for(int i=0;i<26;i++)
            {
                float x=Range(-1.38f,1.38f),y=Range(.88f,2.63f);
                Box(0xF98536,x,y,0,.12f,.18f,.12f,25);
                Box(Ebony,x,y,0,.095f,.155f,.13f,25);
            }
            cart=Group("Handcart",V(54,0,40.58f));
            for(int j=-1;j<=1;j+=2)
            {
                float x=.92f*j;
                for(int i=0;i<20;i++)
                {
                    float a=i*Mathf.PI/10,b=(i+1)*Mathf.PI/10;
                    var v=V(x,.68f+.63f*Mathf.Sin(a),.63f*Mathf.Cos(a));
                    Beam(Timber,v,V(x,.68f+.63f*Mathf.Sin(b),.63f*Mathf.Cos(b)),.11f);
                    if(i%2==0) Beam(Oak,V(x,.68f,0),v,.057f);
                }
                Box(Oak,j*.72f,.96f,.76f,.105f,.12f,3.8f);
                for(int i=0;i<3;i++) Box(Oak,j*.73f,1+i*.14f,0,.1f,.13f,2.1f);
            }
            Box(Timber,0,.77f,0,1.65f,.28f,2.25f);
            Solid(0,.77f,0,2,1.31f,2.12f,Target.Freight);
            Group("Load tally",V(-.36f,1.14f,-1.15f),0,cart);
            Box(Chalk,0,0,0,.52f,.41f,.05f);
            for(int i=0;i<2;i++) Box(Ebony,-.085f+i*.17f,0,-.032f,.048f,.26f,.015f,-22);
            Solid(0,0,0,.58f,.52f,.12f,Target.Tally);
            brace=Group("Braced seat",V(0,0,0),0,cart);
            Box(Teal,0,1.4f,.11f,1.68f,.13f,.57f);
            Box(Teal,0,1.7f,.38f,1.58f,.58f,.1f);
            load=Group("Freight",V(54,.91f,40.58f));
            for(int i=0;i<3;i++)
            {
                float z=(i-1)*.62f;
                Box(Rope,0,.42f,z,1.32f,.83f,.57f);
                for(int j=-1;j<=1;j+=2) Box(Brick,j*.4f,.42f,z,.087f,.86f,.6f);
                for(int j=0;j<2;j++) Box(Chalk,.4f,.45f+j*.092f,z-.311f,.073f,.024f,.017f,-14);
            }
            Solid(0,.42f,0,1.36f,.87f,1.9f,Target.Freight);
            jam=Group("Blocked exit",V(54,0,44.4f));
            for(int i=0;i<4;i++) Box(i%2==0?Rope:Oak,i*.7f-.8f,.59f,0,.69f,1.2f,1.2f);
            Solid(.24f,.6f,0,2.9f,1.2f,1.2f);
        }
    }
}



