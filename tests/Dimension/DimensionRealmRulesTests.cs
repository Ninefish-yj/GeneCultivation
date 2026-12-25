using System.Collections.Generic;
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    public class DimensionRealmRulesTests
    {
        [Fact]
        public void Size_Grows_Twenty_Per_Level()
        {
            Assert.Equal(100, DimensionRealmRules.SizeForLevel(1));
            Assert.Equal(120, DimensionRealmRules.SizeForLevel(2));
            Assert.Equal(200, DimensionRealmRules.SizeForLevel(6));
            Assert.Equal(100, DimensionRealmRules.SizeForLevel(0));
        }

        [Fact]
        public void Total_Multiplier_Combines_Base_And_Level()
        {
            Assert.Equal(1.0, DimensionRealmRules.TotalMultiplier(1.0f, 1), 3);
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

        [Fact]
        public void Upkeep_Rises_With_Level_And_Base_Bonus()
        {
            Assert.Equal(100f, DimensionRealmRules.AnnualUpkeep(1, 1.0f), 2);
            Assert.Equal(300f, DimensionRealmRules.AnnualUpkeep(1, 3.0f), 2);
            Assert.Equal(450f, DimensionRealmRules.AnnualUpkeep(3, 1.5f), 2);
            // 倍率收益与维持费同向：开 3.0x 的维持费是 0.5x 的 6 倍
            Assert.Equal(6f, DimensionRealmRules.AnnualUpkeep(2, 3.0f) / DimensionRealmRules.AnnualUpkeep(2, 0.5f), 2);
        }

        [Fact]
        public void Income_Comes_From_Regen_Inhabitants_And_Owner()
        {
            var tiers = new List<int> { 11, 12, 13 };
            Assert.Equal(50, DimensionRealmRules.InhabitantIncome(11));
            Assert.Equal(100, DimensionRealmRules.InhabitantIncome(12));
            Assert.Equal(150, DimensionRealmRules.InhabitantIncome(13));
            Assert.Equal(0, DimensionRealmRules.InhabitantIncome(10));
            Assert.Equal(810, DimensionRealmRules.AnnualIncome(tiers, true));
            Assert.Equal(310, DimensionRealmRules.AnnualIncome(tiers, false));
            Assert.Equal(10, DimensionRealmRules.AnnualIncome(new List<int>(), false));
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
            Assert.Equal(760f, DimensionRealmRules.SettleEnergy(50f, 810f, 100f), 2);
            Assert.Equal(0f, DimensionRealmRules.SettleEnergy(0f, 50f, 100f), 2);

            // 有居民：总收入够付维持费才稳定
            Assert.True(DimensionRealmRules.IsStableAfterSettle(0f, 810f, 100f, 1));
            Assert.False(DimensionRealmRules.IsStableAfterSettle(0f, 50f, 100f, 1));
            // 空置空间不判不稳
            Assert.True(DimensionRealmRules.IsStableAfterSettle(0f, 10f, 0f, 0));
            // 存粮可以垫付一年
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
        }

        [Fact]
        public void Upgrade_And_Lifeform_Costs_Are_As_Documented()
        {
            Assert.Equal(10000, DimensionRealmRules.UpgradeCostFor(1));
            Assert.Equal(50000, DimensionRealmRules.LifeformCostFor(5));
            Assert.Equal(180f, DimensionRealmRules.LifeformDuration, 2);
            Assert.True(DimensionRealmRules.CanCreateLifeform(13));
            Assert.False(DimensionRealmRules.CanCreateLifeform(12));
        }

        [Fact]
        public void Defense_And_Invasion_Scaling()
        {
            Assert.Equal(35, DimensionRealmRules.UnitDefensePower(11));
            Assert.Equal(60, DimensionRealmRules.UnitDefensePower(12));
            Assert.Equal(85, DimensionRealmRules.UnitDefensePower(13));
            Assert.Equal(0, DimensionRealmRules.UnitDefensePower(10));

            Assert.Equal(85, DimensionRealmRules.DefensePower(new List<int> { 13 }));
            Assert.Equal(180, DimensionRealmRules.DefensePower(new List<int> { 11, 12, 13 }));

            Assert.Equal(62, DimensionRealmRules.InvasionStrength(1));
            Assert.Equal(150, DimensionRealmRules.InvasionStrength(5));
            Assert.Equal(260, DimensionRealmRules.InvasionStrength(10));

            // 1 级空间只有主宰也守得住；5 级空间单靠主宰会被破防，三名居民齐守则打平守住
            Assert.Equal(DimensionInvasionOutcome.Repelled, DimensionRealmRules.ResolveInvasion(85, 62));
            Assert.Equal(DimensionInvasionOutcome.Repelled, DimensionRealmRules.ResolveInvasion(180, 150));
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
        public void Breach_Plunders_Loses_Population_And_Repel_Rewards()
        {
            Assert.Equal(300, DimensionRealmRules.InvasionPlunder(1000f));
            Assert.Equal(0, DimensionRealmRules.InvasionPlunder(0f));
            Assert.Equal(750, DimensionRealmRules.InvasionSpoils(3));
            Assert.Equal(1, DimensionRealmRules.BreachCasualtyCount(2));
            Assert.Equal(1, DimensionRealmRules.BreachCasualtyCount(1));
            Assert.Equal(0, DimensionRealmRules.BreachCasualtyCount(0));
            Assert.Equal(0.30f, DimensionRealmRules.InvasionPlunderRate, 3);
            Assert.Equal(0.15f, DimensionRealmRules.InvasionBreachEnergyLossRate, 3);
        }

        [Fact]
        public void Tide_Gain_Scales_With_Level()
        {
            Assert.Equal(500, DimensionRealmRules.TideEnergyGain(1));
            Assert.Equal(2000, DimensionRealmRules.TideEnergyGain(4));
            Assert.Equal(15f, DimensionRealmRules.TideTurbulenceRelief, 2);
        }

        [Fact]
        public void Bonus_Clamp_Keeps_Range_And_Defaults_NaN()
        {
            Assert.Equal(0.5f, DimensionRealmRules.ClampBonus(0.1f), 3);
            Assert.Equal(3.0f, DimensionRealmRules.ClampBonus(9f), 3);
            Assert.Equal(1.0f, DimensionRealmRules.ClampBonus(float.NaN), 3);
            Assert.Equal(1.5f, DimensionRealmRules.ClampBonus(1.5f), 3);
        }
    }
}