using Bulls_and_Cows.Optimization.Contracts;

namespace Bulls_and_Cows.Optimization;

public class GuessOptimizerFactory
{
    public IGuessOptimizer CreateGuessOptimizer(int numberLength) // връща оптимизатор според дължината на числото
    {
        return numberLength switch
        {
            3 or 4 => new TanakaInspiredOptimizer(), // за 3- и 4-цифрени числа
            _ => new EntropyOptimizer() // за останалите възможни (1, 2, 5, 6)
        };
    }
}
