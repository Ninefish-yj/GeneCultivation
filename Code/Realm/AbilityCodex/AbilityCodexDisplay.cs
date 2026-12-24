using System.Text;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 超能图鉴在非中文界面的展示兜底：条目的长文本字段（评语/机制/画面/克制/注）目前只有中文源，
    /// 非中文界面不直接显示中文，改为展示由枚举与数值拼出的英文摘要，保证界面无中文残留。
    /// </summary>
    public static class AbilityCodexDisplay
    {
        public static string EnglishSummary(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return string.Empty;
            var sb = new StringBuilder(96);
            sb.Append("Effect: ").Append(pEntry.EffectKind);
            sb.Append(" · Pattern: ").Append(pEntry.Pattern);
            sb.Append(" · Cost: ").Append(CostEn(pEntry));
            sb.Append(" · Power ").Append(pEntry.Power.ToString("0.##"));
            sb.Append(" · Radius ").Append(pEntry.Radius.ToString("0.##"));
            sb.Append(" · Duration ").Append(pEntry.Duration.ToString("0.##")).Append("s");
            return sb.ToString();
        }

        private static string CostEn(AbilityCodexEntry pEntry)
        {
            switch (pEntry.CostKind)
            {
                case AbilityCostKind.None: return "None";
                case AbilityCostKind.Health:
                case AbilityCostKind.Blood: return "HP " + UnityEngine.Mathf.RoundToInt(pEntry.CostValue * 100f) + "%";
                case AbilityCostKind.BodyHeat: return "Body heat " + UnityEngine.Mathf.RoundToInt(pEntry.CostValue * 100f) + "%";
                case AbilityCostKind.Lifespan: return "Lifespan " + pEntry.CostValue.ToString("0.##");
                case AbilityCostKind.Environment: return "Environment";
                case AbilityCostKind.Soul: return "Soul";
                default: return pEntry.CostKind.ToString();
            }
        }
    }
}
