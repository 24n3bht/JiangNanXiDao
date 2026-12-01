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
        public static Dictionary<PlayField, List<(HeroCard card, HeroCard.SkillInfo protectSkill)>> damageListener = new ();
        public static Dictionary<PlayField, List<(HeroCard card, HeroCard.SkillInfo DeathSkill)>> deathListener = new();
        public void InitGame() {
            InitPlayer(player1);
            InitPlayer(player2);
        }

        public void InitPlayer(Player player) {
            InitPlayerDeck(player);
            InitPlayerField(player);
            InitPlayerHandCard(player);
        }

        public void InitPlayerDeck(Player player) {
            var settings = new JsonSerializerSettings { Converters = { new HeroCardJsonConverter() } };
            string heroData = File.ReadAllText(Settings.tempPath);
            List<HeroCard>? playerCardDeck = JsonConvert.DeserializeObject<List<HeroCard>>(heroData, settings);
            player.cardDeck = playerCardDeck.Shuffle().ToList();
        }
        public void InitPlayerField(Player player)
        {
            for (int i = 0; i < player.playerField.GetLength(0); i++)
            {
                for (int j = 0; j < player.playerField.GetLength(1); j++)
                {
                    player.playerField[i, j] = new PlayField();
                    player.playerField[i, j].position.FieldNo = i * 4 + (j + 1);
                    player.playerField[i, j].position.ownerPlayer = player;
                }
            }
        }

        public void InitPlayerHandCard(Player player) {
            for (int i = 0; i < Settings.initHandCardNumber; i++)
            {
                DrawCard(player, Settings.initDrawingCardNumber);
            }
        }

        public void DrawCard(Player currentPlayer, int drawNumber) {
            for (int i = 1; i <= drawNumber; i++) {
                currentPlayer.handHeroCard.Add(currentPlayer.cardDeck[0]);
                currentPlayer.cardDeck.RemoveAt(0);
            }
        }
        public void ShowBothField()
        {
            player1.ShowHeroInField();
            player2.ShowHeroInField();
        }

        public void ShowWiner() {
            CalcTotalEnergy(player1);
            CalcTotalEnergy(player2);
            Console.WriteLine(player1._totalEnergyInField > player2._totalEnergyInField ? $"Winner:\t{player1.playername}" : $"Winner:\t{player2.playername}");
        }

        public void CalcTotalEnergy(Player player)
        {
            for (int i = 0; i < player.playerField.GetLength(0); i++)
            {
                for (int j = 0; j < player.playerField.GetLength(1); j++)
                {
                    player._totalEnergyInField += player.playerField[i, j].currentHero.initEnergy;
                }
            }
        }
        public void EnterRound() {
            for (int i = 1; i <= Settings.maxRound; i++) {
                PlayRound(player1, player2);
                PlayRound(player2, player1);
            }
        }

        public void PlayRound(Player currentPlayer, Player counterPlayer)
        {
            DrawCard(currentPlayer, Settings.initDrawingCardNumber);
            SetHeroToField(currentPlayer, counterPlayer);
            foreach (PlayField playerField in currentPlayer.playerField)
            {
                if (playerField.currentHero == null) continue;
                playerField.currentHero.OnRoundSkill(currentPlayer, counterPlayer, playerField);
            }
        }

        public void SetHeroToField(Player currentPlayer, Player counterPlayer)
        {
            currentPlayer.ShowHeroInField();
            HeroCard selectedHero = SelectCardFromHand(currentPlayer);
            while (true) {
                Console.WriteLine("Select a number from 1 to 12 to set your hero");
                string selectedFieldNostring = Console.ReadLine();
                if (int.TryParse(selectedFieldNostring, out int selectNo) && selectNo >= 1 && selectNo <= 12)
                {
                    currentPlayer.handHeroCard.Remove(selectedHero);
                    PlayField selectedField = currentPlayer.GetPlayFieldByNo(selectNo);
                    
                    //如果之前有Hero,直接把Hero置入墓地
                    if (selectedField.currentHero != null) HeroCard.HeroDown(selectedField);
                    selectedField.currentHero = selectedHero;

                    //配置保护信息
                    if (selectedHero.Skills?.FirstOrDefault(s => s.skillEffect == SkillEffect.Protect) != null)
                    {
                        HeroCard.SkillInfo? protectSkill = selectedHero.Skills.FirstOrDefault(s => s.skillEffect == SkillEffect.Protect);
                        List<PlayField> protectionField = HeroCard.GetTarget(selectedField, protectSkill, currentPlayer, counterPlayer);
                        foreach (PlayField playField in protectionField)
                        {
                            if (!damageListener.ContainsKey(playField))
                            {
                                damageListener[playField] = new();
                            }
                            damageListener[playField].Add((selectedHero, protectSkill));
                        }
                    }
                    break;
                }
            }
            currentPlayer.ShowHeroInField();
        }

        public HeroCard SelectCardFromHand(Player currentPlayer)
        {
            HeroCard selectedHero = new HeroCard();
            while (true)
            {
                currentPlayer.ShowHandCard();
                Console.Write($"Select a number from 1 to {currentPlayer.handHeroCard.Count} to choose your hero \t:");
                string selectedNostring = Console.ReadLine();
                if (int.TryParse(selectedNostring, out int selectNo) && selectNo >= 1 && selectNo <= currentPlayer.handHeroCard.Count)
                {
                    selectedHero = currentPlayer.handHeroCard[selectNo - 1];
                    break;
                }
            }
            return selectedHero;
        }
    }
}
