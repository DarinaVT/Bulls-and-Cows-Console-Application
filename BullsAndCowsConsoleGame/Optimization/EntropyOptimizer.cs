namespace Bulls_and_Cows.Optimization;

// използва се за 1, 2, 5 и 6 цифри. Избира предположението, чийто отговор се очаква да даде най-много информация (най-голяма ентропия)
// за да е бърз, проверява само част от предположенията: възможни тайни числа и някои невъзможни, които понякога разделят кандидатите по-добре
public class EntropyOptimizer : GuessOptimizer
{
    private const int CandidateGuesses = 1000; // най-много възможни тайни числа, които се разглеждат като предположения
    private const int ProbeGuesses = 500; // най-много числа от цялото пространство, които се разглеждат като предположения
    private const int SampleSize = 1000; // колко кандидати се ползват за бързата първа оценка
    private const int Finalists = 40; // колко от най-добрите се оценяват точно върху всички кандидати

    protected override string FindBestGuessCore(IReadOnlyList<string> possibleNumbers, IReadOnlyList<string> allNumbers, string history)
    {
        int length = possibleNumbers[0].Length;
        CodedNumber[] candidates = CodedNumber.Encode(possibleNumbers); // кодирани за бързо сравнение
        var candidateSet = new HashSet<string>(possibleNumbers); // за бърза проверка дали предположението може да е тайното число

        IEnumerable<string> pool; // предположенията, от които се избира

        if (possibleNumbers.Count == allNumbers.Count)
        {
            pool = OpeningGuesses(length); // първи ход: има само няколко различни варианта
        }
        else
        {
            // ограничен набор от предположения, за да не се преглеждат всички числа
            pool = Spread(possibleNumbers, CandidateGuesses)
                .Concat(Spread(allNumbers, ProbeGuesses))
                .Distinct();

            // първо груба и бърза оценка върху извадка, после остават само финалистите
            CodedNumber[] sample = CodedNumber.Encode(Spread(possibleNumbers, SampleSize).ToList());
            pool = pool
                .OrderBy(guess => Score(guess, sample, length, candidateSet))
                .Take(Finalists)
                .ToList();
        }

        // точната оценка върху всички кандидати; избира се най-малката
        return pool.MinBy(guess => Score(guess, candidates, length, candidateSet))!;
    }

    // оценка на предположение: по-малката е по-добра
    private double Score(string guess, CodedNumber[] candidates, int length, HashSet<string> candidateSet)
    {
        // колко кандидати дават всеки отговор (бикове, крави)
        int[] groups = new int[(length + 1) * (length + 1)];
        FillGroups(new CodedNumber(guess), candidates, length, groups);

        int winningGroup = length * (length + 1); // отговорът, когато числото е познато
        double remaining = 0; // сума от g * log2(g) по всички групи

        for (int i = 0; i < groups.Length; i++)
        {
            if (i == winningGroup || groups[i] == 0)
            {
                continue; // победата и празните групи не оставят неизвестни битове
            }

            remaining += groups[i] * Math.Log2(groups[i]);
        }

        // очакван брой неизвестни битове след отговора
        double score = remaining / candidates.Length;

        // при равна оценка се предпочита число, което може да спечели веднага
        return candidateSet.Contains(guess) ? score - 1e-9 : score;
    }

    // предположения за първия ход: преди първия отговор всички цифри са равностойни, значение има само къде е нулата, затова вариантите са най-много n
    private static IEnumerable<string> OpeningGuesses(int length)
    {
        const string digits = "123456789";
        yield return digits[..length]; // без нула

        for (int i = 1; i < length; i++)
        {
            yield return digits[..i] + "0" + digits[i..(length - 1)]; // нулата на позиция i
        }
    }

    // връща най-много count числа, взети през равни интервали от списъка, за да се покрие равномерно цялото пространство
    private static IEnumerable<string> Spread(IReadOnlyList<string> numbers, int count)
    {
        int size = Math.Min(count, numbers.Count);

        for (int i = 0; i < size; i++)
        {
            yield return numbers[(int)((long)i * numbers.Count / size)];
        }
    }
}