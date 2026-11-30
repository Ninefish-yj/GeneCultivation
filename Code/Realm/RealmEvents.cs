
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using Code.Core;
using Code.Data;
using Code.Traits;
using Code.UI;
using Code.Combat.Fx;

namespace Code.Realm
{
    public enum RealmEventType
    {
        Breakthrough,
        RuleBacklash,
        HeavenVision,
        DivineRevelation,
        WorldAnomaly
    }

    public class RealmEvent
    {
        public int RequiredTier;
        public RealmEventType Type;
        public string Id;
        public string Name;
        public string Description;
        public float Damage;
        public float EnergyBonus;
        public bool IsGlobal;
    }

    public static class RealmEvents
    {
        private static readonly Dictionary<int, List<RealmEvent>> _eventsByTier = new Dictionary<int, List<RealmEvent>>();
        private static readonly List<RealmEvent> _activeEvents = new List<RealmEvent>();
        private static bool _initialized = false;

        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;

            RegisterEvent(new RealmEvent
            {
                RequiredTier = 8,
                Type = RealmEventType.RuleBacklash,
                Id = "ds_event_law_tribulation",
                Name = UILocalization.Get("event_rule_backlash"),
                Description = UILocalization.Get("event_rule_backlash_desc"),
                Damage = 500f,
                EnergyBonus = 10000f,
                IsGlobal = false
            });

            RegisterEvent(new RealmEvent
            {
                RequiredTier = 10,
                Type = RealmEventType.WorldAnomaly,
                Id = "ds_event_space_tear",
                Name = UILocalization.Get("event_space_tear"),
                Description = UILocalization.Get("event_space_tear_desc"),
                Damage = 200f,
                EnergyBonus = 30000f,
                IsGlobal = false
            });

            RegisterEvent(new RealmEvent
            {
                RequiredTier = 11,
                Type = RealmEventType.DivineRevelation,
                Id = "ds_event_sanctuary_global",
                Name = UILocalization.Get("event_apotheosis_descend"),
                Description = UILocalization.Get("event_apotheosis_descend_desc"),
                Damage = 0f,
                EnergyBonus = 50000f,
                IsGlobal = true
            });

            RegisterEvent(new RealmEvent
            {
                RequiredTier = 12,
                Type = RealmEventType.RuleBacklash,
                Id = "ds_event_gene_tribulation",
                Name = UILocalization.Get("event_gene_tribulation"),
                Description = UILocalization.Get("event_gene_tribulation_desc"),
                Damage = 2000f,
                EnergyBonus = 100000f,
                IsGlobal = true
            });

            RegisterEvent(new RealmEvent
            {
                RequiredTier = 13,
                Type = RealmEventType.DivineRevelation,
                Id = "ds_event_zhenshen",
                Name = UILocalization.Get("event_truegod_descend"),
                Description = UILocalization.Get("event_truegod_descend_desc"),
                Damage = 0f,
                EnergyBonus = 500000f,
                IsGlobal = true
            });

            DSDebug.Verbose("境界专属事件初始化完成，共" + _eventsByTier.Count + "个境界有事件");
        }

        private static void RegisterEvent(RealmEvent realmEvent)
        {
            if (!_eventsByTier.ContainsKey(realmEvent.RequiredTier))
                _eventsByTier[realmEvent.RequiredTier] = new List<RealmEvent>();

            _eventsByTier[realmEvent.RequiredTier].Add(realmEvent);
        }

        public static void OnBreakthrough(Actor actor, int newTier)
        {
            if (actor == null || !actor.isAlive()) return;

            if (newTier >= 11 && newTier <= 13)
            {
                try { Code.Realm.TrueGodManager.AutoEnshrineGod(actor); }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 自动入池异常: " + dsEx.Message); }
            }

            if (!_eventsByTier.ContainsKey(newTier)) return;

            foreach (var evt in _eventsByTier[newTier])
            {
                TriggerEvent(actor, evt);
            }
        }

        private static void SafeDealDamage(Actor actor, float damage)
        {
            if (actor == null || !actor.isAlive() || damage <= 0f) return;
            try
            {
                MethodInfo getHitMethod = typeof(Actor).GetMethod("getHit",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                    null,
                    new Type[] { typeof(float), typeof(bool), typeof(int), typeof(BaseSimObject), typeof(bool), typeof(bool), typeof(bool) },
                    null);

                if (getHitMethod != null)
                {
                    getHitMethod.Invoke(actor, new object[] { damage, false, 0, null, false, false, false });
                    return;
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[境界事件] 反射调用getHit失败: " + e.Message);
            }

            try
            {
                int currentHp = actor.getHealth();
                actor.setHealth(currentHp - (int)damage);
                return;
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[境界事件] 直接修改生命值失败: " + e.Message);
            }
        }

        private static void TriggerEvent(Actor actor, RealmEvent evt)
        {
            string eventTitle = evt.Name;
            string eventDesc;

            if (evt.Type == RealmEventType.WorldAnomaly)
            {
                eventDesc = string.Format("{0}引发了{1}。{2}", Code.Realm.TitleSuffixManager.GetBaseName(actor), evt.Name, evt.Description);
            }
            else
            {
                eventDesc = string.Format(UILocalization.Get("event_breakthrough"),
                    TitleSuffixManager.ExtractBaseName(actor.getName()), evt.RequiredTier,
                    UILocalization.Get($"Divine_{evt.RequiredTier}_breakthrough"));
            }

            DSEventManager.RecordEvent(
                evt.Type == RealmEventType.RuleBacklash ? DSEventType.RuleBacklash :
                evt.Type == RealmEventType.WorldAnomaly ? DSEventType.Disaster :
                evt.IsGlobal ? DSEventType.Divine : DSEventType.Breakthrough,
                eventTitle,
                eventDesc,
                Code.Realm.TitleSuffixManager.GetBaseName(actor),
                ActorDataAccessor.GetData(actor).id, evt.RequiredTier, actor);

            if (evt.Damage > 0f)
            {
                SafeDealDamage(actor, evt.Damage);

                if (!actor.isAlive())
                {
                    DSEventManager.RecordEvent(
                        DSEventType.Warning,
                        UILocalization.Get("event_gene_collapse"),
                        string.Format(UILocalization.Get("event_backfire"), Code.Realm.TitleSuffixManager.GetBaseName(actor), evt.Name),
                        Code.Realm.TitleSuffixManager.GetBaseName(actor),
                        ActorDataAccessor.GetData(actor).id, 0, actor);
                    return;
                }
            }

            if (evt.EnergyBonus > 0f)
            {
                float currentEnergy = CultivationData.GetEnergy(actor);
                CultivationData.SetEnergy(actor, currentEnergy + evt.EnergyBonus);
            }

            if (evt.IsGlobal)
            {
                ApplyGlobalEventEffect(actor, evt);
            }

            if (evt.IsGlobal && evt.RequiredTier >= 11)
            {
                try { SpawnLandfallPhenomenon(actor, evt.RequiredTier); }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[天地异象] " + dsEx.Message); }
            }

            ApplySpecialEventEffect(actor, evt);

            _activeEvents.Add(evt);
        }


        private static void SpawnLandfallPhenomenon(Actor actor, int tier)
        {
            if (World.world == null || actor == null) return;
            int count = tier >= 13 ? 6 : tier >= 12 ? 3 : 1;
            Vector2 basePos = actor.current_position;
            for (int i = 0; i < count; i++)
            {
                Vector2 target = FindSeaFallTarget(basePos, tier);
                CombatFxDirector.Schedule(i * 0.4f, () => LandfallMeteor(target));
            }
        }

        private static Vector2 FindSeaFallTarget(Vector2 basePos, int tier)
        {
            try
            {
                int maxR = tier >= 13 ? 26 : tier >= 12 ? 20 : 14;
                for (int attempt = 0; attempt < 10; attempt++)
                {
                    float ang = UnityEngine.Random.value * Mathf.PI * 2f;
                    float r = 8f + UnityEngine.Random.value * (maxR - 8f);
                    Vector2 p = basePos + new Vector2(Mathf.Cos(ang) * r, Mathf.Sin(ang) * r);
                    WorldTile t = World.world.GetTileSimple((int)p.x, (int)p.y);
                    if (t != null && t.Type != null && t.Type.liquid) return p;
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return basePos;
        }

        private static void LandfallMeteor(Vector2 target)
        {
            try
            {
                if (CombatFxArt.Burst == null || CombatFxArt.Shocks == null || CombatFxArt.Rings == null) return;
                if (World.world == null || World.world.GetTileSimple((int)target.x, (int)target.y) == null) return;

                Vector2 start = new Vector2(target.x, target.y + 7f);
                float dur = 0.45f;
                Vector2 vel = (target - start) / dur;
                Color fire0 = new Color(1f, 0.55f, 0.15f);
                Color fire1 = new Color(1f, 0.25f, 0.05f);
                Color fire2 = new Color(0.9f, 0.1f, 0.02f);

                var meteor = CombatFxCore.Spawn(new[] { CombatFxArt.Burst }, start, 1f / 21f, dur + 0.25f, FxLayer.Top, 40);
                if (meteor != null)
                {
                    meteor.Sized(1.1f, 0.55f);
                    meteor.Moving(vel, 0f, 0f, 9.8f);
                    meteor.Color(fire0, fire1, fire2);
                    meteor.Spin = 220f;
                }


                CombatFxDirector.Schedule(dur, () =>
                {
                    try { LandfallImpact(target); }
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[陨石撞击] " + dsEx.Message); }
                });
            }
            catch (System.Exception dsEx)
            {
                Code.Core.DSDebug.Verbose("[陨石坠落] " + dsEx.Message);
            }
        }

        private static void LandfallImpact(Vector2 target)
        {
            try
            {
                if (World.world == null || World.world.GetTileSimple((int)target.x, (int)target.y) == null) return;
                Color fire1 = new Color(1f, 0.25f, 0.05f);
                Color fire2 = new Color(0.9f, 0.1f, 0.02f);

                Code.Realm.RealmWorldFx.BigSceneFxAt(target, 10f, false);

                var ring = CombatFxCore.Spawn(CombatFxArt.Shocks, target, 1f / 64f, 0.55f, FxLayer.Top, 50);
                if (ring != null)
                {
                    ring.Sized(0.8f, 5.5f);
                    ring.Color(fire1, fire2, new Color(0.3f, 0f, 0f, 0f));
                    ring.Spin = 15f;
                }
                var debris = CombatFxCore.Spawn(CombatFxArt.Debris, target, 1f / 16f, 0.6f, FxLayer.Top, 42);
                if (debris != null)
                {
                    debris.Sized(0.4f, 0.05f);
                    debris.Moving(new Vector2((UnityEngine.Random.value - 0.5f) * 8f, 3.5f), 0f, 1.5f, 9.8f);
                    debris.Color(fire1, fire2);
                }


                Code.Realm.RealmWorldFx.ReshapeLandAt(target, 6);
            }
            catch (System.Exception dsEx)
            {
                Code.Core.DSDebug.Verbose("[陨石撞击] " + dsEx.Message);
            }
        }

        private static void ApplyGlobalEventEffect(Actor actor, RealmEvent evt)
        {
            if (World.world == null || World.world.units == null) return;

            int affectedCount = 0;
            switch (evt.Id)
            {
                case "ds_event_sanctuary_global":
                    foreach (var unit in World.world.units.units_only_alive)
                    {
                        if (unit == null || !unit.isAlive()) continue;
                        int tier = CultivationData.GetRealmTier(unit);
                        if (tier > 0)
                        {
                            unit.addTrait("blessed", false);
                            float energy = CultivationData.GetEnergy(unit);
                            CultivationData.SetEnergy(unit, energy + 1000f);
                            affectedCount++;
                        }
                    }
                    DSDebug.Verbose($"[GeneCultivation]  超神级降临全局效果：{affectedCount}个超能者获得能量洗礼");
                    break;

                case "ds_event_gene_tribulation":
                    foreach (var unit in World.world.units.units_only_alive)
                    {
                        if (unit == null || !unit.isAlive()) continue;
                        int tier = CultivationData.GetRealmTier(unit);
                        if (tier > 0 && unit != actor)
                        {
                            SafeDealDamage(unit, 100f);
                            affectedCount++;
                        }
                    }
                    DSDebug.Verbose($"[GeneCultivation]  维度风暴全局效果：{affectedCount}个超能者受到风暴余波");
                    break;

                case "ds_event_zhenshen":
                    foreach (var unit in World.world.units.units_only_alive)
                    {
                        if (unit == null || !unit.isAlive()) continue;
                        int tier = CultivationData.GetRealmTier(unit);
                        if (tier > 0)
                        {
                            float energy = CultivationData.GetEnergy(unit);
                            CultivationData.SetEnergy(unit, energy + 5000f);
                            unit.addTrait("blessed", false);
                            affectedCount++;
                        }
                    }
                    DSDebug.Verbose($"[GeneCultivation]  真神降世全局效果：{affectedCount}个超能者获得能量恩赐！");
                    break;
            }
        }

        private static void ApplySpecialEventEffect(Actor actor, RealmEvent evt)
        {
            switch (evt.Id)
            {
                case "ds_event_space_tear":
                    Disaster.DisasterManager.SpawnDebugRift(actor.current_position.x, actor.current_position.y);

                    try
                    {
                        Code.Realm.RealmWorldFx.BigSceneFxAt(actor.current_position, 7f, false);
                    }
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[空间撕裂演出] " + dsEx.Message); }
                    break;

                case "ds_event_law_tribulation":
                    actor.addTrait("immune", false);
                    break;

                case "ds_event_zhenshen":
                    actor.addTrait("immortal", false);
                    break;
            }
        }

        public static void OnAnnualTick()
        {
            if (_activeEvents.Count > 10)
            {
                _activeEvents.RemoveRange(0, _activeEvents.Count - 10);
            }
        }
    }
}







