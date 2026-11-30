#if UNIT_TESTS
using System;
using Code.Combat.Fx;
using Xunit;

namespace GeneCultivation.Tests.Combat
{
    /// <summary>领域星云·纯数学层：半径分档、椭圆轨道、漂移范围、流星周期与入场包络。</summary>
    public class CosmicDomainTests
    {
        [Theory]
        [InlineData(6, 0f)]
        [InlineData(11, 0f)]
        [InlineData(12, 22f)]
        [InlineData(13, 30f)]
        [InlineData(14, 34f)]
        public void RadiusForTier_MapsTierToFieldSize(int pTier, float pExpected)
        {
            Assert.Equal(pExpected, CosmicDomainLayout.RadiusForTier(pTier), 3);
        }

        [Theory]
        [InlineData(11, false)]
        [InlineData(12, true)]
        [InlineData(13, true)]
        public void AnyForTier_StartsAtTwelve(int pTier, bool pExpected)
        {
            Assert.Equal(pExpected, CosmicDomainLayout.AnyForTier(pTier));
        }

        [Fact]
        public void DiskDiameter_OutgrowsRadiusForEdgeFade()
        {
            Assert.True(CosmicDomainLayout.DiskDiameter(12) > CosmicDomainLayout.RadiusForTier(12) * 2f);
            Assert.Equal(CosmicDomainLayout.RadiusForTier(13) * 2.16f, CosmicDomainLayout.DiskDiameter(13), 3);
        }

        [Fact]
        public void StarOffset_StaysAboveCenter_AndWithinBand()
        {
            float r = 20f;
            for (int i = 0; i < 64; i++)
            {
                float x, y;
                CosmicDomainLayout.StarOffset(i * 0.37f, 0.8f, r, out x, out y);
                Assert.InRange(x, -r * 0.18f, r * 0.18f);
                Assert.InRange(y, r * 0.34f, r * 0.54f);
            }
        }

        [Fact]
        public void VortexOffset_StaysAtLowerLeft()
        {
            float r = 20f;
            for (int i = 0; i < 64; i++)
            {
                float x, y;
                CosmicDomainLayout.VortexOffset(i * 0.53f, 1.7f, r, out x, out y);
                Assert.InRange(x, -r * 0.48f, -r * 0.32f);
                Assert.InRange(y, -r * 0.37f, -r * 0.23f);
            }
        }

        [Fact]
        public void BandSpin_TwoBandsTurnOppositeWays()
        {
            Assert.True(CosmicDomainLayout.BandSpin(0) > 0f);
            Assert.True(CosmicDomainLayout.BandSpin(1) < 0f);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(17)]
        [InlineData(58)]
        public void MeteorPeriod_WithinSevenToThirteenSeconds(int pSeed)
        {
            float p = CosmicDomainLayout.MeteorPeriod(pSeed);
            Assert.InRange(p, 7f, 13f);
        }

        [Fact]
        public void MeteorAt_FiresOncePerPeriod_AndEndsInsideCycle()
        {
            const int seed = 17;
            float period = CosmicDomainLayout.MeteorPeriod(seed);
            bool sawFlying = false;
            // 取两个完整周期，步长小于单次飞行时长，确保能采到飞行段
            for (float t = 0f; t < period * 2f; t += 0.05f)
            {
                float k, x0, y0, dx, dy;
                if (!CosmicDomainLayout.MeteorAt(t, seed, out k, out x0, out y0, out dx, out dy)) continue;
                sawFlying = true;
                Assert.InRange(k, 0f, 1f);
                // 起点在圆盘内，方向指向对侧
                Assert.InRange(x0, -1f, 1f);
                Assert.InRange(y0, -0.6f, 0.6f);
                Assert.True(Math.Abs(dx) + Math.Abs(dy) > 0.1f);
            }
            Assert.True(sawFlying, "两个周期内至少应看到一次流星");
        }

        [Fact]
        public void EnterEase_RisesFromZeroToOneMonotonically()
        {
            Assert.Equal(0f, CosmicDomainLayout.EnterEase(0f, 1f), 4);
            Assert.Equal(1f, CosmicDomainLayout.EnterEase(2f, 1f), 4);
            float prev = -1f;
            for (int i = 0; i <= 20; i++)
            {
                float v = CosmicDomainLayout.EnterEase(i * 0.05f, 1f);
                Assert.True(v > prev);
                prev = v;
            }
        }

        [Fact]
        public void BreathAndStarPulse_StayInSaneRange()
        {
            for (int i = 0; i < 120; i++)
            {
                float b = CosmicDomainLayout.Breath(i * 0.13f, 0.4f);
                float s = CosmicDomainLayout.StarPulse(i * 0.13f, 0.4f);
                Assert.InRange(b, 0.799f, 1.001f);
                Assert.InRange(s, 0.719f, 1.001f);
            }
        }

        [Fact]
        public void Hash01_IsDeterministicAndInUnitRange()
        {
            for (int i = 0; i < 200; i++)
            {
                float v = CosmicDomainLayout.Hash01(i * 37 + 5);
                Assert.InRange(v, 0f, 1f);
                Assert.Equal(v, CosmicDomainLayout.Hash01(i * 37 + 5), 6);
            }
        }
    }
}
#endif
