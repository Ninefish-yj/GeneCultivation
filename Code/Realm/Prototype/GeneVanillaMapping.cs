
using System.Collections.Generic;
using UnityEngine;
using Code.Core;

namespace Code.Realm.Prototype
{
    public static class GeneVanillaMapping
    {
        private static readonly Dictionary<string, List<PrototypeTag>> _vanillaToTags = new Dictionary<string, List<PrototypeTag>>
        {
            { "damage",  new List<PrototypeTag> { PrototypeTag.Burn, PrototypeTag.Crit, PrototypeTag.Chain } },
            { "armor",   new List<PrototypeTag> { PrototypeTag.Shield, PrototypeTag.Heal } },
            { "health",  new List<PrototypeTag> { PrototypeTag.Shield, PrototypeTag.Heal } },
            { "stamina", new List<PrototypeTag> { PrototypeTag.Shield, PrototypeTag.Heal } },
            { "speed",   new List<PrototypeTag> { PrototypeTag.Dodge, PrototypeTag.Slow } },
            { "attack_speed", new List<PrototypeTag> { PrototypeTag.Dodge, PrototypeTag.Chain } },
            { "intelligence", new List<PrototypeTag> { PrototypeTag.Heal, PrototypeTag.Stun } },
            { "warfare", new List<PrototypeTag> { PrototypeTag.Chain, PrototypeTag.Crit } },
            { "diplomacy", new List<PrototypeTag> { PrototypeTag.Heal, PrototypeTag.Shield } },
            { "stewardship", new List<PrototypeTag> { PrototypeTag.Heal, PrototypeTag.Shield } }
        };

        public static List<string> CollectVanillaGenes(Actor actor)
        {
            var result = new List<string>();
            if (actor == null) return result;
            try
            {
                var nucleus = actor.subspecies?.nucleus;
                if (nucleus == null || nucleus.chromosomes == null) return result;
                foreach (var chr in nucleus.chromosomes)
                {
                    if (chr == null || chr.genes == null) continue;
                    foreach (var g in chr.genes)
                    {
                        GeneAsset gene = g as GeneAsset;
                        if (gene == null || string.IsNullOrEmpty(gene.id)) continue;
                        result.Add(gene.id);
                    }
                }
            }
            catch (System.Exception dsEx)
            { Code.Core.Safe.Report("GeneVanillaMapping", dsEx); }
            return result;
        }

        public static int GetGeneLevel(string geneId)
        {
            try
            {
                int idx = geneId.LastIndexOf('_');
                if (idx >= 0 && idx < geneId.Length - 1)
                {
                    string suffix = geneId.Substring(idx + 1);
                    if (int.TryParse(suffix, out int level)) return Mathf.Clamp(level, 1, 5);
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GeneVanillaMapping", __safeEx); }
            return 1;
        }

        public static string MatchKeyword(string geneId)
        {
            if (string.IsNullOrEmpty(geneId)) return null;
            foreach (var kv in _vanillaToTags)
            {
                if (geneId.StartsWith(kv.Key, System.StringComparison.Ordinal)) return kv.Key;
            }
            return null;
        }

        public static List<PrototypeTag> GetTagsOf(string keyword)
        {
            if (keyword != null && _vanillaToTags.TryGetValue(keyword, out var tags)) return tags;
            return null;
        }

        public static List<string> GetGenesForTag(PrototypeTag tag)
        {
            var result = new List<string>();
            foreach (var kv in _vanillaToTags)
            {
                if (kv.Value != null && kv.Value.Contains(tag)) result.Add(kv.Key);
            }
            return result;
        }
    }
}
