#if UNIT_TESTS
using Code.Combat.Moves;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Combat
{
    /// <summary>
    /// 终极技准入纯规则（UltimateRule）无头单测：11 阶边界、冷却就绪/刚好/剩余秒、不可用原因码、无条目/死亡。
    /// 不引用 UnityEngine / Actor。
    /// </summary>
    public class UltimateRuleTests
    {
        private static AbilityCodexEntry SampleEntry()
        {
            return AbilityCodexDb.Get("sprite_001");
        }

        [Fact]
        public void RealmGate_Is_Eleven_BoundaryAtTenAndEleven()
        {
            Assert.Equal(11, UltimateRule.RealmGate);
            Assert.False(UltimateRule.MeetsRealmGate(10), "10 阶未达门槛");
            Assert.True(UltimateRule.MeetsRealmGate(11), "11 阶应达门槛");
            Assert.True(UltimateRule.MeetsRealmGate(13), "13 阶应达门槛");
        }

        [Fact]
        public void Evaluate_Death_IsUnitInvalid_RegardlessOfTierAndCooldown()
        {
            AbilityCodexEntry entry = SampleEntry();
            Assert.Equal(UltimateReason.UnitInvalid, UltimateRule.Evaluate(false, 11, true, entry));
            Assert.Equal(UltimateReason.UnitInvalid, UltimateRule.Evaluate(false, 10, false, entry));
            Assert.False(UltimateRule.CanCast(false, 11, true, entry));
        }

        [Fact]
        public void Evaluate_TenTier_IsRealmBelowGate_EvenWhenCooldownReadyAndHasEntry()
        {
            AbilityCodexEntry entry = SampleEntry();
            Assert.Equal(UltimateReason.RealmBelowGate, UltimateRule.Evaluate(true, 10, true, entry));
            Assert.False(UltimateRule.CanCast(true, 10, true, entry));
        }

        [Fact]
        public void Evaluate_OnCooldown_IsOnCooldown_WhenTierOkAndHasEntry()
        {
            AbilityCodexEntry entry = SampleEntry();
            Assert.Equal(UltimateReason.OnCooldown, UltimateRule.Evaluate(true, 11, false, entry));
            Assert.False(UltimateRule.CanCast(true, 11, false, entry));
        }

        [Fact]
        public void Evaluate_NoEntry_IsNoEntry()
        {
            Assert.Equal(UltimateReason.NoEntry, UltimateRule.Evaluate(true, 11, true, null));
            Assert.False(UltimateRule.CanCast(true, 11, true, null));
        }

        [Fact]
        public void Evaluate_AllConditionsMet_IsOk()
        {
            AbilityCodexEntry entry = SampleEntry();
            Assert.Equal(UltimateReason.Ok, UltimateRule.Evaluate(true, 11, true, entry));
            Assert.True(UltimateRule.CanCast(true, 11, true, entry));
            Assert.Equal(UltimateReason.Ok, UltimateRule.Evaluate(true, 13, true, entry));
        }

        [Theory]
        [InlineData(90f, 0f, 1000f, 0f)]        // 从未施放：冷却已好
        [InlineData(90f, 1000f, 1090f, 0f)]    // 刚好到冷却：剩余 0
        [InlineData(90f, 1000f, 1045f, 45f)]   // 过半：剩 45 秒
        [InlineData(90f, 1000f, 1100f, 0f)]    // 已过冷却：剩 0
        [InlineData(0f, 500f, 600f, 0f)]        // 冷却为 0：恒好
        public void RemainingCooldown_ReportsReadyOrRemainingSeconds(float cd, float last, float now, float expected)
        {
            Assert.Equal(expected, UltimateRule.RemainingCooldown(cd, last, now), 0.01f);
        }
    }
}
#endif
