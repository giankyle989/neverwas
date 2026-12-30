namespace Neverwas.Simulation
{
    public enum LetterOutcome { Waiting, Dispatched, Returned }

    public sealed class LetterAttempt
    {
        public LetterOutcome Outcome { get; private set; }

        public bool Decide(LetterOutcome choice)
        {
            if (Outcome != LetterOutcome.Waiting ||
                (choice != LetterOutcome.Dispatched && choice != LetterOutcome.Returned)) return false;
            Outcome = choice;
            return true;
        }
    }
}
