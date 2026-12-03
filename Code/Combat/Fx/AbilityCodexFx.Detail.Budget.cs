using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        // ============================================================
        // 细节层浮尘预算助手（跨 Pattern 共享，纯计算，不 spawn）
        //
        // 背景：此前 Detail 浮尘寿命只随 pTime(TimeMult) 缩放、计数走 Rich 开关，
        // 长寿命领域/高阶段的浮尘会早于主图消散。本片样板先抽出共享预算助手，
        // 仅在 Burst 一个 Detail 接线；其余 Pattern 在下一片铺开。
        // ============================================================

        // 浮尘统一削减档：较现状计数/寿命各降一档（详见下两助手注释）。
        private const int DustCountCut = 1;
        private const float DustLifeCut = 0.8f;

        // 保守下限：现状各 Detail 浮尘寿命系数区间 0.7~1.0 × pTime（Impact/Projectile 0.7、
        // Wave 0.8、Burst/Summon/Attach 0.9、Field/Buff 1.0）；最低档 0.7 × pTime 的 70%
        // = 0.49 × pTime，作为信封对齐后寿命的地板，避免信封取值偏小把浮尘压得过短。
        private const float DustLifeFloorCoef = 0.7f * 0.7f;

        // 上限：现状浮尘寿命最高档 1.0 × pTime。高阶段信封存在 Life 5.0~9.8 / Settle 2.86
        // 的离群值（Death/Fate/Perception 等 stage3），若不封顶浮尘会滞留十余秒，远超 transient
        // 尘团观感；对齐现状上限封 1.0 × pTime，离群信封只作用于主图、不拖长浮尘。
        private const float DustLifeCeilCoef = 1.0f;

        /// <summary>
        /// 细节层浮尘计数：基础档取 Rich(pRich,pLow)；信封 Count>1 时取 Min(基础档, Count)；
        /// 再统一降一档（高配/低配各 −1，下限 1）。pFx 为 null 时回落纯 Rich 档再降一档。
        /// </summary>
        internal static int DetailDustCount(CodexStageFx pFx, int pRich, int pLow)
        {
            int count = Rich(pRich, pLow);
            if (pFx != null && pFx.Count > 1)
            {
                count = Mathf.Min(count, pFx.Count);
            }
            return Mathf.Max(1, count - DustCountCut);
        }

        /// <summary>
        /// 细节层浮尘寿命：信封基准优先 Life(p[9],>0)，回落 Settle(p[4],>0)，再回落 pTime；
        /// 统一削减系数 0.8。
        ///
        /// 量纲口径（已核对既有消费方与样本规格）：Life/Settle 为纯系数，需再乘 pTime。
        /// 依据：AbilityCodexFx.cs:78 `life = Mathf.Max(0.12f, fx.Life * time)`；
        /// Timeline.cs:61 `settle = fx.Settle * e.Time`；Impact.cs:141
        /// `(pFx.Impact + pFx.Settle * 0.6f) * pTime`——三处既有代码均为「信封值 × time」。
        /// 样本取值（AbilityCodexFxSpecData.Element.cs sprite_001）：
        ///   段1 Life=0.60 / Settle=0.50 / TimeMult=1.00；段2 0.81 / 0.68 / 1.18；
        ///   段3 1.14 / 0.95 / 1.52。Life 全样本 0.55~9.8、Settle 0.50~2.86、TimeMult 1.0~2.6，
        /// 与现状浮尘寿命（0.7~1.0 × pTime）同量纲（相对系数），故保留 ×pTime，不再按绝对时长处理。
        /// 信封字段均缺失时不再二次乘 pTime（避免 pTime 自乘平方），直接以 pTime 为寿命基准再削减。
        /// 保守地板：不短于现状最低档（0.7 × pTime）的 70%，即 0.49 × pTime。
        /// </summary>
        internal static float DetailDustLife(CodexStageFx pFx, float pTime)
        {
            float envelope;
            if (pFx != null && pFx.Life > 0f)
            {
                envelope = pFx.Life * DustLifeCut * pTime;
            }
            else if (pFx != null && pFx.Settle > 0f)
            {
                envelope = pFx.Settle * DustLifeCut * pTime;
            }
            else
            {
                // 无信封字段：pTime 直接作寿命基准，只套削减系数，不再乘第二次 pTime。
                envelope = pTime * DustLifeCut;
            }
            float floor = DustLifeFloorCoef * pTime;
            float ceil = DustLifeCeilCoef * pTime;
            return Mathf.Clamp(envelope, floor, ceil);
        }
    }
}
