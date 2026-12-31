#if UNIT_TESTS
using Code.Combat.Duel;
using Xunit;

namespace GeneCultivation.Tests.Combat
{
    public class DuelArenaRulesTests
    {
        private const float Eps = 1e-4f;

        // ---------- CanStart ----------

        [Fact]
        public void CanStart_ChallengerNotAlive_RejectsNoChallenger()
        {
            var reason = DuelArenaRules.CanStart(false, true, false, true, true, 5f);
            Assert.Equal(DuelDenyReason.NoChallenger, reason);
        }

        [Fact]
        public void CanStart_DefenderNotAlive_RejectsNoDefender()
        {
            var reason = DuelArenaRules.CanStart(true, false, false, true, true, 5f);
            Assert.Equal(DuelDenyReason.NoDefender, reason);
        }

        [Fact]
        public void CanStart_SameUnit_RejectsSameUnit()
        {
            var reason = DuelArenaRules.CanStart(true, true, true, true, true, 5f);
            Assert.Equal(DuelDenyReason.SameUnit, reason);
        }

        [Fact]
        public void CanStart_ChallengerNotEligible_RejectsNotEligible()
        {
            var reason = DuelArenaRules.CanStart(true, true, false, false, true, 5f);
            Assert.Equal(DuelDenyReason.NotEligible, reason);
        }

        [Fact]
        public void CanStart_DefenderNotEligible_RejectsNotEligible()
        {
            var reason = DuelArenaRules.CanStart(true, true, false, true, false, 5f);
            Assert.Equal(DuelDenyReason.NotEligible, reason);
        }

        [Fact]
        public void CanStart_TooFar_RejectsTooFar()
        {
            var reason = DuelArenaRules.CanStart(true, true, false, true, true,
                DuelArenaRules.MaxStartDistanceTiles + 1f);
            Assert.Equal(DuelDenyReason.TooFar, reason);
        }

        [Fact]
        public void CanStart_AllConditionsMet_AllowsNone()
        {
            var reason = DuelArenaRules.CanStart(true, true, false, true, true,
                DuelArenaRules.MaxStartDistanceTiles);
            Assert.Equal(DuelDenyReason.None, reason);
        }

        // ---------- DamageAllowedToFloor ----------

        [Fact]
        public void Damage_FullDamageAllowed_WhenAboveFloor()
        {
            // 当前 100，伤害 10，扣后 90，高于地板 12 → 全额 10
            float dmg = DuelArenaRules.DamageAllowedToFloor(100f, 10f, 100f, DuelArenaRules.HpFloorRatio);
            Assert.Equal(10f, dmg, 4);
        }

        [Fact]
        public void Damage_FullDamageAllowed_WhenLandingExactlyOnFloor()
        {
            // 当前 20，伤害 8，扣后恰好 12（地板）→ 全额 8
            float dmg = DuelArenaRules.DamageAllowedToFloor(20f, 8f, 100f, DuelArenaRules.HpFloorRatio);
            Assert.Equal(8f, dmg, 4);
        }

        [Fact]
        public void Damage_Zero_WhenAlreadyBelowFloor()
        {
            // 当前 10 已在地板 12 之下 → 不再扣血
            float dmg = DuelArenaRules.DamageAllowedToFloor(10f, 5f, 100f, DuelArenaRules.HpFloorRatio);
            Assert.Equal(0f, dmg, 4);
        }

        [Fact]
        public void Damage_ClampedToFloor_WhenDamageExceedsRemaining()
        {
            // 当前 20，伤害 30，只能扣到地板 12 → 允许 8
            float dmg = DuelArenaRules.DamageAllowedToFloor(20f, 30f, 100f, DuelArenaRules.HpFloorRatio);
            Assert.Equal(8f, dmg, 4);
        }

        [Fact]
        public void Damage_Zero_ForNegativeDamage()
        {
            Assert.Equal(0f, DuelArenaRules.DamageAllowedToFloor(100f, -5f, 100f, DuelArenaRules.HpFloorRatio), 4);
        }

        [Fact]
        public void Damage_Zero_ForNaNOrInfiniteDamage()
        {
            Assert.Equal(0f, DuelArenaRules.DamageAllowedToFloor(100f, float.NaN, 100f, DuelArenaRules.HpFloorRatio), 4);
            Assert.Equal(0f, DuelArenaRules.DamageAllowedToFloor(100f, float.PositiveInfinity, 100f, DuelArenaRules.HpFloorRatio), 4);
            Assert.Equal(0f, DuelArenaRules.DamageAllowedToFloor(100f, float.NegativeInfinity, 100f, DuelArenaRules.HpFloorRatio), 4);
        }

        // ---------- ClampToRing ----------

        [Fact]
        public void Clamp_InsideRing_Unchanged_ReturnsFalse()
        {
            bool clamped = DuelArenaRules.ClampToRing(0f, 0f, 1f, 0f, DuelArenaRules.RingRadiusTiles,
                out float x, out float y);
            Assert.False(clamped);
            Assert.Equal(1f, x, 4);
            Assert.Equal(0f, y, 4);
        }

        [Fact]
        public void Clamp_OnBoundary_Unchanged_ReturnsFalse()
        {
            // (3,4) 距圆心 5，恰在边界上
            bool clamped = DuelArenaRules.ClampToRing(0f, 0f, 3f, 4f, DuelArenaRules.RingRadiusTiles,
                out float x, out float y);
            Assert.False(clamped);
            Assert.Equal(3f, x, 4);
            Assert.Equal(4f, y, 4);
        }

        [Fact]
        public void Clamp_OutsideRing_PulledToBoundary_ReturnsTrue()
        {
            bool clamped = DuelArenaRules.ClampToRing(0f, 0f, 10f, 0f, DuelArenaRules.RingRadiusTiles,
                out float x, out float y);
            Assert.True(clamped);
            Assert.Equal(DuelArenaRules.RingRadiusTiles, x, 4);
            Assert.Equal(0f, y, 4);
        }

        [Fact]
        public void Clamp_OutsideRing_Diagonal_LandsOnBoundaryCircle()
        {
            bool clamped = DuelArenaRules.ClampToRing(0f, 0f, 10f, 10f, DuelArenaRules.RingRadiusTiles,
                out float x, out float y);
            Assert.True(clamped);
            float dist = (float)System.Math.Sqrt(x * x + y * y);
            Assert.Equal(DuelArenaRules.RingRadiusTiles, dist, 3);
            Assert.Equal(x, y, 4);
        }

        [Fact]
        public void Clamp_RadiusZero_OutputsCenter_ReturnsTrue()
        {
            bool clamped = DuelArenaRules.ClampToRing(2f, 3f, 10f, 10f, 0f,
                out float x, out float y);
            Assert.True(clamped);
            Assert.Equal(2f, x, 4);
            Assert.Equal(3f, y, 4);
        }

        [Fact]
        public void Clamp_PointCoincidentWithCenter_Unchanged_ReturnsFalse()
        {
            bool clamped = DuelArenaRules.ClampToRing(0f, 0f, 0f, 0f, DuelArenaRules.RingRadiusTiles,
                out float x, out float y);
            Assert.False(clamped);
            Assert.Equal(0f, x, 4);
            Assert.Equal(0f, y, 4);
        }

        // ---------- ArenaPoints ----------

        [Fact]
        public void ArenaPoints_HorizontalDir_SymmetricPositions()
        {
            DuelArenaRules.ArenaPoints(0f, 0f, 1f, 0f, DuelArenaRules.ArenaSpanTiles,
                out float ax, out float ay, out float bx, out float by);
            Assert.Equal(-DuelArenaRules.ArenaSpanTiles, ax, 4);
            Assert.Equal(0f, ay, 4);
            Assert.Equal(DuelArenaRules.ArenaSpanTiles, bx, 4);
            Assert.Equal(0f, by, 4);
        }

        [Fact]
        public void ArenaPoints_VerticalDir_SymmetricPositions()
        {
            DuelArenaRules.ArenaPoints(0f, 0f, 0f, 1f, DuelArenaRules.ArenaSpanTiles,
                out float ax, out float ay, out float bx, out float by);
            Assert.Equal(0f, ax, 4);
            Assert.Equal(-DuelArenaRules.ArenaSpanTiles, ay, 4);
            Assert.Equal(0f, bx, 4);
            Assert.Equal(DuelArenaRules.ArenaSpanTiles, by, 4);
        }

        [Fact]
        public void ArenaPoints_DiagonalDir_SymmetricAlongDiagonal()
        {
            DuelArenaRules.ArenaPoints(0f, 0f, 1f, 1f, DuelArenaRules.ArenaSpanTiles,
                out float ax, out float ay, out float bx, out float by);
            float offset = DuelArenaRules.ArenaSpanTiles / (float)System.Math.Sqrt(2);
            Assert.Equal(-offset, ax, 3);
            Assert.Equal(-offset, ay, 3);
            Assert.Equal(offset, bx, 3);
            Assert.Equal(offset, by, 3);
        }

        [Fact]
        public void ArenaPoints_ZeroVector_FallsBackToHorizontal()
        {
            DuelArenaRules.ArenaPoints(0f, 0f, 0f, 0f, DuelArenaRules.ArenaSpanTiles,
                out float ax, out float ay, out float bx, out float by);
            Assert.Equal(-DuelArenaRules.ArenaSpanTiles, ax, 4);
            Assert.Equal(0f, ay, 4);
            Assert.Equal(DuelArenaRules.ArenaSpanTiles, bx, 4);
            Assert.Equal(0f, by, 4);
        }

        [Fact]
        public void ArenaPoints_AnyDir_ABIsCenteredAndSpanCorrect()
        {
            // 中点为两站位中点，间距 = 2 × span
            DuelArenaRules.ArenaPoints(4f, -6f, 0.6f, 0.8f, DuelArenaRules.ArenaSpanTiles,
                out float ax, out float ay, out float bx, out float by);
            Assert.Equal(4f, (ax + bx) * 0.5f, 4);
            Assert.Equal(-6f, (ay + by) * 0.5f, 4);
            float gap = (float)System.Math.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay));
            Assert.Equal(2f * DuelArenaRules.ArenaSpanTiles, gap, 3);
        }

        // ---------- Decide ----------

        [Fact]
        public void Decide_ChallengerAtFloor_DefenderWins()
        {
            var outcome = DuelArenaRules.Decide(0.10f, 0.50f, 10f, DuelArenaRules.DuelTimeoutSeconds);
            Assert.Equal(DuelOutcome.DefenderWins, outcome);
        }

        [Fact]
        public void Decide_DefenderAtFloor_ChallengerWins()
        {
            var outcome = DuelArenaRules.Decide(0.50f, 0.10f, 10f, DuelArenaRules.DuelTimeoutSeconds);
            Assert.Equal(DuelOutcome.ChallengerWins, outcome);
        }

        [Fact]
        public void Decide_BothAtFloor_Draw()
        {
            var outcome = DuelArenaRules.Decide(0.10f, 0.10f, 10f, DuelArenaRules.DuelTimeoutSeconds);
            Assert.Equal(DuelOutcome.Draw, outcome);
        }

        [Fact]
        public void Decide_NotTimeout_NobodyDown_None()
        {
            var outcome = DuelArenaRules.Decide(0.50f, 0.40f, 10f, DuelArenaRules.DuelTimeoutSeconds);
            Assert.Equal(DuelOutcome.None, outcome);
        }

        [Fact]
        public void Decide_TimeoutChallengerHigher_GapReached_ChallengerWins()
        {
            var outcome = DuelArenaRules.Decide(0.50f, 0.30f, DuelArenaRules.DuelTimeoutSeconds,
                DuelArenaRules.DuelTimeoutSeconds);
            Assert.Equal(DuelOutcome.ChallengerWins, outcome);
        }

        [Fact]
        public void Decide_TimeoutDefenderHigher_GapReached_DefenderWins()
        {
            var outcome = DuelArenaRules.Decide(0.30f, 0.50f, DuelArenaRules.DuelTimeoutSeconds,
                DuelArenaRules.DuelTimeoutSeconds);
            Assert.Equal(DuelOutcome.DefenderWins, outcome);
        }

        [Fact]
        public void Decide_TimeoutGapBelowThreshold_Draw()
        {
            var outcome = DuelArenaRules.Decide(0.50f, 0.48f, DuelArenaRules.DuelTimeoutSeconds,
                DuelArenaRules.DuelTimeoutSeconds);
            Assert.Equal(DuelOutcome.Draw, outcome);
        }

        [Fact]
        public void Decide_TimeoutGapExactlyThreshold_HigherSideWins()
        {
            // 血差恰好 0.05，按 ≥ 口径判比例高者胜
            var outcome = DuelArenaRules.Decide(0.50f, 0.45f, DuelArenaRules.DuelTimeoutSeconds,
                DuelArenaRules.DuelTimeoutSeconds);
            Assert.Equal(DuelOutcome.ChallengerWins, outcome);
        }

        [Fact]
        public void Decide_ElapsedExactlyTimeout_UsesTimeoutBranch()
        {
            var outcome = DuelArenaRules.Decide(0.60f, 0.40f, DuelArenaRules.DuelTimeoutSeconds,
                DuelArenaRules.DuelTimeoutSeconds);
            Assert.Equal(DuelOutcome.ChallengerWins, outcome);
        }

        [Fact]
        public void Decide_JustBeforeTimeout_AboveFloor_RemainsNone()
        {
            var outcome = DuelArenaRules.Decide(0.60f, 0.40f, DuelArenaRules.DuelTimeoutSeconds - 0.1f,
                DuelArenaRules.DuelTimeoutSeconds);
            Assert.Equal(DuelOutcome.None, outcome);
        }
    }
}
#endif
