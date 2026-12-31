#if UNIT_TESTS
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 九律「反噬（火·反卷 / 水·倒灌）」纯逻辑自检（<see cref="NineLawBacklashRules"/>，不依赖 UnityEngine / Actor）：
    /// 反噬名册口径、伤害倍率、状态透传、零值 / 空状态边界，并核对在册条目与登记系统一致。
    /// 寿数代偿（燎原 / 漫潮转向寿数、心火 / 沉渊按年扣、涅槃 / 归墟以寿数为薪）原版无剩余年数字段支撑，
    /// 属硬例外，不在本测试范围（见两份《九律途径被动表》§三 缺口）。
    /// </summary>
    public class NineLawBacklashRulesTests
    {
        // ---------------- 反噬名册：仅薪火（火二律）/ 汇流（水二律） ----------------

        [Theory]
        [InlineData("sprite_002", true)]   // 薪火：火场反卷，先烧自己
        [InlineData("sprite_138", true)]   // 汇流：浅流自收（倒灌）
        [InlineData("sprite_001", false)]  // 引火：无代价，无失律
        [InlineData("sprite_003", false)]  // 焚风：环境代价
        [InlineData("sprite_005", false)]  // 燎原：失律转向寿数（寿数代偿，硬例外）
        [InlineData("sprite_006", false)]  // 心火：寿数折算代价
        [InlineData("sprite_007", false)]  // 焚天：血与环境同付
        [InlineData("sprite_009", false)]  // 涅槃：寿数设定层免死代价
        [InlineData("sprite_137", false)]  // 引露：无代价，无失律
        [InlineData("sprite_139", false)]  // 渗蚀：环境代价
        [InlineData("sprite_141", false)]  // 漫潮：失律转向寿数（寿数代偿，硬例外）
        [InlineData("sprite_142", false)]  // 沉渊：寿数折算代价
        [InlineData("sprite_145", false)]  // 归墟：寿数设定层免死代价
        [InlineData("", false)]
        [InlineData(null, false)]
        public void Eligibility_OnlySelfCenteredFieldLaws(string entryId, bool expectEligible)
        {
            Assert.Equal(expectEligible, NineLawBacklashRules.IsEligible(entryId));
        }

        [Fact]
        public void EligibleEntries_MapToFireLawTwo_AndWaterLawTwo()
        {
            AbilityCodexEntry fire = AbilityCodexDb.Get("sprite_002");
            AbilityCodexEntry water = AbilityCodexDb.Get("sprite_138");
            Assert.NotNull(fire);
            Assert.NotNull(water);

            Assert.Equal("fire_law_02", fire.ChainId);
            Assert.Equal("water_law_02", water.ChainId);

            // 反噬状态取条目自身：薪火挂燃烧，汇流挂滞涩（slowness）。
            Assert.Equal("burning", fire.StatusId);
            Assert.Equal("slowness", water.StatusId);
        }

        // ---------------- 结算计划：倍率 / 状态透传 / 边界 ----------------

        [Fact]
        public void Plan_BacklashDamage_IsBaseDamageMul_AndStatusPassthrough()
        {
            const float baseDamage = 100f;
            var plan = NineLawBacklashRules.PlanBacklash(baseDamage, "burning", 4f);

            Assert.Equal(baseDamage * NineLawBacklashRules.DamageMul, plan.Damage, 4);
            Assert.True(plan.HasDamage);
            Assert.True(plan.HasStatus);
            Assert.Equal("burning", plan.StatusId);
            Assert.Equal(4f * NineLawBacklashRules.StatusDurationMul, plan.StatusDuration, 4);
        }

        [Fact]
        public void Plan_ZeroBaseDamage_HasNoDamage_ButKeepsStatus()
        {
            var plan = NineLawBacklashRules.PlanBacklash(0f, "slowness", 3f);
            Assert.False(plan.HasDamage);
            Assert.Equal(0f, plan.Damage, 4);
            Assert.True(plan.HasStatus);
            Assert.Equal("slowness", plan.StatusId);
        }

        [Fact]
        public void Plan_EmptyStatusId_IsNotApplied()
        {
            var plan = NineLawBacklashRules.PlanBacklash(50f, "", 2f);
            Assert.True(plan.HasDamage);
            Assert.False(plan.HasStatus);
            Assert.Empty(plan.StatusId);
        }

        [Fact]
        public void Constants_AreSane()
        {
            Assert.InRange(NineLawBacklashRules.DamageMul, 0f, 1f);
            Assert.True(NineLawBacklashRules.StatusDurationMul > 0f);
            // 反噬倍率落在现役九律被动命中带内（起手 0.08 / 每跳 0.06 / 心火命中 0.12），不得高于心火命中。
            Assert.True(NineLawBacklashRules.DamageMul <= 0.12f + 1e-6f);
        }
    }
}
#endif
