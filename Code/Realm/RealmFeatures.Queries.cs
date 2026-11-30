
using System;
using UnityEngine;
using Code.Core;
using Code.Data;
using Code.Traits;
using Code.UI;

namespace Code.Realm
{
    public static partial class RealmFeatures
    {
        private static bool _trueGodCacheValue;
        private static float _trueGodCacheTime = -999f;

        public static bool HasTrueGodInWorld()
        {
            if (UnityEngine.Time.realtimeSinceStartup - _trueGodCacheTime < 1f) return _trueGodCacheValue;
            _trueGodCacheTime = UnityEngine.Time.realtimeSinceStartup;
            _trueGodCacheValue = ComputeHasTrueGodInWorld();
            return _trueGodCacheValue;
        }

        private static bool ComputeHasTrueGodInWorld()
        {
            try
            {
                var ids = AnnualTickManager.GetActiveCultivatorIds();
                foreach (long id in ids)
                {
                    Actor a = SystemManagerExtensions.FindActorById(id);
                    if (a != null && a.isAlive() && CultivationData.GetRealmTier(a) >= 12)
                    {
                        return true;
                    }
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] HasTrueGodInWorld 异常: " + dsEx.Message); }
            return false;
        }

        public static bool HasTranscendentInWorld()
        {
            try
            {
                var ids = AnnualTickManager.GetActiveCultivatorIds();
                foreach (long id in ids)
                {
                    Actor a = SystemManagerExtensions.FindActorById(id);
                    if (a != null && a.isAlive() && CultivationData.GetRealmTier(a) >= 13)
                    {
                        return true;
                    }
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] HasTranscendentInWorld 异常: " + dsEx.Message); }
            return false;
        }

        public static int CountNearbyCultivators(Actor actor, float radius)
        {
            int count = 0;
            try
            {
                if (!WorldSafe.TryGetAliveUnits(out var units)) return 0;
                foreach (var unit in units)
                {
                    if (unit == null || !unit.isAlive() || unit == actor) continue;
                    if (CultivationData.GetRealmTier(unit) <= 0) continue;
                    float dist = Vector2.Distance(actor.current_position, unit.current_position);
                    if (dist <= radius) count++;
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] CountNearbyCultivators 异常: " + dsEx.Message); }
            return count;
        }

        public static bool HasRuleSuppressorNearby(Actor actor, float radius)
        {
            try
            {
                if (!WorldSafe.TryGetAliveUnits(out var units)) return false;
                int actorTier = CultivationData.GetRealmTier(actor);
                foreach (var unit in units)
                {
                    if (unit == null || !unit.isAlive() || unit == actor) continue;
                    int unitTier = CultivationData.GetRealmTier(unit);
                    if (unitTier >= 8 && unitTier > actorTier)
                    {
                        float dist = Vector2.Distance(actor.current_position, unit.current_position);
                        if (dist <= radius) return true;
                    }
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] HasRuleSuppressorNearby 异常: " + dsEx.Message); }
            return false;
        }

        public static float GetAbilityCostMultiplier(Actor actor)
        {
            if (actor == null) return 1f;
            int tier = CultivationData.GetRealmTier(actor);
            float mult = 1f;
            if (tier >= 5) mult *= 0.75f;
            if (tier >= 9) mult *= 0.80f;
            if (tier >= 13) mult *= 0.70f;
            return mult;
        }


        public static float GetRealmCombatMultiplier(int tier)
        {
            switch (tier)
            {
                case 1: return 1.0f;
                case 2: return 1.1f;
                case 3: return 1.25f;
                case 4: return 1.5f;
                case 5: return 1.8f;
                case 6: return 2.2f;
                case 7: return 2.7f;
                case 8: return 3.5f;
                case 9: return 4.5f;
                case 10: return 6.0f;
                case 11: return 8.0f;
                case 12: return 12.0f;
                case 13: return 20.0f;
                default: return 1.0f;
            }
        }

        public static float GetRealmDefenseMultiplier(int tier)
        {
            switch (tier)
            {
                case 1: return 1.0f;
                case 2: return 1.05f;
                case 3: return 1.15f;
                case 4: return 1.3f;
                case 5: return 1.45f;
                case 6: return 1.7f;
                case 7: return 2.0f;
                case 8: return 2.5f;
                case 9: return 3.0f;
                case 10: return 4.0f;
                case 11: return 5.5f;
                case 12: return 8.0f;
                case 13: return 15.0f;
                default: return 1.0f;
            }
        }




        private static float GetMaxHealth(Actor actor)
        {
            if (actor == null) return 0f;
            try { return actor.getMaxHealth(); }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] GetMaxHealth 异常: " + dsEx.Message); }
            return 0f;
        }

        public static float GetRealmCultivationEfficiency(int tier)
        {
            switch (tier)
            {
                case 1: return 1.0f;
                case 2: return 1.2f;
                case 3: return 1.5f;
                case 4: return 1.8f;
                case 5: return 2.2f;
                case 6: return 2.7f;
                case 7: return 3.3f;
                case 8: return 4.0f;
                case 9: return 5.0f;
                case 10: return 6.5f;
                case 11: return 8.5f;
                case 12: return 12.0f;
                case 13: return 20.0f;
                default: return 1.0f;
            }
        }




        private static void ApplyGeneEffectDouble(Actor actor)
        {
            try
            {
                if (!actor.hasTrait("ds_gene_double"))
                {
                    actor.addTrait("ds_gene_double", false);
                }
                DSDebug.Verbose($"[GeneCultivation] {actor.name} 所有基因效果翻倍");
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[GeneCultivation] 基因效果翻倍失败: {e.Message}");
            }
        }

        private static void TryCivilizeAnimal(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;
            if (actor.isSapient() || !actor.isAnimal()) return;
            if (Code.Compat.ZergCompat.IsZerg(actor)) return;
            if (actor.hasTrait("civilized")) return;
            try
            {
                actor.addTrait("civilized", false);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到3阶获得高级脑功能区·文明化（动物开智）");
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] TryCivilizeAnimal异常: {actor.getName()}, {e.Message}");
            }
        }
    }
}
