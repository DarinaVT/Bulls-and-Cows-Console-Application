using Bulls_and_Cows.ConsoleMethods.Contracts;
using Bulls_and_Cows.Contracts;
using Bulls_and_Cows.Optimization;

namespace Bulls_and_Cows;

public class Gameplay : IGameplay
{
    private readonly INumbersGenerator _generator;
    private readonly IGameplayInput _input;

    public Gameplay(INumbersGenerator generator, IGameplayInput input)
    {
        _generator = generator;
        _input = input;
    }

    public string Play() //основната механика на играта
    {
        int maxLength = _generator.MaxLength; // получаване на максималната дължина на числата, които могат да бъдат генерирани
        int numLength = _input.GetNumberLength($"Enter the length of the numbers you want to play with (1-{maxLength}): ", maxLength);

        if (!_generator.TryGenerateNumbers(numLength, out List<string> numbers))
        {
            return $"Invalid number length. Please enter a number between 1 and {maxLength}.";
        }

        IBullsAndCowsLogic gameLogic = new BullsAndCowsLogic(numbers, new GuessOptimizerFactory().CreateGuessOptimizer(numLength)); //логиката на играта

        string guess = gameLogic.FirstGuess(); // първото предположение на програмата

        while (true)
        {
            (int bulls, int cows) = ReadAnswer(numLength, guess);

            if (bulls == numLength) // проверява се дали програмата е познала числото
            {
                return $"Game over, I know your number!\nIt is {guess}.";
            }

            string? nextGuess = gameLogic.Guess(bulls, cows); // следващо предположение на програмата на база на биковете и кравите

            if (nextGuess == null) // ако няма подходящо число, значи играчът е въвел грешни данни
            {
                return "There is no suitable number left in my database, are you sure you didn't mislead me at some point?";
            }

            guess = nextGuess;
        }
    }

    private (int bulls, int cows) ReadAnswer(int numLength, string guess)
    {
        string errorMessage = "";

        while (true)
        {
            int bulls = _input.ReadNumber($"{errorMessage}My guess: {guess}\nHow many bulls did I get?: ", numLength);

            if (bulls == numLength) // при n бика кравите са 0, затова не се питат
            {
                return (bulls, 0);
            }

            int cows = _input.ReadNumber("How many cows did I get?: ", numLength);

            if (IsPossibleAnswer(bulls, cows, numLength)) // проверява дали комбинацията от бикове и крави е възможна
            {
                return (bulls, cows);
            }

            errorMessage = "That combination of bulls and cows is not possible, please enter your answer again.\n";
        }
    }

    private static bool IsPossibleAnswer(int bulls, int cows, int numLength)
    {
        if (bulls + cows > numLength) // не може да има повече съвпадения, отколкото цифри
        {
            return false;
        }
        if (bulls == numLength - 1 && cows == 1) // n−1 бика и 1 крава е невъзможно: последната цифра не може да е на чуждо място
        {
            return false;
        }

        int minimumMatches = Math.Max(0, 2 * numLength - 10); // минималният брой съвпадения, които могат да се получат при дадена дължина на числото

        if (bulls + cows < minimumMatches) // две числа с n цифри от 10 имат поне 2n−10 общи цифри (принцип на Дирихле)
        {
            return false;
        }

        return true;
    }
}
