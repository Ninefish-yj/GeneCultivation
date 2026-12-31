#if UNIT_TESTS
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 九律「失律 / 烬期 / 涸期」纯逻辑规则自检（<see cref="NineLawSeverRules"/>，不依赖 UnityEngine / Actor）：
    /// 付不起判定、斩断期禁用、虚弱期衰减、重度承用触发、状态按单位 × 本源系隔离、阈值常量口径。
    /// 途径进化口径（九律并列独立、自身品质封顶自进化、不换条目）由 <see cref="AbilitySelfEvolutionTests"/> 固化；
    /// 本类另补一条九律条目身份与封顶的回归守卫。
    /// </summary>
    public class NineLawSeverRulesTests
    {
        // ---------------- 付不起就断：代价判定 ----------------

        [Theory]
        [InlineData(0.20f, 0.02f, true)]   // 气血充裕，付得起
        [InlineData(0.10f, 0.02f, true)]   // 高于代价 + 安全余量，付得起
        [InlineData(0.07f, 0.02f, false)]  // 正好压在余量线上，付不起
        [InlineData(0.03f, 0.02f, false)]  // 扣完即濒死，付不起
        [InlineData(0.01f, 0.02f, false)]  // 残血，付不起
        [InlineData(0.50f, 0f, true)]      // 非气血类代价（ratio ≤ 0）直接放行
        public void CanPayCost_RespectsHealthRatioAndSafetyReserve(float hpRatio, float cost, bool expectPay)
        {
            Assert.Equal(expectPay, NineLawSeverRules.CanPayCost(hpRatio, cost));
        }

        // ---------------- 失律斩断期：完全不显化 ----------------

        [Fact]
        public void FreshState_IsEnabled_AndNotWeak_MulsAreOne()
        {
            var s = new NineLawSeverRules.State();
            Assert.True(NineLawSeverRules.MayManifest(s, 0));
            Assert.False(NineLawSeverRules.IsDisabled(s, 0));
            Assert.False(NineLawSeverRules.IsWeak(s, 0));
            Assert.Equal(1f, NineLawSeverRules.DamageMul(s, 0), 4);
            Assert.Equal(1f, NineLawSeverRules.DurationMul(s, 0), 4);
        }

        [Fact]
        public void RegisterBreak_DisablesManifestation_AndEntersWeakPeriod()
        {
            var s = new NineLawSeverRules.State();
            const double now = 100d;
            NineLawSeverRules.RegisterBreak(s, now);

            // 斩断期内：禁止显化，且处于虚弱期。
            Assert.True(NineLawSeverRules.IsDisabled(s, now));
            Assert.True(NineLawSeverRules.IsDisabled(s, now + NineLawSeverRules.BreakDurationSeconds - 0.01));
            Assert.True(NineLawSeverRules.IsWeak(s, now));
            Assert.False(NineLawSeverRules.MayManifest(s, now));

            // 斩断期结束、仍在虚弱期内：放行但变钝。
            double afterBreak = now + NineLawSeverRules.BreakDurationSeconds + 0.5;
            Assert.False(NineLawSeverRules.IsDisabled(s, afterBreak));
            Assert.True(NineLawSeverRules.IsWeak(s, afterBreak));
            Assert.Equal(NineLawSeverRules.WeakDamageMul, NineLawSeverRules.DamageMul(s, afterBreak), 4);
            Assert.Equal(NineLawSeverRules.WeakDurationMul, NineLawSeverRules.DurationMul(s, afterBreak), 4);

            // 虚弱期也结束：恢复正常。
            double afterWeak = now + NineLawSeverRules.WeakDurationSeconds + 0.5;
            Assert.False(NineLawSeverRules.IsWeak(s, afterWeak));
            Assert.Equal(1f, NineLawSeverRules.DamageMul(s, afterWeak), 4);
        }

        [Fact]
        public void RegisterBreak_ExtendsExistingWindow_ToTheLaterDeadline()
        {
            var s = new NineLawSeverRules.State();
            NineLawSeverRules.RegisterBreak(s, 0d);
            double firstBreak = s.BreakUntil;
            // 在斩断期内再次失律：截止时刻向后顺延，不回退。
            NineLawSeverRules.RegisterBreak(s, NineLawSeverRules.BreakDurationSeconds - 1d);
            Assert.True(s.BreakUntil > firstBreak);
            Assert.True(s.WeakUntil >= s.BreakUntil);
        }

        // ---------------- 烬期 / 涸期：重度承用触发虚弱 ----------------

        [Fact]
        public void RecordManifestation_EntersWeakPeriod_AfterThresholdWithinWindow()
        {
            var s = new NineLawSeverRules.State();
            const double now = 0d;

            for (int i = 1; i < NineLawSeverRules.HeavyUseCount; i++)
            {
                NineLawSeverRules.RecordManifestation(s, now);
                Assert.False(NineLawSeverRules.IsWeak(s, now), "未达阈值不应进入虚弱期");
            }

            // 达到阈值：进入虚弱期。
            NineLawSeverRules.RecordManifestation(s, now);
            Assert.True(NineLawSeverRules.IsWeak(s, now));
            Assert.Equal(NineLawSeverRules.WeakDamageMul, NineLawSeverRules.DamageMul(s, now), 4);
        }

        [Fact]
        public void RecordManifestation_ResetsCount_AfterWindowElapsed()
        {
            var s = new NineLawSeverRules.State();
            // 窗口外先记两次，跨过窗口后计数应复位。
            NineLawSeverRules.RecordManifestation(s, 0d);
            NineLawSeverRules.RecordManifestation(s, 0d);
            double next = NineLawSeverRules.HeavyUseWindowSeconds + 1d;
            NineLawSeverRules.RecordManifestation(s, next);
            Assert.False(NineLawSeverRules.IsWeak(s, next), "跨窗口后计数复位，第三次不应触发虚弱");
            Assert.Equal(1, s.ManifestCount);
        }

        // ---------------- 状态隔离：两个单位互不影响 ----------------

        [Fact]
        public void States_AreIsolated_PerUnitAndBranch()
        {
            var fire = new NineLawSeverRules.State();
            var water = new NineLawSeverRules.State();

            NineLawSeverRules.RegisterBreak(fire, 0d);
            Assert.True(NineLawSeverRules.IsDisabled(fire, 1d));
            Assert.False(NineLawSeverRules.IsDisabled(water, 1d));

            NineLawSeverRules.RecordManifestation(water, 0d);
            NineLawSeverRules.RecordManifestation(water, 0d);
            NineLawSeverRules.RecordManifestation(water, 0d);
            Assert.True(NineLawSeverRules.IsWeak(water, 0d));
            // 斩断期结束、虚弱期未结束时：fire 仍处于虚弱期，water 的虚弱不影响 fire。
            double afterBreak = NineLawSeverRules.BreakDurationSeconds + 0.5;
            Assert.True(NineLawSeverRules.IsWeak(fire, afterBreak));
            Assert.False(NineLawSeverRules.IsDisabled(fire, afterBreak));
            // 两边虚弱期都结束后：各自恢复正常。
            double afterWeak = NineLawSeverRules.WeakDurationSeconds + 0.5;
            Assert.False(NineLawSeverRules.IsWeak(fire, afterWeak));
            Assert.False(NineLawSeverRules.IsWeak(water, afterWeak));
        }

        // ---------------- 被动演出闸：斩断期停播、虚弱期照播 ----------------

        [Fact]
        public void SuppressPassiveFx_OnlyDisabledDuringBreak_NotWeakOrRecovered()
        {
            var s = new NineLawSeverRules.State();
            const double now = 100d;

            // 新鲜状态：演出照播。
            Assert.False(NineLawSeverRules.SuppressPassiveFx(s, now));

            NineLawSeverRules.RegisterBreak(s, now);

            // 斩断期内：停播该系被动命中 / 受击演出。
            Assert.True(NineLawSeverRules.SuppressPassiveFx(s, now));
            Assert.True(NineLawSeverRules.SuppressPassiveFx(s, now + NineLawSeverRules.BreakDurationSeconds - 0.01));

            // 斩断结束、仍在虚弱期内：照播（虚弱只衰减伤害 / 时长，不禁演出）。
            double afterBreak = now + NineLawSeverRules.BreakDurationSeconds + 0.5;
            Assert.True(NineLawSeverRules.IsWeak(s, afterBreak));
            Assert.False(NineLawSeverRules.SuppressPassiveFx(s, afterBreak));

            // 虚弱期也结束：恢复照播。
            double afterWeak = now + NineLawSeverRules.WeakDurationSeconds + 0.5;
            Assert.False(NineLawSeverRules.SuppressPassiveFx(s, afterWeak));
        }

        [Fact]
        public void PassiveFxGate_DoesNotMutateState()
        {
            var s = new NineLawSeverRules.State();
            const double now = 50d;
            NineLawSeverRules.RegisterBreak(s, now);
            NineLawSeverRules.RecordManifestation(s, now);

            double breakUntil = s.BreakUntil;
            double weakUntil = s.WeakUntil;
            int count = s.ManifestCount;
            double windowStart = s.WindowStart;

            // 纯判定只读：不修改、不清空任何状态字段。
            // 被动冷却计时（LastPassiveAt / LastNegateAt）由外层 RuntimeState 独立持有，不属本 State 范围。
            NineLawSeverRules.SuppressPassiveFx(s, now);
            NineLawSeverRules.MayManifest(s, now);
            NineLawSeverRules.IsDisabled(s, now);
            NineLawSeverRules.IsWeak(s, now);

            Assert.Equal(breakUntil, s.BreakUntil);
            Assert.Equal(weakUntil, s.WeakUntil);
            Assert.Equal(count, s.ManifestCount);
            Assert.Equal(windowStart, s.WindowStart);
        }

        // ---------------- 斩断事件挂点：失律发生瞬间一次性可读 ----------------

        [Fact]
        public void RegisterBreak_ArmsPendingEvent_ConsumeOnce()
        {
            var s = new NineLawSeverRules.State();
            const double now = 200d;
            Assert.False(NineLawSeverRules.ConsumeBreakEvent(s, out _));

            NineLawSeverRules.RegisterBreak(s, now);

            // 事件待消费：快照带挂点，消费一次后清空。
            var snap = NineLawSeverRules.Snapshot(s, NineLawSeverBranch.Fire, now);
            Assert.True(snap.HasPendingBreakEvent);
            Assert.Equal(now, snap.BreakAt, 6);

            Assert.True(NineLawSeverRules.ConsumeBreakEvent(s, out double breakAt));
            Assert.Equal(now, breakAt, 6);
            Assert.False(NineLawSeverRules.ConsumeBreakEvent(s, out _));

            var after = NineLawSeverRules.Snapshot(s, NineLawSeverBranch.Fire, now);
            Assert.False(after.HasPendingBreakEvent);
            Assert.Equal(0d, after.BreakAt, 6);
        }

        [Fact]
        public void RegisterBreak_ReArmsEvent_OnSubsequentBreak()
        {
            var s = new NineLawSeverRules.State();
            NineLawSeverRules.RegisterBreak(s, 0d);
            Assert.True(NineLawSeverRules.ConsumeBreakEvent(s, out _));
            Assert.False(NineLawSeverRules.ConsumeBreakEvent(s, out _));

            // 斩断期内再次失律：事件重新挂起（接线方在闸口前已拦住重复反卷，这里只验规则层重-arm 语义）。
            NineLawSeverRules.RegisterBreak(s, NineLawSeverRules.BreakDurationSeconds - 1d);
            Assert.True(NineLawSeverRules.ConsumeBreakEvent(s, out double second));
            Assert.True(second > 0d);
        }

        // ---------------- 状态快照 DTO：断供 / 虚弱 / 衰减口径 ----------------

        [Fact]
        public void Snapshot_FreshState_IsSupplied_MulsOne_NoPendingEvent()
        {
            var s = new NineLawSeverRules.State();
            var snap = NineLawSeverRules.Snapshot(s, NineLawSeverBranch.Water, 0d);
            Assert.Equal(NineLawSeverBranch.Water, snap.Branch);
            Assert.False(snap.IsDisrupted);
            Assert.False(snap.IsWeak);
            Assert.True(snap.IsSupplied);
            Assert.Equal(1f, snap.DamageMul, 4);
            Assert.Equal(1f, snap.DurationMul, 4);
            Assert.False(snap.HasPendingBreakEvent);
            Assert.Equal(0d, snap.BreakUntil, 6);
            Assert.Equal(0d, snap.WeakUntil, 6);
        }

        [Fact]
        public void Snapshot_AfterBreak_Disrupted_NotSupplied_Weak_MulsApplied()
        {
            var s = new NineLawSeverRules.State();
            const double now = 300d;
            NineLawSeverRules.RegisterBreak(s, now);

            var snap = NineLawSeverRules.Snapshot(s, NineLawSeverBranch.Fire, now);
            Assert.True(snap.IsDisrupted);
            Assert.True(snap.IsWeak);
            Assert.False(snap.IsSupplied);
            Assert.True(snap.HasPendingBreakEvent);
            Assert.Equal(now + NineLawSeverRules.BreakDurationSeconds, snap.BreakUntil, 6);
            Assert.Equal(now + NineLawSeverRules.WeakDurationSeconds, snap.WeakUntil, 6);

            // 斩断结束、虚弱期内：恢复供能，仍变钝。
            double afterBreak = now + NineLawSeverRules.BreakDurationSeconds + 0.5;
            var weak = NineLawSeverRules.Snapshot(s, NineLawSeverBranch.Fire, afterBreak);
            Assert.False(weak.IsDisrupted);
            Assert.True(weak.IsSupplied);
            Assert.True(weak.IsWeak);
            Assert.Equal(NineLawSeverRules.WeakDamageMul, weak.DamageMul, 4);
            Assert.Equal(NineLawSeverRules.WeakDurationMul, weak.DurationMul, 4);
        }

        [Fact]
        public void Snapshot_DoesNotMutateState()
        {
            var s = new NineLawSeverRules.State();
            NineLawSeverRules.RegisterBreak(s, 10d);
            NineLawSeverRules.RecordManifestation(s, 10d);

            double breakUntil = s.BreakUntil, weakUntil = s.WeakUntil;
            int count = s.ManifestCount; double windowStart = s.WindowStart;
            bool pending = s.BreakEventPending;

            NineLawSeverRules.Snapshot(s, NineLawSeverBranch.Fire, 10d);

            Assert.Equal(breakUntil, s.BreakUntil);
            Assert.Equal(weakUntil, s.WeakUntil);
            Assert.Equal(count, s.ManifestCount);
            Assert.Equal(windowStart, s.WindowStart);
            Assert.Equal(pending, s.BreakEventPending);
        }

        // ---------------- 阈值常量口径 ----------------

        [Fact]
        public void Constants_AreSane()
        {
            Assert.True(NineLawSeverRules.BreakDurationSeconds > 0f);
            Assert.True(NineLawSeverRules.WeakDurationSeconds >= NineLawSeverRules.BreakDurationSeconds);
            Assert.True(NineLawSeverRules.HeavyUseWindowSeconds > 0f);
            Assert.True(NineLawSeverRules.HeavyUseCount >= 2);
            Assert.InRange(NineLawSeverRules.WeakDamageMul, 0f, 1f);
            Assert.InRange(NineLawSeverRules.WeakDurationMul, 0f, 1f);
            Assert.True(NineLawSeverRules.PaySafetyReserveRatio >= 0f && NineLawSeverRules.PaySafetyReserveRatio < 0.5f);
        }

        // ---------------- 九律条目身份 / 封顶回归守卫（途径进化口径） ----------------

        [Fact]
        public void NineLaws_AreIndependentSingleEntries_CappedAtNinefoldQuality()
        {
            for (int i = 1; i <= 9; i++)
            {
                AbilityCodexEntry fire = AbilityCodexDb.Get("sprite_" + i.ToString("000"));
                AbilityCodexEntry water = AbilityCodexDb.Get("sprite_" + (136 + i).ToString("000"));

                Assert.NotNull(fire);
                Assert.NotNull(water);
                Assert.Equal("fire_law_" + i.ToString("00"), fire.ChainId);
                Assert.Equal("water_law_" + i.ToString("00"), water.ChainId);
                Assert.Single(AbilityCodexDb.ByChain(fire.ChainId));
                Assert.Single(AbilityCodexDb.ByChain(water.ChainId));

                // 九律品质封顶 10 阶；自进化只原地 +1，不换条目、不改名。
                Assert.Equal("九律", fire.Quality);
                Assert.Equal("九律", water.Quality);
                Assert.Equal(10, AbilityQuality.CeilingTier(fire));
                Assert.Equal(10, AbilityQuality.CeilingTier(water));
                Assert.Equal(0, AbilityQuality.NextTier(fire, 10));
                Assert.Equal(0, AbilityQuality.NextTier(water, 10));
            }
        }
    }
}
#endif
