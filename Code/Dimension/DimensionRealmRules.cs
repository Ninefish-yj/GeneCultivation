using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    public enum DimensionSpaceStage
    {
        None = 0,
        /// <summary>11 阶「维度雏形」：夹层里撬开的一小块立足之地，极小、不可见、仅开辟者自用。</summary>
        Embryo = 1,
        /// <summary>12 阶「维度投影」：能投映主世界的次级空间，可见、可接纳居民、开始有风险事件。</summary>
        Projection = 2,
        /// <summary>13 阶「固化小世界」：由虚转实，可长期定居、孕育能量生命、抗打击更强、可承继。</summary>
        Solidified = 3
    }

    public enum DimensionInvasionOutcome
    {
        Repelled = 0,
        Breached = 1
    }

    public enum DimensionPendingEvent
    {
        None = 0,
        SpaceRift = 1,
        VoidInvasion = 2
    }

    public enum DimensionOwnerDeathOutcome
    {
        /// <summary>雏形/投影：主人陨落即随夹层崩解（固化小世界无主苦撑期满也走这里）。</summary>
        Collapse = 0,
        /// <summary>固化小世界：由 13 阶居民承继。</summary>
        Inherit = 1,
        /// <summary>固化小世界：无人承继，转为无主遗迹苦撑若干年。</summary>
        HeirlessRuin = 2
    }

    /// <summary>迁移/承继判定用的单位快照（纯数据，便于单测）。</summary>
    public struct DimensionActorInfo
    {
        public long Id;
        public int Tier;
        public float Energy;

        public DimensionActorInfo(long pId, int pTier, float pEnergy)
        {
            Id = pId;
            Tier = pTier;
            Energy = pEnergy;
        }
    }

    /// <summary>
    /// 维度空间 v2 纯数值规则（无 UnityEngine / WorldBox 依赖，可单测）。
    /// 结构：世界主维度空间（世界级容器 + 天幕壁障）承载多份次级空间，每个 11 阶+ 开辟者各持一份。
    /// 数值口径：超能能量 = CultivationData.GetEnergy；空间能量 = 每份空间自己的 Energy 钱包。
    /// 总倍率 = 基础倍率 × (1 + 0.2×(等级-1))；能量不稳时腰斩。
    /// 维持费 = 等级 × 100 × 基础倍率 × 阶段系数 × 天幕系数；从该空间自己的能量扣。
    /// 收入 = 基础回复 + 居民贡献 + 空间之主注入（按阶段 50 / 250 / 500）。
    /// </summary>
    public static class DimensionRealmRules
    {
        public const int SchemaVersion = 5;

        // ---------- 尺寸 / 倍率 ----------
        public const int EmbryoBaseSize = 30;
        public const int ProjectionBaseSize = 60;
        public const int SolidifiedBaseSize = 100;
        public const int SizePerLevel = 20;
        public const float LevelMultiplierStep = 0.2f;
        public const float UnstableMultiplierFactor = 0.5f;

        // ---------- 成本 ----------
        public const int UpgradeCost = 10000;
        public const int LifeformCost = 50000;
        /// <summary>能量生命形态持续 180 游戏日 = 3 年（本模组 60 = 1 年）。</summary>
        public const float LifeformDuration = 180f;
        public const int ChargeCostBase = 1000;
        public const int ChargeYield = 100;

        // ---------- 收支 ----------
        public const int BaseEnergyRegen = 10;
        public const int InhabitantEnergyBase = 50;
        public const int MaintenancePerLevel = 100;
        public const float EmbryoUpkeepFactor = 0.5f;
        public const float ProjectionUpkeepFactor = 1.0f;
        public const float SolidifiedUpkeepFactor = 1.5f;
        public const int EmbryoOwnerInjection = 50;
        public const int ProjectionOwnerInjection = 250;
        public const int SolidifiedOwnerInjection = 500;

        public const float MinBonus = 0.5f;
        public const float MaxBonus = 3.0f;

        // ---------- 阶段能力 ----------
        public const int ProjectionResidentCap = 3;
        public const int SolidifiedResidentCap = 6;
        public const float SolidifiedDefenseFactor = 1.25f;
        /// <summary>固化小世界主人陨落且无继承人时，无主遗迹可苦撑的年数。</summary>
        public const int HeirlessRuinYears = 2;

        // ---------- 不稳惩罚 ----------
        public const float UnstableEnergyLossRate = 0.10f;
        public const float UnstableTurbulenceGain = 10f;
        public const float StableTurbulenceDecay = 5f;
        public const float UnstableExpelChance = 0.30f;
        public const float UnstableExpelHpLossRate = 0.15f;
        public const float UnstableOwnerHpLossRate = 0.15f;

        // ---------- 能量潮汐 ----------
        public const int TideEnergyPerLevel = 500;
        public const float TideTurbulenceRelief = 15f;
        public const int TideMinGapYears = 3;
        public const float TideChancePerYear = 0.06f;

        // ---------- 事件节奏（低频 + 前兆） ----------
        public const int SpectacleMinGapYears = 4;
        public const float SpectacleChancePerYear = 0.15f;

        // ---------- 虚空入侵 ----------
        public const float InvasionPlunderRateProjection = 0.30f;
        public const float InvasionPlunderRateSolidified = 0.225f;
        public const float InvasionBreachEnergyLossRate = 0.15f;
        public const float InvasionBreachHpLossRate = 0.20f;
        public const float InvasionBreachOwnerHpLossRate = 0.20f;
        public const float RepelledEnergyGainRate = 0.08f;
        public const float RepelledTurbulenceRelief = 10f;
        public const int InvasionSpoilsPerLevel = 250;

        // ---------- 空间裂缝 ----------
        public const float RiftEnergyLossRateProjection = 0.20f;
        public const float RiftEnergyLossRateSolidified = 0.15f;

        // ---------- 世界天幕 ----------
        public const float VeilMax = 100f;
        public const float VeilThinThreshold = 30f;
        public const float VeilThinUpkeepFactor = 1.25f;
        public const float VeilDecayPerUnstableSpace = 2f;
        public const float VeilRecoveryPerYear = 2f;

        // ---------- 奇观/余波范围 ----------
        public const int AuraRadiusEmbryo = 3;
        public const int AuraRadiusProjection = 8;
        public const int AuraRadiusSolidified = 12;

        // ===================== 阶段 =====================

        /// <summary>境界对应的最高空间阶段：11 雏形、12 投影、13 固化，其余无。</summary>
        public static DimensionSpaceStage StageForTier(int pTier)
        {
            if (pTier >= 13) return DimensionSpaceStage.Solidified;
            if (pTier == 12) return DimensionSpaceStage.Projection;
            if (pTier == 11) return DimensionSpaceStage.Embryo;
            return DimensionSpaceStage.None;
        }

        /// <summary>阶段在 Locales key 中的短名（dim_stage_&lt;key&gt;）。</summary>
        public static string StageLocaleKey(DimensionSpaceStage pStage)
        {
            switch (pStage)
            {
                case DimensionSpaceStage.Embryo: return "dim_stage_embryo";
                case DimensionSpaceStage.Projection: return "dim_stage_projection";
                case DimensionSpaceStage.Solidified: return "dim_stage_solidified";
                default: return "dim_stage_embryo";
            }
        }

        public static bool CanInvite(DimensionSpaceStage pStage)
        {
            return pStage >= DimensionSpaceStage.Projection;
        }

        public static int ResidentCap(DimensionSpaceStage pStage)
        {
            if (pStage >= DimensionSpaceStage.Solidified) return SolidifiedResidentCap;
            if (pStage == DimensionSpaceStage.Projection) return ProjectionResidentCap;
            return 0;
        }

        /// <summary>潮汐 / 裂缝 / 虚空入侵只对投影及以上开放；雏形太小，引不来虚空。</summary>
        public static bool CanHostEvents(DimensionSpaceStage pStage)
        {
            return pStage >= DimensionSpaceStage.Projection;
        }

        public static bool CanCreateLifeform(DimensionSpaceStage pStage)
        {
            return pStage >= DimensionSpaceStage.Solidified;
        }

        public static bool CanBeInherited(DimensionSpaceStage pStage)
        {
            return pStage >= DimensionSpaceStage.Solidified;
        }

        public static bool IsOwnerTierEligible(int pTier)
        {
            return pTier >= 11;
        }

        // ===================== 尺寸 / 倍率 =====================

        public static float ClampBonus(float pBonus)
        {
            if (float.IsNaN(pBonus)) return 1f;
            if (pBonus < MinBonus) return MinBonus;
            if (pBonus > MaxBonus) return MaxBonus;
            return pBonus;
        }

        public static int BaseSizeForStage(DimensionSpaceStage pStage)
        {
            if (pStage >= DimensionSpaceStage.Solidified) return SolidifiedBaseSize;
            if (pStage == DimensionSpaceStage.Projection) return ProjectionBaseSize;
            return EmbryoBaseSize;
        }

        public static int SizeForLevel(DimensionSpaceStage pStage, int pLevel)
        {
            int lv = pLevel < 1 ? 1 : pLevel;
            return BaseSizeForStage(pStage) + (lv - 1) * SizePerLevel;
        }

        public static float LevelMultiplier(int pLevel)
        {
            int lv = pLevel < 1 ? 1 : pLevel;
            return 1f + (lv - 1) * LevelMultiplierStep;
        }

        /// <summary>总修炼倍率（面板展示口径，不含稳定系数）。</summary>
        public static float TotalMultiplier(float pBaseBonus, int pLevel)
        {
            return ClampBonus(pBaseBonus) * LevelMultiplier(pLevel);
        }

        /// <summary>实际生效倍率：能量不稳时腰斩。</summary>
        public static float EffectiveMultiplier(float pBaseBonus, int pLevel, bool pStable)
        {
            float total = TotalMultiplier(pBaseBonus, pLevel);
            return pStable ? total : total * UnstableMultiplierFactor;
        }

        // ===================== 收支 =====================

        public static float StageUpkeepFactor(DimensionSpaceStage pStage)
        {
            if (pStage >= DimensionSpaceStage.Solidified) return SolidifiedUpkeepFactor;
            if (pStage == DimensionSpaceStage.Projection) return ProjectionUpkeepFactor;
            return EmbryoUpkeepFactor;
        }

        /// <summary>天幕稀薄时所有空间维持费上浮 25%。</summary>
        public static float VeilUpkeepFactor(float pVeilIntegrity)
        {
            return pVeilIntegrity < VeilThinThreshold ? VeilThinUpkeepFactor : 1.0f;
        }

        public static float AnnualUpkeep(int pLevel, float pBaseBonus, DimensionSpaceStage pStage, float pVeilIntegrity = VeilMax)
        {
            int lv = pLevel < 1 ? 1 : pLevel;
            return lv * MaintenancePerLevel * ClampBonus(pBaseBonus) * StageUpkeepFactor(pStage) * VeilUpkeepFactor(pVeilIntegrity);
        }

        /// <summary>非主人居民每年贡献：11 阶 50、12 阶 100、13 阶 150。</summary>
        public static int InhabitantIncome(int pTier)
        {
            if (pTier < 11) return 0;
            return InhabitantEnergyBase * (pTier - 10);
        }

        /// <summary>空间之主（开辟者）对自身空间的注入：雏形 50、投影 250、固化 500。</summary>
        public static int OwnerInjection(DimensionSpaceStage pStage)
        {
            if (pStage >= DimensionSpaceStage.Solidified) return SolidifiedOwnerInjection;
            if (pStage == DimensionSpaceStage.Projection) return ProjectionOwnerInjection;
            return EmbryoOwnerInjection;
        }

        public static int AnnualIncome(IReadOnlyList<int> pResidentTiers, DimensionSpaceStage pStage, bool pOwnerAlive)
        {
            int income = BaseEnergyRegen;
            if (pResidentTiers != null)
            {
                for (int i = 0; i < pResidentTiers.Count; i++) income += InhabitantIncome(pResidentTiers[i]);
            }
            if (pOwnerAlive) income += OwnerInjection(pStage);
            return income;
        }

        public static int ChargeCost(int pLevel)
        {
            int lv = pLevel < 1 ? 1 : pLevel;
            return ChargeCostBase * lv;
        }

        public static int UpgradeCostFor(int pLevel)
        {
            return UpgradeCost;
        }

        public static int LifeformCostFor(int pLevel)
        {
            return LifeformCost;
        }

        public static float SettleEnergy(float pCurrent, float pIncome, float pUpkeep)
        {
            float v = pCurrent + pIncome - pUpkeep;
            return v < 0f ? 0f : v;
        }

        /// <summary>结算后是否稳定：空间有主/有居民时，本年总收入（含年初余额）必须够付维持费。</summary>
        public static bool IsStableAfterSettle(float pBefore, float pIncome, float pUpkeep, int pDwellerCount)
        {
            if (pDwellerCount <= 0) return true;
            return pBefore + pIncome >= pUpkeep;
        }

        public static int InhabitantUnstableEnergyLoss(float pEnergy)
        {
            if (pEnergy <= 0f) return 0;
            return (int)Math.Floor(pEnergy * UnstableEnergyLossRate);
        }

        // ===================== 主人陨落 / 承继 =====================

        public static DimensionOwnerDeathOutcome ResolveOwnerDeath(DimensionSpaceStage pStage, bool pHasHeir)
        {
            if (!CanBeInherited(pStage)) return DimensionOwnerDeathOutcome.Collapse;
            return pHasHeir ? DimensionOwnerDeathOutcome.Inherit : DimensionOwnerDeathOutcome.HeirlessRuin;
        }

        /// <summary>从居民里挑承继者：需 13 阶，先比阶位再比超能能量，仍平则取 id 最小者（结果确定）。</summary>
        public static long PickHeir(IReadOnlyList<DimensionActorInfo> pResidents)
        {
            long bestId = -1;
            int bestTier = 0;
            float bestEnergy = -1f;
            if (pResidents != null)
            {
                for (int i = 0; i < pResidents.Count; i++)
                {
                    DimensionActorInfo c = pResidents[i];
                    if (c.Tier < 13) continue;
                    if (c.Tier > bestTier
                        || (c.Tier == bestTier && c.Energy > bestEnergy)
                        || (c.Tier == bestTier && Math.Abs(c.Energy - bestEnergy) < 0.001f && (bestId < 0 || c.Id < bestId)))
                    {
                        bestId = c.Id;
                        bestTier = c.Tier;
                        bestEnergy = c.Energy;
                    }
                }
            }
            return bestId;
        }

        // ===================== 旧档 v1 迁移 =====================

        /// <summary>
        /// 旧 v1 单空间 meta 归谁：原主人若还在世且 ≥11 阶则归原主人；
        /// 否则归世界内阶位最高的 11 阶+ 存活者（同阶比超能能量，仍平取 id 最小，结果确定）；无则返回 -1（不保留）。
        /// </summary>
        public static long PickMigrationOwner(long pV1OwnerId, IReadOnlyList<DimensionActorInfo> pCandidates)
        {
            if (pCandidates == null || pCandidates.Count == 0) return -1;
            long bestId = -1;
            int bestTier = 0;
            float bestEnergy = -1f;
            for (int i = 0; i < pCandidates.Count; i++)
            {
                DimensionActorInfo c = pCandidates[i];
                if (c.Tier < 11) continue;
                if (c.Id == pV1OwnerId) return c.Id;
                if (c.Tier > bestTier
                    || (c.Tier == bestTier && c.Energy > bestEnergy)
                    || (c.Tier == bestTier && Math.Abs(c.Energy - bestEnergy) < 0.001f && (bestId < 0 || c.Id < bestId)))
                {
                    bestId = c.Id;
                    bestTier = c.Tier;
                    bestEnergy = c.Energy;
                }
            }
            return bestId;
        }

        // ===================== 虚空入侵 =====================

        /// <summary>单名修者防守战力：11 阶 35、12 阶 60、13 阶 85。</summary>
        public static int UnitDefensePower(int pTier)
        {
            if (pTier < 11) return 0;
            return 35 + (pTier - 11) * 25;
        }

        /// <summary>空间总防守：域内修者战力之和 × 阶段系数（固化小世界 ×1.25）。</summary>
        public static int DefensePower(IReadOnlyList<int> pDwellerTiers, DimensionSpaceStage pStage = DimensionSpaceStage.Projection)
        {
            int sum = 0;
            if (pDwellerTiers != null)
            {
                for (int i = 0; i < pDwellerTiers.Count; i++) sum += UnitDefensePower(pDwellerTiers[i]);
            }
            if (pStage >= DimensionSpaceStage.Solidified) sum = (int)Math.Round(sum * SolidifiedDefenseFactor);
            return sum;
        }

        /// <summary>入侵强度随空间等级水涨船高：1 级 62，5 级 150，10 级 260。</summary>
        public static int InvasionStrength(int pLevel)
        {
            int lv = pLevel < 1 ? 1 : pLevel;
            return 40 + lv * 22;
        }

        public static int InvaderCountForLevel(int pLevel)
        {
            int lv = pLevel < 1 ? 1 : pLevel;
            int n = 1 + (lv - 1) / 2;
            return n > 4 ? 4 : n;
        }

        public static DimensionInvasionOutcome ResolveInvasion(int pDefense, int pAttack)
        {
            return pDefense >= pAttack ? DimensionInvasionOutcome.Repelled : DimensionInvasionOutcome.Breached;
        }

        public static float InvasionPlunderRate(DimensionSpaceStage pStage)
        {
            return pStage >= DimensionSpaceStage.Solidified ? InvasionPlunderRateSolidified : InvasionPlunderRateProjection;
        }

        public static int InvasionPlunder(float pSpaceEnergy, DimensionSpaceStage pStage)
        {
            if (pSpaceEnergy <= 0f) return 0;
            return (int)Math.Floor(pSpaceEnergy * InvasionPlunderRate(pStage));
        }

        public static int InvasionSpoils(int pLevel)
        {
            int lv = pLevel < 1 ? 1 : pLevel;
            return InvasionSpoilsPerLevel * lv;
        }

        /// <summary>失守时被拖入虚空的非主人居民数：只要域内还有非主人居民，至少折损 1 人（改人口）。</summary>
        public static int BreachCasualtyCount(int pNonOwnerResidents)
        {
            return pNonOwnerResidents > 0 ? 1 : 0;
        }

        // ===================== 空间裂缝 / 潮汐 =====================

        public static float RiftEnergyLossRate(DimensionSpaceStage pStage)
        {
            return pStage >= DimensionSpaceStage.Solidified ? RiftEnergyLossRateSolidified : RiftEnergyLossRateProjection;
        }

        public static int RiftEnergyLoss(float pSpaceEnergy, DimensionSpaceStage pStage)
        {
            if (pSpaceEnergy <= 0f) return 0;
            return (int)Math.Floor(pSpaceEnergy * RiftEnergyLossRate(pStage));
        }

        public static int TideEnergyGain(int pLevel)
        {
            int lv = pLevel < 1 ? 1 : pLevel;
            return TideEnergyPerLevel * lv;
        }

        // ===================== 世界天幕 =====================

        public static float VeilIntegrityStep(float pIntegrity, int pSpaceCount, int pUnstableCount)
        {
            float v = pIntegrity;
            if (v < 0f) v = 0f;
            if (pSpaceCount > 0 && pUnstableCount > 0)
                v -= VeilDecayPerUnstableSpace * pUnstableCount;
            else
                v += VeilRecoveryPerYear;
            if (v < 0f) v = 0f;
            if (v > VeilMax) v = VeilMax;
            return v;
        }

        public static bool IsVeilThin(float pIntegrity)
        {
            return pIntegrity < VeilThinThreshold;
        }

        /// <summary>奇观余波半径：雏形仅主人身边微光（3 格）、投影 8 格、固化 12 格。</summary>
        public static int AuraRadius(DimensionSpaceStage pStage)
        {
            if (pStage >= DimensionSpaceStage.Solidified) return AuraRadiusSolidified;
            if (pStage == DimensionSpaceStage.Projection) return AuraRadiusProjection;
            return AuraRadiusEmbryo;
        }
    }
}
