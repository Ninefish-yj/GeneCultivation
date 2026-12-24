using System;

namespace Code.Realm.AbilityCodex
{
    /// <summary>领域收域原因（0 = 仍在维持）。</summary>
    public enum DomainCloseReason
    {
        /// <summary>未触发收域，继续存续。</summary>
        None = 0,
        /// <summary>施法者死亡。</summary>
        CasterDead = 1,
        /// <summary>施法者失能（眩晕 / 冰冻等控制状态）。</summary>
        CasterIncapacitated = 2,
        /// <summary>施法者远离领域（领域锚点已脱离半径 + 余量）。</summary>
        LeftField = 3,
        /// <summary>施法者脱战超过宽限（战场结束 / 附近已无敌人）。</summary>
        OutOfCombat = 4,
        /// <summary>领域维持预算/灵力耗尽。</summary>
        SustainExhausted = 5,
        /// <summary>领域被更强者在重叠区域压制。</summary>
        SuppressedByStronger = 6,
        /// <summary>同施法者重新施放，旧领域被覆盖。</summary>
        Overwritten = 7,
        /// <summary>被驱散（外部驱散效果 / 主动驱散）。</summary>
        Dispelled = 8,
        /// <summary>战场结束。</summary>
        BattleEnded = 9,
    }

    /// <summary>
    /// 全 136 超能领域 · 运行时收域逻辑（纯判定，集中一处，可单测；不依赖 Unity / Actor / 世界）。
    ///
    /// 用户 2026-12-24 口径：「领域展开的时间应该是不固定的，他有自己收域的逻辑」：
    ///   · 展开段固定 1.05s（动画）；存续段不再由固定名义时长 4.2s 或招式 Duration 定时截断；
    ///   · 持续多久由 <see cref="InitialBudgetSeconds"/>（施法者境界 / 技巧门槛 / 超能品质 / 施放时灵力比例）× <see cref="AdvanceSustain"/> 的消耗速率（战斗中 / 脱战 / 灵力耗尽）决定，每次施放不固定；
    ///   · 收域由 <see cref="Evaluate"/> 集中判定：死亡 / 失能 / 离场 / 脱战 / 耗尽 / 被更强制压 / 同施法者覆盖 / 被驱散 / 战场结束，任一成立即收域；
    ///     覆盖与压制规则集中在 <see cref="SupersedeReason"/>（同施法者重施 → Overwritten；重叠且新域主人境界更高 → SuppressedByStronger）。
    ///   实机由 AbilitySystemManager 每拍调用本类；收域只触发一次（场域从在场列表摘除后再不评估），并同步 ds_domain=false。
    /// </summary>
    public static class DomainSustain
    {
        /// <summary>领域脱离战斗后的宽限（秒）：持续无敌人超过此时长 → OutOfCombat 收域。</summary>
        public const float OutOfCombatGrace = 2.5f;

        /// <summary>战斗牵引距离（格）：施法者该距离内存在敌人视为「在战斗中」。</summary>
        public const float CombatLeashDistance = 10f;

        /// <summary>离场判定余量（格）：施法者与领域锚点距离 &gt; 领域半径 + 余量 → LeftField。</summary>
        public const float FieldLeashExtra = 2f;

        /// <summary>基准维持预算（秒）：六阶 / 门槛 6 / 品质 F / 满灵力 / 持续战斗中的基准；其余条件按比例上下浮动。</summary>
        public const float BaseBudgetSeconds = 10f;
        public const float MinBudgetSeconds = 4.5f;
        public const float MaxBudgetSeconds = 60f;

        /// <summary>维持灵力消耗（点/秒）：领域在场期间每拍从施法者 ds_qi 扣（脱战减半，灵力已空不再扣）。</summary>
        public const float EnergyDrainPerSecond = 2f;

        /// <summary>战斗中维持预算消耗倍率（每秒）。</summary>
        public const float CombatDrainPerSecond = 1.15f;

        /// <summary>脱战时维持预算消耗倍率（每秒，较慢）。</summary>
        public const float PeaceDrainPerSecond = 0.85f;

        /// <summary>灵力耗尽时的额外消耗倍率（x1.8）：维持难以为继，较快收域。</summary>
        public const float EmptyEnergyDrainMultiplier = 1.8f;

        private static float Clamp(float v, float lo, float hi) { return v < lo ? lo : (v > hi ? hi : v); }
        private static float Clamp01(float v) { return v < 0f ? 0f : (v > 1f ? 1f : v); }

        /// <summary>
        /// 一次施放的初始维持预算（秒，不固定）：
        ///   境界越高（≥6 每阶 +18%）、技巧门槛越高（≥6 每级 +8%）、超能品质越高（品质档 0..11 每档 +5%）、施放时灵力越足（0.60~1.15×）越持久。
        /// </summary>
        public static float InitialBudgetSeconds(int pRealmTier, int pTechniqueGate, int pQualityGradeIndex, float pEnergyRatio)
        {
            float realmBonus = 1f + 0.18f * (pRealmTier > 6 ? pRealmTier - 6 : 0);
            float techBonus = 1f + 0.08f * (pTechniqueGate > 6 ? pTechniqueGate - 6 : 0);
            float qualityBonus = 1f + 0.05f * (pQualityGradeIndex > 0 ? pQualityGradeIndex : 0);
            float energyFactor = 0.60f + 0.55f * Clamp01(pEnergyRatio);
            return Clamp(BaseBudgetSeconds * realmBonus * techBonus * qualityBonus * energyFactor, MinBudgetSeconds, MaxBudgetSeconds);
        }

        /// <summary>每秒维持预算消耗：战斗中 1.15/s，脱战 0.85/s；灵力耗尽 ×1.8。</summary>
        public static float DrainPerSecond(bool pInCombat, bool pEnergyEmpty)
        {
            float d = pInCombat ? CombatDrainPerSecond : PeaceDrainPerSecond;
            return pEnergyEmpty ? d * EmptyEnergyDrainMultiplier : d;
        }

        /// <summary>推进维持预算（秒）：pSustainLeft 减去本拍消耗并夹到 0（≤0 即耗尽）。</summary>
        public static float AdvanceSustain(float pSustainLeft, float pDt, bool pInCombat, bool pEnergyEmpty)
        {
            if (pSustainLeft <= 0f) return 0f;
            float dt = pDt > 0f ? pDt : 0f;
            float next = pSustainLeft - DrainPerSecond(pInCombat, pEnergyEmpty) * dt;
            return next > 0f ? next : 0f;
        }

        /// <summary>施放时灵力比例（0..1）：以 100 × 境界 为满灵力基准。</summary>
        public static float EnergyRatio(float pEnergy, int pRealmTier)
        {
            float cap = 100f * (pRealmTier > 0 ? pRealmTier : 1);
            return Clamp01(pEnergy / cap);
        }

        /// <summary>覆盖 / 压制判定：同施法者重施 → Overwritten；两域重叠且新域主人境界更高 → SuppressedByStronger；否则 None。</summary>
        public static DomainCloseReason SupersedeReason(bool pSameCaster, bool pOverlap, int pNewRealmTier, int pOldRealmTier)
        {
            if (pSameCaster) return DomainCloseReason.Overwritten;
            if (pOverlap && pNewRealmTier > pOldRealmTier) return DomainCloseReason.SuppressedByStronger;
            return DomainCloseReason.None;
        }

        /// <summary>
        /// 收域总判定（优先级：死亡 &gt; 失能 &gt; 驱散 &gt; 覆盖 &gt; 被压制 &gt; 离场 &gt; 战场结束 &gt; 耗尽 &gt; 脱战宽限）。
        /// 任一条件成立返回对应原因，全部不成立返回 <see cref="DomainCloseReason.None"/>（继续存续）。
        /// </summary>
        public static DomainCloseReason Evaluate(bool pAlive, bool pIncapacitated, bool pTouchingField, bool pInCombat,
            float pNoEnemySeconds, float pSustainLeft, bool pSuppressed, bool pOverwritten, bool pDispelled, bool pBattleEnded)
        {
            if (!pAlive) return DomainCloseReason.CasterDead;
            if (pIncapacitated) return DomainCloseReason.CasterIncapacitated;
            if (pDispelled) return DomainCloseReason.Dispelled;
            if (pOverwritten) return DomainCloseReason.Overwritten;
            if (pSuppressed) return DomainCloseReason.SuppressedByStronger;
            if (!pTouchingField) return DomainCloseReason.LeftField;
            if (pBattleEnded) return DomainCloseReason.BattleEnded;
            if (pSustainLeft <= 0f) return DomainCloseReason.SustainExhausted;
            if (!pInCombat && pNoEnemySeconds >= OutOfCombatGrace) return DomainCloseReason.OutOfCombat;
            return DomainCloseReason.None;
        }

        public static bool ShouldClose(DomainCloseReason pReason)
        {
            return pReason != DomainCloseReason.None;
        }
    }
}
