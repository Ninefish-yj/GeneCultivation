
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

        public static void InvalidateCache(Actor actor)
        {
            if (actor == null) return;
            Code.Core.Safe.Run("GenomeEffects", () => { _effCache.Remove(actor); });
        }

        public static void ClearAllCaches()
        {
            Code.Core.Safe.Run("GenomeEffects", () => { _effCache.Clear(); });
        }

        public static int EffectiveCacheCount => _effCache.Count;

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

        /// <summary>
        /// 按基因所在位点计算满协同倍率：普通位点四面邻接全部成立 → 2；否则 1；
        /// 超能基因（AlwaysMatch）恒为 1；虚空/扩增/空位不贡献。未挂载基因无位点，返回 1。
        /// </summary>
        public static float GetSynergyMultiplier(Actor actor, string geneId)
        {
            if (actor == null || string.IsNullOrEmpty(geneId)) return 1f;
            if (geneId == ElementDef.SuperGeneId) return 1f;
            try
            {
                var chromosomes = GenomeData.GetChromosomes(actor);
                if (chromosomes == null) return 1f;
                for (int c = 0; c < chromosomes.Count; c++)
                {
                    var chrom = chromosomes[c];
                    if (chrom == null || chrom.Loci == null) continue;
                    for (int i = 0; i < chrom.Loci.Count; i++)
                    {
                        if (chrom.Loci[i].GeneId != geneId) continue;
                        return GenomeBasePairing.GetContributionMultiplier(chrom, i, PerfectLifeGrant.ResolveBoundary);
                    }
                }
            }
            catch (System.Exception e) { Code.Core.Safe.Report("GenomeEffects", e); }
            return 1f;
        }

        /// <summary>单组口径：基因不再分组，返回全部有效基因数。</summary>
        public static int GetGeneCount(Actor actor)
        {
            if (actor == null) return 0;
            int count = 0;
            foreach (var geneId in GetEffectiveGeneIds(actor))
            {
                if (ElementDef.GetById(geneId) != null) count++;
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

            // 单组口径：任何基因可放入任意原版染色体的任意普通空位。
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
                if (chromosome.IsVoid(i) || chromosome.IsAmplifier(i)) continue;
                if (chromosome.Loci[i].IsEmpty) free.Add(i);
            }
            if (free.Count == 0) return false;

            int index = free[UnityEngine.Random.Range(0, free.Count)];
            chromosome.Loci[index] = new LocusSlot(geneId);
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
                for (int i = 0; i < c.Loci.Count; i++)
                    if (!c.IsVoid(i) && !c.IsAmplifier(i) && c.Loci[i].IsEmpty) return true;
            }
            return false;
        }

        public static int GetChromosomeCount(Actor actor)
        {
            var chromosomes = GenomeData.GetChromosomes(actor);
            return chromosomes != null ? chromosomes.Count : 0;
        }

    }
}
