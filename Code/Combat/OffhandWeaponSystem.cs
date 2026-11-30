
using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
using Code.Core;

namespace Code.Combat
{
    public static class OffhandWeaponSystem
    {
        public const string OFFHAND_ENERGY_BLADE_ID = "ds_energy_blade";

        public const float OFFHAND_ENERGY_BLADE_BONUS = 4f;

        private static readonly Dictionary<string, string> _offhandByKey = new Dictionary<string, string>();

        private static int _currentSeed = int.MinValue;

        private static bool _saveLoaded = false;

        private static float _cleanupTimer = 0f;

        private static string SaveRoot => Path.Combine(Application.persistentDataPath, "GeneCultivation");

        private static string SaveFile => Path.Combine(SaveRoot, "offhand.json");

        private static readonly Dictionary<(int, long), string> _keyCache = new Dictionary<(int, long), string>();

        private static string Key(Actor actor)
        {
            int seed = MapBox.current_world_seed_id;
            long id = actor.getID();
            string cached;
            if (_keyCache.TryGetValue((seed, id), out cached)) return cached;
            cached = seed + "_" + id;
            if (_keyCache.Count >= 8192) _keyCache.Clear();
            _keyCache[(seed, id)] = cached;
            return cached;
        }

        private static void EnsureCurrentWorld()
        {
            if (_currentSeed != MapBox.current_world_seed_id)
            {
                _offhandByKey.Clear();
                _keyCache.Clear();
                _currentSeed = MapBox.current_world_seed_id;
                _saveLoaded = false;
            }
            if (!_saveLoaded)
            {
                LoadAll();
                _saveLoaded = true;
            }
        }

        public static bool HasOffhand(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return false;
            try
            {
                EnsureCurrentWorld();
                return _offhandByKey.ContainsKey(Key(actor));
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[副手武器] HasOffhand 异常: " + e.Message);
                return false;
            }
        }

        public static string GetOffhandAssetId(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return null;
            try
            {
                EnsureCurrentWorld();
                string id;
                if (_offhandByKey.TryGetValue(Key(actor), out id)) return id;
                return null;
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[副手武器] GetOffhandAssetId 异常: " + e.Message);
                return null;
            }
        }

        public static EquipmentAsset GetOffhandAsset(Actor actor)
        {
            string id = GetOffhandAssetId(actor);
            if (string.IsNullOrEmpty(id)) return null;
            try { return AssetManager.items.get(id) as EquipmentAsset; }
            catch { return null; }
        }

        public static void SetOffhand(Actor actor, string itemAssetId)
        {
            if (actor == null || !actor.isAlive() || string.IsNullOrEmpty(itemAssetId)) return;
            try
            {
                EnsureCurrentWorld();
                _offhandByKey[Key(actor)] = itemAssetId;
                SaveAll();
                DSDebug.Verbose($"[副手武器] {actor.getName()} 副手装备 {itemAssetId}");
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[副手武器] SetOffhand 异常: " + e.Message);
            }
        }

        public static void ClearOffhand(Actor actor)
        {
            if (actor == null) return;
            try
            {
                EnsureCurrentWorld();
                if (_offhandByKey.Remove(Key(actor)))
                {
                    SaveAll();
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[副手武器] ClearOffhand 异常: " + e.Message);
            }
        }

        public static void EnsureEnergyBladeOffhand(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;
            try
            {
                if (!VirtualWeaponSystem.HasVirtualEnergyWeapon(actor)) return;
                if (actor.equipment != null && !actor.equipment.weapon.isEmpty())
                {
                    var mainWeapon = actor.equipment.weapon.getItem();
                    if (mainWeapon != null && mainWeapon.getAsset() != null &&
                        mainWeapon.getAsset().id == OFFHAND_ENERGY_BLADE_ID) return;
                }
                if (HasOffhand(actor)) return;
                SetOffhand(actor, OFFHAND_ENERGY_BLADE_ID);
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[副手武器] EnsureEnergyBladeOffhand 异常: " + e.Message);
            }
        }

        public static float GetOffhandBonusDamage(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return 0f;
            try
            {
                string id = GetOffhandAssetId(actor);
                if (id == OFFHAND_ENERGY_BLADE_ID) return OFFHAND_ENERGY_BLADE_BONUS;
                return 0f;
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[副手武器] GetOffhandBonusDamage 异常: " + e.Message);
                return 0f;
            }
        }

        public static void TryFireOffhand(Actor attacker, BaseSimObject target)
        {
            try
            {
                if (attacker == null || target == null || !attacker.isAlive()) return;
                if (GetOffhandAssetId(attacker) != OFFHAND_ENERGY_BLADE_ID) return;
                if (World.world == null || World.world.projectiles == null) return;

                Vector2 toTarget = (Vector2)target.current_position - (Vector2)attacker.current_position;
                Vector2 side = toTarget.sqrMagnitude > 0.0001f
                    ? Vector2.Perpendicular(toTarget.normalized) * 0.22f
                    : new Vector2(0.22f, 0f);

                Vector3 launchPos = new Vector3(
                    attacker.current_position.x + side.x,
                    attacker.current_position.y + side.y,
                    0f);
                Vector2 targetPos = new Vector2(target.current_position.x, target.current_position.y);
                float targetZ = 0f;
                if (target.isInAir()) targetZ = target.getHeight();
                float startPosZ = Mathf.Min(0.35f, 0.6f * attacker.getScaleMod());

                World.world.projectiles.spawn(
                    attacker, target, VirtualWeaponSystem.ENERGY_BLADE_PROJECTILE_ID,
                    launchPos, targetPos, targetZ, startPosZ, null, attacker.kingdom);

                DSDebug.Verbose($"[副手武器] {attacker.getName()} 副手能量刃独立开火");
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[副手武器] TryFireOffhand 异常: " + e.Message);
            }
        }

        public static void UpdateCleanup(float deltaTime)
        {
            try
            {
                EnsureCurrentWorld();
                if (_offhandByKey.Count == 0) return;
                _cleanupTimer += deltaTime;
                if (_cleanupTimer < 60f) return;
                _cleanupTimer = 0f;

                if (World.world == null || World.world.units == null) return;
                HashSet<long> aliveIds = new HashSet<long>();
                foreach (var unit in World.world.units)
                {
                    if (unit != null && unit.isAlive()) aliveIds.Add(unit.getID());
                }
                bool changed = false;
                List<string> staleKeys = null;
                string seedPrefix = MapBox.current_world_seed_id + "_";
                foreach (var kv in _offhandByKey)
                {
                    if (!kv.Key.StartsWith(seedPrefix, StringComparison.Ordinal)) continue;
                    long actorId;
                    if (!long.TryParse(kv.Key.Substring(seedPrefix.Length), out actorId)) continue;
                    if (!aliveIds.Contains(actorId))
                    {
                        if (staleKeys == null) staleKeys = new List<string>();
                        staleKeys.Add(kv.Key);
                        changed = true;
                    }
                }
                if (staleKeys != null)
                {
                    foreach (var k in staleKeys) _offhandByKey.Remove(k);
                }
                if (changed) SaveAll();
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[副手武器] UpdateCleanup 异常: " + e.Message);
            }
        }


        private static void SaveAll()
        {
            try
            {
                if (!Directory.Exists(SaveRoot)) Directory.CreateDirectory(SaveRoot);
                string json = JsonConvert.SerializeObject(_offhandByKey);
                File.WriteAllText(SaveFile, json);
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[副手武器] 存档失败: " + e.Message);
            }
        }

        private static void LoadAll()
        {
            try
            {
                if (!File.Exists(SaveFile)) return;
                string json = File.ReadAllText(SaveFile);
                var loaded = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
                if (loaded == null) return;
                foreach (var kv in loaded)
                {
                    if (kv.Key.StartsWith(MapBox.current_world_seed_id + "_", StringComparison.Ordinal))
                    {
                        _offhandByKey[kv.Key] = kv.Value;
                    }
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[副手武器] 读档失败: " + e.Message);
            }
        }
    }
}
