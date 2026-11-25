// ============================================================
// 文件: GenomeLayout.cs
// 模组: 基因修炼 (GeneCultivation)
// 职责: v0.26.7 —— 基因承载布局（只用原版染色体型别，不设"链"结构）
//
// 承载（#285 机制下线后复用空位，不新建染色体/不扩位点）：
//   本质组(Group0) → chromosome_medium（24 位点）
//              位点 1..22 = 22 旧本质系，位点 23 = 超能基因 α，位点 24 = 神创封印位（虚空，不可放置）
//   次本质组(Group1，常量名沿用 MechanismGroup) → chromosome_small（18 位点）
//              位点 1..5 = 5 新本质系（毒/砂/晶/幻/音），余位空置（原版小型染色体自带容量，不另造资产）
//
// 位点 = 基因 Period - 1（与原版 6 列网格、Chromosome.getXYFromIndex 一致）
// 该文件只做"布局与落位"，不读写存档（存档走 GenomeData / GenomeCodec）
// ============================================================

using System.Collections.Generic;
using UnityEngine;

namespace Code.Realm.Genome
{
    /// <summary>基因承载布局（原版染色体型别 + 位点映射）</summary>
    public static class GenomeLayout
    {
        /// <summary>本质基因承载型别（原版 chromosome_medium = 24 位点）</summary>
        public const string EssenceTypeCode = "m";
        /// <summary>次本质组承载型别（原版 chromosome_small = 18 位点；原机制组复用）</summary>
        public const string MechanismTypeCode = "s";

        /// <summary>中型染色体位点数（原版 ChromosomeTypeLibrary：amount_loci = 24）</summary>
        public const int EssenceLoci = 24;
        /// <summary>小型染色体位点数（原版 ChromosomeTypeLibrary：amount_loci = 18）</summary>
        public const int MechanismLoci = 18;

        /// <summary>神创封印位：中型染色体末位（0 基索引 23），标记为虚空位点</summary>
        public const int SealLocusIndex = 23;

        /// <summary>承载染色体条数（固定 2：本质 1 + 机制 1）</summary>
        public const int ChromosomeCount = 2;

        /// <summary>型别 → 位点数</summary>
        public static int LociCountOf(string typeCode)
        {
            return typeCode == MechanismTypeCode ? MechanismLoci : EssenceLoci;
        }

        /// <summary>基因分组 → 承载染色体型别</summary>
        public static string TypeCodeOfGroup(int group)
        {
            return group == ElementDef.MechanismGroup ? MechanismTypeCode : EssenceTypeCode;
        }

        /// <summary>基因分组 → 承载染色体在列表中的序号（0=本质组 medium / 1=次本质组 small）</summary>
        public static int ChromosomeIndexOfGroup(int group)
        {
            return group == ElementDef.MechanismGroup ? 1 : 0;
        }

        /// <summary>基因 → 其承载染色体内的规范位点（0 基）</summary>
        public static int CanonicalLocusOf(ElementDef.ElementInfo info)
        {
            if (info == null) return -1;
            return info.Period - 1;
        }

        /// <summary>按型别新建一条空白染色体（本质条默认把神创封印位标成虚空）</summary>
        public static GenomeChromosome CreateChromosome(int group)
        {
            var chrom = new GenomeChromosome(TypeCodeOfGroup(group));
            int loci = LociCountOf(chrom.TypeCode);
            for (int i = 0; i < loci; i++) chrom.Loci.Add(LocusSlot.Empty());
            if (chrom.TypeCode == EssenceTypeCode && chrom.Loci.Count > SealLocusIndex)
                chrom.VoidIndices.Add(SealLocusIndex);
            return chrom;
        }

        /// <summary>空白布局（2 条：本质 + 机制）</summary>
        public static List<GenomeChromosome> BuildEmpty()
        {
            return new List<GenomeChromosome>
            {
                CreateChromosome(ElementDef.EssenceGroup),
                CreateChromosome(ElementDef.MechanismGroup)
            };
        }

        // ============================================================
        // v0.39.44：按亚种染色体结构做动态布局
        // ============================================================

        /// <summary>
        /// 读单位当前亚种的 nucleus.chromosomes 结构（几条 / 什么型别 / 多少位点）。
        /// 结构为空或读取失败返回 null（调用方回退固定布局）。
        /// v0.39.46：按**亚种**缓存 3 秒——GetChromosomes 在 GenomeExpressionSystem 里是热路径，
        /// 每次重建模板会按 条数×位点 次分配，数千单位/帧时直接把 GC 打爆。
        /// </summary>
        private sealed class TemplateCacheEntry
        {
            public List<GenomeChromosome> Template;
            public float Expire;
        }

        private const float TEMPLATE_TTL = 3f;
        private static readonly Dictionary<Subspecies, TemplateCacheEntry> _templateCache =
            new Dictionary<Subspecies, TemplateCacheEntry>();
        private static readonly List<Subspecies> _templatePruneBuf = new List<Subspecies>();

        public static void ClearTemplateCache()
        {
            _templateCache.Clear();
            _templatePruneBuf.Clear();
        }

        public static List<GenomeChromosome> ReadSubspeciesTemplate(Actor actor)
        {
            try
            {
                var sub = actor != null ? actor.subspecies : null;
                if (sub == null || sub.nucleus == null) return null;

                float now = Time.unscaledTime;
                TemplateCacheEntry entry;
                if (_templateCache.TryGetValue(sub, out entry) && now < entry.Expire)
                {
                    return entry.Template;
                }

                var template = BuildTemplate(sub);
                _templateCache[sub] = new TemplateCacheEntry { Template = template, Expire = now + TEMPLATE_TTL };
                if (_templateCache.Count > 64) PruneTemplateCache(now);
                return template;
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[Genome] 读取亚种染色体结构失败: " + e.Message);
                return null;
            }
        }

        private static void PruneTemplateCache(float now)
        {
            _templatePruneBuf.Clear();
            foreach (var kv in _templateCache)
            {
                if (kv.Key == null || now >= kv.Value.Expire) _templatePruneBuf.Add(kv.Key);
            }
            for (int i = 0; i < _templatePruneBuf.Count; i++) _templateCache.Remove(_templatePruneBuf[i]);
            _templatePruneBuf.Clear();
            if (_templateCache.Count > 128) _templateCache.Clear();
        }
        // v0.47.42：原版染色体的放大器位点存在 private 字段 _loci_amplifiers 里。
        // 之前 BuildTemplate 只读了基因数量和虚空位，放大器位点被丢掉 → 单位基因里看不到放大位。
        private static System.Reflection.FieldInfo _ampField;
        private static bool _ampSearched;

        private static void CopyAmplifierIndices(Chromosome pVanilla, GenomeChromosome pTarget, int pLoci)
        {
            if (pVanilla == null || pTarget == null || pLoci <= 0) return;
            if (!_ampSearched)
            {
                _ampSearched = true;
                _ampField = typeof(Chromosome).GetField("_loci_amplifiers",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
            }
            if (_ampField == null) return;
            try
            {
                var list = _ampField.GetValue(pVanilla) as List<int>;
                if (list == null) return;
                for (int i = 0; i < list.Count; i++)
                {
                    int idx = list[i];
                    if (idx < 0 || idx >= pLoci) continue;
                    if (pTarget.VoidIndices.Contains(idx)) continue;
                    if (!pTarget.AmplifierIndices.Contains(idx)) pTarget.AmplifierIndices.Add(idx);
                }
            }
            catch (System.Exception) { }
        }

        private static List<GenomeChromosome> BuildTemplate(Subspecies sub)
        {
            var vanillaChroms = sub.nucleus.chromosomes;
            if (vanillaChroms == null || vanillaChroms.Count == 0) return null;

            var list = new List<GenomeChromosome>();
            for (int c = 0; c < vanillaChroms.Count && c < GenomeDef.MaxChromosomeCount; c++)
            {
                var vc = vanillaChroms[c];
                if (vc == null) continue;

                string typeCode = GenomeDef.CodeOfVanillaType(vc.chromosome_type);
                var gc = new GenomeChromosome(typeCode);

                int loci = (vc.genes != null && vc.genes.Count > 0) ? vc.genes.Count : LociCountOf(typeCode);
                if (loci > GenomeDef.MaxLociPerChromosome) loci = GenomeDef.MaxLociPerChromosome;

                for (int i = 0; i < loci; i++)
                {
                    gc.Loci.Add(LocusSlot.Empty());
                    bool voidLocus = false;
                    try { voidLocus = vc.isVoidLocus(i); } catch { }
                    if (voidLocus) gc.VoidIndices.Add(i);
                }
                CopyAmplifierIndices(vc, gc, loci);   // v0.47.42：把原亚种的放大器位点一并带过来
                list.Add(gc);
            }
            return list.Count > 0 ? list : null;
        }

        /// <summary>按单位当前亚种结构建基因组骨架；读不到结构再回退固定 medium+small</summary>
        public static List<GenomeChromosome> BuildFor(Actor actor)
        {
            var template = ReadSubspeciesTemplate(actor);
            return template ?? BuildEmpty();
        }

        /// <summary>
        /// 把已有基因组对齐到模板结构：按序保留同型别染色体同位点上的基因，
        /// 缺的位点补空、新增的染色体追加。不移动已有基因、不覆盖已有基因。
        /// </summary>
        public static List<GenomeChromosome> AlignTo(List<GenomeChromosome> existing, List<GenomeChromosome> template)
        {
            if (template == null || template.Count == 0) return existing;
            if (existing == null) existing = new List<GenomeChromosome>();
            if (existing.Count == template.Count && SameShape(existing, template)) return existing;

            var result = new List<GenomeChromosome>(template.Count);
            for (int c = 0; c < template.Count; c++)
            {
                var t = template[c];
                var gc = new GenomeChromosome(t.TypeCode);
                gc.VoidIndices.AddRange(t.VoidIndices);
                // v0.47.42：放大器位点跟随模板（截断到实际位点数，且不与虚空位冲突）
                for (int ai = 0; ai < t.AmplifierIndices.Count; ai++)
                {
                    int idx0 = t.AmplifierIndices[ai];
                    if (idx0 >= 0 && idx0 < t.Loci.Count && !gc.VoidIndices.Contains(idx0)) gc.AmplifierIndices.Add(idx0);
                }

                var old = c < existing.Count ? existing[c] : null;
                for (int i = 0; i < t.Loci.Count; i++)
                {
                    LocusSlot slot = LocusSlot.Empty();
                    if (old != null && old.TypeCode == t.TypeCode && old.Loci != null && i < old.Loci.Count)
                    {
                        var prev = old.Loci[i];
                        if (!prev.IsEmpty) slot = prev;      // 只保留原基因，位置不动
                    }
                    if (gc.VoidIndices.Contains(i)) slot = LocusSlot.Empty();
                    gc.Loci.Add(slot);
                }
                result.Add(gc);
            }
            return result;
        }

        private static bool SameShape(List<GenomeChromosome> a, List<GenomeChromosome> b)
        {
            for (int c = 0; c < a.Count; c++)
            {
                if (a[c] == null || b[c] == null) return false;
                if (a[c].TypeCode != b[c].TypeCode) return false;
                if (a[c].Loci == null || b[c].Loci == null) return false;
                if (a[c].Loci.Count != b[c].Loci.Count) return false;
            }
            return true;
        }

        /// <summary>是否为规范布局（2 条、型别与位点数正确）</summary>
        public static bool IsCanonical(List<GenomeChromosome> chromosomes)
        {
            if (chromosomes == null || chromosomes.Count != ChromosomeCount) return false;
            var essence = chromosomes[ChromosomeIndexOfGroup(ElementDef.EssenceGroup)];
            var mechanism = chromosomes[ChromosomeIndexOfGroup(ElementDef.MechanismGroup)];
            if (essence == null || mechanism == null) return false;
            return essence.TypeCode == EssenceTypeCode && essence.Loci.Count == EssenceLoci
                && mechanism.TypeCode == MechanismTypeCode && mechanism.Loci.Count == MechanismLoci;
        }

        /// <summary>在染色体列表里找指定型别的承载条（找不到返回 null）</summary>
        public static GenomeChromosome FindCarrier(List<GenomeChromosome> chromosomes, string typeCode)
        {
            if (chromosomes == null) return null;
            foreach (var c in chromosomes)
                if (c != null && c.TypeCode == typeCode) return c;
            return null;
        }
    }
}
