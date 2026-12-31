#if UNIT_TESTS
using System.Collections.Generic;
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// PxMath.Rng 复用/重置与 PxArcaneLib.Cycle 粒子流一致性：
    /// 重构后 g 流（出生时刻/寿命）、r 流（回调）按粒子种子重置，序列与逐粒子新建 Rng 的旧算法逐位一致。
    /// </summary>
    public class PixelFxArcaneCycleTests
    {
        [Fact]
        public void Reset_ProducesSameSequenceAsFreshConstructor()
        {
            for (int seed = 0; seed <= 20; seed++)
            {
                var fresh = new PxMath.Rng(seed);
                var reused = new PxMath.Rng(9999);
                reused.Reset(seed);
                for (int k = 0; k < 8; k++)
                {
                    Assert.Equal(fresh.Next(), reused.Next());
                }
            }
        }

        [Fact]
        public void Cycle_ReusedRng_MatchesFreshPerParticleStreams()
        {
            const int seed = 42;
            const int count = 7;
            const float period = 10f;
            const float t = 3.7f;

            // 重构后：两个流实例复用，按粒子种子 Reset。
            var lifeNew = new List<float>();
            var agesNew = new List<float>[count];
            var drawsNew = new List<float>[count];
            for (int i = 0; i < count; i++)
            {
                agesNew[i] = new List<float>();
                drawsNew[i] = new List<float>();
            }
            PxArcaneLib.Cycle(t, period, count, seed,
                g =>
                {
                    float L = 4f + g.Next() * 2f;
                    lifeNew.Add(g.Next());
                    return L;
                },
                (age, L, r, i) =>
                {
                    agesNew[i].Add(age);
                    drawsNew[i].Add(r.Next());
                    drawsNew[i].Add(r.Next());
                });

            // 参考旧算法：每颗粒子分别 new PxMath.Rng（构造即种子），逐流取数。
            var lifeRef = new List<float>();
            var agesRef = new List<float>[count];
            var drawsRef = new List<float>[count];
            for (int i = 0; i < count; i++)
            {
                var g = new PxMath.Rng(unchecked((int)PxMath.Hash(seed, i, 911)));
                float born = g.Next() * period;
                float L = 4f + g.Next() * 2f;
                lifeRef.Add(g.Next());

                float age = PxMath.Wrap(t - born, period);
                var r = new PxMath.Rng(unchecked((int)PxMath.Hash(seed, i)));
                agesRef[i] = new List<float>();
                drawsRef[i] = new List<float>();
                for (; age < L; age += period)
                {
                    agesRef[i].Add(age);
                    drawsRef[i].Add(r.Next());
                    drawsRef[i].Add(r.Next());
                }
            }

            Assert.Equal(lifeRef.Count, lifeNew.Count);
            for (int i = 0; i < count; i++)
            {
                Assert.Equal(lifeRef[i], lifeNew[i], 6);
                Assert.Equal(agesRef[i].Count, agesNew[i].Count);
                Assert.Equal(drawsRef[i].Count, drawsNew[i].Count);
                for (int k = 0; k < agesRef[i].Count; k++)
                    Assert.Equal(agesRef[i][k], agesNew[i][k], 6);
                for (int k = 0; k < drawsRef[i].Count; k++)
                    Assert.Equal(drawsRef[i][k], drawsNew[i][k], 6);
            }
        }
    }
}
#endif
