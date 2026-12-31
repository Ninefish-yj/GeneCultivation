using System.Collections.Generic;

namespace Code.Realm
{
    /// <summary>
    /// 风险失败的实际后果类型（按实际触发的后果归类，不取预设分支）。
    /// </summary>
    public enum RiskFailKind
    {
        /// <summary>反噬：境界未跌、未殒命，道基 / 能量 / 掌控受损。</summary>
        Backlash,
        /// <summary>跌落：境界下滑一阶。</summary>
        Demotion,
        /// <summary>天谴：突破失败殒命。</summary>
        DivinePunishment
    }

    /// <summary>
    /// 风险失败归类与文案键映射纯规则（无 UnityEngine / Actor 依赖，可单测）。
    /// </summary>
    public static class RiskFailureClassifier
    {
        /// <summary>后果归类优先级：殒命 > 跌落 > 反噬。</summary>
        public static RiskFailKind Classify(bool dropped, bool died)
        {
            if (died) return RiskFailKind.DivinePunishment;
            if (dropped) return RiskFailKind.Demotion;
            return RiskFailKind.Backlash;
        }

        public static string TitleKey(RiskFailKind kind)
        {
            switch (kind)
            {
                case RiskFailKind.Demotion: return "risk_fail_title_demotion";
                case RiskFailKind.DivinePunishment: return "risk_fail_title_divine";
                default: return "risk_fail_title_backlash";
            }
        }

        public static string DescKey(RiskFailKind kind)
        {
            switch (kind)
            {
                case RiskFailKind.Demotion: return "risk_fail_desc_demotion";
                case RiskFailKind.DivinePunishment: return "risk_fail_desc_divine";
                default: return "risk_fail_desc_backlash";
            }
        }
    }

    /// <summary>
    /// 风险失败一次性事件去重（纯规则，无 Unity / Actor 依赖）。
    /// 去重键 = 单位 id + 年份 + 后果类型：同一年内同一单位同一后果只记一次，次年新失败重新放行。
    /// </summary>
    public sealed class RiskFailureDedupe
    {
        private readonly HashSet<string> _logged = new HashSet<string>();

        /// <summary>尝试登记；返回 true 表示首次记录（放行），false 表示同年同后果已记过（去重丢弃）。</summary>
        public bool TryRecord(long actorId, int year, RiskFailKind kind)
        {
            string key = actorId + "|" + year + "|" + kind;
            return _logged.Add(key);
        }

        /// <summary>新世界 / 测试复位。</summary>
        public void Reset() { _logged.Clear(); }
    }
}
