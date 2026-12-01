using System;
using System.Collections.Generic;
using System.Text;

namespace JiangNanXiDao2
{
    // 游戏效果枚举
    public enum SkillEffect { Damage, Heal, HealAfterDamage, Protect, BackToLive }

    // 怪兽目标枚举
    public enum TargetShape { OppositeAll , SelfAll , OppositeRow , OppositeCol , SelfCrossShape,Self, TombOne }

    // 技能触发阶段枚举
    public enum TriggerPhrase { OnRound, OnDamage, OnOppositeDeath, OnDeath}
}
