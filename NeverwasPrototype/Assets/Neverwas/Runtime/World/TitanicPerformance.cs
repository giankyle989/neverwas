using UnityEngine;
using Sound = Neverwas.TitanicSound.Sound;

namespace Neverwas
{
    public sealed partial class TitanicController
    {
        TitanicSound sound;
        TitanicCast.Arm arm;
        Transform forearm;
        Vector3 returnEye;
        Quaternion returnAngle;
        float stride;
        bool muted, still;
        string previousReply;

        void BindPerformance()
        {
            sound = new TitanicSound(gameObject);
            cast.BindKeepsakes(kit,room);
            forearm = kit.Group(stair,"The offered arm",Vector3.zero);
            arm = new TitanicCast.Arm(kit,forearm,TitanicCast.Wool,TitanicCast.Linen);
        }

        void Insert(Stage shot)
        {
            returnEye = eye.transform.position;
            returnAngle = eye.transform.rotation;
            Enter(shot);
        }

        static Vector3 Point(float x,float y,float z) => new Vector3(x,y,z);

        void Performance(float t)
        {
            switch (stage)
            {
                case Stage.Opening:
                    if (elapsed >= 45)
                    {
                        if (!stair.gameObject.activeSelf) { SetLocation(stair); RefreshStair(); }
                        View(TitanicStair.Foot + Vector3.up*1.55f, TitanicStair.Ada + Vector3.up*1.15f);
                        return;
                    }
                    cast.Room(true,true,Mathf.InverseLerp(9,34,elapsed));
                    cast.Tea(true,elapsed);
                    if (elapsed < 10) View(Point(-.86f,1.54f,-1.74f),Point(-.86f,1.21f,-.5f));
                    else if (elapsed < 35) View(Point(-.14f,1.53f,-1.93f),Point(-.14f,1.24f,-.18f));
                    else View(Point(0,1.53f,-1.49f),Point(0,1.10f,-.85f));
                    break;
                case Stage.Coat:
                    stairs.CoatMoment(t);
                    View(Point(-1.75f,1.55f,-2.25f),Point(-2.145f,1.15f,-.82f));
                    break;
                case Stage.Sleeve:
                    forearm.gameObject.SetActive(true);
                    var b = rescues.Bell;
                    rescues.BellMoment(t);
                    float extend = Mathf.SmoothStep(0,1,t/.29f) * (1-Mathf.SmoothStep(0,1,(t-.94f)/.06f));
                    arm.Pose(b+Point(.32f,1.19f,1.27f),b+Point(.25f,1.025f,.845f),
                        b+Point(.14f,1.172f,.392f) + Point(0,-.36f,.33f)*(1-extend),
                        1,Mathf.SmoothStep(0,120,(t-.34f)/.29f));
                    View(b+Point(.195f,1.56f,1.48f),b+Point(.08f,1.29f,.27f));
                    break;
                case Stage.Greeting:
                    cast.Room(false,attempt.AdaBoarded,Mathf.InverseLerp(6,33,elapsed),attempt.IvyBoarded,attempt.GeorgeBoarded);
                    if (elapsed < 6)
                    {
                        cast.Tea(false,elapsed);
                        View(Point(0,1.53f,-1.49f),Point(0,1.10f,-.85f));
                    }
                    else
                    {
                        cast.ClearProps();
                        if (elapsed < 21) View(Point(-.07f,1.54f,-1.79f),Point(-.07f,1.13f,-.31f));
                        else View(Point(0,1.55f,-2.19f),Point(0,1.09f,.03f));
                    }
                    break;
                case Stage.Letter:
                    var kept = store.Accepted;
                    cast.WriteLetter(kept.Ada,kept.Ivy,kept.George,elapsed);
                    if (elapsed < 7 || elapsed >= 31 && elapsed < 43)
                        View(Point(.02f,1.55f,-1.28f),Point(0,.95f,-.6f));
                    else View(Point(0,1.55f,-2.15f),Point(0,1.15f,-.25f));
                    break;
            }
        }

        void StartSound()
        {
            if (stage == Stage.End || stage == Stage.Title) sound.Ambience(null);
            else if (stage == Stage.Sea) sound.Ambience(Sound.Water);
            else sound.Ambience(deck.gameObject.activeSelf ? Sound.Wind : Sound.Room);
            if (stage == Stage.Sea) sound.Call("Row");
            if (stage == Stage.RailResult) sound.Call(attempt.GeorgeBoarded ? "Reed" : "Launch");
            if (stage == Stage.Calling) sound.Play(Sound.Knock);
            if (stage == Stage.Greeting || stage == Stage.Opening) sound.Play(Sound.China);
            if (stage == Stage.Sleeve || stage == Stage.Coat) sound.Play(Sound.Breath);
        }

        void ShotSound(float from, float to)
        {
            bool Hit(float second) => from < second && to >= second;
            switch (stage)
            {
                case Stage.Opening:
                    if (Hit(35)) sound.Play(Sound.Rumble);
                    if (Hit(36) || Hit(38)) sound.Play(Sound.China);
                    if (Hit(45)) { sound.Play(Sound.Knock); sound.Call("Watch"); }
                    break;
                case Stage.Calling:
                    if (Hit(4)) sound.Play(Sound.Step);
                    break;
                case Stage.Crossing:
                case Stage.Assisting:
                    if ((int)(from*1.65f) != (int)(to*1.65f)) sound.Play(Sound.Step);
                    if (Hit(2) || Hit(6)) sound.Play(Sound.Breath);
                    break;
                case Stage.Sea:
                    if (to < 31 && (int)(from/3) != (int)(to/3)) sound.Play(Sound.Stroke);
                    if (Hit(32)) { sound.Stop(); sound.Ambience(null); }
                    break;
                case Stage.Letter:
                    if (Hit(4) || Hit(12) || Hit(22) || (store.Accepted.George && Hit(35))) sound.Play(Sound.Pencil);
                    if (Hit(46)) sound.Play(Sound.China);
                    break;
            }
        }

        void SequenceText()
        {
            switch (stage)
            {
                case Stage.Opening:
                    Plate(24,22,366,elapsed < 35 ? "14 APRIL 1912     /     TITANIC" :
                        elapsed < 45 ? "23:40     /     TITANIC" : "15 APRIL     /     00:20");
                    if (elapsed < 5) Caption("IVY BELL    /    CUPS RATTLE","Careful, Mr Ward. That one’s full.");
                    else if (elapsed < 10) Caption("ELLIS WARD","Thank you, Mrs Bell. I’ll take the tray.");
                    else if (elapsed < 17) Caption("ADA FINCH","Cold again, Alf? Give me your hands.");
                    else if (elapsed < 22) Caption("IVY BELL","Watch, Alf. Turn them over.");
                    else if (elapsed < 28) Caption("ALF FINCH","Now yours, Mum.");
                    else if (elapsed < 31) Caption("ALF FINCH","If I lose you, where do I go?");
                    else if (elapsed < 35) Caption("ADA FINCH","At the stair. Wait and I’ll come.");
                    else if (elapsed < 41) Caption("THE TRAY","[A low shudder. The cups chatter.]");
                    else if (elapsed < 45) Caption("ELLIS WARD","The engines have stopped.");
                    else if (elapsed < 50) Caption("STEWARD    /    KNOCKING","Warm clothes and lifebelts, please. Up the stair!");
                    else Caption("ADA FINCH","I only went back for his coat.");
                    break;
                case Stage.Coat:
                    Caption("ADA FINCH",elapsed < 3 ? "The loop came loose. I was going to mend it." : "I promised I’d come here. At the stair.");
                    break;
                case Stage.Sleeve:
                    Caption("IVY BELL",elapsed < 3 ? "Your left, Mr Ward. Let me take it." : "Now we can go at my pace.");
                    break;
                case Stage.Sea:
                    Plate(24,22,398,elapsed < 7 ? "LATER     /     FROM THE BOAT" :
                        elapsed < 28 ? "NORTH ATLANTIC" : "02:20     /     15 APRIL");
                    if (elapsed < 7) Caption("OFFICER","Ward! Take that oar. Pull together, men.");
                    else if (elapsed < 12) Caption("IN THE BOAT","[Oarlocks creak. Water runs off the blades.]");
                    else if (elapsed >= Duration*TitanicSet.LightsOut && elapsed < 22) Caption("ELLIS WARD","The lights went out.");
                    else if (elapsed >= 28 && elapsed < 32) Caption("IN THE BOAT","[The oars keep pulling.]");
                    break;
                case Stage.Greeting:
                    if (elapsed < 6) Plate(24,22,387,"MORNING     /     CARPATHIA");
                    if (elapsed < 6) Caption("ELLIS WARD    /    CHINA RATTLES","Steady. There now.");
                    else if (elapsed < 13) Caption("ALF FINCH",attempt.AdaBoarded ? "I did wait." : "Your hands are cold, Mr Ward.");
                    else if (elapsed < 21) Caption(attempt.AdaBoarded ? "ADA FINCH" : "ALF FINCH",
                        attempt.AdaBoarded ? "I know, love. I know." : "Here. Give them to me.");
                    else if (elapsed < 27 && attempt.IvyBoarded) Caption("IVY BELL",attempt.AdaBoarded ?
                        "Seven, eight. There’s the bench." : "Seven, eight. Now the other hand, Alf.");
                    else if (elapsed >= 27 && attempt.GeorgeBoarded) Caption("GEORGE REED",attempt.AdaBoarded && attempt.IvyBoarded ?
                        "My turn next, lad?" : attempt.IvyBoarded ? "Eight. I waited, Mrs Bell." : "Can you get this button? My fingers won’t bend.");
                    else if (elapsed >= 27) Caption("MRS HALE","There’s another blanket here.");
                    break;
                case Stage.Letter:
                    if (elapsed < 7) Plate(24,22,415,"CARPATHIA     /     A FICTIONAL LETTER");
                    var kept = store.Accepted;
                    if (elapsed < 7) Caption("ALF FINCH","I got here with Mrs Hale. She held on all night.");
                    else if (elapsed < 14) Caption(kept.Ada ? "ADA FINCH" : "ELLIS WARD","I’ll hold the paper. What shall we put next?");
                    else if (elapsed < 22) Caption(kept.Ivy ? "IVY BELL" : "ALF FINCH",
                        kept.Ivy ? "Tell them the trick with the hands." : "Mrs Bell showed me. You turn them over, like this.");
                    else if (elapsed < 31) Caption("ALF FINCH","That way the other person gets warm too.");
                    else if (elapsed < 40) Caption(kept.George ? "GEORGE REED" : "ALF FINCH",
                        kept.George ? "Leave a bit of room. I’ll put my name to that." : "Read it back, Mr Ward. From the start.");
                    else if (elapsed < 45) Caption("ELLIS WARD","I got here with Mrs Hale …");
                    else Caption("15 APRIL 1912    /    A TRAY RATTLES","Titanic sank. Carpathia picked up survivors that morning.");
                    break;
            }
        }
    }
}
