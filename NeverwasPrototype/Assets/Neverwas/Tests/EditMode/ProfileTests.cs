using NUnit.Framework;
using System;
using System.IO;

namespace Neverwas.Tests
{
    public class ProfileTests
    {
        string root;
        [SetUp]
        public void Begin()
        {
            root = Path.Combine(Path.GetTempPath(),"neverwas-test-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
        }

        [Test]
        public void T11_RejectEmptyAndPreserveFirstConfirmation()
        {
            var first = new ProfileStore(root);
            Assert.IsNull(first.Accepted);
            Assert.IsFalse(first.Accept(""));
            Assert.IsTrue(first.Accept("Nell"));
            Assert.IsFalse(first.Accept("Will and Joan"));
            var replay = new ProfileStore(root);
            Assert.AreEqual("Nell",replay.Accepted);
            Assert.IsFalse(replay.Accept("Nell, Will and Joan"));
            Assert.AreEqual("Nell", new ProfileStore(root).Accepted);
        }

        [Test]
        public void T12_FailedWriteDoesNotClaimAnOutcomeAndCanRetry()
        {
            string obstacle = Path.Combine(root,"unavailable");
            File.WriteAllText(obstacle,"occupied");
            var first = new ProfileStore(obstacle);
            Assert.IsFalse(first.Accept("Will and Joan"));
            Assert.IsNull(first.Accepted);
            Assert.AreEqual("occupied",File.ReadAllText(obstacle));
            File.Delete(obstacle);
            Assert.IsTrue(first.Accept("Will and Joan"));
            Assert.AreEqual("Will and Joan",new ProfileStore(obstacle).Accepted);
        }

        [Test]
        public void T11_VisitDoesNotInheritOrReplaceOtherVisitsOrDefaultProfile()
        {
            Assert.AreEqual(root, ProfileStore.VisitFolder(root, null));
            Assert.IsTrue(new ProfileStore(root).Accept("Will and Joan"));
            string id = Guid.NewGuid().ToString("N");
            var visit = new ProfileStore(ProfileStore.VisitFolder(root, id));
            Assert.IsNull(visit.Accepted);
            visit.Options.muted = true;
            Assert.IsTrue(visit.SavePreferences());
            Assert.IsTrue(visit.Accept("Nell"));
            Assert.AreEqual("Nell", new ProfileStore(ProfileStore.VisitFolder(root, id)).Accepted);
            var other = new ProfileStore(ProfileStore.VisitFolder(root, Guid.NewGuid().ToString("N")));
            Assert.IsNull(other.Accepted);
            Assert.IsFalse(other.Options.muted);
            Assert.AreEqual("Will and Joan", new ProfileStore(root).Accepted);
            Assert.Throws<FormatException>(() => ProfileStore.VisitFolder(root, "../"));
        }

        [Test]
        public void T12_UnknownRecordRemainsIntact()
        {
            var record = Path.Combine(root,"what-we-owe.v1");
            File.WriteAllText(record,"unrecognized");
            var broken = new ProfileStore(root);
            Assert.IsTrue(broken.Unreadable);
            Assert.IsFalse(broken.Accept("Nell"));
            Assert.AreEqual("unrecognized",File.ReadAllText(record));
        }

        [TearDown]
        public void Finish() => Directory.Delete(root,true);
    }
}
