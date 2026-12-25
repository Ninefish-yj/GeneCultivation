
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using Code.Core;
using Code.Data;
using Code.Traits;
using Code.UI;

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
                catch (System.Exception dsEx) { Code.Core.Safe.Report("RealmEvents", dsEx); }
                // 维度空间 v2：11/12/13 阶突破到档时自动开辟/升档该单位的次级空间（雏形→投影→固化），并播主世界奇观。
                try { Code.Dimension.DimensionRealmManager.OnActorBreakthrough(actor, newTier); }
                catch (System.Exception dsEx) { Code.Core.Safe.Report("RealmEvents", dsEx); }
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
            { Code.Core.Safe.Report("RealmEvents", e); }

            try
            {
                int currentHp = actor.getHealth();
                actor.setHealth(currentHp - (int)damage);
                return;
            }
            catch (Exception e)
            { Code.Core.Safe.Report("RealmEvents", e); }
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

            ApplySpecialEventEffect(actor, evt);

            _activeEvents.Add(evt);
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







