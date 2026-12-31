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
        public static Dictionary<PlayField, List<(HeroCard card, HeroCard.SkillInfo triggerSkill)>> triggerFields = new ();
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
            DrawCard(player, Settings.initHandCardNumber);
        }

        public void DrawCard(Player currentPlayer, int drawNumber) {
            for (int i = 0; i < drawNumber; i++) {
                if (currentPlayer.cardDeck.Count == 0) {
                    Console.WriteLine("You cardDeck is empty, play you handcard");
                    break;
                }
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
                playerField.currentHero.OnRoundSkill(currentPlayer, counterPlayer);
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
                    PlayField selectedField = ToolKits.GetPlayFieldByNo(currentPlayer, selectNo);
                    selectedHero.currentPosition = selectedField.position;

                    //如果之前有Hero,直接把Hero置入墓地
                    if (selectedField.currentHero != null) HeroCard.HeroDown(selectedField, currentPlayer, counterPlayer);
                    selectedField.currentHero = selectedHero;

                    //配置监听信息
                    foreach (HeroCard.SkillInfo skill in selectedHero.Skills) {
                        GenerateListenField(selectedHero, selectedField, currentPlayer, counterPlayer, skill.triggerPhrase);
                    }

                    //触发部署技能
                    var triggerContext = SkillLib.GetTriggeredSkill(selectedHero, Trigger.OnDeploy);
                    EventInfos deployInfos = new EventInfos(currentPlayer, currentPlayer, triggerContext.triggeredSkill,selectedHero);
                    if (triggerContext.isHeroHasSkill) {
                        SkillLib.SkillDatabase[triggerContext.triggeredSkill.skillEffect](deployInfos);
                    }
                    break;
                }
            }
            currentPlayer.ShowHeroInField();
        }

        public void GenerateListenField(HeroCard selectedHero, PlayField selectedField, Player currentPlayer, Player counterPlayer, Trigger trigger) {
            HeroCard.SkillInfo? triggeredSkill = selectedHero.Skills.FirstOrDefault(s => s.triggerPhrase == trigger);
            if (triggeredSkill is not null && triggeredSkill.target is not null && triggeredSkill.target.conditions!=null)
            {
                List<PlayField> listenFields = SkillLib.GetQuery(selectedField.currentHero, triggeredSkill.target.conditions, currentPlayer, counterPlayer);
                foreach (PlayField playField in listenFields)
                {
                    if (!triggerFields.ContainsKey(playField))
                    {
                        triggerFields[playField] = new();
                    }
                    triggerFields[playField].Add((selectedHero, triggeredSkill));
                }
            }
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
