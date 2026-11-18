// ============================================================
// 文件: Code/Realm/EraEffects.cs
// 职责: 纪元效果（9 组染色体加成）的数据表 + 按语言分缓存。
// 说明: v0.47.20 从 RealmJudge 抽出；RealmJudge.GetEraEffect 保留为门面。
// ============================================================

using Code.Core;
using Code.UI;

namespace Code.Realm
{
    /// <summary>纪元效果数据</summary>
    public class EraEffect
    {
        public string Name;
        public string Description;
        public float CultivationBonus;
        public float EnergyGainBonus;
        public float BreakthroughBonus;
        public float CombatBonus;
        public float LifeRegenBonus;
        public float ElementUnlockBonus;
    }

    public static class EraEffects
    {
        private static EraEffect[] _cache;
        private static string _lang;
        public static EraEffect Get(int elementGroup)
        {
            string lang = UILocalization.CurrentLanguage;
            if (_cache == null || _lang != lang)
            {
                _cache = new EraEffect[9];
                _lang = lang;
            }
            int g = elementGroup;
            if (g < 0 || g > 7) g = 8;   // 8 = 混沌/默认
            EraEffect cached = _cache[g];
            if (cached != null) return cached;
            cached = Create(g);
            _cache[g] = cached;
            return cached;
        }

        private static EraEffect Create(int elementGroup)
        {
            switch (elementGroup)
            {
                case 0: return new EraEffect { Name=UILocalization.Get("era_matter"), Description=UILocalization.Get("era_matter_desc"), CultivationBonus=0.05f, EnergyGainBonus=0.05f, BreakthroughBonus=0.03f, CombatBonus=0.10f, LifeRegenBonus=0.15f, ElementUnlockBonus=0.02f };
                case 1: return new EraEffect { Name=UILocalization.Get("era_life"), Description=UILocalization.Get("era_life_desc"), CultivationBonus=0.10f, EnergyGainBonus=0.05f, BreakthroughBonus=0.05f, CombatBonus=0.05f, LifeRegenBonus=0.25f, ElementUnlockBonus=0.05f };
                case 2: return new EraEffect { Name=UILocalization.Get("era_energy"), Description=UILocalization.Get("era_energy_desc"), CultivationBonus=0.05f, EnergyGainBonus=0.20f, BreakthroughBonus=0.03f, CombatBonus=0.15f, LifeRegenBonus=0.05f, ElementUnlockBonus=0.03f };
                case 3: return new EraEffect { Name=UILocalization.Get("era_force"), Description=UILocalization.Get("era_force_desc"), CultivationBonus=0.05f, EnergyGainBonus=0.05f, BreakthroughBonus=0.03f, CombatBonus=0.12f, LifeRegenBonus=0.05f, ElementUnlockBonus=0.02f };
                case 4: return new EraEffect { Name=UILocalization.Get("era_spacetime"), Description=UILocalization.Get("era_spacetime_desc"), CultivationBonus=0.15f, EnergyGainBonus=0.10f, BreakthroughBonus=0.10f, CombatBonus=0.05f, LifeRegenBonus=0.05f, ElementUnlockBonus=0.05f };
                case 5: return new EraEffect { Name=UILocalization.Get("era_spirit"), Description=UILocalization.Get("era_spirit_desc"), CultivationBonus=0.20f, EnergyGainBonus=0.05f, BreakthroughBonus=0.08f, CombatBonus=0.08f, LifeRegenBonus=0.05f, ElementUnlockBonus=0.08f };
                case 6: return new EraEffect { Name=UILocalization.Get("era_info"), Description=UILocalization.Get("era_info_desc"), CultivationBonus=0.10f, EnergyGainBonus=0.05f, BreakthroughBonus=0.05f, CombatBonus=0.05f, LifeRegenBonus=0.05f, ElementUnlockBonus=0.15f };
                case 7: return new EraEffect { Name=UILocalization.Get("era_concept"), Description=UILocalization.Get("era_concept_desc"), CultivationBonus=0.10f, EnergyGainBonus=0.10f, BreakthroughBonus=0.08f, CombatBonus=0.20f, LifeRegenBonus=0.10f, ElementUnlockBonus=0.10f };
                default: return new EraEffect { Name=UILocalization.Get("era_chaos"), Description=UILocalization.Get("judge_chaos_era_desc"), CultivationBonus=0f, EnergyGainBonus=0f, BreakthroughBonus=0f, CombatBonus=0f, LifeRegenBonus=0f, ElementUnlockBonus=0f };
            }
        }
    }
}
