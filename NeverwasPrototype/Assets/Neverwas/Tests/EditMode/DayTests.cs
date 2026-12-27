using System;
using System.Linq;
using Neverwas.Simulation;
using NUnit.Framework;

namespace Neverwas.Tests
{
    public sealed class DayTests
    {
        static void Act(Day day, params Intent[] actions)
        {
            foreach (Intent action in actions)
                Assert.IsTrue(day.Commit(action), action + " unavailable at " + day.Seconds);
        }

        static void Reject(Day day, Intent action)
        {
            int before = day.Seconds;
            int events = day.Trace.Count;
            Assert.IsFalse(day.Commit(action), action.ToString());
            Assert.AreEqual(before, day.Seconds);
            Assert.AreEqual(events, day.Trace.Count);
        }

        [Test]
        public void T01_DefinedActionsHaveStableDistinctIdsAndPositiveCosts()
        {
            var ids = (Intent[])Enum.GetValues(typeof(Intent));
            Assert.AreEqual(11, ids.Length);
            Assert.AreEqual(ids.Length, ids.Distinct().Count());
            foreach (Intent action in ids)
                Assert.AreEqual(action == Intent.Stage ? 60 : action == Intent.Inspect ? 30 :
                    action == Intent.Bind ? 45 : 10, Day.Cost(action));
            Reject(new Day(), (Intent)999);
            Assert.Throws<ArgumentOutOfRangeException>(() => Day.Cost((Intent)999));
        }

        [Test]
        public void T01_NewAttemptHasNoPriorFactsOrClockDebt()
        {
            var first = new Day();
            first.Advance(720);
            var saved = new Day();
            Act(saved, Intent.Care, Intent.Warn, Intent.Bind, Intent.Take, Intent.Show,
                Intent.Request, Intent.Stage);
            saved.Advance(240);
            Act(saved, Intent.Inspect);
            saved.Advance(720);
            Assert.IsTrue(saved.NellGone && saved.CartGone && saved.CanAccept);
            var retry = new Day();
            Assert.AreEqual(0, retry.Seconds);
            Assert.IsFalse(retry.Warned || retry.Bound || retry.HasTie || retry.Shown ||
                retry.Inspected || retry.Believes || retry.Requested || retry.Staged || retry.Cared ||
                retry.A || retry.B || retry.NellGone || retry.CartGone || retry.Ended || retry.CanAccept);
            Reject(retry, Intent.Show);
            retry.Advance(1);
            Assert.AreEqual(1, retry.Seconds);
            retry.Advance(719);
            CollectionAssert.AreEqual(first.Trace, retry.Trace);
            Assert.IsFalse(retry.CanAccept);
        }

        [Test]
        public void T02_OneSecondTicksWaitsAndJumpsCrossIdenticalEvents()
        {
            var stepped = new Day();
            var waited = new Day();
            var jumped = new Day();
            for (int i = 0; i < 720; i++) stepped.Advance(1);
            jumped.Advance(int.MaxValue);
            int[] eventTimes = { 100, 120, 140, 160, 200, 240, 390, 480, 570, 630, 660, 720 };
            foreach (int time in eventTimes)
            {
                int countBefore = waited.Trace.Count;
                while (waited.Seconds < time)
                {
                    int before = waited.Seconds;
                    waited.Wait();
                    Assert.AreEqual(Math.Min(before + 30, time), waited.Seconds);
                }
                Assert.AreEqual(countBefore + 1, waited.Trace.Count);
                StringAssert.StartsWith(time + " ", waited.Trace.Last());
            }
            Assert.AreEqual(720, jumped.Seconds);
            CollectionAssert.AreEqual(stepped.Trace, waited.Trace);
            CollectionAssert.AreEqual(stepped.Trace, jumped.Trace);
            Assert.Throws<ArgumentOutOfRangeException>(() => jumped.Advance(-1));
        }

        [Test]
        public void T02_PhysicalWorkCrossesMeetingWithoutReorderingIt()
        {
            var busy = new Day();
            busy.Advance(95);
            Act(busy, Intent.Request); // Starts while Will is in the yard.
            Assert.AreEqual(105, busy.Seconds);
            Assert.IsTrue(busy.Requested);
            Act(busy, Intent.Stage);
            var idle = new Day();
            idle.Advance(165);
            CollectionAssert.AreEqual(idle.Trace, busy.Trace.Where(line => !line.Contains("completed")).ToArray());
            Assert.IsTrue(busy.Staged);
            Assert.IsFalse(busy.B);
        }

        [Test]
        public void T03_ExactLastSecondCountsButNotTheNext()
        {
            for (int offset = -1; offset <= 1; offset++)
            {
                var day = new Day();
                day.Advance(515 + offset);
                Assert.IsTrue(day.Commit(Intent.Bind));
                Assert.IsTrue(day.Commit(Intent.Warn));
                Assert.AreEqual(570 + offset, day.Seconds);
                Assert.AreEqual(offset <= 0, day.A, "Commitment at " + day.Seconds);
                Assert.IsFalse(day.B);
                if (offset == 0)
                    StringAssert.Contains("Nell commits", day.Trace[day.Trace.Count - 2]);
            }
        }

        [Test]
        public void T03_MissedCartStillAllowsNellOnTheDetour()
        {
            for (int offset = -1; offset <= 1; offset++)
            {
                var day = new Day();
                day.Advance(290 + offset);
                Act(day, Intent.Stage, Intent.Inspect, Intent.Request);
                Assert.AreEqual(390 + offset, day.Seconds);
                Assert.AreEqual(offset <= 0, day.B);
                if (offset == 0)
                    StringAssert.Contains("reserves seat", day.Trace[day.Trace.Count - 2]);
                day.Advance(45);
                Act(day, Intent.Bind, Intent.Warn);
                Assert.AreEqual(490 + offset, day.Seconds);
                Assert.IsTrue(day.A);
                Assert.AreEqual(offset <= 0, day.CartGone);
            }
        }

        [Test]
        public void T03_EachFinalRequirementUsesCompletionTime()
        {
            for (int offset = -1; offset <= 1; offset++)
            {
                var duty = new Day();
                duty.Advance(515 + offset);
                Act(duty, Intent.Warn, Intent.Bind);
                Assert.AreEqual(offset <= 0, duty.A);
                var resource = new Day();
                resource.Advance(290 + offset);
                Act(resource, Intent.Request, Intent.Inspect, Intent.Stage);
                Assert.AreEqual(offset <= 0, resource.B);
                var evidence = new Day();
                evidence.Advance(290 + offset);
                Act(evidence, Intent.Stage, Intent.Request, Intent.Inspect);
                Assert.AreEqual(offset <= 0, evidence.B);
                var tie = new Day();
                tie.Advance(300 + offset);
                Act(tie, Intent.Take, Intent.Stage, Intent.Request, Intent.Show);
                Assert.AreEqual(390 + offset, tie.Seconds);
                Assert.AreEqual(offset <= 0, tie.B);
            }
        }

        [Test]
        public void T04_FourFreshOutcomesDepartOnceAndExposeOnlyValidDecisions()
        {
            foreach (bool personal in new[] { false, true })
            foreach (bool cart in new[] { false, true })
            {
                var day = new Day();
                if (cart)
                {
                    day.Advance(35);
                    Act(day, Intent.Take);
                    day.Advance(35);
                    Act(day, Intent.Show, Intent.Request, Intent.Stage);
                    Assert.AreEqual(160, day.Seconds);
                    day.Advance(20);
                }
                if (personal) Act(day, Intent.Warn, Intent.Bind);
                if (personal && cart) Assert.AreEqual(235, day.Seconds);
                day.Advance(479 - day.Seconds);
                Assert.IsFalse(day.CartGone || day.NellGone || day.CanAccept);
                day.Advance(1);
                Assert.AreEqual(cart, day.CartGone);
                day.Advance(149);
                Assert.IsFalse(day.NellGone);
                day.Advance(1);
                Assert.AreEqual(personal, day.NellGone);
                Assert.IsFalse(day.CanAccept);
                day.Advance(90);
                Assert.IsTrue(day.Ended);
                Assert.AreEqual(personal, day.A);
                Assert.AreEqual(cart, day.B);
                Assert.AreEqual(personal || cart, day.CanAccept);
                Assert.AreEqual(cart ? 1 : 0, day.Trace.Count(line => line.Contains("Joan depart")));
                Assert.AreEqual(personal ? 1 : 0, day.Trace.Count(line => line.Contains("Nell departs")));
            }
        }

        [Test]
        public void T05_AllCartOrdersWorkWithEitherSourceAndNoDuplicates()
        {
            foreach (Intent proof in new[] { Intent.Show, Intent.Inspect })
            foreach (var order in new[]
            {
                new[] { Intent.Request, Intent.Stage, proof },
                new[] { Intent.Request, proof, Intent.Stage },
                new[] { Intent.Stage, proof, Intent.Request },
                new[] { Intent.Stage, Intent.Request, proof },
                new[] { proof, Intent.Stage, Intent.Request },
                new[] { proof, Intent.Request, Intent.Stage }
            })
            {
                var day = new Day();
                Reject(day, Intent.Show);
                if (proof == Intent.Show)
                {
                    Act(day, Intent.Take);
                    Reject(day, Intent.Take);
                }
                day.Advance(239 - day.Seconds);
                Reject(day, Intent.Inspect);
                day.Advance(1);
                foreach (Intent action in order)
                {
                    Assert.IsFalse(day.B);
                    Act(day, action);
                    Reject(day, action);
                }
                Assert.IsTrue(day.B && day.Requested && day.Staged && day.Believes);
                Assert.AreEqual(proof == Intent.Show, day.HasTie);
                Assert.AreEqual(proof == Intent.Inspect, day.Inspected);
                Assert.AreEqual(1, day.Trace.Count(line => line.Contains("reserves seat")));
                Assert.IsFalse(day.A);
            }
        }

        [Test]
        public void T05_KindnessAndMistakesDoNotSubstituteForProofOrDuty()
        {
            var day = new Day();
            Act(day, Intent.Warn, Intent.Care, Intent.Mistake, Intent.Mistake, Intent.Arm, Intent.Talk);
            Reject(day, Intent.Care);
            Reject(day, Intent.Warn);
            Assert.AreEqual(60, day.Seconds);
            Assert.IsFalse(day.A || day.Believes || day.Requested);
            day.Advance(660);
            Assert.IsFalse(day.CanAccept);
            var bound = new Day();
            Act(bound, Intent.Bind);
            Reject(bound, Intent.Bind);
            bound.Advance(720);
            Assert.IsFalse(bound.CanAccept);
        }

        [Test]
        public void T06_DisasterInterruptsUnfinishedWorkAndFreezesAllCommands()
        {
            var day = new Day();
            Act(day, Intent.Bind, Intent.Warn);
            day.Advance(715 - day.Seconds);
            Act(day, Intent.Stage);
            Assert.AreEqual(720, day.Seconds);
            Assert.IsTrue(day.Ended && day.A && day.CanAccept);
            Assert.IsFalse(day.Staged || day.B);
            StringAssert.Contains("interrupted after 5s", day.Trace[day.Trace.Count - 2]);
            var frozen = day.Trace.ToArray();
            foreach (Intent intent in Enum.GetValues(typeof(Intent))) Reject(day, intent);
            day.Wait();
            day.Advance(30);
            CollectionAssert.AreEqual(frozen, day.Trace);
            Assert.AreEqual(1, day.Trace.Count(line => line.Contains("Aftermath")));
        }

        [Test]
        public void T06_ExactlyFinishedWorkPrecedesResolutionWithoutLateRescue()
        {
            var day = new Day();
            Act(day, Intent.Warn);
            day.Advance(665);
            Act(day, Intent.Bind);
            Assert.IsTrue(day.Ended && day.Bound);
            Assert.IsFalse(day.A || day.CanAccept);
            StringAssert.StartsWith("720 Bind completed", day.Trace[day.Trace.Count - 2]);
            StringAssert.StartsWith("720 Aftermath", day.Trace.Last());
        }
    }
}
