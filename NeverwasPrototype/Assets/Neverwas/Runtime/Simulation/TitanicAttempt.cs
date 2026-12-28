using System;

namespace Neverwas.Simulation
{
    public enum Relief { None, Ellis, Steward }
    public enum Escort { None, Ellis, George }

    /// <summary>One night from 00:20. Seconds shows the offset in the current playable interval.</summary>
    public sealed class TitanicAttempt
    {
        public const int EscortDeadline = 240;
        public const int DoorDuration = 60;
        public const int MeetingDeadline = 360;
        public const int ClimbDuration = 20;
        public const int StairEnd = 480;
        public const int GuideDuration = 30;
        public const int AdaDeadline = 110;
        public const int IvyLateArrival = 135;
        public const int IvyDuration = 60;
        public const int IvyDeadline = 210;
        public const int CrewCall = 180;
        public const int GeorgeDeadline = 300;
        public const int DeckEnd = 360;

        const int DeckStart = 60 * 60; // 01:20, an hour after the stair begins.
        const int GeorgeWalk = 10;
        const int UnassistedDeparture = 370;
        const int RailWalk = 20;
        const int WitnessWalk = 10;
        readonly bool[] answers = new bool[2];
        int georgeDue;
        int elapsed;
        int invitedAt = -1;

        public bool OnDeck => elapsed >= DeckStart;
        public int Seconds => OnDeck ? elapsed - DeckStart : elapsed;
        public bool SignalOffered { get; private set; }
        public bool WaitPromised { get; private set; }
        public int ClimbStart { get; private set; } = -1;
        public bool MeetingSecured { get; private set; }
        public bool Reunited => MeetingSecured && elapsed >= ClimbStart + ClimbDuration;
        public bool AdaAtFoot => !OnDeck && ClimbStart < 0;
        public bool AlfAtLanding => !OnDeck && !Reunited && (MeetingSecured || Seconds < MeetingDeadline);

        public bool IvyWaiting => !OnDeck && Seconds < EscortDeadline && IvyEscort == Escort.None;
        public Escort IvyEscort { get; private set; }
        public bool EscortRequested { get; private set; }
        public int GeorgeDispatch { get; private set; } = -1;
        public int GeorgeDoor { get; private set; } = -1;
        public int EllisDoor { get; private set; } = -1;
        public int CallProgress { get; private set; }
        public bool Answered(int door) => answers[door];

        public bool WitnessInvited => invitedAt >= 0;
        public bool WitnessHere { get; private set; }
        public int GuideProgress { get; private set; }
        public bool Guided => GuideProgress == GuideDuration;
        public bool AdaBoarded { get; private set; }
        public bool CanGuide => OnDeck && !Resolved && !Guided && (Reunited || WitnessHere)
            && (GuideProgress > 0 || Seconds <= AdaDeadline);

        public int IvyArrival => IvyEscort == Escort.None ? IvyLateArrival : 0;
        public int IvyProgress { get; private set; }
        public bool Assisted => IvyProgress == IvyDuration;
        public bool IvyHere => OnDeck && Seconds >= IvyArrival && !Assisted;
        public bool CanAssist => IvyHere && !Resolved;
        public bool IvyBoarded { get; private set; }

        public Relief Order { get; private set; }
        public int OrderAt { get; private set; } = -1;
        public bool ReliefHere { get; private set; }
        public Relief GeorgeRelief { get; private set; }
        public int GeorgeDeparture { get; private set; } = -1;
        public bool GeorgeBoarded => GeorgeDeparture >= 0 && GeorgeDeparture + RailWalk <= GeorgeDeadline
            && Seconds >= GeorgeDeparture + RailWalk;

        public bool Resolved => OnDeck && Seconds == DeckEnd;
        public bool CanAccept => Resolved && (AdaBoarded || IvyBoarded || GeorgeBoarded);

        public void Advance(int seconds) => Advance(seconds, false);

        void Advance(int seconds, bool calling)
        {
            if (seconds < 0) throw new ArgumentOutOfRangeException(nameof(seconds));
            if (OnDeck)
            {
                elapsed += Math.Min(seconds, DeckEnd - Seconds);
                return;
            }

            if (!calling && seconds > 0) InterruptCall();
            // At most 480 ticks. A jump crosses the same replies, arrivals and deadlines as a walk.
            int end = elapsed + Math.Min(seconds, StairEnd - elapsed);
            while (elapsed < end)
            {
                elapsed++;
                if (EllisDoor >= 0 && ++CallProgress == DoorDuration)
                {
                    answers[EllisDoor] = true;
                    EllisDoor = -1;
                    CallProgress = 0;
                    DispatchGeorge();
                }
                if (GeorgeDoor >= 0 && elapsed == georgeDue)
                {
                    answers[GeorgeDoor] = true;
                    GeorgeDoor = -1;
                }
                if (GeorgeDispatch >= 0 && elapsed == GeorgeDispatch + GeorgeWalk && IvyEscort == Escort.None)
                    IvyEscort = Escort.George;
                AssignDoor();
                if (ClimbStart < 0 && elapsed == UnassistedDeparture) ClimbStart = elapsed;
            }
            if (elapsed == StairEnd)
            {
                EllisDoor = GeorgeDoor = -1;
                CallProgress = 0;
                elapsed = DeckStart;
            }
        }

        public bool Ascend()
        {
            if (OnDeck) return false;
            Advance(StairEnd - Seconds);
            return true;
        }

        public bool OfferSignal()
        {
            if (!AdaAtFoot || SignalOffered) return false;
            Advance(10);
            SignalOffered = Seconds <= MeetingDeadline;
            return SignalOffered;
        }

        public bool AskToWait()
        {
            if (!AlfAtLanding || WaitPromised || MeetingSecured) return false;
            Advance(10);
            WaitPromised = Seconds <= MeetingDeadline;
            return WaitPromised;
        }

        public bool AnswerSignal() => Acknowledge(10, SignalOffered);
        public bool Relay() => Acknowledge(45, true);

        bool Acknowledge(int cost, bool arranged)
        {
            if (!AlfAtLanding || MeetingSecured) return false;
            Advance(cost);
            // A reply finishing at 360 holds the party until Ada arrives.
            if (!arranged || !AdaAtFoot || Seconds > MeetingDeadline) return false;
            ClimbStart = Seconds;
            MeetingSecured = true;
            return true;
        }

        public bool Report()
        {
            if (!AdaAtFoot) return false;
            Advance(10);
            if (!WaitPromised || !AdaAtFoot) return false;
            // The report sends her up even if she will reach an empty landing.
            ClimbStart = Seconds;
            MeetingSecured = ClimbStart + ClimbDuration <= MeetingDeadline;
            return MeetingSecured;
        }

        void AssignDoor()
        {
            if (OnDeck || elapsed < EscortDeadline + GeorgeWalk || GeorgeDoor >= 0) return;
            for (int door = 0; door < answers.Length; door++)
            {
                if (answers[door] || door == EllisDoor) continue;
                GeorgeDoor = door;
                georgeDue = elapsed + DoorDuration;
                break;
            }
        }

        // A zero-length start reserves a threshold. Leaving releases it with no partial reply.
        public bool CallFor(int door, int seconds)
        {
            if (seconds < 0) throw new ArgumentOutOfRangeException(nameof(seconds));
            if (OnDeck || Answered(door) || GeorgeDoor == door || (EllisDoor >= 0 && EllisDoor != door))
                return false;
            EllisDoor = door;
            Advance(Math.Min(seconds, DoorDuration - CallProgress), true);
            return true;
        }

        public bool CallDoor(int door) => CallFor(door, DoorDuration);

        public bool InterruptCall()
        {
            if (EllisDoor < 0) return false;
            EllisDoor = -1;
            CallProgress = 0;
            AssignDoor();
            return true;
        }

        void DispatchGeorge()
        {
            if (EscortRequested && Answered(0) && Answered(1) && Seconds + GeorgeWalk <= EscortDeadline)
                GeorgeDispatch = Seconds;
        }

        public bool RequestEscort()
        {
            if (!IvyWaiting || EscortRequested) return false;
            Advance(10);
            if (Seconds + GeorgeWalk > EscortDeadline) return false;
            EscortRequested = true;
            DispatchGeorge();
            return true;
        }

        public bool EscortIvy()
        {
            if (!IvyWaiting) return false;
            Advance(10);
            // George's scheduled arrival wins an exact tie. Only Ellis's escort ends his errands.
            if (IvyEscort != Escort.None || Seconds > EscortDeadline) return false;
            IvyEscort = Escort.Ellis;
            return Ascend();
        }

        // The controller checks arrival at the lamp, then the return to the entrance.
        public bool InviteWitness()
        {
            if (!OnDeck || Reunited || WitnessInvited || Seconds > AdaDeadline) return false;
            Advance(10);
            if (Seconds > AdaDeadline) return false;
            invitedAt = Seconds;
            return true;
        }

        public bool BringWitness()
        {
            if (!WitnessInvited || WitnessHere || Resolved) return false;
            Advance(Math.Max(0, invitedAt + WitnessWalk - Seconds));
            if (Seconds > AdaDeadline) return false;
            WitnessHere = true;
            return true;
        }

        // True means the crossing advanced. The receiving party may already have left.
        public bool GuideFor(int seconds)
        {
            if (seconds < 0) throw new ArgumentOutOfRangeException(nameof(seconds));
            if (!CanGuide || seconds == 0) return false;
            int start = Seconds;
            Advance(Math.Min(seconds, GuideDuration - GuideProgress));
            GuideProgress += Seconds - start;
            if (Guided) AdaBoarded = Seconds <= AdaDeadline;
            return true;
        }

        public bool GuideAda() => GuideFor(GuideDuration - GuideProgress);

        public bool AssistFor(int seconds)
        {
            if (seconds < 0) throw new ArgumentOutOfRangeException(nameof(seconds));
            if (!CanAssist || seconds == 0) return false;
            int start = Seconds;
            Advance(Math.Min(seconds, IvyDuration - IvyProgress));
            IvyProgress += Seconds - start;
            if (Assisted) IvyBoarded = Seconds <= IvyDeadline;
            return true;
        }

        public bool AssistIvy() => AssistFor(IvyDuration - IvyProgress);

        public bool CollectOrder(Relief choice)
        {
            if (!OnDeck || Seconds >= GeorgeDeadline || OrderAt >= 0
                || (choice != Relief.Ellis && choice != Relief.Steward)) return false;
            if (Seconds < CrewCall)
            {
                Advance(10);
                return false;
            }
            Advance(20);
            if (Seconds > GeorgeDeadline) return false;
            Order = choice;
            OrderAt = Seconds;
            return true;
        }

        // The controller verifies arrival at Q. Credit all walking and keep longer detours.
        public bool BringRelief()
        {
            if (OrderAt < 0 || ReliefHere || Resolved) return false;
            Advance(Math.Max(0, OrderAt + RailWalk - Seconds));
            ReliefHere = true;
            return true;
        }

        public bool Handover()
        {
            if (!ReliefHere || GeorgeDeparture >= 0 || Resolved) return false;
            int start = Seconds;
            Advance(20);
            if (Seconds - start < 20) return false;
            GeorgeRelief = Order;
            GeorgeDeparture = Seconds;
            if (GeorgeRelief == Relief.Ellis) Resolve();
            return true;
        }

        public bool Resolve()
        {
            if (!OnDeck || Resolved) return false;
            Advance(DeckEnd - Seconds);
            return true;
        }
    }
}
