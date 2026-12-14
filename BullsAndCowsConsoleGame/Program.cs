using Bulls_and_Cows.Contracts;
namespace Bulls_and_Cows;

class Program
{
    public static void Main(string[] args)
    {
        IGame game = new Game();
        game.Start(); //входна и стартова точка за програмата
    }
}
