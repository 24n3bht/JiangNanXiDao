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

        public class SkillInfo
        {
            public class SQLRESULT {
                public class Where {
                    public LogicOP logicop;
                    public 
                }
                public List<By> selects;
                public Shape from;

                public PickFun pickfun;
                public By pickby;
                public int picknumber;
                public Shape shape;
                public By whereby;
                public Judgement where;
            }
            public class CalcCheck:SQLRESULT {
                public AggregateFun aggregate;
                public By calcField;
            }
            public class Judgement {
                public By ls;
                public By rs;
                public double lsscale;
                public double rsscale;
                public double offset;
                public OP op;
            }
            public class CheckAndExam {
                public CalcCheck selfCheck;
                public CalcCheck oppositeCheck;
                public Judgement exam;
                public Dictionary<Check, CalcCheck> sideDict;

                public void BuildDict() {
                    sideDict = new Dictionary<Check, CalcCheck>();
                    if (exam.ls != null) sideDict[exam.ls] = this.selfCheck;
                    if (exam.rs != null) sideDict[exam.rs] = this.oppositeCheck;
                }
            }
            public class Cost:SQLRESULT {
                public double scale;
                public int offset;
                public By costField;
            }

            public SkillEffect skillEffect;
            public int magnitude;
            public List<SQLRESULT> skillTarget;
            public Trigger triggerPhrase;
            public List<CheckAndExam> check;
            public Cost cost;
            public List<SQLRESULT> listenShape; 
        }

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
                        List<PlayField> effectedField = SkillLib.GetQuery(trigge.card, trigge.triggerSkill.skillTarget, currentPlayer,counterPlayer);
                        EventInfos oppositeDownEvent = new EventInfos(currentPlayer, counterPlayer, trigge.triggerSkill, trigge.card, effectedField);
                        SkillLib.SkillDatabase[trigge.triggerSkill.skillEffect](oppositeDownEvent);
                    }
                    else if (trigge.triggerSkill.triggerPhrase == Trigger.OnSelfDeath && (trigge.card.currentPosition.ownerPlayer == downField.position.ownerPlayer)) {
                        List<PlayField> effectedField = SkillLib.GetQuery(trigge.card, trigge.triggerSkill.skillTarget, currentPlayer, counterPlayer);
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
