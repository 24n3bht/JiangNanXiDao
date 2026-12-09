using System;
using System.Collections.Generic;
using System.Text;

namespace JiangNanXiDao2
{
    // 游戏效果枚举
    public enum SkillEffect { Damage, Heal, HealAfterDamage, Protect, BackToLive, 
        DrawCard,
        AddDamage,
        AddMagnitude
    }

    // 怪兽目标枚举
    public enum Shape { OppositeAll , OppositeRow , OppositeCol, OppositeCrossShape,
        SelfAll, SelfCol, SelfCrossShape, Self, SelfNineCeilSqure,

         TombOne
    }

    // 技能触发阶段枚举
    public enum Trigger { OnRound, OnDamage, OnOppositeDeath, OnDeath, OnOppositeHeal ,OnDeploy, 
        ListenDamage,
        OnSelfDeath,
    }
}
