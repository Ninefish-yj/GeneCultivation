#if UNIT_TESTS
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 领域锚点模式纯判定（#443）：自身铺场类跟随施法者，其余锁定展开点；
    /// 规则与 AbilitySystemManager.Cast 的 selfCentered 口径一致。
    /// </summary>
    public class AbilityAnchorTests
    {
        private static AbilityCodexEntry Entry(AbilityEffectKind pKind, AbilityFxPattern pPattern = AbilityFxPattern.Burst)
        {
            return new AbilityCodexEntry(
                "sprite_999", "测试", "Test", AbilitySeries.Element, 3,
                AbilityCostKind.None, 0f,
                pKind, pPattern,
                "AtomBeam", null, 0xFF0000u,
                1f, 3f, 1f,
                null, 0f, false,
                "", "", "", "", "");
        }

        [Theory]
        [InlineData(AbilityEffectKind.Heal)]
        [InlineData(AbilityEffectKind.Shield)]
        [InlineData(AbilityEffectKind.Buff)]
        public void SelfCentered_HealShieldBuff_FollowCaster(AbilityEffectKind kind)
        {
            Assert.True(AbilityAnchor.IsSelfCentered(Entry(kind)));
            Assert.Equal(AbilityAnchorMode.FollowCaster, AbilityAnchor.ResolveMode(Entry(kind)));
        }

        [Theory]
        [InlineData(AbilityFxPattern.Buff)]
        [InlineData(AbilityFxPattern.Field)]
        public void SelfCentered_UtilityBuffOrField_FollowCaster(AbilityFxPattern pattern)
        {
            Assert.True(AbilityAnchor.IsSelfCentered(Entry(AbilityEffectKind.Utility, pattern)));
        }

        [Theory]
        [InlineData(AbilityFxPattern.Burst)]
        [InlineData(AbilityFxPattern.Projectile)]
        [InlineData(AbilityFxPattern.Beam)]
        [InlineData(AbilityFxPattern.Chain)]
        public void FixedPoint_UtilityOtherPatterns(AbilityFxPattern pattern)
        {
            Assert.False(AbilityAnchor.IsSelfCentered(Entry(AbilityEffectKind.Utility, pattern)));
            Assert.Equal(AbilityAnchorMode.FixedPoint, AbilityAnchor.ResolveMode(Entry(AbilityEffectKind.Utility, pattern)));
        }

        [Theory]
        [InlineData(AbilityEffectKind.Damage)]
        [InlineData(AbilityEffectKind.Dot)]
        [InlineData(AbilityEffectKind.Debuff)]
        [InlineData(AbilityEffectKind.Control)]
        [InlineData(AbilityEffectKind.Summon)]
        [InlineData(AbilityEffectKind.Move)]
        [InlineData(AbilityEffectKind.Terrain)]
        public void FixedPoint_OffensiveKinds(AbilityEffectKind kind)
        {
            Assert.False(AbilityAnchor.IsSelfCentered(Entry(kind)));
        }

        [Fact]
        public void NullEntry_FallsBackToFixedPoint()
        {
            Assert.False(AbilityAnchor.IsSelfCentered(null));
            Assert.Equal(AbilityAnchorMode.FixedPoint, AbilityAnchor.ResolveMode(null));
        }
    }
}
#endif
