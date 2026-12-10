#if UNIT_TESTS
using System;
using System.Collections.Generic;
using Code.Combat.Moves;
using Xunit;

namespace GeneCultivation.Tests.Combat
{
    /// <summary>
    /// 终极技机制表：十二招必须各有专属交付方式，参数不能越界，
    /// 状态 id 必须落在实际存在的三个上（weakened / slow / ds_rooted）。
    /// 这层不碰表现，只保证「机制数据本身是对的」。
    /// </summary>
    public class UltimateMechanicTests
    {
        /// <summary>与 CombatMoveRegistry 中实际注册的十二个终极技 id 保持一致。</summary>
        private static readonly string[] UltimateIds =
        {
            "mv_element_doom", "mv_beast_avatar", "mv_blood_ocean", "mv_spirit_sense",
            "mv_mind_abyss", "mv_space_tear", "mv_time_freeze", "mv_life_bloom",
            "mv_death_ferry", "mv_fate_verdict", "mv_machine_flood", "mv_concept_null"
        };

        /// <summary>项目内 DSStatusRegistry 确认注册过的状态，其余不保证生效。</summary>
        private static readonly HashSet<string> KnownStatus =
            new HashSet<string> { "weakened", "slow", "ds_rooted" };

        [Fact]
        public void AllTwelveUltimates_HaveMechanic()
        {
            foreach (string id in UltimateIds)
            {
                UltimateMechanic m = UltimateMechanic.Get(id);
                Assert.True(m != null, id + " 缺少机制配置");
                Assert.NotEqual(UltDeliver.None, m.Deliver);
            }
        }

        [Fact]
        public void UnknownId_ReturnsNull()
        {
            Assert.Null(UltimateMechanic.Get("mv_not_a_real_move"));
            Assert.Null(UltimateMechanic.Get(""));
            Assert.Null(UltimateMechanic.Get(null));
        }

        [Fact]
        public void Radius_StaysWithinAoeClamp()
        {
            // DSAoEDamageManager 的调用方把半径夹在 1.2~7，配置越界会被静默截断。
            foreach (string id in UltimateIds)
            {
                UltimateMechanic m = UltimateMechanic.Get(id);
                Assert.InRange(m.Radius, 1.2f, 7f);
            }
        }

        [Fact]
        public void DamageMul_LeavesRoomForSoloHit()
        {
            // 单体保留 62%，范围部分若再接近 1.0，主目标会吃到 1.6 倍，破坏既有数值。
            foreach (string id in UltimateIds)
            {
                UltimateMechanic m = UltimateMechanic.Get(id);
                Assert.InRange(m.DamageMul, 0.2f, 0.7f);
                Assert.True(UltimateMechanic.SoloMul + m.DamageMul <= 1.35f,
                    id + " 单体+范围叠加超过 1.35 倍");
            }
        }

        [Fact]
        public void Status_IsRegisteredOrAbsent()
        {
            foreach (string id in UltimateIds)
            {
                UltimateMechanic m = UltimateMechanic.Get(id);
                if (string.IsNullOrEmpty(m.Status)) continue;
                Assert.Contains(m.Status, KnownStatus);
                Assert.InRange(m.StatusDuration, 0.5f, 12f);
            }
        }

        [Fact]
        public void Rally_DeliversSomething()
        {
            foreach (string id in UltimateIds)
            {
                UltimateMechanic m = UltimateMechanic.Get(id);
                if (m.Deliver != UltDeliver.Rally) continue;
                bool hasHeal = m.SelfHealPct > 0f;
                bool hasBuff = !string.IsNullOrEmpty(m.SelfStatus);
                Assert.True(hasHeal || hasBuff, id + " 是 Rally 却既不治疗也不给增益");
            }
        }

        [Fact]
        public void PathAndChain_SampleAtLeastTwice()
        {
            foreach (string id in UltimateIds)
            {
                UltimateMechanic m = UltimateMechanic.Get(id);
                if (m.Deliver != UltDeliver.Path && m.Deliver != UltDeliver.Chain) continue;
                Assert.True(m.Samples >= 2, id + " 采样点少于 2，贯穿无意义");
            }
        }

        [Fact]
        public void Deliveries_AreVaried()
        {
            // 若十二招又退化成同一个交付方式，就是「换了皮的单体重击」。
            var kinds = new HashSet<UltDeliver>();
            foreach (string id in UltimateIds) kinds.Add(UltimateMechanic.Get(id).Deliver);
            Assert.True(kinds.Count >= 5, "交付方式只有 " + kinds.Count + " 种，差异化不足");
        }

        [Fact]
        public void EdgeDecay_IsMeaningfulButNotFreeDamage()
        {
            Assert.InRange(UltimateMechanic.EdgeDecay, 0.3f, 0.8f);
            Assert.InRange(UltimateMechanic.SoloMul, 0.4f, 0.8f);
        }

        [Theory]
        [InlineData(0, 0)] [InlineData(5, 0)] [InlineData(6, 1)] [InlineData(8, 1)]
        [InlineData(9, 2)] [InlineData(10, 2)] [InlineData(11, 3)] [InlineData(12, 3)] [InlineData(13, 4)]
        public void Band_MatchesTierColorStops(int tier, int band)
        {
            Assert.Equal(band, UltimateMechanic.BandOf(tier));
        }

        [Fact]
        public void Growth_StepsUpAcrossBands()
        {
            UltimateMechanic m = UltimateMechanic.Get("mv_beast_avatar");
            int[] tiers = { 0, 6, 9, 11, 13 };
            float prevR = 0f, prevD = 0f, prevDur = 0f;
            foreach (int t in tiers)
            {
                float r = m.ScaledRadius(t, 100f);
                float d = m.ScaledDamageMul(t);
                float dur = m.ScaledDuration(t);
                Assert.True(r >= prevR && d >= prevD && dur >= prevDur, "档 " + t + " 未随境界递增");
                prevR = r; prevD = d; prevDur = dur;
            }
        }

        [Fact]
        public void AscendedBand_RadiusUsesWorldDiagonal()
        {
            UltimateMechanic m = UltimateMechanic.Get("mv_beast_avatar");
            Assert.Equal(100f, m.ScaledRadius(13, 100f), 3);
            Assert.NotEqual(m.Radius, m.ScaledRadius(13, 100f));
        }

        [Fact]
        public void Diagonal_IsFullDiagonal_WithFallback()
        {
            // 300×400 地图全对角 = 500；非法尺寸回退兜底半径。
            Assert.Equal(500f, UltimateMechanic.Diagonal(300, 400), 3);
            Assert.Equal(60f, UltimateMechanic.Diagonal(0, 400), 3);
        }

        [Fact]
        public void PathChain_SamplesGrowWithBand()
        {
            UltimateMechanic m = UltimateMechanic.Get("mv_machine_flood");
            Assert.True(m.ScaledSamples(13) > m.ScaledSamples(0));
            Assert.True(m.ScaledSamples(0) >= 2);
        }
    }
}
#endif
