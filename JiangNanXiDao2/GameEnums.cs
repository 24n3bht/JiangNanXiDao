using System;
using System.Collections.Generic;
using System.Text;

namespace JiangNanXiDao2
{
    // 游戏效果枚举
    public enum SkillEffect { Damage, Heal, HealAfterDamage, Protect }

    // 怪兽目标枚举
    public enum TargetShape { OppositeAll , SelfAll , OppositeRow , OppositeCol , SelfCrossShape }

    // 技能触发阶段枚举
    public enum TriggerPhrase { OnRound, OnDamage}
}
