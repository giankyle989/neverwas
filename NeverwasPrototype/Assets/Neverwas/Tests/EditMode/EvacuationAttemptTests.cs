using System;
using System.Collections.Generic;
using Neverwas.Simulation;
using NUnit.Framework;

namespace Neverwas.Tests
{
    public sealed class EvacuationAttemptTests
    {
        const int FirstStarboard = 2;

        [TestCase(60.999, true)]
        [TestCase(61, true)]
        [TestCase(61.001, false)]
        public void SamePassengerMustMakeTheWholeTripBeforeTheBoatLeaves(double release, bool saved)
        {
            var run = new EvacuationAttempt();
            run.AdvanceTo(release);
            Assert.IsTrue(run.Help());
            run.AdvanceTo(release + 1.999);
            Assert.IsFalse(run.Departed(FirstStarboard));
            run.AdvanceTo(release + 2);
            Assert.AreEqual(release + 2, run.ExitedAt(FirstStarboard), 1e-8);
            Assert.IsFalse(run.Saved(FirstStarboard));
            run.AdvanceTo(release + 2 + EvacuationAttempt.ToBoat - .001);
            Assert.IsFalse(run.Saved(FirstStarboard));
            run.AdvanceTo(99);
            Assert.AreEqual(saved, run.Saved(FirstStarboard));
            Assert.AreEqual(saved ? release + 14 : -1, run.BoardedAt(FirstStarboard), 1e-8);
            Assert.AreEqual(saved ? 2 : 0, run.Boarded(1));
            Assert.AreEqual(75, run.Seconds);
            Assert.IsTrue(run.Finished);
        }

        static EvacuationAttempt Finish(double help = -1)
        {
            var run = new EvacuationAttempt();
            if (help >= 0)
            {
                run.AdvanceTo(help);
                Assert.IsTrue(run.Help());
            }
            run.AdvanceTo(EvacuationAttempt.Duration);
            Assert.IsFalse(run.Help());
            return run;
        }

        [Test]
        public void SameManifestAndPortQueueWithDifferentStarboardOutcomes()
        {
            var control = Finish();
            var early = Finish(15);
            var late = Finish(40);
            var names = new HashSet<string>();
            int gained = 0, lateGain = 0;
            for (int i = 0; i < EvacuationAttempt.Count; i++)
            {
                Assert.IsTrue(names.Add(control.Name(i)));
                Assert.AreEqual(control.Name(i), early.Name(i));
                Assert.AreEqual(control.Name(i), late.Name(i));
                if (early.Side(i) == 0)
                {
                    Assert.AreEqual(control.BoardedAt(i), early.BoardedAt(i));
                    Assert.AreEqual(control.BoardedAt(i), late.BoardedAt(i));
                }
                else
                {
                    Assert.IsFalse(control.Departed(i));
                    Assert.IsFalse(control.Saved(i));
                    if (early.Saved(i)) gained++;
                    if (late.Saved(i))
                    {
                        Assert.IsTrue(early.Saved(i));
                        lateGain++;
                    }
                }
            }
            Assert.AreEqual(150, names.Count);
            Assert.AreEqual(60, control.Boarded(0));
            Assert.AreEqual(0, control.Boarded(1));
            Assert.AreEqual(60, gained);
            Assert.AreEqual(42, lateGain);
            Assert.AreEqual(early.Capacity(1), early.Boarded(1));
            Assert.AreEqual(gained, early.Boarded(1));
            Assert.AreEqual(lateGain, late.Boarded(1));
        }

        [Test]
        public void BoardingOccursInArrivalOrderAndTheManifestExplainsEveryLoss()
        {
            foreach (var run in new[] { Finish(), Finish(0), Finish(40), Finish(74) })
            for (int side = 0; side < 2; side++)
            {
                int aboard = 0;
                double lastSaved = 0, firstMiss = double.MaxValue;
                for (int i = 0; i < EvacuationAttempt.Count; i++)
                {
                    if (run.Side(i) != side) continue;
                    Assert.IsNotEmpty(run.Reason(i));
                    if (run.Saved(i))
                    {
                        aboard++;
                        Assert.AreEqual(run.ExitedAt(i) + EvacuationAttempt.ToBoat, run.BoardedAt(i), 1e-8);
                        lastSaved = Math.Max(lastSaved, run.BoardedAt(i));
                    }
                    else if (run.Departed(i))
                    {
                        double arrival = run.ExitedAt(i) + EvacuationAttempt.ToBoat;
                        firstMiss = Math.Min(firstMiss, arrival);
                        if (arrival <= EvacuationAttempt.Duration)
                        {
                            Assert.AreEqual(run.Capacity(side), run.Boarded(side));
                            StringAssert.Contains("full", run.Reason(i));
                        }
                        else StringAssert.Contains("stairs", run.Reason(i));
                    }
                    else StringAssert.Contains(run.Open ? "hall" : "closed", run.Reason(i));
                }
                Assert.LessOrEqual(lastSaved, firstMiss);
                Assert.LessOrEqual(aboard, run.Capacity(side));
                Assert.AreEqual(aboard, run.Boarded(side));
            }
        }

        [Test]
        public void AStoppedLineRestartsFromRestAndKeepsItsSpace()
        {
            var run = new EvacuationAttempt();
            var lanes = new List<int>[] { new List<int>(), new List<int>() };
            for (int i = 0; i < EvacuationAttempt.Count; i++)
                if (run.Side(i) == 1) lanes[run.Lane(i)].Add(i);
            Assert.AreEqual(40, lanes[0].Count);
            Assert.AreEqual(35, lanes[1].Count);
            foreach (var lane in lanes) lane.Sort((a, b) => run.Remaining(a).CompareTo(run.Remaining(b)));
            run.AdvanceTo(18);
            foreach (var lane in lanes)
            foreach (int i in lane)
                Assert.AreEqual(0, run.Speed(i));
            float distance = run.Remaining(FirstStarboard);
            Assert.IsTrue(run.Help());
            Assert.AreEqual(distance, run.Remaining(FirstStarboard));
            run.AdvanceTo(18.5);
            Assert.That(run.Speed(FirstStarboard), Is.InRange(.59f, .61f));
            Assert.AreEqual(0, run.Speed(lanes[0][5]));
            for (int t = 19; t <= 60; t++)
            {
                run.AdvanceTo(t);
                foreach (var lane in lanes)
                for (int n = 1; n < lane.Count; n++)
                    if (!run.Departed(lane[n - 1]))
                        Assert.GreaterOrEqual(run.Remaining(lane[n]) - run.Remaining(lane[n - 1]), .899f);
            }
        }

        [Test]
        public void MillisecondStepsJumpsAndRetriesMatchAtEveryCommand()
        {
            var stepped = new EvacuationAttempt();
            var jumped = new EvacuationAttempt();
            int tick = 0;
            foreach (int end in new[] { 12500, 14499, 27555, 75000 })
            {
                while (tick < end) stepped.AdvanceTo(++tick / 1000.0);
                jumped.AdvanceTo(end / 1000.0);
                Compare(jumped, stepped);
                if (end == 12500)
                {
                    Assert.IsTrue(stepped.Help());
                    Assert.IsTrue(jumped.Help());
                }
                else Assert.IsFalse(stepped.Help());
            }
            stepped.AdvanceTo(1000);
            Assert.AreEqual(12.5, stepped.OpenedAt);
            Compare(jumped, stepped);
            var retry = new EvacuationAttempt();
            Assert.IsFalse(retry.Open);
            Assert.AreEqual(0, retry.Seconds);
            retry.AdvanceTo(75);
            Compare(Finish(), retry);
        }

        static void Compare(EvacuationAttempt a, EvacuationAttempt b)
        {
            Assert.AreEqual(a.Seconds, b.Seconds);
            Assert.AreEqual(a.OpenedAt, b.OpenedAt);
            for (int i = 0; i < EvacuationAttempt.Count; i++)
            {
                Assert.AreEqual(a.Remaining(i), b.Remaining(i));
                Assert.AreEqual(a.Travel(i), b.Travel(i));
                Assert.AreEqual(a.Speed(i), b.Speed(i));
                Assert.AreEqual(a.ExitedAt(i), b.ExitedAt(i));
                Assert.AreEqual(a.BoardedAt(i), b.BoardedAt(i));
                Assert.AreEqual(a.Reason(i), b.Reason(i));
            }
        }
    }
}
