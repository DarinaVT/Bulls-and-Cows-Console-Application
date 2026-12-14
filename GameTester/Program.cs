using Bulls_and_Cows;
using Bulls_and_Cows.Optimization;

// очаквани резултати за всички възможни числа: дължина -> (общ брой ходове, най-много ходове)
var expected = new Dictionary<int, (int total, int max)>
{
    [1] = (45, 9),
    [2] = (391, 6),
    [3] = (3153, 7),
    [4] = (23302, 7),
};

bool allPassed = true;

foreach (var (n, (expectedTotal, expectedMax)) in expected)
{
    new NumbersGenerator().TryGenerateNumbers(n, out List<string> numbers);
    int total = 0, max = 0;

    foreach (string secret in numbers)
    {
        var logic = new BullsAndCowsLogic(numbers, new GuessOptimizerFactory().CreateGuessOptimizer(n));
        string guess = logic.FirstGuess();
        int moves = 1;

        while (guess != secret)
        {
            // отговорът, който би дал играчът, ако е намислил secret
            (int bulls, int cows) = new CodedNumber(secret).Compare(new CodedNumber(guess));
            guess = logic.Guess(bulls, cows) ?? throw new Exception($"No candidates left for {secret}");
            moves++;
        }

        total += moves;
        max = Math.Max(max, moves);
    }

    bool passed = total == expectedTotal && max == expectedMax;
    allPassed &= passed;
    Console.WriteLine($"{n} digits: total {total} (expected {expectedTotal}), max {max} (expected {expectedMax}), average {(double)total / numbers.Count:F4} - {(passed ? "PASS" : "FAIL")}");
}

Console.WriteLine(allPassed ? "All tests passed." : "Some tests failed.");