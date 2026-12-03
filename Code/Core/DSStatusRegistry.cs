using System;
using UnityEngine;

namespace Code.Core
{
    public static class DSStatusRegistry
    {
        private static bool _registered = false;

        public static void EnsureRegistered()
        {
            if (_registered) return;
            _registered = true;
            try
            {
                DSStatusAsset.Init();
                if (AssetManager.status == null) return;

                if (AssetManager.status.get(DSStatusManager.STATUS_WEAKENED) == null)
                {
                    AssetManager.status.add(Make(DSStatusManager.STATUS_WEAKENED, "ui/Icons/iconSlowness",
                        ("multiplier_damage", -0.3f), ("multiplier_speed", -0.15f)));
                }
                if (AssetManager.status.get(DSStatusManager.STATUS_SLOW) == null)
                {
                    AssetManager.status.add(Make(DSStatusManager.STATUS_SLOW, "ui/Icons/iconSlowness",
                        ("multiplier_speed", -0.3f)));
                }
                if (AssetManager.status.get(DSStatusManager.STATUS_ROOTED) == null)
                {
                    AssetManager.status.add(MakeRootedAsset(DSStatusManager.STATUS_ROOTED));
                }
                // 束缚按系别派生：数值/标签与通用一致，附着图元样板阶段回落通用魂链，
                // 后续逐系别补专用图元。未带系别的旧路径仍挂通用 ds_rooted。
                foreach (Code.Realm.AbilityCodex.AbilitySeries series in Enum.GetValues(typeof(Code.Realm.AbilityCodex.AbilitySeries)))
                {
                    string rootedId = Code.Realm.AbilityCodex.RootedStatusResolver.Derive(series, DSStatusManager.STATUS_ROOTED);
                    if (AssetManager.status.get(rootedId) == null)
                    {
                        AssetManager.status.add(MakeRootedAsset(rootedId));
                    }
                }

                EnsureCostStatus("ds_cost_flesh", "ui/ability_icons/ds_ability_body_boost",
                    "status_title_ds_cost_flesh", "status_description_ds_cost_flesh",
                    ("multiplier_damage", -0.12f));
                EnsureCostStatus("ds_cost_flesh_deep", "ui/ability_icons/ds_ability_body_boost",
                    "status_title_ds_cost_flesh_deep", "status_description_ds_cost_flesh_deep",
                    ("multiplier_damage", -0.30f), ("multiplier_speed", -0.10f));
                EnsureCostStatus("ds_cost_mind", "otherAssets/iconAgeTrueGod",
                    "status_title_ds_cost_mind", "status_description_ds_cost_mind",
                    ("multiplier_damage", -0.18f));
                EnsureCostStatus("ds_cost_mind_deep", "otherAssets/iconAgeTrueGod",
                    "status_title_ds_cost_mind_deep", "status_description_ds_cost_mind_deep",
                    ("multiplier_damage", -0.40f), ("multiplier_speed", -0.15f));
                // 战斗状态补齐：396 条超能里 80.8% 用到 stunned/frozen/slowness/
                // burning/poisoned/rage/dodge/shield，而模组此前只注册了 weakened /
                // slow / ds_rooted 三个，其余 addStatusEffect 静默失败——技能只剩
                // 伤害数字，控制、增益全部空转。这里按"不存在才注册"补齐，不覆盖
                // 原版定义；只用 multiplier_damage / multiplier_speed / speed 三个
                // 已在本文件验证过的键，避免写进无效属性造成"看起来注册了"。
                EnsureCombatStatus("stunned", ("speed", -10000f), ("multiplier_speed", -0.30f));
                EnsureCombatStatus("frozen", ("speed", -10000f), ("multiplier_speed", -0.30f),
                    ("multiplier_damage", -0.15f));
                EnsureCombatStatus("slowness", ("multiplier_speed", -0.35f));
                EnsureCombatStatus("burning", ("multiplier_speed", -0.10f), ("multiplier_damage", -0.06f));
                EnsureCombatStatus("poisoned", ("multiplier_damage", -0.16f), ("multiplier_speed", -0.08f));
                EnsureCombatStatus("rage", ("multiplier_damage", 0.30f), ("multiplier_speed", 0.15f));
                EnsureCombatStatus("dodge", ("multiplier_speed", 0.12f));
                EnsureCombatStatus("shield", ("multiplier_damage", -0.30f));

                EnsureCostStatus("ds_cost_sense", "ui/Icons/iconSlowness",
                    "status_title_ds_cost_sense", "status_description_ds_cost_sense",
                    ("multiplier_speed", -0.18f));
                EnsureCostStatus("ds_cost_sense_deep", "ui/Icons/iconSlowness",
                    "status_title_ds_cost_sense_deep", "status_description_ds_cost_sense_deep",
                    ("multiplier_speed", -0.40f), ("multiplier_damage", -0.10f));

                DSDebug.Verbose("[GeneCultivation] 状态资产注册入口完成");
            }
            catch (System.Exception dsEx)
            {
                DSDebug.Warning($"[GeneCultivation] 状态资产注册异常: {dsEx.Message}");
            }
        }

        private static StatusAsset Make(string id, string icon,
            params (string key, float val)[] stats)
        {
            var a = new StatusAsset
            {
                id = id,
                duration = 10f,
                animated = false,
                path_icon = icon,
                can_be_cured = false,
                loop = true,
                scale = 1f
            };
            for (int i = 0; i < stats.Length; i++)
                a.base_stats[stats[i].key] = stats[i].val;
            return a;
        }

        private static void EnsureCostStatus(string id, string icon,
            string pLocaleTitle, string pLocaleDesc,
            params (string key, float val)[] stats)
        {
            if (AssetManager.status.get(id) != null) return;
            var a = Make(id, icon, stats);
            a.locale_id = pLocaleTitle;
            a.locale_description = pLocaleDesc;
            AssetManager.status.add(a);
        }

        /// <summary>战斗状态：只在资产缺失时注册，已有定义一律不碰。</summary>
        private static void EnsureCombatStatus(string pId, params (string key, float val)[] pStats)
        {
            if (AssetManager.status == null) return;
            if (AssetManager.status.get(pId) != null) return;
            var a = Make(pId, "ui/Icons/iconSlowness", pStats);
            a.can_be_cured = true;
            a.duration = 4f;
            AssetManager.status.add(a);
        }

        private static StatusAsset MakeRootedAsset(string pId)
        {
            var a = new StatusAsset
            {
                id = pId,
                duration = 3f,
                texture = null,
                animated = false,
                use_parent_rotation = false,
                loop = true,
                render_priority = 10,
                allow_timer_reset = true,
                can_be_cured = true,
                path_icon = null,
                locale_id = "status_title_ds_rooted",
                locale_description = "status_description_ds_rooted",
                scale = 1f
            };
            a.base_stats["speed"] = -10000f;
            a.base_stats["multiplier_speed"] = -0.3f;
            a.base_stats.addTag("immovable");
            a.base_stats.addTag("frozen_ai");
            a.base_stats.addTag("stop_idle_animation");
            // #407 不再复用原版结根（taking roots）帧书与图标；附着表现由 CombatStatusFx 贴自研魂链图元。
            a.sprite_list = null;
            // 面板小图复用自研魂链烘焙图元（无磁盘贴图路径），与身上附着精灵一致。
            a.cached_sprite = Code.Combat.Fx.CombatFxArt.DetailedSoulChain;
            return a;
        }
    }
}
