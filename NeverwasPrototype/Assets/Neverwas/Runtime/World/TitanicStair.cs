using UnityEngine;

namespace Neverwas
{
    // Fictional return flight around the forward lift. Coordinates are floor points in metres.
    internal sealed class TitanicStair
    {
        const float Rise = 1.372f, Upper = 2 * Rise, Run = 2.4f, Lane = 1.65f, Width = 1.68f;
        const int Oak = 0x79482f, Panel = 0x995b36, Dark = 0x482b24, Brass = 0xd9a65a;
        const int Plaster = 0xf4dfbb, Green = 0x20454a, Carpet = 0x873938, Linen = 0xe6d6b4;
        internal static readonly Vector3 Foot = V(-Lane, 0, -2.24f);
        internal static readonly Vector3 Turn = V(0, Rise, 3.6f);
        internal static readonly Vector3 Landing = V(Lane, Upper, -1.42f);
        internal static readonly Vector3 Exit = V(Lane, Upper, -4.45f);
        internal static readonly Vector3 Ada = V(-2.27f, 0, -.45f);
        internal static readonly Vector3 Alf = V(2.26f, Upper, -.42f);

        readonly TitanicKit kit;
        readonly Transform root;
        readonly TitanicCast.Figure ada, alf, wife, husband;
        readonly BoxCollider adaBody;
        Transform coat;

        internal TitanicStair(TitanicKit k, Transform root)
        {
            kit = k;
            this.root = root;
            Passage();
            LandingAndExit();
            Well();
            Flight(-1);
            Flight(1);

            ada = new TitanicCast.Figure(k, root, "Ada at the foot", 0x196460, true);
            alf = new TitanicCast.Figure(k, root, "Alf at the seam", 0xa64d27, true);
            wife = new TitanicCast.Figure(k, root, "Neighbour", TitanicCast.WifeCoat, true);
            husband = new TitanicCast.Figure(k, root, "Neighbour's husband", TitanicCast.HusbandCoat, true);
            adaBody = ada.Root.GetComponentInChildren<BoxCollider>(true);
            Coat();
            Refresh(0, -1, true);
        }

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        void Box(int colour, float x, float y, float z, float width, float height, float depth,
                 bool solid = false) => kit.Box(root, colour, V(x, y, z), V(width, height, depth), solid);

        void Pendant(float x, float y, float z)
        {
            Box(Brass, x, y - .12f, z, .04f, .24f, .04f);
            Box(Green, x, y - .25f, z, .43f, .06f, .43f);
            kit.Glow(root, 0xffe2a1, V(x, y - .36f, z), V(.27f, .18f, .27f));
            Box(Brass, x, y - .46f, z, .31f, .035f, .31f);
            var light = kit.Group(root, "Electric light", V(x, y - .62f, z)).gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 5.5f;
            light.color = new Color(1, .85f, .65f);
            light.intensity = 2.4f;
            Box(Dark, x, y - .025f, z, .27f, .05f, .27f);
            foreach (int sign in new[] { -1, 1 })
                Box(Brass, x + .14f * sign, y - .36f, z - .14f * sign, .019f, .2f, .019f);
        }

        void Passage()
        {
            // E cross passage. Keep the approach between the folded linen and the opposite wall clear.
            Box(Green, -5.9f, -.08f, -1.37f, 10.2f, .16f, 2.74f, true);
            Box(Plaster, -5.9f, 2.68f, -1.37f, 10.2f, .16f, 2.74f);
            Box(Plaster, -11.08f, 1.3f, -1.37f, .16f, 2.6f, 2.74f, true);
            Box(Plaster, -5.9f, 1.3f, -2.82f, 10.2f, 2.6f, .16f, true);
            Box(Plaster, -6.75f, 1.3f, .08f, 8.5f, 2.6f, .16f, true);
            Box(Oak, -.73f, 1.3f, -1.37f, .16f, 2.6f, 2.74f, true);
            foreach (float z in new[] { -.03f, -2.71f })
            {
                bool front = z > -1;
                float span = front ? 8.5f : 10.2f, centre = front ? -6.75f : -5.9f;
                float inner = front ? -.05f : -2.69f;
                Box(Dark, centre, 2.50f, z, span, .12f, .082f);
                Box(Brass, centre, 2.43f, inner, span, .024f, .064f);
                Box(0x395856, centre, .59f, z, span, .78f, .042f);
                for (int i = 0; i < 10; i++)
                {
                    float x = -10.58f + i * .9f;
                    if (front && (x > -2.5f || x < -7f)) continue;
                    Box(0x233E40, x, .59f, inner, .055f, .76f, .036f);
                }
                Box(Oak, front ? -6.75f : -5.9f, .12f, z, front ? 8.5f : 10.2f, .24f, .07f);
                Box(Oak, front ? -6.75f : -5.9f, .99f, z, front ? 8.5f : 10.2f, .08f, .07f);
                Box(Brass, -5.9f, .003f, z + (front ? -.29f : .29f), 10.2f, .006f, .034f);
            }
            for (int i = 0; i < 3; i++) Pendant(-1.56f - 3.75f * i, 2.6f, -1.44f);
            for (int i = 0; i < 2; i++)
            {
                var door = kit.Group(root, "Cabin door", V(TitanicRescueView.Door(i).x, 0, -.08f));
                kit.Box(door, Dark, V(0, 1.09f, 0), V(1.13f, 2.18f, .11f));
                kit.Box(door, Oak, V(0, 1.04f, -.06f), V(.95f, 2.08f, .04f));
                foreach (float y in new[] { .53f, 1.55f })
                    kit.Box(door, Panel, V(0, y, -.09f), V(.74f, .76f, .03f));
                kit.Box(door, Dark, V(0, 1.70f, -.112f), V(.32f, .19f, .02f));
                // The two knocks have different thresholds even without the prompt.
                for (int bar = 0; bar <= i; bar++)
                    kit.Box(door, Brass, V((bar - i * .5f) * .07f, 1.70f, -.13f), V(.023f, .125f, .028f));
                kit.Box(door, Brass, V(.35f, 1.03f, -.11f), V(.085f, .23f, .03f));
                kit.Ball(door, Brass, V(.35f, 1.05f, -.18f), Vector3.one * .115f);
            }

            var linen = kit.Group(root, "Folded linen", V(-5.78f, 0, -.38f));
            kit.Box(linen, Oak, V(0, .4f, 0), V(1.3f, .8f, .56f), true);
            kit.Box(linen, Dark, V(0, .82f, 0), V(1.39f, .06f, .64f));
            foreach (float x in new[] { -.316f, .316f })
            {
                kit.Box(linen, Panel, V(x, .4f, -.29f), V(.57f, .62f, .03f));
                kit.Ball(linen, Brass, V(x * .4f, .6f, -.328f), Vector3.one * .074f);
            }
            for (int i = 0; i < 4; i++)
            {
                kit.Box(linen, i % 2 == 0 ? Linen : Plaster, V(0, .91f + .12f * i, 0), V(.89f, .117f, .47f));
                float y = .91f + .12f * i;
                kit.Box(linen, Green, V(-.28f, y, 0), V(.034f, .119f, .48f));
                kit.Box(linen, Green, V(.28f, y, 0), V(.034f, .119f, .48f));
                kit.Ball(linen, Linen, V(.43f, y, 0), V(.13f, .116f, .47f));
                kit.Box(linen, Green, V(.48f, y, -.14f), V(.033f, .093f, .026f));
            }
        }

        void LandingAndExit()
        {
            Box(Oak, 2.2f, Upper - .08f, -2.65f, 2.8f, .16f, 5.3f, true);
            Box(Plaster, 2.2f, Upper + 2.68f, -2.65f, 2.8f, .16f, 5.3f);
            Box(Plaster, 3.05f, Upper + 1.3f, .08f, 1.12f, 2.6f, .16f, true);
            Box(Carpet, Lane, Upper + .005f, -2.65f, 1.21f, .01f, 5.3f);
            Box(Brass, 2.2f, Upper + .013f, -.25f, 2.8f, .01f, .045f);
            // The seam under Alf's shoes is visible from either end of the runner.
            Box(Dark, 2.2f, Upper + .013f, -.49f, 2.8f, .012f, .04f);
            Box(Brass, 2.2f, Upper + .014f, -.52f, 2.8f, .012f, .016f);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = 2.2f + 1.4f * side;
                Box(Plaster, x + .08f * side, Upper + 1.3f, -2.65f, .16f, 2.6f, 5.3f, true);
                Box(Oak, x, Upper + .5f, -2.65f, .06f, 1, 5.3f);
                Box(Dark, x, Upper + 1, -2.65f, .14f, .08f, 5.3f);
                Box(Green, x, Upper + 2.37f, -2.65f, .067f, .28f, 5.3f);
                Box(Brass, x, Upper + 2.22f, -2.65f, .09f, .03f, 5.3f);
                Box(Brass, Lane + .54f * side, Upper + .012f, -2.65f, .027f, .01f, 5.3f);
                for (int i = 0; i < 5; i++)
                    Box(Panel, x - .035f * side, Upper + .52f, -.53f - 1.06f * i, .027f, .68f, .89f);
            }
            Pendant(1.72f, Upper + 2.6f, -1.48f);
            Pendant(1.72f, Upper + 2.6f, -4.46f);

            // Keep the next flight visible beyond the point where Ellis confirms the ascent.
            Box(Oak, 3.02f, Upper + 1.3f, -5.38f, 1.16f, 2.6f, .16f, true);
            Box(Dark, Lane, Upper + 2.42f, -5.38f, 1.68f, .36f, .16f);
            kit.Group(root, "Onward threshold", V(Lane, Upper + 1.2f, -5.31f))
                .gameObject.AddComponent<BoxCollider>().size = V(Width, 2.4f, .06f);
            for (int i = 0; i < 8; i++)
                Box(i % 2 == 0 ? Panel : Oak, Lane, Upper + .16f * i, -5.45f - .3f * i, Width, .32f, .3f);
            foreach (float x in new[] { .81f, 2.49f })
            {
                Box(Plaster, x, Upper + 2, -6.55f, .12f, 4, 2.5f);
                kit.Beam(root, Dark, V(x, Upper + 1, -5.3f), V(x, Upper + 2.28f, -7.7f), .12f);
            }
            Box(Plaster, Lane, Upper + 4, -6.55f, 1.8f, .14f, 2.5f);
            kit.Glow(root, 0xfadc9e, V(Lane, Upper + 2, -7.79f), V(Width, 4, .1f));
        }

        void Well()
        {
            float ceiling = Upper + 2.6f;
            Box(Oak, 0, Rise - .09f, 3.7f, 5, .18f, 2.6f, true);
            Box(Carpet, 0, Rise + .005f, Turn.z, 4.5f, .01f, 1.28f);
            foreach (float z in new[] { 3.02f, 4.18f })
                Box(Brass, 0, Rise + .012f, z, 4.42f, .01f, .027f);

            Box(Plaster, 0, ceiling + .08f, 2.5f, 5, .16f, 5);
            Box(Plaster, 0, ceiling / 2, 5.08f, 5, ceiling, .16f, true);
            Box(Oak, 0, Rise + .54f, 4.98f, 5, 1.08f, .06f);
            Box(Dark, 0, Rise + 1.08f, 4.94f, 5, .085f, .11f);
            for (int i = -2; i <= 2; i++)
            {
                Box(Panel, i, Rise + .55f, 4.94f, .82f, .74f, .03f);
                Box(Oak, i, 3.54f, 4.97f, .06f, 2.08f, .09f);
                Box(Green, i, 3.8f, 4.91f, .62f, .57f, .06f);
                Box(Brass, i, 3.8f, 4.87f, .23f, .23f, .04f);
                kit.Box(root, Green, V(i, 3.8f, 4.844f), V(.137f, .137f, .029f))
                    .localRotation = Quaternion.Euler(0, 0, 45);
            }
            foreach (float x in new[] { -2.57f, 2.57f })
                Box(Plaster, x, ceiling / 2, 2.5f, .16f, ceiling, 5, true);

            // Narrow the lift casing at the bend to open the two views from the turn.
            Box(Oak, 0, ceiling / 2, .94f, 1.62f, ceiling, 1.88f, true);
            Box(Oak, 0, Rise / 2, 2.14f, 1.62f, Rise, .52f, true);
            Box(Dark, 0, ceiling / 2, 2.14f, .92f, ceiling, .52f, true);
            Box(Panel, 0, 2.63f, 2.41f, .76f, 2.13f, .05f);
            for (int i = -2; i <= 2; i++)
                Box(Brass, i * .14f, 2.77f, 2.45f, .024f, 1.47f, .03f);
            Box(Plaster, -Lane, (ceiling + 2.6f) / 2, -.08f, Width, ceiling - 2.6f, .16f);
            foreach (int side in new[] { -1, 1 })
            {
                for (int i = 0; i < 3; i++)
                {
                    float height = .87f + i * 1.76f;
                    Box(Dark, .82f * side, height, .94f, .04f, 1.57f, 1.69f);
                    Box(Panel, .84f * side, height, .94f, .04f, 1.46f, 1.58f);
                    Box(Oak, .86f * side, height, .94f, .025f, 1.29f, 1.41f);
                }
                Box(Oak, 2.46f * side, ceiling - .12f, 2.5f, .08f, .24f, 5);
                Box(Brass, 2.44f * side, ceiling - .24f, 2.5f, .11f, .03f, 5);
            }
            Pendant(0, ceiling, Turn.z);
        }

        void Flight(int side)
        {
            float x = side * Lane, start = side < 0 ? 0 : Upper;
            float rise = -side * Rise;
            var slope = Quaternion.Euler(-Mathf.Atan2(rise, Run) * Mathf.Rad2Deg, 0, 0);
            var mid = V(x, start + rise / 2, Run / 2);
            var ramp = kit.Group(root, "Smooth stair collision", mid - slope * V(0, .09f, 0));
            ramp.localRotation = slope;
            ramp.gameObject.AddComponent<BoxCollider>().size = V(Width, .18f, Mathf.Sqrt(Run * Run + Rise * Rise));

            for (int i = 0; i < 8; i++)
            {
                float z = (i + .5f) * Run / 8;
                float tread = start + rise * z / Run;
                Box(Oak, x, tread - .11f, z, Width, .22f, .3f);
                Box(Carpet, x, tread - .105f, z, 1.21f, .22f, .306f);
                Box(Brass, x, tread + .007f, z + .134f * side, 1.56f, .014f, .03f);
            }
            foreach (float edge in new[] { x - .79f, x + .79f })
            {
                for (int i = 0; i <= 8; i++)
                {
                    float y = start + rise * i / 8;
                    float z = Run * i / 8;
                    bool end = i == 0 || i == 8;
                    float size = end ? .11f : .042f;
                    Box(end ? Dark : Oak, edge, y + .43f, z, size, 1.04f, size);
                    if (end)
                    {
                        Box(Dark, edge, y + .12f, z, .16f, .24f, .16f);
                        Box(Brass, edge, y + .76f, z, .129f, .037f, .129f);
                        Box(Panel, edge, y + .89f, z, .155f, .09f, .155f);
                        kit.Ball(root, Brass, V(edge, y + 1, z), Vector3.one * .157f);
                    }
                    else
                    {
                        Box(Panel, edge, y + .47f, z, .065f, .28f, .065f);
                        Box(Brass, edge, y + .62f, z, .07f, .03f, .07f);
                    }
                }
                kit.Beam(root, Dark, V(edge, start + .93f, 0), V(edge, Rise + .93f, Run), .092f);
                kit.Beam(root, Brass, V(edge, start + .947f, 0), V(edge, Rise + .947f, Run), .053f);
            }
        }

        void Coat()
        {
            const int rust = 0xAC4D2B, hem = 0x632B23;
            coat = kit.Group(ada.Root, "Alf's coat", Vector3.zero);
            kit.Box(coat, rust, V(0, -.21f, 0), V(.32f, .53f, .12f));
            kit.Box(coat, hem, V(0, -.21f, -.065f), V(.022f, .51f, .01f));
            kit.Box(coat, hem, V(0, -.461f, -.002f), V(.323f, .021f, .124f));
            for (int i = 0; i < 4; i++)
                kit.Ball(coat, Brass, V(.024f, -.08f - .1f * i, -.07f), Vector3.one * .024f);
            foreach (int s in new[] { -1, 1 })
            {
                var armhole = V(s * .156f, .01f, 0);
                var cuff = V(s * .23f, -.31f, 0);
                kit.Ball(coat, rust, armhole, V(.141f, .119f, .144f));
                kit.Beam(coat, rust, armhole, cuff, .132f);
                kit.Beam(coat, hem, Vector3.Lerp(armhole, cuff, .91f), cuff, .139f);
                kit.Ball(coat, Dark, cuff, V(.097f, .026f, .106f));
                kit.Beam(coat, hem, V(s * .12f, .068f, -.055f), V(0, -.065f, -.07f), .043f);
                kit.Beam(coat, hem, V(.05f * s, -.28f, -.065f), V(.13f * s, -.23f, -.065f), .023f);
            }
            // The loose loop Ada was mending at the collar.
            kit.Beam(coat, Linen, V(-.04f, .04f, 0), V(-.02f, .103f, 0), .01f);
            kit.Beam(coat, Linen, V(-.02f, .103f, 0), V(.028f, .083f, 0), .01f);
        }

        void HoldCoat(float left, float right)
        {
            // Grip the shoulders, then slip each hand through the back of its armhole.
            float pull = (left + right) * .5f;
            coat.localPosition = V(0, 1.15f + .08f * pull, -.36f + .052f * pull);
            coat.localRotation = Quaternion.Euler(-6 * pull, 0, 7 * (left - right));
            Vector3 Grip(float side, float amount)
            {
                var point = V(side * (.161f + .018f * amount), .03f - .124f * amount, -.04f + .055f * amount);
                return coat.localPosition + coat.localRotation * point;
            }
            ada.Left(Grip(-1, left));
            ada.Right(Grip(1, right));
        }

        internal void CoatMoment(float t)
        {
            float Tuck(float start) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(start, start + .25f, t))
                                      * Mathf.SmoothStep(1, 0, Mathf.InverseLerp(.79f, .99f, t));
            var gaze = Mathf.SmoothStep(5, 32, Mathf.InverseLerp(0, .22f, t));
            ada.Place(Ada, -18, Mathf.SmoothStep(gaze, 5, Mathf.InverseLerp(.59f, .86f, t)), 0);
            HoldCoat(Tuck(.13f), Tuck(.29f));
        }

        // Sample the same pose after a wait, a paid action or ordinary movement.
        internal void Refresh(int seconds, int climbStart, bool alfAtLanding)
        {
            float t = climbStart < 0 ? -1 : (float)(seconds - climbStart) / Simulation.TitanicAttempt.ClimbDuration;
            // A sampled climb must never pin Ellis against the lift casing.
            HoldCoat(0, 0);
            adaBody.enabled = t < 0;
            ada.Root.gameObject.SetActive(t < 1);
            if (t < 0) ada.Place(Ada, -18, 5, 0);
            else if (t < 1) Climb(t);

            alf.Root.gameObject.SetActive(alfAtLanding);
            wife.Root.gameObject.SetActive(alfAtLanding);
            if (alfAtLanding)
            {
                bool gather = seconds >= 330 && climbStart < 0;
                alf.Place(Alf, 145, -2, 0);
                alf.Left(V(-.19f, 1, -.22f));
                alf.Right(V(.16f, .98f, -.23f));
                wife.Place(V(gather ? 2.88f : 3.09f, Upper, -.47f), 82, 19, 0);
                wife.Left(V(-.15f, 1.02f, -.21f));
                wife.Right(V(.18f, 1.04f, seconds >= 120 ? -.59f : -.23f));
            }
            // The husband can still answer here after the boy has gone with his wife.
            husband.Place(alfAtLanding ? V(3.03f, Upper, -1.36f) : Alf, 122, 8, 0);
            husband.Left(V(-.16f, 1.04f, -.23f));
            husband.Right(V(.18f, .96f, -.21f));
        }

        void Climb(float t)
        {
            const float outside = Lane + .34f;
            var first = V(-outside, 0, 0);
            var second = V(outside, Upper, 0);
            Vector3 at;
            if (t < .08f) at = Vector3.Lerp(Ada, first, t / .08f);
            else if (t < .32f) at = Vector3.Lerp(first, V(-outside, Rise, Run), (t - .08f) / .24f);
            else if (t < .68f)
            {
                float angle = Mathf.PI * (t - .32f) / .36f;
                at = V(-outside * Mathf.Cos(angle), Rise, Run + 1.6f * Mathf.Sin(angle));
            }
            else if (t < .92f) at = Vector3.Lerp(V(outside, Rise, Run), second, (t - .68f) / .24f);
            else at = Vector3.Lerp(second, Landing, (t - .92f) / .08f);
            float yaw = Mathf.Lerp(-180, 0, Mathf.InverseLerp(.32f, .68f, t));
            ada.Place(at, yaw, 2, Mathf.Sin(t * 54));
        }
    }
}
