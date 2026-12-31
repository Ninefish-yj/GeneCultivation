#if UNIT_TESTS
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 旧 9 条归档召唤条目意图复核回归（2026-12-28）：
    /// 名册分类必须与 docs/召唤9条复核落地.md 一致——真随从走 SummonEngine，替身/分身、场地储备、
    /// 复活类不得硬塞 summoned 单位；归档旧 id 仍不在当前 290 条图鉴内。纯数据表 + 纯规则判定，不依赖 Unity。
    /// </summary>
    public class SummonIntentTests
    {
        private static readonly Dictionary<string, SummonIntentKind> _expected =
            new Dictionary<string, SummonIntentKind>
            {
                { "sprite_036", SummonIntentKind.SelfDouble },       // 壁虎断尾：离体断肢诱饵
                { "sprite_040", SummonIntentKind.RealMinion },      // 乌鸦衔信：信使随从
                { "sprite_044", SummonIntentKind.RealMinion },      // 蜂群：战斗群蜂
                { "sprite_188", SummonIntentKind.SelfDouble },      // 双身：自身分身
                { "sprite_241", SummonIntentKind.FieldOrReserve },  // 种子库：种子储备/延时催生
                { "sprite_246", SummonIntentKind.RealMinion },      // 护花：贴身护持植物
                { "sprite_260", SummonIntentKind.FieldOrReserve },  // 世界树：庇护治愈场域
                { "sprite_275", SummonIntentKind.RealMinion },      // 尸变：尸傀随从
                { "sprite_281", SummonIntentKind.Revival },         // 还魂：死者短时复归
            };

        [Fact]
        public void ArchivedRoster_HasNineDistinctRecords()
        {
            Assert.Equal(9, SummonIntent.Archived.Count);
            var ids = new HashSet<string>();
            foreach (SummonIntentRecord r in SummonIntent.Archived)
            {
                Assert.False(string.IsNullOrEmpty(r.Id));
                Assert.False(string.IsNullOrEmpty(r.NameZh));
                Assert.True(ids.Add(r.Id), "归档 id 重复：" + r.Id);
            }
            Assert.Equal(_expected.Count, ids.Count);
        }

        [Fact]
        public void IntentClassification_MatchesDesignJudgment()
        {
            foreach (KeyValuePair<string, SummonIntentKind> kv in _expected)
            {
                Assert.True(SummonIntent.TryGet(kv.Key, out SummonIntentRecord r), kv.Key + " 不在归档名册");
                Assert.True(kv.Value == r.Intent, kv.Key + "（" + r.NameZh + "）意图判定不符");
                Assert.Equal(SummonIntent.IsRealMinion(r.Intent), r.Intent == SummonIntentKind.RealMinion);
            }
        }

        [Fact]
        public void ArchivedEntries_AreGoneFromCurrent281Codex()
        {
            foreach (SummonIntentRecord r in SummonIntent.Archived)
            {
                AbilityCodexEntry e = AbilityCodexDb.Get(r.Id);
                if (e == null) continue; // 未入册
                // 旧编号即便被元素系复用，也不得沿用旧条目名或旧 Summon 结算（sprite_281 现役为万水听令，除外）。
                Assert.NotEqual(r.NameZh, e.Name);
                if (r.Id != "sprite_281")
                    Assert.NotEqual(AbilityEffectKind.Summon, e.EffectKind);
            }
        }

        [Fact]
        public void NonMinionIntent_MustNotRouteToSummonEngine()
        {
            foreach (SummonIntentRecord r in SummonIntent.Archived)
            {
                bool engine = SummonIntent.IsRealMinion(r.Intent);
                if (r.Intent == SummonIntentKind.SelfDouble)
                {
                    Assert.False(engine, r.NameZh + " 替身分身不应进随从管线");
                    Assert.Contains("不计随从上限", r.Settlement);
                }
                else if (r.Intent == SummonIntentKind.FieldOrReserve)
                {
                    Assert.False(engine, r.NameZh + " 场地储备不应进随从管线");
                    Assert.DoesNotContain("SummonEngine", r.Settlement);
                    Assert.Contains("随从", r.Settlement);
                }
                else if (r.Intent == SummonIntentKind.Revival)
                {
                    Assert.False(engine, r.NameZh + " 还魂不是随从");
                    Assert.Contains("不是随从", r.Settlement);
                }
            }
        }

        [Fact]
        public void RealMinionRecords_RouteToSummonEngine()
        {
            foreach (SummonIntentRecord r in SummonIntent.Archived)
            {
                if (SummonIntent.IsRealMinion(r.Intent))
                    Assert.Contains("SummonEngine", r.Settlement);
            }
        }

        // ---------- 还魂 / 尸变新鲜度纯规则 ----------

        [Theory]
        [InlineData(0f, true)]
        [InlineData(30f, true)]
        [InlineData(60f, true)]
        [InlineData(60.01f, false)]
        [InlineData(120f, false)]
        public void Revival_Eligibility_FollowsFreshnessWindow(float pSeconds, bool pExpected)
        {
            Assert.Equal(pExpected, RevivalRules.CanRevive(pSeconds));
        }

        [Theory]
        [InlineData(float.NaN, false)]
        [InlineData(float.NegativeInfinity, false)]
        [InlineData(-1f, false)]
        public void Revival_InvalidDeathTime_IsIneligible(float pSeconds, bool pExpected)
        {
            Assert.Equal(pExpected, RevivalRules.CanRevive(pSeconds));
        }

        [Fact]
        public void Revival_InvalidWindow_IsIneligible()
        {
            Assert.False(RevivalRules.CanRevive(10f, 0f));
            Assert.False(RevivalRules.CanRevive(10f, float.NaN));
        }

        [Theory]
        [InlineData(0f, true)]
        [InlineData(100f, true)]
        [InlineData(120f, true)]
        [InlineData(120.01f, false)]
        public void Corpse_Eligibility_FollowsFreshnessWindow(float pSeconds, bool pExpected)
        {
            Assert.Equal(pExpected, RevivalRules.CanRaiseCorpse(pSeconds));
        }

        [Theory]
        [InlineData(5f, 2)]
        [InlineData(80f, 1)]
        [InlineData(120f, 0)]
        [InlineData(float.NaN, 0)]
        public void Corpse_FreshnessTier(float pSeconds, int pExpectedTier)
        {
            Assert.Equal(pExpectedTier, RevivalRules.CorpseFreshnessTier(pSeconds));
        }
    }
}
#endif
