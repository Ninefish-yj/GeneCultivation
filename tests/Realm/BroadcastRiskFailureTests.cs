#if UNIT_TESTS
using System;
using System.IO;
using System.Text.Json;
using Code.Realm;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 项 6：觉醒 / 突破播报分级（首位 / 高阶保留顶条，普通觉醒与 2~7 阶突破只入历史）。
    /// </summary>
    public class RealmBroadcastPolicyTests
    {
        [Fact]
        public void Awakening_Pioneer_KeepsHistoryAndTopTip()
        {
            var v = RealmBroadcastPolicy.Awakening(isPioneer: true);
            Assert.Equal(BroadcastTier.Pioneer, v.Tier);
            Assert.True(v.WriteHistory);
            Assert.True(v.NotifyTop);
        }

        [Fact]
        public void Awakening_Ordinary_GoesHistoryOnly_NoTopTip()
        {
            var v = RealmBroadcastPolicy.Awakening(isPioneer: false);
            Assert.Equal(BroadcastTier.OrdinaryAwakening, v.Tier);
            Assert.True(v.WriteHistory);
            Assert.False(v.NotifyTop);
        }

        [Fact]
        public void Breakthrough_Pioneer_KeepsHistoryAndTopTip()
        {
            foreach (int tier in new[] { 2, 5, 8, 12 })
            {
                var v = RealmBroadcastPolicy.Breakthrough(isPioneer: true, tier);
                Assert.Equal(BroadcastTier.Pioneer, v.Tier);
                Assert.True(v.WriteHistory);
                Assert.True(v.NotifyTop);
            }
        }

        [Fact]
        public void Breakthrough_HighTier_NonPioneer_KeepsHistoryAndTopTip()
        {
            foreach (int tier in new[] { 8, 9, 10, 12 })
            {
                var v = RealmBroadcastPolicy.Breakthrough(isPioneer: false, tier);
                Assert.Equal(BroadcastTier.HighTier, v.Tier);
                Assert.True(v.WriteHistory);
                Assert.True(v.NotifyTop);
            }
        }

        [Fact]
        public void Breakthrough_LowTier_NonPioneer_GoesHistoryOnly_NoTopTip()
        {
            foreach (int tier in new[] { 2, 3, 4, 5, 6, 7 })
            {
                var v = RealmBroadcastPolicy.Breakthrough(isPioneer: false, tier);
                Assert.Equal(BroadcastTier.LowTierBreakthrough, v.Tier);
                Assert.True(v.WriteHistory);
                Assert.False(v.NotifyTop);
            }
        }

        [Fact]
        public void Boundary_SevenStaysHistoryOnly_EightKeepsTopTip()
        {
            Assert.False(RealmBroadcastPolicy.Breakthrough(false, 7).NotifyTop);
            Assert.True(RealmBroadcastPolicy.Breakthrough(false, 8).NotifyTop);
            Assert.Equal(8, RealmBroadcastPolicy.HighTierThreshold);
        }
    }

    /// <summary>
    /// 项 7：风险失败后果归类、文案键映射与一次性去重。
    /// </summary>
    public class RiskFailureReportTests
    {
        [Theory]
        [InlineData(false, false, RiskFailKind.Backlash)]
        [InlineData(true, false, RiskFailKind.Demotion)]
        [InlineData(false, true, RiskFailKind.DivinePunishment)]
        [InlineData(true, true, RiskFailKind.DivinePunishment)] // 殒命优先级高于跌落
        public void Classify_MapsActualOutcome(bool dropped, bool died, RiskFailKind expected)
        {
            Assert.Equal(expected, RiskFailureClassifier.Classify(dropped, died));
        }

        [Theory]
        [InlineData(RiskFailKind.Backlash, "risk_fail_title_backlash", "risk_fail_desc_backlash")]
        [InlineData(RiskFailKind.Demotion, "risk_fail_title_demotion", "risk_fail_desc_demotion")]
        [InlineData(RiskFailKind.DivinePunishment, "risk_fail_title_divine", "risk_fail_desc_divine")]
        public void Keys_MapPerKind(RiskFailKind kind, string titleKey, string descKey)
        {
            Assert.Equal(titleKey, RiskFailureClassifier.TitleKey(kind));
            Assert.Equal(descKey, RiskFailureClassifier.DescKey(kind));
        }

        [Fact]
        public void Dedupe_SameActorYearKind_RepeatsSuppressed()
        {
            var dedupe = new RiskFailureDedupe();
            Assert.True(dedupe.TryRecord(100L, 3, RiskFailKind.Backlash));
            Assert.False(dedupe.TryRecord(100L, 3, RiskFailKind.Backlash));
            // 换年份 / 换后果 / 换单位都重新放行
            Assert.True(dedupe.TryRecord(100L, 4, RiskFailKind.Backlash));
            Assert.True(dedupe.TryRecord(100L, 3, RiskFailKind.Demotion));
            Assert.True(dedupe.TryRecord(101L, 3, RiskFailKind.Backlash));
        }

        [Fact]
        public void Dedupe_Reset_ClearsPreviousKeys()
        {
            var dedupe = new RiskFailureDedupe();
            Assert.True(dedupe.TryRecord(200L, 1, RiskFailKind.DivinePunishment));
            dedupe.Reset();
            Assert.True(dedupe.TryRecord(200L, 1, RiskFailKind.DivinePunishment));
        }
    }

    public class RiskFailureLocaleGuardTests
    {
        private static string Root()
        {
            DirectoryInfo dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Code", "UI", "UIScale.cs"))) return dir.FullName;
                dir = dir.Parent;
            }
            throw new DirectoryNotFoundException("找不到仓库根");
        }

        [Theory]
        [InlineData("cz")]
        [InlineData("ch")]
        [InlineData("en")]
        [InlineData("de")]
        [InlineData("es")]
        [InlineData("fr")]
        [InlineData("ja")]
        [InlineData("ko")]
        [InlineData("ru")]
        public void LocalizedEvents_FormatActorAndTargetTier(string lang)
        {
            using var file = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root(), "Locales", lang + ".json")));
            var locale = file.RootElement;
            foreach (string key in new[] { "awakening_normal_title", "awakening_normal_desc" })
                Assert.False(string.IsNullOrWhiteSpace(locale.GetProperty(key).GetString()));
            foreach (RiskFailKind kind in Enum.GetValues<RiskFailKind>())
            {
                const string actor = "Nova";
                string title = locale.GetProperty(RiskFailureClassifier.TitleKey(kind)).GetString();
                string desc = locale.GetProperty(RiskFailureClassifier.DescKey(kind)).GetString();
                Assert.Contains(actor, string.Format(title, actor));
                Assert.Contains("12", string.Format(desc, actor, 12, "target"));
                string text = title + desc;
                foreach (var term in new[] { "天谴", "天譴", "神魂", "道基", "内力", "內力", "divine wrath", "foundation damaged" })
                    Assert.DoesNotContain(term, text);
                if (lang != "en")
                {
                    Assert.DoesNotContain("breakthrough", text);
                    Assert.DoesNotContain("tier ", text);
                }
            }
            if (lang == "cz" || lang == "ch")
            {
                string loss = locale.GetProperty("risk_fail_desc_backlash").GetString();
                Assert.Contains("能量", loss);
                Assert.Contains("失控", loss);
                Assert.DoesNotContain("掌控", loss);
                Assert.Contains(lang == "cz" ? "一阶" : "一階", locale.GetProperty("risk_fail_title_demotion").GetString());
                Assert.Contains("身亡", locale.GetProperty("risk_fail_title_divine").GetString());
            }
        }
    }
}
#endif
