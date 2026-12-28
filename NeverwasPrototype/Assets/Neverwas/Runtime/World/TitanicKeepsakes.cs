using UnityEngine;

namespace Neverwas
{
    // Props are sampled from shot time. No animation callbacks survive a cut or a replay.
    internal sealed partial class TitanicCast
    {
        Transform service, tray, cup, writing, pen;
        Transform[] strokes;
        Arm leftSleeve, rightSleeve;
        const int China = 0xf6ecdc, Rim = 0x355b70;

        internal void BindKeepsakes(TitanicKit kit, Transform room)
        {
            service = kit.Group(room, "Tea service", Vector3.zero);
            leftSleeve = new Arm(kit, service, Wool, Linen);
            rightSleeve = new Arm(kit, service, Wool, Linen, side: 1);
            tray = kit.Group(service, "Tray", Vector3.zero);
            kit.Box(tray, 0x6e3823, Vector3.zero, new Vector3(.49f,.022f,.32f));
            kit.Box(tray, Linen, new Vector3(0,.012f,0), new Vector3(.445f,.004f,.28f));
            foreach (float side in new[]{-1f,1f})
            {
                kit.Box(tray, Brass, new Vector3(0,.015f,.154f*side), new Vector3(.49f,.019f,.01f));
                kit.Box(tray, Brass, new Vector3(.24f*side,.015f,0), new Vector3(.01f,.019f,.32f));
                kit.Box(tray, Brass, new Vector3(.26f*side,.023f,0), new Vector3(.015f,.015f,.14f));
                foreach (float end in new[]{-.064f,.064f})
                    kit.Box(tray, Brass, new Vector3(.25f*side,.022f,end), new Vector3(.035f,.015f,.014f));
            }
            cup = Porcelain(kit, -.105f);
            Porcelain(kit, .105f);

            writing = kit.Group(room, "Letter home", Vector3.zero);
            kit.Box(writing, 0x673c2d, new Vector3(0,.91f,-.59f), new Vector3(2.38f,.07f,.66f));
            kit.Box(writing, Brass, new Vector3(0,.92f,-.92f), new Vector3(2.37f,.01f,.007f));
            foreach (float x in new[]{-.94f,.94f})
                kit.Box(writing, 0x512e26, new Vector3(x,.45f,-.61f), new Vector3(.11f,.9f,.11f));
            kit.Box(writing, 0x243f39, new Vector3(0,.95f,-.6f), new Vector3(.8f,.014f,.55f));
            kit.Box(writing, 0xfff0cf, new Vector3(0,.96f,-.61f), new Vector3(.42f,.005f,.48f));
            kit.Box(writing, 0xb69a73, new Vector3(-.158f,.964f,-.61f), new Vector3(.002f,.001f,.46f));
            for (int i = 0; i < 9; i++)
                kit.Box(writing, 0xc8c4b8, new Vector3(0,.964f,-.466f-i*.041f), new Vector3(.39f,.001f,.0015f));
            strokes = new Transform[4];
            for (int i = 0; i < strokes.Length; i++)
            {
                strokes[i] = kit.Group(writing, "Line " + i, new Vector3(-.14f,.966f,-.46f-i*.082f));
                for (int j = 0; j < 25; j++)
                {
                    if (j % 7 == 0) continue;
                    kit.Beam(strokes[i], Ink, new Vector3(j*.011f,0,.004f*Mathf.Sin(j*2.4f)),
                        new Vector3((j+1)*.011f,0,.004f*Mathf.Sin((j+1)*2.4f)),.003f);
                }
            }
            pen = kit.Group(writing, "Pencil", Vector3.zero);
            kit.Beam(pen, 0xaa672b, Vector3.zero, new Vector3(.082f,.127f,0), .011f);
            kit.Beam(pen, Ink, Vector3.zero, new Vector3(.008f,.013f,0), .012f);
            ClearProps();
        }

        Transform Porcelain(TitanicKit kit, float x)
        {
            var root = kit.Group(tray, "Saucer", new Vector3(x,.021f,0));
            kit.Ball(root, Rim, Vector3.zero, new Vector3(.171f,.021f,.171f));
            kit.Ball(root, China, Vector3.up*.004f, new Vector3(.164f,.02f,.164f));
            var bowl = kit.Group(root, "Tea", Vector3.zero);
            kit.Ball(bowl, China, Vector3.up*.055f, new Vector3(.116f,.101f,.116f));
            kit.Ball(bowl, Rim, Vector3.up*.09f, new Vector3(.119f,.026f,.119f));
            kit.Ball(bowl, China, Vector3.up*.095f, new Vector3(.118f,.022f,.118f));
            kit.Ball(bowl, 0x7e4125, Vector3.up*.101f, new Vector3(.102f,.013f,.102f));
            Vector3 Loop(float a) => new Vector3(.051f+.032f*Mathf.Sin(a),.062f+.027f*Mathf.Cos(a),0);
            for (int i=0;i<9;i++)
                kit.Beam(bowl, China, Loop(i*Mathf.PI/9), Loop((i+1)*Mathf.PI/9),.009f);
            return bowl;
        }

        internal void ClearProps()
        {
            service.gameObject.SetActive(false);
            writing.gameObject.SetActive(false);
        }

        internal void Tea(bool earlier, float seconds)
        {
            bool show = !earlier || seconds < 10 || seconds >= 35;
            service.gameObject.SetActive(show);
            float lift = earlier ? Ease(seconds,2,7) : 1;
            float shake = earlier ? Ease(seconds,35,37) * (1-Ease(seconds,39,42)) : 1-Ease(seconds,1,4);
            tray.localPosition = earlier && seconds < 10
                ? Vector3.Lerp(new Vector3(-.86f,1.12f,-.48f),new Vector3(-.86f,1.09f,-.85f),lift)
                : new Vector3(0,1.08f,-.85f);
            cup.localPosition = new Vector3(.012f * shake * Mathf.Sin(48*seconds),0,0);
            cup.localRotation = Quaternion.Euler(0,0,shake*8*Mathf.Cos(41*seconds));
            var centre = tray.localPosition;
            var a = centre + new Vector3(-.23f,-.025f,-.04f);
            var b = centre + new Vector3(.23f,-.025f,-.04f);
            if (!earlier) a = Vector3.Lerp(a, centre + new Vector3(-.19f,.078f,0), Ease(seconds,.8f,3));
            float below = (1-lift) * .15f;
            leftSleeve.Pose(centre+new Vector3(-.28f,.05f,-.85f),centre+new Vector3(-.32f,-.18f,-.39f),a-Vector3.up*below,1);
            rightSleeve.Pose(centre+new Vector3(.28f,.05f,-.85f),centre+new Vector3(.32f,-.18f,-.39f),b-Vector3.up*below,1);
            if (!earlier) return;

            bell.Root.gameObject.SetActive(true);
            bell.Seated(false);
            bell.Place(new Vector3(-.86f,0,-.04f), -32*lift, 18-10*lift,0);
            float hint = Ease(seconds,18,22);
            var left = new Vector3(-.12f,1.12f+.18f*hint,-.32f);
            var right = new Vector3(.1f,1.3f-.18f*hint,-.32f);
            float release = Ease(seconds,2,4);
            bell.Left(Vector3.Lerp(bell.Local(new Vector3(-1.085f,1.095f,-.44f)),left,release),156*release*(1-hint));
            bell.Right(Vector3.Lerp(bell.Local(new Vector3(-.635f,1.095f,-.44f)),right,release),-156*hint);
        }

        internal void WriteLetter(bool adaSaved, bool ivySaved, bool georgeSaved, float seconds)
        {
            Room(false,adaSaved,1,ivySaved,georgeSaved);
            writing.gameObject.SetActive(true);
            bench.gameObject.SetActive(false);
            passengerWitness.Root.gameObject.SetActive(false);
            stewardWitness.Root.gameObject.SetActive(false);
            neighbour.Root.gameObject.SetActive(false);
            alf.Seated(false);
            mother.Seated(false);
            bell.Seated(false);
            reed.Seated(false);
            alf.Place(new Vector3(-.22f,0,.04f),-12, 26-20*Ease(seconds,9,13),0);
            float turn = Ease(seconds,18,24);
            float teach = ivySaved ? 0 : Ease(seconds,14,17)*(1-Ease(seconds,26,30));
            alf.Left(Vector3.Lerp(new Vector3(-.15f,.98f,-.21f),new Vector3(-.06f,1.13f+.22f*turn,-.34f),teach),156*teach*(1-turn));
            alf.Right(Vector3.Lerp(new Vector3(.15f,1.02f,-.24f),new Vector3(.06f,1.35f-.22f*turn,-.34f),teach),-156*teach*turn);
            var anchor = new Vector3(-.205f,.99f,-.52f);
            if (adaSaved)
            {
                mother.Place(new Vector3(-.75f,0,-.045f),-45,25,0);
                mother.Left(new Vector3(-.17f,1,-.24f));
                mother.Right(mother.Local(anchor));
            }
            if (ivySaved)
            {
                bell.Place(new Vector3(.92f,0,.065f),54,18,0);
                bell.Left(new Vector3(-.095f,1.08f+.23f*turn,-.38f));
                bell.Right(new Vector3(.1f,1.31f-.23f*turn,-.38f));
            }
            bool signing = georgeSaved && seconds >= 31;
            float write = 0;
            for (int i=0; i<4; i++)
            {
                float start = i==3 ? 34 : 3+i*9;
                float progress = Ease(seconds,start,start+6);
                strokes[i].gameObject.SetActive(i!=3 || georgeSaved);
                strokes[i].localScale = new Vector3(Mathf.Max(.001f,progress),1,1);
                if (i == 3) strokes[i].localPosition = new Vector3(.135f-.27f*progress,.966f,-.706f);
                if (i!=3 && seconds >= start) write = i+Mathf.Min(progress,.9999f);
            }
            float sign = Ease(seconds,34,40);
            var nib = signing
                ? new Vector3(.135f-.27f*sign,.968f,-.706f)
                : new Vector3(-.14f+.27f*(write%1),.968f,-.46f-.082f*Mathf.Floor(write));
            nib.y += .005f*Mathf.Sin(seconds*28);
            pen.localPosition = nib;
            pen.localRotation = Quaternion.Euler(0, signing ? -53 : 40,0);
            var grip = pen.TransformPoint(new Vector3(.043f,.068f,0));
            sleeves.gameObject.SetActive(true);
            // Place the nearer sleeve ends below the wide lens as well as the writing close-up.
            ellisLeft.Pose(new Vector3(-.33f,.78f,-1.73f),new Vector3(-.33f,1,-.98f),
                adaSaved ? new Vector3(-.28f,.98f,-.79f) : new Vector3(-.185f,.99f,-.75f),1);
            ellisRight.Pose(new Vector3(.35f,.78f,-1.73f),new Vector3(.27f,1,-1.06f),
                signing ? new Vector3(.36f,.99f,-.83f) : grip,1);
            if (georgeSaved)
            {
                reed.Place(new Vector3(.365f,0,-.04f),24,31,0);
                reed.Left(signing ? reed.Local(grip) : new Vector3(-.04f,1.15f,-.3f));
                reed.Right(new Vector3(.08f,1.15f,-.29f));
            }
        }
    }
}
