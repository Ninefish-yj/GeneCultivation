// ============================================================
// v0.35.3: gene stat bonus - expression-level scaling + per-stat caps
//   P2: base_stats are static; here we reconcile by expression level
//       (low expression subtracts, high expression adds)
//   P4: every stat has a total cap so stacking all 35 genes stays sane
//   Only touches vanilla stats via SimObjectAccess.TryAddStat,
//   never rewrites the gene assets themselves.
// ============================================================
using System.Collections.Generic;
using UnityEngine;
using Code.Data;

namespace Code.Realm.Genome
{
    public static class GeneStatBonus
    {
        // ---- P4: total caps contributed by genes ----
        public const float CapDamage = 30f;
        public const float CapArmor = 20f;
        public const float CapHealth = 400f;
        public const float CapSpeed = 12f;
        public const float CapIntelligence = 15f;

        // ---- P2: expression level 0..5 -> 0.40 / 0.55 / 0.70 / 0.85 / 1.00 / 1.15 ----
        public static float ExpressionScale(int pLevel)
        {
            return 0.40f + 0.15f * Mathf.Clamp(pLevel, 0, 5);
        }

        private static readonly Dictionary<long, Dictionary<string, float>> _applied
            = new Dictionary<long, Dictionary<string, float>>();

        private static void Add(Dictionary<string, float> p, string k, float v)
        {
            float cur;
            p.TryGetValue(k, out cur);
            p[k] = cur + v;
        }

        /// <summary>Base stat bonus of one gene, mirroring GeneLibraryRegistrar.</summary>
        private static void BaseOf(string pGeneId, Dictionary<string, float> pOut)
        {
            if (string.IsNullOrEmpty(pGeneId) || pOut == null) return;
            switch (pGeneId)
            {
                // essence: attack
                case "gene_ess_fire": case "gene_ess_thunder": case "gene_ess_metal":
                case "gene_ess_blood": case "gene_ess_beast": case "gene_ess_death":
                    Add(pOut, "damage", 5f); return;
                // essence: survival
                case "gene_ess_water": case "gene_ess_wood": case "gene_ess_life":
                case "gene_ess_nature": case "gene_ess_frost":
                    Add(pOut, "health", 50f); return;
                // essence: speed
                case "gene_ess_wind": case "gene_ess_shadow": case "gene_ess_spacetime":
                    Add(pOut, "speed", 3f); return;
                // essence: defence
                case "gene_ess_earth": case "gene_ess_fortify":
                    Add(pOut, "armor", 4f); return;
                // essence: special
                case "gene_ess_light": case "gene_ess_psychic": case "gene_ess_celestial":
                case "gene_ess_myth": case "gene_ess_fate": case "gene_ess_summon":
                    Add(pOut, "intelligence", 3f); return;
                case "gene_super_source":
                    Add(pOut, "damage", 3f); Add(pOut, "health", 30f);
                    Add(pOut, "speed", 2f); Add(pOut, "armor", 2f); return;
                // mechanism
                case "gene_mech_strike": Add(pOut, "damage", 6f); return;
                case "gene_mech_chain": Add(pOut, "damage", 5f); return;
                case "gene_mech_burn": Add(pOut, "damage", 5f); return;
                case "gene_mech_guard": Add(pOut, "armor", 5f); return;
                case "gene_mech_erode": Add(pOut, "armor", 2.5f); return;
                case "gene_mech_reflect": Add(pOut, "armor", 2.5f); return;
                case "gene_mech_evade": Add(pOut, "speed", 5f); return;
                case "gene_mech_heal": Add(pOut, "health", 50f); return;
                // P5: vanilla has no "lifesteal" stat key -> fold into health
                case "gene_mech_drain": Add(pOut, "health", 25f); return;
                case "gene_mech_control": Add(pOut, "intelligence", 3f); return;
                case "gene_mech_summon": Add(pOut, "intelligence", 3f); return;
                case "gene_mech_domain": Add(pOut, "health", 30f); return;
            }
        }

        private static float CapOf(string pKey)
        {
            switch (pKey)
            {
                case "damage": return CapDamage;
                case "armor": return CapArmor;
                case "health": return CapHealth;
                case "speed": return CapSpeed;
                case "intelligence": return CapIntelligence;
                default: return 0f;
            }
        }

        /// <summary>Annual reconcile: recompute by current expression level and write the delta into vanilla stats.</summary>
        public static void ApplyAnnual(Actor pActor)
        {
            if (pActor == null || !pActor.isAlive()) return;
            var genes = CultivationData.GetUnlockedElements(pActor);
            if (genes == null || genes.Count == 0) return;

            var desired = new Dictionary<string, float>();
            for (int i = 0; i < genes.Count; i++)
            {
                string id = genes[i];
                if (!GenomeEffects.IsGeneMounted(pActor, id)) continue;
                var one = new Dictionary<string, float>();
                BaseOf(id, one);
                if (one.Count == 0) continue;
                float scale = ExpressionScale(GenomeEffects.GetExpressionLevel(pActor, id));
                foreach (var kv in one)
                {
                    float cap = CapOf(kv.Key);
                    float cur;
                    desired.TryGetValue(kv.Key, out cur);
                    float next = cur + kv.Value * scale;
                    desired[kv.Key] = cap > 0f ? Mathf.Min(next, cap) : next;
                }
            }
            if (desired.Count == 0) return;

            long aid = pActor.getID();
            Dictionary<string, float> had;
            if (!_applied.TryGetValue(aid, out had))
            {
                had = new Dictionary<string, float>();
                _applied[aid] = had;
            }
            foreach (var kv in desired)
            {
                float prev;
                had.TryGetValue(kv.Key, out prev);
                float delta = kv.Value - prev;
                if (Mathf.Abs(delta) < 0.01f) continue;
                float after;
                if (SimObjectAccess.TryAddStat(pActor, kv.Key, delta, out after))
                    had[kv.Key] = kv.Value;
            }
        }

        /// <summary>Drop the record on death / body swap so reused ids never inherit stale deltas.</summary>
        public static void Forget(Actor pActor)
        {
            if (pActor == null) return;
            _applied.Remove(pActor.getID());
        }

        public static void ClearAll()
        {
            _applied.Clear();
        }
    }
}
