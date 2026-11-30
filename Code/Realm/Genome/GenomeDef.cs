
using System;
using System.Collections.Generic;

namespace Code.Realm.Genome
{
    public static class GenomeDef
    {
        public static readonly Dictionary<string, string> VanillaChromosomeType = new Dictionary<string, string>
        {
            { "b", "chromosome_big" },
            { "m", "chromosome_medium" },
            { "s", "chromosome_small" },
        };

        public static string CodeOfVanillaType(string vanillaType)
        {
            foreach (var kv in VanillaChromosomeType)
                if (kv.Value == vanillaType) return kv.Key;
            return "m";
        }

        public const int MaxLociPerChromosome = 64;

        public const int MaxChromosomeCount = 8;

        public const int LociColumns = 6;

        public const int MinExpressionLevel = 0;
        public const int MaxExpressionLevel = 5;

        public const int DefaultMountExpressionLevel = 1;

        public const string MetaSeparator = ";";
    }
}
