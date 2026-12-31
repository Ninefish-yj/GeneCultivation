using System;
using System.Collections.Generic;

namespace Code.Realm.Genome
{
    public static class GenomeDef
    {
        public const string VanillaMedium = "chromosome_medium";
        public const string VanillaSmall = "chromosome_small";

        /// <summary>把存档/旧代号统一成原版染色体型别 id；不认识的返回 null。</summary>
        public static string NormalizeVanillaType(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return null;
            switch (raw)
            {
                case "m":
                case VanillaMedium: return VanillaMedium;
                case "s":
                case VanillaSmall: return VanillaSmall;
                case "b":
                case "chromosome_big": return "chromosome_big";
            }
            return raw.StartsWith("chromosome_", StringComparison.Ordinal) ? raw : null;
        }

        public const int MaxLociPerChromosome = 64;

        public const int LociColumns = 6;

        public const string MetaSeparator = ";";
    }
}
