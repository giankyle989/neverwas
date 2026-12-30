using Neverwas.Simulation;
using NUnit.Framework;

namespace Neverwas.Tests
{
    public sealed class LetterAttemptTests
    {
        [TestCase(LetterOutcome.Dispatched, LetterOutcome.Returned)]
        [TestCase(LetterOutcome.Returned, LetterOutcome.Dispatched)]
        public void DecideOnceThenRetry(LetterOutcome first, LetterOutcome other)
        {
            var attempt = new LetterAttempt();
            Assert.AreEqual(LetterOutcome.Waiting, attempt.Outcome);
            Assert.IsFalse(attempt.Decide(LetterOutcome.Waiting));
            Assert.IsTrue(attempt.Decide(first));
            Assert.IsFalse(attempt.Decide(first));
            Assert.IsFalse(attempt.Decide(other));
            Assert.AreEqual(first, attempt.Outcome);

            var retry = new LetterAttempt();
            Assert.AreEqual(LetterOutcome.Waiting, retry.Outcome);
            Assert.IsTrue(retry.Decide(other));
            Assert.AreEqual(other, retry.Outcome);
        }
    }
}
