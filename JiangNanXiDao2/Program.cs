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

            foreach (HeroCard hero in currentPlayer.cardDeck) {
                Console.WriteLine(hero.Skills[0].targetShape);
            }


            List<HeroCard> heroCardLib = new List<HeroCard>() {
            new EffectHero("ZhangHua", 260,new List<HeroCard.SkillInfos>(){new HeroCard.SkillInfos() {triggerPhrase = TriggerPhrase.OnRound, targetShape = TargetShape.SelfCrossShape, magnitude = 10, skillEffect = SkillEffect.Protect } }),
            new HeroCard("DuYu",220),
            new HeroCard("SiMaZhao",330),
            new EffectHero( "ShiBao", 260,new List<HeroCard.SkillInfos>(){ new HeroCard.SkillInfos() { triggerPhrase = TriggerPhrase.OnRound, skillEffect = SkillEffect.Damage, magnitude = 5, targetShape = TargetShape.OppositeCol }, new HeroCard.SkillInfos() {triggerPhrase = TriggerPhrase.OnDamage, targetShape = TargetShape.OppositeCol, magnitude = 5, skillEffect = SkillEffect.Damage } }),
            new EffectHero( "WangTanZhi", 180, new List<HeroCard.SkillInfos>(){ new HeroCard.SkillInfos() { triggerPhrase = TriggerPhrase.OnRound, skillEffect = SkillEffect.Heal, magnitude = 20, targetShape = TargetShape.SelfAll } }),
        };

            
            List<HeroCard> currentPlayerDeck = RandomHeroFromLib(heroCardLib, 5);
            List<HeroCard> challengePlayerDeck = RandomHeroFromLib(heroCardLib, 5);

            currentPlayer.SetPlayerDeck(currentPlayerDeck);
            currentPlayer.InitHandCard(Settings.initHandCardNumber);
            challengePlayer.SetPlayerDeck(challengePlayerDeck);
            challengePlayer.InitHandCard(Settings.initHandCardNumber);

            for (int i = 0; i < 2; i++)
            {
                currentPlayer.EnterRound(currentPlayer, challengePlayer);
                challengePlayer.EnterRound(challengePlayer, currentPlayer);
            }

            ShowBothField(currentPlayer, challengePlayer);

            currentPlayer.CalcTotalEnergy();
            challengePlayer.CalcTotalEnergy();
            if (currentPlayer._totalEnergyInField > challengePlayer._totalEnergyInField)
            {
                Console.WriteLine($"{currentPlayer.playername} win");
            }
            else
            {
                Console.WriteLine($"{challengePlayer.playername} win");
            }
        }
        public static void ShowBothField(Player player01, Player player02)
        {
            player01.ShowHeroInField();
            player02.ShowHeroInField();
        }

        public static List<HeroCard> RandomHeroFromLib(List<HeroCard> heroLib, int pickNumber)
        {
            List<HeroCard> heroLibShuffled = heroLib.Shuffle().ToList();
            return heroLibShuffled.Take(pickNumber).Select(s => s.Clone()).ToList();
        }
    }
}