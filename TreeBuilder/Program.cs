using Bulls_and_Cows;
using Bulls_and_Cows.Optimization;

// построява таблицата с ходове за 3 или 4 цифри
// използване: TreeBuilder <цифри> <ширина> <папка за изход>
int length = int.Parse(args[0]);
int width = int.Parse(args[1]); // колко от най-добрите предположения се пробват във всяка ситуация

// всички възможни числа и кодираните им форми
new NumbersGenerator().TryGenerateNumbers(length, out List<string> numbers);
CodedNumber[] codes = CodedNumber.Encode(numbers);

// отговорът се пази като бикове * 5 + крави; това е различен ключ за всяка двойка, докато и двете са под 5 (до 4 цифри)
int win = length * 5; // отговорът, когато числото е познато

// отговорите се пресмятат предварително: answers[предположение][тайно число]
byte[][] answers = codes.Select(guess => codes.Select(secret =>
{
    (int bulls, int cows) = secret.Compare(guess);
    return (byte)(bulls * 5 + cows);
}).ToArray()).ToArray();

var solved = new Dictionary<string, (int total, int guess)>(); // вече решени ситуации: общ брой ходове и най-добро предположение
var table = new List<string>(); // редовете на изходната таблица

int totalGuesses = Solve(Enumerable.Range(0, numbers.Count).ToList()); // решава всички числа
Write(Enumerable.Range(0, numbers.Count).ToList(), ""); // записва ходовете в таблицата
Save(); // записва таблицата във файл
Console.WriteLine($"{length} digits: total {totalGuesses}, average {(double)totalGuesses / numbers.Count:F4}");

// най-малкият възможен сбор от ходовете за всички кандидати, ако всеки от тях е тайното число по веднъж
int Solve(List<int> candidates)
{
    int count = candidates.Count;
    if (count <= 2)
    {
        return 2 * count - 1; // един кандидат: 1 ход; двама: 1 + 2 = 3 хода
    }
    string key = string.Join(",", candidates); // ключ за ситуацията: индексите на кандидатите
    if (solved.TryGetValue(key, out var known))
    {
        return known.total; // ситуацията вече е решена
    }

    (int total, int guess) best = (int.MaxValue, 0); // най-добрият резултат за тази ситуация

    foreach (int guess in MostPromising(candidates)) // пробват се само най-добрите предположения
    {
        // групи кандидати по отговор, без групата на победата
        List<List<int>> groups = Split(candidates, guess).Where(g => g.Key != win).Select(g => g.ToList()).ToList();

        // начална (оптимистична) оценка: по един ход за всеки кандидат и най-малкия възможен брой ходове за всяка група
        int total = count + groups.Sum(group => 2 * group.Count - 1);
        foreach (var group in groups)
        {
            if (total >= best.total)
            {
                break; // вече не е по-добро от най-добрия намерен резултат
            }
            total += Solve(group) - (2 * group.Count - 1); // заменя оценката за групата с точния ѝ резултат
        }

        if (total < best.total)
        {
            best = (total, guess); // запомня се по-доброто предположение
        }
        if (total == 2 * count - 1)
        {
            break; // това е най-малкият възможен резултат, по-добър няма
        }
    }
    solved[key] = best;
    return best.total;
}

// подрежда предположенията по оценка и връща най-добрите width от тях
IEnumerable<int> MostPromising(List<int> candidates)
{
    var scored = new List<(double score, string sizes, int guess)>();
    int[] sizes = new int[25]; // колко кандидати има за всеки отговор (0..24)

    for (int guess = 0; guess < numbers.Count; guess++)
    {
        Array.Clear(sizes);
        foreach (int candidate in candidates) sizes[answers[guess][candidate]]++;
        if (sizes.Contains(candidates.Count) && sizes[win] == 0)
        {
            continue; // всички кандидати са в една група и няма победа, предположението не помага
        }

        // оценка: сбор от оценките на непразните групи, без победата (по-малка е по-добре)
        double score = 0;
        for (int answer = 0; answer < sizes.Length; answer++)
        {
            if (answer != win && sizes[answer] > 0) score += Estimate(sizes[answer]);
        }

        scored.Add((score, string.Join(",", sizes.Where(size => size > 0).Order()), guess)); // sizes е размерите на групите като низ
    }

    // предположения с еднакви размери на групите са равностойни, затова остава по едно от тях
    return scored.OrderBy(s => s.score).ThenBy(s => s.guess).DistinctBy(s => s.sizes).Take(width).Select(s => s.guess);
}

// груба оценка на броя ходове за група с такъв размер
double Estimate(int size) => size <= 2 ? 2 * size - 1 : size * (1.2 + Math.Log(size, 7));

// групира кандидатите по отговора на предположението
IEnumerable<IGrouping<int, int>> Split(List<int> candidates, int guess) =>
    candidates.GroupBy(candidate => (int)answers[guess][candidate]).OrderBy(group => group.Key);

// обхожда решението и записва ход за всяка ситуация с поне 3 кандидата
// history е историята на отговорите, например "01 10 "
void Write(List<int> candidates, string history)
{
    if (candidates.Count <= 2)
    {
        return; // за един или двама кандидати не е нужен запис
    }
    int guess = solved[string.Join(",", candidates)].guess; // най-доброто предположение за ситуацията
    table.Add($"        {{ \"{history}\", \"{numbers[guess]}\" }},"); // ред за таблицата

    foreach (var group in Split(candidates, guess))
    {
        if (group.Key != win)
        {
            Write(group.ToList(), $"{history}{group.Key / 5}{group.Key % 5} "); // добавя отговора към историята
        }
    }
}

// записва таблицата като C# файл
void Save()
{
    string name = length == 3 ? "ThreeDigits" : "FourDigits"; // име на речника във файла
    File.WriteAllText(Path.Combine(args[2], $"TanakaTree{length}.cs"), $$"""
        namespace Bulls_and_Cows.Optimization;
        // генерирано дърво за оптимизация на предположенията, вдъхновено от алгоритъма на Танака
        internal static partial class TanakaTree
        {
            public static readonly Dictionary<string, string> {{name}} = new()
            {
        {{string.Join("\n", table)}}
            };
        }

        """);
}