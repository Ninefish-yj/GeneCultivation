using System;
using System.Collections.Generic;
using System.Text;

namespace Code.Realm
{
    /// <summary>境界悬浮提示的输入快照（纯数据，无 Actor 依赖）。</summary>
    public sealed class RealmHintInput
    {
        public int CurrentTier;
        public string TierName;
        public string QualityGrade;
        public float Intelligence;
        public int SourceGeneCount;
        public float EnlightenmentExp;
        public bool GeneResonance;
        public bool AwakenedHeart;
        public bool ChallengeFailedWeak;   // 持有 ds_era_weakened：挑战主宰失败·虚弱期
        public BreakthroughResult BlockReason = BreakthroughResult.Invalid;
    }

    public sealed class RealmHintRow
    {
        public string Label;
        public string Value;
        public bool Warning;
    }

    public sealed class RealmHintSection
    {
        public string Header;
        public readonly List<RealmHintRow> Rows = new List<RealmHintRow>();
    }

    /// <summary>境界悬浮提示渲染模型（段落 + 标签/数值行，UI 只负责按样式绘制）。</summary>
    public sealed class RealmHintModel
    {
        public TalentCapBreakdown Talent;
        public int CurrentTier;
        public int Cap;
        public bool AtCap;
        public bool MaxTier;
        public string Title;
        public readonly List<RealmHintSection> Sections = new List<RealmHintSection>();

        /// <summary>纯文本展开（测试 / 日志用）：标题 + 各段标题 + 「标签：数值」。</summary>
        public string FullText
        {
            get
            {
                var sb = new StringBuilder();
                sb.Append(Title);
                for (int i = 0; i < Sections.Count; i++)
                {
                    sb.Append('\n').Append(Sections[i].Header);
                    for (int r = 0; r < Sections[i].Rows.Count; r++)
                        sb.Append('\n').Append(Sections[i].Rows[r].Label).Append("：").Append(Sections[i].Rows[r].Value);
                }
                return sb.ToString();
            }
        }
    }

    /// <summary>
    /// 境界行悬浮提示的纯逻辑 builder（无 UnityEngine / Actor 依赖，可单测）：
    /// 当前境界与上限 → 综合天赋分项 → 当前限制 / 下一阶缺口 / 个人提示 / 觉醒标记。
    /// 本地化文本由 loc(key) 提供模板（9 语言 Locales/*.json）。
    /// </summary>
    public static class RealmTalentHintBuilder
    {
        public static RealmHintModel Build(RealmHintInput pInput, Func<string, string> pLoc)
        {
            if (pInput == null) return null;
            Func<string, string> loc = pLoc ?? (k => k);
            TalentCapBreakdown talent = RealmTalentLimit.Evaluate(pInput.QualityGrade, pInput.Intelligence,
                pInput.SourceGeneCount, pInput.EnlightenmentExp, pInput.GeneResonance);
            int cap = talent.Cap;
            int current = pInput.CurrentTier;
            bool maxTier = current >= RealmTalentLimit.MaxCap;
            bool atCap = current >= cap;

            var model = new RealmHintModel
            {
                Talent = talent,
                CurrentTier = current,
                Cap = cap,
                AtCap = atCap,
                MaxTier = maxTier,
                Title = loc("unit_realm_hint_title"),
            };

            // 段 1：当前境界与上限
            var secRealm = new RealmHintSection { Header = loc("unit_realm_hint_section_current") };
            secRealm.Rows.Add(Row(loc("unit_realm_hint_label_realm"),
                Fmt(loc, "unit_realm_hint_value_realm", current, pInput.TierName ?? ""), false));
            secRealm.Rows.Add(Row(loc("unit_realm_hint_label_cap"),
                Fmt(loc, "unit_realm_hint_value_cap", cap, talent.QualityGrade, talent.QualityTier,
                    talent.IntelligenceBonus, talent.GeneHeritageBonus, talent.EnlightenmentBonus, talent.TraitBonus), false));
            model.Sections.Add(secRealm);

            // 段 2：综合天赋分项
            var secTalent = new RealmHintSection { Header = loc("unit_realm_hint_section_talent") };
            secTalent.Rows.Add(Row(loc("unit_realm_hint_label_quality"),
                Fmt(loc, "unit_realm_hint_value_quality", talent.QualityGrade, talent.QualityTier), false));
            secTalent.Rows.Add(Row(loc("unit_realm_hint_label_intelligence"),
                Fmt(loc, "unit_realm_hint_value_intelligence", talent.Intelligence, talent.IntelligenceBonus), false));
            secTalent.Rows.Add(Row(loc("unit_realm_hint_label_genes"),
                Fmt(loc, "unit_realm_hint_value_genes", talent.SourceGeneCount, talent.GeneHeritageBonus), false));
            secTalent.Rows.Add(Row(loc("unit_realm_hint_label_enlightenment"),
                Fmt(loc, "unit_realm_hint_value_enlightenment", talent.EnlightenmentExp, talent.EnlightenmentBonus), false));
            string traitText = talent.GeneResonance ? loc("unit_realm_hint_trait_gene_resonance") : loc("unit_realm_hint_trait_none");
            secTalent.Rows.Add(Row(loc("unit_realm_hint_label_traits"),
                Fmt(loc, "unit_realm_hint_value_traits", traitText, talent.TraitBonus), false));
            secTalent.Rows.Add(Row(loc("unit_realm_hint_label_total"),
                Fmt(loc, "unit_realm_hint_value_total", talent.TotalScore, cap), false));
            model.Sections.Add(secTalent);

            // 段 3：当前限制 / 下一阶缺口 / 个人提示 / 觉醒标记
            var secLimit = new RealmHintSection { Header = loc("unit_realm_hint_section_limit") };
            if (maxTier)
            {
                secLimit.Rows.Add(Row(loc("unit_realm_hint_label_limit"), loc("unit_realm_hint_max"), false));
            }
            else if (atCap)
            {
                secLimit.Rows.Add(Row(loc("unit_realm_hint_label_limit"), Fmt(loc, "unit_realm_hint_next_blocked",
                    current + 1, loc(RealmUnitFeedback.BreakthroughFailKey(BreakthroughResult.Fail_TalentCap))), true));
            }
            else if (pInput.BlockReason != BreakthroughResult.Invalid && pInput.BlockReason != BreakthroughResult.Success
                && pInput.BlockReason != BreakthroughResult.AlreadyMax)
            {
                secLimit.Rows.Add(Row(loc("unit_realm_hint_label_limit"), Fmt(loc, "unit_realm_hint_next_blocked",
                    current + 1, loc(RealmUnitFeedback.BreakthroughFailKey(pInput.BlockReason))), true));
            }
            else
            {
                secLimit.Rows.Add(Row(loc("unit_realm_hint_label_limit"),
                    Fmt(loc, "unit_realm_hint_next_ready", current + 1), false));
            }
            if (pInput.ChallengeFailedWeak)
            {
                secLimit.Rows.Add(Row(loc("unit_realm_hint_label_notice"), loc("judge_challenge_failed_title"), true));
            }

            var marks = new List<string>(2);
            if (pInput.AwakenedHeart) marks.Add(loc("unit_realm_hint_mark_awakened_heart"));
            if (pInput.GeneResonance) marks.Add(loc("unit_realm_hint_mark_gene_resonance"));
            string markText = marks.Count == 0 ? loc("unit_realm_hint_mark_none") : string.Join(loc("unit_realm_hint_mark_separator"), marks.ToArray());
            secLimit.Rows.Add(Row(loc("unit_realm_hint_label_marks"), markText, false));
            model.Sections.Add(secLimit);

            return model;
        }

        private static RealmHintRow Row(string pLabel, string pValue, bool pWarning)
        {
            return new RealmHintRow { Label = pLabel, Value = pValue, Warning = pWarning };
        }

        private static string Fmt(Func<string, string> pLoc, string pKey, params object[] pArgs)
        {
            string raw = pLoc(pKey);
            if (string.IsNullOrEmpty(raw)) return "";
            return string.Format(raw, pArgs);
        }
    }
}
