using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Reflection;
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
        public PlayField.FieldPosition currentPosition;
        public class SkillInfo
        {
            public class Selector {
                public SelectorFun filter;
                public SelectFactor by;
                public int number;
                public ExamType type;
                public int magnitude;
                public Shape shape;
            }
            public class Filter:Selector {
                public FilterStandard ExamFilter;
                public SelectFactor examFactor;
            }
            public class Cost {
                CostType type;
                int magnitude;
            }
            public class FieldInfo{
                public Shape shape;
                public List<Selector> selectors;
            }
            public class TriggerCondition {
                public ExamType ExamCurrentEnergyType;
                public Shape ConditionExamArea;
                public SelectFactor by;
                public SelectorFun ExamAreaHeroFilter;
                public FilterStandard ExamFilter;
                public float Magnitude;
            }

            public SkillEffect skillEffect;
            public int magnitude;
            public List<Selector> skillTarget;
            public Trigger triggerPhrase;
            public List<Filter> triggerCondition;
            public Cost cost;
            public List<Selector> listenShape; 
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
        public HeroCard() {}
        public static void HeroDown(PlayField downField, Player currentPlayer, Player counterPlayer)
        {
            if (Game.triggerFields.ContainsKey(downField)) {
                foreach (var trigge in Game.triggerFields[downField]) {
                    if (trigge.triggerSkill.triggerPhrase == Trigger.OnOppositeDeath && (trigge.card.currentPosition.ownerPlayer != downField.currentHero.currentPosition.ownerPlayer))
                    {
                        List<PlayField> effectedField = SkillLib.GetFieldShape(trigge.card, trigge.triggerSkill.skillTarget, currentPlayer,counterPlayer);
                        EventInfos oppositeDownEvent = new EventInfos(currentPlayer, counterPlayer, trigge.triggerSkill, trigge.card, effectedField);
                        SkillLib.SkillDatabase[trigge.triggerSkill.skillEffect](oppositeDownEvent);
                    }
                    else if (trigge.triggerSkill.triggerPhrase == Trigger.OnSelfDeath && (trigge.card.currentPosition.ownerPlayer == downField.position.ownerPlayer)) {
                        List<PlayField> effectedField = SkillLib.GetFieldShape(trigge.card, trigge.triggerSkill.skillTarget, currentPlayer, counterPlayer);
                        EventInfos selfDownEvent = new EventInfos(currentPlayer, counterPlayer, trigge.triggerSkill, trigge.card, effectedField);
                        SkillLib.SkillDatabase[trigge.triggerSkill.skillEffect](selfDownEvent);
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
            SkillInfo onRoundSkill = Skills.FirstOrDefault(s => s.triggerPhrase == Trigger.OnRound);
            if (onRoundSkill == null) return;
            SkillLib.CheckTriggerCondition(this, onRoundSkill);
            List<PlayField> targetField = SkillLib.GetFieldShape(this, onRoundSkill.skillTarget, currentPlayer, counterPlayer);
            EventInfos onRoundInfo = new EventInfos(currentPlayer, counterPlayer, onRoundSkill, this,targetField);
            SkillLib.SkillDatabase[onRoundSkill.skillEffect](onRoundInfo);
        }
    }
}
