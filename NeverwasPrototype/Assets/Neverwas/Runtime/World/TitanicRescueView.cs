using Neverwas.Simulation;
using UnityEngine;
using Figure = Neverwas.TitanicCast.Figure;

namespace Neverwas
{
    // A jump, retry or interruption samples the same people from the attempt clock.
    internal sealed class TitanicRescueView
    {
        internal static readonly Vector3 Linen = V(-6.95f, 0, -.48f);
        internal static readonly Vector3 Seat = V(-2.4f, 0, -3.5f);
        internal static readonly Vector3 Queue = V(2.5f, 0, -3.5f);
        internal static readonly Vector3 Officer = V(-.23f, 0, 10.63f);
        internal static Vector3 Door(int index) => V(index == 0 ? -8.6f : -10.13f, 0, -.35f);
        static readonly Vector3 Rail = V(-2.95f, 0, -2.25f);
        static readonly Vector3 Lamp = V(-.14f, 0, 9.78f);
        static readonly Vector3 ViaEntrance = V(1.62f, 0, 0);
        static readonly Vector3 Rest = V(.17f, .99f, -.21f);
        const int Canvas = 0xe6d6b4, Helper = 0x39736c, Wood = 0xcb8b4b;

        readonly Transform first, second, oar, boatDeck;
        readonly Figure ivy, george, helper, officer, relief, line;
        readonly Transform passage;

        internal Vector3 Bell { get; private set; }
        internal Vector3 Reed => george.Root.localPosition;
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        internal TitanicRescueView(TitanicKit kit, Transform stair, Transform deck)
        {
            passage = kit.Group(stair, "Calls", Vector3.zero);
            boatDeck = kit.Group(deck, "Seat and rail", Vector3.zero);
            boatDeck.gameObject.SetActive(false);
            first = Threshold(kit, 0);
            second = Threshold(kit, 1);

            ivy = new Figure(kit, passage, "Ivy Bell", TitanicCast.IvyCoat, true, canSit: true);
            george = new Figure(kit, passage, "George Reed", TitanicCast.GeorgeCoat, true);
            helper = new Figure(kit, passage, "Helper", Helper, true);
            officer = new Figure(kit, boatDeck, "Officer", 0x162836, false);
            kit.Box(officer.Root, 0xe8b555, V(0, 1.424f, 0), V(.31f, .065f, .19f));
            relief = new Figure(kit, boatDeck, "Spare steward", 0x203043, true);
            line = new Figure(kit, boatDeck, "Waiting passenger", 0x945036, true);
            line.Place(V(1.28f, 0, -4.16f), -124, 4, 0);
            line.Left(V(-.12f, 1.15f, -.21f));
            line.Right(Rest);
            // A waiting or sampled figure can appear where Ellis is standing.
            foreach (var person in new[] { ivy, george, helper, relief })
                person.Root.GetComponentInChildren<BoxCollider>(true).enabled = false;

            oar = kit.Group(george.Root, "Oar", V(.25f, 1.10f, -.32f));
            oar.localRotation = Quaternion.Euler(0, 0, -18);
            kit.Box(oar, Wood, V(0, .04f, 0), V(.051f, 2.11f, .051f));
            kit.Box(oar, Wood, V(0, .87f, 0), V(.18f, .55f, .049f));
            kit.Box(oar, Canvas, V(0, .88f, 0), V(.185f, .06f, .053f));
            oar.gameObject.SetActive(false);
        }

        Transform Threshold(TitanicKit kit, int index)
        {
            var reply = kit.Group(passage, "Answered cabin", Door(index));
            kit.Box(reply, 0x201c20, V(0, 1.03f, .09f), V(.91f, 2.06f, .04f));
            if (index == 0)
            {
                var passenger = new Figure(kit, reply, "Fastening belt", 0x784438, true);
                passenger.Root.GetComponentInChildren<BoxCollider>(true).enabled = false;
                passenger.Place(V(0, 0, -.08f), -8, 26, 0);
                passenger.Left(V(-.04f, 1.16f, -.22f));
                passenger.Right(V(.055f, 1.16f, -.225f));
            }
            else
            {
                kit.Beam(reply, 0x67394d, V(.2f, 1.34f, .08f), V(.095f, 1.22f, -.26f), .14f);
                for (int i = -1; i <= 1; i++)
                    kit.Box(reply, Canvas, V(.136f * i, 1.09f, -.25f), V(.13f, .32f, .19f));
                kit.Box(reply, 0x946b49, V(0, 1.04f, -.25f), V(.42f, .04f, .197f));
                kit.Ball(reply, 0xd69972, V(.075f, 1.23f, -.335f), V(.12f, .14f, .13f));
            }
            return reply;
        }

        internal void Refresh(TitanicAttempt n, Vector3 player, bool waiting = false)
        {
            var parent = n.OnDeck ? boatDeck : passage;
            if (ivy.Root.parent != parent)
            {
                ivy.Root.SetParent(parent, false);
                george.Root.SetParent(parent, false);
                helper.Root.SetParent(parent, false);
                boatDeck.gameObject.SetActive(n.OnDeck);
            }
            oar.gameObject.SetActive(n.GeorgeBoarded);
            if (!n.OnDeck)
            {
                Downstairs(n);
                return;
            }

            ivy.Root.gameObject.SetActive(n.IvyHere);
            if (n.IvyHere) CrossIvy(n.IvyProgress);
            else Bell = n.Assisted ? Lamp : Seat;
            bool call = n.Seconds >= TitanicAttempt.CrewCall && n.Seconds < TitanicAttempt.GeorgeDeadline;
            helper.Root.gameObject.SetActive(true);
            helper.Place(V(-2.88f, 0, -1.72f), -45, 4, 0);
            helper.Left(V(-.17f, .99f, -.22f));
            helper.Right(call ? V(.65f, 1.65f, .17f) : V(-.07f, 1.12f, -.54f));
            officer.Place(Officer, -17, 3, 0);
            officer.Left(V(-.2f, 1, -.2f));
            officer.Right(call ? V(.41f, 1.84f, -.21f) : Rest);
            OnWatch(n, waiting ? ViaEntrance - Vector3.forward * .9f : player);
        }

        void Downstairs(TitanicAttempt n)
        {
            int now = n.Seconds;
            first.gameObject.SetActive(n.Answered(0));
            second.gameObject.SetActive(n.Answered(1));
            ivy.Seated(false);
            bool escort = n.IvyEscort == Escort.George;
            bool party = now >= 210 && now < 250 && !escort;
            helper.Root.gameObject.SetActive(party);
            float leave = Mathf.InverseLerp(240, 250, now);
            if (party)
            {
                helper.Place(V(-3.73f - 2 * leave, 0, -2.22f), leave > 0 ? 89 : -118, 4, 0);
                helper.Left(V(-.3f, 1.73f, -.25f));
                helper.Right(Rest);
            }
            if (escort)
            {
                WalkTogether(now - n.GeorgeDispatch - 10);
                return;
            }

            ivy.Root.gameObject.SetActive(now < 250);
            float moving = Mathf.InverseLerp(30, 40, now);
            Bell = Vector3.Lerp(V(-4.75f, 0, -2.25f), Rail, moving) - Vector3.right * (2 * leave);
            ivy.Place(Bell, now >= 210 ? 114 : moving < 1 ? (moving > 0 ? -90 : 128) : -157,
                8, Mathf.Sin(moving * Mathf.PI * 4));
            ivy.Left(V(-.29f, 1.18f, -.43f));
            ivy.Right(Rest);

            bool both = n.Answered(0) && n.Answered(1);
            george.Root.gameObject.SetActive(now < 240 || !both);
            if (n.GeorgeDispatch >= 0)
            {
                float walk = (now - n.GeorgeDispatch) / 10f;
                george.Place(Vector3.Lerp(Linen, Rail + Vector3.left * .61f, walk), -64,
                    4, Mathf.Sin(walk * Mathf.PI * 7));
            }
            else if (now >= 240 && !both)
            {
                int index = n.GeorgeDoor >= 0 ? n.GeorgeDoor :
                    (n.Answered(0) || n.EllisDoor == 0 ? 1 : 0);
                Vector3 at = Door(index) + V(.34f, 0, -.68f);
                george.Place(Vector3.Lerp(Linen, at, leave), leave < 1 ? 74 : 153, 8, 0);
            }
            else george.Place(Linen, now < 30 || both ? -54 : n.Answered(0) ? 79 : 62, 3, 0);
            george.Left(V(-.19f, .99f, -.24f));
            george.Right(n.GeorgeDoor >= 0 ? V(.17f, 1.47f, -.53f) :
                now >= 40 && !both ? V(.45f, 1.27f, .42f) : Rest);
        }

        // In the passage she demonstrates the hold, then lets go. Refresh samples
        // her actual position after the paid exchange, including a departing party.
        internal void BellMoment(float t)
        {
            float take = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.08f, .34f, t));
            float turn = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.34f, .64f, t));
            float release = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.84f, 1, t));
            float glance = Mathf.Sin(Mathf.PI * Mathf.InverseLerp(.05f, .83f, t));
            ivy.Place(Bell, -180, 3 + 30 * glance, 0);
            ivy.Expression(.45f * turn);
            Vector3 hand = V(-.14f, 1.235f, -.412f);
            Vector3 sleeve = V(-.172f, 1.207f, -.523f);
            Vector3 rest = V(-.23f, 1.08f, -.22f);
            ivy.Left(Vector3.Lerp(rest, Vector3.Lerp(hand, sleeve, turn), take - release), -24 * turn);
            ivy.Right(V(.17f, 1.03f + .10f * glance, -.22f));
        }

        void WalkTogether(int seconds)
        {
            // She takes the offered arm, then sets the pace onto the first flight.
            bool visible = seconds < 16;
            ivy.Root.gameObject.SetActive(visible);
            george.Root.gameObject.SetActive(visible);
            float approach = Mathf.InverseLerp(2, 9, seconds);
            float climb = Mathf.InverseLerp(9, 16, seconds);
            Bell = Vector3.Lerp(Rail, V(-1.36f, 0, 0), approach) + climb * V(0, TitanicStair.Turn.y, 2.4f);
            float stride = Mathf.Sin((approach + climb) * 4 * Mathf.PI);
            george.Place(Bell + Vector3.left * .61f, 180, 10, stride);
            ivy.Place(Bell, 180, 12, stride);
            george.Left(V(-.29f, 1.15f, -.39f));
            george.Right(Rest);
            ivy.Left(V(-.15f, 1.15f, -.26f));
            // Her inside palm rests on the steward's forearm, not the elbow.
            ivy.Right(ivy.Local(george.LeftCuff + V(.018f, .076f, 0)), 18);
        }

        internal void CrossIvy(float seconds)
        {
            // S–X and X–L each include a pause. Use the same route at whole-second
            // progress when Ellis steps away, so the next offer is made beside her.
            bool sitting = seconds <= 0;
            ivy.Seated(sitting);
            float firstLeg = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1, 29, seconds));
            float secondLeg = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(31, 60, seconds));
            float z = Mathf.Lerp(Seat.z, 0, firstLeg) + Lamp.z * secondLeg;
            float turn = Mathf.InverseLerp(6.5f, Lamp.z, z);
            Bell = V(Mathf.Lerp(Seat.x, Lamp.x, turn), 0, z);
            float stride = Mathf.Sin((firstLeg * 6 + secondLeg * 16) * Mathf.PI);
            ivy.Place(sitting ? Seat + V(-.48f, -.24f, 0) : Bell,
                sitting ? -90 : -180 + 35 * turn, 9, stride);
            ivy.Left(V(-.45f, 1.14f, -.35f));
            ivy.Right(V(.18f, 1.04f, -.22f + stride * .11f));
        }

        internal void ReceiveIvy(bool saved, float t)
        {
            // An immediate skip may go straight from the bench to the lamp.
            Bell = Lamp;
            ivy.Root.gameObject.SetActive(true);
            ivy.Seated(false);
            float take = saved ? Mathf.SmoothStep(0, 1, Mathf.Clamp01(t * 1.7f)) : 0;
            float away = saved ? 0 : Mathf.SmoothStep(0, 1, t);
            ivy.Place(Lamp, -157 + 111 * away, 10 + 14 * away, 0);
            ivy.Look(9 * take, 16 + 8 * away - 15 * take);
            ivy.Expression(.5f * take);
            officer.Place(Officer, -17 + 88 * away, 18 - 8 * take, 0);
            var grip = V(.13f, 1.17f + .084f * take, 10.17f);
            ivy.Left(Vector3.Lerp(ivy.Local(grip), V(-.18f, 1, -.21f), away));
            ivy.Right(Rest);
            officer.Left(V(-.18f, 1, -.24f));
            officer.Right(Vector3.Lerp(Rest, officer.Local(grip + V(.021f, -.051f, .018f)), take), 152 * take);
        }

        void OnWatch(TitanicAttempt n, Vector3 player)
        {
            bool handedOver = n.GeorgeDeparture >= 0;
            bool spare = n.Order == Relief.Steward;
            line.Root.gameObject.SetActive(n.Seconds < TitanicAttempt.GeorgeDeadline);
            relief.Root.gameObject.SetActive(spare);
            if (spare)
            {
                if (handedOver) Direct(relief);
                else
                {
                    float z = Mathf.Clamp(player.z + .9f, -2.85f, 9.92f);
                    relief.Place(V(ViaEntrance.x, 0, z), -18, 4, Mathf.Sin(z * 4));
                    relief.Left(V(-.19f, 1, -.18f));
                    relief.Right(Rest);
                }
            }
            george.Root.gameObject.SetActive(true);
            if (!handedOver)
            {
                Direct(george);
                return;
            }

            int walk = n.Seconds - n.GeorgeDeparture;
            Vector3 at = walk < 10 ? Vector3.Lerp(Queue + V(-.72f, 0, .28f), ViaEntrance, walk / 10f)
                : Vector3.Lerp(ViaEntrance, V(1.36f, 0, 9.15f), (walk - 10) / 10f);
            bool arrived = walk >= 20;
            george.Place(at, arrived ? 28 : 168, 6, arrived ? 0 : Mathf.Sin(walk * 2));
            george.Left(V(-.21f, 1.05f, -.25f));
            george.Right(n.GeorgeBoarded ? oar.localPosition : Rest);
        }

        static void Direct(Figure steward)
        {
            steward.Place(Queue, 115, 4, 0);
            steward.Left(V(-.17f, 1.07f, -.19f));
            steward.Right(V(-.09f, 1.39f, -.49f));
        }
    }
}
