using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Code.Realm.Genome
{
    /// <summary>
    /// 基因组布局运行时门面：纯规则在 GenomeLayoutCore。
    /// 基因组染色体集合跟随原版细胞核结构（任意条数、任意原版型别），不写死 medium+small、不设条数上限；
    /// 新建染色体直接走原版 new Chromosome(type, true) 的 generateAmplifiers 随机虚空位+扩增位；
    /// 染色体长度只从原版 ChromosomeTypeAsset.amount_loci 取；读档以存档为准，不做模板拷贝/布局重对齐。
    /// </summary>
    public static class GenomeLayout
    {
        private static readonly FieldInfo VoidField = typeof(Chromosome).GetField("_loci_empty",
            BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        private static readonly FieldInfo AmplifierField = typeof(Chromosome).GetField("_loci_amplifiers",
            BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        public static int ExpectedLociOf(string vanillaTypeId)
        {
            if (string.IsNullOrEmpty(vanillaTypeId)) return 0;
            try
            {
                var lib = AssetManager.chromosome_type_library;
                var asset = lib != null ? lib.get(vanillaTypeId) : null;
                return asset != null ? asset.amount_loci : 0;
            }
            catch (System.Exception e)
            {
                Code.Core.Safe.Report("GenomeLayout", e);
                return 0;
            }
        }

        /// <summary>从原版染色体资产库随机取一个型别 id（原版任意型别）。</summary>
        public static string PickRandomTypeId()
        {
            try
            {
                var lib = AssetManager.chromosome_type_library;
                if (lib != null && lib.list != null && lib.list.Count > 0)
                {
                    var asset = lib.list[UnityEngine.Random.Range(0, lib.list.Count)];
                    if (asset != null && !string.IsNullOrEmpty(asset.id)) return asset.id;
                }
            }
            catch (System.Exception e) { Code.Core.Safe.Report("GenomeLayout", e); }
            return GenomeDef.VanillaMedium;
        }

        /// <summary>新建染色体：直接使用原版构造函数生成随机 void/amplifier 并抄入模型；支持任意原版型别 id。</summary>
        public static GenomeChromosome CreateChromosome(string vanillaTypeId)
        {
            string normalized = GenomeDef.NormalizeVanillaType(vanillaTypeId);
            if (string.IsNullOrEmpty(normalized)) normalized = PickRandomTypeId();
            try
            {
                GeneLibraryRegistrar.EnsureRegistered();
                var vanilla = new Chromosome(normalized, true);
                int loci = vanilla.genes != null && vanilla.genes.Count > 0
                    ? vanilla.genes.Count
                    : ExpectedLociOf(normalized);
                return GenomeLayoutCore.FromVanillaShape(normalized, loci,
                    ReadIndices(VoidField, vanilla), ReadIndices(AmplifierField, vanilla));
            }
            catch (System.Exception e)
            {
                Code.Core.Safe.Report("GenomeLayout", e);
                return GenomeLayoutCore.FromVanillaShape(normalized, ExpectedLociOf(normalized), null, null);
            }
        }

        private static List<int> ReadIndices(FieldInfo pField, Chromosome pVanilla)
        {
            var result = new List<int>();
            if (pField == null || pVanilla == null) return result;
            var list = pField.GetValue(pVanilla) as List<int>;
            if (list != null) result.AddRange(list);
            return result;
        }

        /// <summary>把一条原版染色体（存活对象或快照）的结构抄成模组形状（空基因槽）。</summary>
        public static GenomeChromosome FromVanillaChromosome(Chromosome pVanilla)
        {
            if (pVanilla == null) return null;
            string type = GenomeDef.NormalizeVanillaType(pVanilla.chromosome_type);
            if (string.IsNullOrEmpty(type)) type = PickRandomTypeId();
            int loci = pVanilla.genes != null && pVanilla.genes.Count > 0
                ? pVanilla.genes.Count
                : ExpectedLociOf(type);
            return GenomeLayoutCore.FromVanillaShape(type, loci,
                ReadIndices(VoidField, pVanilla), ReadIndices(AmplifierField, pVanilla));
        }

        public static List<GenomeChromosome> ShapesFromVanillaChromosomes(IReadOnlyList<Chromosome> pLive)
        {
            var result = new List<GenomeChromosome>();
            if (pLive == null) return result;
            for (int i = 0; i < pLive.Count; i++)
            {
                var shape = FromVanillaChromosome(pLive[i]);
                if (shape != null) result.Add(shape);
            }
            return result;
        }

        /// <summary>按原版 Nucleus 的真实染色体集合（条数/型别/void/amplifier/loci）建立模组基因组骨架。</summary>
        public static List<GenomeChromosome> BuildFromVanillaNucleus(Nucleus pNucleus)
        {
            if (pNucleus != null && pNucleus.chromosomes != null && pNucleus.chromosomes.Count > 0)
                return ShapesFromVanillaChromosomes(pNucleus.chromosomes);
            return new List<GenomeChromosome>();
        }

        /// <summary>没有原版细胞核可参考时的兜底：随机生成 1~3 条任意原版型别染色体（不写死 medium+small）。</summary>
        public static List<GenomeChromosome> BuildRandom()
        {
            var result = new List<GenomeChromosome>();
            int count = UnityEngine.Random.Range(1, 4);
            for (int i = 0; i < count; i++)
                result.Add(CreateChromosome(PickRandomTypeId()));
            return result;
        }

        public static List<GenomeChromosome> BuildEmpty()
        {
            return BuildRandom();
        }

        /// <summary>
        /// 新建/迁移单位基因组：
        /// 1) 单位已有原版 Subspecies.nucleus.chromosomes 时，直接按其条数/型别/各条结构建立；
        /// 2) 否则按原版 Nucleus.createFrom 方式生成任意条数/型别骨架；
        /// 3) 仍取不到时随机兜底。
        /// </summary>
        public static List<GenomeChromosome> BuildFor(Actor actor)
        {
            try
            {
                var nucleus = actor != null && actor.subspecies != null ? actor.subspecies.nucleus : null;
                var fromUnit = BuildFromVanillaNucleus(nucleus);
                if (fromUnit.Count > 0) return fromUnit;

                if (actor != null && actor.asset != null)
                {
                    var temp = new Nucleus();
                    temp.createFrom(actor.asset);
                    var fromVanilla = BuildFromVanillaNucleus(temp);
                    if (fromVanilla.Count > 0) return fromVanilla;
                }
            }
            catch (System.Exception e) { Code.Core.Safe.Report("GenomeLayout", e); }
            return BuildRandom();
        }

        public static string ShapeSignature(IReadOnlyList<GenomeChromosome> pChromosomes)
        {
            if (pChromosomes == null || pChromosomes.Count == 0) return "";
            var sb = new StringBuilder();
            for (int c = 0; c < pChromosomes.Count; c++)
            {
                var chrom = pChromosomes[c];
                if (chrom == null) { sb.Append("null|"); continue; }
                if (c > 0) sb.Append('|');
                sb.Append(chrom.VanillaTypeId).Append(':').Append(chrom.Loci != null ? chrom.Loci.Count : 0)
                  .Append(':').Append(JoinIndices(chrom.VoidIndices))
                  .Append(':').Append(JoinIndices(chrom.AmplifierIndices));
            }
            return sb.ToString();
        }

        public static string VanillaShapeSignature(Actor actor)
        {
            try
            {
                var nucleus = actor != null && actor.subspecies != null ? actor.subspecies.nucleus : null;
                if (nucleus == null || nucleus.chromosomes == null || nucleus.chromosomes.Count == 0) return "";
                return ShapeSignature(ShapesFromVanillaChromosomes(nucleus.chromosomes));
            }
            catch (System.Exception e) { Code.Core.Safe.Report("GenomeLayout", e); return ""; }
        }

        private static string JoinIndices(List<int> pList)
        {
            if (pList == null || pList.Count == 0) return "";
            var sb = new StringBuilder();
            for (int i = 0; i < pList.Count; i++)
            {
                if (i > 0) sb.Append(';');
                sb.Append(pList[i]);
            }
            return sb.ToString();
        }

        /// <summary>原版侧增删/突变染色体后，把当前基因组同步到原版细胞核当前结构；保留尽可能多的基因。</summary>
        public static bool SyncWithVanillaNucleus(Actor actor, List<GenomeChromosome> pChromosomes)
        {
            try
            {
                var nucleus = actor != null && actor.subspecies != null ? actor.subspecies.nucleus : null;
                var shapes = ShapesFromVanillaChromosomes(nucleus != null ? nucleus.chromosomes : null);
                if (shapes.Count == 0) return false;
                var report = GenomeLayoutCore.SyncShapes(pChromosomes, shapes);
                if (report.Changed)
                {
                    Code.Core.DSDebug.Warning("[GenomeLayout] 原版细胞核结构同步：新增=" + report.Added +
                        " 删除=" + report.Removed + " 重塑=" + report.Reshaped +
                        " 迁移基因=" + report.RescuedGenes + " 清空基因=" + report.ClearedGenes);
                }
                return report.Changed;
            }
            catch (System.Exception e) { Code.Core.Safe.Report("GenomeLayout", e); return false; }
        }

        /// <summary>统一不变量校验（加载/保存/迁移共用）；有修正时返回 true 并记日志。</summary>
        public static bool Normalize(List<GenomeChromosome> chromosomes, string context)
        {
            var report = GenomeLayoutCore.Normalize(chromosomes, ExpectedLociOf);
            if (report.Changed)
            {
                Code.Core.DSDebug.Warning("[GenomeLayout] 基因不变量规范化(" + context + ")：长度修正=" +
                    report.LengthAdjusted + " 下标修正=" + report.IndexAdjusted +
                    " 迁移基因=" + report.RescuedGenes + " 清空基因=" + report.ClearedGenes);
            }
            return report.Changed;
        }

        public static int RunLengthOf(GenomeChromosome chromosome)
        {
            if (chromosome == null || chromosome.Loci == null) return 0;
            return chromosome.Loci.Count;
        }

        public static GenomeChromosome FindCarrier(List<GenomeChromosome> chromosomes, string vanillaTypeId)
        {
            if (chromosomes == null) return null;
            string normalized = GenomeDef.NormalizeVanillaType(vanillaTypeId);
            foreach (var c in chromosomes)
                if (c != null && c.VanillaTypeId == normalized) return c;
            return null;
        }
    }
}
