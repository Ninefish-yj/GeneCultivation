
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
                    60f
                );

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
            {
                DSDebug.Error("[GeneCultivation] 技能状态效果注册失败: " + e.Message + "\n" + e.StackTrace);
            }
        }

        private static void RegisterStatus(string id, string iconPath, string localeId, string localeDesc, float defaultDuration)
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
                AssetManager.status.add(a);
                DSDebug.Verbose("[GeneCultivation] 状态效果注册成功: " + id);
            }
            catch (System.Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 状态效果注册失败 " + id + ": " + e.Message);
            }
        }

    }
}





