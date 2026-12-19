
using System.Collections.Generic;
using Code.Data;

namespace Code.Realm.Genome
{
    public static class GenomeEffects
    {
        private sealed class EffCacheEntry
        {
            public List<string> Ids;
            public float Expire;
        }

        private const float EffCacheTtl = 2f;
        private const int EffCacheMax = 4096;
        private static readonly Dictionary<Actor, EffCacheEntry> _effCache = new Dictionary<Actor, EffCacheEntry>();
        private static readonly Dictionary<(Actor, string), (int Level, float Expire)> _exprCache =
            new Dictionary<(Actor, string), (int Level, float Expire)>();

        public static void InvalidateCache(Actor actor)
        {
            if (actor == null) return;
            Code.Core.Safe.Run("GenomeEffects", () => { _effCache.Remove(actor); });
            try
            {
                _exprCache.Clear();
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GenomeEffects", __safeEx); }
        }

        public static void ClearAllCaches()
        {
            Code.Core.Safe.Run("GenomeEffects", () => { _effCache.Clear(); });
            Code.Core.Safe.Run("GenomeEffects", () => { _exprCache.Clear(); });
        }

        public static int EffectiveCacheCount => _effCache.Count;
        public static int ExpressionCacheCount => _exprCache.Count;

        public static List<string> GetEffectiveGeneIds(Actor actor)
        {
            if (actor == null) return new List<string>();
            float now = UnityEngine.Time.unscaledTime;
            EffCacheEntry e;
            if (_effCache.TryGetValue(actor, out e) && now < e.Expire && e.Ids != null) return e.Ids;
            List<string> ids = ComputeEffectiveGeneIds(actor);
            if (_effCache.Count >= EffCacheMax) _effCache.Clear();
            _effCache[actor] = new EffCacheEntry { Ids = ids, Expire = now + EffCacheTtl };
            return ids;
        }

        private static List<string> ComputeEffectiveGeneIds(Actor actor)
        {
            var result = new List<string>();
            if (actor == null) return result;
            var seen = new HashSet<string>();

            var chromosomes = GenomeData.GetChromosomes(actor);
            foreach (var c in chromosomes)
            {
                if (c == null) continue;
                foreach (var slot in c.Loci)
                {
                    if (slot.IsEmpty || !seen.Add(slot.GeneId)) continue;
                    result.Add(slot.GeneId);
                }
            }

            var activated = MergeActivated(actor);
            foreach (var id in activated)
            {
                if (string.IsNullOrEmpty(id) || !seen.Add(id)) continue;
                result.Add(id);
            }
            return result;
        }

        public static int GetExpressionLevel(Actor actor, string geneId)
        {
            if (actor == null || string.IsNullOrEmpty(geneId)) return 0;

            float now = UnityEngine.Time.unscaledTime;
            var key = (actor, geneId);
            (int Level, float Expire) cached;
            if (_exprCache.TryGetValue(key, out cached) && now < cached.Expire) return cached.Level;

            int slotLevel = FindSlotExpression(actor, geneId);
            int result = slotLevel > 0 ? slotLevel : CultivationData.GetGeneExpressionLevel(actor, geneId);
            if (_exprCache.Count >= EffCacheMax * 4) _exprCache.Clear();
            _exprCache[key] = (result, now + EffCacheTtl);
            return result;
        }

        public static void SetExpressionLevel(Actor actor, string geneId, int level)
        {
            if (actor == null || string.IsNullOrEmpty(geneId)) return;
            level = System.Math.Max(GenomeDef.MinExpressionLevel, System.Math.Min(GenomeDef.MaxExpressionLevel, level));

            var chromosomes = GenomeData.GetChromosomes(actor);
            bool found = false;
            foreach (var c in chromosomes)
            {
                if (c == null) continue;
                for (int i = 0; i < c.Loci.Count; i++)
                {
                    if (c.Loci[i].GeneId == geneId)
                    {
                        c.Loci[i] = new LocusSlot(geneId, level);
                        found = true;
                        break;
                    }
                }
                if (found) break;
            }
            if (found) GenomeData.SaveChromosomes(actor, chromosomes);

            CultivationData.SetGeneExpressionLevel(actor, geneId, level);
            InvalidateCache(actor);
        }

        public static int GetGroupGeneCount(Actor actor, int group, int minExprLevel = 0)
        {
            if (actor == null || group < 0 || group > 7) return 0;
            int count = 0;
            foreach (var geneId in GetEffectiveGeneIds(actor))
            {
                var info = ElementDef.GetById(geneId);
                if (info == null || info.Group != group) continue;
                if (GetExpressionLevel(actor, geneId) >= minExprLevel) count++;
            }
            return count;
        }

        public static List<string> MergeActivated(Actor actor)
        {
            var merged = new List<string>();
            if (actor == null) return merged;
            var seen = new HashSet<string>();

            var biz = CultivationData.GetUnlockedElements(actor);
            if (biz != null)
                foreach (var id in biz)
                    if (!string.IsNullOrEmpty(id) && seen.Add(id)) merged.Add(id);

            var graph = CultivationData.GetUnlockedGenes(actor);
            if (graph != null)
                foreach (var id in graph)
                    if (!string.IsNullOrEmpty(id) && seen.Add(id)) merged.Add(id);

            return merged;
        }

        public static List<string> GetPendingGeneIds(Actor actor)
        {
            var result = new List<string>();
            if (actor == null) return result;
            var mounted = new HashSet<string>();
            var chromosomes = GenomeData.GetChromosomes(actor);
            foreach (var c in chromosomes)
            {
                if (c == null) continue;
                foreach (var slot in c.Loci)
                    if (!slot.IsEmpty) mounted.Add(slot.GeneId);
            }
            foreach (var id in MergeActivated(actor))
                if (!string.IsNullOrEmpty(id) && !mounted.Contains(id)) result.Add(id);
            return result;
        }


        public static bool TryMountGene(Actor actor, string geneId)
        {
            if (actor == null || string.IsNullOrEmpty(geneId)) return false;
            var chromosomes = GenomeData.GetChromosomes(actor);
            if (chromosomes == null || chromosomes.Count == 0) return false;

            var info = ElementDef.GetById(geneId);
            int group = info != null ? info.Group : ElementDef.EssenceGroup;
            var carrier = GenomeLayout.FindCarrier(chromosomes, GenomeLayout.TypeCodeOfGroup(group));

            if (carrier != null && TryPlaceOn(carrier, geneId))
            {
                GenomeData.SaveChromosomes(actor, chromosomes);
                return true;
            }

            foreach (var c in chromosomes)
            {
                if (c == null || !TryPlaceOn(c, geneId)) continue;
                GenomeData.SaveChromosomes(actor, chromosomes);
                return true;
            }
            return false;
        }

        private static bool TryPlaceOn(GenomeChromosome chromosome, string geneId)
        {
            if (chromosome == null || chromosome.Loci == null || chromosome.Loci.Count == 0) return false;

            var free = new List<int>();
            for (int i = 0; i < chromosome.Loci.Count; i++)
            {
                if (chromosome.Loci[i].IsEmpty) free.Add(i);
            }
            if (free.Count == 0) return false;

            int index = free[UnityEngine.Random.Range(0, free.Count)];
            chromosome.Loci[index] = new LocusSlot(geneId, GenomeDef.DefaultMountExpressionLevel);
            return true;
        }

        public static bool IsGeneMounted(Actor actor, string geneId)
        {
            if (actor == null || string.IsNullOrEmpty(geneId)) return false;
            var chromosomes = GenomeData.GetChromosomes(actor);
            if (chromosomes == null) return false;
            foreach (var c in chromosomes)
            {
                if (c == null) continue;
                foreach (var slot in c.Loci)
                    if (slot.GeneId == geneId) return true;
            }
            return false;
        }

        public static bool HasFreeLocus(Actor actor)
        {
            var chromosomes = GenomeData.GetChromosomes(actor);
            if (chromosomes == null) return false;
            foreach (var c in chromosomes)
            {
                if (c == null || c.Loci == null) continue;
                foreach (var slot in c.Loci)
                    if (slot.IsEmpty) return true;
            }
            return false;
        }

        public static int GetChromosomeCount(Actor actor)
        {
            var chromosomes = GenomeData.GetChromosomes(actor);
            return chromosomes != null ? chromosomes.Count : 0;
        }

        private static int FindSlotExpression(Actor actor, string geneId)
        {
            var chromosomes = GenomeData.GetChromosomes(actor);
            if (chromosomes == null) return -1;
            foreach (var c in chromosomes)
            {
                if (c == null) continue;
                foreach (var slot in c.Loci)
                    if (slot.GeneId == geneId) return slot.ExprLevel;
            }
            return -1;
        }
    }
}
