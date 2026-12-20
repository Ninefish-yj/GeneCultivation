#if UNIT_TESTS
using Code.Core;
using Xunit;

namespace GeneCultivation.Tests.Core
{
    public class AttackSpeedUtilTests
    {
        [Fact]
        public void NoBonus_KeepsBaseValue()
        {
            Assert.Equal(70f, AttackSpeedUtil.ApplyGeneBonus(70f, 0f));
            Assert.Equal(0f, AttackSpeedUtil.GetGenePercentBonus(0f));
        }

        [Fact]
        public void PercentBonus_ScalesAndCapsAtHalf()
        {
            Assert.Equal(0.05f, AttackSpeedUtil.GetGenePercentBonus(0.5f), 4);
            Assert.Equal(0.5f, AttackSpeedUtil.GetGenePercentBonus(5f), 4);
            Assert.Equal(0.5f, AttackSpeedUtil.GetGenePercentBonus(50f), 4);
        }

        [Fact]
        public void ApplyGeneBonus_MatchesLegacyFormula_AndCapsAtForty()
        {
            // 历史口径：base*(1+min(0.5, bonus*0.1))，再封顶 40
            Assert.Equal(30f, AttackSpeedUtil.ApplyGeneBonus(20f, 5f), 3);
            Assert.Equal(40f, AttackSpeedUtil.ApplyGeneBonus(30f, 50f), 3);
            Assert.Equal(40f, AttackSpeedUtil.ApplyGeneBonus(70f, 0.5f), 3);
        }

        [Fact]
        public void PowerRatingChannel_StaysFlatAddition()
        {
            Assert.Equal(70.5f, AttackSpeedUtil.GetPowerRatingAttackSpeed(70f, 0.5f), 3);
        }

        [Fact]
        public void HigherBonus_NeverLowersAttackSpeedBelowNoBonus_WhenBaseUnderCap()
        {
            float noBonus = AttackSpeedUtil.ApplyGeneBonus(20f, 0f);
            float withBonus = AttackSpeedUtil.ApplyGeneBonus(20f, 1f);
            Assert.True(withBonus >= noBonus);
        }
    }
}
#endif
