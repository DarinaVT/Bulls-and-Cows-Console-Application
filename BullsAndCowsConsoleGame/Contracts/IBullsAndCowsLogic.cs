namespace Bulls_and_Cows.Contracts;

public interface IBullsAndCowsLogic // интерфейс, който дефинира методите, които BullsAndCowsLogic ще имплементира
{
    string FirstGuess();
    string? Guess(int humanBulls, int humanCows);
}
