
using UnityEngine;
using NeoModLoader.api;

namespace Code.Core
{
    public static class DSStatusAsset
    {
        private static bool _initialized = false;

        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;

            try
            {
                RegisterStatus(
                    "ds_deep_awakening",
                    "trait/ds_status_enlightenment",
                    "status_title_deep_awakening",
                    "status_desc_deep_awakening",
                    180f
                );

                RegisterStatus(
                    "ds_status_out_of_control",
                    "trait/ds_status_demonic_obsession",
                    "status_title_out_of_control",
                    "status_desc_out_of_control",
                    180f
                );


                RegisterStatus(
                    "ds_void_corruption",
                    "trait/ds_status_void_corruption",
                    "status_title_void_corruption",
                    "status_desc_void_corruption",
                    300f
                );

                RegisterStatus(
                    "ds_foundation_damaged",
                    "trait/ds_status_damaged_foundation",
                    "status_title_foundation_damaged",
                    "status_desc_foundation_damaged",
                    600f
                );
                RegisterStatus(
                    "ds_era_dominator",
                    "otherAssets/iconAgeTrueGod",
                    "status_title_era_dominator",
                    "status_desc_era_dominator",
                    999999f
                );

                RegisterStatus(
                    "ds_era_weakened",
                    "ui/ability_icons/ds_ability_energy_shield",
                    "status_title_era_weakened",
                    "status_desc_era_weakened",
                    1200f
                );

                RegisterStatus(
                    "ds_energy_lifeform",
                    "ui/ability_icons/ds_ability_body_boost",
                    "status_title_energy_lifeform",
                    "status_desc_energy_lifeform",
                    180f,
                    ("multiplier_damage", 0.30f),
                    ("multiplier_health", 0.30f),
                    ("multiplier_speed", 0.15f)
                );
                EnsureStatusStats("ds_energy_lifeform",
                    ("multiplier_damage", 0.30f),
                    ("multiplier_health", 0.30f),
                    ("multiplier_speed", 0.15f));

                RegisterStatus(
                    "ds_in_dimension",
                    "otherAssets/iconAgeTrueGod",
                    "status_title_in_dimension",
                    "status_desc_in_dimension",
                    999999f
                );

                DSDebug.Verbose("[GeneCultivation] 状态效果注册完成，共8个状态效果");
            }
            catch (System.Exception e)
            { Code.Core.Safe.Report("DSStatusAsset", e); }
        }

        private static void RegisterStatus(string id, string iconPath, string localeId, string localeDesc, float defaultDuration,
            params (string key, float val)[] baseStats)
        {
            try
            {
                if (AssetManager.status == null) return;
                if (AssetManager.status.get(id) != null) return;
                var a = new StatusAsset
                {
                    id = id,
                    path_icon = iconPath,
                    locale_id = localeId,
                    locale_description = localeDesc,
                    allow_timer_reset = false,
                    duration = defaultDuration,
                    animated = false,
                    can_be_cured = false,
                    loop = true,
                    scale = 1f
                };
                ApplyStats(a, baseStats);
                AssetManager.status.add(a);
                DSDebug.Verbose("[GeneCultivation] 状态效果注册成功: " + id);
            }
            catch (System.Exception e)
            { Code.Core.Safe.Report("DSStatusAsset", e); }
        }

        /// <summary>已有状态资产若 base_stats 为空（旧版只注册了图标没有数值），补上数值键；已有数值不覆盖。</summary>
        private static void EnsureStatusStats(string id, params (string key, float val)[] baseStats)
        {
            try
            {
                if (AssetManager.status == null) return;
                StatusAsset a = AssetManager.status.get(id);
                if (a == null || a.base_stats == null) return;
                if (a.base_stats.hasStats()) return;
                ApplyStats(a, baseStats);
            }
            catch (System.Exception e)
            { Code.Core.Safe.Report("DSStatusAsset", e); }
        }

        private static void ApplyStats(StatusAsset a, (string key, float val)[] baseStats)
        {
            if (a == null || baseStats == null || baseStats.Length == 0) return;
            if (a.base_stats == null) a.base_stats = new BaseStats();
            for (int i = 0; i < baseStats.Length; i++)
            {
                a.base_stats[baseStats[i].key] = baseStats[i].val;
            }
        }

    }
}





