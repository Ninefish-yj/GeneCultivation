using System;

namespace Code.Combat.Duel
{
    /// <summary>
    /// 决斗结束还原动作计划（纯逻辑，不依赖 Actor / UnityEngine，可无头单测）。
    ///
    /// 背景：原 RestoreOne 遇到死亡单位直接 return，位置、攻击目标、残留控制状态都不复位，
    /// 环境/补刀意外死亡时会留下僵局与残留控制。这里把「存活 / 死亡」两个分支该执行的还原动作
    /// 显式列成计划，运行态服务按计划执行；死亡分支恒不规划复活。
    /// </summary>
    public sealed class DuelRestorePlan
    {
        /// <summary>清掉攻击目标。</summary>
        public bool ClearAttackTarget;
        /// <summary>按开台前血量回血（仅存活分支）。</summary>
        public bool HealToOriginal;
        /// <summary>复位到开台前位置。</summary>
        public bool ResetPosition;
        /// <summary>清掉决斗中残留的控制状态（仅死亡分支；存活分支保留原逻辑不碰状态）。</summary>
        public bool ClearResidualControlStatus;
        /// <summary>是否规划复活：死亡分支恒为 false，复位位置/状态不得把死人拉起来。</summary>
        public bool Revive;

        /// <summary>按单位是否存活生成还原计划。</summary>
        public static DuelRestorePlan For(bool isAlive)
        {
            if (isAlive)
            {
                return new DuelRestorePlan
                {
                    ClearAttackTarget = true,
                    HealToOriginal = true,
                    ResetPosition = true,
                    ClearResidualControlStatus = false,
                    Revive = false
                };
            }

            return new DuelRestorePlan
            {
                ClearAttackTarget = true,
                HealToOriginal = false,
                ResetPosition = true,
                ClearResidualControlStatus = true,
                Revive = false
            };
        }
    }
}
