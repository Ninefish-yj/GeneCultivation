
using System.Collections.Generic;
using UnityEngine;

namespace Code.Realm.Genome
{
    public static class GenomeLayout
    {
        public const string EssenceTypeCode = "m";
        public const string MechanismTypeCode = "s";

        public const int EssenceLoci = 24;
        public const int MechanismLoci = 18;

        public const int SealLocusIndex = 23;

        public const int ChromosomeCount = 2;

        public static int LociCountOf(string typeCode)
        {
            return typeCode == MechanismTypeCode ? MechanismLoci : EssenceLoci;
        }

        public static string TypeCodeOfGroup(int group)
        {
            return group == ElementDef.MechanismGroup ? MechanismTypeCode : EssenceTypeCode;
        }

        public static int ChromosomeIndexOfGroup(int group)
        {
            return group == ElementDef.MechanismGroup ? 1 : 0;
        }

        public static int CanonicalLocusOf(ElementDef.ElementInfo info)
        {
            if (info == null) return -1;
            return info.Period - 1;
        }

        public static GenomeChromosome CreateChromosome(int group)
        {
            var chrom = new GenomeChromosome(TypeCodeOfGroup(group));
            int loci = LociCountOf(chrom.TypeCode);
            for (int i = 0; i < loci; i++) chrom.Loci.Add(LocusSlot.Empty());
            if (chrom.TypeCode == EssenceTypeCode && chrom.Loci.Count > SealLocusIndex)
                chrom.VoidIndices.Add(SealLocusIndex);
            return chrom;
        }

        public static List<GenomeChromosome> BuildEmpty()
        {
            return new List<GenomeChromosome>
            {
                CreateChromosome(ElementDef.EssenceGroup),
                CreateChromosome(ElementDef.MechanismGroup)
            };
        }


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
                Code.Core.Safe.Report("GenomeLayout", e);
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
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GenomeLayout", __safeEx); }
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
                    Code.Core.Safe.Run("GenomeLayout", () => { voidLocus = vc.isVoidLocus(i); });
                    if (voidLocus) gc.VoidIndices.Add(i);
                }
                CopyAmplifierIndices(vc, gc, loci);
                list.Add(gc);
            }
            return list.Count > 0 ? list : null;
        }

        public static List<GenomeChromosome> BuildFor(Actor actor)
        {
            var template = ReadSubspeciesTemplate(actor);
            return template ?? BuildEmpty();
        }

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
                        if (!prev.IsEmpty) slot = prev;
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

        public static bool IsCanonical(List<GenomeChromosome> chromosomes)
        {
            if (chromosomes == null || chromosomes.Count != ChromosomeCount) return false;
            var essence = chromosomes[ChromosomeIndexOfGroup(ElementDef.EssenceGroup)];
            var mechanism = chromosomes[ChromosomeIndexOfGroup(ElementDef.MechanismGroup)];
            if (essence == null || mechanism == null) return false;
            return essence.TypeCode == EssenceTypeCode && essence.Loci.Count == EssenceLoci
                && mechanism.TypeCode == MechanismTypeCode && mechanism.Loci.Count == MechanismLoci;
        }

        public static GenomeChromosome FindCarrier(List<GenomeChromosome> chromosomes, string typeCode)
        {
            if (chromosomes == null) return null;
            foreach (var c in chromosomes)
                if (c != null && c.TypeCode == typeCode) return c;
            return null;
        }
    }
}
