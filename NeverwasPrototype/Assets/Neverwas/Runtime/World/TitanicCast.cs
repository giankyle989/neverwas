using UnityEngine;

namespace Neverwas
{
    // Sampling the final pose directly must give the same contacts as uninterrupted play.
    internal sealed partial class TitanicCast
    {
        internal const int Wool = 0x203043, Teal = 0x196460, Rust = 0xa64d27;
        internal const int Linen = 0xe6d6b4, Skin = 0xd69972, Ink = 0x201c20;
        internal const int Brass = 0xd6a353;
        internal const int HusbandCoat = 0x983e31, WifeCoat = 0x633955;
        internal const int IvyCoat = 0x73558c, GeorgeCoat = 0x304d75;
        public static readonly Vector3 Husband = new Vector3(-1.45f, 0, 10);
        static readonly Vector3 Receiver = new Vector3(.79f, 0, 10.08f);
        static readonly Vector3 Offered = new Vector3(.46f, 1.16f, 9.81f);
        readonly Figure ada, steward, husband, passenger, mother, alf;
        readonly Figure neighbour, bell, reed, passengerWitness, stewardWitness;
        readonly Figure[] speakers;
        readonly Transform sleeves, bench;
        readonly Arm ellisLeft, ellisRight;

        public TitanicCast(TitanicKit k, Transform deck, Transform room)
        {
            ada = new Figure(k, deck, "Ada Finch", Teal, true);
            steward = new Figure(k, deck, "Receiving steward", Wool, true);
            husband = new Figure(k, deck, "Neighbour's husband", HusbandCoat, true);
            Witness(Husband, false);
            // The queue obscures a shoulder-height call from Ada, but the lamp rises above it.
            passenger = new Figure(k, deck, "Passenger in line", 0x484939, true);
            passenger.Place(new Vector3(.68f, 0, 7.7f), -165, 5, 0);
            passenger.Left(new Vector3(-.13f, 1.16f, -.23f));
            passenger.Right(new Vector3(.18f, .92f, -.14f));
            mother = new Figure(k, room, "Ada Finch", Teal, false, canSit: true);
            alf = new Figure(k, room, "Alf Finch", Rust, false, canSit: true);
            neighbour = new Figure(k, room, "Neighbour", WifeCoat, false);
            bell = new Figure(k, room, "Ivy Bell", IvyCoat, false, canSit: true);
            reed = new Figure(k, room, "George Reed", GeorgeCoat, false, canSit: true);
            passengerWitness = new Figure(k, room, "Passenger", 0x484939, false);
            stewardWitness = new Figure(k, room, "Steward", Wool, false);
            speakers = new[] { alf, mother, neighbour, bell, reed, passengerWitness, stewardWitness };
            bench = k.Group(room, "Bench by the blankets", Vector3.zero);
            k.Box(bench, 0x75452f, new Vector3(0, .41f, 0), new Vector3(2.58f, .09f, .52f), true);
            foreach (float x in new[] { -1.09f, 1.09f })
                k.Box(bench, Wool, new Vector3(x, .19f, 0), new Vector3(.09f, .38f, .44f));
            for (int i = 0; i < 3; i++)
                k.Box(bench, i == 1 ? 0x636c6b : 0xc4a885, new Vector3(1.05f, .51f + i * .10f, 0),
                    new Vector3(.23f, .10f, .43f));
            sleeves = k.Group(room, "Ellis offers his hands", Vector3.zero);
            ellisLeft = new Arm(k, sleeves, Wool, Linen);
            ellisRight = new Arm(k, sleeves, Wool, Linen, side: 1);
            Deck(0, false, 0);
            Room(true, true, 0);
        }

        static float Ease(float t, float from, float to) =>
            Mathf.SmoothStep(0, 1, Mathf.InverseLerp(from, to, t));

        static float Blink(float t, float centre) => 1 - Ease(Mathf.Abs(t - centre), 0, .005f);

        public void Witness(Vector3 position, bool returning)
        {
            bool telling = position.z <= .01f;
            bool beckon = !returning && !telling;
            float stride = returning && !telling ? Mathf.Sin(position.z * Mathf.PI * 1.6f) : 0;
            husband.Place(position, telling ? -90 : 0, telling ? 6 : 0, stride);
            husband.Left(beckon ? new Vector3(-.49f, 1.77f, -.16f) :
                new Vector3(-.21f, .94f, -.15f - .15f * stride));
            husband.Right(telling ? new Vector3(.14f, 1.22f, -.23f) :
                new Vector3(.20f, .96f, -.15f + .15f * stride));
        }

        internal void StandDown() => husband.Left(new Vector3(-.18f,.98f,-.16f));

        // The two boarding parties share a lamp. Step towards the rail to give
        // the officer room, preserving the steward's current pose for the return.
        internal void ClearGripView(bool clear) =>
            steward.Root.localPosition = clear ? new Vector3(2.13f, 0, 10.46f) : Receiver;

        public void AfterParty(bool hideAda, bool closed)
        {
            ada.Root.gameObject.SetActive(!hideAda);
            passenger.Root.gameObject.SetActive(!closed);
            // Watching and skipping both release the hand, even on an early arrival.
            if (!closed)
            {
                Receive(0);
                return;
            }
            steward.Place(Receiver, -98, 13, 0);
            steward.Left(new Vector3(-.18f, .96f, -.13f));
            steward.Right(new Vector3(.17f, .96f, -.13f));
        }

        public void Deck(float progress, bool received, float handoff)
        {
            float start = Ease(progress, 0, .085f);
            float turn = Ease(progress, .87f, 1);
            float stride = Mathf.Sin(progress * Mathf.PI * 16) * start * (1 - turn);
            float away = !received && handoff >= 0 ? Ease(handoff, .08f, .85f) : 0;
            float yaw = -171 * start + 100 * turn - 97 * away;
            ada.Place(new Vector3(0, 0, 10 * progress), yaw, 8, stride);
            // In profile the arm nearest the camera is Ada's left on screen.
            float take = received && handoff >= 0 ? Ease(handoff, 0, .56f) : 0;
            Receive(take);
            ada.Look(8 * turn, 8 + 14 * turn - 17 * take + 8 * away);
            ada.Expression(.6f * take);
            Vector3 palm = new Vector3(.04f, 1.16f, -.32f);
            Vector3 resting = new Vector3(-.17f, .94f, -.18f - stride * .20f);
            Vector3 reach = ada.Local(Offered + Vector3.up * (.055f * take));
            ada.Left(Vector3.Lerp(Vector3.Lerp(-Vector3.right * .09f + palm, resting, start), reach, turn * (1 - away)));
            ada.Right(Vector3.Lerp(palm, new Vector3(.18f, .94f, -.17f + stride * .20f), start));
        }

        void Receive(float take)
        {
            steward.Place(Receiver, 55, 14, 0);
            Vector3 grip = Offered + new Vector3(.012f, -.054f + .055f * take, -.026f);
            // A closed party must never show a grip, even on the first frame.
            steward.Left(Vector3.Lerp(new Vector3(.01f, .99f, -.16f), steward.Local(grip), take), 145 * take);
            steward.Right(new Vector3(.17f, 1.01f, -.25f));
        }

        public string Speaker(Transform eye)
        {
            // The hands are close together. Aim at the person, not the shared gesture.
            float best = .90f;
            string name = null;
            foreach (Figure person in speakers)
            {
                if (!person.Root.gameObject.activeInHierarchy) continue;
                Vector3 direction = person.Root.TransformPoint(0, 1.39f, 0) - eye.position;
                if (direction.sqrMagnitude > 9) continue;
                float score = Vector3.Dot(eye.forward, direction.normalized);
                if (score <= best) continue;
                best = score;
                name = person.Root.name;
            }
            return name;
        }

        public void Room(bool opening, bool ada, float t, bool ivy = false, bool george = false)
        {
            bool together = opening || ada;
            bool sharingBench = !opening && !ada && ivy && george;
            mother.Root.gameObject.SetActive(together);
            neighbour.Root.gameObject.SetActive(!opening);
            bell.Root.gameObject.SetActive(!opening && ivy);
            reed.Root.gameObject.SetActive(!opening && george);
            passengerWitness.Root.gameObject.SetActive(!opening && !ivy);
            stewardWitness.Root.gameObject.SetActive(!opening && !george);
            bench.gameObject.SetActive(!opening);
            bench.localPosition = new Vector3(-.11f, 0, ada || sharingBench ? .10f : .40f);
            sleeves.gameObject.SetActive(!together && t < 1);
            alf.Seated(!opening && (ada || sharingBench));
            mother.Seated(!opening && ada);
            bell.Seated(!opening && (sharingBench || ada));
            reed.Seated(sharingBench);
            if (!opening) Company(ada, ivy, george, t);

            float offer = Ease(t, .04f, opening ? .305f : .43f);
            float glance = opening ? Ease(t, .31f, .36f) - Ease(t, .47f, .53f) : 0;
            float reply = opening ? Ease(t, .73f, .78f) : Ease(t, .45f, .52f);
            Vector3 boySeat = ada && !opening ? new Vector3(-.12f, .09f, -.22f) :
                new Vector3(-.32f, sharingBench ? -.11f : 0, sharingBench ? .03f : 0);
            alf.Place(opening ? new Vector3(-.32f, 0, 0) : boySeat, together ? -43 : -10, 13 * offer, 0);
            // Follow Bell's demonstration before changing grip, then look up for
            // the reply. With an empty seat the return gaze goes straight to Ellis.
            alf.Look(82 * glance - (together ? 19 : 0) * reply, 15 * offer - 34 * glance - 28 * reply);
            alf.Expression(together ? .7f * reply : 0, Blink(t, .318f) + Blink(t, .737f));
            if (together)
            {
                if (opening) mother.Place(new Vector3(.35f, 0, 0), 43, 24, 0);
                else mother.Place(new Vector3(.18f, -.25f, .05f), 15, 24, 0);
                bool button = !opening && george && !ivy;
                float fasten = button ? Ease(t, .79f, .91f) : 0;
                mother.Look(14 * reply - 55 * fasten, 24 - 12 * reply + 12 * fasten);
                mother.Expression(.85f * reply, Blink(t, .598f));
                // Separate the palms briefly before swapping the outer pair.
                float reverse = opening ? Ease(t, .52f, .73f) : 1;
                float apart = Mathf.Sin(reverse * Mathf.PI);
                Vector3 point = opening ? new Vector3(.01f, 1.112f + .036f * offer, -.29f)
                    : new Vector3(.07f, 1.01f + .036f * offer, -.485f);
                Vector3 boy = point + new Vector3(-.072f * apart, 0, -.024f);
                Vector3 mum = point + new Vector3(.072f * apart, 0, .024f);
                // With one of Ada's hands at George's cuff, close the remaining
                // three-hand stack. Bind her buttoning hand to the moving sleeve.
                Vector3 outer = Vector3.up * (.034f + .058f * reverse - .033f * fasten);
                Vector3 inner = Vector3.up * (.094f - .058f * reverse) * (1 - fasten);
                alf.Left(Vector3.Lerp(new Vector3(-.14f, .78f, -.16f), alf.Local(boy - outer), offer), reverse * 163);
                alf.Right(Vector3.Lerp(new Vector3(.14f, .78f, -.16f), alf.Local(boy + outer), offer), (reverse - 1) * 163);
                mother.Left(Vector3.Lerp(new Vector3(-.15f, .98f, -.22f), mother.Local(mum + inner), offer), 165 * reverse);
                Vector3 right = mum - inner;
                if (button)
                    right = Vector3.Lerp(right, reed.LeftCuff + Vector3.up * .064f, fasten);
                mother.Right(Vector3.Lerp(new Vector3(.15f, .98f, -.22f), mother.Local(right), offer), 165 * (1 - reverse));
            }
            else
            {
                // Leave the invitation readable when the greeting is skipped.
                Vector3 point = new Vector3(-.23f, sharingBench ? 1.025f : 1.06f, -.46f);
                Vector3 gap = Vector3.right * .084f;
                alf.Left(Vector3.Lerp(new Vector3(-.08f, .89f, -.22f), alf.Local(point - gap), offer));
                alf.Right(Vector3.Lerp(new Vector3(.08f, .89f, -.22f), alf.Local(point + gap), offer));
                float withdraw = Ease(t, .90f, 1);
                Vector3 receive = point + new Vector3(0, -.05f - .81f * (1 - offer + withdraw), -.044f - .28f * withdraw);
                ellisLeft.Pose(new Vector3(-.31f, .83f, -1.54f), new Vector3(-.36f, .76f, -.99f), receive - gap, 1, 160);
                ellisRight.Pose(new Vector3(.31f, .83f, -1.54f), new Vector3(.07f, .76f, -.99f), receive + gap, 1, -160);
            }
        }

        void Company(bool ada, bool ivy, bool george, float t)
        {
            // Leave space for Ivy on Alf’s left when she joins him.
            Vector3 beside = ivy ? new Vector3(1.43f, 0, .40f) : new Vector3(-1.08f, 0, ada ? -.38f : -.05f);
            neighbour.Place(beside, ivy ? 56 : -54, 21, 0);
            neighbour.Look(0, 21 - 18 * Ease(t, .72f, .85f));
            neighbour.Left(new Vector3(.02f, 1, -.28f));
            neighbour.Right(new Vector3(.06f, .94f, -.25f));

            // Without an eyewitness the empty space along the bench says too little.
            if (!ivy) Waiting(passengerWitness, new Vector3(-2.45f, 0, .99f), -36);
            else
            {
                bool sit = ada || george;
                bell.Place(sit ? new Vector3(-.98f, -.25f, .06f) : new Vector3(-1.02f, 0, -.05f),
                    sit ? -37 : -55, 15, 0);
                float turn = Ease(t, .55f, .76f);
                bell.Look(-9 * turn, 15 - 9 * turn);
                bell.Expression(.9f * turn, Blink(t, .54f));
                bell.Left(new Vector3(-.11f, 1.08f + .20f * turn, -.35f), 156 * (1 - turn));
                bell.Right(new Vector3(.08f, 1.28f - .20f * turn, -.35f), -156 * turn);
            }

            if (!george) Waiting(stewardWitness, new Vector3(1.85f, 0, 1.87f), 33);
            else if (ada && !ivy)
            {
                reed.Place(new Vector3(.79f, 0, -.22f), 43, 34, 0);
                float lift = Ease(t, .68f, .81f);
                reed.Left(reed.Local(new Vector3(.51f, .96f + .12f * lift, -.48f)), 65 * lift);
                reed.Right(new Vector3(.17f, .92f, -.14f));
            }
            else if (ada)
            {
                reed.Place(new Vector3(.94f, 0, -.24f), 42, 25, 0);
                float next = Ease(t, .75f, .92f);
                reed.Expression(next, Blink(t, .741f));
                reed.Left(new Vector3(-.14f, .98f + .32f * next, -.19f - .31f * next), 165 * next);
                reed.Right(new Vector3(.14f, .98f + .32f * next, -.19f - .31f * next), -165 * next);
            }
            else
            {
                if (ivy) reed.Place(new Vector3(.46f, -.28f, .06f), 35, 14, 0);
                else reed.Place(new Vector3(1.68f, 0, 1.74f), 27, 33, 0);
                float count = Ease(t, .56f, .76f);
                float tug = Mathf.Sin(2 * Mathf.PI * Ease(t, .77f, .96f));
                reed.Left(new Vector3(.03f, 1.18f, -.39f), 142 * count);
                var button = reed.LeftCuff + new Vector3(.035f, .065f + .01f * tug, 0);
                reed.Right(reed.Local(button));
            }
        }

        static void Waiting(Figure person, Vector3 position, float yaw)
        {
            person.Place(position, yaw, 9, 0);
            person.Left(new Vector3(-.21f, .91f, -.15f));
            person.Right(new Vector3(.17f, 1.05f, -.23f));
        }

        internal sealed class Arm
        {
            readonly Transform upper, lower, trim;
            public Transform Hand { get; }
            public Vector3 Wrist => trim.localPosition;

            // side is anatomical, -1 for Ellis's left arm, +1 for his right.
            public Arm(TitanicKit k, Transform parent, int cloth, int cuff, int skin = Skin, int side = -1)
            {
                upper = k.Ball(parent, cloth, Vector3.zero, Vector3.one);
                lower = k.Ball(parent, cloth, Vector3.zero, Vector3.one);
                trim = k.Ball(parent, cuff, Vector3.zero, Vector3.one);
                Hand = k.Group(parent, "Hand", Vector3.zero);
                TitanicWardrobe.Hand(k, Hand, side, skin);
            }

            static void Span(Transform part, Vector3 a, Vector3 b, float width)
            {
                part.localPosition = (a + b) * .5f;
                part.localRotation = Quaternion.FromToRotation(Vector3.up, b - a);
                part.localScale = new Vector3(width, Vector3.Distance(a, b) + width * .66f, width);
            }

            public void Pose(Vector3 shoulder, Vector3 elbow, Vector3 palm, float size, float roll = 0)
            {
                Vector3 axis = (palm - elbow).normalized;
                Vector3 wrist = palm - axis * (.071f * size);
                Span(upper, shoulder, elbow, .133f * size);
                Span(lower, elbow, wrist, .117f * size);
                Span(trim, wrist - .019f * size * axis, wrist, .103f * size);
                Hand.localPosition = palm - axis * (.013f * size);
                Hand.localScale = Vector3.one * size;
                Vector3 up = Mathf.Abs(axis.y) > .995f ? Vector3.forward : Vector3.up;
                Hand.localRotation = Quaternion.LookRotation(axis, up) * Quaternion.AngleAxis(roll, Vector3.forward);
            }
        }

        internal sealed class Figure
        {
            public readonly Transform Root;
            readonly Transform head, leftBoot, rightBoot, skirt, seated;
            readonly Arm left, right;
            readonly TitanicWardrobe.Face face;
            readonly float scale;

            public Figure(TitanicKit k, Transform parent, string name, int cloth, bool belt, bool canSit = false)
            {
                bool boy = cloth == Rust, lady = cloth == Teal || cloth == WifeCoat || cloth == IvyCoat;
                scale = boy ? .807f : lady ? 1 : 1.055f;
                Root = k.Group(parent, name, Vector3.zero);
                Root.localScale = Vector3.one * scale;
                leftBoot = k.Group(Root, "Left foot", new Vector3(-.098f, 0, 0));
                rightBoot = k.Group(Root, "Right foot", new Vector3(.098f, 0, 0));
                foreach (var boot in new[] { leftBoot, rightBoot })
                {
                    k.Ball(boot, Ink, new Vector3(0, .069f, -.056f), new Vector3(.153f, .137f, .28f));
                    k.Box(boot, Ink, new Vector3(0, .022f, -.051f), new Vector3(.124f, .041f, .232f));
                    k.Box(boot, Wool, new Vector3(0, .47f, 0), new Vector3(.15f, .77f, .169f));
                }
                if (lady)
                {
                    int shade = cloth == WifeCoat ? 0x392639 : cloth == IvyCoat ? 0x432f56 : 0x1b4041;
                    skirt = k.Group(Root, "Skirt", Vector3.zero);
                    k.Ball(skirt, shade, new Vector3(0, .56f, 0), new Vector3(.53f, .99f, .44f));
                    k.Box(skirt, shade, new Vector3(0, .45f, 0), new Vector3(.446f, .57f, .32f));
                    k.Box(skirt, cloth, new Vector3(0, .19f, 0), new Vector3(.452f, .023f, .329f));
                }
                if (canSit)
                {
                    seated = k.Group(Root, "Seated", Vector3.zero);
                    foreach (int side in new[] { -1, 1 })
                    {
                        float x = side * .10f;
                        int fabric = lady ? cloth : Wool;
                        k.Box(seated, fabric, new Vector3(x, .79f, -.16f), new Vector3(.20f, .185f, .51f));
                        k.Box(seated, fabric, new Vector3(x, .564f, -.34f), new Vector3(.20f, .46f, .18f));
                        k.Box(seated, Ink, new Vector3(x, .31f, -.40f), new Vector3(.13f, .115f, .26f));
                    }
                    seated.gameObject.SetActive(false);
                }
                TitanicWardrobe.Jacket(k, Root, cloth, belt);
                head = k.Group(Root, "Gaze", new Vector3(0, 1.554f, 0));
                face = new TitanicWardrobe.Face(k, head, cloth);
                int palm = !belt && cloth == GeorgeCoat ? TitanicWardrobe.Sore : Skin;
                // The figures face -Z. Their original rig labels refer to screen sides.
                left = new Arm(k, Root, cloth, Linen, palm, 1);
                left.Hand.name = "Left hand";
                right = new Arm(k, Root, cloth, Linen, palm, -1);
                right.Hand.name = "Right hand";
            }

            public void Seated(bool sit)
            {
                seated.gameObject.SetActive(sit);
                leftBoot.gameObject.SetActive(!sit);
                rightBoot.gameObject.SetActive(!sit);
                if (skirt != null) skirt.gameObject.SetActive(!sit);
            }

            public void Place(Vector3 at, float yaw, float gaze, float step)
            {
                Root.localPosition = at;
                Root.localRotation = Quaternion.Euler(0, yaw, 0);
                Look(0, gaze);
                Expression(0);
                leftBoot.localRotation = Quaternion.Euler(step * 4, 0, 0);
                rightBoot.localRotation = Quaternion.Euler(-step * 4, 0, 0);
                leftBoot.localPosition = new Vector3(-.098f, .04f * Mathf.Max(0, step), step * .11f);
                rightBoot.localPosition = new Vector3(.098f, .04f * Mathf.Max(0, -step), -step * .11f);
            }

            public Vector3 Local(Vector3 point) =>
                Quaternion.Inverse(Root.localRotation) * (point - Root.localPosition) / scale;

            public void Look(float yaw, float pitch) => head.localRotation = Quaternion.Euler(-pitch, yaw, 0);
            public void Expression(float smile, float blink = 0) => face.Pose(smile, blink);
            public void Left(Vector3 point, float roll = 0) => Bend(left, -1, point, roll);
            public void Right(Vector3 point, float roll = 0) => Bend(right, 1, point, roll);
            public Vector3 LeftCuff => Root.localPosition + Root.localRotation * (scale * left.Wrist);

            static void Bend(Arm arm, int side, Vector3 point, float roll)
            {
                Vector3 shoulder = new Vector3(.202f * side, 1.336f, 0);
                Vector3 axis = (point - shoulder).normalized;
                Vector3 direction = Vector3.ProjectOnPlane(new Vector3(.35f * side, -1, .13f), axis).normalized;
                float half = Vector3.Distance(shoulder, point) * .5f;
                float bend = Mathf.Sqrt(Mathf.Max(0, .30f * .30f - half * half));
                arm.Pose(shoulder, (point + shoulder) / 2 + direction * bend, point, 1, roll);
            }
        }
    }
}
