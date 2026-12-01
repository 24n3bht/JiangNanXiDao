using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using static JiangNanXiDao2.PlayField;

namespace JiangNanXiDao2
{
    internal class HeroCard
    {
        public string heroName;
        public int initEnergy;
        public int currentEnergy;
        public List<SkillInfo> Skills;
        public class SkillInfo
        {
            public SkillEffect skillEffect;
            public int magnitude;
            public TargetShape targetShape;
            public TriggerPhrase triggerPhrase;
        }
        public override string ToString()
        {
            return $"|{heroName} {currentEnergy}|\t";
        }

        [OnDeserialized]
        internal void OnDeserialized(StreamingContext streamContent) {
            currentEnergy = initEnergy;
        }
        public virtual void OnRoundSkill(Player currentPlayer, Player counterPlayer, PlayField playField) { }
        public static List<PlayField> GetTarget(PlayField triggeredPosition, SkillInfo skillInfo, Player currentPlayer, Player counterPlayer)
        {
            Player ownerPlayer = triggeredPosition.position.ownerPlayer;
            Player oppositePlayer = triggeredPosition.position.ownerPlayer == currentPlayer ? counterPlayer : currentPlayer;

            List<PlayField> targetPlayField = new List<PlayField>();
            if (skillInfo.targetShape == TargetShape.OppositeAll)
            {
                foreach (PlayField targetUnit in oppositePlayer.playerField)
                {
                    targetPlayField.Add(targetUnit);
                }
            }
            else if (skillInfo.targetShape == TargetShape.SelfAll)
            {
                foreach (PlayField targetUnit in ownerPlayer.playerField)
                {
                    targetPlayField.Add(targetUnit);
                }
            }
            else if (skillInfo.targetShape == TargetShape.OppositeRow)
            {
                foreach (PlayField targetUnit in oppositePlayer.playerField)
                {
                    if (targetUnit.position.row == triggeredPosition.position.row)
                    {
                        targetPlayField.Add(targetUnit);
                    }
                }
            }
            else if (skillInfo.targetShape == TargetShape.OppositeCol)
            {
                foreach (PlayField targetUnit in oppositePlayer.playerField)
                {
                    if (targetUnit.position.col == triggeredPosition.position.col)
                    {
                        targetPlayField.Add(targetUnit);
                    }
                }
            }
            else if (skillInfo.targetShape == TargetShape.SelfCrossShape)
            {
                foreach (PlayField targetUnit in ownerPlayer.playerField)
                {
                    if (targetUnit == null) continue;
                    int distance = Math.Abs(targetUnit.position.col - triggeredPosition.position.col) + Math.Abs(targetUnit.position.row - triggeredPosition.position.row);
                    if (distance == 1 || distance == 0)
                    {
                        targetPlayField.Add(targetUnit);
                    }
                }
            }
            else if (skillInfo.targetShape == TargetShape.Self) {
                targetPlayField.Add(triggeredPosition);
            }
            return targetPlayField;
        }

        public HeroCard() {}
        public static void HeroDown(PlayField heroDown)
        {
            heroDown.position.ownerPlayer.playerHeroTomb.Add(heroDown.currentHero);
            heroDown.currentHero = null;
        }
        public virtual HeroCard Clone()
        {
            HeroCard heroClone = (HeroCard)this.MemberwiseClone();
            return heroClone;
        }
    }

    class EffectHero : HeroCard
    {
        public EffectHero() { }
        public override void OnRoundSkill(Player currentPlayer, Player counterPlayer, PlayField playField)
        {
            SkillInfo onRoundSkill = this.Skills.FirstOrDefault(s => s.triggerPhrase == TriggerPhrase.OnRound);
            if (onRoundSkill == null) return;
            List<PlayField> targetField = GetTarget(playField, onRoundSkill, currentPlayer, counterPlayer);
            foreach (PlayField targetUnit in targetField)
            {
                if (targetUnit.currentHero == null) continue;
                if (onRoundSkill.skillEffect == SkillEffect.Damage)
                {
                    ExecuteDamage(this, targetUnit, onRoundSkill);
                    if (targetUnit.currentHero.Skills?.FirstOrDefault(s => s.triggerPhrase == TriggerPhrase.OnDamage) != null)
                    {
                        TriggeredSkill(currentPlayer, counterPlayer, targetUnit, targetUnit.currentHero.Skills.FirstOrDefault(s => s.triggerPhrase == TriggerPhrase.OnDamage));
                    }
                }
                else if (onRoundSkill.skillEffect == SkillEffect.Heal)
                {
                    targetUnit.currentHero.currentEnergy += onRoundSkill.magnitude;
                }
                else if (onRoundSkill.skillEffect == SkillEffect.HealAfterDamage)
                {
                    targetUnit.currentHero.currentEnergy -= onRoundSkill.magnitude;
                    this.currentEnergy += onRoundSkill.magnitude;
                }
            }
        }
        public static void ExecuteDamage(HeroCard executedHero, PlayField targetField, HeroCard.SkillInfo DamageInfo) {
            int remainingDamage = DamageInfo.magnitude;

            if (Game.damageListener.Keys.Contains(targetField))
            {
                foreach (var trigger in Game.damageListener[targetField])
                {
                    remainingDamage -= trigger.protectSkill.magnitude;
                    if (remainingDamage <= 0)
                    {
                        remainingDamage = 0;
                        break;
                    }
                }
            }
            else { }
            targetField.currentHero.currentEnergy -= remainingDamage;

            if (targetField.currentHero.currentEnergy <= 0) {
                targetField.currentHero.currentEnergy = 0;
                HeroDown(targetField);
            }
        }
        public void TriggeredSkill(Player currentPlayer, Player counterPlayer, PlayField triggeredField, SkillInfo skillInfo)
        {
            List<PlayField> targetHero = GetTarget(triggeredField, skillInfo, currentPlayer, counterPlayer);
            if (skillInfo.skillEffect == SkillEffect.Damage)
            {
                foreach (PlayField heroUnit in targetHero)
                {
                    heroUnit.currentHero.currentEnergy -= skillInfo.magnitude;
                    if (heroUnit.currentHero.currentEnergy <= 0)
                    {
                        HeroDown(heroUnit);
                    }

                    if (heroUnit.currentHero.Skills.FirstOrDefault(s => s.triggerPhrase == TriggerPhrase.OnDamage) != null && heroUnit.currentHero.currentEnergy > 0)
                    {
                        TriggeredSkill(currentPlayer, counterPlayer, heroUnit, heroUnit.currentHero.Skills.FirstOrDefault(s => s.triggerPhrase == TriggerPhrase.OnDamage));
                    }
                }
            }
        }
    }
}
