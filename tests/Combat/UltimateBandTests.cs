#if UNIT_TESTS
using System;
using Code.Combat.Moves;
using Xunit;

namespace GeneCultivation.Tests.Combat
{
    /// <summary>
    /// 终极技五档成长曲线（存档 §2.3）纯逻辑测试：BandOf 边界、各档倍率 / 采样、超神对角、
    /// 边缘衰减保底与单体系数。不引用 UnityEngine / Actor。
    /// </summary>
    public class UltimateBandTests
    {
        [Theory]
        [InlineData(0, 0)]
        [InlineData(5, 0)]
        [InlineData(6, 1)]
        [InlineData(8, 1)]
        [InlineData(9, 2)]
        [InlineData(10, 2)]
        [InlineData(11, 3)]
        [InlineData(12, 3)]
        [InlineData(13, 4)]
        [InlineData(14, 4)]
        [InlineData(-1, 0)]
        public void BandOf_MatchesSpecThresholds(int pTier, int pBand)
        {
            Assert.Equal(pBand, UltimateBand.BandOf(pTier));
        }

        [Fact]
        public void BandMultipliers_MatchSpecTable()
        {
            // 半径倍率（档 4 走对角，不取此值）
            Assert.Equal(1.00f, UltimateBand.ScaledRadius(1f, 0, 100f), 4);
            Assert.Equal(1.30f, UltimateBand.ScaledRadius(1f, 1, 100f), 4);
            Assert.Equal(1.70f, UltimateBand.ScaledRadius(1f, 2, 100f), 4);
            Assert.Equal(2.20f, UltimateBand.ScaledRadius(1f, 3, 100f), 4);
            // 伤害倍率
            Assert.Equal(1.00f, UltimateBand.ScaledDamageMul(1f, 0), 4);
            Assert.Equal(1.15f, UltimateBand.ScaledDamageMul(1f, 1), 4);
            Assert.Equal(1.35f, UltimateBand.ScaledDamageMul(1f, 2), 4);
            Assert.Equal(1.60f, UltimateBand.ScaledDamageMul(1f, 3), 4);
            Assert.Equal(2.00f, UltimateBand.ScaledDamageMul(1f, 4), 4);
            // 时长倍率
            Assert.Equal(1.00f, UltimateBand.ScaledDurationMul(0), 4);
            Assert.Equal(1.20f, UltimateBand.ScaledDurationMul(1), 4);
            Assert.Equal(1.45f, UltimateBand.ScaledDurationMul(2), 4);
            Assert.Equal(1.75f, UltimateBand.ScaledDurationMul(3), 4);
            Assert.Equal(2.10f, UltimateBand.ScaledDurationMul(4), 4);
        }

        [Fact]
        public void SampleAdd_MatchesSpecTable()
        {
            Assert.Equal(2, UltimateBand.ScaledSamples(2, 0));
            Assert.Equal(3, UltimateBand.ScaledSamples(2, 1));
            Assert.Equal(4, UltimateBand.ScaledSamples(2, 2));
            Assert.Equal(5, UltimateBand.ScaledSamples(2, 3));
            Assert.Equal(7, UltimateBand.ScaledSamples(2, 4));
            // 下限 2
            Assert.Equal(2, UltimateBand.ScaledSamples(0, 0));
        }

        [Fact]
        public void OvergodBand_RadiusTakesWorldDiagonal()
        {
            float diag = UltimateBand.Diagonal(60f, 80f);
            Assert.Equal(100f, diag, 4);
            Assert.Equal(diag, UltimateBand.ScaledRadius(3f, UltimateBand.BandOvergod, diag), 4);
            // 非档 4 仍按基础半径 × 倍率
            Assert.NotEqual(diag, UltimateBand.ScaledRadius(3f, 3, diag), 4);
        }

        [Fact]
        public void Diagonal_IllegalDimensions_FallbackConservativeRadius()
        {
            Assert.Equal(60f, UltimateBand.Diagonal(0f, 0f), 4);
            Assert.Equal(60f, UltimateBand.Diagonal(-5f, 20f), 4);
        }

        [Fact]
        public void EdgeFactor_KeepsEdgeFloor()
        {
            Assert.Equal(UltimateBand.EdgeDecay, 0.55f, 4);
            Assert.Equal(UltimateBand.SoloMul, 0.62f, 4);

            Assert.Equal(1f, UltimateBand.EdgeFactor(0f, 5f), 4);
            // 内圈未触保底：d/r=0.2 → 0.8
            Assert.Equal(0.8f, UltimateBand.EdgeFactor(1f, 5f), 4);
            // 外圈保底：d/r=0.5 原始 0.5 低于保底，抬到 EdgeDecay；d ≥ r 同样保底
            Assert.Equal(UltimateBand.EdgeDecay, UltimateBand.EdgeFactor(2.5f, 5f), 4);
            Assert.Equal(UltimateBand.EdgeDecay, UltimateBand.EdgeFactor(5f, 5f), 4);
            Assert.Equal(UltimateBand.EdgeDecay, UltimateBand.EdgeFactor(10f, 5f), 4);
        }
    }
}
#endif
