using System;
using System.Collections.Generic;
using System.Text;

namespace JiangNanXiDao2
{

    class EventInfos(Player currentPlayer, Player counterPlayer, HeroCard.SkillInfo triggeredSkill, HeroCard executeHero, List<PlayField> targetField = null)
    {
        public Player currentPlayer = currentPlayer;
        public Player counterPlayer = counterPlayer;
        public HeroCard.SkillInfo triggeredSkill = triggeredSkill;
        public List<PlayField> targetField = targetField;
        public HeroCard executeHero = executeHero;
    }

    class FieldInfos(Player currentPlayer, Player counterPlayer) {
        public Player currentPlayer = currentPlayer;
        public Player oppositePlayer = counterPlayer;
    }
}
