using System.Collections.Generic;
using System.Reflection;
using Code.Core;

namespace Code.Realm.Genome
{
    /// <summary>
    /// 完美生命（ds_perfect_life）授予：只有单位基因组全部非虚空位点已放置基因、
    /// 且所有相邻基因对四向边界碱基正确配对时才授予；已授予永久保留、不撤回。
    /// 只有 gene_super_source（或任何显式 synergy_sides_always=true 的基因）是万能序列恒匹配，
    /// 其余基因必须按 GeneLibraryRegistrar 生成的真实左右上下边界碱基逐边比对。
    /// </summary>
    public static class PerfectLifeGrant
    {
        private static readonly Dictionary<string, GeneBoundary?> _boundaryCache =
            new Dictionary<string, GeneBoundary?>();
        private static readonly FieldInfo _geneticCodeField =
            typeof(GeneAsset).GetField("_genetic_code", BindingFlags.Instance | BindingFlags.NonPublic);

        public static bool TryGrant(Actor actor)
        {
            if (actor == null) return false;
            if (actor.hasTrait(TranscendentSpeciesSystem.TRAIT_PERFECT_LIFE)) return false;
            if (!GenomeData.IsInitialized(actor)) return false;
            return TryGrant(actor, GenomeData.GetChromosomes(actor));
        }

        public static bool TryGrant(Actor actor, List<GenomeChromosome> chromosomes)
        {
            if (actor == null || chromosomes == null) return false;
            if (actor.hasTrait(TranscendentSpeciesSystem.TRAIT_PERFECT_LIFE)) return false;

            var progress = GenomeBasePairing.Evaluate(chromosomes, ResolveBoundary);
            if (!progress.IsPerfect) return false;

            TranscendentSpeciesSystem.RegisterTraits();
            actor.addTrait(TranscendentSpeciesSystem.TRAIT_PERFECT_LIFE, false);
            DSDebug.Verbose("[基因配对] " + actor.getName() + " 碱基配对 " + progress.MatchedPairs + "/" +
                            progress.TotalPairs + "，授予【完美生命】");
            return true;
        }

        public static BasePairingProgress Evaluate(Actor actor)
        {
            if (actor == null || !GenomeData.IsInitialized(actor)) return new BasePairingProgress();
            return GenomeBasePairing.Evaluate(GenomeData.GetChromosomes(actor), ResolveBoundary);
        }

        public static int CheckAllLoadedActors()
        {
            int granted = 0;
            if (World.world == null || World.world.units == null) return 0;
            foreach (var actor in World.world.units.units_only_alive)
            {
                if (actor == null || !actor.isAlive()) continue;
                if (!GenomeData.IsInitialized(actor)) continue;
                if (TryGrant(actor)) granted++;
            }
            return granted;
        }

        public static GeneBoundary? ResolveBoundary(string geneId)
        {
            if (string.IsNullOrEmpty(geneId)) return null;
            GeneBoundary? cached;
            if (_boundaryCache.TryGetValue(geneId, out cached)) return cached;

            GeneBoundary? resolved = ResolveBoundaryUncached(geneId);
            _boundaryCache[geneId] = resolved;
            return resolved;
        }

        private static GeneBoundary? ResolveBoundaryUncached(string geneId)
        {
            if (geneId == "empty") return null;
            GeneLibraryRegistrar.EnsureRegistered();
            var lib = AssetManager.gene_library;
            var gene = lib != null ? lib.get(geneId) : null;
            if (gene == null || gene.is_empty) return null;

            // 万能序列仅限显式 synergy_sides_always（当前仅 gene_super_source），其余基因走真实边界碱基。
            if (gene.synergy_sides_always) return GeneBoundary.Wildcard();

            char left = gene.genetic_code_left;
            char right = gene.genetic_code_right;
            char up = gene.genetic_code_up;
            char down = gene.genetic_code_down;

            if (!(GeneBoundary.IsBase(left) && GeneBoundary.IsBase(right) &&
                  GeneBoundary.IsBase(up) && GeneBoundary.IsBase(down)))
            {
                string code = _geneticCodeField != null ? _geneticCodeField.GetValue(gene) as string : null;
                if (string.IsNullOrEmpty(code) || code.Length < 11) return null;
                left = code[0];
                right = code[code.Length - 1];
                up = code[8];
                down = code[10];
            }

            if (!(GeneBoundary.IsBase(left) && GeneBoundary.IsBase(right) &&
                  GeneBoundary.IsBase(up) && GeneBoundary.IsBase(down)))
                return null;

            return new GeneBoundary(left, right, up, down, false, gene.is_bad);
        }
    }
}
