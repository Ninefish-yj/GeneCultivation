
using Code.Data;

namespace Code.Realm.Genome
{
    public static class GenomeMutation
    {
        public static void SyncAfterMutation(Actor actor)
        {
            if (actor == null) return;

            var pending = GenomeEffects.GetPendingGeneIds(actor);
            foreach (var geneId in pending)
            {
                if (!GenomeEffects.HasFreeLocus(actor)) break;
                if (GenomeEffects.TryMountGene(actor, geneId))
                {
                    int level = CultivationData.GetGeneExpressionLevel(actor, geneId);
                    if (level > 0) GenomeEffects.SetExpressionLevel(actor, geneId, level);
                }
            }
        }
    }
}
