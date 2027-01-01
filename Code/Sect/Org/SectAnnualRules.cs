using System;

namespace Code.Sect
{
    internal static class SectAnnualRules
    {
        internal const int WorldYearSeconds = 60;
        private const int LegacyYearSeconds = 365;
        private const int AutoFoundLimit = 10;

        internal static int AutoFoundSlots(int count) => Math.Max(0, AutoFoundLimit - count);

        internal static bool IsNewYear(int currentYear, int settledYear) => currentYear > settledYear;

        internal static void RecordCooperation(SectRelationEntry relation, int year)
        {
            // 双方可以各自发起外交，但合作年数按自然年计。
            if (relation.LastCooperationYear == year) return;
            relation.CooperationYears++;
            relation.LastCooperationYear = year;
        }

        // 旧日期只存了整除后的值，取该时间区间的起点。原版日历从第 1 年起算。
        internal static int LegacyYear(int year)
        {
            if (year < 0) throw new ArgumentOutOfRangeException(nameof(year));
            return checked((int)((long)year * LegacyYearSeconds / WorldYearSeconds + 1));
        }

        internal static bool ArchiveExpired(int currentYear, int deathYear, int windowYears)
            => deathYear > 0 && currentYear - deathYear > windowYears;
    }
}
