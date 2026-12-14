namespace Bulls_and_Cows.Optimization;

// за 3 и 4 цифри: взима следващото предположение от таблица, подготвена предварително от TreeBuilder, вдъхновена от:
// Тецуро Танака, "An Optimal MOO Strategy" (1996) - таблицата се създава от TreeBuilder проекта
public class TanakaInspiredOptimizer : GuessOptimizer
{
    protected override string FindBestGuessCore(IReadOnlyList<string> possibleNumbers, IReadOnlyList<string> allNumbers, string history)
    {
        Dictionary<string, string> tree = possibleNumbers[0].Length == 3 ? TanakaTree.ThreeDigits : TanakaTree.FourDigits;

        return tree.GetValueOrDefault(history, possibleNumbers[0]); // историята е ключът; ако липсва в таблицата, се предлага първият кандидат
    }
}
