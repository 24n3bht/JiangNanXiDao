using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace JiangNanXiDao2
{
    public static class SkillLib
    {
        internal static Dictionary<SkillEffect, Action<Player, HeroCard.SkillInfo>> SkillDatabase = new Dictionary<SkillEffect, Action<Player, HeroCard.SkillInfo>>() {
            { SkillEffect.DrawCard, DeawCard }
        };

        internal static void ExecuteHeal(List<PlayField> targetField, int magnitude) {
            foreach (PlayField heroField in targetField) {
                heroField.currentHero.currentEnergy += magnitude;
            }
        }

        internal static void ExecuteDamage(HeroCard executedHero, PlayField targetField, HeroCard.SkillInfo DamageInfo, Player currentPlayer, Player counterPlayer)
        {
            int remainingDamage = DamageInfo.magnitude;

            if (Game.triggerFields.Keys.Contains(targetField))
            {
                foreach (var trigger in Game.triggerFields[targetField])
                {
                    if (trigger.triggerSkill.skillEffect == SkillEffect.Protect) remainingDamage -= trigger.triggerSkill.magnitude;
                    if (remainingDamage <= 0)
                    {
                        remainingDamage = 0;
                        break;
                    }
                }
            }
            targetField.currentHero.currentEnergy -= remainingDamage;

            if (targetField.currentHero.currentEnergy <= 0)
            {
                targetField.currentHero.currentEnergy = 0;
                HeroCard.HeroDown(targetField, currentPlayer, counterPlayer);
            }
        }

        internal static void DeawCard(Player currentPlayer, HeroCard.SkillInfo skillInfo) {
            List<HeroCard> drawedCards = new List<HeroCard>();
            for (int i = 0; i < skillInfo.magnitude; i++) {
                if (currentPlayer.cardDeck.Count <= 0) break;
                drawedCards.Add(currentPlayer.cardDeck[0]);
                currentPlayer.cardDeck.RemoveAt(0);
            }
            if (drawedCards.Count < skillInfo.magnitude) Console.WriteLine($"Drawed {drawedCards.Count}");
            currentPlayer.handHeroCard.AddRange(drawedCards);
        }

        internal static (HeroCard.SkillInfo triggeredSkill, bool isHeroHasSkill) GetTriggeredSkill(HeroCard triggeredHero, Trigger triggerEvent) {
            HeroCard.SkillInfo triggeredSkill = triggeredHero.Skills.FirstOrDefault(s => s.triggerPhrase == triggerEvent);
            bool isHeroHasSkill = false;
            if (triggeredSkill != null) isHeroHasSkill = true;

            return (triggeredSkill, isHeroHasSkill);
        }
    }
}
