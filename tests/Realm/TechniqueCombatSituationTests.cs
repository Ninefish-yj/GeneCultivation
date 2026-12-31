#if UNIT_TESTS
using System;
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 情境选招（<see cref="TechniqueCombatSituationRules"/>）纯逻辑无头测试：
    /// 意图推导、打分表方向与相对大小、择优确定性与平手轮转；覆盖名册全量行不抛异常。
    /// 不引用 UnityEngine / Actor，测试数据直接 new <see cref="TechniqueRow"/> 或取名册已有行。
    /// </summary>
    public class TechniqueCombatSituationTests
    {
        // ================= 意图推导 IntentOf =================

        [Fact]
        public void IntentOf_MapsEffectKindsToIntents()
        {
            // Heal → Sustain
            TechniqueRow heal = TechniqueRoster.Find("tq_wenyang");
            Assert.Equal(TechniqueIntent.Sustain, TechniqueCombatSituationRules.IntentOf(heal));

            // Shield / Buff / Utility+Buff → Guard
            Assert.Equal(TechniqueIntent.Guard, TechniqueCombatSituationRules.IntentOf(TechniqueRoster.Find("tq_yuwen")));
            Assert.Equal(TechniqueIntent.Guard, TechniqueCombatSituationRules.IntentOf(TechniqueRoster.Find("tq_tianxin")));
            Assert.Equal(TechniqueIntent.Guard, TechniqueCombatSituationRules.IntentOf(TechniqueRoster.Find("tq_pingxin")));

            // Control / Debuff / Dot → Control
            Assert.Equal(TechniqueIntent.Control, TechniqueCombatSituationRules.IntentOf(TechniqueRoster.Find("tq_yuhuo_zhenshe")));
            Assert.Equal(TechniqueIntent.Control, TechniqueCombatSituationRules.IntentOf(TechniqueRoster.Find("tq_furan")));
            Assert.Equal(TechniqueIntent.Control, TechniqueCombatSituationRules.IntentOf(TechniqueRoster.Find("tq_xiaogu")));

            // Mobility 途径 → Mobility
            Assert.Equal(TechniqueIntent.Mobility, TechniqueCombatSituationRules.IntentOf(TechniqueRoster.Find("tq_tuihuo")));

            // Terrain → Support；Summon 名册暂无，构造一行补充分支
            Assert.Equal(TechniqueIntent.Support, TechniqueCombatSituationRules.IntentOf(TechniqueRoster.Find("tq_huozhao")));
            TechniqueRow summon = MakeRow("tq_test_summon", TechniqueId.Summon, AbilityEffectKind.Summon, AbilityFxPattern.Summon, 0.8f, 2.0f);
            Assert.Equal(TechniqueIntent.Support, TechniqueCombatSituationRules.IntentOf(summon));

            // 高 Power 伤害 → Burst；大半径伤害 → Burst；普通伤害 → Strike
            TechniqueRow burstPower = MakeRow("tq_test_burst_power", TechniqueId.Melee, AbilityEffectKind.Damage, AbilityFxPattern.Burst, 1.30f, 1.0f);
            TechniqueRow burstRadius = MakeRow("tq_test_burst_radius", TechniqueId.Melee, AbilityEffectKind.Damage, AbilityFxPattern.Wave, 0.50f, 3.0f);
            Assert.Equal(TechniqueIntent.Burst, TechniqueCombatSituationRules.IntentOf(burstPower));
            Assert.Equal(TechniqueIntent.Burst, TechniqueCombatSituationRules.IntentOf(burstRadius));
            Assert.Equal(TechniqueIntent.Strike, TechniqueCombatSituationRules.IntentOf(TechniqueRoster.Find("tq_liaoren")));
        }

        [Fact]
        public void IntentOf_AllRosterRows_NoThrow_AndCoverEveryIntent()
        {
            var seen = new HashSet<TechniqueIntent>();
            foreach (TechniqueRow row in TechniqueRoster.All)
            {
                TechniqueIntent intent = TechniqueCombatSituationRules.IntentOf(row);
                Assert.True(Enum.IsDefined(typeof(TechniqueIntent), intent), row.Id);
                seen.Add(intent);
            }
            // 七个意图都要在 529 条名册行上被覆盖到。
            foreach (TechniqueIntent intent in Enum.GetValues(typeof(TechniqueIntent)))
                Assert.Contains(intent, seen);
        }

        // ================= 打分 Score =================

        [Fact]
        public void Score_Sustain_PrioritizedWhenLowHp_NeglectedAtFullHp()
        {
            TechniqueRow heal = TechniqueRoster.Find("tq_wenyang");
            TechniqueCombatSituation lowHp = Sit(selfHp: 0.3f);
            TechniqueCombatSituation midHp = Sit(selfHp: 0.6f);
            TechniqueCombatSituation fullHp = Sit(selfHp: 0.95f);
            float low = TechniqueCombatSituationRules.Score(heal, lowHp);
            float mid = TechniqueCombatSituationRules.Score(heal, midHp);
            float full = TechniqueCombatSituationRules.Score(heal, fullHp);
            Assert.True(low > mid, "残血治疗分应高于中血：" + low + " vs " + mid);
            Assert.True(mid > full, "中血治疗分应高于满血：" + mid + " vs " + full);
        }

        [Fact]
        public void Score_Guard_OutranksStrikeWhenSelfHurt()
        {
            TechniqueRow guard = TechniqueRoster.Find("tq_yuwen");
            TechniqueRow strike = TechniqueRoster.Find("tq_liaoren");
            TechniqueCombatSituation sit = Sit(selfHp: 0.4f);
            Assert.True(TechniqueCombatSituationRules.Score(guard, sit) > TechniqueCombatSituationRules.Score(strike, sit));
        }

        [Fact]
        public void Score_Burst_OutranksStrike_WhenEnemyLowHp()
        {
            TechniqueRow burst = MakeRow("tq_test_burst", TechniqueId.Melee, AbilityEffectKind.Damage, AbilityFxPattern.Burst, 1.30f, 1.0f);
            TechniqueRow strike = TechniqueRoster.Find("tq_liaoren");
            TechniqueCombatSituation sit = Sit(enemyHp: 0.2f);
            Assert.True(TechniqueCombatSituationRules.Score(burst, sit) > TechniqueCombatSituationRules.Score(strike, sit));
        }

        [Fact]
        public void Score_Stun_BoostsBurst()
        {
            TechniqueRow burst = MakeRow("tq_test_burst_stun", TechniqueId.Melee, AbilityEffectKind.Damage, AbilityFxPattern.Burst, 1.30f, 1.0f);
            float notStunned = TechniqueCombatSituationRules.Score(burst, Sit(enemyHp: 0.6f, stunned: false));
            float stunned = TechniqueCombatSituationRules.Score(burst, Sit(enemyHp: 0.6f, stunned: true));
            Assert.True(stunned > notStunned, "眩晕敌人应加权爆发：" + stunned + " vs " + notStunned);
        }

        [Fact]
        public void Score_RepeatPenalty_DownweightsSameTechnique()
        {
            TechniqueRow row = TechniqueRoster.Find("tq_liaoren");
            float fresh = TechniqueCombatSituationRules.Score(row, Sit(lastCast: null, repeats: 0));
            float once = TechniqueCombatSituationRules.Score(row, Sit(lastCast: row.Id, repeats: 1));
            float twice = TechniqueCombatSituationRules.Score(row, Sit(lastCast: row.Id, repeats: 2));
            Assert.True(once < fresh, "重复一次应降权：" + once + " vs " + fresh);
            Assert.True(twice < once, "连续两次以上降权更重：" + twice + " vs " + once);
        }

        [Fact]
        public void Score_OutOfRange_DownweightsNonSelfCenteredTechnique()
        {
            TechniqueRow ranged = TechniqueRoster.Find("tq_liushi");
            float inRange = TechniqueCombatSituationRules.Score(ranged, Sit(enemyDistance: 1f));
            float outRange = TechniqueCombatSituationRules.Score(ranged, Sit(enemyDistance: 10f));
            Assert.True(outRange < inRange, "射程外应大幅降权：" + outRange + " vs " + inRange);
        }

        [Fact]
        public void Score_NonCombatCandidate_ReturnsZero()
        {
            TechniqueRow emptyId = MakeRow(null, TechniqueId.Melee, AbilityEffectKind.Damage, AbilityFxPattern.Burst, 1.0f, 1.0f);
            Assert.Equal(0f, TechniqueCombatSituationRules.Score(emptyId, Sit()));
        }

        [Fact]
        public void Score_AllRosterRows_NoThrow()
        {
            TechniqueCombatSituation sit = Sit();
            foreach (TechniqueRow row in TechniqueRoster.All)
            {
                float score = TechniqueCombatSituationRules.Score(row, sit);
                Assert.True(score >= 0f && !float.IsNaN(score), row.Id);
            }
        }

        // ================= 择优 SelectBestIndex =================

        [Fact]
        public void SelectBestIndex_EmptyOrNull_ReturnsMinusOne()
        {
            Assert.Equal(-1, TechniqueCombatSituationRules.SelectBestIndex(null, Sit(), null, null, 0));
            Assert.Equal(-1, TechniqueCombatSituationRules.SelectBestIndex(Array.Empty<TechniqueRow>(), Sit(), null, null, 0));
        }

        [Fact]
        public void SelectBestIndex_LowHp_PicksHealOverDamage()
        {
            TechniqueRow damage = TechniqueRoster.Find("tq_liaoren");
            TechniqueRow heal = TechniqueRoster.Find("tq_wenyang");
            var rows = new[] { damage, heal };
            int idx = TechniqueCombatSituationRules.SelectBestIndex(rows, Sit(selfHp: 0.3f), _ => true, _ => true, 0);
            Assert.Equal(1, idx);
        }

        [Fact]
        public void SelectBestIndex_FullHp_DoesNotPickHeal()
        {
            TechniqueRow damage = TechniqueRoster.Find("tq_liaoren");
            TechniqueRow heal = TechniqueRoster.Find("tq_wenyang");
            var rows = new[] { damage, heal };
            int idx = TechniqueCombatSituationRules.SelectBestIndex(rows, Sit(selfHp: 0.95f), _ => true, _ => true, 0);
            Assert.Equal(0, idx);
        }

        [Fact]
        public void SelectBestIndex_EnemyLowHp_PicksHighPowerDamage()
        {
            TechniqueRow strike = TechniqueRoster.Find("tq_liaoren");
            TechniqueRow burst = MakeRow("tq_test_burst_pick", TechniqueId.Melee, AbilityEffectKind.Damage, AbilityFxPattern.Burst, 1.30f, 1.0f);
            var rows = new[] { strike, burst };
            int idx = TechniqueCombatSituationRules.SelectBestIndex(rows, Sit(enemyHp: 0.2f), _ => true, _ => true, 0);
            Assert.Equal(1, idx);
        }

        [Fact]
        public void SelectBestIndex_RepeatedTechnique_SwitchesToAnother()
        {
            TechniqueRow rowA = TechniqueRoster.Find("tq_liaoren");
            TechniqueRow rowB = TechniqueRoster.Find("tq_liushi");
            var rows = new[] { rowA, rowB };
            TechniqueCombatSituation sit = Sit(lastCast: rowA.Id, repeats: 2);
            int idx = TechniqueCombatSituationRules.SelectBestIndex(rows, sit, _ => true, _ => true, 0);
            Assert.Equal(1, idx);
        }

        [Fact]
        public void SelectBestIndex_Deterministic_OnSameInput()
        {
            TechniqueRow rowA = TechniqueRoster.Find("tq_liaoren");
            TechniqueRow rowB = TechniqueRoster.Find("tq_liushi");
            TechniqueRow rowC = TechniqueRoster.Find("tq_yuhuo_zhenshe");
            var rows = new[] { rowA, rowB, rowC };
            int first = TechniqueCombatSituationRules.SelectBestIndex(rows, Sit(), _ => true, _ => true, 3);
            for (int i = 0; i < 5; i++)
            {
                int again = TechniqueCombatSituationRules.SelectBestIndex(rows, Sit(), _ => true, _ => true, 3);
                Assert.Equal(first, again);
            }
        }

        [Fact]
        public void SelectBestIndex_TiedScores_RotateByRotation()
        {
            // 构造两条基础分完全相同、Id 哈希低三位也相同的平手候选。
            string idA = null;
            string idB = null;
            for (int i = 0; i < 64 && (idA == null || idB == null); i++)
            {
                string candidate = "tie_" + i.ToString("00");
                if ((IdHash(candidate) & 7) != 0) continue;
                if (idA == null) idA = candidate;
                else idB = candidate;
            }
            Assert.NotNull(idA);
            Assert.NotNull(idB);
            TechniqueRow rowA = MakeRow(idA, TechniqueId.Melee, AbilityEffectKind.Damage, AbilityFxPattern.Burst, 1.00f, 1.6f);
            TechniqueRow rowB = MakeRow(idB, TechniqueId.Melee, AbilityEffectKind.Damage, AbilityFxPattern.Burst, 1.00f, 1.6f);
            var rows = new[] { rowA, rowB };
            Assert.Equal(0f, TechniqueCombatSituationRules.Score(rowA, Sit()) - TechniqueCombatSituationRules.Score(rowB, Sit()), 1e-4);
            Assert.Equal(0, TechniqueCombatSituationRules.SelectBestIndex(rows, Sit(), null, null, 0));
            Assert.Equal(1, TechniqueCombatSituationRules.SelectBestIndex(rows, Sit(), null, null, 1));
        }

        [Fact]
        public void SelectBestIndex_AllRosterRows_SmokeNoThrow()
        {
            TechniqueCombatSituation sit = Sit();
            int idx = TechniqueCombatSituationRules.SelectBestIndex(TechniqueRoster.All, sit, _ => true, _ => true, 0);
            Assert.True(idx == -1 || (idx >= 0 && idx < TechniqueRoster.All.Length));
        }

        // ================= 辅助 =================

        /// <summary>默认情境：境界满、双方满血、敌距 1、不眩晕、身边 1 敌、无重复。</summary>
        private static TechniqueCombatSituation Sit(
            int selfTier = 13, float selfHp = 1f, float enemyHp = 0.8f, float enemyDistance = 1f,
            bool stunned = false, int nearby = 1, string lastCast = null, int repeats = 0)
        {
            return new TechniqueCombatSituation
            {
                SelfTier = selfTier,
                SelfHpRatio = selfHp,
                EnemyHpRatio = enemyHp,
                EnemyDistance = enemyDistance,
                EnemyStunned = stunned,
                NearbyEnemies = nearby,
                LastCastId = lastCast,
                ConsecutiveRepeats = repeats
            };
        }

        /// <summary>构造一条纯测试技巧行，其余字段给安全默认值。</summary>
        private static TechniqueRow MakeRow(
            string pId, TechniqueId pKind, AbilityEffectKind pEffect, AbilityFxPattern pPattern,
            float pPower, float pRadius, int pRequireTier = 1)
        {
            return new TechniqueRow(
                pId, "测试", "Test", "测试行",
                pKind, "sprite_001", pRequireTier, 1,
                AbilityCostKind.None, 0f,
                pEffect, pPattern,
                "", "", 0u,
                pPower, pRadius, 0f,
                null, 0f, 0f);
        }

        /// <summary>与生产侧一致的稳定字符哈希（仅用于平手候选挑选）。</summary>
        private static int IdHash(string pId)
        {
            int h = 0;
            foreach (char c in pId) h = unchecked(h * 31 + c);
            return h;
        }
    }
}
#endif
