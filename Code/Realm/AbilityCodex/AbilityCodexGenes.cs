// ============================================================
// 图鉴超能 → 基因映射：不再依赖旧原型的 MainTag/SubTag。
// 觉醒定相时据此解锁本质基因，基因协同也读这里。
// ============================================================

using System;

namespace Code.Realm.AbilityCodex
{
    public static class AbilityCodexGenes
    {
        public static string EssenceGeneOf(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return "gene_ess_nature_2";
            string designEss;
            if (TryDesignGenes(pEntry, out designEss)) return designEss;
            string art = pEntry.Art ?? string.Empty;
            string sec = pEntry.SecondaryArt ?? string.Empty;

            if (Has(art, "Fire", "Flame", "Ember", "Blaze", "Pyre", "Cinder", "Magma")) return "gene_ess_fire_2";
            if (Has(art, "Water", "Tide", "Wave", "Dew", "Rain", "Spout")) return "gene_ess_water_2";
            if (Has(art, "Ice", "Frost", "Snow", "Glacier")) return "gene_ess_frost_2";
            if (Has(art, "Storm", "Lightning", "Thunder", "Bolt", "Zap")) return "gene_ess_thunder_2";
            if (Has(art, "Wind", "Cyclone", "Gale")) return "gene_ess_wind_2";
            if (Has(art, "Rock", "Earth", "Stone", "Quake", "Spike")) return "gene_ess_earth_2";
            if (Has(art, "Poison", "Venom", "Toxin", "Blight")) return "gene_ess_poison_2";
            if (Has(art, "Bloom", "Thorn", "Vine", "Leaf")) return "gene_ess_wood_2";
            if (Has(art, "Sand", "Dune", "Quicksand", "Grit")) return "gene_ess_sand_2";
            if (Has(art, "Crystal", "Prism", "Shard", "Gem")) return "gene_ess_crystal_2";
            if (Has(art, "Illusion", "Mirage", "Phantom", "Delusion")) return "gene_ess_illusion_2";
            if (Has(art, "Sound", "Resonance", "Chord", "Shriek", "Buzz")) return "gene_ess_sound_2";
            if (Has(art, "Light", "Holy", "Radiance", "Dawn")) return "gene_ess_light_2";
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

        /// <summary>设计表覆盖：按 sprite_NNN 编号取锁定的本质基因；无编号时回退启发式。</summary>
        private static bool TryDesignGenes(AbilityCodexEntry pEntry, out string pEssence)
        {
            pEssence = null;
            string id = pEntry != null ? pEntry.Id : null;
            if (string.IsNullOrEmpty(id) || id.Length <= 7) return false;
            int num;
            if (!int.TryParse(id.Substring(7), out num)) return false;
            if (num <= 0 || num >= AbilityCodexGeneDesign.Essence.Length) return false;
            pEssence = AbilityCodexGeneDesign.Essence[num];
            return !string.IsNullOrEmpty(pEssence);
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
