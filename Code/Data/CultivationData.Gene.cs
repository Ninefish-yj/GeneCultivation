// ============================================================
// 文件: CultivationData.Gene.cs
// 职责: CultivationData 的 基因图谱、表达层级与神创基因 部分（v0.48.0 机械拆分）
// ============================================================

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
        // ============================================================
        //  基因图谱系统
        // ============================================================

        private const string K_GENE_UNLOCKED = "ds_gene_unlocked";      // 已解锁基因节点ID（逗号分隔）
        private const string K_GENE_COMBAT_KILLS = "ds_gene_kills";     // 战斗击杀数
        private const string K_GENE_COMBAT_DEFENSE = "ds_gene_defense"; // 战斗承受攻击数
        private const string K_GENE_ABILITY_USES = "ds_gene_uses";       // 超能使用次数
        private const string K_GENE_CONTINUOUS_YEARS = "ds_gene_continuous"; // 连续修炼年数
        private const string K_GENE_LOW_CORR_YEARS = "ds_gene_low_corr"; // 低失控持续年数
        private const string K_GENE_DOMAIN_DAYS = "ds_gene_domain_days";  // 场域维持天数
        private const string K_GENE_DEEP_ENLIGHT = "ds_gene_deep_enlight"; // 深度觉醒次数

        /// <summary>
        /// 获取已解锁的基因节点ID列表
        /// v0.47.4：按存储串缓存解析结果（串变自动失效）。原来每次调用都 Split(',') 分配一堆子串，
        /// 而它在单位年度结算的图谱/连锁计算里被反复调用。
        /// 返回的列表**只读**（调用方不要修改，修改请走 UnlockGene）。
        /// </summary>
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

        /// <summary>
        /// 检查基因节点是否已解锁
        /// </summary>
        public static bool IsGeneUnlocked(Actor actor, string geneId)
        {
            if (string.IsNullOrEmpty(geneId)) return false;
            HashSet<string> set = GeneSetOf(actor);
            return set != null && set.Contains(geneId);
        }

        // v0.47.0：已解锁基因的集合缓存（按存储串为键，串一变自动失效，不需要显式 invalidate）。
        // 原来 IsGeneUnlocked → GetUnlockedGenes() → Split(',') + new List，在 SettleGeneGraph 的
        // 节点循环里被调用 O(节点数) 次/单位/年，是结算里最重的一类小分配。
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

        /// <summary>
        /// 解锁基因节点
        /// </summary>
        public static void UnlockGene(Actor actor, string geneId)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            if (IsGeneUnlocked(actor, geneId)) return;
            EnsureCustomDataInitialized(actor);
            if (d0.custom_data_string == null) return;
            // v0.47.4：直接追加存储串（不再取出 List 再 Join；GetUnlockedGenes 的返回值已改为共享只读）
            string cur;
            d0.custom_data_string.TryGetValue(K_GENE_UNLOCKED, out cur);
            d0.custom_data_string[K_GENE_UNLOCKED] = string.IsNullOrEmpty(cur) ? geneId : cur + "," + geneId;
            // v0.47.3：解锁基因 → 有效基因集缓存失效
            try { Code.Realm.Genome.GenomeEffects.InvalidateCache(actor); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }
        }

        // 基因图谱进度数据访问器
        public static int GetGeneCombatKills(Actor actor) { return GetCustomInt(actor, K_GENE_COMBAT_KILLS); }
        public static void AddGeneCombatKill(Actor actor) { SetCustomInt(actor, K_GENE_COMBAT_KILLS, GetGeneCombatKills(actor) + 1); }

        // 终身不能突破（逃跑惩罚）
        private const string K_LIFETIME_BANNED = "ds_lifetime_banned";
        public static void SetLifetimeBan(Actor actor) { SetCustomInt(actor, K_LIFETIME_BANNED, 1); }
        public static bool IsLifetimeBanned(Actor actor) { return GetCustomInt(actor, K_LIFETIME_BANNED) > 0; }
        public static int GetGeneCombatDefense(Actor actor) { return GetCustomInt(actor, K_GENE_COMBAT_DEFENSE); }
        public static int GetGeneAbilityUses(Actor actor) { return GetCustomInt(actor, K_GENE_ABILITY_USES); }
        public static void AddGeneAbilityUse(Actor actor)
        {
            SetCustomInt(actor, K_GENE_ABILITY_USES, GetGeneAbilityUses(actor) + 1);
            //  全局统计钩子：超能使用计数+1
            try { DSGlobalStats.IncrementAbilityUseCount(); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] AddGeneAbilityUse 异常: " + dsEx.Message); }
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

        // ============================================================
        //  单位详细统计数据（全部存custom_data，自动持久化）
        // ============================================================
        private const string K_CULT_YEARS = "ds_stat_cult_years";       // 修炼总时长（年）
        private const string K_BREAKTHROUGH_CNT = "ds_stat_break_cnt";  // 突破次数
        private const string K_MAX_TURB = "ds_stat_max_turb";           // 历史失控峰值
        private const string K_KILLS_TOTAL = "ds_stat_kills";           // 总击杀数
        private const string K_KILLS_ABILITY = "ds_stat_ability_kills"; // 超能击杀数
        private const string K_HIGHEST_TIER = "ds_stat_highest_tier";   // 历史最高境界
        private const string K_AWAKEN_YEAR = "ds_stat_awaken_year";     // 觉醒年份
        private const string K_TOTAL_ENERGY = "ds_stat_total_energy";   // 累计获得能量
        private const string K_DISASTERS_SURVIVED = "ds_stat_disasters";// 经历灾变次数

        /// <summary>修炼总时长（年）</summary>
        public static int GetCultivationYears(Actor actor) { return GetCustomInt(actor, K_CULT_YEARS); }
        /// <summary>修炼年数+1（年度结算时调用）</summary>
        public static void AddCultivationYear(Actor actor) { SetCustomInt(actor, K_CULT_YEARS, GetCultivationYears(actor) + 1); }

        /// <summary>突破次数</summary>
        public static int GetBreakthroughCount(Actor actor) { return GetCustomInt(actor, K_BREAKTHROUGH_CNT); }
        /// <summary>突破次数+1（境界提升时调用）</summary>
        public static void AddBreakthrough(Actor actor) { SetCustomInt(actor, K_BREAKTHROUGH_CNT, GetBreakthroughCount(actor) + 1); }
        /// <summary>基因表达层级key前缀</summary>
        private const string K_GENE_EXPR_PREFIX = "gene_expr_";

        /// <summary>获取基因表达层级（0=沉默，1=低表达，2=中表达，3=高表达，4=过表达，5=突变）</summary>
        public static int GetGeneExpressionLevel(Actor actor, string geneId)
        {
            if (actor == null || string.IsNullOrEmpty(geneId)) return 0;
            if (!IsElementUnlocked(actor, geneId)) return 0;
            int level = GetCustomInt(actor, K_GENE_EXPR_PREFIX + geneId);
            if (level <= 0) level = 1;
            return Mathf.Clamp(level, 0, 5);
        }

        /// <summary>设置基因表达层级</summary>
        public static void SetGeneExpressionLevel(Actor actor, string geneId, int level)
        {
            if (actor == null || string.IsNullOrEmpty(geneId)) return;
            SetCustomInt(actor, K_GENE_EXPR_PREFIX + geneId, Mathf.Clamp(level, 0, 5));
        }

        /// <summary>历史失控峰值</summary>
        public static float GetMaxTurbulenceReached(Actor actor) { return GetCustomFloat(actor, K_MAX_TURB); }
        /// <summary>更新历史失控峰值（仅当当前值更高时更新，年度结算时调用）</summary>
        public static void UpdateMaxTurbulence(Actor actor)
        {
            float current = GetTurbulence(actor);
            float max = GetMaxTurbulenceReached(actor);
            if (current > max) SetCustomFloat(actor, K_MAX_TURB, current);
        }

        /// <summary>总击杀数（含超能击杀和普通击杀）</summary>
        public static int GetKillsTotal(Actor actor) { return GetCustomInt(actor, K_KILLS_TOTAL); }
        /// <summary>总击杀数+1（杀戮事件时调用）</summary>
        public static void AddKill(Actor actor) { SetCustomInt(actor, K_KILLS_TOTAL, GetKillsTotal(actor) + 1); }

        /// <summary>超能击杀数</summary>
        public static int GetAbilityKills(Actor actor) { return GetCustomInt(actor, K_KILLS_ABILITY); }
        /// <summary>超能击杀数+1（超能者杀戮时调用）</summary>
        public static void AddAbilityKill(Actor actor) { SetCustomInt(actor, K_KILLS_ABILITY, GetAbilityKills(actor) + 1); }

        /// <summary>已激活基因连锁数量</summary>
        public static int GetGeneLinkageCount(Actor actor)
        {
            var combos = GetActiveCombos(actor);
            return combos != null ? combos.Count : 0;
        }

        /// <summary>历史最高境界</summary>
        public static int GetHighestTierReached(Actor actor) { return GetCustomInt(actor, K_HIGHEST_TIER); }
        /// <summary>更新历史最高境界（境界提升时调用，仅当更高时更新）</summary>
        public static void UpdateHighestTierReached(Actor actor, int newTier)
        {
            int current = GetHighestTierReached(actor);
            if (newTier > current) SetCustomInt(actor, K_HIGHEST_TIER, newTier);
        }

        /// <summary>设置觉醒年份（凡人觉醒时调用）</summary>
        public static void SetAwakeningYear(Actor actor, int year) { SetCustomInt(actor, K_AWAKEN_YEAR, year); }

        /// <summary>累计获得能量</summary>
        public static float GetTotalEnergyGained(Actor actor) { return GetCustomFloat(actor, K_TOTAL_ENERGY); }
        /// <summary>增加累计获得能量（获得超能能量时调用）</summary>
        public static void AddTotalEnergyGained(Actor actor, float amount)
        {
            if (amount <= 0f) return;
            SetCustomFloat(actor, K_TOTAL_ENERGY, GetTotalEnergyGained(actor) + amount);
        }

        /// <summary>经历灾变次数</summary>
        public static int GetDisastersSurvived(Actor actor) { return GetCustomInt(actor, K_DISASTERS_SURVIVED); }
        /// <summary>经历灾变次数+1（灾变发生时调用）</summary>
        public static void AddDisasterSurvived(Actor actor) { SetCustomInt(actor, K_DISASTERS_SURVIVED, GetDisastersSurvived(actor) + 1); }

        // ===== 基因系统数据 =====
        private const string K_ELEMENTS_UNLOCKED = "ds_elem_unlocked";    // 已解锁基因ID（逗号分隔）
        private const string K_ELEMENTS_ATTEMPTED = "ds_elem_attempted";  // 已尝试获得的基因ID（逗号分隔，任务只能完成一次）
        private const string K_ACTIVE_COMBOS = "ds_combos_active";         // 已激活组合ID（逗号分隔）
        private const string K_AWAKENED = "ds_awakened";               // 是否已基因觉醒

        // ===== 运行时缓存（纯内存，不随存档；世界加载时清空，防止跨存档串数据）=====
        internal static readonly Dictionary<long, List<string>> _unlockedCache = new Dictionary<long, List<string>>();
        private static readonly List<string> _emptyGeneList = new List<string>();

        /// <summary>清空运行时缓存（世界加载时调用）</summary>
        public static void ClearRuntimeCaches()
        {
            _unlockedCache.Clear();
            _geneListCache.Clear();   // v0.47.4：已解锁基因解析缓存
            _geneSetCache.Clear();    // v0.47.0：已解锁基因集合缓存
        }

        /// <summary>获取已解锁的基因列表（带运行时缓存，避免每次Split分配GC）</summary>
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

        /// <summary>检查基因是否已解锁</summary>
        public static bool IsElementUnlocked(Actor actor, string elementId)
        {
			if (elementId == ElementDef.DivineGeneId) return true;
            return GetUnlockedElements(actor).Contains(elementId);
        }

        /// <summary>解锁基因</summary>
        public static bool UnlockElement(Actor actor, string elementId)
        {
            var data = GetDataOnce(actor);
            if (actor == null || data == null) return false;
            EnsureCustomDataInitialized(actor);
            var unlocked = GetUnlockedElements(actor);
            if (unlocked.Contains(elementId)) return false;
            unlocked.Add(elementId);
            data.custom_data_string[K_ELEMENTS_UNLOCKED] = string.Join(",", unlocked);

            // 获得新基因后刷新称号（首次觉醒时生成基因称号）
            try { Code.Realm.TitleSuffixManager.UpdateTitleSuffix(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] UnlockElement 异常: " + dsEx.Message); }
            return true;
        }
        /// <summary>获取已尝试获得的基因列表（任务只能完成一次，失败后不再尝试）</summary>

        /// <summary>清空所有已解锁基因</summary>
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

        /// <summary>检查是否已基因觉醒</summary>
        public static bool IsAwakened(Actor actor)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return false;
            return GetCustomInt(actor, K_AWAKENED) > 0;
        }

        /// <summary>设置基因觉醒状态</summary>
        public static void SetAwakened(Actor actor, bool awakened)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            EnsureCustomDataInitialized(actor);
            SetCustomInt(actor, K_AWAKENED, awakened ? 1 : 0);
        }

        /// <summary>获取已激活的组合列表</summary>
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

        /// <summary>
        /// 写入已激活组合ID（v0.16.0）：由 GeneLinkageSystem.CheckAllLinkages 在年度刷新时同步。
        /// 此前 ds_combos_active 恒为空串——元素组合是纯死数据（只有初始化+读取，无写入）。
        /// </summary>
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

        // 自定义int数据访问器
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

        // 自定义float数据访问器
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
        private const string K_SKIP_TIER_RECORD = "ds_skip_tier";  // 跳阶记录（格式：fromTier-toTier，逗号分隔多次跳阶）
        public static bool GetMonolithDone(Actor actor)
        {
            var data = actor == null ? null : ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_bool == null) return false;
            data.custom_data_bool.TryGetValue(K_MONOLITH, out bool val);
            return val;
        }

        /// <summary>标记「黑色方碑效果已完成」——4 阶一次性，写入后 SetRealmTier 不再重入</summary>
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

        // ============================================================
        //  布尔状态读写
        // ============================================================

        public static bool IsDomainActive(Actor actor)
        {
            if (actor == null) return false;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return false;
            d0.custom_data_bool.TryGetValue(K_DOMAIN, out bool val);
            return val;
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

        // ============================================================
        //  神创基因系统（第57位，可自定义）
        // ============================================================

        private const string K_DIVINE_GENE_UNLOCKED = "ds_divine_gene_unlocked";   // 神创基因是否已解锁

        /// <summary>检查神创基因是否已解锁</summary>
        public static bool IsDivineGeneUnlocked(Actor actor)
        {
                        var data = ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_bool == null) return false;
            data.custom_data_bool.TryGetValue(K_DIVINE_GENE_UNLOCKED, out bool val);
            return val;
        }

        /// <summary>解锁神创基因</summary>
        public static void UnlockDivineGene(Actor actor)
        {
                        EnsureCustomDataInitialized(actor);
            var data = ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_bool == null) return;
            data.custom_data_bool[K_DIVINE_GENE_UNLOCKED] = true;
            // 解锁时自动解锁基因节点
            UnlockGene(actor, ElementDef.DivineGeneId);
        }

        // ========== 神创基因自定义数值存取（13个效果值，单位%） ==========
        // 直接存到Actor的custom_data_float持久化（随存档保存，读档不丢）
        private const string DIVINE_PREFIX = "ds_divine_";

        // v0.47.14：前缀键缓存。
        // GetDivineFloat/GetCooldown 在每次命中/每单位每年都会被调用（一次伤害要问 8~9 个神创加成），
        // 原实现每次都拼 "ds_divine_" + key / "ds_cd_" + key → 每次命中近十个字符串分配。
        private static readonly Dictionary<string, string> _divineKeyCache = new Dictionary<string, string>(StringComparer.Ordinal);
        private static readonly Dictionary<string, string> _cooldownKeyCache = new Dictionary<string, string>(StringComparer.Ordinal);

        private static string DivineKey(string key)
        {
            string k;
            if (_divineKeyCache.TryGetValue(key, out k)) return k;
            k = DIVINE_PREFIX + key;
            if (_divineKeyCache.Count >= 256) _divineKeyCache.Clear();
            _divineKeyCache[key] = k;
            return k;
        }

        private static string CooldownKey(string key)
        {
            string k;
            if (_cooldownKeyCache.TryGetValue(key, out k)) return k;
            k = K_COOLDOWN_PREFIX + key;
            if (_cooldownKeyCache.Count >= 512) _cooldownKeyCache.Clear();
            _cooldownKeyCache[key] = k;
            return k;
        }

        public static float GetDivineFloat(Actor actor, string key, float def = 0f)
        {
            return GetCustomFloat(actor, DivineKey(key), def);
        }
        public static void SetDivineFloat(Actor actor, string key, float value)
        {
            SetCustomFloat(actor, DivineKey(key), value);
        }
    }
}
