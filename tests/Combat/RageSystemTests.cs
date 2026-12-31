#if UNIT_TESTS
using System.Collections.Generic;
using Code.Combat;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 怒气纯逻辑（<see cref="RageSystemCore"/>）单测：能否支付 / 扣减 / 闲置衰减；
    /// 以及名册怒气代价口径——除两条示例终结技外全部默认 0，示例值落在 (0, 100]。
    /// </summary>
    public class RageSystemTests
    {
        [Fact]
        public void CanSpend_Insufficient_IsFalse_Enough_IsTrue()
        {
            Assert.True(RageSystemCore.CanSpend(45f, 30f));
            Assert.True(RageSystemCore.CanSpend(30f, 30f));   // 正好够
            Assert.False(RageSystemCore.CanSpend(29.9f, 30f));
            Assert.True(RageSystemCore.CanSpend(0f, 0f));    // 无代价恒可支付
            Assert.True(RageSystemCore.CanSpend(0f, -5f));
        }

        [Fact]
        public void Spend_Deducts_Leaves_Insufficient_At_Zero_Never_Negative()
        {
            Assert.Equal(15f, RageSystemCore.Spend(45f, 30f), 3);
            Assert.Equal(0f, RageSystemCore.Spend(30f, 30f), 3);
            Assert.Equal(0f, RageSystemCore.Spend(10f, 30f), 3); // 不足：扣到 0，不产生负值
            Assert.Equal(45f, RageSystemCore.Spend(45f, 0f), 3); // 无代价：原值不动
        }

        [Fact]
        public void ApplyDecay_Fresh_Keeps_While_Idle_Below_Threshold()
        {
            // 闲置 0~6s：不衰减。
            Assert.Equal(100f, RageSystemCore.ApplyDecay(100f, 0f), 3);
            Assert.Equal(100f, RageSystemCore.ApplyDecay(100f, RageSystemCore.IdleBeforeDecay), 3);
            Assert.Equal(40f, RageSystemCore.ApplyDecay(40f, 5f), 3);
        }

        [Fact]
        public void ApplyDecay_Drops_After_Idle_Threshold_And_Clamps()
        {
            // 闲置 10s（超阈值 4s）：100 - 4*8 = 68。
            Assert.Equal(68f, RageSystemCore.ApplyDecay(100f, 10f), 3);
            // 衰减到底不低于 0。
            Assert.Equal(0f, RageSystemCore.ApplyDecay(1f, 60f), 3);
            // 上限封顶 100。
            Assert.Equal(RageSystemCore.MaxRage, RageSystemCore.ApplyDecay(150f, 0f), 3);
            // 空值回 0。
            Assert.Equal(0f, RageSystemCore.ApplyDecay(-5f, 0f), 3);
        }

        [Fact]
        public void Roster_RageCosts_DefaultZero_Except_Two_Examples_WithinCap()
        {
            var paid = new List<string>();
            foreach (TechniqueRow row in TechniqueRoster.All)
            {
                Assert.True(row.RageCost >= 0f, row.Id + " 怒气代价为负");
                if (row.RageCost > 0f)
                {
                    Assert.InRange(row.RageCost, 1f, RageSystemCore.MaxRage);
                    paid.Add(row.Id);
                }
            }
            Assert.Equal(new[] { "tq_fenshi_guijin", "tq_yuanbao_hengsao" }, paid);
        }
    }
}
#endif
