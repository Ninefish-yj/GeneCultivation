using System;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 束缚状态按系别分化的 id 映射：通用 ds_rooted 在施加时按来源系别派生为
    /// ds_rooted_&lt;系别小写&gt;；中间状态链路、抗性判定、附着图元解析只认最终 id，
    /// 不在下游重复解析系别。
    /// </summary>
    internal static class RootedStatusResolver
    {
        public const string RootedPrefix = "ds_rooted";

        /// <summary>系别枚举名小写后缀（element / beast / body …）。</summary>
        public static string Suffix(AbilitySeries series)
        {
            return series.ToString().ToLowerInvariant();
        }

        /// <summary>是否为束缚状态（通用 ds_rooted 或任一系别派生 id）。</summary>
        public static bool IsRooted(string statusId)
        {
            return !string.IsNullOrEmpty(statusId) &&
                   statusId.StartsWith(RootedPrefix, StringComparison.Ordinal);
        }

        /// <summary>
        /// 仅当 statusId 是通用 ds_rooted 时按系别派生；其余状态原样返回。
        /// </summary>
        public static string Derive(AbilitySeries series, string statusId)
        {
            if (statusId != RootedPrefix) return statusId;
            return RootedPrefix + "_" + Suffix(series);
        }

        public static string Derive(AbilityCodexEntry entry, string statusId)
        {
            if (entry == null) return statusId;
            return Derive(entry.Series, statusId);
        }

        /// <summary>从派生 id 反解系别；通用 ds_rooted 无后缀，返回 false。</summary>
        public static bool TryParseSeries(string statusId, out AbilitySeries series)
        {
            series = AbilitySeries.Element;
            if (!IsRooted(statusId)) return false;

            int idx = statusId.IndexOf('_', RootedPrefix.Length);
            string suffix = idx > 0 ? statusId.Substring(idx + 1) : null;
            if (string.IsNullOrEmpty(suffix)) return false;

            foreach (AbilitySeries s in Enum.GetValues(typeof(AbilitySeries)))
            {
                if (Suffix(s) == suffix)
                {
                    series = s;
                    return true;
                }
            }
            return false;
        }
    }
}
