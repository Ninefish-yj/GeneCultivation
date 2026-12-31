#if UNIT_TESTS
using System.Collections.Generic;
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>维度空间 v2 纯规则单测：每个 11 阶+ 一份次级空间，按阶段（雏形/投影/固化）分化能力与数值。</summary>
    public class DimensionRealmRulesTests
    {
        // ---------- 阶段映射与能力门槛 ----------

        [Fact]
        public void Stage_Maps_From_Tier_11_12_13()
        {
            Assert.Equal(DimensionSpaceStage.None, DimensionRealmRules.StageForTier(10));
            Assert.Equal(DimensionSpaceStage.Embryo, DimensionRealmRules.StageForTier(11));
            Assert.Equal(DimensionSpaceStage.Projection, DimensionRealmRules.StageForTier(12));
            Assert.Equal(DimensionSpaceStage.Solidified, DimensionRealmRules.StageForTier(13));
            Assert.Equal(DimensionSpaceStage.Solidified, DimensionRealmRules.StageForTier(15));
            Assert.Equal("dim_stage_embryo", DimensionRealmRules.StageLocaleKey(DimensionSpaceStage.Embryo));
            Assert.Equal("dim_stage_projection", DimensionRealmRules.StageLocaleKey(DimensionSpaceStage.Projection));
            Assert.Equal("dim_stage_solidified", DimensionRealmRules.StageLocaleKey(DimensionSpaceStage.Solidified));
        }

        [Fact]
        public void Stage_Capabilities_Differentiate_Three_Forms()
        {
            // 雏形：只供主人自用，不可邀居民、不可有事件、不可造物
            Assert.False(DimensionRealmRules.CanInvite(DimensionSpaceStage.Embryo));
            Assert.Equal(0, DimensionRealmRules.ResidentCap(DimensionSpaceStage.Embryo));
            Assert.False(DimensionRealmRules.CanHostEvents(DimensionSpaceStage.Embryo));
            Assert.False(DimensionRealmRules.CanCreateLifeform(DimensionSpaceStage.Embryo));
            Assert.False(DimensionRealmRules.CanBeInherited(DimensionSpaceStage.Embryo));

            // 投影：可邀居民（3 席）、有风险事件，但不可造物、不可承继
            Assert.True(DimensionRealmRules.CanInvite(DimensionSpaceStage.Projection));
            Assert.Equal(3, DimensionRealmRules.ResidentCap(DimensionSpaceStage.Projection));
            Assert.True(DimensionRealmRules.CanHostEvents(DimensionSpaceStage.Projection));
            Assert.False(DimensionRealmRules.CanCreateLifeform(DimensionSpaceStage.Projection));
            Assert.False(DimensionRealmRules.CanBeInherited(DimensionSpaceStage.Projection));

            // 固化：6 席、可造物、可承继
            Assert.True(DimensionRealmRules.CanInvite(DimensionSpaceStage.Solidified));
            Assert.Equal(6, DimensionRealmRules.ResidentCap(DimensionSpaceStage.Solidified));
            Assert.True(DimensionRealmRules.CanHostEvents(DimensionSpaceStage.Solidified));
            Assert.True(DimensionRealmRules.CanCreateLifeform(DimensionSpaceStage.Solidified));
            Assert.True(DimensionRealmRules.CanBeInherited(DimensionSpaceStage.Solidified));
            Assert.False(DimensionRealmRules.IsOwnerTierEligible(10));
            Assert.True(DimensionRealmRules.IsOwnerTierEligible(11));
        }

        // ---------- 尺寸 / 倍率 ----------

        [Fact]
        public void Size_Starts_From_Stage_Base_And_Grows_Twenty_Per_Level()
        {
            Assert.Equal(30, DimensionRealmRules.SizeForLevel(DimensionSpaceStage.Embryo, 1));
            Assert.Equal(50, DimensionRealmRules.SizeForLevel(DimensionSpaceStage.Embryo, 2));
            Assert.Equal(60, DimensionRealmRules.SizeForLevel(DimensionSpaceStage.Projection, 1));
            Assert.Equal(100, DimensionRealmRules.SizeForLevel(DimensionSpaceStage.Solidified, 1));
            Assert.Equal(200, DimensionRealmRules.SizeForLevel(DimensionSpaceStage.Solidified, 6));
            Assert.Equal(100, DimensionRealmRules.SizeForLevel(DimensionSpaceStage.Solidified, 0));
        }

        [Fact]
        public void Total_Multiplier_Combines_Base_And_Level()
        {
            Assert.Equal(1.0, DimensionRealmRules.TotalMultiplier(1.0f, 1), 3);
            Assert.Equal(1.6, DimensionRealmRules.TotalMultiplier(1.0f, 4), 3);
            Assert.Equal(2.94, DimensionRealmRules.TotalMultiplier(2.1f, 3), 3);
        }

        [Fact]
        public void Unstable_Halves_Effective_Multiplier()
        {
            float stable = DimensionRealmRules.EffectiveMultiplier(2.0f, 3, true);
            float unstable = DimensionRealmRules.EffectiveMultiplier(2.0f, 3, false);
            Assert.Equal(2.8, stable, 3);
            Assert.Equal(1.4, unstable, 3);
            Assert.Equal(stable * 0.5f, unstable, 3);
        }

        // ---------- 收支 ----------

        [Fact]
        public void Upkeep_Differs_By_Stage_Bonus_And_Level()
        {
            // 雏形 0.5× / 投影 1.0× / 固化 1.5×
            Assert.Equal(50f, DimensionRealmRules.AnnualUpkeep(1, 1.0f, DimensionSpaceStage.Embryo), 2);
            Assert.Equal(100f, DimensionRealmRules.AnnualUpkeep(1, 1.0f, DimensionSpaceStage.Projection), 2);
            Assert.Equal(150f, DimensionRealmRules.AnnualUpkeep(1, 1.0f, DimensionSpaceStage.Solidified), 2);
            Assert.Equal(300f, DimensionRealmRules.AnnualUpkeep(1, 3.0f, DimensionSpaceStage.Projection), 2);
            Assert.Equal(450f, DimensionRealmRules.AnnualUpkeep(3, 1.5f, DimensionSpaceStage.Projection), 2);
            // 天幕稀薄（<30）时全员维持费 +25%
            Assert.Equal(125f, DimensionRealmRules.AnnualUpkeep(1, 1.0f, DimensionSpaceStage.Projection, 29.9f), 2);
            Assert.Equal(100f, DimensionRealmRules.AnnualUpkeep(1, 1.0f, DimensionSpaceStage.Projection, 30f), 2);
        }

        [Fact]
        public void Income_Is_Regen_Plus_Residents_Plus_Stage_Owner_Injection()
        {
            Assert.Equal(50, DimensionRealmRules.InhabitantIncome(11));
            Assert.Equal(100, DimensionRealmRules.InhabitantIncome(12));
            Assert.Equal(150, DimensionRealmRules.InhabitantIncome(13));
            Assert.Equal(0, DimensionRealmRules.InhabitantIncome(10));

            Assert.Equal(50, DimensionRealmRules.OwnerInjection(DimensionSpaceStage.Embryo));
            Assert.Equal(250, DimensionRealmRules.OwnerInjection(DimensionSpaceStage.Projection));
            Assert.Equal(500, DimensionRealmRules.OwnerInjection(DimensionSpaceStage.Solidified));

            // 雏形 Lv1 无居民：10 + 50 = 60 ≥ 维持费 50（不是纯白嫖，调高倍率/等级会入不敷出）
            Assert.Equal(60, DimensionRealmRules.AnnualIncome(new List<int>(), DimensionSpaceStage.Embryo, true));
            // 投影 Lv1：10 + 250 = 260；三名居民（11/12/13）：+300
            Assert.Equal(260, DimensionRealmRules.AnnualIncome(new List<int>(), DimensionSpaceStage.Projection, true));
            Assert.Equal(560, DimensionRealmRules.AnnualIncome(new List<int> { 11, 12, 13 }, DimensionSpaceStage.Projection, true));
            // 固化 Lv1 无居民：10 + 500 = 510
            Assert.Equal(510, DimensionRealmRules.AnnualIncome(new List<int>(), DimensionSpaceStage.Solidified, true));
            // 无主遗迹（主人不在）：没有主人注入
            Assert.Equal(10, DimensionRealmRules.AnnualIncome(new List<int>(), DimensionSpaceStage.Solidified, false));
            Assert.Equal(60, DimensionRealmRules.AnnualIncome(new List<int> { 11 }, DimensionSpaceStage.Solidified, false));
        }

        [Fact]
        public void Charge_Cost_Scales_With_Level()
        {
            Assert.Equal(1000, DimensionRealmRules.ChargeCost(1));
            Assert.Equal(5000, DimensionRealmRules.ChargeCost(5));
            Assert.Equal(100, DimensionRealmRules.ChargeYield);
        }

        [Fact]
        public void Settlement_Clamps_Energy_And_Detects_Stability()
        {
            Assert.Equal(810f, DimensionRealmRules.SettleEnergy(100f, 810f, 100f), 2);
            Assert.Equal(0f, DimensionRealmRules.SettleEnergy(0f, 50f, 100f), 2);

            Assert.True(DimensionRealmRules.IsStableAfterSettle(0f, 810f, 100f, 1));
            Assert.False(DimensionRealmRules.IsStableAfterSettle(0f, 50f, 100f, 1));
            // 空空间不判不稳
            Assert.True(DimensionRealmRules.IsStableAfterSettle(0f, 10f, 0f, 0));
            // 存粮可垫付一年
            Assert.True(DimensionRealmRules.IsStableAfterSettle(60f, 50f, 100f, 1));
            Assert.False(DimensionRealmRules.IsStableAfterSettle(49f, 50f, 100f, 1));
        }

        [Fact]
        public void Unstable_Year_Burns_Ten_Percent_Of_Energy()
        {
            Assert.Equal(100, DimensionRealmRules.InhabitantUnstableEnergyLoss(1000f));
            Assert.Equal(0, DimensionRealmRules.InhabitantUnstableEnergyLoss(9f));
            Assert.Equal(0, DimensionRealmRules.InhabitantUnstableEnergyLoss(0f));
            Assert.Equal(10f, DimensionRealmRules.UnstableTurbulenceGain, 2);
            Assert.Equal(5f, DimensionRealmRules.StableTurbulenceDecay, 2);
            Assert.Equal(0.30f, DimensionRealmRules.UnstableExpelChance, 2);
            Assert.Equal(0.15f, DimensionRealmRules.UnstableOwnerHpLossRate, 2);
        }

        [Fact]
        public void Upgrade_And_Lifeform_Costs_Stay_As_Documented()
        {
            Assert.Equal(10000, DimensionRealmRules.UpgradeCostFor(1));
            Assert.Equal(50000, DimensionRealmRules.LifeformCostFor(5));
            Assert.Equal(180f, DimensionRealmRules.LifeformDuration, 2);
        }

        // ---------- 主人陨落 / 承继 ----------

        [Fact]
        public void Owner_Death_Collapses_Embryo_And_Projection_But_Solidified_Can_Inherit_Or_Ruin()
        {
            Assert.Equal(DimensionOwnerDeathOutcome.Collapse, DimensionRealmRules.ResolveOwnerDeath(DimensionSpaceStage.Embryo, true));
            Assert.Equal(DimensionOwnerDeathOutcome.Collapse, DimensionRealmRules.ResolveOwnerDeath(DimensionSpaceStage.Projection, true));
            Assert.Equal(DimensionOwnerDeathOutcome.Inherit, DimensionRealmRules.ResolveOwnerDeath(DimensionSpaceStage.Solidified, true));
            Assert.Equal(DimensionOwnerDeathOutcome.HeirlessRuin, DimensionRealmRules.ResolveOwnerDeath(DimensionSpaceStage.Solidified, false));
            Assert.Equal(2, DimensionRealmRules.HeirlessRuinYears);
        }

        [Fact]
        public void Heir_Requires_Tier_13_And_Picks_Highest_Tier_Energy_Then_Lowest_Id()
        {
            var candidates = new List<DimensionActorInfo>
            {
                new DimensionActorInfo(10, 12, 999999f), // 12 阶不算继承者
                new DimensionActorInfo(11, 13, 500f),
                new DimensionActorInfo(12, 13, 800f),
                new DimensionActorInfo(13, 13, 800f),
            };
            Assert.Equal(-1, DimensionRealmRules.PickHeir(new List<DimensionActorInfo> { new DimensionActorInfo(10, 12, 1f) }));
            Assert.Equal(12, DimensionRealmRules.PickHeir(candidates));
            Assert.Equal(-1, DimensionRealmRules.PickHeir(new List<DimensionActorInfo>()));
        }

        // ---------- 虚空入侵 / 裂缝 / 潮汐 ----------

        [Fact]
        public void Defense_And_Invasion_Scaling_Including_Solidified_Bonus()
        {
            Assert.Equal(35, DimensionRealmRules.UnitDefensePower(11));
            Assert.Equal(60, DimensionRealmRules.UnitDefensePower(12));
            Assert.Equal(85, DimensionRealmRules.UnitDefensePower(13));
            Assert.Equal(0, DimensionRealmRules.UnitDefensePower(10));

            Assert.Equal(85, DimensionRealmRules.DefensePower(new List<int> { 13 }));
            Assert.Equal(180, DimensionRealmRules.DefensePower(new List<int> { 11, 12, 13 }));
            // 固化小世界抗打击更强：防守 ×1.25
            Assert.Equal(225, DimensionRealmRules.DefensePower(new List<int> { 11, 12, 13 }, DimensionSpaceStage.Solidified));

            Assert.Equal(62, DimensionRealmRules.InvasionStrength(1));
            Assert.Equal(150, DimensionRealmRules.InvasionStrength(5));
            Assert.Equal(260, DimensionRealmRules.InvasionStrength(10));

            Assert.Equal(DimensionInvasionOutcome.Repelled, DimensionRealmRules.ResolveInvasion(260, 62));
            Assert.Equal(DimensionInvasionOutcome.Repelled, DimensionRealmRules.ResolveInvasion(260, 150));
            Assert.Equal(DimensionInvasionOutcome.Breached, DimensionRealmRules.ResolveInvasion(85, 150));
        }

        [Fact]
        public void Invader_Count_Grows_And_Caps_At_Four()
        {
            Assert.Equal(1, DimensionRealmRules.InvaderCountForLevel(1));
            Assert.Equal(2, DimensionRealmRules.InvaderCountForLevel(3));
            Assert.Equal(3, DimensionRealmRules.InvaderCountForLevel(5));
            Assert.Equal(4, DimensionRealmRules.InvaderCountForLevel(7));
            Assert.Equal(4, DimensionRealmRules.InvaderCountForLevel(10));
        }

        [Fact]
        public void Breach_Plunders_And_Solidified_Reduces_Losses()
        {
            Assert.Equal(300, DimensionRealmRules.InvasionPlunder(1000f, DimensionSpaceStage.Projection));
            Assert.Equal(225, DimensionRealmRules.InvasionPlunder(1000f, DimensionSpaceStage.Solidified));
            Assert.Equal(0, DimensionRealmRules.InvasionPlunder(0f, DimensionSpaceStage.Projection));
            Assert.Equal(750, DimensionRealmRules.InvasionSpoils(3));
            Assert.Equal(1, DimensionRealmRules.BreachCasualtyCount(2));
            Assert.Equal(1, DimensionRealmRules.BreachCasualtyCount(1));
            Assert.Equal(0, DimensionRealmRules.BreachCasualtyCount(0));
            Assert.Equal(0.30f, DimensionRealmRules.InvasionPlunderRate(DimensionSpaceStage.Projection), 3);
            Assert.Equal(0.225f, DimensionRealmRules.InvasionPlunderRate(DimensionSpaceStage.Solidified), 3);
            Assert.Equal(0.15f, DimensionRealmRules.InvasionBreachEnergyLossRate, 3);
        }

        [Fact]
        public void Rift_Loss_Differs_By_Stage()
        {
            Assert.Equal(200, DimensionRealmRules.RiftEnergyLoss(1000f, DimensionSpaceStage.Projection));
            Assert.Equal(150, DimensionRealmRules.RiftEnergyLoss(1000f, DimensionSpaceStage.Solidified));
            Assert.Equal(0.20f, DimensionRealmRules.RiftEnergyLossRate(DimensionSpaceStage.Projection), 3);
            Assert.Equal(0.15f, DimensionRealmRules.RiftEnergyLossRate(DimensionSpaceStage.Solidified), 3);
        }

        [Fact]
        public void Tide_Gain_Scales_With_Level()
        {
            Assert.Equal(500, DimensionRealmRules.TideEnergyGain(1));
            Assert.Equal(2000, DimensionRealmRules.TideEnergyGain(4));
            Assert.Equal(15f, DimensionRealmRules.TideTurbulenceRelief, 2);
        }

        // ---------- 世界天幕 ----------

        [Fact]
        public void World_Veil_Decays_With_Unstable_Spaces_And_Recovers_When_Steady()
        {
            Assert.Equal(100f, DimensionRealmRules.VeilIntegrityStep(100f, 2, 0), 2);
            Assert.Equal(96f, DimensionRealmRules.VeilIntegrityStep(100f, 2, 2), 2);
            Assert.Equal(0f, DimensionRealmRules.VeilIntegrityStep(2f, 2, 3), 2);
            Assert.Equal(50f, DimensionRealmRules.VeilIntegrityStep(48f, 1, 0), 2);
            Assert.True(DimensionRealmRules.IsVeilThin(29.9f));
            Assert.False(DimensionRealmRules.IsVeilThin(30f));
            Assert.Equal(1.25f, DimensionRealmRules.VeilUpkeepFactor(10f), 3);
            Assert.Equal(1.0f, DimensionRealmRules.VeilUpkeepFactor(80f), 3);
            Assert.Equal(3, DimensionRealmRules.AuraRadius(DimensionSpaceStage.Embryo));
            Assert.Equal(DimensionRealmRules.AuraRadiusProjection, DimensionRealmRules.AuraRadius(DimensionSpaceStage.Projection));
            Assert.Equal(12, DimensionRealmRules.AuraRadius(DimensionSpaceStage.Solidified));
        }

        [Fact]
        public void Bonus_Clamp_Keeps_Range_And_Defaults_NaN()
        {
            Assert.Equal(0.5f, DimensionRealmRules.ClampBonus(0.1f), 3);
            Assert.Equal(3.0f, DimensionRealmRules.ClampBonus(9f), 3);
            Assert.Equal(1.0f, DimensionRealmRules.ClampBonus(float.NaN), 3);
            Assert.Equal(1.5f, DimensionRealmRules.ClampBonus(1.5f), 3);
            Assert.Equal(0.5f, DimensionRealmRules.MinBonus, 3);
            Assert.Equal(3.0f, DimensionRealmRules.MaxBonus, 3);
        }
    }
}
#endif
