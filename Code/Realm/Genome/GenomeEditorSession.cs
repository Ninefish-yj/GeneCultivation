
using System;
using System.Collections.Generic;
using Code.Data;
using UnityEngine;

namespace Code.Realm.Genome
{
    public static class GenomeEditorSession
    {
        public static bool Active = false;

        public static Actor TargetActor;

        public static Nucleus CurrentNucleus;

        private static long _cachedActorId = -1;

        public static bool IsActive
        {
            get { return Active && CurrentNucleus != null; }
        }

        public static bool SetTarget(Actor actor)
        {
            Active = true;
            if (actor == null) return false;
            if (CurrentNucleus != null && _cachedActorId == actor.getID()) return true;

            try
            {
                var chromosomes = GenomeData.GetChromosomes(actor);
                var nucleus = new Nucleus();
                if (chromosomes != null)
                {
                    foreach (var c in chromosomes)
                    {
                        if (c == null) continue;
                        var vc = c.ToVanillaChromosome();
                        if (vc != null) nucleus.addChromosome(vc);
                    }
                }
                if (nucleus.chromosomes.Count == 0)
                {
                    nucleus.addChromosome(new Chromosome("chromosome_medium", true));
                    Code.Core.DSDebug.Verbose("[GeneCultivation][P3] 空基因骨架：单位无基因数据");
                }
                CurrentNucleus = nucleus;
                TargetActor = actor;
                _cachedActorId = actor.getID();
                Debug.Log("[GeneCultivation][P3] 渲染会话绑定单位=" + actor.getName() +
                          " 染色体=" + nucleus.chromosomes.Count +
                          " 总位点=" + CountLoci(nucleus));
                return true;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[GeneCultivation][P3] 渲染数据构建失败: " + e.Message);
                return false;
            }
        }

        public static void EndSession()
        {
            Active = false;
            TargetActor = null;
            CurrentNucleus = null;
            _cachedActorId = -1;
        }

        public static void ToggleDebug()
        {
            if (IsActive && TargetActor == null)
            {
                EndSession();
                Debug.Log("[GeneCultivation][P3] 调试模式关闭");
                return;
            }
            Active = true;
            TargetActor = null;
            if (CurrentNucleus == null)
            {
                CurrentNucleus = BuildDebugNucleus();
            }
            Debug.Log("[GeneCultivation][P3] 调试模式开启 染色体=" +
                      (CurrentNucleus != null ? CurrentNucleus.chromosomes.Count : 0));
        }

        private static Nucleus BuildDebugNucleus()
        {
            var nucleus = new Nucleus();
            var all = ElementDef.AllElements;
            if (all == null) return nucleus;

            var essence = GenomeLayout.CreateChromosome(ElementDef.EssenceGroup);
            var mechanism = GenomeLayout.CreateChromosome(ElementDef.MechanismGroup);
            foreach (var info in all)
            {
                var carrier = info.Group == ElementDef.EssenceGroup ? essence : mechanism;
                int idx = GenomeLayout.CanonicalLocusOf(info);
                if (idx < 0 || idx >= carrier.Loci.Count || !carrier.Loci[idx].IsEmpty) continue;
                carrier.Loci[idx] = new LocusSlot(info.Id, (idx % 3) + 1);
            }

            var vc1 = essence.ToVanillaChromosome();
            if (vc1 != null) nucleus.addChromosome(vc1);
            var vc2 = mechanism.ToVanillaChromosome();
            if (vc2 != null) nucleus.addChromosome(vc2);
            return nucleus;
        }

        private static int CountLoci(Nucleus nucleus)
        {
            int total = 0;
            foreach (var c in nucleus.chromosomes) total += c.genes != null ? c.genes.Count : 0;
            return total;
        }
    }
}
