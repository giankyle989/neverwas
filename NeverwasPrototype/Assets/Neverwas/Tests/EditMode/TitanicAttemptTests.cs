using System;
using Neverwas.Simulation;
using NUnit.Framework;

namespace Neverwas.Tests
{
    public sealed class TitanicAttemptTests
    {
        [TestCase(150, true)]
        [TestCase(151, false)]
        public void OnlyIvyAfterTheLateParty(int start, bool saved)
        {
            var night = new TitanicAttempt();
            night.Ascend();
            night.Advance(135);
            night.Advance(start - night.Seconds);
            Assert.IsTrue(night.AssistIvy());
            Assert.AreEqual(start + 60, night.Seconds);
            Assert.AreEqual(saved, night.IvyBoarded);
            night.Resolve();
            Assert.IsFalse(night.AdaBoarded);
            Assert.AreEqual(saved, night.CanAccept, "Only Ivy can make this night eligible");
        }

        [TestCase(229, true)]
        [TestCase(230, true)]
        [TestCase(231, false)]
        public void OnlyAnOnTimePersonalOfferEndsTheRound(int start, bool accepted)
        {
            var night = new TitanicAttempt();
            night.Advance(start);
            Assert.IsTrue(night.IvyWaiting);
            Assert.AreEqual(accepted, night.EscortIvy());
            Assert.AreEqual(accepted, night.OnDeck);
            Assert.AreEqual(accepted ? 0 : start + 10, night.Seconds);
            Assert.IsFalse(night.EscortIvy());
            night.Ascend();
            Assert.IsTrue(night.Answered(0) && night.Answered(1), "George finishes the remaining calls");
            Assert.AreEqual(accepted ? Escort.Ellis : Escort.None, night.IvyEscort);
            Assert.AreEqual(accepted, night.CanAssist);
        }

        [TestCase(229, true)]
        [TestCase(230, true)]
        [TestCase(231, false)]
        public void TheRequestCanComeBeforeBetweenOrAfterTwoDifferentReplies(int ready, bool inTime)
        {
            foreach (int first in new[] { 0, 1 })
            foreach (int request in new[] { 0, 1, 2 })
            {
                var night = new TitanicAttempt();
                night.Advance(ready - 130);
                if (request == 0) Assert.IsTrue(night.RequestEscort());
                Assert.IsTrue(night.CallDoor(first));
                Assert.IsFalse(night.CallDoor(first));
                Assert.IsFalse(night.Answered(1 - first));
                if (request == 1) Assert.IsTrue(night.RequestEscort());
                Assert.AreEqual(-1, night.GeorgeDispatch);
                Assert.IsTrue(night.CallDoor(1 - first));
                if (request == 2) Assert.AreEqual(inTime, night.RequestEscort());
                Assert.AreEqual(ready, night.Seconds);
                Assert.AreEqual(inTime ? ready : -1, night.GeorgeDispatch);
                Assert.AreEqual(Escort.None, night.IvyEscort);
                night.Advance(9);
                Assert.AreEqual(Escort.None, night.IvyEscort);
                night.Advance(1);
                Assert.AreEqual(inTime ? Escort.George : Escort.None, night.IvyEscort);
                Assert.IsFalse(night.RequestEscort());
                Assert.AreEqual(ready + 10, night.Seconds);
                night.Ascend();
                Assert.AreEqual(inTime, night.CanAssist);
            }
        }

        [Test]
        public void AnEqualArrivalGivesGeorgeTheEscortAndLeavesEllisFree()
        {
            var night = new TitanicAttempt();
            night.Advance(100);
            Assert.IsTrue(night.RequestEscort());
            Assert.IsFalse(night.RequestEscort());
            night.CallDoor(0);
            night.CallDoor(1);
            Assert.IsFalse(night.EscortIvy());
            Assert.AreEqual(240, night.Seconds);
            Assert.AreEqual(Escort.George, night.IvyEscort);
            Assert.IsFalse(night.IvyWaiting || night.OnDeck);
            Assert.IsTrue(night.Relay());
            night.Ascend();
            Assert.IsTrue(night.Reunited && night.IvyHere);
        }

        [Test]
        public void ARequestAloneOrRepliesAloneNeverDispatchedGeorge()
        {
            foreach (bool requested in new[] { false, true })
            {
                var night = new TitanicAttempt();
                if (requested) night.RequestEscort();
                night.CallDoor(1);
                if (!requested) night.CallDoor(0);
                night.Ascend();
                Assert.IsTrue(night.Answered(0) && night.Answered(1));
                Assert.AreEqual(-1, night.GeorgeDispatch);
                Assert.AreEqual(Escort.None, night.IvyEscort);
                Assert.IsFalse(night.CallDoor(0) || night.RequestEscort() || night.EscortIvy());
                Assert.AreEqual(0, night.Seconds);
            }
        }

        [TestCase(0, true)]
        [TestCase(10, true)]
        [TestCase(11, false)]
        public void InterruptingTheSecondKnockCostsTheTimeAlreadySpent(int lost, bool helped)
        {
            var night = new TitanicAttempt();
            night.Advance(80);
            night.RequestEscort();
            night.Advance(10);
            night.CallDoor(0);
            Assert.IsTrue(night.CallFor(1, lost));
            Assert.AreEqual(lost, night.CallProgress);
            Assert.IsTrue(night.InterruptCall());
            Assert.IsFalse(night.InterruptCall());
            Assert.AreEqual(0, night.CallProgress);
            Assert.IsTrue(night.CallDoor(1));
            Assert.AreEqual(220 + lost, night.Seconds);
            night.Advance(30);
            Assert.AreEqual(helped ? Escort.George : Escort.None, night.IvyEscort);
            Assert.IsTrue(night.Relay());
            Assert.AreEqual(295 + lost, night.Seconds);
            night.Ascend();
            Assert.IsTrue(night.Reunited);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void DoorReservationsSurviveTheChangeOfShiftUntilInterrupted(bool step)
        {
            foreach (int door in new[] { 0, 1 })
            foreach (bool interrupt in new[] { false, true })
            {
                var night = new TitanicAttempt();
                Elapse(night, 200, step);
                Assert.IsTrue(night.CallFor(door, 0));
                Assert.IsFalse(night.CallFor(1 - door, 1));
                if (step)
                    for (int i = 0; i < 50; i++) Assert.IsTrue(night.CallFor(door, 1));
                else
                    Assert.IsTrue(night.CallFor(door, 50));
                Assert.AreEqual(250, night.Seconds);
                Assert.AreEqual(door, night.EllisDoor);
                Assert.AreEqual(1 - door, night.GeorgeDoor);
                if (interrupt) Assert.IsTrue(night.InterruptCall());
                else Assert.IsTrue(night.CallDoor(door));
                Assert.IsFalse(night.CallDoor(1 - door));
                Elapse(night, 310 - night.Seconds, step);
                Assert.IsTrue(night.Answered(1 - door));
                Assert.AreEqual(!interrupt, night.Answered(door));
                Assert.AreEqual(interrupt ? door : -1, night.GeorgeDoor);
                Assert.IsFalse(night.CallDoor(door));
                Elapse(night, 60, step);
                Assert.IsTrue(night.Answered(door));
                Assert.AreEqual(-1, night.GeorgeDoor);
                Assert.AreEqual(370, night.Seconds);
            }
        }

        [Test]
        public void AnIdleGeorgeTakesTheDoorTheInstantItIsReleased()
        {
            var night = new TitanicAttempt();
            night.CallDoor(0);
            night.Advance(140);
            night.CallFor(1, 51);
            Assert.AreEqual(-1, night.GeorgeDoor);
            night.InterruptCall();
            Assert.AreEqual(1, night.GeorgeDoor);
            night.Advance(59);
            Assert.IsFalse(night.Answered(1));
            night.Advance(1);
            Assert.IsTrue(night.Answered(1));
            Assert.AreEqual(311, night.Seconds);
        }

        [TestCase(149, true)]
        [TestCase(150, true)]
        [TestCase(151, false)]
        public void IvyWaitsForSupportAndKeepsEveryCompletedStep(int start, bool boards)
        {
            foreach (int pause in new[] { 1, 29, 30, 31, 59 })
            {
                var night = new TitanicAttempt();
                night.Ascend();
                night.Advance(134);
                Assert.IsFalse(night.IvyHere || night.AssistIvy());
                night.Advance(1);
                Assert.IsTrue(night.IvyHere && night.CanAssist);
                Assert.IsTrue(night.AssistFor(pause));
                night.Advance(start - 135);
                Assert.AreEqual(pause, night.IvyProgress);
                Assert.IsTrue(night.AssistIvy());
                Assert.IsFalse(night.IvyHere || night.AssistIvy() || night.CanAccept);
                Assert.AreEqual(start + 60, night.Seconds);
                Assert.AreEqual(boards, night.IvyBoarded);
                Assert.IsTrue(night.Resolve());
                Assert.AreEqual(boards, night.CanAccept);
            }
        }

        [Test]
        public void APartialCrossingSurvivesAClosedPartyButFreezesAtDeckEnd()
        {
            var night = new TitanicAttempt();
            night.Ascend();
            night.Advance(150);
            Assert.IsTrue(night.AssistFor(17));
            night.Advance(190);
            Assert.IsTrue(night.AssistIvy());
            Assert.AreEqual(20, night.IvyProgress);
            Assert.IsTrue(night.Resolved);
            Assert.IsFalse(night.Assisted || night.AssistIvy() || night.CanAccept);
        }

        [TestCase(219, true)]
        [TestCase(220, true)]
        [TestCase(221, false)]
        public void ReliefNeedsTheOrderTheHandoverAndTheReturnWalk(int start, bool boards)
        {
            foreach (var route in new[] { Relief.Steward, Relief.Ellis })
            foreach (bool step in new[] { false, true })
            {
                var night = ReunitedOnDeck(step);
                Assert.IsTrue(night.GuideAda());
                Elapse(night, 105, step);
                Assert.IsTrue(night.AssistIvy());
                Elapse(night, start - night.Seconds, step);
                Assert.IsTrue(night.CollectOrder(route));
                Assert.AreEqual(start + 20, night.OrderAt);
                Assert.IsFalse(night.CollectOrder(Relief.Ellis) || night.CollectOrder(Relief.Steward));
                Assert.AreEqual(route, night.Order);
                Assert.IsFalse(night.Handover());
                Elapse(night, 7, step);
                Assert.IsTrue(night.BringRelief());
                Assert.AreEqual(start + 40, night.Seconds);
                Assert.IsFalse(night.BringRelief());
                Assert.IsTrue(night.ReliefHere);
                Assert.AreEqual(Relief.None, night.GeorgeRelief);
                Assert.IsTrue(night.Handover());
                Assert.AreEqual(start + 60, night.GeorgeDeparture);
                Assert.AreEqual(route, night.GeorgeRelief);
                Assert.AreEqual(route == Relief.Ellis, night.Resolved);
                Assert.IsFalse(night.Handover());
                if (route == Relief.Steward)
                {
                    Elapse(night, 19, step);
                    Assert.IsFalse(night.GeorgeBoarded);
                    night.Advance(1);
                    Assert.AreEqual(boards, night.GeorgeBoarded);
                    Assert.AreEqual(start + 80, night.Seconds);
                    night.Resolve();
                }
                Assert.AreEqual(boards, night.GeorgeBoarded);
                Assert.IsTrue(night.AdaBoarded && night.IvyBoarded && night.CanAccept);
            }
        }

        [Test]
        public void AnEarlyRequestIsRefusedAndAPromiseCannotReplaceTheHandover()
        {
            var night = new TitanicAttempt();
            Assert.IsFalse(night.CollectOrder(Relief.Ellis) || night.BringRelief() || night.Handover());
            night.Ascend();
            night.Advance(179);
            Assert.IsFalse(night.CollectOrder(Relief.Steward));
            Assert.AreEqual(189, night.Seconds);
            Assert.AreEqual(Relief.None, night.Order);
            Assert.IsTrue(night.CollectOrder(Relief.Ellis));
            night.Advance(29);
            Assert.IsTrue(night.BringRelief());
            Assert.AreEqual(238, night.Seconds);
            night.Resolve();
            Assert.IsFalse(night.Handover() || night.CanAccept || night.GeorgeBoarded);
            Assert.AreEqual(Relief.None, night.GeorgeRelief);
            Assert.AreEqual(-1, night.GeorgeDeparture);
        }

        [TestCase(340, true)]
        [TestCase(341, false)]
        public void OnlyACompleteLateHandoverCanEnterTheAccount(int start, bool complete)
        {
            var night = new TitanicAttempt();
            night.Ascend();
            night.Advance(180);
            Assert.IsTrue(night.CollectOrder(Relief.Steward));
            Assert.IsTrue(night.BringRelief());
            night.Advance(start - night.Seconds);
            Assert.AreEqual(complete, night.Handover());
            Assert.IsTrue(night.Resolved);
            Assert.AreEqual(complete ? Relief.Steward : Relief.None, night.GeorgeRelief);
            Assert.IsFalse(night.GeorgeBoarded || night.CanAccept || night.Handover());
        }

        static TitanicAttempt StartDeck(bool reunion, bool earlyIvy)
        {
            var night = new TitanicAttempt();
            if (reunion)
            {
                night.OfferSignal();
                night.Advance(20);
                Assert.IsTrue(night.AnswerSignal());
                night.Advance(20);
            }
            if (earlyIvy) Assert.IsTrue(night.EscortIvy());
            else Assert.IsTrue(night.Ascend());
            Assert.AreEqual(reunion, night.Reunited);
            Assert.AreEqual(earlyIvy, night.IvyHere);
            Assert.AreEqual(0, night.Seconds);
            return night;
        }

        [Test]
        public void FourStairStartsAllowTheSameEightIndependentRescueResults()
        {
            int eligible = 0;
            foreach (bool reunion in new[] { false, true })
            foreach (bool earlyIvy in new[] { false, true })
            for (int mask = 0; mask < 8; mask++)
            {
                var night = StartDeck(reunion, earlyIvy);
                bool ada = (mask & 1) != 0, ivy = (mask & 2) != 0, george = (mask & 4) != 0;
                night.Advance((reunion ? 80 : 50) + (ada ? 0 : 1));
                if (!reunion)
                {
                    night.Advance(10);
                    Assert.IsTrue(night.InviteWitness());
                    Assert.IsTrue(night.BringWitness());
                }
                Assert.IsTrue(night.GuideAda());
                Assert.AreEqual(ada ? 110 : 111, night.Seconds);
                night.Advance((ivy ? 150 : 151) - night.Seconds);
                Assert.IsTrue(night.AssistIvy());
                Assert.AreEqual(ivy ? 210 : 211, night.Seconds);
                night.Advance((george ? 220 : 221) - night.Seconds);
                Assert.IsTrue(night.CollectOrder(Relief.Steward));
                Assert.IsTrue(night.BringRelief());
                Assert.IsTrue(night.Handover());
                Assert.IsFalse(night.CanAccept || night.GeorgeBoarded);
                Assert.IsTrue(night.Resolve(), "Early exit must process George's independent walk");
                Assert.AreEqual(ada, night.AdaBoarded);
                Assert.AreEqual(ivy, night.IvyBoarded);
                Assert.AreEqual(george, night.GeorgeBoarded);
                Assert.AreEqual(mask != 0, night.CanAccept);
                if (night.CanAccept) eligible++;
            }
            Assert.AreEqual(28, eligible);
        }

        [Test]
        public void BothEscortsGiveIvyTimeButNoAutomaticRescueAndRetryClearsAllWork()
        {
            foreach (bool personal in new[] { false, true })
            {
                var night = new TitanicAttempt();
                night.Relay();
                if (personal) night.EscortIvy();
                else
                {
                    night.RequestEscort();
                    night.CallDoor(1);
                    night.CallDoor(0);
                    night.Ascend();
                }
                Assert.AreEqual(personal ? Escort.Ellis : Escort.George, night.IvyEscort);
                Assert.IsTrue(night.Reunited && night.CanAssist);
                night.Resolve();
                Assert.IsFalse(night.CanAccept);
            }

            var prior = StartDeck(true, true);
            prior.AssistIvy();
            prior.Advance(120);
            prior.CollectOrder(Relief.Ellis);
            prior.BringRelief();
            prior.Handover();
            Assert.IsTrue(prior.IvyBoarded && prior.GeorgeBoarded && prior.CanAccept);

            var retry = new TitanicAttempt();
            Assert.IsFalse(retry.Answered(0) || retry.Answered(1) || retry.EscortRequested);
            Assert.AreEqual(-1, retry.GeorgeDoor);
            Assert.AreEqual(-1, retry.EllisDoor);
            Assert.AreEqual(Escort.None, retry.IvyEscort);
            Assert.AreEqual(0, retry.IvyProgress);
            Assert.AreEqual(Relief.None, retry.GeorgeRelief);
            Assert.AreEqual(-1, retry.OrderAt);
            Assert.IsFalse(retry.ReliefHere || retry.IvyBoarded || retry.GeorgeBoarded);
            Assert.IsTrue(retry.IvyWaiting && retry.AdaAtFoot);
        }

        [Test]
        public void MissedReunionNeedsTheWitnessBeforeGuidance()
        {
            var night = new TitanicAttempt();
            night.Advance(480);
            Assert.IsFalse(night.Resolved, "Missing the reunion must still leave all six deck minutes playable");
            Assert.AreEqual(0, night.Seconds);
            Assert.IsFalse(night.GuideAda(), "Ada needs a witness");
        }

        static void Elapse(TitanicAttempt night, int seconds, bool step)
        {
            if (step)
                for (int i = 0; i < seconds; i++) night.Advance(1);
            else
                night.Advance(seconds);
        }

        static TitanicAttempt ReunitedOnDeck(bool step = false)
        {
            var night = new TitanicAttempt();
            Assert.IsTrue(night.OfferSignal());
            Elapse(night, 20, step);
            Assert.IsTrue(night.AnswerSignal());
            Assert.AreEqual(40, night.ClimbStart);
            Assert.IsTrue(night.MeetingSecured);
            Assert.IsFalse(night.Reunited);
            Assert.IsTrue(night.Ascend());
            Assert.IsTrue(night.Reunited && night.OnDeck);
            Assert.AreEqual(0, night.Seconds);
            return night;
        }

        [TestCase(false)]
        [TestCase(true)]
        public void TheStairAndDeckEachRunToTheirOwnEnd(bool step)
        {
            var night = new TitanicAttempt();
            Assert.IsFalse(night.Resolve());
            Assert.IsFalse(night.InviteWitness() || night.BringWitness() || night.GuideAda());
            Assert.AreEqual(0, night.Seconds);
            Elapse(night, 359, step);
            Assert.IsTrue(night.AdaAtFoot && night.AlfAtLanding);
            night.Advance(1);
            Assert.IsFalse(night.AlfAtLanding);
            Assert.IsTrue(night.AdaAtFoot);
            Elapse(night, 10, step);
            Assert.AreEqual(370, night.ClimbStart);
            Assert.IsFalse(night.AdaAtFoot);
            Elapse(night, 109, step);
            Assert.AreEqual(479, night.Seconds);
            Assert.IsFalse(night.OnDeck);
            night.Advance(step ? 1 : int.MaxValue);
            Assert.IsTrue(night.OnDeck);
            Assert.AreEqual(0, night.Seconds);
            Assert.IsFalse(night.Ascend() || night.OfferSignal() || night.AskToWait() || night.Relay());
            Elapse(night, 359, step);
            Assert.AreEqual(359, night.Seconds);
            Assert.IsFalse(night.Resolved);
            night.Advance(1);
            Assert.IsTrue(night.Resolved);
            Assert.IsFalse(night.Reunited || night.AdaBoarded || night.CanAccept || night.Resolve());
        }

        [TestCase(-1, true)]
        [TestCase(0, true)]
        [TestCase(1, false)]
        public void SignalAndRelaySecureAtAcknowledgement(int offset, bool meets)
        {
            foreach (bool step in new[] { false, true })
            foreach (bool relay in new[] { false, true })
            {
                var night = new TitanicAttempt();
                if (relay)
                {
                    Elapse(night, 315 + offset, step);
                    Assert.AreEqual(meets, night.Relay());
                }
                else
                {
                    Assert.IsTrue(night.OfferSignal());
                    Elapse(night, 340 + offset, step);
                    Assert.AreEqual(meets, night.AnswerSignal());
                }
                Assert.AreEqual(360 + offset, night.Seconds);
                Assert.AreEqual(meets, night.MeetingSecured);
                Assert.AreEqual(meets, night.AlfAtLanding);
                Assert.AreEqual(!meets, night.AdaAtFoot);
                Assert.IsFalse(night.Reunited);
                Elapse(night, 19, step);
                Assert.IsFalse(night.Reunited);
                Assert.AreEqual(meets ? 360 + offset : 370, night.ClimbStart);
                night.Advance(1);
                Assert.AreEqual(meets, night.Reunited);
                Assert.IsFalse(night.AlfAtLanding);
                night.Ascend();
                Assert.AreEqual(meets, night.CanGuide);
            }
        }

        [TestCase(329, true)]
        [TestCase(330, true)]
        [TestCase(331, false)]
        public void ReportRequiresArrivalAndReplacesTheScheduledClimb(int start, bool meets)
        {
            foreach (bool step in new[] { false, true })
            {
                var night = new TitanicAttempt();
                Elapse(night, 20, step);
                Assert.IsTrue(night.AskToWait());
                Elapse(night, start - 30, step);
                Assert.AreEqual(meets, night.Report());
                Assert.AreEqual(start + 10, night.Seconds);
                Assert.AreEqual(meets, night.MeetingSecured);
                Assert.IsFalse(night.AdaAtFoot);
                Elapse(night, 19, step);
                Assert.IsFalse(night.Reunited);
                night.Advance(1);
                Assert.AreEqual(meets, night.Reunited);
                night.Advance(30);
                Assert.AreEqual(start + 10, night.ClimbStart);
                night.Ascend();
                Assert.AreEqual(meets, night.CanGuide);
            }
        }

        [Test]
        public void AbsentArrangementsCostTimeAndCompletedOnesCannotBeChargedTwice()
        {
            var night = new TitanicAttempt();
            Assert.IsFalse(night.AnswerSignal());
            Assert.IsFalse(night.Report());
            Assert.AreEqual(20, night.Seconds);
            Assert.IsTrue(night.AskToWait());
            Assert.IsFalse(night.AskToWait());
            Assert.IsTrue(night.OfferSignal());
            Assert.IsFalse(night.OfferSignal());
            Assert.IsTrue(night.AnswerSignal());
            Assert.IsFalse(night.Report() || night.Relay() || night.AnswerSignal());
            Assert.AreEqual(50, night.Seconds);
            night.Ascend();
            Assert.IsTrue(night.Reunited);
        }

        [Test]
        public void ASecondCallCannotReplaceAnAlreadyLateClimb()
        {
            var night = new TitanicAttempt();
            night.OfferSignal();
            night.AskToWait();
            night.Advance(311);
            Assert.IsFalse(night.Report());
            Assert.IsTrue(night.AlfAtLanding);
            Assert.IsFalse(night.AnswerSignal());
            Assert.AreEqual(351, night.Seconds);
            Assert.AreEqual(341, night.ClimbStart);
            night.Ascend();
            Assert.IsFalse(night.Reunited);
        }

        [Test]
        public void ADelayedReturnCannotRetrieveAdaAfterThePartyMoves()
        {
            var night = new TitanicAttempt();
            night.Ascend();
            night.Advance(91);
            Assert.IsTrue(night.InviteWitness());
            Assert.IsFalse(night.BringWitness());
            Assert.AreEqual(111, night.Seconds);
            Assert.IsFalse(night.WitnessHere || night.GuideAda());
            Assert.IsFalse(night.InviteWitness() || night.BringWitness());
            Assert.AreEqual(111, night.Seconds);
        }

        [TestCase(49, true)]
        [TestCase(50, true)]
        [TestCase(51, false)]
        public void ASeparatedAdaNeedsTheWitnessBackAtTheEntrance(int start, bool boards)
        {
            foreach (bool step in new[] { false, true })
            {
                var night = new TitanicAttempt();
                night.Ascend();
                Assert.IsFalse(night.BringWitness());
                Elapse(night, start + 10, step);
                Assert.IsTrue(night.InviteWitness());
                Assert.IsFalse(night.InviteWitness());
                Assert.IsFalse(night.WitnessHere || night.GuideAda());
                Assert.AreEqual(start + 20, night.Seconds);
                Assert.IsTrue(night.BringWitness());
                Assert.IsTrue(night.WitnessHere);
                Assert.IsFalse(night.BringWitness());
                Assert.AreEqual(start + 30, night.Seconds);
                if (step)
                    for (int i = 0; i < 30; i++) Assert.IsTrue(night.GuideFor(1));
                else
                    Assert.IsTrue(night.GuideAda());
                Assert.AreEqual(start + 60, night.Seconds);
                Assert.AreEqual(boards, night.AdaBoarded);
                Assert.IsFalse(night.Resolved);
                Elapse(night, 360 - night.Seconds, step);
                Assert.AreEqual(boards, night.CanAccept);
            }
        }

        [TestCase(4, 20)]
        [TestCase(10, 20)]
        [TestCase(17, 27)]
        public void WitnessReturnCountsWalkedTimeAndKeepsDetours(int walked, int arrival)
        {
            var night = new TitanicAttempt();
            night.Ascend();
            Assert.IsTrue(night.InviteWitness());
            night.Advance(walked);
            Assert.IsFalse(night.CanGuide);
            Assert.IsTrue(night.BringWitness());
            Assert.AreEqual(arrival, night.Seconds);
            night.Resolve();
            Assert.IsFalse(night.AdaBoarded);
        }

        [TestCase(0, true)]
        [TestCase(1, false)]
        [TestCase(90, false)]
        public void InterruptedGuideCostsOnlyRemainingWorkPlusTimeAway(int detour, bool boards)
        {
            var night = ReunitedOnDeck();
            night.Advance(80);
            Assert.IsFalse(night.GuideFor(0));
            Assert.IsTrue(night.GuideFor(11));
            Assert.AreEqual(11, night.GuideProgress);
            Assert.IsFalse(night.AdaBoarded || night.Guided);
            night.Advance(detour);
            Assert.IsTrue(night.CanGuide);
            Assert.IsTrue(night.GuideAda());
            Assert.AreEqual(110 + detour, night.Seconds);
            Assert.AreEqual(30, night.GuideProgress);
            Assert.AreEqual(boards, night.AdaBoarded);
        }

        [Test]
        public void UnfinishedGuideStopsAtDeckEnd()
        {
            var night = ReunitedOnDeck();
            Assert.IsTrue(night.GuideFor(1));
            night.Advance(358);
            Assert.IsTrue(night.GuideAda());
            Assert.IsTrue(night.Resolved);
            Assert.AreEqual(2, night.GuideProgress);
            Assert.IsFalse(night.Guided || night.AdaBoarded || night.CanAccept);
            Assert.IsFalse(night.GuideAda());
            Assert.AreEqual(2, night.GuideProgress);
        }

        [TestCase(79, true)]
        [TestCase(80, true)]
        [TestCase(81, false)]
        [TestCase(110, false)]
        public void CrossingCostsThirtyOnceAndArrivalDecidesBoarding(int start, bool received)
        {
            foreach (bool step in new[] { false, true })
            {
                var attempt = ReunitedOnDeck(step);
                Elapse(attempt, start, step);

                Assert.IsTrue(attempt.CanGuide);
                Assert.IsTrue(attempt.GuideAda());
                Assert.IsTrue(attempt.Guided);
                Assert.AreEqual(start + 30, attempt.Seconds);
                Assert.AreEqual(received, attempt.AdaBoarded);
                Assert.IsFalse(attempt.CanGuide);
                Assert.IsFalse(attempt.GuideAda());
                Assert.AreEqual(start + 30, attempt.Seconds);
                Assert.IsFalse(attempt.CanAccept);

                if (step)
                    for (int i = start + 30; i < 360; i++) attempt.Advance(1);
                else
                    Assert.IsTrue(attempt.Resolve());

                Assert.IsTrue(attempt.Resolved);
                Assert.IsFalse(attempt.Resolve());
                Assert.IsFalse(attempt.GuideAda());
                attempt.Advance(int.MaxValue);
                Assert.AreEqual(360, attempt.Seconds);
                Assert.AreEqual(received, attempt.AdaBoarded);
                Assert.AreEqual(received, attempt.CanAccept);
            }
        }

        [Test]
        public void WithoutAGuideThePartyLeavesAndRetryStartsFresh()
        {
            var missed = ReunitedOnDeck();
            missed.Advance(111);
            Assert.IsFalse(missed.CanGuide);
            Assert.IsFalse(missed.GuideAda());
            Assert.AreEqual(111, missed.Seconds);
            missed.Advance(int.MaxValue);
            Assert.AreEqual(360, missed.Seconds);
            Assert.IsTrue(missed.Resolved);
            Assert.IsFalse(missed.CanAccept || missed.Guided || missed.AdaBoarded);

            var saved = new TitanicAttempt();
            saved.Ascend();
            saved.InviteWitness();
            saved.BringWitness();
            Assert.IsTrue(saved.GuideAda());
            Assert.IsTrue(saved.Resolve());
            Assert.IsTrue(saved.CanAccept);
            var retry = new TitanicAttempt();
            retry.Advance(0);
            Assert.Throws<ArgumentOutOfRangeException>(() => retry.Advance(-1));
            Assert.AreEqual(0, retry.Seconds);
            Assert.IsTrue(retry.AdaAtFoot && retry.AlfAtLanding);
            Assert.AreEqual(-1, retry.ClimbStart);
            Assert.IsFalse(retry.SignalOffered || retry.WaitPromised || retry.MeetingSecured || retry.Reunited);
            Assert.IsFalse(retry.WitnessInvited || retry.WitnessHere || retry.CanGuide || retry.OnDeck);
            Assert.AreEqual(0, retry.GuideProgress);
            Assert.IsFalse(retry.Guided || retry.AdaBoarded || retry.Resolved || retry.CanAccept);
            retry.Advance(480);
            Assert.IsTrue(retry.Resolve());
            Assert.IsFalse(retry.CanAccept);
            Assert.IsTrue(saved.CanAccept);
        }
    }
}
