using Bulls_and_Cows.Contracts;
using Bulls_and_Cows.Optimization;
using Bulls_and_Cows.Optimization.Contracts;

namespace Bulls_and_Cows;

public class BullsAndCowsLogic : IBullsAndCowsLogic // основната логика за играта
{
    private readonly IReadOnlyList<string> _allNumbers; // всяко валидно предположение
    private readonly IGuessOptimizer _optimizer; // чрез него се избира следващото предположение чрез съответния алгоритъм
    private List<string> _possibleNumbers; // числата, които все още са възможни на база историята на биковете и кравите
    private string _lastGuess = ""; // последното направено предположение от програмата
    private string _history = ""; // отговорите на играча досега, например "01 10 "

    public BullsAndCowsLogic(List<string> allNumbers, IGuessOptimizer optimizer)
    {
        _allNumbers = allNumbers;
        _possibleNumbers = allNumbers;
        _optimizer = optimizer;
    }

    public string FirstGuess() // метод за първото предположение на програмата
    {
        _lastGuess = _optimizer.FindBestGuess(_possibleNumbers, _allNumbers, _history); // намира най-доброто първо предположение чрез алгоритъма на оптимизатора
        return _lastGuess;
    }

    public string? Guess(int humanBulls, int humanCows) // метод за следващото предположение на база биковете и кравите
    {
        _history += $"{humanBulls}{humanCows} "; // добавят се биковете и кравите от отговора на играча
        var lastGuess = new CodedNumber(_lastGuess); // последното предположение се обръща в бинарен вид, за да може да се сравни бързо с останалите числа

        // запазва само възможните кандидати, които биха дали същия отговор на последното предположение, защото това са единствените валидни кандидати
        _possibleNumbers = _possibleNumbers
            .Where(number => new CodedNumber(number).Compare(lastGuess) == (humanBulls, humanCows))
            .ToList();

        if (_possibleNumbers.Count == 0) // ако няма възможни кандидати, значи играчът е въвел грешни данни
        {
            return null;
        }

        _lastGuess = _optimizer.FindBestGuess(_possibleNumbers, _allNumbers, _history); // намира най-доброто следващо предположение чрез алгоритъма на оптимизатора
        return _lastGuess;
    }
}
