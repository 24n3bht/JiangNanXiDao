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
        // 排序所需要的数据信息
        public class OrderBy
        {
            public By field;
            public bool asc;
        }
        public class AggregateInfo {
            public AggregateFun fun;
            public List<By> field;
        }
        // 从指定的shape中选择数据
        public class SQL
        {
            public List<By> selects;
            public Where where;
            public Shape from;
            public OrderBy orderby;
            public int limit;
            public AggregateInfo aggregate;
        }
        // 条件判断所需要的数据，主要是用于where语句判断，到底要怎么选择
        public class Query
        {
            public SQL ls;
            public SQL rs;
            public double lsscale;
            public double rsscale;
            public OP op;
            public double offset;
        }
        // where语句需要的信息
        public class Where
        {
            public List<LogicOP> logicop;
            public List<Query> conditions;
        }
        // 触发技能需要付出的代价
        public class Cost {
            public SQL costRange;
            public double offset;
            public double scale;
            public By costField;
        }
        // 存贮技能所需要的数据信息
        public class SkillInfo
        {
            public SkillEffect skillEffect;
            public int magnitude;
            public Trigger triggerPhrase;
            public SQL skillTarget;
            public Where target;
            public List<Cost> costs;
        }

        // hero数据信息
        public string heroName;
        public int initEnergy;
        public int currentEnergy;
        public List<SkillInfo> Skills;
        public PlayField.FieldPosition currentPosition;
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
                        List<PlayField> effectedField = SkillLib.GetQuery(trigge.card, trigge.triggerSkill.target.conditions, currentPlayer,counterPlayer);
                        EventInfos oppositeDownEvent = new EventInfos(currentPlayer, counterPlayer, trigge.triggerSkill, trigge.card, effectedField);
                        SkillLib.SkillDatabase[trigge.triggerSkill.skillEffect](oppositeDownEvent);
                    }
                    else if (trigge.triggerSkill.triggerPhrase == Trigger.OnSelfDeath && (trigge.card.currentPosition.ownerPlayer == downField.position.ownerPlayer)) {
                        List<PlayField> effectedField = SkillLib.GetQuery(trigge.card, trigge.triggerSkill.target.conditions, currentPlayer, counterPlayer);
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
            List<PlayField> targetField = SkillLib.GetQuery(this, onRoundSkill.skillTarget, currentPlayer, counterPlayer);
            EventInfos onRoundInfo = new EventInfos(currentPlayer, counterPlayer, onRoundSkill, this,targetField);
            SkillLib.SkillDatabase[onRoundSkill.skillEffect](onRoundInfo);
        }
    }
}
