#if UNIT_TESTS
using Code.Combat;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 伤害链纯函数（<see cref="DamageChain"/>）单测：格挡倍率 / 境界差缩放 / 受击反应倍率的合法性校验与乘算。
    /// </summary>
    public class DamageChainTests
    {
        [Theory]
        [InlineData("boat_cannonball", 0.5f, 1f)]
        [InlineData("boat_cannonball", 0f, 0f)]
        [InlineData("boat_cannonball", 1f, 1f)]
        [InlineData("boat_cannonball", 2.5f, 2.5f)]
        [InlineData("boat_arrow", 0.5f, 0.5f)]
        public void CannonCritical_PreservesRollWithoutChangingOtherWeapons(string attack, float raw, float expected)
        {
            float corrected = DamageChain.CannonCriticalMultiplier(attack, raw);
            Assert.Equal(expected, corrected);
            Assert.Equal(corrected, DamageChain.CannonCriticalMultiplier(attack, corrected));
            Assert.Equal(37 * (int)expected, 37 * (int)corrected);
        }

        // ---------- 格挡倍率 ----------

        [Fact]
        public void Block_Mul06_AppliesBlock()
        {
            Assert.Equal(60f, DamageChain.ApplyBlockMul(100f, 0.6f), 3);
        }

        [Fact]
        public void Block_MulOne_LeavesDamage()
        {
            Assert.Equal(100f, DamageChain.ApplyBlockMul(100f, 1f), 3);
        }

        [Theory]
        [InlineData(float.NaN)]
        [InlineData(float.PositiveInfinity)]
        [InlineData(float.NegativeInfinity)]
        [InlineData(1.5f)]   // 大于 1：非法倍率，视为不格挡
        [InlineData(-0.3f)]   // 负值：非法倍率，视为不格挡
        public void Block_IllegalMul_Ignored(float mul)
        {
            Assert.Equal(100f, DamageChain.ApplyBlockMul(100f, mul), 3);
        }

        [Fact]
        public void Block_MulZero_ZeroesDamage()
        {
            Assert.Equal(0f, DamageChain.ApplyBlockMul(100f, 0f), 3);
        }

        [Fact]
        public void Block_NonPositiveDamage_ReturnedAsIs()
        {
            Assert.Equal(0f, DamageChain.ApplyBlockMul(0f, 0.6f), 3);
            Assert.Equal(-5f, DamageChain.ApplyBlockMul(-5f, 0.6f), 3);
        }

        // ---------- 境界差缩放 ----------

        [Fact]
        public void Realm_DiffOne_UsesSquareRootOfTwo()
        {
            var r = DamageChain.ApplyRealmSuppression(100f, 7, 6, true, 1000f, true);
            Assert.Equal(100f * 1.41421356f, r.Damage, 2);
            Assert.True(r.PiercingDamageReduction);
        }

        [Fact]
        public void Realm_HighAttacker13_vsDefender12_MultipliesFive()
        {
            var r = DamageChain.ApplyRealmSuppression(100f, 13, 12, true, 1000f, true);
            Assert.Equal(100f * 1.41421356f * 5f, r.Damage, 2);
            Assert.True(r.PiercingDamageReduction);
        }

        [Fact]
        public void Realm_LowAttacker12_vsDefender13_WeakenedAndCapped()
        {
            // factor = 0.8 × 0.05 = 0.04；maxHp 1000 → 封顶 5，100×0.04=4 不触发封顶
            var r = DamageChain.ApplyRealmSuppression(100f, 12, 13, true, 1000f, true);
            Assert.Equal(4f, r.Damage, 3);
            Assert.False(r.PiercingDamageReduction);

            // maxHp 500 → 封顶 2.5，4 被压到 2.5
            var capped = DamageChain.ApplyRealmSuppression(100f, 12, 13, true, 500f, true);
            Assert.Equal(2.5f, capped.Damage, 3);
        }

        [Fact]
        public void Realm_DiffZero_LeavesDamage()
        {
            var r = DamageChain.ApplyRealmSuppression(100f, 8, 8, true, 1000f, true);
            Assert.Equal(100f, r.Damage, 3);
            Assert.False(r.PiercingDamageReduction);
        }

        [Fact]
        public void Realm_Disabled_skipsEntirely()
        {
            var r = DamageChain.ApplyRealmSuppression(100f, 13, 12, true, 1000f, false);
            Assert.Equal(100f, r.Damage, 3);
            Assert.False(r.PiercingDamageReduction);
        }

        [Fact]
        public void Realm_NotBothAscended_skipsEntirely()
        {
            var r = DamageChain.ApplyRealmSuppression(100f, 13, 12, false, 1000f, true);
            Assert.Equal(100f, r.Damage, 3);
            Assert.False(r.PiercingDamageReduction);
        }

        // ---------- 受击反应倍率 ----------

        [Fact]
        public void Struck_MulHalf_Applies()
        {
            Assert.Equal(50f, DamageChain.ApplyStruckMul(100f, 0.5f), 3);
        }

        [Theory]
        [InlineData(float.NaN)]
        [InlineData(float.PositiveInfinity)]
        [InlineData(float.NegativeInfinity)]
        public void Struck_IllegalMul_Ignored(float mul)
        {
            Assert.Equal(100f, DamageChain.ApplyStruckMul(100f, mul), 3);
        }

        [Fact]
        public void Struck_AboveOne_ClampedToOne_BelowZero_ClampedToZero()
        {
            Assert.Equal(100f, DamageChain.ApplyStruckMul(100f, 1.5f), 3);
            Assert.Equal(0f, DamageChain.ApplyStruckMul(100f, -0.2f), 3);
        }
    }
}
#endif
