namespace Bulls_and_Cows.ConsoleMethods.Contracts;

public interface IGameplayInput // допълнителен интерфейс за въвеждане на данни от играча, който се използва в IConsoleManager
{
    int ReadNumber(string message, int maxValue);
    int GetNumberLength(string message, int maxLength);
}
