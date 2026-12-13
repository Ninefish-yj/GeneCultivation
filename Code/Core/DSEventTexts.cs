
using System.Collections.Generic;
using Code.UI;

namespace Code.Core
{
    public static class DSEventTexts
    {
        /// <summary>语言状态转发到 UILocalization，全局只保留一个数据源。</summary>
        public static string CurrentLanguage
        {
            get => UILocalization.CurrentLanguage;
            set => UILocalization.CurrentLanguage = value;
        }


        public static string GetBreakthroughTitle(int tier)
        {
            return UILocalization.Get($"Divine_{tier}_breakthrough");
        }

        public static string GetBreakthroughDesc(int tier)
        {
            return UILocalization.Get($"Divine_{tier}_desc");
        }


        public static string GetPioneerFullTitle(string actorName, int tier)
        {
            return string.Format(UILocalization.Get("pioneer_full_title"), actorName, GetBreakthroughTitle(tier));
        }

        public static string GetPioneerHistoryTitle(string actorName, int tier)
        {
            return string.Format(UILocalization.Get("pioneer_history_title"), actorName, GetBreakthroughTitle(tier));
        }

        public static string GetPioneerHistoryDesc(string actorName, int tier, string tierName)
        {
            string breakthroughDesc = GetBreakthroughDesc(tier);
            return string.Format(UILocalization.Get("pioneer_history_desc"), tierName, breakthroughDesc);
        }


        public static string GetSkipPioneerFullTitle(string actorName, int tier, int fromTier)
        {
            return string.Format(UILocalization.Get("skip_pioneer_full_title"),
                actorName, TierLabel(fromTier), TierLabel(tier), GetBreakthroughTitle(tier));
        }

        public static string GetSkipPioneerHistoryDesc(string actorName, int tier, string tierName, int fromTier)
        {
            return string.Format(UILocalization.Get("skip_pioneer_history_desc"),
                actorName, TierLabel(fromTier), TierLabel(tier), GetBreakthroughTitle(tier));
        }

        private static string TierLabel(int pTier)
        {
            return pTier <= 0
                ? UILocalization.Get("mortal")
                : string.Format(UILocalization.Get("realm_tier_fmt"), pTier);
        }



        public static string GetTrueGodBirthTitle()
        {
            return GetBreakthroughTitle(12);
        }

        public static string GetTrueGodBirthDesc(string godName, int elementGroup)
        {
            string[] groupNames = { "matter", "life", "energy", "force", "time", "spirit", "info", "concept" };
            string groupName = elementGroup >= 0 && elementGroup < groupNames.Length ? groupNames[elementGroup] : "concept";

            int index = UnityEngine.Random.Range(1, 4);
            string key = $"god_birth_{groupName}_{index}";
            string desc = UILocalization.Get(key);

            if (desc == key)
            {
                desc = UILocalization.Get("god_birth_concept_1");
            }

            return UILocalization.IsEnglishUI
                ? $"{godName}: {desc}"
                : $"{godName}：{desc}";
        }




    }
}
