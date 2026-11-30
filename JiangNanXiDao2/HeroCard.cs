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
        public List<SkillInfos> Skills;
        public class SkillInfos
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
        public static List<PlayField> GetTarget(PlayField triggeredPosition, SkillInfos skillInfo, Player currentPlayer, Player counterPlayer)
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
            return targetPlayField;
        }

        public HeroCard() {}
        public HeroCard(string heroName, int initEnergy)
        {
            this.initEnergy = initEnergy;
            this.heroName = heroName;
            currentEnergy = initEnergy;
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
        public EffectHero(string heroName, int initEnergy, List<SkillInfos> skills) : base(heroName, initEnergy)
        {
            this.Skills = skills;
        }
        public override void OnRoundSkill(Player currentPlayer, Player counterPlayer, PlayField playField)
        {
            SkillInfos onRoundSkill = this.Skills.FirstOrDefault(s => s.triggerPhrase == TriggerPhrase.OnRound);
            if (onRoundSkill == null) return;
            List<PlayField> targetField = GetTarget(playField, onRoundSkill, currentPlayer, counterPlayer);
            foreach (PlayField targetUnit in targetField)
            {
                if (targetUnit.currentHero == null) continue;
                if (onRoundSkill.skillEffect == SkillEffect.Damage)
                {
                    targetUnit.currentHero.currentEnergy -= onRoundSkill.magnitude;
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
        public void HeroEnergyDown(PlayField heroDown)
        {
            heroDown.position.ownerPlayer.playerHeroTomb.Add(heroDown.currentHero);
            heroDown.currentHero = null;
        }
        public void TriggeredSkill(Player currentPlayer, Player counterPlayer, PlayField triggeredField, SkillInfos skillInfo)
        {
            List<PlayField> targetHero = GetTarget(triggeredField, skillInfo, currentPlayer, counterPlayer);
            if (skillInfo.skillEffect == SkillEffect.Damage)
            {
                foreach (PlayField heroUnit in targetHero)
                {
                    heroUnit.currentHero.currentEnergy -= skillInfo.magnitude;
                    if (heroUnit.currentHero.currentEnergy <= 0)
                    {
                        HeroEnergyDown(heroUnit);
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
