using System.Collections.Generic;
using Code.Realm.AbilityCodex;

namespace Code.Realm
{
    /// <summary>综合天赋境界上限评估结果（纯数据，无 Actor / Unity 依赖）。</summary>
    public sealed class TalentCapBreakdown
    {
        public string QualityGrade;
        /// <summary>超能品质档：F=0, E=1, D=2, C=3, B=4, A=5, S=6, SS=7, SSS=8, 九律=9, 主宰=10。</summary>
        public int QualityTier;
        public float Intelligence;
        public int IntelligenceBonus;
        public int SourceGeneCount;
        public int GeneHeritageBonus;
        public float EnlightenmentExp;
        public int EnlightenmentBonus;
        public bool GeneResonance;
        public int TraitBonus;

        public int TotalScore
        {
            get { return QualityTier + IntelligenceBonus + GeneHeritageBonus + EnlightenmentBonus + TraitBonus; }
        }

        /// <summary>可突破最高境界：Clamp(6 + 综合分, 6, 13)，保底 6 阶（确保 136 超能都能开到领域）。</summary>
        public int Cap { get { return RealmTalentLimit.ComputeCap(TotalScore); } }

        public bool IsAtCap(int currentTier) { return currentTier >= Cap; }
        public bool AllowsTier(int nextTier) { return nextTier <= Cap; }
    }

    /// <summary>
    /// 品质 × 综合天赋 → 境界上限（纯逻辑集中一处，可单测）：
    ///   综合分 = 超能品质档 + 悟性 + 本源基因底蕴 + 感悟 + 天赋特质
    ///   · 超能品质档：F=0,E=1,D=2,C=3,B=4,A=5,S=6,SS=7,SSS=8,九律=9,主宰=10（AbilityQuality.GradeIndex-1；主超能用持久化品质，普通超能用链顶派生品质）
    ///   · 悟性（原版智力）：≥8 +1，≥14 +2，≥20 +3（封顶 +3）
    ///   · 本源基因底蕴（Group 0 基因数）：≥4 +1，≥7 +2，≥10 +3，≥15 +4（封顶 +4）
    ///   · 感悟（深度觉醒经验）：≥20000 +1，≥80000 +2，≥300000 +3（封顶 +3）
    ///   · 天赋特质：基因共鸣 +2（觉醒之心是所有觉醒者底子，不加分）
    ///   上限 = Clamp(6 + 综合分, 6, 13)。
    /// 保证：F 级无天赋卡 6；F + 满天赋（3+4+3+2=12）→ 13；SSS 及以上天然 13；任何品质保底 6。
    /// </summary>
    public static class RealmTalentLimit
    {
        public const int MinCap = 6;
        public const int MaxCap = 13;

        public const float IntelligenceStep1 = 8f;
        public const float IntelligenceStep2 = 14f;
        public const float IntelligenceStep3 = 20f;
        public const float EnlightenmentStep1 = 20000f;
        public const float EnlightenmentStep2 = 80000f;
        public const float EnlightenmentStep3 = 300000f;
        public const int GeneStep1 = 4;
        public const int GeneStep2 = 7;
        public const int GeneStep3 = 10;
        public const int GeneStep4 = 15;
        public const int GeneResonanceBonus = 2;

        /// <summary>品质档：GradeIndex-1（F=0..主宰=10）；未知/空品质按 F=0 处理。</summary>
        public static int QualityTierOf(string pGrade)
        {
            int idx = AbilityQuality.GradeIndexOf(pGrade);
            return idx <= 0 ? 0 : idx - 1;
        }

        /// <summary>
        /// 单位品质统一解析：身份条目 + 同链列表 + 持久化品质 → AbilityQuality.GradeOf(entry, chain, stored)。
        /// 主超能使用持久化品质；普通超能按链顶派生品质（与 UnitWindowIntegration / 面板显示同一口径）。
        /// </summary>
        public static string ResolveQualityGrade(AbilityCodexEntry pEntry, IReadOnlyList<AbilityCodexEntry> pChain, string pStoredGrade)
        {
            if (pEntry == null) return "—";
            return AbilityQuality.GradeOf(pEntry, pChain, pStoredGrade);
        }

        public static int IntelligenceBonus(float pIntelligence)
        {
            if (pIntelligence >= IntelligenceStep3) return 3;
            if (pIntelligence >= IntelligenceStep2) return 2;
            if (pIntelligence >= IntelligenceStep1) return 1;
            return 0;
        }

        public static int GeneHeritageBonus(int pSourceGeneCount)
        {
            if (pSourceGeneCount >= GeneStep4) return 4;
            if (pSourceGeneCount >= GeneStep3) return 3;
            if (pSourceGeneCount >= GeneStep2) return 2;
            if (pSourceGeneCount >= GeneStep1) return 1;
            return 0;
        }

        public static int EnlightenmentBonus(float pEnlightenmentExp)
        {
            if (pEnlightenmentExp >= EnlightenmentStep3) return 3;
            if (pEnlightenmentExp >= EnlightenmentStep2) return 2;
            if (pEnlightenmentExp >= EnlightenmentStep1) return 1;
            return 0;
        }

        public static int TraitBonus(bool pGeneResonance)
        {
            return pGeneResonance ? GeneResonanceBonus : 0;
        }

        public static int ComputeCap(int pTotalScore)
        {
            int cap = MinCap + pTotalScore;
            if (cap < MinCap) return MinCap;
            if (cap > MaxCap) return MaxCap;
            return cap;
        }

        public static TalentCapBreakdown Evaluate(string pQualityGrade, float pIntelligence, int pSourceGeneCount,
            float pEnlightenmentExp, bool pGeneResonance)
        {
            var b = new TalentCapBreakdown();
            b.QualityGrade = string.IsNullOrEmpty(pQualityGrade) ? "—" : pQualityGrade;
            b.QualityTier = QualityTierOf(pQualityGrade);
            b.Intelligence = pIntelligence;
            b.IntelligenceBonus = IntelligenceBonus(pIntelligence);
            b.SourceGeneCount = pSourceGeneCount;
            b.GeneHeritageBonus = GeneHeritageBonus(pSourceGeneCount);
            b.EnlightenmentExp = pEnlightenmentExp;
            b.EnlightenmentBonus = EnlightenmentBonus(pEnlightenmentExp);
            b.GeneResonance = pGeneResonance;
            b.TraitBonus = TraitBonus(pGeneResonance);
            return b;
        }

        public static int EvaluateCap(string pQualityGrade, float pIntelligence, int pSourceGeneCount,
            float pEnlightenmentExp, bool pGeneResonance)
        {
            return Evaluate(pQualityGrade, pIntelligence, pSourceGeneCount, pEnlightenmentExp, pGeneResonance).Cap;
        }

        public static bool AllowsTier(string pQualityGrade, float pIntelligence, int pSourceGeneCount,
            float pEnlightenmentExp, bool pGeneResonance, int pNextTier)
        {
            return pNextTier <= EvaluateCap(pQualityGrade, pIntelligence, pSourceGeneCount, pEnlightenmentExp, pGeneResonance);
        }
    }
}
