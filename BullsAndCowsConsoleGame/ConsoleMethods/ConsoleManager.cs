using Bulls_and_Cows.ConsoleMethods.Contracts;

namespace Bulls_and_Cows.ConsoleMethods;

public class ConsoleManager : IConsoleManager // клас, който имплементира интерфейса IConsoleManager и предоставя методи за управление на конзолата
{
    public void WriteLine(string message) // извежда съобщение на конзолата с нов ред
    {
        Console.WriteLine(message);
    }

    public string ReadLine() // прочита ред от конзолата и връща въведената стойност като низ
    {
        return Console.ReadLine() ?? "";
    }

    public void Write(string message) // извежда съобщение на конзолата без нов ред
    {
        Console.Write(message);
    }

    public int ReadNumber(string message, int maxValue) // прочита число от конзолата, като проверява дали е валидно и не надвишава максималната стойност
    {
        while (true)
        {
            Write(message);
            if (int.TryParse(ReadLine(), out int value) && value >= 0 && value <= maxValue)
            {
                return value;
            }
            WriteLine($"Enter a number from 0 to {maxValue}");
        }
    }

    public int GetNumberLength(string message, int maxLength) // прочита дължината на числото от конзолата, проверявайки дали е валидна и не надвишава maxLength
    {
        while (true)
        {
            Write(message);
            if (int.TryParse(ReadLine(), out int value) && value >= 1 && value <= maxLength)
            {
                return value;
            }
            WriteLine($"Enter a number from 1 to {maxLength}");
        }
    }
}
