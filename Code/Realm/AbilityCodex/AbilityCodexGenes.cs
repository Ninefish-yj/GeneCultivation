// ============================================================
// 图鉴超能 → 基因映射：不再依赖旧原型的 MainTag/SubTag。
// 觉醒定相时据此解锁本源基因与机制基因，基因协同也读这里。
// ============================================================

using System;

namespace Code.Realm.AbilityCodex
{
    public static class AbilityCodexGenes
    {
        public static string EssenceGeneOf(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return "gene_ess_nature_2";
            string designEss, designMech;
            if (TryDesignGenes(pEntry, out designEss, out designMech)) return designEss;
            string art = pEntry.Art ?? string.Empty;
            string sec = pEntry.SecondaryArt ?? string.Empty;

            if (Has(art, "Fire", "Flame", "Ember", "Blaze", "Pyre", "Cinder", "Magma")) return "gene_ess_fire_2";
            if (Has(art, "Water", "Tide", "Wave", "Dew", "Rain", "Spout")) return "gene_ess_water_2";
            if (Has(art, "Ice", "Frost", "Snow", "Glacier")) return "gene_ess_frost_2";
            if (Has(art, "Storm", "Lightning", "Thunder", "Bolt", "Zap")) return "gene_ess_thunder_2";
            if (Has(art, "Wind", "Cyclone", "Gale")) return "gene_ess_wind_2";
            if (Has(art, "Rock", "Earth", "Stone", "Quake", "Spike")) return "gene_ess_earth_2";
            if (Has(art, "Poison", "Bloom", "Thorn", "Vine", "Leaf")) return "gene_ess_wood_2";
            if (Has(art, "Light", "Holy", "Prism", "Radiance", "Dawn")) return "gene_ess_light_2";
            if (Has(art, "Shadow", "Dark", "Night")) return "gene_ess_shadow_2";
            if (Has(art, "Metal", "Steel", "Iron", "Blade", "Edge")) return "gene_ess_metal_2";
            if (Has(art, "Blood", "Crimson")) return "gene_ess_blood_2";
            if (Has(art, "Bone", "Death", "Grave", "Corpse", "Soul")) return "gene_ess_death_2";
            if (Has(art, "Mind", "Psychic", "Psy", "Tele", "Thought")) return "gene_ess_psychic_2";
            if (Has(art, "Space", "Time", "Star", "Cosmic", "Gravity", "Portal")) return "gene_ess_spacetime_2";
            if (Has(art, "Beast", "Claw", "Fang", "Howl")) return "gene_ess_beast_2";
            if (Has(art, "Summon", "Spirit", "Ghost")) return "gene_ess_summon_2";
            if (Has(sec, "Fire", "Flame", "Ember")) return "gene_ess_fire_2";
            if (Has(sec, "Ice", "Frost")) return "gene_ess_frost_2";
            if (Has(sec, "Storm", "Lightning", "Thunder")) return "gene_ess_thunder_2";

            switch (pEntry.Series)
            {
                case AbilitySeries.Beast: return "gene_ess_beast_2";
                case AbilitySeries.Body: return "gene_ess_fortify_2";
                case AbilitySeries.Perception: return "gene_ess_psychic_2";
                case AbilitySeries.Mind: return "gene_ess_psychic_2";
                case AbilitySeries.Space:
                case AbilitySeries.Time: return "gene_ess_spacetime_2";
                case AbilitySeries.Life: return "gene_ess_life_2";
                case AbilitySeries.Death: return "gene_ess_death_2";
                case AbilitySeries.Fate: return "gene_ess_fate_2";
                case AbilitySeries.Machine: return "gene_ess_metal_2";
                case AbilitySeries.Concept: return "gene_ess_myth_2";
                default: return "gene_ess_nature_2";
            }
        }

        public static string MechanismGeneOf(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return "gene_mech_strike_2";
            string designEss, designMech;
            if (TryDesignGenes(pEntry, out designEss, out designMech)) return designMech;

            switch (pEntry.EffectKind)
            {
                case AbilityEffectKind.Dot: return "gene_mech_burn_2";
                case AbilityEffectKind.Heal: return "gene_mech_heal_2";
                case AbilityEffectKind.Shield: return "gene_mech_guard_2";
                case AbilityEffectKind.Buff: return "gene_mech_domain_2";
                case AbilityEffectKind.Debuff: return "gene_mech_erode_2";
                case AbilityEffectKind.Control: return "gene_mech_control_2";
                case AbilityEffectKind.Summon: return "gene_mech_summon_2";
                case AbilityEffectKind.Move: return "gene_mech_evade_2";
                case AbilityEffectKind.Terrain: return "gene_mech_domain_2";
            }

            switch (pEntry.Pattern)
            {
                case AbilityFxPattern.Chain: return "gene_mech_chain_2";
                case AbilityFxPattern.Wave: return "gene_mech_chain_2";
                case AbilityFxPattern.Field: return "gene_mech_domain_2";
                case AbilityFxPattern.Attach: return "gene_mech_drain_2";
                case AbilityFxPattern.Summon: return "gene_mech_summon_2";
            }

            string status = pEntry.StatusId ?? string.Empty;
            if (status.IndexOf("burn", StringComparison.OrdinalIgnoreCase) >= 0) return "gene_mech_burn_2";
            if (status.IndexOf("poison", StringComparison.OrdinalIgnoreCase) >= 0) return "gene_mech_erode_2";
            if (status.IndexOf("bleed", StringComparison.OrdinalIgnoreCase) >= 0) return "gene_mech_drain_2";
            if (status.IndexOf("stun", StringComparison.OrdinalIgnoreCase) >= 0) return "gene_mech_control_2";
            return "gene_mech_strike_2";
        }

        /// <summary>设计表覆盖：按 sprite_NNN 编号取锁定的本质/机制基因；无编号时回退启发式。</summary>
        private static bool TryDesignGenes(AbilityCodexEntry pEntry, out string pEssence, out string pMechanism)
        {
            pEssence = null;
            pMechanism = null;
            string id = pEntry != null ? pEntry.Id : null;
            if (string.IsNullOrEmpty(id) || id.Length <= 7) return false;
            int num;
            if (!int.TryParse(id.Substring(7), out num)) return false;
            if (num <= 0 || num >= AbilityCodexGeneDesign.Essence.Length) return false;
            pEssence = AbilityCodexGeneDesign.Essence[num];
            pMechanism = AbilityCodexGeneDesign.Mechanism[num];
            return !string.IsNullOrEmpty(pEssence) && !string.IsNullOrEmpty(pMechanism);
        }

        private static bool Has(string pText, params string[] pKeywords)
        {
            if (string.IsNullOrEmpty(pText)) return false;
            for (int i = 0; i < pKeywords.Length; i++)
                if (pText.IndexOf(pKeywords[i], StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }
    }
}
