using System.Linq;
namespace JiangNanXiDao2
{
    class Program
    {
        public static void Main()
        {
            Console.WriteLine("Welcom to JiangNanXiDao2");

            Player currentPlayer = new Player() { playername = "sol" };
            Player challengePlayer = new Player() { playername = "ned" };

            Game currentGame = new Game() { player1 = currentPlayer, player2 = challengePlayer };

            currentGame.InitGame();
            currentGame.EnterRound();
            currentGame.ShowBothField();
            currentGame.ShowWiner();
        }
    }
}