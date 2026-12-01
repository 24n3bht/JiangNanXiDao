using System;
using System.Collections.Generic;
using System.Text;

namespace JiangNanXiDao2
{
    internal class Player
    {
        public string playername;
        public List<HeroCard> cardDeck = new List<HeroCard>();
        public List<HeroCard> handHeroCard = new List<HeroCard>();
        public PlayField[,] playerField = new PlayField[3, 4];
        public List<HeroCard> playerHeroTomb = new List<HeroCard>();
        public int _totalEnergyInField;

        public void ShowHeroInField()
        {
            Console.WriteLine($"++++++++++++++++++++++++++++++++++{this.playername}++++++++++++++++++++++++++++++++++");
            for (int i = 0; i < playerField.GetLength(0); i++)
            {
                for (int j = 0; j < playerField.GetLength(1); j++)
                {
                    Console.Write(playerField[i, j]);
                }
                Console.WriteLine();
            }
        }
        public PlayField GetPlayFieldByNo(int fieldNo) {
            return this.playerField[(fieldNo - 1) / 4, (fieldNo - 1) % 4];
        }
        public void ShowHandCard()
        {
            for (int i = 0; i < handHeroCard.Count; i++)
            {
                Console.Write($"{i + 1} {handHeroCard[i]}");
                if ((i + 1) % 4 == 0) { Console.WriteLine(); }
            }
            Console.WriteLine();
        }
    }
}
