using Bulls_and_Cows.ConsoleMethods;
using Bulls_and_Cows.ConsoleMethods.Contracts;
using Bulls_and_Cows.Contracts;

namespace Bulls_and_Cows;

public class Game : IGame
{
    private readonly IConsoleManager _consoleManager;
    private readonly INumbersGenerator _generator;
    private readonly IGameplay _gameplay;

    public Game()
    {
        _consoleManager = new ConsoleManager();
        _generator = new NumbersGenerator();
        _gameplay = new Gameplay(_generator, _consoleManager);
    }

    public void Start() // стартира играта
    {
        try
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            _consoleManager.WriteLine("Welcome to Bulls and Cows!");

            while (true)
            {
                string result = _gameplay.Play();

                Console.ForegroundColor = result.StartsWith("Game over") ? ConsoleColor.Green : ConsoleColor.Red; // сменя цвета според резултата от играта
                _consoleManager.WriteLine(result);

                Console.ForegroundColor = ConsoleColor.Yellow;
                if (!AskPlayAgain()) // проверява дали играчът иска да играе отново
                {
                    break;
                }
                ClearScreen();
            }
        }
        finally
        {
            Console.ResetColor();
        }
    }

    // изчиства конзолата; ако това не е възможно (например изходът е пренасочен), просто продължава
    private static void ClearScreen()
    {
        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            // конзолата не може да се изчисти, играта продължава без това
        }
    }

    // пита дали да се играе отново; повтаря въпроса, докато отговорът е "yes" или "no"
    private bool AskPlayAgain()
    {
        while (true)
        {
            _consoleManager.Write("Play again? (yes/no): ");
            string answer = _consoleManager.ReadLine().Trim().ToLower();

            if (answer == "yes" || answer == "y")
            {
                return true;
            }
            if (answer == "no" || answer == "n")
            {
                return false;
            }
            _consoleManager.WriteLine("Please enter yes or no.");
        }
    }
}
