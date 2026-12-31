#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Code.Realm;
using Code.Realm.AbilityCodex;
using Code.UI;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    public class RealmTalentLimitTests
    {
        [Fact]
        public void QualityTier_MapsElevenGrades_WithFZeroFallback()
        {
            string[] grades = { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS", "九律", "主宰" };
            for (int i = 0; i < grades.Length; i++)
                Assert.Equal(i, RealmTalentLimit.QualityTierOf(grades[i]));
            Assert.Equal(0, RealmTalentLimit.QualityTierOf(null));
            Assert.Equal(0, RealmTalentLimit.QualityTierOf("—"));
        }

        [Fact]
        public void EachDimension_BonusThresholds()
        {
            Assert.Equal(0, RealmTalentLimit.IntelligenceBonus(7.9f));
            Assert.Equal(1, RealmTalentLimit.IntelligenceBonus(8f));
            Assert.Equal(2, RealmTalentLimit.IntelligenceBonus(14f));
            Assert.Equal(3, RealmTalentLimit.IntelligenceBonus(20f));
            Assert.Equal(3, RealmTalentLimit.IntelligenceBonus(99f));

            Assert.Equal(0, RealmTalentLimit.GeneHeritageBonus(3));
            Assert.Equal(1, RealmTalentLimit.GeneHeritageBonus(4));
            Assert.Equal(2, RealmTalentLimit.GeneHeritageBonus(7));
            Assert.Equal(3, RealmTalentLimit.GeneHeritageBonus(10));
            Assert.Equal(4, RealmTalentLimit.GeneHeritageBonus(15));
            Assert.Equal(4, RealmTalentLimit.GeneHeritageBonus(99));

            Assert.Equal(0, RealmTalentLimit.EnlightenmentBonus(19999f));
            Assert.Equal(1, RealmTalentLimit.EnlightenmentBonus(20000f));
            Assert.Equal(2, RealmTalentLimit.EnlightenmentBonus(80000f));
            Assert.Equal(3, RealmTalentLimit.EnlightenmentBonus(300000f));
            Assert.Equal(3, RealmTalentLimit.EnlightenmentBonus(999999f));

            Assert.Equal(0, RealmTalentLimit.TraitBonus(false));
            Assert.Equal(2, RealmTalentLimit.TraitBonus(true));
        }

        [Fact]
        public void AnyQuality_GuaranteesFloorSix()
        {
            foreach (string q in new[] { null, "—", "F", "E", "D", "C", "B", "A", "S", "SS", "SSS", "九律", "主宰" })
                Assert.True(RealmTalentLimit.EvaluateCap(q, 0f, 0, 0f, false) >= 6, "品质 " + q + " 保底应为 6 阶");
        }

        [Fact]
        public void FGrade_WithFullTalent_ReachesCapThirteen()
        {
            // 品质 F=0 + 悟性 3 + 基因 4 + 感悟 3 + 基因共鸣 2 = 12 → 6+12=18 夹到 13
            var b = RealmTalentLimit.Evaluate("F", 20f, 15, 300000f, true);
            Assert.Equal(0, b.QualityTier);
            Assert.Equal(12, b.TotalScore);
            Assert.Equal(13, b.Cap);
        }

        [Fact]
        public void SSSAndAbove_NaturallyThirteen()
        {
            foreach (string q in new[] { "SSS", "九律", "主宰" })
            {
                var b = RealmTalentLimit.Evaluate(q, 0f, 0, 0f, false);
                Assert.Equal(13, b.Cap);
            }
        }

        [Fact]
        public void MidTier_Combination_AddsUpAndClamps()
        {
            // C=3 + 悟性 2 + 基因 1 + 感悟 1 + 无共鸣 = 7 → 13
            var b = RealmTalentLimit.Evaluate("C", 14f, 4, 20000f, false);
            Assert.Equal(7, b.TotalScore);
            Assert.Equal(13, b.Cap);
            // B=4 + 无天赋 = 4 → 10 阶
            Assert.Equal(10, RealmTalentLimit.EvaluateCap("B", 0f, 0, 0f, false));
            Assert.True(RealmTalentLimit.AllowsTier("B", 0f, 0, 0f, false, 10));
            Assert.False(RealmTalentLimit.AllowsTier("B", 0f, 0, 0f, false, 11));
        }

        [Fact]
        public void ResolveQualityGrade_UsesEntryOwnQuality_AndStoredOnlyForLord()
        {
            // 普通超能：品质恒取条目自带，忽略持久化值。
            var top = Make("normal_top", 6, "A", "chain_n");
            Assert.Equal("A", RealmTalentLimit.ResolveQualityGrade(top, "主宰"));
            Assert.Equal("A", RealmTalentLimit.ResolveQualityGrade(top, null));
            // 同源组里另一条自带 E 的条目不受邻居（A）影响，也不再由链顶派生。
            var low = Make("normal_low", 1, "E", "chain_n");
            Assert.Equal("E", RealmTalentLimit.ResolveQualityGrade(low, "主宰"));
            // 主超能：持久化品质覆盖条目静态品质，缺省回落条目自带「主宰」。
            var lord = Make("fire_lord_01", 9, "主宰", "fire_lord_01");
            Assert.Equal("S", RealmTalentLimit.ResolveQualityGrade(lord, "S"));
            Assert.Equal("主宰", RealmTalentLimit.ResolveQualityGrade(lord, null));
            // 空条目按占位
            Assert.Equal("—", RealmTalentLimit.ResolveQualityGrade(null, null));
        }

        private static AbilityCodexEntry Make(string id, int tier, string quality, string chain)
        {
            return new AbilityCodexEntry(id, id, id, AbilitySeries.Element, tier,
                AbilityCostKind.None, 0f, AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "a", "b", 0xFF0000, 1f, 1f, 1f, "", 0f, false,
                "", "", "", "", "", null, quality, chain);
        }
    }

    public class RealmUnitFeedbackTests
    {
        [Fact]
        public void RecordAndResolve_PrioritizesCurrentTierAndCap()
        {
            const long id = 99001L;
            RealmUnitFeedback.ResetForTests();
            Assert.Equal(BreakthroughResult.Invalid, RealmUnitFeedback.ResolvePanelBlock(id, 6, 8));

            RealmUnitFeedback.RecordOutcome(id, BreakthroughResult.Fail_Qi);
            Assert.Equal(BreakthroughResult.Fail_Qi, RealmUnitFeedback.ResolvePanelBlock(id, 6, 8));

            // 已达天赋上限：无论此前记录什么都显示天赋上限
            Assert.Equal(BreakthroughResult.Fail_TalentCap, RealmUnitFeedback.ResolvePanelBlock(id, 8, 8));
            // 满 13 阶
            Assert.Equal(BreakthroughResult.AlreadyMax, RealmUnitFeedback.ResolvePanelBlock(id, 13, 13));

            RealmUnitFeedback.RecordOutcome(id, BreakthroughResult.Success);
            Assert.Equal(BreakthroughResult.Invalid, RealmUnitFeedback.ResolvePanelBlock(id, 6, 8));
        }

        [Fact]
        public void StaleTalentCapRecord_IsIgnoredWhenBelowCap()
        {
            const long id = 99002L;
            RealmUnitFeedback.ResetForTests();
            RealmUnitFeedback.RecordOutcome(id, BreakthroughResult.Fail_TalentCap);
            Assert.Equal(BreakthroughResult.Invalid, RealmUnitFeedback.ResolvePanelBlock(id, 6, 9));
        }

        [Fact]
        public void FailKey_UniqueAndMapped()
        {
            var seen = new HashSet<string>();
            foreach (BreakthroughResult r in Enum.GetValues(typeof(BreakthroughResult)))
            {
                string key = RealmUnitFeedback.BreakthroughFailKey(r);
                if (r == BreakthroughResult.Success) Assert.Equal("breakthrough_success", key);
                else Assert.StartsWith("breakthrough_fail_", key);
                Assert.True(seen.Add(key), "重复 key: " + key);
            }
            Assert.Equal("breakthrough_fail_talent_cap", RealmUnitFeedback.BreakthroughFailKey(BreakthroughResult.Fail_TalentCap));
            Assert.Equal("breakthrough_fail_faith", RealmUnitFeedback.BreakthroughFailKey(BreakthroughResult.Fail_Faith));
            Assert.Equal("breakthrough_fail_godhood", RealmUnitFeedback.BreakthroughFailKey(BreakthroughResult.Fail_Godhood));
            Assert.Equal("breakthrough_fail_slot", RealmUnitFeedback.BreakthroughFailKey(BreakthroughResult.Fail_TierSlot));
        }
    }

    public class RealmTalentHintBuilderTests
    {
        private static string Loc(string key)
        {
            var map = new Dictionary<string, string>
            {
                { "unit_realm_hint_title", "TITLE" },
                { "unit_realm_hint_section_current", "SEC_CURRENT" },
                { "unit_realm_hint_section_talent", "SEC_TALENT" },
                { "unit_realm_hint_section_limit", "SEC_LIMIT" },
                { "unit_realm_hint_label_realm", "L_REALM" },
                { "unit_realm_hint_value_realm", "{0}|{1}" },
                { "unit_realm_hint_label_cap", "L_CAP" },
                { "unit_realm_hint_value_cap", "cap={0};q={1};{2};{3};{4};{5};{6}" },
                { "unit_realm_hint_label_quality", "L_Q" },
                { "unit_realm_hint_value_quality", "{0}+{1}" },
                { "unit_realm_hint_label_intelligence", "L_I" },
                { "unit_realm_hint_value_intelligence", "{0:F0}+{1}" },
                { "unit_realm_hint_label_genes", "L_G" },
                { "unit_realm_hint_value_genes", "{0}+{1}" },
                { "unit_realm_hint_label_enlightenment", "L_E" },
                { "unit_realm_hint_value_enlightenment", "{0:F0}+{1}" },
                { "unit_realm_hint_label_traits", "L_T" },
                { "unit_realm_hint_value_traits", "{0}+{1}" },
                { "unit_realm_hint_trait_gene_resonance", "RESO" },
                { "unit_realm_hint_trait_none", "NONE" },
                { "unit_realm_hint_label_total", "L_TOTAL" },
                { "unit_realm_hint_value_total", "total={0};cap={1}" },
                { "unit_realm_hint_label_limit", "L_LIMIT" },
                { "unit_realm_hint_max", "MAXED" },
                { "unit_realm_hint_next_blocked", "next {0}: {1}" },
                { "unit_realm_hint_next_ready", "ready {0}" },
                { "unit_realm_hint_label_notice", "L_NOTICE" },
                { "unit_realm_hint_label_marks", "L_MARKS" },
                { "unit_realm_hint_mark_awakened_heart", "AWAKENED" },
                { "unit_realm_hint_mark_gene_resonance", "RESO_MARK" },
                { "unit_realm_hint_mark_separator", " · " },
                { "unit_realm_hint_mark_none", "NONE_MARK" },
                { "judge_challenge_failed_title", "CHALLENGE_FAILED" },
                { "breakthrough_fail_talent_cap", "TALENT_CAP_REASON" },
                { "breakthrough_fail_qi", "QI_REASON" },
            };
            string v;
            return map.TryGetValue(key, out v) ? v : key;
        }

        private static RealmHintInput Input(int tier, string q, float intel, int genes, float exp, bool reso, bool awake, bool weak, BreakthroughResult block)
        {
            return new RealmHintInput
            {
                CurrentTier = tier, TierName = "N" + tier, QualityGrade = q, Intelligence = intel,
                SourceGeneCount = genes, EnlightenmentExp = exp, GeneResonance = reso,
                AwakenedHeart = awake, ChallengeFailedWeak = weak, BlockReason = block
            };
        }

        [Fact]
        public void Build_ProducesThreeSections_WithAlignedLabelValueRows()
        {
            var m = RealmTalentHintBuilder.Build(Input(6, "F", 20f, 15, 300000f, true, true, false, BreakthroughResult.Invalid), Loc);
            Assert.Equal("TITLE", m.Title);
            Assert.Equal(3, m.Sections.Count);
            Assert.Equal("SEC_CURRENT", m.Sections[0].Header);
            Assert.Equal("SEC_TALENT", m.Sections[1].Header);
            Assert.Equal("SEC_LIMIT", m.Sections[2].Header);
            Assert.Equal(6, m.Sections[1].Rows.Count); // 品质/悟性/基因/感悟/特质/综合分
            foreach (var sec in m.Sections)
                foreach (var row in sec.Rows)
                {
                    Assert.False(string.IsNullOrEmpty(row.Label));
                    Assert.False(string.IsNullOrEmpty(row.Value));
                }
            Assert.Equal(13, m.Cap);
            Assert.Contains("cap=13;q=F;0;3;4;3;2", m.Sections[0].Rows[1].Value);
        }

        [Fact]
        public void Build_AtCap_ShowsTalentCapReasonOnlyInPanelModel()
        {
            var m = RealmTalentHintBuilder.Build(Input(9, "E", 8f, 4, 0f, false, false, false, BreakthroughResult.Invalid), Loc);
            Assert.True(m.AtCap);
            Assert.False(m.MaxTier);
            RealmHintRow limitRow = m.Sections[2].Rows[0];
            Assert.True(limitRow.Warning);
            Assert.Contains("next 10: TALENT_CAP_REASON", limitRow.Value);
        }

        [Fact]
        public void Build_BelowCap_ShowsRecordedPersonalReason_AndReadyWhenNone()
        {
            var blocked = RealmTalentHintBuilder.Build(Input(6, "S", 0f, 0, 0f, false, false, false, BreakthroughResult.Fail_Qi), Loc);
            Assert.Contains("next 7: QI_REASON", blocked.Sections[2].Rows[0].Value);

            var ready = RealmTalentHintBuilder.Build(Input(6, "S", 0f, 0, 0f, false, false, false, BreakthroughResult.Invalid), Loc);
            Assert.Equal("ready 7", ready.Sections[2].Rows[0].Value);
        }

        [Fact]
        public void Build_MaxTier_WeakNotice_AndAwakeningMarks()
        {
            var m = RealmTalentHintBuilder.Build(Input(13, "主宰", 0f, 0, 0f, true, true, true, BreakthroughResult.AlreadyMax), Loc);
            Assert.True(m.MaxTier);
            Assert.Equal("MAXED", m.Sections[2].Rows[0].Value);
            Assert.Equal("CHALLENGE_FAILED", m.Sections[2].Rows[1].Value);
            Assert.True(m.Sections[2].Rows[1].Warning);
            Assert.Equal("AWAKENED · RESO_MARK", m.Sections[2].Rows[2].Value);
            Assert.Contains("SEC_LIMIT", m.FullText);
            Assert.Contains("L_Q", m.FullText);
        }

        [Fact]
        public void Build_NullInput_ReturnsNull()
        {
            Assert.Null(RealmTalentHintBuilder.Build(null, Loc));
        }
    }

    public class UnitHintLayoutTests
    {
        [Fact]
        public void Place_Normal_OffsetsRightDown()
        {
            float x, y;
            UnitHintLayout.Place(100f, 100f, 300f, 200f, 1920f, 1080f, out x, out y);
            Assert.Equal(118f, x);
            Assert.Equal(118f, y);
        }

        [Fact]
        public void Place_RightEdge_FipsLeft()
        {
            float x, y;
            UnitHintLayout.Place(1800f, 100f, 300f, 200f, 1920f, 1080f, out x, out y);
            Assert.Equal(1800f - 18f - 300f, x);
            Assert.True(x >= 8f && x + 300f <= 1920f - 8f);
        }

        [Fact]
        public void Place_BottomEdge_FlipsUp_AndClampsTinyScreen()
        {
            float x, y;
            UnitHintLayout.Place(100f, 1050f, 300f, 200f, 1920f, 1080f, out x, out y);
            Assert.Equal(1050f - 18f - 200f, y);
            Assert.True(y >= 8f && y + 200f <= 1080f - 8f);

            UnitHintLayout.Place(500f, 500f, 400f, 400f, 320f, 240f, out x, out y);
            Assert.Equal(8f, x);
            Assert.Equal(8f, y);
        }

        [Fact]
        public void ClampWidth_RespectsMinMaxAndScreen()
        {
            Assert.Equal(320f, UnitHintLayout.ClampWidth(100f, 320f, 480f, 1920f));
            Assert.Equal(480f, UnitHintLayout.ClampWidth(900f, 320f, 480f, 1920f));
            Assert.Equal(424f, UnitHintLayout.ClampWidth(900f, 320f, 480f, 440f));
            Assert.Equal(304f, UnitHintLayout.ClampWidth(900f, 250f, 480f, 320f));
        }
    }

    public class RealmTalentSourceGuardTests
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

        private static string Read(string rel) { return File.ReadAllText(Path.Combine(Root(), rel), Encoding.UTF8); }

        [Fact]
        public void ExileChallenger_DoesNotUseGlobalNotifyMajor()
        {
            string text = Read("Code/Realm/RealmJudge.Era.cs");
            int start = text.IndexOf("private static void ExileChallenger", StringComparison.Ordinal);
            Assert.True(start >= 0);
            int end = text.IndexOf("private static void SetDominator", start, StringComparison.Ordinal);
            Assert.True(end > start);
            string body = text.Substring(start, end - start);
            Assert.DoesNotContain("DSNotificationManager.NotifyMajor", body);
            Assert.DoesNotContain("NotifyInfo", body);
            Assert.Contains("ds_era_weakened", body);
        }

        [Fact]
        public void UnitPanel_DoesNotAddTalentCapRow_BindsRealmHintOverlayInstead()
        {
            string text = Read("Code/UI/UnitWindowIntegration.cs");
            Assert.DoesNotContain("unit_talent_cap", text);
            Assert.Contains("UnitRealmHintOverlay.EnsureAttached", text);
            Assert.Contains("UnitRealmHintTrigger", text);
            Assert.Contains("BuildRealmHint", Read("Code/UI/UnitRealmHintOverlay.cs"));
        }

        [Fact]
        public void InitDomainSustain_UsesIdentityEntryGrade_NotStoredOnly()
        {
            string text = Read("Code/Realm/AbilityCodex/Runtime/AbilitySystemManager.cs");
            int start = text.IndexOf("private static void InitDomainSustain", StringComparison.Ordinal);
            Assert.True(start >= 0);
            int end = text.IndexOf("private static int ResolveQualityGradeIndex", start, StringComparison.Ordinal);
            Assert.True(end > start);
            string body = text.Substring(start, end - start);
            Assert.Contains("ResolveQualityGradeIndex(caster)", body);
            Assert.DoesNotContain("GradeIndexOf(AbilityCodexIdentity.GetQuality(caster))", body);
            int helper = text.IndexOf("private static int ResolveQualityGradeIndex", StringComparison.Ordinal);
            string helperBody = text.Substring(helper, Math.Min(1200, text.Length - helper));
            Assert.Contains("AbilityCodexIdentity.Get(caster)", helperBody);
            Assert.Contains("AbilityCodexIdentity.GetQuality(caster)", helperBody);
            Assert.Contains("RealmTalentLimit.ResolveQualityGrade(entry, stored)", helperBody);
            Assert.Contains("AbilityQuality.GradeIndexOf", helperBody);
            // 品质不再沿同 ChainId 链顶派生。
            Assert.DoesNotContain("AbilityCodexDb.ByChain", helperBody);
        }

        [Fact]
        public void BothBreakthroughPaths_GuardTalentCap()
        {
            string main = Read("Code/Realm/RealmJudge.Breakthrough.cs");
            Assert.Contains("nextTier > talent.Cap", main);
            Assert.Contains("BreakthroughResult.Fail_TalentCap", main);
            string flow = Read("Code/Realm/RealmJudge.BreakthroughFlow.cs");
            Assert.Contains("nextTier > talent.Cap", flow);
            string annual = Read("Code/Core/AnnualTickManager.Breakthrough.cs");
            int idx = annual.IndexOf("GetRealmTalentCap(actor)", StringComparison.Ordinal);
            Assert.True(idx >= 0);
            Assert.Contains("break;", annual.Substring(idx, Math.Min(220, annual.Length - idx)));
        }

        [Fact]
        public void CoreLocales_HaveAllNewKeys_NonEmpty_AndFormatArgsMatch()
        {
            var keys = new List<string>
            {
                "breakthrough_fail_talent_cap", "breakthrough_fail_faith", "breakthrough_fail_godhood", "breakthrough_fail_slot",
                "breakthrough_fail_qi", "breakthrough_fail_mastery", "breakthrough_fail_turbulence", "breakthrough_fail_enlightenment",
                "breakthrough_fail_gene_graph", "breakthrough_fail_lifetime_banned", "breakthrough_fail_tier_cap", "breakthrough_fail_ascension",
                "breakthrough_fail_risk", "breakthrough_fail_gene_collapse", "breakthrough_fail_already_max", "breakthrough_fail_invalid",
                "unit_realm_hint_title", "unit_realm_hint_section_current", "unit_realm_hint_label_realm", "unit_realm_hint_value_realm",
                "unit_realm_hint_label_cap", "unit_realm_hint_value_cap", "unit_realm_hint_section_talent", "unit_realm_hint_label_quality",
                "unit_realm_hint_value_quality", "unit_realm_hint_label_intelligence", "unit_realm_hint_value_intelligence", "unit_realm_hint_label_genes",
                "unit_realm_hint_value_genes", "unit_realm_hint_label_enlightenment", "unit_realm_hint_value_enlightenment", "unit_realm_hint_label_traits",
                "unit_realm_hint_value_traits", "unit_realm_hint_trait_gene_resonance", "unit_realm_hint_trait_none", "unit_realm_hint_label_total",
                "unit_realm_hint_value_total", "unit_realm_hint_section_limit", "unit_realm_hint_label_limit", "unit_realm_hint_max",
                "unit_realm_hint_next_blocked", "unit_realm_hint_next_ready", "unit_realm_hint_label_notice", "unit_realm_hint_label_marks",
                "unit_realm_hint_mark_awakened_heart", "unit_realm_hint_mark_gene_resonance", "unit_realm_hint_mark_separator", "unit_realm_hint_mark_none",
            };
            foreach (string lang in new[] { "cz", "ch", "en" })
            {
                string json = Read("Locales/" + lang + ".json");
                foreach (string k in keys)
                {
                    Assert.Contains("\"" + k + "\"", json);
                }
            }
            // 格式字符串占位符检查：value_cap 必须有 {0}..{6}
            foreach (string lang in new[] { "cz", "ch", "en" })
            {
                string json = Read("Locales/" + lang + ".json");
                int at = json.IndexOf("\"unit_realm_hint_value_cap\"", StringComparison.Ordinal);
                Assert.True(at >= 0);
                string slice = json.Substring(at, Math.Min(260, json.Length - at));
                for (int i = 0; i <= 6; i++) Assert.Contains("{" + i + "}", slice);
            }
        }
    }
}
#endif
