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
        }

        public void InitPlayer(Player player) {
            string heroData = File.ReadAllText(Settings.tempPath);
            player.cardDeck = JsonConvert.DeserializeObject<List<HeroCard>>(heroData);
        }
    }
}
