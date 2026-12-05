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
        public HeroCard() {}
        public static void HeroDown(PlayField downField, Player currentPlayer, Player counterPlayer)
        {
            if (Game.triggerFields.ContainsKey(downField)) {
                foreach (var trigge in Game.triggerFields[downField]) {
                    if (trigge.triggerSkill.triggerPhrase == Trigger.OnOppositeDeath && (trigge.card.currentPosition.ownerPlayer != downField.currentHero.currentPosition.ownerPlayer)) {
                        List<PlayField> skillField = SkillLib.GetFields(trigge.card,trigge.triggerSkill.targetShape, currentPlayer, currentPlayer);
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

            List<PlayField> targetField = SkillLib.GetFields(this, onRoundSkill.targetShape, currentPlayer, counterPlayer);
            EventInfos onRoundInfo = new EventInfos(currentPlayer, counterPlayer, onRoundSkill, this,targetField);
            SkillLib.SkillDatabase[onRoundSkill.skillEffect](onRoundInfo);
        }

        public static void TriggeredSkill(EventInfos eventInfos)
        {
            List<PlayField> targetHero = SkillLib.GetFields(eventInfos.executeHero, eventInfos.triggeredSkill.targetShape, eventInfos.currentPlayer, eventInfos.counterPlayer);
            if (eventInfos.triggeredSkill.skillEffect == SkillEffect.Damage)
            {
                foreach (PlayField heroUnit in targetHero)
                {
                    heroUnit.currentHero.currentEnergy -= eventInfos.triggeredSkill.magnitude;
                    if (heroUnit.currentHero.currentEnergy <= 0)
                    {
                        HeroDown(heroUnit, eventInfos.currentPlayer, eventInfos.counterPlayer);
                    }

                    if (heroUnit.currentHero.Skills.FirstOrDefault(s => s.triggerPhrase == Trigger.OnDamage) != null && heroUnit.currentHero.currentEnergy > 0)
                    {
                        TriggeredSkill(eventInfos);
                    }
                }
            }
        }
    }
}
