using UnityEngine;

namespace Neverwas
{
    // Three compact stage spaces, all in local metres. Their roots belong to the shot controller.
    internal sealed class TitanicSet
    {
        const int Iron = 0x253340, Ivory = 0xE8DDC4, Brass = 0xC5924E, Oak = 0x75452F;
        readonly TitanicKit kit;
        internal const float LightsOut = .50f;
        readonly Transform liner, lamps, reflections, oar, morning, evening;
        readonly TitanicCast.Arm left, right;

        public TitanicSet(TitanicKit k, Transform deck, Transform room, Transform sea)
        {
            kit = k;
            BoatDeck(deck);
            morning = kit.Group(room, "Morning aboard Carpathia", Vector3.zero);
            evening = kit.Group(room, "Evening aboard Titanic", Vector3.zero);
            Saloon(room);
            Evening(false);
            oar = kit.Group(sea, "Port rowlock", V(-.79f, .79f, 1.25f));
            left = new TitanicCast.Arm(k, sea, TitanicCast.Wool, TitanicCast.Linen, side: -1);
            right = new TitanicCast.Arm(k, sea, TitanicCast.Wool, TitanicCast.Linen, side: 1);
            reflections = kit.Group(sea, "Reflected lamps", Vector3.zero);
            Lifeboat(sea);
            liner = kit.Group(sea, "Distant liner", V(0, 0, 49));
            lamps = kit.Group(liner, "Lights", Vector3.zero);
            Profile();
            Sink(0);
        }

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        Transform Box(Transform parent, int color, float x, float y, float z,
                      float width, float height, float depth, bool solid = false)
            => kit.Box(parent, color, V(x, y, z), V(width, height, depth), solid);

        Light Pool(Transform parent, Vector3 pos, float range, float intensity)
        {
            var light = kit.Group(parent, "Lamplight", pos).gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = range;
            light.intensity = intensity;
            light.color = new Color(1, .77f, .5f);
            return light;
        }

        void BoatDeck(Transform d)
        {
            Box(d, 0x563C32, 0, -.08f, 4.5f, 7, .16f, 19, true);
            for (int i = -17; i <= 17; i++)
                Box(d, i % 3 == 0 ? 0xAF8764 : 0xBE9874, i * .2f, -.003f, 4.5f, .194f, .01f, 19);

            // Inboard deckhouse, sheltered seat and windows.
            Box(d, Ivory, -3.6f, 1.55f, 4.5f, .2f, 3.1f, 19, true);
            Box(d, 0x9C8D72, -3.25f, 3.1f, 4.5f, .9f, .2f, 19);
            Box(d, Oak, -3.46f, .12f, 4.5f, .12f, .24f, 19);
            Box(d, 0x353E40, -3.42f, 1, 4.5f, .12f, .06f, 19);
            for (int i = 0; i < 8; i++)
            {
                float z = -4 + 2.4f * i;
                if (i == 2)
                {
                    Entrance(d, z);
                    continue;
                }
                Box(d, Ivory, -3.39f, 1.16f, z, .26f, .078f, 1.11f);
                Box(d, Ivory, -3.39f, 2.36f, z, .26f, .078f, 1.11f);
                Box(d, 0x8C8779, -3.44f, 1.49f, z + 1.17f, .11f, 2.96f, .102f);
                kit.Beam(d, Ivory, V(-3.41f, 2.38f, z + 1.17f), V(-2.86f, 3, z + 1.17f), .07f);
                Box(d, Oak, -3.485f, 1.75f, z, .07f, 1.12f, .93f);
                kit.Glow(d, 0xF2B96A, V(-3.44f, 1.75f, z), V(.02f, .98f, .8f));
                Box(d, Ivory, -3.42f, 1.75f, z, .04f, .07f, .85f);
                Box(d, Ivory, -3.42f, 1.75f, z, .04f, 1, .045f);
            }
            Bench(d, -3, TitanicRescueView.Seat.z);
            Pool(d, V(-1.75f, 2.15f, -1.2f), 6, 5);
            Pool(d, V(-2.5f, 2, 5.4f), 6, 4);

            // The first pair of falls hangs empty. A second pair frames the next boat.
            Box(d, 0x0D2435, 0, -9.1f, 0, 260, .2f, 260);
            var sky = new System.Random(14);
            for (int i = 0; i < 128; i++)
            {
                float angle = (float)sky.NextDouble() * 2 * Mathf.PI;
                float height = (float)sky.NextDouble() * 30 + 1;
                float size = i % 6 == 0 ? .125f : .072f;
                kit.Glow(d, 0x9DB5C4, V(58 * Mathf.Cos(angle), height, 58 * Mathf.Sin(angle)),
                    size * Vector3.one);
                if (i % 2 == 0)
                    kit.Glow(d, 0x27475B, V(10 + height, -8.98f, 33 * Mathf.Sin(angle)), V(.15f, .014f, .95f));
            }
            for (int i = 0; i < 3; i++)
            {
                float y = .36f + i * .34f;
                int color = i == 2 ? Oak : Ivory;
                Box(d, color, 3.46f, y, 4.5f, .09f, .065f, 19);
                foreach (float z in new[] { -4.95f, 13.95f })
                    Box(d, color, 0, y, z, 7, .065f, .09f);
            }
            // Continuous invisible collision inside the open rails.
            Fence(d, V(3.48f, .6f, 4.5f), V(.1f, 1.2f, 19));
            foreach (float z in new[] { -4.95f, 13.95f })
            {
                Fence(d, V(0, .6f, z), V(7, 1.2f, .1f));
                for (int i = -2; i <= 2; i++)
                    Box(d, Ivory, i * 1.35f, .52f, z, .07f, 1.04f, .07f);
            }
            for (int i = 0; i <= 12; i++)
                Box(d, Ivory, 3.46f, .52f, -4.95f + i * 1.575f, .07f, 1.04f, .07f);
            foreach (float z in new[] { -2f, 4.2f, 7.2f, 13.4f }) Davit(d, z);
            var boat = kit.Group(d, "Next boat", V(4.3f, 0, 10.3f));
            Box(boat, 0x574136, 0, .26f, 0, 1.05f, .24f, 5.84f);
            foreach (int side in new[] { -1, 1 })
            {
                Box(boat, Ivory, .60f * side, .56f, 0, .12f, .73f, 6.33f)
                    .localRotation = Quaternion.Euler(0, 0, -12 * side);
                Box(boat, Oak, .68f * side, .93f, 0, .11f, .094f, 6.5f);
                Box(boat, Ivory, 0, .57f, side * 3.13f, 1.23f, .71f, .12f);
                Box(boat, Oak, 0, .93f, side * 3.13f, 1.35f, .1f, .16f);
                kit.Beam(boat, Iron, V(-.05f, .90f, side * 3.1f), V(-.05f, 1.16f, side * 3.1f), .053f);
            }
            for (int i = -2; i <= 2; i++)
                Box(boat, 0xC7966A, 0, .79f, i * 1.25f, 1.29f, .076f, .28f);

            var lamp = kit.Group(d, "Receiving lamp", V(1.4f, 0, 10.5f));
            Box(lamp, Iron, 0, 1.1f, 0, .095f, 2.2f, .095f, true);
            Box(lamp, Iron, 0, .14f, 0, .32f, .28f, .32f);
            Box(lamp, Brass, 0, 2.19f, 0, .4f, .08f, .4f);
            kit.Glow(lamp, 0xFFDD89, V(0, 2.42f, 0), V(.29f, .41f, .29f));
            foreach (float x in new[] { -.15f, .15f })
                Box(lamp, Brass, x, 2.42f, -.15f, .025f, .42f, .025f);
            Box(lamp, Iron, 0, 2.67f, 0, .46f, .1f, .46f);
            kit.Ball(lamp, Brass, V(0, 2.73f, 0), V(.33f, .24f, .33f));
            Box(lamp, Brass, 0, .32f, 0, .172f, .091f, .172f);
            Box(lamp, Brass, 0, 1.99f, 0, .15f, .033f, .15f);
            foreach (int side in new[] { -1, 1 })
            {
                Box(lamp, Brass, side * .15f, 2.42f, .15f, .025f, .42f, .025f);
                kit.Beam(lamp, Iron, V(0, 1.97f, 0), V(.18f * side, 2.18f, 0), .035f);
            }
            Pool(lamp, V(-.5f, 2.49f, -.84f), 7, 4.5f);
        }

        void Entrance(Transform deck, float z)
        {
            // Closed against the deckhouse. Keep the strip beside the bench clear.
            var doors = kit.Group(deck, "Second-class entrance", V(-3.4f, 0, z));
            const int trim = 0x482B24, panel = 0x995B36, green = 0x20454A;
            Box(doors, trim, 0, 1.15f, 0, .13f, 2.3f, 1.92f);
            foreach (int side in new[] { -1, 1 })
            {
                float leaf = side * .43f;
                Box(doors, Oak, .075f, 1.09f, leaf, .045f, 2.18f, .84f);
                Box(doors, panel, .1f, .54f, leaf, .022f, .78f, .61f);
                kit.Glow(doors, 0xF2B96A, V(.10f, 1.62f, leaf), V(.02f, .84f, .61f));
                Box(doors, Oak, .12f, 1.62f, leaf, .03f, .84f, .039f);
                Box(doors, Brass, .11f, 1.05f, side * .13f, .03f, .22f, .07f);
                kit.Ball(doors, Brass, V(.165f, 1.05f, side * .13f), .1f * Vector3.one);
            }
            Box(doors, green, .28f, 2.74f, 0, .81f, .14f, 2.1f);
            Box(doors, Brass, .28f, 2.68f, 0, .83f, .032f, 2.12f);
            Box(doors, green, .43f, 2.62f, 0, .31f, .10f, .31f);
            kit.Glow(doors, 0xFFE1A3, V(.43f, 2.49f, 0), V(.21f, .17f, .21f));
        }

        void Fence(Transform parent, Vector3 pos, Vector3 size)
            => kit.Group(parent, "Rail", pos).gameObject.AddComponent<BoxCollider>().size = size;

        void Davit(Transform d, float z)
        {
            var arm = kit.Group(d, "Davit", V(2.8f, 0, z));
            Box(arm, Iron, 0, .33f, 0, .46f, .66f, .42f, true);
            kit.Beam(arm, Ivory, V(0, .6f, 0), V(.25f, 3.6f, 0), .18f);
            kit.Beam(arm, Ivory, V(.25f, 3.6f, 0), V(1.45f, 4.08f, 0), .16f);
            kit.Beam(arm, Ivory, V(.12f, 2.2f, 0), V(1.45f, 4.08f, 0), .08f);
            kit.Beam(arm, Oak, V(0, .6f, 0), V(1.45f, 4.08f, 0), .026f);
            Box(arm, Ivory, 0, .66f, 0, .48f, .075f, .46f);
            Box(arm, Iron, .065f, 1.10f, 0, .25f, .19f, .34f);
            foreach (int side in new[] { -1, 1 })
            {
                kit.Ball(arm, Brass, V(.065f, 1.1f, side * .167f), V(.16f, .16f, .055f));
                kit.Beam(arm, Ivory, V(.08f, 1.46f, 0), V(0, .68f, .18f * side), .06f);
                Box(arm, 0xCFB991, 1.45f + .055f * side, 2.63f, 0, .026f, 2.9f, .026f);
            }
            kit.Ball(arm, Iron, V(1.45f, 4.08f, 0), V(.24f, .24f, .17f));
            kit.Ball(arm, Iron, V(1.45f, 1.18f, 0), V(.16f, .25f, .1f));
        }

        void Bench(Transform parent, float x, float z)
        {
            var bench = kit.Group(parent, "Bench", V(x, 0, z));
            Box(bench, Oak, 0, .45f, 0, .61f, .09f, 2.15f, true);
            foreach (float dz in new[] { -.84f, .84f })
                Box(bench, Iron, 0, .21f, dz, .39f, .42f, .095f);
            for (int i = 0; i < 3; i++)
                Box(bench, 0xA46339, Mathf.Sign(x) * .27f, .6f + .14f * i, 0, .07f, .12f, 2.1f);
        }

        internal void Evening(bool opening)
        {
            evening.gameObject.SetActive(opening);
            morning.gameObject.SetActive(!opening);
        }

        void Saloon(Transform r)
        {
            Box(r, 0x935E41, 0, -.085f, 0, 8, .17f, 9, true);
            Box(r, 0x782F2C, 0, .006f, 0, 3.5f, .01f, 9);
            Box(r, Ivory, 0, 3.2f, 0, 8, .2f, 9);
            foreach (int s in new[] { -1, 1 })
            {
                Box(r, 0x452E29, 0, 2.84f, 4.3f * s, 7.8f, .22f, .11f);
                Box(r, Brass, 0, 2.716f, 4.3f * s, 7.8f, .028f, .12f);
                Box(r, Brass, 0, .95f, 4.35f * s, 7.8f, .047f, .095f);
                Box(r, 0x482B26, 0, 1.61f, 4.19f * s, .94f, 1.06f, .05f);
                kit.Glow(evening, 0xEFAB58, V(0, 1.61f, 4.16f * s), V(.84f, .96f, .025f));
                kit.Glow(morning, 0xB2C9C1, V(0, 1.61f, 4.16f * s), V(.84f, .96f, .025f));
                Box(r, Oak, 0, 1.61f, 4.14f * s, .039f, .97f, .054f);
                Box(r, Oak, 0, 1.61f, 4.14f * s, .86f, .039f, .054f);
                Box(r, 0xBC8355, 0, .58f, 4.19f * s, .9f, .76f, .05f);
                Box(r, 0x502529, 1.56f * s, .014f, 0, .24f, .009f, 9);
                Box(r, 0xC6A370, 1.46f * s, .021f, 0, .022f, .009f, 9);
                for (int panel = 1; panel <= 4; panel++)
                {
                    foreach (int side in new[] { -1, 1 })
                    {
                        float x = side * (.39f + panel * .75f);
                        Box(r, 0x9D6746, x, .47f, 4.37f * s, .63f, .69f, .11f);
                        Box(r, 0xAF814F, x, 1.85f, 4.33f * s, .04f, 1.76f, .06f);
                    }
                }
                Box(r, Brass, 1.62f * s, .014f, 0, .04f, .01f, 9);
                Box(r, 0xDABB8A, 4 * s, 1.55f, 0, .2f, 3.1f, 9, true);
                Box(r, Oak, 0, 1.55f, 4.5f * s, 8, 3.1f, .2f, true);
                Box(r, 0x703A29, 3.88f * s, .45f, 0, .1f, .9f, 9);
                Box(r, Brass, 3.82f * s, .92f, 0, .085f, .055f, 9);
                Box(r, 0xE1C399, 0, 1.95f, 4.38f * s, 7.8f, 2, .05f);
                Box(r, 0x512C22, 0, 1.2f, 4.32f * s, 1.35f, 2.4f, .12f);
                Box(r, 0x925232, 0, 1.15f, 4.24f * s, 1.15f, 2.3f, .08f);
                kit.Ball(r, Brass, V(.45f, 1.1f, 4.17f * s), Vector3.one * .1f);
                for (int i = -1; i <= 1; i++)
                {
                    float z = i * 2.8f;
                    Box(r, Oak, 3.85f * s, 1.85f, z, .12f, 1.47f, 1.05f);
                    kit.Glow(morning, 0xACCEDE, V(3.77f * s, 1.85f, z), V(.055f, 1.31f, .9f));
                    kit.Glow(morning, 0x6795A8, V(3.76f * s, 1.42f, z), V(.05f, .44f, .9f));
                    kit.Glow(evening, 0x223450, V(3.77f * s, 1.85f, z), V(.055f, 1.31f, .9f));
                    Box(r, Oak, 3.74f * s, 1.1f, z, .34f, .075f, 1.17f);
                    Box(r, Ivory, 3.73f * s, 1.85f, z, .055f, .055f, .91f);
                    Box(r, Ivory, 3.73f * s, 1.85f, z, .055f, 1.33f, .05f);
                }
                Bench(r, 3.23f * s, -1.9f);
                Bench(r, 3.23f * s, 1.9f);
                var wool = kit.Group(morning, "Blankets", V(3.16f * s, .5f, 1.5f * s));
                for (int i = 0; i < 3; i++)
                {
                    Box(wool, i == 1 ? 0x636C6B : 0xC4A885, 0, .055f + i * .11f, 0, .48f, .108f, .76f);
                    Box(wool, Ivory, 0, .055f + i * .11f, .28f, .49f, .11f, .043f);
                    Box(wool, 0x463839, 0, .055f + i * .11f, .22f, .49f, .11f, .017f);
                    kit.Ball(wool, i == 1 ? 0x636C6B : 0xC4A885,
                        V(0, .055f + i * .11f, -.37f), V(.46f, .108f, .126f));
                }
                var table = kit.Group(r, "Cups", V(s * 2, 0, 2.72f * s));
                Box(table, Oak, 0, .76f, 0, 1.08f, .1f, .8f, true);
                Box(table, Oak, 0, .37f, 0, .16f, .74f, .16f);
                Box(table, Oak, 0, .06f, 0, .77f, .12f, .55f);
                Cup(table, -.2f, -.11f);
                Cup(table, .16f, .12f);
                Box(r, Oak, 0, 2.91f, 1.6f * s, .04f, .4f, .04f);
                kit.Glow(r, 0xFFE1A3, V(0, 2.67f, s * 1.6f), V(.36f, .22f, .36f));
                Box(r, Brass, 0, 2.8f, 1.6f * s, .45f, .07f, .45f);
                Pool(r, V(-.4f * s, 2.36f, s * 1.6f), 7, 2.75f);
                Pool(morning, V(3.5f * s, 2, -.5f), 5, 1.5f).color = new Color(.57f, .77f, 1);
                Pool(evening, V(0, 1.9f, s * 3.8f), 5, 1.8f);
            }
            for (int i = -2; i <= 2; i++)
                Box(r, 0x995736, 0, 3.05f, i * 1.8f, 8, .15f, .12f);
        }

        void Cup(Transform parent, float x, float z)
        {
            kit.Ball(parent, Ivory, V(x, .825f, z), V(.23f, .035f, .23f));
            kit.Ball(parent, Ivory, V(x, .88f, z), V(.145f, .116f, .145f));
            kit.Ball(parent, Oak, V(x, .922f, z), V(.118f, .042f, .118f));
            Box(parent, Ivory, x + .08f, .885f, z, .044f, .043f, .027f);
        }

        void Lifeboat(Transform sea)
        {
            // Keep the gunwale inside the frame at the seated camera height.
            Box(sea, 0x332521, 0, .32f, 1.25f, 4.5f, .53f, .16f);
            Box(sea, 0xCDA57A, 0, .6f, 1.25f, 4.55f, .065f, .19f);
            Box(sea, 0xA08160, 0, .48f, 1.15f, 4.55f, .026f, .025f);
            foreach (float x in new[] { -.79f, .79f })
            {
                Box(sea, 0x916644, x, .32f, 1.14f, .07f, .5f, .06f);
                Box(sea, Brass, x, .64f, 1.25f, .19f, .02f, .2f);
                Box(sea, Brass, x, .68f, 1.25f, .04f, .09f, .05f);
                Box(sea, Brass, x, .73f, 1.25f, .14f, .025f, .04f);
                foreach (float dx in new[] { -.07f, .07f })
                    Box(sea, Brass, x + dx, .77f, 1.25f, .024f, .11f, .04f);
            }
            // Rotate the loom, blade and grip about the same fixed pin.
            Box(oar, 0xB78455, 0, 0, -.85f, .055f, .054f, 3.51f);
            Box(oar, Oak, 0, 0, .75f, .048f, .048f, .45f);
            Box(oar, 0x58362B, 0, 0, 0, .078f, .076f, .27f);
            Box(oar, 0xC69B75, 0, 0, -2.73f, .18f, .032f, .84f);
            Box(oar, Ivory, 0, 0, -3.02f, .185f, .035f, .09f);
            for (int i = -4; i <= 4; i++)
            {
                Box(sea, 0x48322A, i * .46f, .45f, 1.149f, .046f, .24f, .03f);
                kit.Ball(sea, Iron, V(i * .46f, .535f, 1.13f), Vector3.one * .03f);
            }
            Box(sea, 0x132F42, 0, -.07f, 66, 270, .14f, 135);
            // Static specks, kept independent of Unity's shared random state on retries.
            var sky = new System.Random(1912);
            for (int i = 0; i < 85; i++)
            {
                float x = (float)sky.NextDouble() * 168 - 84;
                float y = (float)sky.NextDouble() * 44 + 2;
                float size = i % 7 == 0 ? .18f : .105f;
                kit.Glow(sea, i % 7 == 0 ? 0xC4D7E4 : 0x819DAE, V(x, y, 94), Vector3.one * size);
            }
            for (int i = 0; i < 48; i++)
            {
                float z = 4.8f + (float)sky.NextDouble() * 29;
                float x = ((float)sky.NextDouble() - .5f) * 1.06f * z;
                kit.Glow(reflections, i % 3 == 0 ? 0xAC815B : 0x6A635B,
                    V(x, .024f, z), V(z * (.021f + .01f * (i % 4)), .008f, .009f * z));
            }
            for (int i = 0; i < 65; i++)
            {
                float z = 2.5f + (float)sky.NextDouble() * 16;
                float x = ((float)sky.NextDouble() - .5f) * 1.8f * z;
                float length = (.02f + (float)sky.NextDouble() * .1f) * z;
                kit.Glow(sea, i % 4 == 0 ? 0x33576B : 0x1B384C,
                    V(x, .006f, z), V(length, .008f, .034f * z));
            }
        }

        void Profile()
        {
            // A foreshortened broadside study seen only from the lifeboat.
            const int hull = 0x101218;
            const int upper = 0x8A97A1;
            Box(liner, hull, .2f, -.56f, 0, 58, 7.2f, 3);
            Box(liner, hull, -29.7f, .05f, 0, 3, 6.3f, 2.91f).localRotation = Quaternion.Euler(0, 0, 12);
            kit.Ball(liner, hull, V(29, 1, 0), V(6, 4.4f, 2.9f));
            Box(liner, hull, 29, 2.75f, 0, 5.8f, .76f, 2.93f);
            Box(liner, upper, -.1f, 3.21f, 0, 63.7f, .38f, 3.08f);
            Box(liner, upper, -.25f, 4.36f, 0, 42, 2.02f, 2.95f);
            Box(liner, upper, -1.5f, 5.89f, 0, 38.3f, 1.1f, 2.7f);
            Box(liner, upper, -19.7f, 6.6f, 0, 3.4f, .96f, 2.9f);
            Box(liner, upper, 24.5f, 3.8f, 0, 8.25f, .8f, 2.8f);
            Box(liner, 0x886747, 0, 2.88f, -1.53f, 58.2f, .085f, .06f);
            for (int i = -4; i <= 4; i++)
            {
                float x = 4.52f * i;
                Box(liner, upper, x, 6.74f, 0, 2.16f, .62f, 1.2f);
                kit.Beam(liner, hull, V(x, 6.43f, -.8f), V(x + .26f, 7.45f, -.86f), .079f);
            }
            for (int row = 0; row < 3; row++)
            {
                float y = 3.85f + row * .99f;
                Box(liner, hull, -.4f, y, -1.48f, 40, .42f, .1f);
                for (int i = 0; i < 23; i++)
                {
                    if ((i * 3 + row) % 7 == 0) continue;
                    kit.Glow(lamps, row == 1 ? 0xFBCE88 : 0xFDE5B5,
                        V(i * 1.74f - 19.6f, y, -1.55f), V(1.16f, .33f, .05f));
                }
            }
            for (int i = -18; i <= 18; i++)
            {
                if (i % 6 == 0) continue;
                kit.Glow(lamps, 0xFFE0A9, V(i * 1.59f, 2.26f, -1.56f), V(.21f, .21f, .08f));
            }
            for (int i = 0; i < 4; i++)
            {
                float x = i * 8.48f - 13;
                var stack = kit.Group(liner, "Funnel", V(x, 6.22f, 0));
                stack.localRotation = Quaternion.Euler(0, 0, -8);
                Box(stack, 0xCB9354, 0, 1.74f, 0, 1.92f, 3.62f, 1.72f);
                Box(stack, hull, 0, 4.25f, 0, 1.96f, 1.58f, 1.8f);
                kit.Beam(liner, hull, V(x - 3.35f, 6.36f, 0), V(x, 9.57f, 0), .062f);
                kit.Beam(liner, hull, V(x + 3.3f, 6.36f, 0), V(x + 1.19f, 9.57f, 0), .062f);
            }
            foreach (int side in new[] { -1, 1 })
            {
                var mast = V(23 * side + 1, 14.46f, 0);
                kit.Beam(liner, hull, V(23 * side, 3.2f, 0), mast, .2f);
                kit.Beam(liner, hull, V(31 * side, 3.4f, 0), mast, .08f);
                kit.Beam(liner, hull, V(16 * side, 6.4f, 0), mast, .06f);
            }
            Box(liner, hull, 1, 14.33f, 0, 46, .064f, .06f);
        }

        // Presentation only. Evaluating the same time again restores the same frame.
        public void Sink(float t)
        {
            // Keep the elevated stern visible through the blackout. Water hides
            // the last mast before the final strokes, with no second camera cut.
            var p = Mathf.Clamp01(t / .8f);
            float fall = p * p * p * p;
            liner.localPosition = V(0, -2 * p - 21 * fall, 49);
            liner.localRotation = Quaternion.Euler(0, 0, 2 + 16 * Mathf.SmoothStep(0, 1, p));
            lamps.gameObject.SetActive(t < LightsOut);
            reflections.gameObject.SetActive(t < LightsOut);
            reflections.localScale = V(1 - .6f * p, 1, 1);
            reflections.localPosition = V(3 * p, 0, .22f * Mathf.Sin(31 * t));

            // One three-second stroke per oarlock cue, then hold through silence.
            float phase = Mathf.Min(32, t * 35) * (2 * Mathf.PI / 3);
            float yaw = (54 + 10 * Mathf.Cos(phase)) * Mathf.Deg2Rad;
            float pitch = .229f + .082f * Mathf.Sin(phase);
            Vector3 loom = V(Mathf.Sin(yaw), pitch, -Mathf.Cos(yaw)).normalized;
            oar.localRotation = Quaternion.LookRotation(loom);
            Vector3 grip = oar.localPosition + .033f * Vector3.up;
            left.Pose(V(-.24f, .67f, .13f), V(-.40f, .64f, .45f), grip + .67f * loom, 1, -14);
            right.Pose(V(.24f, .67f, .13f), V(.27f, .63f, .40f), grip + .84f * loom, 1, 12);
        }
    }
}
