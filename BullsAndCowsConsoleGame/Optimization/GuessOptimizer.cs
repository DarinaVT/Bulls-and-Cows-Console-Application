using Bulls_and_Cows.Optimization.Contracts;

namespace Bulls_and_Cows.Optimization;

public abstract class GuessOptimizer : IGuessOptimizer
{
    public string FindBestGuess(IReadOnlyList<string> possibleNumbers, IReadOnlyList<string> allNumbers, string history)
    {
        if (possibleNumbers.Count <= 2) // при един или двама кандидати най-добре е да се опита първият
        {
            return possibleNumbers[0];
        }

        return FindBestGuessCore(possibleNumbers, allNumbers, history);
    }

    protected abstract string FindBestGuessCore(IReadOnlyList<string> possibleNumbers, IReadOnlyList<string> allNumbers, string history);

    // преброява колко от кандидатите попадат във всяка (бикове, крави) група за даденото предположение
    protected static void FillGroups(CodedNumber guess, CodedNumber[] candidates, int length, int[] groups)
    {
        Array.Clear(groups);

        foreach (CodedNumber candidate in candidates)
        {
            (int bulls, int cows) = candidate.Compare(guess);
            groups[bulls * (length + 1) + cows]++;
        }
    }
}
