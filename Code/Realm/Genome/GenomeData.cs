
using System.Collections.Generic;
using Code.Data;

namespace Code.Realm.Genome
{
    public static class GenomeData
    {
        public const string GC_GENOME = "gc_genome";
        public const string GC_GENOME_META = "gc_genome_meta";
        public const string GC_GENOME_VERSION = "gc_genome_version";
        public const string CURRENT_VERSION = "6";

        public static void EnsureInitialized(Actor actor)
        {
            if (actor == null) return;
            var data = ActorDataAccessor.GetData(actor);
            if (data == null) return;
            if (data.custom_data_string == null) return;

            if (!data.custom_data_string.TryGetValue(GC_GENOME_VERSION, out string version) ||
                !string.Equals(version, CURRENT_VERSION, System.StringComparison.Ordinal))
            {
                GenomeMigration.Migrate(actor);
            }
        }

        public static List<GenomeChromosome> GetChromosomes(Actor actor)
        {
            EnsureInitialized(actor);
            var data = ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_string == null) return new List<GenomeChromosome>();
            data.custom_data_string.TryGetValue(GC_GENOME, out string raw);
            var list = GenomeCodec.DecodeNucleus(raw);
            bool changed = false;
            if (list == null || list.Count == 0)
            {
                // 旧档为空才按原版细胞核结构生成；不强制补 medium/small。
                list = GenomeLayout.BuildFor(actor);
                changed = true;
            }
            else
            {
                // 原版侧增删/突变染色体后同步增减；首次见到旧档时只记录签名、不改动已有全部染色体。
                string currentSig = GenomeLayout.VanillaShapeSignature(actor);
                if (!string.IsNullOrEmpty(currentSig))
                {
                    var meta = ReadMeta(data);
                    bool metaDirty = false;
                    if (string.IsNullOrEmpty(meta.ShapeSig))
                    {
                        meta.ShapeSig = currentSig;
                        metaDirty = true;
                    }
                    else if (!string.Equals(meta.ShapeSig, currentSig, System.StringComparison.Ordinal))
                    {
                        if (!GenomeLayoutCore.MatchesLegacyShape(meta.ShapeSig, currentSig) &&
                            GenomeLayout.SyncWithVanillaNucleus(actor, list)) changed = true;
                        meta.ShapeSig = currentSig;
                        metaDirty = true;
                    }
                    if (metaDirty) WriteMeta(data, meta);
                }
            }

            if (GenomeLayout.Normalize(list, "load")) changed = true;
            if (changed)
            {
                SaveChromosomes(actor, list);
            }
            return list;
        }

        public static void SaveChromosomes(Actor actor, List<GenomeChromosome> chromosomes)
        {
            if (actor == null) return;
            var data = ActorDataAccessor.GetData(actor);
            if (data == null) return;
            if (data.custom_data_string == null) data.custom_data_string = new CustomDataContainer<string>();
            GenomeLayout.Normalize(chromosomes, "save");
            data.custom_data_string[GC_GENOME] = GenomeCodec.EncodeNucleus(chromosomes);
            UpdateShapeSig(actor, data);
            try { PerfectLifeGrant.TryGrant(actor, chromosomes); }
            catch (System.Exception e) { Code.Core.Safe.Report("GenomeData", e); }
        }

        private static GenomeCodec.GenomeMeta ReadMeta(ActorData data)
        {
            if (data == null || data.custom_data_string == null) return GenomeCodec.GenomeMeta.Default();
            string raw;
            data.custom_data_string.TryGetValue(GC_GENOME_META, out raw);
            return GenomeCodec.DecodeMeta(raw);
        }

        private static void WriteMeta(ActorData data, GenomeCodec.GenomeMeta meta)
        {
            if (data == null || data.custom_data_string == null) return;
            data.custom_data_string[GC_GENOME_META] = GenomeCodec.EncodeMeta(meta);
        }

        private static void UpdateShapeSig(Actor actor, ActorData data)
        {
            string sig = GenomeLayout.VanillaShapeSignature(actor);
            if (string.IsNullOrEmpty(sig)) return;
            var meta = ReadMeta(data);
            meta.ShapeSig = sig;
            WriteMeta(data, meta);
        }

        public static GenomeCodec.GenomeMeta GetMeta(Actor actor)
        {
            EnsureInitialized(actor);
            var data = ActorDataAccessor.GetData(actor);
            return ReadMeta(data);
        }

        public static void SaveMeta(Actor actor, GenomeCodec.GenomeMeta meta)
        {
            if (actor == null) return;
            var data = ActorDataAccessor.GetData(actor);
            if (data == null) return;
            if (data.custom_data_string == null) data.custom_data_string = new CustomDataContainer<string>();
            if (string.IsNullOrEmpty(meta.ShapeSig))
            {
                var old = ReadMeta(data);
                meta.ShapeSig = old.ShapeSig;
            }
            WriteMeta(data, meta);
        }

        public static bool IsInitialized(Actor actor)
        {
            var data = ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_string == null) return false;
            string v;
            return data.custom_data_string.TryGetValue(GC_GENOME_VERSION, out v) && !string.IsNullOrEmpty(v);
        }
    }
}
