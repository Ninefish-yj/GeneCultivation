#if UNIT_TESTS
using System.Collections.Generic;
using Code.Combat.Moves;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Combat
{
    /// <summary>
    /// 十二招终极技注册表（存档 §2.4）与编排表（§2.5）纯逻辑测试：
    /// id 唯一 / 可查 / 字段非空、12 系全覆盖、三段编排轨道完整。不引用 UnityEngine / Actor。
    /// </summary>
    public class UltimateDbTests
    {
        private static readonly string[] ExpectedIds =
        {
            "mv_element_doom", "mv_beast_avatar", "mv_blood_ocean", "mv_spirit_sense",
            "mv_mind_abyss", "mv_space_tear", "mv_time_freeze", "mv_life_bloom",
            "mv_death_ferry", "mv_fate_verdict", "mv_machine_flood", "mv_concept_null",
        };

        [Fact]
        public void Registry_HasExactlyTwelveMoves_IdsUniqueAndLookupable()
        {
            Assert.Equal(12, UltimateDb.Count);
            var seen = new HashSet<string>();
            foreach (string id in ExpectedIds)
            {
                Assert.True(seen.Add(id), "id 重复: " + id);
                UltimateMechanic m = UltimateDb.Get(id);
                Assert.NotNull(m);
                Assert.True(m.Radius > 0f, id + " 半径必须为正");
                Assert.True(m.DamageMul > 0f, id + " 伤害倍率必须为正");
                Assert.True(m.Samples >= 2, id + " 采样下限 2");
                Assert.False(string.IsNullOrEmpty(UltimateDb.NameOf(id)), id + " 招式名占位缺失");
            }
            Assert.Equal(12, seen.Count);
            Assert.Null(UltimateDb.Get("mv_not_exists"));
        }

        [Fact]
        public void Registry_CoversAllTwelveSeries_OneMoveEach()
        {
            var covered = new HashSet<AbilitySeries>();
            foreach (string id in ExpectedIds)
            {
                UltimateMechanic m = UltimateDb.Get(id);
                Assert.True(covered.Add(m.Series), "系别重复: " + m.Series);
                Assert.Equal(id, UltimateDb.MoveIdOf(m.Series));
                Assert.Same(m, UltimateDb.OfSeries(m.Series));
            }
            Assert.Equal(12, covered.Count);

            // 枚举 12 系全部有对应终极技
            foreach (AbilitySeries series in System.Enum.GetValues(typeof(AbilitySeries)))
            {
                Assert.True(UltimateDb.MoveIdOf(series) != null, "缺系别: " + series);
            }
        }

        [Fact]
        public void Choreography_EachMoveHasThreeOrderedTracks_ExistingFxIds()
        {
            Assert.Equal(12, UltimateChoreography.Count);
            foreach (string id in ExpectedIds)
            {
                UltimateTrackSpec[] tracks = UltimateChoreography.TracksOf(id);
                Assert.NotNull(tracks);
                Assert.Equal(3, tracks.Length);
                Assert.Equal(UltimatePhase.Charge, tracks[0].Phase);
                Assert.Equal(UltimatePhase.Critical, tracks[1].Phase);
                Assert.Equal(UltimatePhase.Burst, tracks[2].Phase);
                foreach (UltimateTrackSpec t in tracks)
                {
                    Assert.False(string.IsNullOrEmpty(t.FxId), id + " 特效 id 缺失");
                    Assert.True(t.Duration > 0f, id + " 相位时长必须为正");
                    Assert.InRange(t.Alpha, 0f, 1f);
                    Assert.True(t.Scale > 0f, id + " 缩放必须为正");
                }
            }
            Assert.Null(UltimateChoreography.TracksOf("mv_not_exists"));
        }

        [Fact]
        public void Rule_ResolvesMoveBySeries_GateChecks()
        {
            Assert.False(UltimateRule.CanCast(false, 11, true, null));
            Assert.False(UltimateRule.CanCast(true, 10, true, null));
            Assert.False(UltimateRule.CanCast(true, 11, false, null));

            foreach (AbilitySeries series in System.Enum.GetValues(typeof(AbilitySeries)))
            {
                string moveId = UltimateRule.ResolveMoveId(series);
                Assert.NotNull(moveId);
                Assert.NotNull(UltimateRule.Resolve(series));
            }
            Assert.True(UltimateRule.MeetsRealmGate(11));
            Assert.False(UltimateRule.MeetsRealmGate(10));
            Assert.Equal(11, UltimateRule.RealmGate);
        }
    }
}
#endif
