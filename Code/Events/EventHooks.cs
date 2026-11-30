
using System;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using UnityEngine;
using Code.Combat;
using Code.Dimension;
using Code.Disaster;
using Code.Realm;
using Code.Sect;

namespace Code.Events
{
    public static class EventHooks
    {
        private static readonly HashSet<long> _hookedActors = new HashSet<long>();

        public static int HookedActorCount => _hookedActors.Count;

        private static bool _worldLoadedHooked = false;

        private const float TURB_PER_KILL = 2f;
        private const float TURB_PER_MASS_KILL = 5f;
        private const int MASS_KILL_THRESHOLD = 5;

        private static readonly Dictionary<(Type, string), System.Reflection.FieldInfo> _fieldCache =
            new Dictionary<(Type, string), System.Reflection.FieldInfo>();

        private static T GetPrivateField<T>(object obj, string fieldName) where T : class
        {
            try
            {
                if (obj == null) return null;
                Type type = obj.GetType();
                System.Reflection.FieldInfo field;
                if (!_fieldCache.TryGetValue((type, fieldName), out field))
                {
                    field = type.GetField(fieldName,
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
                    _fieldCache[(type, fieldName)] = field;
                }
                if (field == null) return null;
                return field.GetValue(obj) as T;
            }
            catch
            {
                return null;
            }
        }

        public static void Init()
        {
            RegisterLifecycleCallbacks();

            if (_worldLoadedHooked) return;

            try
            {
                var worldLoadedField = typeof(MapBox).GetField("on_world_loaded",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
                if (worldLoadedField != null)
                {
                    var handler = (System.Action)worldLoadedField.GetValue(null);
                    handler += OnWorldLoaded;
                    worldLoadedField.SetValue(null, handler);
                    _worldLoadedHooked = true;
                    DSDebug.Verbose("事件钩子已初始化（on_death监听已挂载，反射方式）");
                }
                else
                {
                    DSDebug.Warning("未找到on_world_loaded字段，事件钩子初始化失败");
                }
            }
            catch (System.Exception e)
            {
                DSDebug.Warning("事件钩子初始化失败: " + e.Message);
            }
        }

        private static bool _lifecycleRegistered;

        private static void RegisterLifecycleCallbacks()
        {
            if (_lifecycleRegistered) return;
            _lifecycleRegistered = true;

            LifecycleRegistry.RegisterWorldLoaded("annual.reset_year_tracker",
                () => Code.Core.AnnualTickManager.ResetYearTracker());
            LifecycleRegistry.RegisterWorldLoaded("flight.rebuild_registry",
                () => Code.Realm.HighTierFlight.RebuildRegistry());
            LifecycleRegistry.RegisterWorldLoaded("title.invalidate_display_names",
                () => Code.Realm.TitleSuffixManager.InvalidateAllDisplayNames());
            LifecycleRegistry.RegisterWorldLoaded("genome.clear_caches",
                () => Code.Realm.Genome.GenomeEffects.ClearAllCaches());
            LifecycleRegistry.RegisterWorldLoaded("stats.reset",
                () => Code.Core.DSGlobalStats.Reset());
            LifecycleRegistry.RegisterWorldLoaded("data.clear_runtime_caches",
                () => Code.Data.CultivationData.ClearRuntimeCaches());

            LifecycleRegistry.RegisterActorDeath("static_dict.purge", actor =>
            {
                if (Code.Core.GeneCultivationConfig.EnableDeathImmediateCleanup)
                    Code.Core.StaticDictionaryCleaner.PurgeOnActorDeath(actor);
            });
            LifecycleRegistry.RegisterActorDeath("annual.unregister_cultivator",
                actor => Code.Core.AnnualTickManager.UnregisterCultivator(actor));
            LifecycleRegistry.RegisterActorDeath("flight.unregister",
                actor => Code.Realm.HighTierFlight.Unregister(actor));
            LifecycleRegistry.RegisterActorDeath("title.invalidate_display_name",
                actor => Code.Realm.TitleSuffixManager.InvalidateDisplayName(actor));
            LifecycleRegistry.RegisterActorDeath("faith.death_settlement",
                actor => Code.Realm.VanillaIntegration.DeathSettlement(actor));
            LifecycleRegistry.RegisterActorDeath("fx.actor_detach",
                actor => Code.Combat.Fx.CombatFxDirector.ReleaseActorFx(actor));
            LifecycleRegistry.RegisterActorDeath("fx.death_burst",
                actor => Code.Combat.Fx.CombatFxDirector.DeathBurst(actor));
        }

        private static void OnWorldLoaded()
        {
            _hookedActors.Clear();
            DSDebug.FlushBreadNow();
            if (World.world == null || World.world.units == null) return;

            Code.Sect.SectManager.Init();
            Code.Disaster.DisasterManager.Init();
            Code.Dimension.DimensionRealmManager.Init();
                        Code.Combat.VirtualWeaponSystem.Init();
            LifecycleRegistry.RunWorldLoaded();

            int count = 0;
            foreach (var actor in World.world.units.units_only_alive)
            {
                if (actor != null && HookActorDeath(actor))
                    count++;
            }
            DSDebug.Verbose(string.Format("[GeneCultivation] 世界加载完成，已为{0}个单位注册死亡回调", count));
        }

        public static bool HookActorDeath(Actor actor)
        {
            if (actor == null) return false;

            long id;
            try
            {
                id = actor.getID();
            }
            catch (System.Exception)
            {
                return false;
            }

            if (_hookedActors.Contains(id))
                return false;

            actor.callbacks_on_death += OnActorDeath;
            _hookedActors.Add(id);
            return true;
        }

        private static void OnActorDeath(Actor deadActor)
        {
            long perfT0 = Code.Core.PerfMeter.Begin();
            try { OnActorDeathCore(deadActor); }
            finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.DeathHook, perfT0); }
        }

        private static void OnActorDeathCore(Actor deadActor)
        {
            if (deadActor == null) return;

            LifecycleRegistry.RunActorDeath(deadActor);

        try { Code.Realm.TrueGodManager.EnshrineOnDeath(deadActor); }
        catch (System.Exception dsEx) { DSDebug.Verbose("[GeneCultivation] 死亡自动入圣所异常: " + dsEx.Message); }

            try
            {
                if (Code.Realm.TrueGodManager.IsSanctuaryBorn(deadActor))
                {
                    string deadName = deadActor.getName();
                    if (Code.Realm.TrueGodManager.HasSanctuaryRecord(deadName))
                    {
                        Code.Core.DSNotificationManager.NotifyInfo(deadName + " 陨落，魂归圣所——日后仍可再度降临");
                    }
                }
            }
            catch (System.Exception ex) { DSDebug.Verbose("[GeneCultivation] 圣所派遣死亡回归提示失败: " + ex.Message); }

            try { Code.Realm.RealmJudge.MarkTierCacheDirty(); } catch (System.Exception ex) { DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }

            deadActor.callbacks_on_death -= OnActorDeath;

            try { _hookedActors.Remove(deadActor.getID()); } catch (System.Exception ex) { DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }

            bool isPhoenixRebirth = false;
            try { isPhoenixRebirth = deadActor.hasTrait("fenix_born"); } catch (System.Exception ex) { DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }
            if (!isPhoenixRebirth)
            {
                try { Code.Sect.SectManager.OnLeaderDied(deadActor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] OnActorDeath 异常: " + dsEx.Message); }
            }

            BaseSimObject attackerObj = GetPrivateField<BaseSimObject>(deadActor, "attackedBy");
            if (attackerObj == null) return;

            Actor attacker = GetPrivateField<Actor>(attackerObj, "a");
            if (attacker == null || !attacker.isAlive()) return;

            float turbGain = TURB_PER_KILL;

            int attackerTier = CultivationData.GetRealmTier(attacker);
            int deadTier = CultivationData.GetRealmTier(deadActor);
            if (attackerTier > 0 && deadTier > 0)
            {
                turbGain *= 2f;
                if (attackerTier > deadTier)
                    turbGain += (attackerTier - deadTier) * 0.5f;
            }

            int killCount = CultivationData.GetCooldown(attacker, "annual_kills");
            killCount++;
            CultivationData.SetCooldown(attacker, "annual_kills", killCount);

            if (killCount >= MASS_KILL_THRESHOLD)
            {
                turbGain += TURB_PER_MASS_KILL;
            }

            if (attackerTier > 0)
            {
                try { CultivationData.AddGeneCombatKill(attacker); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] OnActorDeath 异常: " + dsEx.Message); }
            }

            try { CultivationData.AddKill(attacker); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] OnActorDeath 异常: " + dsEx.Message); }
            if (attackerTier > 0)
            {
                try { CultivationData.AddAbilityKill(attacker); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] OnActorDeath 异常: " + dsEx.Message); }
            }

            EnergyTurbulenceCalculator.AddExternalTurbulence(attacker, turbGain);

            if (AnnualTickManager.PerformanceDiagnosticsEnabled)
            {
                DSDebug.Verbose(string.Format("[GeneCultivation] {0} 击杀 {1}，增加失控指数 {2:F1}",
                    attacker.getName(), deadActor.getName(), turbGain));
            }
        }

        public static void OnAnnualTick()
        {
            int totalKills = 0;
            int warThreshold = 20;

            foreach (long id in GetActiveCultivatorIds())
            {
                Actor actor = FindActorById(id);
                if (actor == null) continue;
                int kills = CultivationData.GetCooldown(actor, "annual_kills");
                totalKills += kills;
                CultivationData.SetCooldown(actor, "annual_kills", 0);
            }

            if (totalKills >= warThreshold)
            {
                float warTurb = (totalKills - warThreshold) * 0.1f;
                warTurb = Mathf.Min(warTurb, 10f);

                foreach (long id in GetActiveCultivatorIds())
                {
                    Actor actor = FindActorById(id);
                    if (actor != null)
                    {
                        EnergyTurbulenceCalculator.AddExternalTurbulence(actor, warTurb);
                    }
                }

                if (AnnualTickManager.PerformanceDiagnosticsEnabled)
                {
                    DSDebug.Verbose(string.Format("[GeneCultivation] 战乱失控指数: 全局击杀{0}，所有超能者+{1:F1}失控指数", totalKills, warTurb));
                }
            }

            ApplyTerrainDestructionTurbulence();
        }

        private static void ApplyTerrainDestructionTurbulence()
        {
            if (World.world == null) return;

            int disasterCount = 0;
            try
            {
                var worldType = World.world.GetType();
                string[] disasterFields = { "meteor_count", "disaster_count", "tornado_count", "earthquake_count", "active_disasters" };
                foreach (string fieldName in disasterFields)
                {
                    var field = worldType.GetField(fieldName,
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                    if (field != null)
                    {
                        object val = field.GetValue(World.world);
                        if (val is int) disasterCount += (int)val;
                        else if (val is System.Collections.ICollection) disasterCount += ((System.Collections.ICollection)val).Count;
                    }
                }
            }
            catch (Exception e)
            {
                if (AnnualTickManager.PerformanceDiagnosticsEnabled)
                    DSDebug.Verbose("地形统计异常: " + e.Message);
            }

            if (disasterCount >= 2)
            {
                float terrainTurb = disasterCount * 0.5f;
                terrainTurb = Mathf.Min(terrainTurb, 5f);

                foreach (long id in GetActiveCultivatorIds())
                {
                    Actor actor = FindActorById(id);
                    if (actor != null)
                    {
                        EnergyTurbulenceCalculator.AddExternalTurbulence(actor, terrainTurb);
                    }
                }

                if (AnnualTickManager.PerformanceDiagnosticsEnabled)
                {
                    DSDebug.Verbose(string.Format("[GeneCultivation] 地形破坏失控指数: {0}个灾难事件，所有超能者+{1:F1}失控指数", disasterCount, terrainTurb));
                }
            }
        }

        public static void CheckAndHookNewActors()
        {
            if (World.world == null || World.world.units == null) return;

            int newCount = 0;
            foreach (var actor in World.world.units.units_only_alive)
            {
                try
                {
                    if (actor != null && HookActorDeath(actor))
                        newCount++;
                }
                catch (System.Exception)
                {
                }
            }

            if (newCount > 0 && AnnualTickManager.PerformanceDiagnosticsEnabled)
            {
                DSDebug.Verbose(string.Format("[GeneCultivation] 补充注册{0}个新单位的死亡回调", newCount));
            }
        }

        private static List<long> GetActiveCultivatorIds()
        {
            var field = typeof(AnnualTickManager).GetField("_activeCultivatorIds",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
            if (field != null)
                return field.GetValue(null) as List<long> ?? new List<long>();
            return new List<long>();
        }

        private static Actor FindActorById(long id) { return SystemManagerExtensions.FindActorById(id); }
    }
}



