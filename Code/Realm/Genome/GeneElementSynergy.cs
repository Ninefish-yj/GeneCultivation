
using System.Collections.Generic;
using UnityEngine;
using Code.Data;
using Code.Combat.Fx;

namespace Code.Realm.Genome
{
    public static class GeneElementSynergy
    {
        private static float LevelToDamageBonus(int level)
        {
            switch (level)
            {
                case 1: return 0.10f;
                case 2: return 0.25f;
                case 3: return 0.45f;
                case 4: return 0.80f;
                case 5: return 1.15f;
                case 6: return 1.60f;
                default: return 0f;
            }
        }

        internal struct CacheEntry
        {
            public float Bonus;
            public float Expire;
        }
        internal static readonly Dictionary<long, CacheEntry> _cache = new Dictionary<long, CacheEntry>();
        private const float CACHE_TTL = 2f;
        private const int PRUNE_AT = 256;
        private static readonly List<long> _pruneBuf = new List<long>();

        public static float GetDamageBonus(Actor attacker)
        {
            if (attacker == null || !attacker.isAlive()) return 0f;

            long id = attacker.data.id;
            float now = Time.unscaledTime;
            CacheEntry e;
            if (_cache.TryGetValue(id, out e) && now < e.Expire) return e.Bonus;

            e = new CacheEntry { Expire = now + CACHE_TTL, Bonus = ComputeBonus(attacker) };
            _cache[id] = e;

            if (_cache.Count > PRUNE_AT) Prune(now);
            return e.Bonus;
        }

        private static float ComputeBonus(Actor attacker)
        {
            try
            {
                string element = ElementTraceFx.PrimaryElement(attacker);
                if (string.IsNullOrEmpty(element)) return 0f;

                string baseGeneId = ElementToBaseGene(element);
                if (baseGeneId == null) return 0f;

                int level = GetHighestGeneLevel(attacker, baseGeneId);
                if (level <= 0) return 0f;

                float baseBonus = LevelToDamageBonus(level);

                float affinityMul = GetPrototypeAffinityMul(attacker, baseGeneId);
                return baseBonus * affinityMul;
            }
            catch (System.Exception __safeEx)
            { Code.Core.Safe.Report("GeneElementSynergy", __safeEx); return 0f; }
        }

        private static float GetPrototypeAffinityMul(Actor attacker, string baseGeneId)
        {
            try
            {
                var entry = Code.Realm.AbilityCodex.AbilityCodexIdentity.Get(attacker);
                if (entry == null) return 1f;
                string protoGene = Code.Realm.AbilityCodex.AbilityCodexGenes.EssenceGeneOf(entry);
                if (string.IsNullOrEmpty(protoGene)) return 1f;
                if (protoGene.StartsWith(baseGeneId + "_"))
                    return 1.5f;
                return 1f;
            }
            catch (System.Exception __safeEx)
            { Code.Core.Safe.Report("GeneElementSynergy", __safeEx); return 1f; }
        }

        private static string ElementToBaseGene(string element)
        {
            switch (element)
            {
                case "fire":     return "gene_ess_fire";
                case "ice":      return "gene_ess_frost";
                case "thunder":  return "gene_ess_thunder";
                case "water":    return "gene_ess_water";
                case "wind":     return "gene_ess_wind";
                case "earth":    return "gene_ess_earth";
                case "wood":     return "gene_ess_wood";
                case "metal":    return "gene_ess_metal";
                case "light":    return "gene_ess_light";
                case "dark":     return "gene_ess_shadow";
                case "space":    return "gene_ess_spacetime";
                case "spirit":   return "gene_ess_psychic";
                case "blood":    return "gene_ess_blood";
                default:         return null;
            }
        }

        private static int GetHighestGeneLevel(Actor actor, string baseGeneId)
        {
            try
            {
                var geneIds = CultivationData.GetUnlockedElements(actor);
                if (geneIds == null) return 0;

                int best = 0;
                foreach (string geneId in geneIds)
                {
                    if (string.IsNullOrEmpty(geneId)) continue;
                    if (geneId.StartsWith(baseGeneId + "_"))
                    {
                        int lvl;
                        string suffix = geneId.Substring(baseGeneId.Length + 1);
                        if (int.TryParse(suffix, out lvl) && lvl > best)
                            best = lvl;
                    }
                }
                return best;
            }
            catch (System.Exception __safeEx)
            { Code.Core.Safe.Report("GeneElementSynergy", __safeEx); return 0; }
        }

        private static void Prune(float now)
        {
            _pruneBuf.Clear();
            foreach (var kv in _cache)
            {
                if (now >= kv.Value.Expire) _pruneBuf.Add(kv.Key);
            }
            for (int i = 0; i < _pruneBuf.Count; i++) _cache.Remove(_pruneBuf[i]);
            _pruneBuf.Clear();

            if (_cache.Count > PRUNE_AT * 2) _cache.Clear();
        }
    }
}
