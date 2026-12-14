namespace Bulls_and_Cows.Optimization.Contracts;

// избира следващото предположение на компютъра
// possibleNumbers: числата, които съответстват на всички отговори досега
// allNumbers: всички валидни предположения
// history: отговорите досега (бикове и крави), например "10 11 " (празно преди първия ход)
public interface IGuessOptimizer
{
    string FindBestGuess(IReadOnlyList<string> possibleNumbers, IReadOnlyList<string> allNumbers, string history);
}
