namespace Bulls_and_Cows.ConsoleMethods.Contracts;

public interface IConsoleManager : IGameplayInput // интерфейс за управление на конзолата
{
    public void WriteLine(string message);
    public string ReadLine();
    public void Write(string message);
}
