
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
                    Code.Core.DSDebug.Verbose("[Genome] 基因突变后补挂: " + geneId);
                }
            }
        }
    }
}
