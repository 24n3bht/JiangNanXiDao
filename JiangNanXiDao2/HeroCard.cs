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
        public PlayField.FieldPosition currentPostion;
        public class SkillInfo
        {
            public SkillEffect skillEffect;
            public int magnitude;
            public Shape targetShape;
            public Trigger triggerPhrase;
            public Shape listenShape;
        }
        public override string ToString()
        {
            return $"|{heroName} {currentEnergy}|\t";
        }

        [OnDeserialized]
        internal void OnDeserialized(StreamingContext streamContent) {
            currentEnergy = initEnergy;
        }
        public virtual void OnRoundSkill(Player currentPlayer, Player counterPlayer) { }
        public static List<PlayField> GetFields(HeroCard triggeredHero, Shape shpe, Player currentPlayer, Player counterPlayer)
        {
            Player ownerPlayer = triggeredHero.currentPostion.ownerPlayer;
            Player oppositePlayer = triggeredHero.currentPostion.ownerPlayer == currentPlayer ? counterPlayer : currentPlayer;

            List<PlayField> targetPlayField = new List<PlayField>();
            if (shpe == Shape.OppositeAll)
            {
                foreach (PlayField targetUnit in oppositePlayer.playerField)
                {
                    targetPlayField.Add(targetUnit);
                }
            }
            else if (shpe == Shape.SelfAll)
            {
                foreach (PlayField targetUnit in ownerPlayer.playerField)
                {
                    targetPlayField.Add(targetUnit);
                }
            }
            else if (shpe == Shape.OppositeRow)
            {
                foreach (PlayField targetUnit in oppositePlayer.playerField)
                {
                    if (targetUnit.position.row == triggeredHero.currentPostion.row)
                    {
                        targetPlayField.Add(targetUnit);
                    }
                }
            }
            else if (shpe == Shape.OppositeCol)
            {
                foreach (PlayField targetUnit in oppositePlayer.playerField)
                {
                    if (targetUnit.position.col == triggeredHero.currentPostion.col)
                    {
                        targetPlayField.Add(targetUnit);
                    }
                }
            }
            else if (shpe == Shape.SelfCrossShape)
            {
                foreach (PlayField targetUnit in ownerPlayer.playerField)
                {
                    if (targetUnit == null) continue;
                    int distance = Math.Abs(targetUnit.position.col - triggeredHero.currentPostion.col) + Math.Abs(targetUnit.position.row - triggeredHero.currentPostion.row);
                    if (distance == 1 || distance == 0)
                    {
                        targetPlayField.Add(targetUnit);
                    }
                }
            }
            else if (shpe == Shape.Self) {
                PlayField currentPostion = ownerPlayer.GetPlayFieldByNo(triggeredHero.currentPostion.FieldNo);
                targetPlayField.Add(currentPostion);
            }
            return targetPlayField;
        }

        public HeroCard() {}
        public static void HeroDown(PlayField downField, Player currentPlayer, Player counterPlayer)
        {
            if (Game.triggerFields.ContainsKey(downField)) {
                foreach (var trigge in Game.triggerFields[downField]) {
                    if (trigge.triggerSkill.triggerPhrase == Trigger.OnOppositeDeath && (trigge.card.currentPostion.ownerPlayer != downField.currentHero.currentPostion.ownerPlayer)) {
                        List<PlayField> skillField = GetFields(trigge.card,trigge.triggerSkill.targetShape, currentPlayer, currentPlayer);
                        if (trigge.triggerSkill.skillEffect == SkillEffect.Heal) {
                            foreach (PlayField pField in skillField) {
                                pField.currentHero.currentEnergy += trigge.triggerSkill.magnitude;
                            }
                        }
                    }
                }
            }
            downField.position.ownerPlayer.playerHeroTomb.Add(downField.currentHero);
            downField.currentHero = null;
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
        public override void OnRoundSkill(Player currentPlayer, Player counterPlayer)
        {
            SkillInfo onRoundSkill = this.Skills.FirstOrDefault(s => s.triggerPhrase == Trigger.OnRound);
            if (onRoundSkill == null) return;
            List<PlayField> targetField = GetFields(this, onRoundSkill.targetShape, currentPlayer, counterPlayer);
            foreach (PlayField targetUnit in targetField)
            {
                if (targetUnit.currentHero == null) continue;
                if (onRoundSkill.skillEffect == SkillEffect.Damage)
                {
                    SkillLib.ExecuteDamage(this, targetUnit, onRoundSkill, currentPlayer, counterPlayer);
                    if (targetUnit.currentHero.Skills?.FirstOrDefault(s => s.triggerPhrase == Trigger.OnDamage) != null)
                    {
                        TriggeredSkill(currentPlayer, counterPlayer, targetUnit, targetUnit.currentHero.Skills.FirstOrDefault(s => s.triggerPhrase == Trigger.OnDamage));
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
                else if (onRoundSkill.skillEffect == SkillEffect.DrawCard) {
                    SkillLib.DeawCard(currentPlayer, onRoundSkill);
                }
            }
        }

        public void TriggeredSkill(Player currentPlayer, Player counterPlayer, PlayField triggeredField, SkillInfo skillInfo)
        {
            List<PlayField> targetHero = GetFields(triggeredField.currentHero, skillInfo.targetShape, currentPlayer, counterPlayer);
            if (skillInfo.skillEffect == SkillEffect.Damage)
            {
                foreach (PlayField heroUnit in targetHero)
                {
                    heroUnit.currentHero.currentEnergy -= skillInfo.magnitude;
                    if (heroUnit.currentHero.currentEnergy <= 0)
                    {
                        HeroDown(heroUnit,currentPlayer, counterPlayer);
                    }

                    if (heroUnit.currentHero.Skills.FirstOrDefault(s => s.triggerPhrase == Trigger.OnDamage) != null && heroUnit.currentHero.currentEnergy > 0)
                    {
                        TriggeredSkill(currentPlayer, counterPlayer, heroUnit, heroUnit.currentHero.Skills.FirstOrDefault(s => s.triggerPhrase == Trigger.OnDamage));
                    }
                }
            }
        }
    }
}
