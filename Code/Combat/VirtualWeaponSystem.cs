using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.Realm;

namespace Code.Combat
{
    public static class VirtualWeaponSystem
    {
        public const string ENERGY_WEAPON_TRAIT = "ds_status_energy_weapon";

        public const float WEAPON_DAMAGE = 80f;
        public const float WEAPON_ARMOR_PENETRATION = 0.2f;



        public const string ENERGY_BLADE_PROJECTILE_ID = "ds_energy_blade_projectile";
        private const string WEAPON_ITEM_ID = "ds_energy_blade";

        private static bool _weaponInitialized = false;

        private static bool _projectileInitialized = false;
        private static bool _projectileFramesReady = false;

        private static bool _initialized = false;

        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;

            try
            {
                DSDebug.Verbose("[GeneCultivation] 虚拟武器系统初始化（伤害加成已合并到AbilityStatusPatch）");
                InitEnergyBladeProjectile();
                InitEnergyBladeWeapon();
                DSDebug.Verbose("[GeneCultivation] 虚拟武器系统初始化完成");
            }
            catch (Exception e)
            {
                DSDebug.Error($"[GeneCultivation] 虚拟武器系统初始化失败: {e.Message}\n{e.StackTrace}");
            }
        }

        private static void InitEnergyBladeProjectile()
        {
            if (_projectileInitialized) return;
            _projectileInitialized = true;

            try
            {
                ProjectileAsset asset = new ProjectileAsset();
                asset.id = ENERGY_BLADE_PROJECTILE_ID;
                asset.texture = "ds_energy_blade";
                asset.animation_speed = 12f;
                asset.speed = 25f;
                asset.speed_random = 3f;
                asset.scale_start = 0.04f;
                asset.scale_target = 0.12f;
                asset.draw_light_area = true;
                asset.draw_light_size = 0.12f;
                asset.trail_effect_enabled = false;
                asset.trail_effect_id = "";
                asset.trail_effect_scale = 0f;
                asset.trail_effect_timer = 0f;
                asset.end_effect = "";
                asset.end_effect_scale = 0f;
                asset.trigger_on_collision = true;
                asset.look_at_target = true;
                AssetManager.projectiles.add(asset);

                var projFrames = SpriteTextureLoader.getSpriteList("effects/projectiles/" + asset.texture);
                if (projFrames == null || projFrames.Length == 0)
                {
                    projFrames = Code.Combat.Fx.EnergyBladeArt.GetFrames();
                    if (projFrames != null && projFrames.Length > 0)
                    {
                        asset.frames = projFrames;
                        asset.animated = true;
                        DSDebug.Verbose($"[虚拟武器] 能量刃贴图缺失，改用程序化帧 frames={projFrames.Length}");
                    }
                }

                if (projFrames == null || projFrames.Length == 0)
                {
                    DSDebug.Verbose("[虚拟武器] 能量刃帧缺失，回退原版通用投射物帧");
                    projFrames = SpriteTextureLoader.getSpriteList("effects/projectiles/arrow");
                    if (projFrames != null && projFrames.Length > 0)
                    {
                        asset.frames = projFrames;
                        asset.animated = true;
                    }
                    else
                    {
                        DSDebug.Verbose("[虚拟武器] 回退帧也缺失，跳过投射物注册");
                        _projectileFramesReady = false;
                        return;
                    }
                }
                else
                {
                    asset.frames = projFrames;
                }
                _projectileFramesReady = projFrames.Length > 0;
                DSDebug.Verbose($"[虚拟武器] 能量刃投射物注册成功 frames={(_projectileFramesReady ? projFrames.Length.ToString() : "缺失")}");
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[虚拟武器] 能量刃投射物初始化失败: {e.Message}，使用延迟特效模拟远程攻击");
            }
        }

        private static void InitEnergyBladeWeapon()
        {
            if (_weaponInitialized) return;
            _weaponInitialized = true;
            try
            {
                if (AssetManager.items.get(WEAPON_ITEM_ID) != null) return;

                EquipmentAsset blade = new EquipmentAsset();
                blade.id = WEAPON_ITEM_ID;
                blade.equipment_type = EquipmentType.Weapon;
                blade.equipment_subtype = "sword";
                blade.attack_type = WeaponType.Range;
                blade.projectile = ENERGY_BLADE_PROJECTILE_ID;
                blade.path_slash_animation = "effects/slashes/slash_sword";
                blade.path_gameplay_sprite = "items/weapons/w_ds_energy_blade";
                blade.has_locales = false;
                blade.base_stats["damage"] = 6f;
                blade.base_stats["damage_range"] = 0.8f;
                blade.base_stats["range"] = 14f;
                blade.base_stats["projectiles"] = 1f;
                blade.base_stats["critical_chance"] = 0.1f;
                blade.base_stats["critical_damage_multiplier"] = 0.5f;
                AssetManager.items.add(blade);
                DSDebug.Verbose("[虚拟武器] 能量刃真实武器注册成功 " + WEAPON_ITEM_ID);
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[虚拟武器] 能量刃武器注册失败: {e.Message}");
            }
        }

        public static void EnsureEnergyWeapon(Actor actor)
        {
            try
            {
                if (actor == null || !actor.isAlive()) return;
                if (!HasVirtualEnergyWeapon(actor)) return;
                if (actor.equipment == null) return;
                if (!actor.equipment.weapon.isEmpty())
                {
                    var cur = actor.equipment.weapon.getItem();
                    if (cur != null && cur.getAsset() != null && cur.getAsset().id == WEAPON_ITEM_ID) return;
                    return;
                }
                if (actor.canUseItems())
                {
                    actor.createNewWeapon(WEAPON_ITEM_ID);
                    DSDebug.Verbose($"[虚拟武器] {actor.getName()} 装备能量刃");
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[虚拟武器] EnsureEnergyWeapon 异常: {e.Message}");
            }
        }

        public static bool HasVirtualEnergyWeapon(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return false;
            return actor.hasTrait(ENERGY_WEAPON_TRAIT);
        }

        public static float GetVirtualWeaponDamage(Actor attacker)
        {
            if (!HasVirtualEnergyWeapon(attacker)) return 0f;

            float baseDamage = WEAPON_DAMAGE;

            int tier = CultivationData.GetRealmTier(attacker);
            if (tier > 7)
            {
                baseDamage *= (1f + 0.15f * (tier - 7));
            }


            return baseDamage;
        }

        public static float GetVirtualWeaponArmorPenetration(Actor attacker)
        {
            if (!HasVirtualEnergyWeapon(attacker)) return 0f;

            float baseArmorPen = WEAPON_ARMOR_PENETRATION;

            try
            {
                float geBonus = Code.Core.GeneEnergyCalculator.GetDamageBonus(attacker);
                baseArmorPen += geBonus * 0.005f;
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] GetVirtualWeaponArmorPenetration 异常: " + dsEx.Message); }

            return Mathf.Min(0.5f, baseArmorPen);
        }

        public static void PlayWeaponAttackEffect(Actor attacker, Actor target)
        {
            try
            {
                if (attacker == null || target == null) return;
                if (!HasVirtualEnergyWeapon(attacker)) return;

                EnsureEnergyWeapon(attacker);

                OffhandWeaponSystem.EnsureEnergyBladeOffhand(attacker);

            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[GeneCultivation] 虚拟武器攻击特效播放失败: {e.Message}");
            }
        }

        private static float _nextBladeSweep;
        private static readonly List<Item> _bladeSweepBuf = new List<Item>(16);

        public static void DissolveEnergyBlade(Actor a)
        {
            try
            {
                if (a == null || a.equipment == null) return;
                ActorEquipmentSlot slot = a.equipment.weapon;
                if (slot == null || slot.isEmpty()) return;
                Item item = slot.getItem();
                if (item == null) return;
                EquipmentAsset asset = item.getAsset();
                if (asset == null || asset.id != WEAPON_ITEM_ID) return;
                slot.takeAwayItem();
                item.setShouldBeRemoved();
            }
            catch (Exception e) { DSDebug.Verbose("[虚拟武器] 收刃异常: " + e.Message); }
        }

        public static void SweepDroppedBlades(float pNow)
        {
            try
            {
                if (pNow < _nextBladeSweep) return;
                _nextBladeSweep = pNow + 10f;
                if (World.world == null || World.world.items == null) return;
                _bladeSweepBuf.Clear();
                foreach (Item it in World.world.items)
                {
                    if (it == null || it.shouldbe_removed) continue;
                    if (it.unit_has_it || it.city_has_it) continue;
                    EquipmentAsset asset = it.getAsset();
                    if (asset == null || asset.id != WEAPON_ITEM_ID) continue;
                    _bladeSweepBuf.Add(it);
                }
                for (int i = 0; i < _bladeSweepBuf.Count; i++)
                {
                    try { _bladeSweepBuf[i].setShouldBeRemoved(); } catch { }
                }
            }
            catch (Exception e) { DSDebug.Verbose("[虚拟武器] 残留清理异常: " + e.Message); }
        }
    }

    [HarmonyPatch(typeof(Actor), "die")]
    internal static class EnergyBladeDeathPatch
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        private static void Prefix(Actor __instance)
        {
            try { VirtualWeaponSystem.DissolveEnergyBlade(__instance); } catch { }
        }
    }
}
