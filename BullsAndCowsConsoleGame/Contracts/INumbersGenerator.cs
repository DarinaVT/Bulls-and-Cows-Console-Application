namespace Bulls_and_Cows.Contracts;

public interface INumbersGenerator // интерфейс, който дефинира метода, който NumbersGenerator ще имплементира
{
    int MaxLength { get; }
    bool TryGenerateNumbers(int numLength, out List<string> numbers);
}
