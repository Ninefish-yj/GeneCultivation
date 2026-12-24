#if UNIT_TESTS
using System.Collections.Generic;
using Code.Realm;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 纪元主宰选拔/裁决纯逻辑：首任就任、夺权/失败虚弱、年度额度、加成系数口径。
    /// Actor 侧的特质/状态挂载与清理由 RealmJudge 链路在游戏内验证。
    /// </summary>
    public class EraDominatorTests
    {
        private static EraDominatorSnapshot Snapshot(string id, float power)
        {
            return new EraDominatorSnapshot { ActorId = id, Name = "actor_" + id, Power = power };
        }

        [Fact]
        public void Inaugural_PicksStrongestCandidate()
        {
            var candidates = new List<EraDominatorSnapshot>
            {
                Snapshot("1", 100f),
                Snapshot("2", 420f),
                Snapshot("3", 260f),
            };

            var winner = EraDominatorCore.PickInaugural(candidates);

            Assert.NotNull(winner);
            Assert.Equal("2", winner.ActorId);
        }

        [Fact]
        public void Inaugural_EmptyOrNull_ReturnsNull()
        {
            Assert.Null(EraDominatorCore.PickInaugural(null));
            Assert.Null(EraDominatorCore.PickInaugural(new List<EraDominatorSnapshot>()));
        }

        [Fact]
        public void Contest_NoIncumbent_TakesSeat()
        {
            var challenger = Snapshot("9", 100f);

            var action = EraDominatorCore.DecideContest(null, challenger, 5, EraDominatorCore.MaxChallengesPerYear);

            Assert.Equal(EraDominatorAction.TakeSeat, action);
        }

        [Fact]
        public void Contest_StrongerChallenger_Usurps()
        {
            var incumbent = Snapshot("1", 300f);
            var challenger = Snapshot("2", 310f);

            var action = EraDominatorCore.DecideContest(incumbent, challenger, 0, EraDominatorCore.MaxChallengesPerYear);

            Assert.Equal(EraDominatorAction.Usurp, action);
        }

        [Fact]
        public void Contest_WeakerChallenger_Repels()
        {
            var incumbent = Snapshot("1", 300f);
            var challenger = Snapshot("2", 290f);

            var action = EraDominatorCore.DecideContest(incumbent, challenger, 0, EraDominatorCore.MaxChallengesPerYear);

            Assert.Equal(EraDominatorAction.Repel, action);
        }

        [Fact]
        public void Contest_EqualPower_Repels_StrictlyStrongerRequired()
        {
            var incumbent = Snapshot("1", 300f);
            var challenger = Snapshot("2", 300f);

            var action = EraDominatorCore.DecideContest(incumbent, challenger, 0, EraDominatorCore.MaxChallengesPerYear);

            Assert.Equal(EraDominatorAction.Repel, action);
        }

        [Fact]
        public void Contest_QuotaExhausted_BlockedRegardlessOfPower()
        {
            var incumbent = Snapshot("1", 300f);
            var challenger = Snapshot("2", 900f);

            var action = EraDominatorCore.DecideContest(incumbent, challenger,
                EraDominatorCore.MaxChallengesPerYear, EraDominatorCore.MaxChallengesPerYear);

            Assert.Equal(EraDominatorAction.BlockedQuota, action);
        }

        [Fact]
        public void Contest_QuotaExhausted_BlockedWeakChallengerToo()
        {
            var incumbent = Snapshot("1", 300f);
            var challenger = Snapshot("2", 100f);

            var action = EraDominatorCore.DecideContest(incumbent, challenger,
                EraDominatorCore.MaxChallengesPerYear, EraDominatorCore.MaxChallengesPerYear);

            Assert.Equal(EraDominatorAction.BlockedQuota, action);
        }

        [Fact]
        public void Contest_NullChallenger_Repels()
        {
            var incumbent = Snapshot("1", 300f);

            var action = EraDominatorCore.DecideContest(incumbent, null, 0, EraDominatorCore.MaxChallengesPerYear);

            Assert.Equal(EraDominatorAction.Repel, action);
        }

        [Fact]
        public void Bonus_Multipliers_MatchLogSpec()
        {
            Assert.Equal(0.20f, EraDominatorCore.AttackBonusPercent);
            Assert.Equal(0.20f, EraDominatorCore.DefenseBonusPercent);
            Assert.Equal(0.10f, EraDominatorCore.SpeedBonusPercent);

            Assert.Equal(1.20f, EraDominatorCore.AttackDamageMultiplier);
            Assert.Equal(0.80f, EraDominatorCore.DamageTakenMultiplier);
            Assert.Equal(1.10f, EraDominatorCore.SpeedMultiplier);
        }

        [Fact]
        public void MaxChallengesPerYear_KeepsDesignQuota()
        {
            Assert.Equal(3, EraDominatorCore.MaxChallengesPerYear);
        }
    }
}
#endif
