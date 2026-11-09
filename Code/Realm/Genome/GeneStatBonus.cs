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
                case "gene_ess_fire_1": case "gene_ess_fire_2": case "gene_ess_fire_3": case "gene_ess_fire_4": case "gene_ess_thunder_1": case "gene_ess_thunder_2": case "gene_ess_thunder_3": case "gene_ess_thunder_4": case "gene_ess_metal_1": case "gene_ess_metal_2": case "gene_ess_metal_3": case "gene_ess_metal_4":
                case "gene_ess_blood_1": case "gene_ess_blood_2": case "gene_ess_blood_3": case "gene_ess_blood_4": case "gene_ess_beast_1": case "gene_ess_beast_2": case "gene_ess_beast_3": case "gene_ess_beast_4": case "gene_ess_death_1": case "gene_ess_death_2": case "gene_ess_death_3": case "gene_ess_death_4":
                    Add(pOut, "damage", 5f); return;
                // essence: survival
                case "gene_ess_water_1": case "gene_ess_water_2": case "gene_ess_water_3": case "gene_ess_water_4": case "gene_ess_wood_1": case "gene_ess_wood_2": case "gene_ess_wood_3": case "gene_ess_wood_4": case "gene_ess_life_1": case "gene_ess_life_2": case "gene_ess_life_3": case "gene_ess_life_4":
                case "gene_ess_nature_1": case "gene_ess_nature_2": case "gene_ess_nature_3": case "gene_ess_nature_4": case "gene_ess_frost_1": case "gene_ess_frost_2": case "gene_ess_frost_3": case "gene_ess_frost_4":
                    Add(pOut, "health", 50f); return;
                // essence: speed
                case "gene_ess_wind_1": case "gene_ess_wind_2": case "gene_ess_wind_3": case "gene_ess_wind_4": case "gene_ess_shadow_1": case "gene_ess_shadow_2": case "gene_ess_shadow_3": case "gene_ess_shadow_4": case "gene_ess_spacetime_1": case "gene_ess_spacetime_2": case "gene_ess_spacetime_3": case "gene_ess_spacetime_4":
                    Add(pOut, "speed", 3f); return;
                // essence: defence
                case "gene_ess_earth_1": case "gene_ess_earth_2": case "gene_ess_earth_3": case "gene_ess_earth_4": case "gene_ess_fortify_1": case "gene_ess_fortify_2": case "gene_ess_fortify_3": case "gene_ess_fortify_4":
                    Add(pOut, "armor", 4f); return;
                // essence: special
                case "gene_ess_light_1": case "gene_ess_light_2": case "gene_ess_light_3": case "gene_ess_light_4": case "gene_ess_psychic_1": case "gene_ess_psychic_2": case "gene_ess_psychic_3": case "gene_ess_psychic_4": case "gene_ess_celestial_1": case "gene_ess_celestial_2": case "gene_ess_celestial_3": case "gene_ess_celestial_4":
                case "gene_ess_myth_1": case "gene_ess_myth_2": case "gene_ess_myth_3": case "gene_ess_myth_4": case "gene_ess_fate_1": case "gene_ess_fate_2": case "gene_ess_fate_3": case "gene_ess_fate_4": case "gene_ess_summon_1": case "gene_ess_summon_2": case "gene_ess_summon_3": case "gene_ess_summon_4":
                    Add(pOut, "intelligence", 3f); return;
                case "gene_super_source":
                    Add(pOut, "damage", 3f); Add(pOut, "health", 30f);
                    Add(pOut, "speed", 2f); Add(pOut, "armor", 2f); return;
                // mechanism
                case "gene_mech_strike_1": case "gene_mech_strike_2": case "gene_mech_strike_3": case "gene_mech_strike_4": Add(pOut, "damage", 6f); return;
                case "gene_mech_chain_1": case "gene_mech_chain_2": case "gene_mech_chain_3": case "gene_mech_chain_4": Add(pOut, "damage", 5f); return;
                case "gene_mech_burn_1": case "gene_mech_burn_2": case "gene_mech_burn_3": case "gene_mech_burn_4": Add(pOut, "damage", 5f); return;
                case "gene_mech_guard_1": case "gene_mech_guard_2": case "gene_mech_guard_3": case "gene_mech_guard_4": Add(pOut, "armor", 5f); return;
                case "gene_mech_erode_1": case "gene_mech_erode_2": case "gene_mech_erode_3": case "gene_mech_erode_4": Add(pOut, "armor", 2.5f); return;
                case "gene_mech_reflect_1": case "gene_mech_reflect_2": case "gene_mech_reflect_3": case "gene_mech_reflect_4": Add(pOut, "armor", 2.5f); return;
                case "gene_mech_evade_1": case "gene_mech_evade_2": case "gene_mech_evade_3": case "gene_mech_evade_4": Add(pOut, "speed", 5f); return;
                case "gene_mech_heal_1": case "gene_mech_heal_2": case "gene_mech_heal_3": case "gene_mech_heal_4": Add(pOut, "health", 50f); return;
                // P5: vanilla has no "lifesteal" stat key -> fold into health
                case "gene_mech_drain_1": case "gene_mech_drain_2": case "gene_mech_drain_3": case "gene_mech_drain_4": Add(pOut, "health", 25f); return;
                case "gene_mech_control_1": case "gene_mech_control_2": case "gene_mech_control_3": case "gene_mech_control_4": Add(pOut, "intelligence", 3f); return;
                case "gene_mech_summon_1": case "gene_mech_summon_2": case "gene_mech_summon_3": case "gene_mech_summon_4": Add(pOut, "intelligence", 3f); return;
                case "gene_mech_domain_1": case "gene_mech_domain_2": case "gene_mech_domain_3": case "gene_mech_domain_4": Add(pOut, "health", 30f); return;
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
