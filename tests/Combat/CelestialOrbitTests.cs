#if UNIT_TESTS
using System;
using Code.Combat.Fx;
using Xunit;

namespace GeneCultivation.Tests.Combat
{
    /// <summary>星辰轨道·纯数学层：阶位映射、椭圆求值、切线角、远近侧判定。</summary>
    public class CelestialOrbitTests
    {
        private static CelestialOrbitSpec Unit(float pRadius = 2f, float pSquash = 0.5f, float pTilt = 0f)
        {
            return new CelestialOrbitSpec
            {
                RadiusMul = pRadius,
                Squash = pSquash,
                Tilt = pTilt,
                Speed = 1f,
                Phase = 0f,
                Dashes = 8,
                Seed = 1
            };
        }

        [Theory]
        [InlineData(10, 0)]
        [InlineData(11, 0)]
        [InlineData(12, 2)]
        [InlineData(13, 3)]
        [InlineData(20, 3)]
        public void CountForTier_MapsTierToOrbitCount(int pTier, int pExpected)
        {
            Assert.Equal(pExpected, CelestialOrbits.CountForTier(pTier));
        }

        [Fact]
        public void Evaluate_AtZeroAngle_ReturnsMajorAxis()
        {
            float x, y;
            CelestialOrbits.Evaluate(Unit(pRadius: 2f, pSquash: 0.5f, pTilt: 0f), 0f, 1f, out x, out y);
            Assert.Equal(2f, x, 4);
            Assert.Equal(0f, y, 4);
        }

        [Fact]
        public void Evaluate_AtQuarterAngle_CompressesBySquash()
        {
            float x, y;
            CelestialOrbits.Evaluate(Unit(pRadius: 2f, pSquash: 0.5f, pTilt: 0f),
                (float)(Math.PI / 2.0), 1f, out x, out y);
            Assert.Equal(0f, x, 4);
            Assert.Equal(1f, y, 4);      // 2 × 0.5
        }

        [Fact]
        public void Evaluate_TiltRotatesTheWholePlane()
        {
            float x, y;
            CelestialOrbits.Evaluate(Unit(pRadius: 2f, pSquash: 0.5f, pTilt: (float)(Math.PI / 2.0)),
                0f, 1f, out x, out y);
            Assert.Equal(0f, x, 4);
            Assert.Equal(2f, y, 4);
        }

        [Fact]
        public void Evaluate_ScalesWithUnitHeight()
        {
            float x, y;
            CelestialOrbits.Evaluate(Unit(pRadius: 2f), 0f, 0.5f, out x, out y);
            Assert.Equal(1f, x, 4);
        }

        [Fact]
        public void Tangent_AtMajorAxis_IsVertical()
        {
            float deg = CelestialOrbits.TangentDegrees(Unit(pSquash: 1f, pTilt: 0f), 0f);
            Assert.Equal(90f, deg, 3);
        }

        [Fact]
        public void Tangent_IncludesTilt()
        {
            float deg = CelestialOrbits.TangentDegrees(Unit(pSquash: 1f, pTilt: 0.5f), 0f);
            Assert.Equal(90f + 0.5f * (float)(180.0 / Math.PI), deg, 3);
        }

        [Fact]
        public void IsNearSide_SplitsEllipseIntoFrontAndBack()
        {
            CelestialOrbitSpec s = Unit(pSquash: 0.5f, pTilt: 0f);
            Assert.True(CelestialOrbits.IsNearSide(s, (float)(Math.PI / 2.0)));    // 屏幕上方
            Assert.False(CelestialOrbits.IsNearSide(s, (float)(-Math.PI / 2.0)));  // 屏幕下方
        }

        [Fact]
        public void Spec_TopTierOrbitsGrowOutward()
        {
            float a = CelestialOrbits.Spec(13, 0).RadiusMul;
            float b = CelestialOrbits.Spec(13, 1).RadiusMul;
            float c = CelestialOrbits.Spec(13, 2).RadiusMul;
            Assert.True(b > a);
            Assert.True(c > b);
        }

        [Fact]
        public void Spec_OnlyTopTierCarriesRingedPlanet()
        {
            Assert.True(CelestialOrbits.Spec(13, 1).RingedPlanet);
            Assert.False(CelestialOrbits.Spec(12, 1).RingedPlanet);
        }

        [Fact]
        public void Spec_TrueGodOrbitsAreTighterThanOverlord()
        {
            for (int i = 0; i < 2; i++)
            {
                Assert.True(CelestialOrbits.Spec(12, i).RadiusMul < CelestialOrbits.Spec(13, i).RadiusMul);
            }
        }
    }
}
#endif
