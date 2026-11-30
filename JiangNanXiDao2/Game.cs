using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace JiangNanXiDao2
{
    internal class Game
    {
        public Player player1;
        public Player player2;

        public void InitGame() {
            InitPlayer(player1);
            InitPlayer(player2);

            player1.InitHandCard(Settings.initHandCardNumber);
            player2.InitHandCard(Settings.initHandCardNumber);
        }

        public void InitPlayer(Player player) {
            var settings = new JsonSerializerSettings { Converters = { new HeroCardJsonConverter() } };
            string heroData = File.ReadAllText(Settings.tempPath);
            player.cardDeck = JsonConvert.DeserializeObject<List<HeroCard>>(heroData, settings);
        }

        public void ShowBothField()
        {
            player1.ShowHeroInField();
            player2.ShowHeroInField();
        }

        public void ShowWiner() {
            player1.CalcTotalEnergy();
            player2.CalcTotalEnergy();
            Console.WriteLine(player1._totalEnergyInField > player2._totalEnergyInField ? $"Winner:\t{player1.playername}" : $"Winner:\t{player2.playername}");
        }

        public void EnterRound() {
            for (int i = 1; i <= Settings.maxRound; i++) {
                player1.EnterRound(player1, player2);
                player2.EnterRound(player2, player1);
            }
        }
    }
}
