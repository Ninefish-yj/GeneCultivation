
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
            if (actor == null) return false;
            Active = true;
            if (CurrentNucleus != null && _cachedActorId == actor.getID()) return true;

            try
            {
                var chromosomes = GenomeData.GetChromosomes(actor);
                try { PerfectLifeGrant.TryGrant(actor, chromosomes); }
                catch (Exception gEx) { Code.Core.Safe.Report("GenomeEditorSession", gEx); }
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
                    foreach (var fallback in GenomeLayout.BuildEmpty())
                    {
                        var vc = fallback.ToVanillaChromosome();
                        if (vc != null) nucleus.addChromosome(vc);
                    }
                    Code.Core.DSDebug.Verbose("[GeneCultivation][P3] 空基因骨架：按原版随机型别生成");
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
                Code.Core.Safe.Report("GenomeEditorSession", e);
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

            var carriers = GenomeLayout.BuildEmpty();
            foreach (var info in all)
            {
                bool placed = false;
                for (int c = 0; c < carriers.Count && !placed; c++)
                {
                    var carrier = carriers[c];
                    for (int i = 0; i < carrier.Loci.Count; i++)
                    {
                        if (carrier.IsVoid(i) || carrier.IsAmplifier(i)) continue;
                        if (!carrier.Loci[i].IsEmpty) continue;
                        carrier.Loci[i] = new LocusSlot(info.Id);
                        placed = true;
                        break;
                    }
                }
            }
            for (int c = 0; c < carriers.Count; c++)
            {
                var vc = carriers[c].ToVanillaChromosome();
                if (vc != null) nucleus.addChromosome(vc);
            }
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
