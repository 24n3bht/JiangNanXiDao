using System;
using System.Collections.Generic;
using System.Text;

namespace JiangNanXiDao2
{
    // 游戏效果枚举
    public enum SkillEffect { 
        //影响英雄的能量
        Damage, Heal, HealAfterDamage,
        //影响英雄技能
        AddMagnitude, MinusMagnitude,
        //影响攻击
        Protect, AddDamage,
        //影响墓地
        BackToLive, Destory,
        //影响手牌
        DrawCard
    }

    // 怪兽目标枚举
    public enum Shape { 
        All,
        OppositeAll , OppositeRow , OppositeCol, OppositeCrossShape,OppositeTShape,OppositeNineCeilSquare,
        SelfAll, SelfCol, SelfCrossShape, Self, SelfNineCeilSquare,

         TombOne
    }

    // 技能触发阶段枚举
    public enum Trigger { OnRound, OnDamage, OnOppositeDeath, OnDeath, OnOppositeHeal ,OnDeploy, 
        ListenDamage,
        OnSelfDeath,
    }
    //选择基准
    public enum By { exist, currentEnergy, initEnergy}
    //选择器
    public enum PickFun { All, Min, Max, CunstomFunc }
    public enum AggregateFun {sum, min, max }
    public enum Check { OppositeCheck, SelfCheck, Const}
    public enum ExamType { Magnitude, Ratio}
    public enum OP {ge, le , eq, gt, lt }
    public enum LogicOP { And, Or, Not}
}
