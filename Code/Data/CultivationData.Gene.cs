
using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Realm;
using Code.Sect;

namespace Code.Data
{
    public static partial class CultivationData
    {

        private const string K_GENE_UNLOCKED = "ds_gene_unlocked";
        private const string K_GENE_COMBAT_KILLS = "ds_gene_kills";
        private const string K_GENE_COMBAT_DEFENSE = "ds_gene_defense";
        private const string K_GENE_ABILITY_USES = "ds_gene_uses";
        private const string K_GENE_CONTINUOUS_YEARS = "ds_gene_continuous";
        private const string K_GENE_LOW_CORR_YEARS = "ds_gene_low_corr";
        private const string K_GENE_DOMAIN_DAYS = "ds_gene_domain_days";
        private const string K_GENE_DEEP_ENLIGHT = "ds_gene_deep_enlight";

        private static readonly Dictionary<string, List<string>> _geneListCache = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        private const int GeneListCacheMax = 1024;

        public static List<string> GetUnlockedGenes(Actor actor)
        {
            var data = ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_string == null) return _emptyGeneList;
            string val;
            if (!data.custom_data_string.TryGetValue(K_GENE_UNLOCKED, out val) || string.IsNullOrEmpty(val)) return _emptyGeneList;
            List<string> cached;
            if (_geneListCache.TryGetValue(val, out cached)) return cached;
            cached = new List<string>(val.Split(','));
            if (_geneListCache.Count >= GeneListCacheMax) _geneListCache.Clear();
            _geneListCache[val] = cached;
            return cached;
        }

        public static bool IsGeneUnlocked(Actor actor, string geneId)
        {
            if (string.IsNullOrEmpty(geneId)) return false;
            HashSet<string> set = GeneSetOf(actor);
            return set != null && set.Contains(geneId);
        }

        private static readonly Dictionary<string, HashSet<string>> _geneSetCache = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        private const int GeneSetCacheMax = 1024;

        private static HashSet<string> GeneSetOf(Actor actor)
        {
            var data = ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_string == null) return null;
            string val;
            if (!data.custom_data_string.TryGetValue(K_GENE_UNLOCKED, out val) || string.IsNullOrEmpty(val)) return null;
            HashSet<string> set;
            if (_geneSetCache.TryGetValue(val, out set)) return set;
            set = new HashSet<string>(StringComparer.Ordinal);
            int start = 0;
            for (int i = 0; i <= val.Length; i++)
            {
                if (i == val.Length || val[i] == ',')
                {
                    if (i > start) set.Add(val.Substring(start, i - start));
                    start = i + 1;
                }
            }
            if (_geneSetCache.Count >= GeneSetCacheMax) _geneSetCache.Clear();
            _geneSetCache[val] = set;
            return set;
        }

        public static void UnlockGene(Actor actor, string geneId)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            if (IsGeneUnlocked(actor, geneId)) return;
            EnsureCustomDataInitialized(actor);
            if (d0.custom_data_string == null) return;
            string cur;
            d0.custom_data_string.TryGetValue(K_GENE_UNLOCKED, out cur);
            d0.custom_data_string[K_GENE_UNLOCKED] = string.IsNullOrEmpty(cur) ? geneId : cur + "," + geneId;
            Code.Core.Safe.Run("CultivationData", () => { Code.Realm.Genome.GenomeEffects.InvalidateCache(actor); });
        }

        public static int GetGeneCombatKills(Actor actor) { return GetCustomInt(actor, K_GENE_COMBAT_KILLS); }
        public static void AddGeneCombatKill(Actor actor) { SetCustomInt(actor, K_GENE_COMBAT_KILLS, GetGeneCombatKills(actor) + 1); }

        private const string K_LIFETIME_BANNED = "ds_lifetime_banned";
        public static void SetLifetimeBan(Actor actor) { SetCustomInt(actor, K_LIFETIME_BANNED, 1); }
        public static bool IsLifetimeBanned(Actor actor) { return GetCustomInt(actor, K_LIFETIME_BANNED) > 0; }
        public static int GetGeneCombatDefense(Actor actor) { return GetCustomInt(actor, K_GENE_COMBAT_DEFENSE); }
        public static int GetGeneAbilityUses(Actor actor) { return GetCustomInt(actor, K_GENE_ABILITY_USES); }
        public static void AddGeneAbilityUse(Actor actor)
        {
            SetCustomInt(actor, K_GENE_ABILITY_USES, GetGeneAbilityUses(actor) + 1);
            Code.Core.Safe.Run("CultivationData", () => { DSGlobalStats.IncrementAbilityUseCount(); });
        }
        public static int GetGeneContinuousYears(Actor actor) { return GetCustomInt(actor, K_GENE_CONTINUOUS_YEARS); }
        public static void AddGeneContinuousYear(Actor actor) { SetCustomInt(actor, K_GENE_CONTINUOUS_YEARS, GetGeneContinuousYears(actor) + 1); }
        public static void ResetGeneContinuousYears(Actor actor) { SetCustomInt(actor, K_GENE_CONTINUOUS_YEARS, 0); }
        public static int GetGeneLowCorrYears(Actor actor) { return GetCustomInt(actor, K_GENE_LOW_CORR_YEARS); }
        public static void AddGeneLowCorrYear(Actor actor) { SetCustomInt(actor, K_GENE_LOW_CORR_YEARS, GetGeneLowCorrYears(actor) + 1); }
        public static void ResetGeneLowCorrYears(Actor actor) { SetCustomInt(actor, K_GENE_LOW_CORR_YEARS, 0); }
        public static int GetGeneDomainDays(Actor actor) { return GetCustomInt(actor, K_GENE_DOMAIN_DAYS); }
        public static void AddGeneDomainDay(Actor actor) { SetCustomInt(actor, K_GENE_DOMAIN_DAYS, GetGeneDomainDays(actor) + 1); }
        public static int GetGeneDeepEnlightCount(Actor actor) { return GetCustomInt(actor, K_GENE_DEEP_ENLIGHT); }
        public static void AddGeneDeepEnlight(Actor actor) { SetCustomInt(actor, K_GENE_DEEP_ENLIGHT, GetGeneDeepEnlightCount(actor) + 1); }

        private const string K_CULT_YEARS = "ds_stat_cult_years";
        private const string K_BREAKTHROUGH_CNT = "ds_stat_break_cnt";
        private const string K_MAX_TURB = "ds_stat_max_turb";
        private const string K_KILLS_TOTAL = "ds_stat_kills";
        private const string K_KILLS_ABILITY = "ds_stat_ability_kills";
        private const string K_HIGHEST_TIER = "ds_stat_highest_tier";
        private const string K_AWAKEN_YEAR = "ds_stat_awaken_year";
        private const string K_TOTAL_ENERGY = "ds_stat_total_energy";
        private const string K_DISASTERS_SURVIVED = "ds_stat_disasters";

        public static int GetCultivationYears(Actor actor) { return GetCustomInt(actor, K_CULT_YEARS); }
        public static void AddCultivationYear(Actor actor) { SetCustomInt(actor, K_CULT_YEARS, GetCultivationYears(actor) + 1); }

        public static int GetBreakthroughCount(Actor actor) { return GetCustomInt(actor, K_BREAKTHROUGH_CNT); }
        public static void AddBreakthrough(Actor actor) { SetCustomInt(actor, K_BREAKTHROUGH_CNT, GetBreakthroughCount(actor) + 1); }
        private const string K_GENE_EXPR_PREFIX = "gene_expr_";

        public static int GetGeneExpressionLevel(Actor actor, string geneId)
        {
            if (actor == null || string.IsNullOrEmpty(geneId)) return 0;
            if (!IsElementUnlocked(actor, geneId)) return 0;
            int level = GetCustomInt(actor, K_GENE_EXPR_PREFIX + geneId);
            if (level <= 0) level = 1;
            return Mathf.Clamp(level, 0, 5);
        }

        public static void SetGeneExpressionLevel(Actor actor, string geneId, int level)
        {
            if (actor == null || string.IsNullOrEmpty(geneId)) return;
            SetCustomInt(actor, K_GENE_EXPR_PREFIX + geneId, Mathf.Clamp(level, 0, 5));
        }

        public static float GetMaxTurbulenceReached(Actor actor) { return GetCustomFloat(actor, K_MAX_TURB); }
        public static void UpdateMaxTurbulence(Actor actor)
        {
            float current = GetTurbulence(actor);
            float max = GetMaxTurbulenceReached(actor);
            if (current > max) SetCustomFloat(actor, K_MAX_TURB, current);
        }

        public static int GetKillsTotal(Actor actor) { return GetCustomInt(actor, K_KILLS_TOTAL); }
        public static void AddKill(Actor actor) { SetCustomInt(actor, K_KILLS_TOTAL, GetKillsTotal(actor) + 1); }

        public static int GetAbilityKills(Actor actor) { return GetCustomInt(actor, K_KILLS_ABILITY); }
        public static void AddAbilityKill(Actor actor) { SetCustomInt(actor, K_KILLS_ABILITY, GetAbilityKills(actor) + 1); }

        public static int GetGeneLinkageCount(Actor actor)
        {
            var combos = GetActiveCombos(actor);
            return combos != null ? combos.Count : 0;
        }

        public static int GetHighestTierReached(Actor actor) { return GetCustomInt(actor, K_HIGHEST_TIER); }
        public static void UpdateHighestTierReached(Actor actor, int newTier)
        {
            int current = GetHighestTierReached(actor);
            if (newTier > current) SetCustomInt(actor, K_HIGHEST_TIER, newTier);
        }

        public static void SetAwakeningYear(Actor actor, int year) { SetCustomInt(actor, K_AWAKEN_YEAR, year); }

        public static float GetTotalEnergyGained(Actor actor) { return GetCustomFloat(actor, K_TOTAL_ENERGY); }
        public static void AddTotalEnergyGained(Actor actor, float amount)
        {
            if (amount <= 0f) return;
            SetCustomFloat(actor, K_TOTAL_ENERGY, GetTotalEnergyGained(actor) + amount);
        }

        public static int GetDisastersSurvived(Actor actor) { return GetCustomInt(actor, K_DISASTERS_SURVIVED); }
        public static void AddDisasterSurvived(Actor actor) { SetCustomInt(actor, K_DISASTERS_SURVIVED, GetDisastersSurvived(actor) + 1); }

        private const string K_ELEMENTS_UNLOCKED = "ds_elem_unlocked";
        private const string K_ELEMENTS_ATTEMPTED = "ds_elem_attempted";
        private const string K_ACTIVE_COMBOS = "ds_combos_active";
        private const string K_AWAKENED = "ds_awakened";

        internal static readonly Dictionary<long, List<string>> _unlockedCache = new Dictionary<long, List<string>>();
        private static readonly List<string> _emptyGeneList = new List<string>();

        public static void ClearRuntimeCaches()
        {
            _unlockedCache.Clear();
            _geneListCache.Clear();
            _geneSetCache.Clear();
        }

        public static List<string> GetUnlockedElements(Actor actor)
        {
            if (actor == null) return _emptyGeneList;
            long id = actor.getID();
            if (_unlockedCache.TryGetValue(id, out var cached)) return cached;

            var data = GetDataOnce(actor);
            if (data == null) return _emptyGeneList;
            if (data.custom_data_string == null) return _emptyGeneList;

            var result = new List<string>();
            if (data.custom_data_string.TryGetValue(K_ELEMENTS_UNLOCKED, out string val) && !string.IsNullOrEmpty(val))
            {
                result.AddRange(val.Split(','));
            }
            _unlockedCache[id] = result;
            return result;
        }

        public static bool IsElementUnlocked(Actor actor, string elementId)
        {
            return GetUnlockedElements(actor).Contains(elementId);
        }

        public static bool UnlockElement(Actor actor, string elementId)
        {
            var data = GetDataOnce(actor);
            if (actor == null || data == null) return false;
            EnsureCustomDataInitialized(actor);
            var unlocked = GetUnlockedElements(actor);
            if (unlocked.Contains(elementId)) return false;
            unlocked.Add(elementId);
            data.custom_data_string[K_ELEMENTS_UNLOCKED] = string.Join(",", unlocked);

            Code.Core.Safe.Run("CultivationData", () => { Code.Realm.TitleSuffixManager.UpdateTitleSuffix(actor); });
            return true;
        }

        /// <summary>
        /// 基因等阶升阶：把已解锁列表中的 oldId 原位替换为 newId（若 newId 已存在则去掉 oldId 去重）。
        /// 旧键 gene_expr_{oldId} 保留不删，新键由调用方另行写入。
        /// </summary>
        public static bool ReplaceUnlockedElement(Actor actor, string oldId, string newId)
        {
            if (actor == null || string.IsNullOrEmpty(newId)) return false;
            var data = GetDataOnce(actor);
            if (data == null) return false;
            EnsureCustomDataInitialized(actor);
            var unlocked = GetUnlockedElements(actor);
            bool hasNew = unlocked.Contains(newId);
            var result = new List<string>(unlocked.Count + 1);
            var seen = new HashSet<string>(StringComparer.Ordinal);
            bool changed = false;
            for (int i = 0; i < unlocked.Count; i++)
            {
                string id = unlocked[i];
                if (string.IsNullOrEmpty(id)) continue;
                if (id == oldId)
                {
                    changed = true;
                    if (hasNew) continue;
                    if (!seen.Add(newId)) continue;
                    result.Add(newId);
                    hasNew = true;
                    continue;
                }
                if (!seen.Add(id)) { changed = true; continue; }
                result.Add(id);
            }
            if (!hasNew)
            {
                result.Add(newId);
                changed = true;
            }
            if (!changed) return false;
            data.custom_data_string[K_ELEMENTS_UNLOCKED] = string.Join(",", result);
            _unlockedCache.Remove(actor.getID());
            Code.Core.Safe.Run("CultivationData", () => { Code.Realm.Genome.GenomeEffects.InvalidateCache(actor); });
            return true;
        }

        public static void ClearElements(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (actor == null || data == null) return;
            EnsureCustomDataInitialized(actor);
            if (actor != null) _unlockedCache.Remove(actor.getID());
            if (data.custom_data_string != null)
            {
                data.custom_data_string[K_ELEMENTS_UNLOCKED] = "";
                data.custom_data_string[K_ACTIVE_COMBOS] = "";
            }
        }

        public static void PurgeUnlockedMissingGenes(Actor actor)
        {
            if (actor == null) return;
            var data = GetDataOnce(actor);
            if (data == null || data.custom_data_string == null) return;

            PurgeUnlockedKey(data, K_ELEMENTS_UNLOCKED);
            PurgeUnlockedKey(data, K_GENE_UNLOCKED);

            _unlockedCache.Remove(actor.getID());
            Code.Core.Safe.Run("CultivationData", () => { Code.Realm.Genome.GenomeEffects.InvalidateCache(actor); });
        }

        private static void PurgeUnlockedKey(ActorData data, string key)
        {
            string val;
            if (!data.custom_data_string.TryGetValue(key, out val) || string.IsNullOrEmpty(val)) return;
            var kept = new List<string>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var raw in val.Split(','))
            {
                var id = raw == null ? null : raw.Trim();
                if (string.IsNullOrEmpty(id)) continue;
                if (ElementDef.GetById(id) == null) continue;
                if (seen.Add(id)) kept.Add(id);
            }
            data.custom_data_string[key] = string.Join(",", kept);
        }

        public static bool IsAwakened(Actor actor)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return false;
            return GetCustomInt(actor, K_AWAKENED) > 0;
        }

        public static void SetAwakened(Actor actor, bool awakened)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            EnsureCustomDataInitialized(actor);
            SetCustomInt(actor, K_AWAKENED, awakened ? 1 : 0);
        }

        public static List<string> GetActiveCombos(Actor actor)
        {
            var result = new List<string>();
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return result;
            if (ActorDataAccessor.GetData(actor).custom_data_string == null) return result;
            if (ActorDataAccessor.GetData(actor).custom_data_string.TryGetValue(K_ACTIVE_COMBOS, out string val) && !string.IsNullOrEmpty(val))
            {
                result.AddRange(val.Split(','));
            }
            return result;
        }

        public static void SetActiveCombos(Actor actor, List<string> combos)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            EnsureCustomDataInitialized(actor);
            var data = ActorDataAccessor.GetData(actor);
            if (data.custom_data_string == null) return;
            if (combos == null || combos.Count == 0)
            {
                data.custom_data_string[K_ACTIVE_COMBOS] = "";
            }
            else
            {
                data.custom_data_string[K_ACTIVE_COMBOS] = string.Join(",", combos);
            }
        }

        private static int GetCustomInt(Actor actor, string key)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return 0;
            if (ActorDataAccessor.GetData(actor).custom_data_int == null) return 0;
            ActorDataAccessor.GetData(actor).custom_data_int.TryGetValue(key, out int val);
            return val;
        }
        private static void SetCustomInt(Actor actor, string key, int value)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            EnsureCustomDataInitialized(actor);
            if (ActorDataAccessor.GetData(actor).custom_data_int == null) return;
            ActorDataAccessor.GetData(actor).custom_data_int[key] = value;
        }

        private static float GetCustomFloat(Actor actor, string key, float def = 0f)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return def;
            if (ActorDataAccessor.GetData(actor).custom_data_float == null) return def;
            ActorDataAccessor.GetData(actor).custom_data_float.TryGetValue(key, out float val);
            return val;
        }

        public static int GetLastSettledYear(Actor actor)
        {
            var data = actor == null ? null : ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_int == null) return -1;
            data.custom_data_int.TryGetValue(K_LAST_YEAR, out int val);
            return val;
        }
        public static void SetLastSettledYear(Actor actor, int value)
        {
            var data = actor == null ? null : ActorDataAccessor.GetData(actor);
            if (data == null) return;
            EnsureCustomDataInitialized(actor);
            data.custom_data_int[K_LAST_YEAR] = value;
        }

        private const string K_MONOLITH = "ds_monolith_done";
        private const string K_SKIP_TIER_RECORD = "ds_skip_tier";
        public static bool GetMonolithDone(Actor actor)
        {
            var data = actor == null ? null : ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_bool == null) return false;
            data.custom_data_bool.TryGetValue(K_MONOLITH, out bool val);
            return val;
        }

        public static void SetMonolithDone(Actor actor)
        {
            var data = actor == null ? null : ActorDataAccessor.GetData(actor);
            if (data == null) return;
            EnsureCustomDataInitialized(actor);
            if (data.custom_data_bool != null)
            {
                data.custom_data_bool[K_MONOLITH] = true;
            }
        }


        public static bool IsDomainActive(Actor actor)
        {
            if (actor == null) return false;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return false;
            d0.custom_data_bool.TryGetValue(K_DOMAIN, out bool val);
            return val;
        }

        /// <summary>
        /// 领域状态位写入（与 <see cref="IsDomainActive"/> 成对）：战斗释放领域技、场域在场期间置 true；场域到期/单位死亡/收域时置 false。
        /// 只动该单位自己的 ds_domain 位，不波及其它单位。
        /// </summary>
        public static void SetDomainActive(Actor actor, bool active)
        {
            if (actor == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            if (active) EnsureCustomDataInitialized(actor);
            if (d0.custom_data_bool != null) d0.custom_data_bool[K_DOMAIN] = active;
        }
        public static bool IsSanctuaryActive(Actor actor)
        {
            if (actor == null) return false;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return false;
            d0.custom_data_bool.TryGetValue(K_SANCTUARY_ACTIVE, out bool val);
            return val;
        }
        public static bool IsInDivineRealm(Actor actor)
        {
            if (actor == null) return false;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return false;
            d0.custom_data_bool.TryGetValue(K_IN_DIVINE_REALM, out bool val);
            return val;
        }


        private static readonly Dictionary<string, string> _cooldownKeyCache = new Dictionary<string, string>(StringComparer.Ordinal);

        private static string CooldownKey(string key)
        {
            string k;
            if (_cooldownKeyCache.TryGetValue(key, out k)) return k;
            k = K_COOLDOWN_PREFIX + key;
            if (_cooldownKeyCache.Count >= 512) _cooldownKeyCache.Clear();
            _cooldownKeyCache[key] = k;
            return k;
        }
    }
}
