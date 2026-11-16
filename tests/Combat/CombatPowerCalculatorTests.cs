#if UNIT_TESTS
using Code.Combat;
using Xunit;

namespace GeneCultivation.Tests.Combat
{
    public class CombatPowerCalculatorTests
    {
        [Fact]
        public void HumanBaseline_IsAboutOneHundred()
        {
            float power = CombatPowerCalculator.CalculateFromSnapshot(300f, 30f, 70f, 10f, 0f);

            Assert.InRange(power, 99.4f, 99.6f);
        }

        [Fact]
        public void ZeroHealthOrDamage_ReturnsZero()
        {
            Assert.Equal(0f, CombatPowerCalculator.CalculateFromSnapshot(0f, 30f, 70f, 10f, 0f));
            Assert.Equal(0f, CombatPowerCalculator.CalculateFromSnapshot(300f, 0f, 70f, 10f, 0f));
        }

        [Fact]
        public void NegativeArmorAndHealing_AreClampedToZero()
        {
            float power = CombatPowerCalculator.CalculateFromSnapshot(100f, 10f, 100f, -50f, -50f);

            Assert.InRange(power, 37.7f, 37.9f);
        }

        [Fact]
        public void HigherDamage_ProducesHigherPower()
        {
            float low = CombatPowerCalculator.CalculateFromSnapshot(300f, 20f, 70f, 10f, 0f);
            float high = CombatPowerCalculator.CalculateFromSnapshot(300f, 40f, 70f, 10f, 0f);

            Assert.True(high > low);
        }

        [Fact]
        public void AttackSpeed_IsClampedAtOneAndHalf()
        {
            float atCap = CombatPowerCalculator.CalculateFromSnapshot(100f, 10f, 150f, 0f, 0f);
            float overCap = CombatPowerCalculator.CalculateFromSnapshot(100f, 10f, 1000f, 0f, 0f);

            Assert.Equal(atCap, overCap, 3);
        }

        [Fact]
        public void ZeroAttackSpeed_ProducesZero()
        {
            Assert.Equal(0f, CombatPowerCalculator.CalculateFromSnapshot(100f, 10f, 0f, 0f, 0f));
        }
    }
}
#endif
