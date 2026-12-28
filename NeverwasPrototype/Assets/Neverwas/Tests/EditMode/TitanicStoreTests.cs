using System;
using System.IO;
using Neverwas.Simulation;
using NUnit.Framework;

namespace Neverwas.Tests
{
    public sealed class TitanicStoreTests
    {
        string folder;
        string Record => Path.Combine(folder, "titanic.v1");

        [SetUp]
        public void Begin()
        {
            folder = Path.Combine(Path.GetTempPath(), "neverwas-titanic-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
        }

        [TearDown]
        public void Finish() => Directory.Delete(folder, true);

        static TitanicAttempt AdaOnly()
        {
            var night = new TitanicAttempt();
            night.Ascend();
            night.InviteWitness();
            night.BringWitness();
            night.GuideAda();
            night.Resolve();
            return night;
        }

        static TitanicAttempt IvyAndGeorge()
        {
            var night = new TitanicAttempt();
            night.RequestEscort();
            night.CallDoor(0);
            night.CallDoor(1);
            night.Ascend();
            night.AssistIvy();
            night.Advance(180 - night.Seconds);
            night.CollectOrder(Relief.Steward);
            night.BringRelief();
            night.Handover();
            night.Resolve();
            return night;
        }

        // A fixed file independent of the current writer protects the v1 field names and order.
        [Test]
        public void IvyCanBoardEvenWhenSheWentUpWithoutAnEscort()
        {
            const string saved = "Ellis Ward=True\nAlf Finch=True\nAda Finch=False\nIvy Bell=True\nGeorge Reed=False\n" +
                "Reunited=False\nIvyAssisted=False\nIvyEscort=None\nGeorgeRelief=None";
            File.WriteAllText(Record, saved);
            var reopened = new TitanicStore(folder);
            Assert.IsFalse(reopened.Unreadable);
            var result = reopened.Accepted;
            Assert.IsTrue(result.Ellis && result.Alf && result.Ivy);
            Assert.IsFalse(result.Ada || result.George || result.Reunited || result.IvyAssisted);
            Assert.IsFalse(reopened.Accept(AdaOnly()));
            Assert.AreEqual(saved, File.ReadAllText(Record));
        }

        [Test]
        public void NoWriteForUnfinishedNightCancelledDecisionOrThreeLosses()
        {
            var store = new TitanicStore(folder);
            var night = new TitanicAttempt();
            night.Ascend();
            night.Resolve();
            Assert.IsFalse(store.Accept(night));
            night = new TitanicAttempt();
            night.Relay();
            night.Ascend();
            night.GuideAda();
            Assert.IsTrue(night.AdaBoarded);
            Assert.IsFalse(store.Accept(night));
            night.Resolve();
            Assert.IsTrue(night.CanAccept);
            Assert.IsNull(new TitanicStore(folder).Accepted);
            Assert.IsEmpty(Directory.GetFileSystemEntries(folder));
        }

        [Test]
        public void T11_ReopenOppositeReplayAndStaleWriterPreserveFirstNight()
        {
            var original = new TitanicStore(folder);
            var stale = new TitanicStore(folder);
            Assert.IsTrue(original.Accept(IvyAndGeorge()));
            var bytes = File.ReadAllBytes(Record);
            var other = AdaOnly();
            Assert.IsTrue(other.CanAccept);
            Assert.IsFalse(original.Accept(other));
            Assert.IsFalse(stale.Accept(other));
            var replay = new TitanicStore(folder);
            Assert.IsFalse(replay.Accept(other));
            var result = new TitanicStore(folder).Accepted;
            Assert.IsTrue(result.Ellis && result.Alf && result.Ivy && result.George);
            Assert.IsFalse(result.Ada || result.Reunited);
            Assert.IsTrue(result.IvyAssisted);
            Assert.AreEqual(Escort.George, result.IvyEscort);
            Assert.AreEqual(Relief.Steward, result.GeorgeRelief);
            CollectionAssert.AreEqual(bytes, File.ReadAllBytes(Record));
            CollectionAssert.AreEquivalent(new[] { Record }, Directory.GetFiles(folder));
        }

        [Test]
        public void BothStairSuccessesAndLatePersonalReliefDoNotImplySurvival()
        {
            var night = new TitanicAttempt();
            night.Relay();
            night.EscortIvy();
            night.GuideAda();
            night.Advance(221 - night.Seconds);
            night.CollectOrder(Relief.Ellis);
            night.BringRelief();
            night.Handover();
            night.Resolve();
            Assert.IsTrue(new TitanicStore(folder).Accept(night));
            var result = new TitanicStore(folder).Accepted;
            Assert.IsTrue(result.Reunited && result.IvyAssisted && result.Ada);
            Assert.IsFalse(result.Ivy || result.George);
            Assert.AreEqual(Escort.Ellis, result.IvyEscort);
            Assert.AreEqual(Relief.Ellis, result.GeorgeRelief);
        }

        [Test]
        public void T12_FailureAtFinalMoveKeepsDecisionAndRetrySavesSameNight()
        {
            var store = new TitanicStore(folder);
            var night = AdaOnly();
            Directory.CreateDirectory(Record);
            Assert.IsFalse(store.Accept(night));
            Assert.IsNull(store.Accepted);
            Assert.IsFalse(store.Unreadable);
            Assert.IsEmpty(Directory.GetFiles(folder));
            Assert.IsTrue(night.CanAccept && night.AdaBoarded);
            Directory.Delete(Record);
            Assert.IsTrue(store.Accept(night));
            var result = new TitanicStore(folder).Accepted;
            Assert.IsTrue(result.Ada && result.Ellis && result.Alf);
            Assert.IsFalse(result.Ivy || result.George || result.Reunited || result.IvyAssisted);
            Assert.AreEqual(Escort.None, result.IvyEscort);
            Assert.AreEqual(Relief.None, result.GeorgeRelief);
        }

        [TestCase("Alf Finch=True", "Alf Finch=False")]
        [TestCase("Ivy Bell=False", "Unknown=False")]
        [TestCase("Ada Finch=True", "Ada Finch=False")]
        [TestCase("George Reed=False", "George Reed=True")]
        [TestCase("IvyAssisted=False", "IvyAssisted=True")]
        [TestCase("GeorgeRelief=None", "GeorgeRelief=9")]
        [TestCase("IvyEscort=None", "")]
        public void CorruptOrIneligibleRecordCannotBeReplaced(string before, string after)
        {
            Assert.IsTrue(new TitanicStore(folder).Accept(AdaOnly()));
            string valid = File.ReadAllText(Record);
            string broken = valid.Replace(before, after);
            Assert.AreNotEqual(valid, broken);
            File.WriteAllText(Record, broken);
            var store = new TitanicStore(folder);
            Assert.IsTrue(store.Unreadable);
            Assert.IsNull(store.Accepted);
            Assert.IsFalse(store.Accept(IvyAndGeorge()));
            Assert.AreEqual(broken, File.ReadAllText(Record));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void LondonAndTitanicReopenIndependently(bool londonFirst)
        {
            if (londonFirst) Assert.IsTrue(new ProfileStore(folder).Accept("Will and Joan"));
            var ship = new TitanicStore(folder);
            Assert.IsNull(ship.Accepted);
            Assert.IsTrue(ship.Accept(AdaOnly()));
            if (!londonFirst) Assert.IsTrue(new ProfileStore(folder).Accept("Will and Joan"));
            Assert.AreEqual("Will and Joan", new ProfileStore(folder).Accepted);
            Assert.IsTrue(new TitanicStore(folder).Accepted.Ada);
        }
    }
}
