using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace JiangNanXiDao2
{
    public static class SkillLib
    {
        internal static Dictionary<SkillEffect, Action<EventInfos>> SkillDatabase = new () {
            { SkillEffect.DrawCard, DeawCard },
            { SkillEffect.Heal, Heal},
            { SkillEffect.Damage, Damage},
            { SkillEffect.HealAfterDamage, HealAfterDamage}
        };

        internal static void Heal(EventInfos eventInfos) {
            foreach (PlayField heroField in eventInfos.targetField) {
                if (heroField.currentHero == null) continue;
                heroField.currentHero.currentEnergy += eventInfos.triggeredSkill.magnitude;
            }
        }

        internal static void HealAfterDamage(EventInfos eventInfos) {
            foreach (PlayField playField in eventInfos.targetField) {
                if (playField.currentHero == null) continue;
                playField.currentHero.currentEnergy -= eventInfos.triggeredSkill.magnitude;
                eventInfos.executeHero.currentEnergy += eventInfos.triggeredSkill.magnitude;
            }
        }
        internal static void Damage(EventInfos eventInfos)
        {
            int remainingDamage = eventInfos.triggeredSkill.magnitude;
            PlayField executeHeroField = ToolKits.GetPlayFieldByNo(eventInfos.executeHero.currentPosition.ownerPlayer, eventInfos.executeHero.currentPosition.FieldNo);
            if (Game.triggerFields.ContainsKey(executeHeroField)) {
                foreach (var triggerContext in Game.triggerFields[executeHeroField]) {
                    if (triggerContext.triggerSkill.skillEffect == SkillEffect.AddMagnitude) remainingDamage += triggerContext.triggerSkill.magnitude;
                }
            }
            
            foreach (PlayField playField in eventInfos.targetField) {
                if (playField.currentHero == null) continue;
                if (Game.triggerFields.Keys.Contains(playField))
                {
                    foreach (var trigger in Game.triggerFields[playField])
                    {
                        if (trigger.triggerSkill.skillEffect == SkillEffect.Protect) remainingDamage -= trigger.triggerSkill.magnitude;
                        if (remainingDamage <= 0)
                        {
                            remainingDamage = 0;
                            break;
                        }
                    }
                }
                playField.currentHero.currentEnergy -= remainingDamage;

                if (playField.currentHero.currentEnergy <= 0)
                {
                    playField.currentHero.currentEnergy = 0;
                    HeroCard.HeroDown(playField, eventInfos.currentPlayer, eventInfos.counterPlayer);
                    return;
                }

                if (Game.triggerFields.ContainsKey(playField)) {
                    foreach (var trigger in Game.triggerFields[playField]) {
                        if (trigger.triggerSkill.skillEffect == SkillEffect.Damage) {
                            HeroCard.SkillInfo triggeredSkill = playField.currentHero.Skills.FirstOrDefault(s => s.skillEffect == SkillEffect.Damage);
                            if (triggeredSkill == null) continue;
                            List<PlayField> targetField = GetFields(playField.currentHero, triggeredSkill.targetShape, eventInfos.currentPlayer, eventInfos.counterPlayer);
                            EventInfos damageInfo = new EventInfos(eventInfos.currentPlayer, eventInfos.counterPlayer, triggeredSkill,playField.currentHero,targetField);
                            Damage(damageInfo);
                        }
                    }
                }
            }
        }

        internal static void DeawCard(EventInfos eventInfos) {
            List<HeroCard> drawedCards = new List<HeroCard>();
            for (int i = 0; i < eventInfos.triggeredSkill.magnitude; i++) {
                if (eventInfos.currentPlayer.cardDeck.Count <= 0) break;
                drawedCards.Add(eventInfos.currentPlayer.cardDeck[0]);
                eventInfos.currentPlayer.cardDeck.RemoveAt(0);
            }
            if (drawedCards.Count < eventInfos.triggeredSkill.magnitude) Console.WriteLine($"Drawed {drawedCards.Count}");
            eventInfos.currentPlayer.handHeroCard.AddRange(drawedCards);
        }

        internal static (HeroCard.SkillInfo triggeredSkill, bool isHeroHasSkill) GetTriggeredSkill(HeroCard triggeredHero, Trigger triggerEvent) {
            HeroCard.SkillInfo triggeredSkill = triggeredHero.Skills.FirstOrDefault(s => s.triggerPhrase == triggerEvent);
            bool isHeroHasSkill = false;
            if (triggeredSkill != null) isHeroHasSkill = true;

            return (triggeredSkill, isHeroHasSkill);
        }

        internal static List<PlayField> GetFields(HeroCard triggeredHero, Shape shape, Player currentPlayer, Player counterPlayer)
        {
            Player ownerPlayer = triggeredHero.currentPosition.ownerPlayer;
            Player oppositePlayer = triggeredHero.currentPosition.ownerPlayer == currentPlayer ? counterPlayer : currentPlayer;

            List<PlayField> targetPlayField = new List<PlayField>();
            if (shape == Shape.OppositeAll)
            {
                foreach (PlayField targetUnit in oppositePlayer.playerField)
                {
                    targetPlayField.Add(targetUnit);
                }
            }
            else if (shape == Shape.SelfAll)
            {
                foreach (PlayField targetUnit in ownerPlayer.playerField)
                {
                    targetPlayField.Add(targetUnit);
                }
            }
            else if (shape == Shape.OppositeRow)
            {
                foreach (PlayField targetUnit in oppositePlayer.playerField)
                {
                    if (targetUnit.position.row == triggeredHero.currentPosition.row)
                    {
                        targetPlayField.Add(targetUnit);
                    }
                }
            }
            else if (shape == Shape.OppositeCol)
            {
                foreach (PlayField targetUnit in oppositePlayer.playerField)
                {
                    if (targetUnit.position.col == triggeredHero.currentPosition.col)
                    {
                        targetPlayField.Add(targetUnit);
                    }
                }
            }
            else if (shape == Shape.SelfCrossShape)
            {
                foreach (PlayField targetUnit in ownerPlayer.playerField)
                {
                    if (targetUnit == null) continue;
                    int distance = Math.Abs(targetUnit.position.col - triggeredHero.currentPosition.col) + Math.Abs(targetUnit.position.row - triggeredHero.currentPosition.row);
                    if (distance == 1 || distance == 0)
                    {
                        targetPlayField.Add(targetUnit);
                    }
                }
            }
            else if (shape == Shape.Self)
            {
                PlayField currentPostion = ToolKits.GetPlayFieldByNo(ownerPlayer, triggeredHero.currentPosition.FieldNo);
                targetPlayField.Add(currentPostion);
            }
            else if (shape == Shape.SelfNineCeilSqure) {
                foreach (PlayField playField in ownerPlayer.playerField) {
                    if (Math.Abs(triggeredHero.currentPosition.col - playField.position.col) <= 1 && Math.Abs(triggeredHero.currentPosition.row - playField.position.row) <= 1) {
                        targetPlayField.Add(playField);
                    }
                }
            }
            return targetPlayField;
        }
    }
}
