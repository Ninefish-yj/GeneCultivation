
using Code.Data;

namespace Code.Realm.Genome
{
    public static class GenomeCultivationProgress
    {
        public const string GC_FILL_PROGRESS = "gc_fill_progress";

        public const float BaseYearsPerLocus = 3f;

        public const float DifficultyIncreasePerLocus = 0.2f;

        public static float GetFillProgress(Actor actor)
        {
            if (actor == null) return 0f;
            var data = ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_float == null) return 0f;
            data.custom_data_float.TryGetValue(GC_FILL_PROGRESS, out float v);
            return v;
        }

        public static float GetFillRequirement(Actor actor)
        {
            if (actor == null) return 1f;
            int tier = CultivationData.GetRealmTier(actor);
            float baseGain = 15f;
            if (tier >= 4) baseGain = 10f;
            if (tier >= 7) baseGain = 7f;
            if (tier >= 10) baseGain = 5f;

            int filled = GetFilledLocusCount(actor);
            return baseGain * BaseYearsPerLocus * (1f + DifficultyIncreasePerLocus * filled);
        }

        public static void AddProgress(Actor actor, float amount)
        {
            if (actor == null || amount <= 0f) return;
            if (!CultivationData.IsAscended(actor)) return;

            var pending = GenomeEffects.GetPendingGeneIds(actor);
            if (pending.Count == 0) return;

            float progress = GetFillProgress(actor) + amount;
            int guard = 0;
            while (guard++ < 32)
            {
                float req = GetFillRequirement(actor);
                if (progress < req) break;
                progress -= req;
                if (!MountNextPending(actor)) break;
            }
            SaveProgress(actor, progress);
        }

        private static bool MountNextPending(Actor actor)
        {
            var pending = GenomeEffects.GetPendingGeneIds(actor);
            if (pending.Count == 0) return false;

            string geneId = pending[0];
            return GenomeEffects.TryMountGene(actor, geneId);
        }

        private static void SaveProgress(Actor actor, float value)
        {
            var data = ActorDataAccessor.GetData(actor);
            if (data == null) return;
            if (data.custom_data_float == null) data.custom_data_float = new CustomDataContainer<float>();
            data.custom_data_float[GC_FILL_PROGRESS] = value;
        }

        public static int GetFilledLocusCount(Actor actor)
        {
            int filled = 0;
            var chromosomes = GenomeData.GetChromosomes(actor);
            if (chromosomes == null) return 0;
            foreach (var c in chromosomes)
            {
                if (c == null) continue;
                foreach (var slot in c.Loci)
                    if (!slot.IsEmpty) filled++;
            }
            return filled;
        }
    }
}
