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
        public PlayField.FieldPosition currentPosition;
        public class SkillInfo
        {
            public SkillEffect skillEffect;
            public int magnitude;
            public Shape targetShape;
            public Trigger triggerPhrase;
            public Shape ?  listenShape { get; set; } 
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
                        List<PlayField> effectedField = SkillLib.GetFields(trigge.card, trigge.triggerSkill.targetShape, currentPlayer,counterPlayer);
                        EventInfos oppositeDownEvent = new EventInfos(currentPlayer, counterPlayer, trigge.triggerSkill, trigge.card, effectedField);
                        SkillLib.SkillDatabase[trigge.triggerSkill.skillEffect](oppositeDownEvent);
                    }
                    else if (trigge.triggerSkill.triggerPhrase == Trigger.OnSelfDeath && (trigge.card.currentPosition.ownerPlayer == downField.position.ownerPlayer)) {
                        List<PlayField> effectedField = SkillLib.GetFields(trigge.card, trigge.triggerSkill.targetShape, currentPlayer, counterPlayer);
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

            List<PlayField> targetField = SkillLib.GetFields(this, onRoundSkill.targetShape, currentPlayer, counterPlayer);
            EventInfos onRoundInfo = new EventInfos(currentPlayer, counterPlayer, onRoundSkill, this,targetField);
            SkillLib.SkillDatabase[onRoundSkill.skillEffect](onRoundInfo);
        }
    }
}
