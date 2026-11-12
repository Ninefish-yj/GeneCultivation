using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Core
{
    /// <summary>
    /// 静态字典清理器
    /// 定期清理所有静态字典中的死单位条目，防止内存泄漏
    /// v0.45.34：解决人数到300-400时卡死、到100多年就卡的问题
    /// </summary>
    public static class StaticDictionaryCleaner
    {
        private static float _lastPruneTime = 0f;
        private const float PruneInterval = 30f; // 每30秒清理一次

        /// <summary>每帧调用，定期清理死单位条目</summary>
        public static void Update()
        {
            float now = Time.unscaledTime;
            if (now - _lastPruneTime < PruneInterval) return;
            _lastPruneTime = now;

            try
            {
                PruneAllDictionaries();
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[StaticDictionaryCleaner] 清理异常: {e.Message}");
            }
        }

        /// <summary>清理所有静态字典中的死单位条目</summary>
        private static void PruneAllDictionaries()
        {
            // 获取所有活着的单位ID集合
            HashSet<long> aliveIds = new HashSet<long>();
            var units = World.world?.units?.units_only_alive;
            if (units != null)
            {
                foreach (var a in units)
                {
                    if (a != null && a.isAlive())
                        aliveIds.Add(a.getID());
                }
            }

            // 清理Realm模块的字典
            PruneRealmDictionaries(aliveIds);

            DSDebug.Verbose($"[StaticDictionaryCleaner] 清理完成，存活单位数: {aliveIds.Count}");
        }

        /// <summary>清理Realm模块的字典</summary>
        private static void PruneRealmDictionaries(HashSet<long> aliveIds)
        {
            // RealmAbilities._cooldowns
            PruneLongNestedDict(Code.Realm.RealmAbilities._cooldowns, aliveIds);
            // RealmAbilities._rageValues
            PruneLongDict(Code.Realm.RealmAbilities._rageValues, aliveIds);

            // TODO: 后续版本把其他字典也改成internal，然后在这里清理
            // PrototypeSkillTable._nextCast
            // HighTierFlight._combat
            // DSDomainSystem.s_active
            // CombatFxDirector._hitCooldown / _dashes
            // CombatMoveDirector._cooldowns / _lastMove
            // CombatAuraFx._attached / _auraKey / _auraParts
            // 等等
        }

        // 辅助方法：清理Dictionary<long, T>
        private static void PruneLongDict<T>(Dictionary<long, T> dict, HashSet<long> aliveIds)
        {
            if (dict == null || dict.Count == 0) return;
            try
            {
                var dead = new List<long>();
                foreach (var kv in dict)
                {
                    if (!aliveIds.Contains(kv.Key))
                        dead.Add(kv.Key);
                }
                for (int i = 0; i < dead.Count; i++)
                    dict.Remove(dead[i]);
            }
            catch (Exception) { }
        }

        // 辅助方法：清理Dictionary<long, Dictionary<string, float>>
        private static void PruneLongNestedDict(Dictionary<long, Dictionary<string, float>> dict, HashSet<long> aliveIds)
        {
            if (dict == null || dict.Count == 0) return;
            try
            {
                var dead = new List<long>();
                foreach (var kv in dict)
                {
                    if (!aliveIds.Contains(kv.Key))
                        dead.Add(kv.Key);
                }
                for (int i = 0; i < dead.Count; i++)
                    dict.Remove(dead[i]);
            }
            catch (Exception) { }
        }
    }
}
