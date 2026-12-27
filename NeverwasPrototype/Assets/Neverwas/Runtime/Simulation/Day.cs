using System;
using System.Collections.Generic;

namespace Neverwas.Simulation
{
    public enum Intent { Talk, Warn, Bind, Take, Show, Inspect, Request, Stage, Care, Mistake, Arm }

    /// <summary>One attempt at What we owe. All times are whole seconds since 08:00.</summary>
    public sealed class Day
    {
        public const int WillLeavesYard = 100;
        public const int MeetingAt = 120;
        public const int MeetingEnds = 140;
        public const int WillReturns = 160;
        public const int JoanArrives = 200;
        public const int InspectionAt = 240;
        public const int CartDeparture = 480;
        public const int CartCutoff = CartDeparture - 90;
        public const int NellDeparture = 630;
        public const int NellCutoff = NellDeparture - 60;
        public const int SmokeAt = 660;
        public const int DisasterAt = 720;

        // Every wait, action and walking tick crosses these same boundaries.
        static readonly int[] Schedule =
        {
            WillLeavesYard, MeetingAt, MeetingEnds, WillReturns, JoanArrives,
            InspectionAt, CartCutoff, CartDeparture, NellCutoff, NellDeparture, SmokeAt, DisasterAt
        };

        readonly List<string> trace = new List<string>();
        int nextEvent;

        public Day()
        {
            Trace = trace.AsReadOnly();
            Log("Day begins");
        }

        public IReadOnlyList<string> Trace { get; }
        public int Seconds { get; private set; }
        public bool Warned { get; private set; }
        public bool Bound { get; private set; }
        public bool HasTie { get; private set; }
        public bool Shown { get; private set; }
        public bool Inspected { get; private set; }
        public bool Requested { get; private set; }
        public bool Staged { get; private set; }
        public bool Cared { get; private set; }
        public bool Believes => Shown || Inspected;
        public bool A { get; private set; }
        public bool B { get; private set; }
        public bool NellGone => A && Seconds >= NellDeparture;
        public bool CartGone => B && Seconds >= CartDeparture;
        public bool Ended => Seconds == DisasterAt;
        public bool CanAccept => Ended && (A || B);

        public static int Cost(Intent action)
        {
            switch (action)
            {
                case Intent.Bind: return 45;
                case Intent.Stage: return 60;
                case Intent.Inspect: return 30;
                case Intent.Talk:
                case Intent.Warn:
                case Intent.Take:
                case Intent.Show:
                case Intent.Request:
                case Intent.Care:
                case Intent.Mistake:
                case Intent.Arm: return 10;
                default: throw new ArgumentOutOfRangeException(nameof(action));
            }
        }

        // The caller checks focus and line of sight at confirmation. An exchange
        // already in progress can finish across a scheduled move.
        public bool CanCommit(Intent action)
        {
            if (Ended) return false;
            switch (action)
            {
                case Intent.Warn: return !Warned;
                case Intent.Bind: return !Bound;
                case Intent.Take: return !HasTie;
                case Intent.Show: return !CartGone && HasTie && !Shown;
                case Intent.Inspect: return !CartGone && Seconds >= InspectionAt && !Inspected;
                case Intent.Request: return !Requested;
                case Intent.Stage: return !Staged;
                case Intent.Care: return !NellGone && !Cared;
                case Intent.Arm:
                case Intent.Mistake: return !CartGone;
                case Intent.Talk: return true;
                default: return false;
            }
        }

        /// <summary>True if time was spent, even when the disaster interrupted work.</summary>
        public bool Commit(Intent action)
        {
            if (!CanCommit(action)) return false;
            Elapse(Cost(action), action);
            return true;
        }

        public void Advance(int seconds)
        {
            if (seconds < 0) throw new ArgumentOutOfRangeException(nameof(seconds));
            Elapse(seconds, null);
        }

        public void Wait()
        {
            if (!Ended) Advance(Math.Min(30, Schedule[nextEvent] - Seconds));
        }

        void Elapse(int duration, Intent? action)
        {
            if (Ended || duration == 0) return;
            int remaining = DisasterAt - Seconds;
            int stop = Seconds + Math.Min(duration, remaining);
            while (Seconds < stop)
            {
                int boundary = Schedule[nextEvent];
                Seconds = Math.Min(stop, boundary);
                // Settle at equality before closing a window or freezing the day.
                if (action.HasValue && Seconds == stop)
                {
                    if (duration <= remaining) Complete(action.Value);
                    else Log(action.Value + " interrupted after " + remaining + "s");
                }
                if (Seconds == boundary)
                {
                    OnBoundary();
                    nextEvent++;
                }
            }
        }

        void Complete(Intent action)
        {
            switch (action)
            {
                case Intent.Warn: Warned = true; break;
                case Intent.Bind: Bound = true; break;
                case Intent.Take: HasTie = true; break;
                case Intent.Show: Shown = true; break;
                case Intent.Inspect: Inspected = true; break;
                case Intent.Request: Requested = true; break;
                case Intent.Stage: Staged = true; break;
                case Intent.Care: Cared = true; break;
            }
            Log(action + " completed (" + Cost(action) + "s)");

            if (!A && Seconds <= NellCutoff && Warned && Bound)
            {
                A = true;
                Log("Nell commits");
            }
            if (!B && Seconds <= CartCutoff && Requested && Staged && Believes)
            {
                B = true;
                Log("Will reserves seat for Joan");
            }
        }

        void OnBoundary()
        {
            switch (Seconds)
            {
                case WillLeavesYard: Log("Will leaves for arch"); break;
                case MeetingAt: Log("Will meets Joan"); break;
                case MeetingEnds: Log("Will and Joan follow rail"); break;
                case WillReturns: Log("Will at yard"); break;
                case JoanArrives: Log("Joan at bench"); break;
                case InspectionAt: Log("Sparks damage cover, shirts move inside"); break;
                case CartCutoff: Log("Cart commitment window closes"); break;
                case CartDeparture: Log(B ? "Will and Joan depart" : "Cart blocked"); break;
                case NellCutoff: Log("Nell commitment window closes"); break;
                case NellDeparture: Log(A ? "Nell departs" : "Walkers pass"); break;
                case SmokeAt: Log("Smoke thickens"); break;
                case DisasterAt: Log("Aftermath A=" + A + " B=" + B); break;
                default: throw new InvalidOperationException("Unknown schedule entry");
            }
        }

        void Log(string text) => trace.Add(Seconds + " " + text);
    }
}
