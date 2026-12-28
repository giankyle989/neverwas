using UnityEngine;
using static UnityEngine.Mathf;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        Transform releaseLever,starboardLeft,starboardRight;

        void PoseRelease()
        {
            float elapsed=rescue.Open?(float)(rescue.Seconds-rescue.OpenedAt):0;
            releaseLever.localRotation=Quaternion.Euler(Lerp(-48,38,Ease(0,.31f,elapsed)),0,0);
            starboardLeft.localRotation=Quaternion.Euler(0,-90*Ease(.18f,1.02f,elapsed),0);
            starboardRight.localRotation=Quaternion.Euler(0,90*Ease(.25f,1.12f,elapsed),0);
        }

        void BuildRelease()
        {
            // An enclosed return behind the clock. Both streams bend in
            // towards the stairs, out of view behind the central bulkhead.
            Trim(wood,0,-.05f,26,10,.1f,4);
            Trim(ivory,0,2.98f,26,10,.12f,4);
            Trim(inset,0,1.48f,28,10,2.96f,.12f);
            Trim(wood,0,1.48f,26,.16f,2.96f,4);
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*ExitX;
                Trim(wood,s*4.94f,1.48f,26,.12f,2.96f,4);
                Trim(ivory,s*2.5f,1.89f,27.925f,4.8f,1.82f,.06f);
                Trim(brass,s*2.5f,.99f,27.88f,4.8f,.046f,.06f);
                for(int rib=1;rib<=4;rib++)
                    Trim(wood,s*rib,1.89f,27.88f,.088f,1.82f,.084f);
                for(int hinge=-1;hinge<=1;hinge+=2)
                    Trim(inset,x+hinge*1.13f,1.2f,23.98f,.18f,2.4f,.26f);
                Turn(cup,brass,V(x,2.91f,25.67f),1.35f,180);
                SetPiece(globe,lamp,V(x,2.72f,25.67f),V(.25f,.31f,.25f),Quaternion.identity);
            }
            FinishSection("Boat passages",flowDoors);
            BoatDoor(-1,-1);
            BoatDoor(-1,1);
            starboardLeft=BoatDoor(1,-1);
            starboardRight=BoatDoor(1,1);

            // Brass quadrant and porcelain handgrip on the promenade side
            // of the pier. Keep both the player and the first lane clear.
            const float xPost=.925f,zPost=13.69f;
            Trim(inset,xPost,1.105f,zPost,.113f,.645f,.116f);
            Trim(wood,xPost,1.073f,13.81f,.11f,.184f,.24f);
            Trim(brass,xPost,.827f,zPost,.145f,.086f,.147f);
            Trim(gold,xPost,1.41f,zPost,.15f,.037f,.15f);
            Turn(cup,brass,V(xPost,1.436f,zPost),.95f);
            Turn(globe,lamp,V(xPost,1.55f,zPost),.18f);
            GalleryLight(V(xPost-.12f,1.52f,zPost-.13f),OpalLight,.22f,.93f);
            var axle=Quaternion.Euler(0,0,90);
            SetPiece(drum,brass,V(xPost,1.046f,zPost),V(.251f,.079f,.251f),axle);
            SetPiece(drum,dark,V(xPost-.08f,1.046f,zPost),V(.219f,.008f,.219f),axle);
            for(int i=-5;i<=4;i++)
            {
                var angle=Quaternion.Euler(i*10,0,0);
                SetPiece(block,gold,V(xPost-.091f,1.046f,zPost)+angle*V(0,.091f,0),
                    V(.01f,.028f,.007f),angle);
            }
            FinishSection("Starboard release",flowDoors);
            releaseLever=new GameObject("Starboard lever").transform;
            releaseLever.SetParent(flowDoors,false);
            releaseLever.localPosition=V(xPost-.118f,1.046f,zPost);
            SetPiece(drum,gold,Vector3.zero,V(.092f,.036f,.092f),axle);
            SetPiece(drum,brass,V(0,.126f,0),V(.037f,.126f,.037f),Quaternion.identity);
            SetPiece(drum,gold,V(0,.235f,0),V(.066f,.013f,.066f),Quaternion.identity);
            SetPiece(globe,enamel,V(0,.282f,0),V(.092f,.121f,.092f),Quaternion.identity);
            FinishSection("Release handle",releaseLever,true);
        }

        Transform BoatDoor(int side,int hinge)
        {
            var leaf=new GameObject(side<0?"Port door":"Starboard door").transform;
            leaf.SetParent(flowDoors,false);
            leaf.localPosition=V(side*ExitX+hinge*1.033f,0,24);
            // Swing away from the crowd. Trim both sides of each leaf.
            float x=-hinge*.517f;
            Trim(wood,x,1.2f,0,1.034f,2.4f,.064f);
            for(int face=-1;face<=1;face+=2)
            {
                Trim(inset,x,.54f,face*.045f,.815f,.752f,.045f);
                Trim(wood,x,.54f,face*.067f,.7f,.632f,.026f);
                Trim(brass,x,1.735f,face*.045f,.824f,1.032f,.04f);
                Trim(dark,x,1.735f,face*.063f,.76f,.97f,.022f);
                Trim(brass,x,1.735f,face*.075f,.034f,.98f,.019f);
                Trim(brass,x,1.735f,face*.075f,.766f,.034f,.019f);
                Trim(brass,-hinge*.91f,1.049f,face*.04f,.091f,.285f,.056f);
                Turn(globe,gold,V(-hinge*.91f,1.082f,face*.103f),.096f);
            }
            FinishSection("Swing door",leaf,true);
            if(side<0) leaf.localRotation=Quaternion.Euler(0,hinge*90,0);
            return leaf;
        }
    }
}
