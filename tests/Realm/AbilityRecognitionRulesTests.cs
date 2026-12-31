#if UNIT_TESTS
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 本源承认阶段纯规则自检（<see cref="AbilityRecognitionRules"/>，不依赖 UnityEngine / Actor）：
    /// 初承 / 加深承认 / 圆满承认边界、与途径进化串联（CanEvolve = 未到品质封顶）、加深承认判定。
    /// 单位持久化读取门面 <see cref="AbilityRecognition"/> 依赖 Actor / World，不进本纯逻辑测试集。
    /// </summary>
    public class AbilityRecognitionRulesTests
    {
        [Theory]
        [InlineData(0, 10, 0, AbilityRecognitionStage.None)]      // 未持有超能
        [InlineData(1, 10, 0, AbilityRecognitionStage.Initial)]   // 觉醒初承，未进化
        [InlineData(4, 10, 1, AbilityRecognitionStage.Deepened)]  // 已进化一次，未封顶
        [InlineData(7, 10, 5, AbilityRecognitionStage.Deepened)]  // 多次进化仍未封顶
        [InlineData(10, 10, 3, AbilityRecognitionStage.Full)]      // 走到品质封顶 = 圆满
        [InlineData(1, 1, 0, AbilityRecognitionStage.Full)]       // 初始即封顶，直接圆满
        [InlineData(5, 0, 2, AbilityRecognitionStage.Deepened)]    // 无封顶约束：按进化次数判加深
        [InlineData(5, 0, 0, AbilityRecognitionStage.Initial)]    // 无封顶约束、未进化：初承
        public void StageOf_MapsTierCeilingAndEvolveCount(int tier, int ceiling, int evolveCount, AbilityRecognitionStage expect)
        {
            Assert.Equal(expect, AbilityRecognitionRules.StageOf(tier, ceiling, evolveCount));
        }

        [Fact]
        public void IsDeepenedAdmitted_IncludesDeepenedAndFull_NotInitialOrNone()
        {
            Assert.False(AbilityRecognitionRules.IsDeepenedAdmitted(AbilityRecognitionStage.None));
            Assert.False(AbilityRecognitionRules.IsDeepenedAdmitted(AbilityRecognitionStage.Initial));
            Assert.True(AbilityRecognitionRules.IsDeepenedAdmitted(AbilityRecognitionStage.Deepened));
            Assert.True(AbilityRecognitionRules.IsDeepenedAdmitted(AbilityRecognitionStage.Full));
        }

        [Fact]
        public void CanEvolve_FollowsRemainingSteps_AgainstRealNineLawEntry()
        {
            AbilityCodexEntry fire = AbilityCodexDb.Get("sprite_001");
            AbilityCodexEntry water = AbilityCodexDb.Get("sprite_137");
            Assert.Equal(10, AbilityQuality.CeilingTier(fire));
            Assert.Equal(10, AbilityQuality.CeilingTier(water));

            // 未封顶：可自进化；封顶：不可再升。
            Assert.True(AbilityRecognitionRules.CanEvolve(fire, null, 1));
            Assert.True(AbilityRecognitionRules.CanEvolve(water, null, 9));
            Assert.False(AbilityRecognitionRules.CanEvolve(fire, null, 10));
            Assert.False(AbilityRecognitionRules.CanEvolve(water, null, 10));
            Assert.False(AbilityRecognitionRules.CanEvolve(null, null, 1));
        }

        [Fact]
        public void RecognitionStage_OnRealNineLawEntry_MatchesTierAndEvolveCount()
        {
            AbilityCodexEntry ember = AbilityCodexDb.Get("sprite_001");
            int ceiling = AbilityQuality.CeilingTier(ember);

            // 初始阶位、未进化：初承。
            Assert.Equal(AbilityRecognitionStage.Initial,
                AbilityRecognitionRules.StageOf(AbilityQuality.CurrentTier(ember, 0), ceiling, 0));
            // 模拟自进化两次、未封顶：加深承认。
            Assert.Equal(AbilityRecognitionStage.Deepened,
                AbilityRecognitionRules.StageOf(3, ceiling, 2));
            // 模拟走到封顶：圆满承认。
            Assert.Equal(AbilityRecognitionStage.Full,
                AbilityRecognitionRules.StageOf(ceiling, ceiling, 4));
        }
    }
}
#endif
