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
        public Dictionary<HeroCard, List<HeroCard>> UnderProtectedHero = new Dictionary<HeroCard, List<HeroCard>>();
        public override string ToString()
        {
            return $"{playername}";
        }
        public Player()
        {
            for (int i = 0; i < playerField.GetLength(0); i++)
            {
                for (int j = 0; j < playerField.GetLength(1); j++)
                {
                    playerField[i, j] = new PlayField();
                    playerField[i, j].position.FieldNo = i * 4 + (j + 1);
                    playerField[i, j].position.ownerPlayer = this;
                }
            }
        }
        public void SetPlayerInfos(Player player)
        {
            Console.WriteLine("Enter your info to set your account");
            Console.Write("Enter your name:");
            string name = Console.ReadLine();
            player.playername = name;
        }
        public void InitHandCard(int defaultInitNumber)
        {
            Random handRandom = new Random();

            for (int i = 0; i < defaultInitNumber; i++)
            {
                HeroCard randomHero = cardDeck[handRandom.Next(cardDeck.Count)];
                handHeroCard.Add(randomHero);
                cardDeck.Remove(randomHero);
            }
        }
        public void SetPlayerDeck(List<HeroCard> heroDeck)
        {
            cardDeck = heroDeck;
        }
        public void RandomPickFromDeck()
        {
            Random random = new Random();
            HeroCard randomHero = cardDeck[random.Next(cardDeck.Count)];
            handHeroCard.Add(randomHero);
            cardDeck.Remove(randomHero);
        }
        public void CalcTotalEnergy()
        {
            for (int i = 0; i < playerField.GetLength(0); i++)
            {
                for (int j = 0; j < playerField.GetLength(1); j++)
                {
                    _totalEnergyInField += playerField[i, j].currentHero.initEnergy;
                }
            }
        }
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
        public HeroCard SelectCardFromHand()
        {
            HeroCard selectedHero = new HeroCard();
            while (true)
            {
                ShowHandCard();
                Console.Write($"Select a number from 1 to {handHeroCard.Count} to choose your hero \t:");
                string selectedNostring = Console.ReadLine();
                if (int.TryParse(selectedNostring, out int selectNo) && selectNo >= 1 && selectNo <= handHeroCard.Count)
                {
                    selectedHero = handHeroCard[selectNo - 1];
                    break;
                }
                else
                {
                    Console.WriteLine($"You should try Again");
                }
            }
            return selectedHero;
        }
        public void SetHeroToField(Player currentPlayer, Player counterPlayer)
        {
            ShowHeroInField();
            HeroCard selectedHero = SelectCardFromHand();
            Console.WriteLine("Select a number from 1 to 12 to set your hero");
            string selectedFieldNostring = Console.ReadLine();
            if (int.TryParse(selectedFieldNostring, out int selectNo) && selectNo >= 1 && selectNo <= 12)
            {
                handHeroCard.Remove(selectedHero);
                GetPlayFieldByNo(selectNo).currentHero = selectedHero;
            }
            ShowHeroInField();
        }

        public void EnterRound(Player currentPlayer, Player counterPlayer)
        {
            RandomPickFromDeck();
            SetHeroToField(currentPlayer, counterPlayer);
            foreach (PlayField playerField in playerField)
            {
                if (playerField.currentHero == null) continue;
                playerField.currentHero.OnRoundSkill(currentPlayer, counterPlayer, playerField);
            }
        }
    }

}
