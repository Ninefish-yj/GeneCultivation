
using System.Collections.Generic;
using Code.Data;

namespace Code.Realm.Genome
{
    public static class GenomeData
    {
        public const string GC_GENOME = "gc_genome";
        public const string GC_GENOME_META = "gc_genome_meta";
        public const string GC_GENOME_VERSION = "gc_genome_version";
        public const string CURRENT_VERSION = "4";

        public static void EnsureInitialized(Actor actor)
        {
            if (actor == null) return;
            var data = ActorDataAccessor.GetData(actor);
            if (data == null) return;
            if (data.custom_data_string == null) return;

            if (!data.custom_data_string.TryGetValue(GC_GENOME_VERSION, out string version) ||
                string.IsNullOrEmpty(version))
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

            var aligned = GenomeLayout.AlignTo(list, GenomeLayout.ReadSubspeciesTemplate(actor));
            if (!ReferenceEquals(aligned, list))
            {
                SaveChromosomes(actor, aligned);
            }
            return aligned;
        }

        public static void SaveChromosomes(Actor actor, List<GenomeChromosome> chromosomes)
        {
            if (actor == null) return;
            var data = ActorDataAccessor.GetData(actor);
            if (data == null) return;
            if (data.custom_data_string == null) data.custom_data_string = new CustomDataContainer<string>();
            data.custom_data_string[GC_GENOME] = GenomeCodec.EncodeNucleus(chromosomes);
        }

        public static GenomeCodec.GenomeMeta GetMeta(Actor actor)
        {
            EnsureInitialized(actor);
            var data = ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_string == null) return GenomeCodec.GenomeMeta.Default();
            data.custom_data_string.TryGetValue(GC_GENOME_META, out string raw);
            return GenomeCodec.DecodeMeta(raw);
        }

        public static void SaveMeta(Actor actor, GenomeCodec.GenomeMeta meta)
        {
            if (actor == null) return;
            var data = ActorDataAccessor.GetData(actor);
            if (data == null) return;
            if (data.custom_data_string == null) data.custom_data_string = new CustomDataContainer<string>();
            data.custom_data_string[GC_GENOME_META] = GenomeCodec.EncodeMeta(meta);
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
