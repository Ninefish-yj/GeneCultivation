#if UNIT_TESTS
using Code.Combat.Fx;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>信封记录·纯逻辑核：默认门面按形态分级数量、透明度钳制、派生时序。</summary>
    public class CodexFxEnvelopeTests
    {
        [Theory]
        [InlineData(AbilityFxPattern.Burst, 3)]
        [InlineData(AbilityFxPattern.Wave, 3)]
        [InlineData(AbilityFxPattern.Chain, 2)]
        [InlineData(AbilityFxPattern.Projectile, 1)]
        [InlineData(AbilityFxPattern.Field, 1)]
        public void Default_CountByPattern(AbilityFxPattern pPattern, int pExpected)
        {
            CodexFxEnvelope env = CodexFxEnvelope.Default(pPattern);
            Assert.Equal(pExpected, env.Count);
        }

        [Fact]
        public void Alpha_ClampedTo01()
        {
            var env = new CodexFxEnvelope(1f, 1f, 0u, false,
                0f, 0f, 0.3f, 0.2f, 0.5f,
                0.3f, 0.9f, 1.5f, -0.5f, 0.6f, 0f,
                1, 0.2f, 0.8f, 0f,
                1f, 1f, 0f, 0f, 1f, 1f, 0f, 0f,
                0, 0f, 0f, 0f, 0, 0,
                System.Array.Empty<string>(), 0, 0, 0, 0);
            Assert.Equal(1f, env.Alpha0, 6);
            Assert.Equal(0f, env.Alpha1, 6);
        }

        [Fact]
        public void Scale_NonPositiveFallsBackToOne()
        {
            CodexFxEnvelope env = new CodexFxEnvelope(0f, 1f, 0u, false,
                0f, 0f, 0.3f, 0.2f, 0.5f,
                0.3f, 0.9f, 0.9f, 0f, 0.6f, 0f,
                1, 0.2f, 0.8f, 0f,
                1f, 1f, 0f, 0f, 1f, 1f, 0f, 0f,
                0, 0f, 0f, 0f, 0, 0,
                System.Array.Empty<string>(), 0, 0, 0, 0);
            Assert.Equal(1f, env.Scale, 6);
        }

        [Fact]
        public void LeadTime_DerivedFromWindupCharge()
        {
            CodexFxEnvelope env = new CodexFxEnvelope(1f, 2f, 0u, false,
                0.06f, 0.12f, 0.35f, 0.2f, 0.5f,
                0.36f, 0.95f, 0.95f, 0f, 0.6f, 60f,
                1, 0.26f, 0.8f, 0.04f,
                1f, 1f, 0f, 0f, 1f, 1f, 0f, 0f,
                0, 0f, 0f, 0f, 0, 0,
                System.Array.Empty<string>(), 0, 0, 0, 0);
            Assert.Equal((0.06f + 0.12f) * 2f, env.LeadTime, 6);
            Assert.Equal((0.06f + 0.12f + 0.35f) * 2f, env.ImpactDelay, 6);
        }
    }
}
#endif
