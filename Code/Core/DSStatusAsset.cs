// ============================================================

using UnityEngine;
using NeoModLoader.api;

namespace Code.Core
{
    /// <summary>
    /// 技能状态效果注册
    /// 使用游戏原生 StatusAsset API 注册每个技能的状态效果
    /// </summary>
    public static class DSStatusAsset
    {
        private static bool _initialized = false;

        /// <summary>初始化所有技能状态效果</summary>
        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;

            try
            {
                // 深度觉醒（修炼速度+100%，持续3年）
                RegisterStatus(
                    "ds_deep_awakening",
                    "trait/ds_status_enlightenment",
                    "status_title_deep_awakening",
                    "status_desc_deep_awakening",
                    180f
                );

                // 能力失控（攻击+30%，防御-50%，持续3年）
                RegisterStatus(
                    "ds_status_out_of_control",
                    "trait/ds_status_demonic_obsession",
                    "status_title_out_of_control",
                    "status_desc_out_of_control",
                    180f
                );


                // 虚空侵蚀（防御-30%，速度-20%，持续5年）
                RegisterStatus(
                    "ds_void_corruption",
                    "trait/ds_status_void_corruption",
                    "status_title_void_corruption",
                    "status_desc_void_corruption",
                    300f
                );

                // 能力根基受损（修炼速度-50%，持续10年）
                RegisterStatus(
                    "ds_foundation_damaged",
                    "trait/ds_status_damaged_foundation",
                    "status_title_foundation_damaged",
                    "status_desc_foundation_damaged",
                    600f
                );
// 真神纪元主宰加成（永久状态，攻击+20%，防御+20%，速度+10%）
                RegisterStatus(
                    "ds_era_dominator",
                    "otherAssets/iconAgeTrueGod",
                    "status_title_era_dominator",
                    "status_desc_era_dominator",
                    999999f
                );

                // 虚弱期状态（挑战主宰失败，持续20年，全属性降低50%，期间无法再次挑战）
                RegisterStatus(
                    "ds_era_weakened",
                    "ui/ability_icons/ds_ability_energy_shield",
                    "status_title_era_weakened",
                    "status_desc_era_weakened",
                    1200f
                );

                // 能量生命体状态（真神在维度空间创造，全属性+20%，持续1年）
                RegisterStatus(
                    "ds_energy_lifeform",
                    "ui/ability_icons/ds_ability_body_boost",
                    "status_title_energy_lifeform",
                    "status_desc_energy_lifeform",
                    60f
                );

                // 维度空间状态（单位进入维度空间，半透明、无敌、不可选中、AI暂停）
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

        /// <summary>注册单个状态效果</summary>
        private static void RegisterStatus(string id, string iconPath, string localeId, string localeDesc, float defaultDuration)
        {
            try
            {
                // v0.21.34 直连注册（模组引用 Assembly-CSharp-Publicized，StatusAsset 全 public）。
                // 原反射路径 GetType("StatusAsset, Assembly-CSharp") 在部分环境取不到类型，
                // 导致状态从未注册 → addStatusEffect 静默失败、状态 Buff 加成一直不生效。
                if (AssetManager.status == null) return;
                if (AssetManager.status.get(id) != null) return;   // 幂等（重载/多次初始化安全）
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





