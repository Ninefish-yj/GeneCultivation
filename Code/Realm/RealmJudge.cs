// ============================================================

using System;
using System.Collections.Generic;
using System.Linq;
using Code.Core;
using Code.Data;
using Code.Traits;
using Code.UI;
using UnityEngine;

namespace Code.Realm
{
    public enum BreakthroughResult
    {
        Success,
        Fail_Mastery,      // 能力掌控度不足（替代印记，符合现代超能体系）
        Fail_GeneGraph,    // 基因图谱未全部解锁（基因图谱晋升系统）
        Fail_Qi,           // 超能能量不足
        Fail_Turbulence,   // 失控指数过高
        Fail_Enlightenment,// 深度觉醒经验不足（高阶）
        Fail_Risk,         // 突破风险失败
        Fail_AscensionLocked, // 成神被锁：成神条件未满足（≥12个基因、失控<50、深度觉醒经验≥500000）
        Fail_GeneCollapse,    // 基因崩溃：突破失败时基因序列彻底崩溃，单位死亡
        Fail_LifetimeBanned,  // 终身禁赛：同阶挑战逃跑过，终身不能再突破
        AlreadyMax,
        Invalid
    }

    public static class RealmJudge
    {
        /// <summary>根据ID查找Actor</summary>
        private static Actor FindActorById(long id)
        {
            try
            {
                if (World.world == null || World.world.units == null) return null;
                foreach (Actor actor in World.world.units.units_only_alive)
                {
                    if (actor != null && actor.getID() == id) return actor;
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] FindActorById 异常: " + dsEx.Message); }
            return null;
        }
        // ============================================================
        //  13阶超能能量门槛（对应文档8.1节）
        // ============================================================
        // v0.19.16 西幻级难度曲线：每阶能量需求4~5倍增长（原2.5~3倍），
        // 13阶超神需50亿（原1000万）；上限=当前阶门槛×10，12阶上限1500亿≥13阶门槛500亿 ✓
        private static readonly float[] _qiThresholds =
        {
            0f, 100f, 500f, 2500f, 12000f, 60000f, 300000f,
            1500000f, 7000000f, 30000000f, 120000000f, 450000000f,
            1500000000f, 5000000000f
        };

        public static float GetQiThreshold(int tier)
        {
            if (tier < 0 || tier > 13) return float.MaxValue;
            return _qiThresholds[tier];
        }

        // ============================================================
        //  先驱者记录系统：每个境界第一个突破的人（全图唯一）
        // ============================================================
        private static readonly Dictionary<int, string> _pioneers = new Dictionary<int, string>();
        private static string _pioneerWorldName = null;  // 记录当前加载的世界名称，用于检测新世界创建
        private static bool _loadedFromSave = false;     // 刚通过PioneerSavePatcher从存档恢复先驱数据

        // ============================================================
        //  存档内存储内部方法（供PioneerSavePatcher调用）
        // ============================================================

        /// <summary>清除所有先驱者数据（内部方法）</summary>
        public static void ClearPioneersInternal()
        {
            _pioneers.Clear();
            // 世界未加载完成时不更新世界名标记（loadWorld是异步流程，Postfix阶段World.world可能仍为null，
            // 此时置null会导致读档后CheckAndRecordPioneer误判"新世界"而清空刚恢复的先驱记录）
            if (World.world != null) _pioneerWorldName = World.world.name;
        }

        /// <summary>标记刚从存档恢复先驱数据：读档后首次记录时只对齐世界名，不触发新世界重置</summary>
        public static void MarkLoadedFromSave()
        {
            _loadedFromSave = true;
        }

        /// <summary>设置先驱者（内部方法，不触发通知）</summary>
        public static void SetPioneerInternal(int tier, string name)
        {
            _pioneers[tier] = name;
        }

        /// <summary>获取所有先驱者数据（内部方法）</summary>
        public static Dictionary<int, string> GetAllPioneersInternal()
        {
            return new Dictionary<int, string>(_pioneers);
        }

        /// <summary>重置先驱记录（新世界/读档时调用）</summary>
        public static void ResetPioneers()
        {
            if (_loadedFromSave)
            {
                // 刚通过PioneerSavePatcher从存档恢复：不清空，只消费标记并对齐世界名
                // （否则读档后OnWorldLoaded会把恢复的先驱记录冲掉，导致首位被重新记录）
                _loadedFromSave = false;
                if (World.world != null) _pioneerWorldName = World.world.name;
                return;
            }
            _pioneers.Clear();
            if (World.world != null) _pioneerWorldName = World.world.name;
        }

        /// <summary>检查是否是先驱并记录，返回true表示是先驱</summary>
        /// <summary>v0.40.6：虫族突破用紫色（WorldTip 的颜色参数 / 世界日志 color_special_1）</summary>
        private static string ZergColor(Actor actor)
        {
            try { return Code.Compat.ZergCompat.IsZerg(actor) ? "#b388ff" : null; }
            catch (System.Exception) { return null; }
        }
        private static bool CheckAndRecordPioneer(Actor actor, int tier)
        {
            // 检查当前世界名称是否变化（新世界创建时自动重置先驱记录）
            string currentWorldName = World.world != null ? World.world.name : null;

            if (_loadedFromSave)
            {
                // 刚从存档恢复：只对齐世界名，绝不能重置（否则读档后首位会被重新记录）
                _pioneerWorldName = currentWorldName;
                _loadedFromSave = false;
            }
            else if (currentWorldName != null && _pioneerWorldName != null && currentWorldName != _pioneerWorldName)
            {
                // 两个有效世界名不同：确为新世界，重置先驱记录
                _pioneers.Clear();
                _pioneerWorldName = currentWorldName;
            }
            else if (currentWorldName != null && _pioneerWorldName == null)
            {
                // 世界已加载但标记为空（冷启动首次记录）：对齐标记，不重置
                _pioneerWorldName = currentWorldName;
            }

            if (_pioneers.ContainsKey(tier)) return false;
            _pioneers[tier] = actor.getName();
            return true;
        }

        /// <summary>重置先驱记录（新世界/读档时调用）</summary>

        /// <summary>跳阶首位突破通知：越级突破使用特殊文案</summary>
        /// <param name="actor">突破的单位</param>
        /// <param name="tier">突破到的境界</param>
        /// <param name="fromTier">突破前的境界</param>
        public static void OnSkipTierPioneer(Actor actor, int tier, int fromTier)
        {
            try
            {
                if (actor == null || !actor.isAlive()) return;
                if (tier <= 0 || tier > 13) return;
                if (tier - fromTier <= 1) return; // 不是跳阶

                // 跳阶同样触发对应境界的事件（天劫、异象、全局效果等），与正常突破一致
                RealmEvents.OnBreakthrough(actor, tier);

                // 检查是否是该境界的首位突破者
                bool isFirst = CheckAndRecordPioneer(actor, tier);

                string tierName = UILocalization.GetTierName(tier);
                string actorName = TitleSuffixManager.ExtractBaseName(actor.getName());

                if (isFirst)
                {
                    // 跳阶首位突破：使用越级突破特殊文案
                    DSNotificationManager.NotifyInfo(
                        DSEventTexts.GetSkipPioneerFullTitle(actorName, tier, fromTier), ZergColor(actor));

                    // 收束合并进主记录：标题=越级描述（含单位名），描述=收束语（传入单位名字替换"他"）
                    string skipEpilogue = UILocalization.Get("Divine_" + tier + "_epilogue");
                    if (string.IsNullOrEmpty(skipEpilogue) || skipEpilogue == "Divine_" + tier + "_epilogue") skipEpilogue = null;
                    string formattedSkipEpilogue = skipEpilogue != null ? string.Format(skipEpilogue, actorName) : null;
                    DSEventManager.RecordEvent(
                        DSEventType.Breakthrough,
                        DSEventTexts.GetSkipPioneerHistoryDesc(actorName, tier, tierName, fromTier),
                        formattedSkipEpilogue,
                        Code.Realm.TitleSuffixManager.GetBaseName(actor),
                        ActorDataAccessor.GetData(actor).id, tier, actor, true);

                    // 播放突破音乐（如果安装了God's Gramophone模组）

                    DSDebug.Verbose($"[GeneCultivation] {actorName} 跳阶首位突破：{fromTier}阶 -> {tier}阶{tierName}");
                }
                else
                {
                    // 非首位跳阶：11阶以上才弹通知，10阶及以下只记录历史不弹通知
                    if (tier >= 11)
                    {
                        DSNotificationManager.NotifyInfo(string.Format(UILocalization.Get("notify_breakthrough"), actorName, tier, tierName), ZergColor(actor));
                    }

                    string fromTierName = UILocalization.GetTierName(fromTier);
                    // 历史记录标题：单位名 突破到X阶 境界名
                    string skipHistoryTitle = string.Format(UILocalization.Get("notify_breakthrough"), actorName, tier, tierName);
                    // 历史记录描述：越级说明 + 收束语（如果有）
                    string skipDesc = string.Format(UILocalization.Get("skip_breakthrough_history_desc"), fromTier, fromTierName);
                    string skipEpilogue = UILocalization.Get("Divine_" + tier + "_epilogue");
                    if (string.IsNullOrEmpty(skipEpilogue) || skipEpilogue == "Divine_" + tier + "_epilogue") skipEpilogue = null;
                    string skipHistoryDesc = skipDesc;
                    if (!string.IsNullOrEmpty(skipEpilogue))
                    {
                        string formattedSkipEpilogue = string.Format(skipEpilogue, actorName);
                        skipHistoryDesc += "\n" + formattedSkipEpilogue;
                    }
                    DSEventManager.RecordEvent(
                        DSEventType.Breakthrough,
                        skipHistoryTitle,
                        skipHistoryDesc,
                        Code.Realm.TitleSuffixManager.GetBaseName(actor),
                        ActorDataAccessor.GetData(actor).id, tier, actor, true);

                    DSDebug.Verbose($"[GeneCultivation] {actorName} 跳阶突破：{fromTier}阶 -> {tier}阶{tierName}");
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"跳阶突破通知失败: {e.Message}");
            }
        }

        /// <summary>获取先驱者记录文件路径</summary>

        // ============================================================
        //  动态超神纪元系统：哪个真神主宰纪元，纪元就是他的
        //  新真神降世挑战当前主宰胜者主宰纪元（纪元名动态变更）
        //  主宰陨落纪元更迭（纪元数+1，进入新纪元等待新主宰）
        // ============================================================

        /// <summary>纪元主宰信息</summary>
        public class EraDominator
        {
            public string Name;        // 主宰名字
            public string ActorId;     // 主宰ActorID
            public float Energy;       // 降世时超能能量（用于实力比较）
            public int ElementCount;   // 掌握基因数
            public long AscendTime;    // 降世时间（世界年）
            public int ElementGroup;   // 觉醒第二基因的染色体（决定纪元效果）
        }

        // ============================================================
        // 纪元主宰全局效果（由纪元主宰的主要基因染色体决定）
        //  不同染色体的主宰有不同的纪元加成
        // ============================================================

        /// <summary>纪元效果数据</summary>
        public class EraEffect
        {
            public string Name;
            public string Description;
            public float CultivationBonus;
            public float EnergyGainBonus;
            public float BreakthroughBonus;
            public float CombatBonus;
            public float LifeRegenBonus;
            public float ElementUnlockBonus;
        }

        /// <summary>根据主要基因染色体获取纪元效果（v0.47.14：按组缓存，不再每次 new ——
        /// SettleAnnualQi 里每单位每年都要问一次，原来单次结算就是上千个 EraEffect 对象 + 两千次本地化查表）</summary>
        private static EraEffect[] _eraEffectCache;
        private static string _eraEffectLang;

        public static EraEffect GetEraEffect(int elementGroup)
        {
            string lang = UILocalization.CurrentLanguage;
            if (_eraEffectCache == null || _eraEffectLang != lang)
            {
                _eraEffectCache = new EraEffect[9];
                _eraEffectLang = lang;
            }
            int g = elementGroup;
            if (g < 0 || g > 7) g = 8;   // 8 = 混沌/默认
            EraEffect cached = _eraEffectCache[g];
            if (cached != null) return cached;
            cached = CreateEraEffect(g);
            _eraEffectCache[g] = cached;
            return cached;
        }

        private static EraEffect CreateEraEffect(int elementGroup)
        {
            switch (elementGroup)
            {
                case 0: return new EraEffect { Name=UILocalization.Get("era_matter"), Description=UILocalization.Get("era_matter_desc"), CultivationBonus=0.05f, EnergyGainBonus=0.05f, BreakthroughBonus=0.03f, CombatBonus=0.10f, LifeRegenBonus=0.15f, ElementUnlockBonus=0.02f };
                case 1: return new EraEffect { Name=UILocalization.Get("era_life"), Description=UILocalization.Get("era_life_desc"), CultivationBonus=0.10f, EnergyGainBonus=0.05f, BreakthroughBonus=0.05f, CombatBonus=0.05f, LifeRegenBonus=0.25f, ElementUnlockBonus=0.05f };
                case 2: return new EraEffect { Name=UILocalization.Get("era_energy"), Description=UILocalization.Get("era_energy_desc"), CultivationBonus=0.05f, EnergyGainBonus=0.20f, BreakthroughBonus=0.03f, CombatBonus=0.15f, LifeRegenBonus=0.05f, ElementUnlockBonus=0.03f };
                case 3: return new EraEffect { Name=UILocalization.Get("era_force"), Description=UILocalization.Get("era_force_desc"), CultivationBonus=0.05f, EnergyGainBonus=0.05f, BreakthroughBonus=0.03f, CombatBonus=0.12f, LifeRegenBonus=0.05f, ElementUnlockBonus=0.02f };
                case 4: return new EraEffect { Name=UILocalization.Get("era_spacetime"), Description=UILocalization.Get("era_spacetime_desc"), CultivationBonus=0.15f, EnergyGainBonus=0.10f, BreakthroughBonus=0.10f, CombatBonus=0.05f, LifeRegenBonus=0.05f, ElementUnlockBonus=0.05f };
                case 5: return new EraEffect { Name=UILocalization.Get("era_spirit"), Description=UILocalization.Get("era_spirit_desc"), CultivationBonus=0.20f, EnergyGainBonus=0.05f, BreakthroughBonus=0.08f, CombatBonus=0.08f, LifeRegenBonus=0.05f, ElementUnlockBonus=0.08f };
                case 6: return new EraEffect { Name=UILocalization.Get("era_info"), Description=UILocalization.Get("era_info_desc"), CultivationBonus=0.10f, EnergyGainBonus=0.05f, BreakthroughBonus=0.05f, CombatBonus=0.05f, LifeRegenBonus=0.05f, ElementUnlockBonus=0.15f };
                case 7: return new EraEffect { Name=UILocalization.Get("era_concept"), Description=UILocalization.Get("era_concept_desc"), CultivationBonus=0.10f, EnergyGainBonus=0.10f, BreakthroughBonus=0.08f, CombatBonus=0.20f, LifeRegenBonus=0.10f, ElementUnlockBonus=0.10f };
                default: return new EraEffect { Name=UILocalization.Get("era_chaos"), Description=UILocalization.Get("judge_chaos_era_desc"), CultivationBonus=0f, EnergyGainBonus=0f, BreakthroughBonus=0f, CombatBonus=0f, LifeRegenBonus=0f, ElementUnlockBonus=0f };
            }
        }

        /// <summary>获取当前纪元效果</summary>
        public static EraEffect GetCurrentEraEffect()
        {
            if (_currentDominator != null) return GetEraEffect(_currentDominator.ElementGroup);
            return GetEraEffect(-1);
        }

        private static int _currentEra = 1;
        private const int MAX_TRUEGOD_COUNT = 3; // 13阶超神级：一个世界最多3个
        private const int MAX_ASCENDED_COUNT = 7; // 12阶真神级：一个世界最多7个
        private const int MAX_APOSTLE_COUNT = 64; // 10阶使徒级：一个世界最多64个
        private const int MAX_DOMAIN_LORD_COUNT = 16; // 11阶登神级：一个世界最多16个
        
        // 境界计数缓存：key=境界，value=存活数量
        // 突破/死亡时更新，避免每次都遍历所有单位
        private static readonly Dictionary<int, int> _tierCountCache = new Dictionary<int, int>();
        private static readonly Dictionary<int, List<Actor>> _tierActorsCache = new Dictionary<int, List<Actor>>();   // v0.39.47
        private static bool _tierCacheDirty = true; // 标记缓存是否需要重建
        private static float _lastTierCacheRebuild;                        // v0.39.47 上次重建时间
        private const float TIER_CACHE_REBUILD_INTERVAL = 0.5f;            // v0.39.47 重建最小间隔（防 O(n²)）
        
        private static EraDominator _currentDominator = null;
        // 纪元历史：key=纪元数，value=该纪元所有主宰列表（按时间顺序）
        private static readonly Dictionary<int, List<EraDominator>> _eraHistory =
            new Dictionary<int, List<EraDominator>>();

        /// <summary>获取当前纪元数（从1开始）</summary>
        public static int GetCurrentEra() { return _currentEra; }

        /// <summary>获取当前纪元主宰（null表示无主宰）</summary>
        public static EraDominator GetCurrentDominator() { return _currentDominator; }

        /// <summary>获取当前世界的真神数量（用缓存）</summary>
        public static int GetWorldTrueGodCount()
        {
            return GetTierCount(13);
        }

        /// <summary>获取当前世界的真神级（12阶）数量（用缓存）</summary>
        public static int GetWorldAscendedCount()
        {
            return GetTierCount(12);
        }

        /// <summary>获取指定境界的存活数量上限</summary>
        public static int GetTierCap(int tier)
        {
            if (tier >= 13) return MAX_TRUEGOD_COUNT;
            if (tier == 12) return MAX_ASCENDED_COUNT;
            if (tier == 11) return MAX_DOMAIN_LORD_COUNT;
            if (tier == 10) return MAX_APOSTLE_COUNT;
            return int.MaxValue; // 9阶及以下无限制
        }

        /// <summary>
        /// 启动时修剪溢出的高阶单位（两者结合方案）
        /// 如果超过上限+5，杀掉最弱小的，降到上限+5，然后自然淘汰
        /// </summary>
        public static void TrimTierOverflow()
        {
            try
            {
                // 检查13阶超神级
                int trueGodCount = GetWorldTrueGodCount();
                int trueGodCap = MAX_TRUEGOD_COUNT;
                int trueGodSoftCap = trueGodCap + 3; // 软上限=上限+3
                if (trueGodCount > trueGodSoftCap)
                {
                    TrimTierToSoftCap(13, trueGodSoftCap);
                }

                // 检查12阶真神级
                int ascendedCount = GetWorldAscendedCount();
                int ascendedCap = MAX_ASCENDED_COUNT;
                int ascendedSoftCap = ascendedCap + 3; // 软上限=上限+3
                if (ascendedCount > ascendedSoftCap)
                {
                    TrimTierToSoftCap(12, ascendedSoftCap);
                }

                // 检查11阶登神级
                int domainLordCount = CountAliveActorsAtTier(11);
                int domainLordCap = MAX_DOMAIN_LORD_COUNT;
                int domainLordSoftCap = domainLordCap + 3; // 软上限=上限+3
                if (domainLordCount > domainLordSoftCap)
                {
                    TrimTierToSoftCap(11, domainLordSoftCap);
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 修剪溢出高阶单位失败: {e.Message}");
            }
        }

        /// <summary>将指定境界的单位数量修剪到软上限（杀掉最弱小的）</summary>
        private static void TrimTierToSoftCap(int tier, int softCap)
        {
            var actorsAtTier = new List<Actor>();
            foreach (var actor in World.world.units)
            {
                if (actor == null || !actor.isAlive()) continue;
                int actorTier = CultivationData.GetRealmTier(actor);
                if ((tier >= 13 && actorTier >= 13) || (tier == 12 && actorTier == 12) || (tier == 11 && actorTier == 11))
                {
                    actorsAtTier.Add(actor);
                }
            }

            if (actorsAtTier.Count <= softCap) return;

            // 按战力排序（升序，最弱的在前）
            actorsAtTier.Sort((a, b) => CalculateCombatPower(a).CompareTo(CalculateCombatPower(b)));

            // 杀掉最弱小的，直到降到软上限
            int toKill = actorsAtTier.Count - softCap;
            string tierName = UILocalization.GetTierName(tier);
            DSDebug.Warning($"[GeneCultivation] {tierName}数量溢出（{actorsAtTier.Count}人），修剪最弱的{toKill}人，降到{softCap}人");

            for (int i = 0; i < toKill; i++)
            {
                var weakActor = actorsAtTier[i];
                if (weakActor != null && weakActor.isAlive())
                {
                    // 直接杀死（不触发战斗，因为是启动时的清理）
                    try
                    {
                        var killMethod = weakActor.GetType().GetMethod("kill",
                            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        if (killMethod != null)
                        {
                            killMethod.Invoke(weakActor, new object[] { null, null });
                        }
                    }
                    catch { }
                }
            }
        }

        /// <summary>计算单位的战力（用于挑战上位的胜率计算）</summary>
        /// <remarks>
        /// 战力 = 最大生命值 × (1 + 攻击力/100) × (1 + 境界加成) × (1 + 基因能量加成)
        /// 强者更容易获胜，但保留一定随机性（弱者也有逆袭的可能）
        /// </remarks>
        private static float CalculateCombatPower(Actor actor)
        {
            if (actor == null) return 1f;
            try
            {
                // 基础属性
                float maxHealth = actor.getMaxHealth();
                float attack = 0f;
                float defense = 0f;
                try
                {
                    // 通过反射获取攻击力和防御力（stats字典）
                    var statsField = actor.GetType().GetField("stats",
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (statsField != null)
                    {
                        var stats = statsField.GetValue(actor);
                        if (stats != null)
                        {
                            var attackProp = stats.GetType().GetProperty("attack");
                            var defenseProp = stats.GetType().GetProperty("defense");
                            if (attackProp != null) attack = (float)attackProp.GetValue(stats);
                            if (defenseProp != null) defense = (float)defenseProp.GetValue(stats);
                        }
                    }
                }
                catch { /* 反射失败时使用默认值 */ }

                // 境界加成：每阶+10%
                int tier = CultivationData.GetRealmTier(actor);
                float tierBonus = 1f + tier * 0.10f;

                // 基因能量加成（GE公式）
                float geBonus = 1f;
                try
                {
                    geBonus += Code.Core.GeneEnergyCalculator.GetDamageBonus(actor);
                }
                catch { /* GE计算失败时使用默认值 */ }

                // 战力 = 最大生命值 × (1 + 攻击力/100) × (1 + 防御力/200) × 境界加成 × 基因能量加成
                float power = maxHealth * (1f + attack / 100f) * (1f + defense / 200f) * tierBonus * geBonus;
                return Mathf.Max(1f, power);
            }
            catch
            {
                return 1f;
            }
        }

                /// <summary>
        /// 确保指定境界有空位。如果达到上限，随机杀死一个同境界单位腾出位置。
        /// 弱肉强食：高位阶名额有限，后来者要上位，旧人就得陨落。
        /// </summary>
        /// <param name="tier">目标境界</param>
        /// <param name="excludeActor">要突破的单位（不杀自己）</param>
        /// <returns>true表示有空位（或已杀出人空位），false表示无法腾出空位</returns>
        public static bool EnsureTierSlot(int tier, Actor excludeActor)
        {
            int cap = GetTierCap(tier);
            if (cap == int.MaxValue) return true; // 无限制境界

            // 计算当前境界的存活数量
            int currentCount = 0;
            if (tier >= 13)
                currentCount = GetWorldTrueGodCount();
            else if (tier == 12)
                currentCount = GetWorldAscendedCount();
            else if (tier == 11)
                currentCount = CountAliveActorsAtTier(11);
            else if (tier == 10)
                currentCount = CountAliveActorsAtTier(10);
            if (currentCount < cap) return true; // 还有空位

            // 年度挑战次数限制：每年最多触发MaxChallengesPerYear次挑战上位
            int currentYear = (int)(World.world.getCurWorldTime() / 365.0);
            if (currentYear != _lastChallengeYear)
            {
                _lastChallengeYear = currentYear;
                _yearlyChallengeCount = 0;
            }
            if (_yearlyChallengeCount >= MaxChallengesPerYear)
            {
                DSDebug.Verbose($"[GeneCultivation] {UILocalization.GetTierName(tier)}阶年度挑战次数已用完（{MaxChallengesPerYear}次），{excludeActor?.getName()} 今年无法挑战");
                return false;
            }
            _yearlyChallengeCount++;

            // 达到上限，突破者必须主动挑战一个同境界单位，胜者上位
            var candidates = new System.Collections.Generic.List<Actor>();

            // v0.39.47：优先用境界单位缓存（最多 0.5 秒旧），避免每次突破都扫全图找挑战者
            List<Actor> cachedAtTier;
            if (_tierActorsCache.TryGetValue(tier, out cachedAtTier) && cachedAtTier != null)
            {
                for (int i = 0; i < cachedAtTier.Count; i++)
                {
                    Actor a = cachedAtTier[i];
                    if (a == null || !a.isAlive() || a == excludeActor) continue;
                    int at = CultivationData.GetRealmTier(a);
                    if ((tier >= 13 && at >= 13) || (tier == 12 && at == 12) ||
                        (tier == 11 && at == 11) || (tier == 10 && at == 10))
                    {
                        candidates.Add(a);
                    }
                }
            }
            else
            {
                foreach (var actor in World.world.units)
                {
                    if (actor == null || !actor.isAlive()) continue;
                    if (actor == excludeActor) continue;
                    int actorTier = CultivationData.GetRealmTier(actor);
                    if ((tier >= 13 && actorTier >= 13) || 
                        (tier == 12 && actorTier == 12) || 
                        (tier == 11 && actorTier == 11) ||
                        (tier == 10 && actorTier == 10))
                    {
                        candidates.Add(actor);
                    }
                }
            }

            if (candidates.Count == 0)
            {
                DSDebug.Verbose($"[GeneCultivation] {tier}阶名额已满（{cap}人），但找不到可挑战的同阶单位，{excludeActor?.getName()} 无法突破");
                return false;
            }

            // 突破者选择一个同境界单位挑战（随机选择目标）
            Actor victim = candidates[UnityEngine.Random.Range(0, candidates.Count)];
            string tierName = UILocalization.GetTierName(tier);
            string victimName = victim.getName();
            string challengerName = excludeActor?.getName() ?? "未知";

            // 挑战者进入"破境之势"状态（临时属性加成，战斗结束后消失）
            // 11阶挑战12阶需要巨大加成，否则永远打不过
            try { excludeActor.addTrait(TraitManager.STATUS_BREAKTHROUGH_MOMENTUM); } catch { }

            // 直接触发原版战斗，让两个单位真的打，原版战斗系统自己决定胜负
            // 不再离线模拟算胜负
            StartChallengeDuelCoroutineReal(excludeActor, victim, tier);
            return true; // 暂时返回true，战斗结果在协程里处理
        }

        /// <summary>启动真正的原版战斗协程（不提前算胜负，让原版战斗系统自己打）</summary>
        private static void StartChallengeDuelCoroutineReal(Actor challenger, Actor defender, int tier)
        {
            try
            {
                // 找到AnnualTickDriver实例
                var driver = GameObject.FindObjectOfType<Code.Core.AnnualTickDriver>();
                if (driver != null)
                {
                    driver.StartCoroutine(driver.ChallengeDuelRealCoroutine(challenger, defender, tier));
                }
                else
                {
                    DSDebug.Warning("[GeneCultivation] 找不到AnnualTickDriver，挑战战斗无法启动");
                }
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 启动战斗协程失败: {e.Message}");
            }
        }

                        /// <summary>获取纪元名称（动态：第N纪元·当前主宰名；无主宰则第N纪元·混沌）</summary>
        public static string GetEraName(int era)
        {
            if (era == _currentEra && _currentDominator != null)
                return string.Format(UILocalization.Get("judge_era_name_format"), era, _currentDominator.Name);
            // 历史纪元：取该纪元最后一个主宰
            if (_eraHistory.TryGetValue(era, out var list) && list.Count > 0)
                return string.Format(UILocalization.Get("judge_era_name_format"), era, list[list.Count - 1].Name);
            return string.Format(UILocalization.Get("judge_era_chaos_format"), era);
        }

        /// <summary>挑战失败进入虚弱期：全属性降低50%，能量恢复降低，持续20年，期间无法再次挑战主宰</summary>
        private static void ExileChallenger(Actor actor)
        {
            try
            {
                // 添加虚弱期状态效果（持续20年，期间无法再次挑战主宰）
                try
                {
                    DSReflectionHelper.SafeAddStatusEffect(actor, "ds_era_weakened", 1200f, true);
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 挑战主宰失败，进入虚弱期（20年）");
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ExileChallenger 异常: " + dsEx.Message); }

                // 通知
                try
                {
                    Code.Core.DSNotificationManager.NotifyMajor(UILocalization.Get("judge_challenge_failed_title"),
                        string.Format(UILocalization.Get("judge_challenge_failed_desc"), Code.Realm.TitleSuffixManager.GetBaseName(actor), _currentDominator.Name));
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ExileChallenger 异常: " + dsEx.Message); }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"虚弱期处理失败: {e.Message}");
            }
        }

        /// <summary>设置当前主宰并记录到历史</summary>
        private static void SetDominator(Actor actor, float energy, int elements)
        {            // 移除旧主宰的加成状态和专属特质（如果有）
            if (_currentDominator != null)
            {
                try
                {
                    long oldActorId = long.Parse(_currentDominator.ActorId);
                    Actor oldActor = FindActorById(oldActorId);
                    if (oldActor != null && oldActor.isAlive())
                    {
                        Code.Core.DSStatusManager.RemoveEraDominatorBuff(oldActor);
                        // 移除旧主宰的专属特质
                        try
                        {
                            oldActor.removeTrait("ds_era_dominator_trait");
                        }
                        catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetDominator 异常: " + dsEx.Message); }
                    }
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetDominator 异常: " + dsEx.Message); }
            }

            // 获取主宰的主要基因染色体（从已解锁基因中选择出现最多的染色体）
            int dominatorGroup = 0;
            try {
                var unlocked = CultivationData.GetUnlockedElements(actor);
                if (unlocked != null && unlocked.Count > 0) {
                    int[] groupCount = new int[8];
                    foreach (string eid in unlocked) {
                        var elem = ElementDef.GetById(eid);
                        if (elem != null) groupCount[elem.Group]++;
                    }
                    int maxCount = 0;
                    for (int i = 0; i < 8; i++) {
                        if (groupCount[i] > maxCount) { maxCount = groupCount[i]; dominatorGroup = i; }
                    }
                }
            } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetDominator 异常: " + dsEx.Message); }

            _currentDominator = new EraDominator
            {
                Name = actor.getName(),
                ActorId = ActorDataAccessor.GetData(actor).id.ToString(),
                Energy = energy,
                ElementCount = elements,
                AscendTime = (long)Code.Core.DSReflectionHelper.GetWorldTime(),
                ElementGroup = dominatorGroup
            };
            // 记录到当前纪元历史
            if (!_eraHistory.ContainsKey(_currentEra))
                _eraHistory[_currentEra] = new List<EraDominator>();
            _eraHistory[_currentEra].Add(_currentDominator);
            // 给新主宰添加纪元主宰加成状态
            Code.Core.DSStatusManager.AddEraDominatorBuff(actor);

            // 给新主宰添加纪元主宰专属唯一特质
            try
            {
                actor.addTrait("ds_era_dominator_trait");
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 获得纪元主宰专属特质");
            }
            catch (Exception e)
            {
                DSDebug.Warning($"添加纪元主宰特质失败: {e.Message}");
            }
        }

                /// <summary>统一处理超神诞生（所有突破到13阶的入口都调这个）</summary>
        public static void HandleTrueGodBirth(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;
            try
            {
                // v0.18.52 移动语义：登神不再自动入圣所（圣所=主动移入的移动仓，单位登神后留在当前世界）
                RealmMechanics.OnTrueGodAscended(actor);
                // 对接原版时代系统：突破超神级时自动切换到超神纪元
                Code.Realm.EraBridge.OnTranscendenceBreakthrough(13);

                // 突破通知（v0.26.66：通知与纪事各自 try——一条文案出错不该吃掉纪事记录）
                try
                {
                    DSNotificationManager.NotifyMajor(UILocalization.Get("judge_true_god_ultimate"),
                        UILocalization.Format("judge_true_god_ultimate_desc", Code.Realm.TitleSuffixManager.GetBaseName(actor)));
                }
                catch (Exception noticeEx) { DSDebug.Warning("[超神诞生] 通知失败: " + noticeEx.Message); }

                try
                {
                    DSEventManager.RecordEvent(
                        DSEventType.Divine,
                        UILocalization.Get("judge_true_god_birth_title"),
                        UILocalization.Format("judge_true_god_birth_desc", Code.Realm.TitleSuffixManager.GetBaseName(actor)),
                        Code.Realm.TitleSuffixManager.GetBaseName(actor),
                        ActorDataAccessor.GetData(actor).id, 13, actor);
                }
                catch (Exception recEx) { DSDebug.Warning("[超神诞生] 纪事记录失败: " + recEx.Message); }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"超神诞生处理失败: {e.Message}");
            }
        }

        /// <summary>主宰陨落：纪元更迭（纪元数+1，进入新纪元等待新主宰）</summary>
        public static void OnDominatorDeath(string actorId)
        {            // 移除陨落主宰的加成状态
            try
            {
                long deadActorId = long.Parse(actorId);
                Actor deadActor = FindActorById(deadActorId);
                if (deadActor != null)
                {
                    Code.Core.DSStatusManager.RemoveEraDominatorBuff(deadActor);
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] OnDominatorDeath 异常: " + dsEx.Message); }

            if (_currentDominator == null || _currentDominator.ActorId != actorId) return;

            string deadName = _currentDominator.Name;
            _currentDominator = null;
            _currentEra++;
            DSDebug.Verbose($"[GeneCultivation] {deadName} 陨落，第{_currentEra - 1}纪元终结，第{_currentEra}纪元开启（混沌无主）");
        }

        /// <summary>获取某纪元的主宰历史列表</summary>
        public static List<EraDominator> GetEraHistory(int era)
        {
            return _eraHistory.TryGetValue(era, out var list) ? list : new List<EraDominator>();
        }

        /// <summary>重置纪元（新世界/读档时调用）</summary>
        public static void ResetEras()
        {
            _currentEra = 1;
            _currentDominator = null;
            _eraHistory.Clear();
        }

        // ============================================================
        //  超神纪元注册（参考Avb超级特质包虚无纪元实现）
        //  创建WorldAgeAsset  设置属性  添加到AssetManager.era_library
        //  真神降世/主宰变更时切换到此纪元
        // ============================================================

        private static bool _trueGodEraRegistered = false;

        // 年度挑战次数限制：每年最多触发N次挑战上位，避免一年死一堆人
        private static int _yearlyChallengeCount = 0;
        private static int _lastChallengeYear = -1;
        private const int MaxChallengesPerYear = 3; // 每年最多3次挑战上位

        /// <summary>注册超神纪元到游戏原生era_library（参考Avb虚无纪元实现）</summary>
        public static void RegisterTranscendentEra()
        {
            if (_trueGodEraRegistered) return;
            try
            {
                WorldAgeAsset trueGodEra = new WorldAgeAsset();
                trueGodEra.id = "age_ds_transcendent";
                trueGodEra.path_icon = "otherAssets/iconAgeTrueGod";
                trueGodEra.path_background = "otherAssets/ageTrueGodBackground";
                trueGodEra.title_color = Toolbox.makeColor("#6B8EFF");
                // 注意：WorldAgeAsset.rate 原版 0.51.4 无任何消费处（死字段），不设置。
                // "修炼速度提升"类效果不做承诺——超神纪元实际效果 = 登神单位协调效应（基因属性翻倍）+ 植被生长加成 + 神圣粒子特效。
                trueGodEra.overlay_darkness = false;
                trueGodEra.era_effect_overlay_alpha = 0.3f;
                trueGodEra.cloud_interval = 5f; // 云生成间隔从1.5秒改为5秒，减少乌云密度
                trueGodEra.bonus_biomes_growth = 1;
                trueGodEra.special_effect_interval = 8f; // 粒子特效间隔8秒
                trueGodEra.clouds = Toolbox.splitStringIntoList("cloud_magic#1"); // 魔法云从3个减为1个，去掉闪电云
                // 添加超神纪元粒子特效（神圣光芒+附魔闪光）
                trueGodEra.special_effect_action = (WorldAgeAction)Delegate.Combine(
                    trueGodEra.special_effect_action,
                    new WorldAgeAction(TrySpawnDivineParticles));
                AssetManager.era_library.add(trueGodEra);
                _trueGodEraRegistered = true;
                DSDebug.Verbose("[GeneCultivation] 超神纪元已注册到era_library（id=age_ds_transcendent，紫蓝冷色调，神圣粒子特效）");
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 超神纪元注册失败: " + e.Message);
            }
        }

        /// <summary>超神纪元粒子特效：随机在地图上生成程序化神圣星光粒子
        /// v0.21.46 全程序化：替代原版 fx_enchanted_sparkle / fx_cast_top_blue / fx_building_sparkle</summary>
        private static void TrySpawnDivineParticles()
        {
            try
            {
                if (!MapBox.isRenderGameplay()) return;
                // 30%概率生成粒子特效
                if (UnityEngine.Random.value >= 0.3f) return;

                // 在地图随机位置生成
                int x = UnityEngine.Random.Range(0, Mathf.Max(1, MapBox.width - 1));
                int y = UnityEngine.Random.Range(0, Mathf.Max(1, MapBox.height - 1));
                Vector2 pos = new Vector2(x + 0.5f, y + 0.5f);

                // 随机神圣星光形态：星(20) / 光(7) / 符印(21)
                int[] glyphs = { 20, 7, 21 };
                int glyph = glyphs[UnityEngine.Random.Range(0, glyphs.Length)];
                int seed = x * 131 + y * 17 + glyph * 7;
                var frames = Code.Combat.Fx.CombatFxArt.MakePrototypeFrames(seed, glyph, -1, 3);
                if (frames == null || frames.Length == 0) return;

                float fw = frames[0].rect.width; if (fw <= 0f) fw = 64f;
                float life = UnityEngine.Random.Range(0.8f, 1.8f);
                var p = Code.Combat.Fx.CombatFxCore.Spawn(frames, pos, 1f / fw, life,
                    Code.Combat.Fx.FxLayer.Over, 4);
                if (p != null)
                {
                    float sz = UnityEngine.Random.Range(0.15f, 0.35f);
                    p.Sized(sz, sz);
                    p.Spin = UnityEngine.Random.Range(-60f, 60f);
                    // 神圣金白 / 天蓝 / 暖金 三色随机
                    Color c = UnityEngine.Random.value < 0.5f
                        ? new Color(1f, 0.9f, 0.5f, 0.85f)
                        : new Color(0.6f, 0.8f, 1f, 0.8f);
                    p.Color(c, new Color(c.r, c.g, c.b, 0f));
                    p.Fps = 8f;
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[GeneCultivation] 超神纪元粒子特效生成失败: " + e.Message);
            }
        }

        /// <summary>切换到超神纪元（真神降世/主宰变更时调用）</summary>
        public static void SwitchToTrueGodEra()
        {            // 没有真神则锁住超神纪元，不能切换
            if (!RealmFeatures.HasTrueGodInWorld())
            {
                DSDebug.Verbose("[GeneCultivation] 世界上没有真神，超神纪元已锁定，无法切换");
                return;
            }

            try
            {
                var eraManager = Code.Core.DSReflectionHelper.GetEraManager();
                if (eraManager == null) return;
                var setAgeMethod = eraManager.GetType().GetMethod("setCurrentAge",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (setAgeMethod != null)
                {
                    var trueGodAge = AssetManager.era_library.get("age_ds_transcendent");
                    if (trueGodAge != null)
                    {
                        setAgeMethod.Invoke(eraManager, new object[] { trueGodAge, true });
                        DSDebug.Verbose("[GeneCultivation] 已切换到超神纪元");
                    }
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[GeneCultivation] 切换超神纪元失败（不影响动态纪元显示）: " + e.Message);
            }
        }

        // ============================================================
        //  原版纪元系统接入
        //  原版API：era_manager.prepare() + era_manager.getCurrentAge().id
        // ============================================================

        // ============================================================
        //  凡人觉醒
        // ============================================================

        /// <summary>
        /// 觉醒资格判定：仅智慧生物（isSapient）或（开启动物觉醒时）动物可修炼。
        /// 船、树、石、建筑等非生物单位（unit_other / 非动物非智慧）一律排除，
        /// 防止出现"船也能修炼突破获得境界称号"的异常。
        /// </summary>
        public static bool CanAwaken(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return false;
            if (actor.isSapient()) return true; // 智慧生物（人类/精灵/矮人等文明种族）
            if (actor.isAnimal()) return Code.Core.GeneCultivationConfig.EnableAnimalAwakening; // 动物受配置控制
            // v0.28.44：虫族（Zerg 模组）单位视为可修炼生物，受独立开关控制
            if (Code.Compat.ZergCompat.AllowAwaken(actor)) return true;
            return false; // 船/树/石/建筑等非生物单位
        }

        /// <summary>
        /// 凡人觉醒为觉醒超能者。由年度Tick按概率触发。
        /// 觉醒时随机锁定超能体系（终身不可更换），初始化1阶能力掌控度。
        /// </summary>
        public static bool AwakenMortal(Actor actor)
        {
            if (actor == null || !actor.isAlive())
            {
                DSDebug.Warning("[GeneCultivation] AwakenMortal: actor为null或已死亡");
                return false;
            }
            if (!CanAwaken(actor))
            {
                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: {actor.getName()}不是可修炼生物（船/树/石/建筑等），拒绝觉醒");
                return false;
            }
            if (CultivationData.IsAscended(actor))
            {
                DSDebug.Warning($"[GeneCultivation] AwakenMortal: {actor.getName()}已经是超能者");
                return false;
            }

            try
            {
                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: 开始觉醒 {actor.getName()}");

        // v0.28.45：虫族按当前种族推断初始阶位（幼虫 1 阶、雷兽 12 阶……）
        int startTier = 1;
        try { startTier = Code.Compat.ZergEvolution.InitialTierFor(actor); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        CultivationData.SetRealmTier(actor, startTier);
                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: 设置境界=1成功");

                CultivationData.SetEnergy(actor, _qiThresholds[1]);
                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: 设置超能能量={_qiThresholds[1]}成功");

                // 天赋异禀：极低概率（5%）额外随机获得一个基因（觉醒第二基因）
                // 该基因所属染色体决定超神纪元效果（若此人日后成神）

                // 同步Trait（境界特质，体系只存在元数据中，不授予特质）
                TraitManager.SetRealmTrait(actor, 1);
                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: 设置境界特质成功");

                // 超能体系已由基因系统取代（无独立体系概念与特质）

                //  现代超能体系：觉醒时初始化能力掌控度为0
                //  替代原来的"掌握1阶全套印记"逻辑
                //  掌控度通过使用境界技能和年度修炼提升，达到100才能突破
                CultivationData.SetMastery(actor, 0f);
                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: 初始化能力掌控度成功");
                //  设定：基因觉醒必须是修炼的起点，100%获得基因基因（elem_gene，生命染色体第1表达层级，一切超能的根源）
                // 基因系统：觉醒时获得主控基因，后续通过修炼获得更多基因
                CultivationData.UnlockElement(actor, "gene_cell_division");
                CultivationData.SetAwakened(actor, true);

                // 三系统联动·觉醒定相（v0.17.0 新增，不影响现有觉醒流程）：
                // 桥A：读原版基因（亚种 nucleus 染色体，只读）同步染色体亲和/标签亲和 → custom_data
                // 桥C：按亲和加权分配元素系超能（ds_prototype，终身锁定）；觉醒即通知玩家
                try
                {
                    Code.Realm.Prototype.GeneAffinityBridge.SyncAffinities(actor);
                    string newProto = Code.Realm.Prototype.GeneAffinityBridge.RollPrototype(actor);
                    if (!string.IsNullOrEmpty(newProto))
                    {
                        var protoDef = Code.Realm.Prototype.PrototypeRegistry.Get(newProto);
                        if (protoDef != null)
                        {
                            // v0.18.96 觉醒不再全局播报（凡人觉醒不构成世界事件，避免刷屏）
                            Code.Core.DSDebug.Verbose("[GeneCultivation] " + actor.getName() + " 觉醒超能=" + protoDef.NameZh);
                        }
                    }
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 觉醒定相异常: " + dsEx.Message); }

                // v0.26.17 超能基因（SRC-α 超能基因）：觉醒定相 = 本源条件显现，1 阶觉醒即自动解锁
                try
                {
                    CultivationData.UnlockGene(actor, ElementDef.SuperSourceGeneId);
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 超能基因觉醒解锁异常: " + dsEx.Message); }

                // 觉醒之心：基因觉醒的标志特质（v0.15.0 起由觉醒流程授予，不再随 9 阶境界自动发放）
                try
                {
                    if (!actor.hasTrait(TraitManager.TIER_AWAKENED_HEART))
                        actor.addTrait(TraitManager.TIER_AWAKENED_HEART, false);
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] AwakenMortal 觉醒之心授予异常: " + dsEx.Message); }

                // 极低概率额外获得随机基因（天赋异禀，5%）
                // v0.17.0 起按桥A染色体亲和加权：原版基因亲和高的染色体优先获得基因（遗传底材→觉醒倾向）
                if (UnityEngine.Random.value <= 0.05f)
                {
                    var bonusElements = ElementDef.AllElements.Where(e => e.Period <= 6 && e.Id != "gene_cell_division" && !CultivationData.IsElementUnlocked(actor, e.Id)).ToList();
                    if (bonusElements != null && bonusElements.Count > 0)
                    {
                        int bonusIndex = 0;
                        try
                        {
                            // 均匀随机（染色体亲和已废弃）
                            bonusIndex = UnityEngine.Random.Range(0, bonusElements.Count);
                        }
                        catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 天赋异禀随机异常: " + dsEx.Message); bonusIndex = UnityEngine.Random.Range(0, bonusElements.Count); }
                        var bonusElement = bonusElements[bonusIndex];
                        CultivationData.UnlockElement(actor, bonusElement.Id);
                        DSDebug.Verbose($"[GeneCultivation] AwakenMortal: 天赋异禀！额外获得基因={bonusElement.NameZh}({bonusElement.Id})");
                    }
                }

                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: 基因觉醒，基因觉醒成功");

                // 检查基因连锁效果（v0.47.9：用缓存版单趟计算，避免这里再分配一份连锁列表）
                GeneLinkageSystem.RefreshLinkageCaches(actor);

                DSDebug.Verbose($"[GeneCultivation] AwakenMortal: {actor.getName()}觉醒成功！");

                //  统计钩子：记录觉醒年份 + 全局觉醒计数
                try
                {
                    int awakenYear = World.world != null ? (int)(World.world.getCurWorldTime() / 365.0) : 0;
                    CultivationData.SetAwakeningYear(actor, awakenYear);
                    DSGlobalStats.IncrementAwakeningCount();
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] AwakenMortal 异常: " + dsEx.Message); }

                //  先驱者记录：第一个超能者（1阶）也要记录
                try
                {
                    bool isFirstAwakened = CheckAndRecordPioneer(actor, 1);
                    if (isFirstAwakened)
                    {
                        string actorName = TitleSuffixManager.ExtractBaseName(actor.getName());
                        string tierName = UILocalization.GetTierName(1);
                        DSNotificationManager.NotifyInfo(
                            DSEventTexts.GetPioneerFullTitle(actorName, 1), ZergColor(actor));
                        DSEventManager.RecordEvent(
                            DSEventType.Breakthrough,
                            DSEventTexts.GetPioneerHistoryTitle(actorName, 1),
                            DSEventTexts.GetPioneerHistoryDesc(actorName, 1, tierName),
                            Code.Realm.TitleSuffixManager.GetBaseName(actor),
                            ActorDataAccessor.GetData(actor).id, 1, actor);
                        DSDebug.Verbose("[GeneCultivation] " + actorName + " 成为世界首位超能者！");
                    }
                }
                catch (Exception e)
                {
                    DSDebug.Warning("首位超能者记录失败: " + e.Message);
                }

                // v0.27.36 觉醒升级动画：基因觉醒（1阶初醒金柱）
                PlayBreakthroughAscension(actor, 1);

                return true;
            }
            catch (Exception e)
            {
                DSDebug.Error($"[GeneCultivation] AwakenMortal异常: {actor.getName()}, {e.Message}\n{e.StackTrace}");
                return false;
            }
        }

        // ============================================================
        //  晋升条件判定（三大硬性条件，文档9.4节）
        // ============================================================

        /// <summary>
        /// 检查是否满足晋升到下一阶的六大条件（现代超能体系）：
        /// 1. 超能能量达到该阶门槛（指数增长）
        /// 2. 能力掌控度达到100%（通过使用境界技能和年度修炼提升）
        /// 3. 基因图谱当前境界核心节点全部解锁（分支节点为可选强化）
        /// 4. 失控指数 < 70（失控过高无法稳定突破）
        /// 5. 8阶以上需要深度觉醒经验 >= 100
        /// 额外限制：13阶超神级基于基因系统判定
        /// </summary>
        public static bool CanBreakthrough(Actor actor, out BreakthroughResult failReason)
        {
            failReason = BreakthroughResult.Invalid;
            if (actor == null || !actor.isAlive()) return false;

            // 终身禁赛：同阶挑战逃跑过的单位不能再突破
            if (CultivationData.IsLifetimeBanned(actor))
            {
                failReason = BreakthroughResult.Fail_LifetimeBanned;
                return false;
            }

            int currentTier = CultivationData.GetRealmTier(actor);
            if (currentTier <= 0)
            {
                failReason = BreakthroughResult.Invalid;
                return false;
            }

            int nextTier = currentTier + 1;
            if (nextTier > 13)
            {
                failReason = BreakthroughResult.AlreadyMax;
                return false;
            }

            // 条件：突破到12阶（真神级）必须有足够信仰（至少200个信徒）
            if (nextTier == 12 && !VanillaIntegration.HasEnoughFaithForGodhood(actor))
            {
                failReason = BreakthroughResult.Fail_AscensionLocked;
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 信仰不足（需至少200个信徒），无法突破真神级");
                return false;
            }

            //  成神可能性判定：突破到13阶（超神级）需要满足基因成神条件
            // 每个基因同级，不需要真理基因
            if (nextTier == 13 && !TraitManager.CanAscendToGod(actor))
            {
                failReason = BreakthroughResult.Fail_AscensionLocked;
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 成神条件未满足（需≥12个基因、失控<50、深度觉醒经验≥500000），无法成神");
                return false;
            }

            // 高位阶名额限制：使徒级(10阶)最多64人，登神级(11阶)最多16人，真神级(12阶)最多7人，超神级(13阶)最多3人
            // 弱肉强食：名额已满时，后来者挑战上位，随机击杀一个同阶单位腾出位置
            if (nextTier >= 10 && !EnsureTierSlot(nextTier, actor))
            {
                failReason = BreakthroughResult.Fail_AscensionLocked;
                DSDebug.Verbose($"[GeneCultivation] {UILocalization.GetTierName(nextTier)}名额已满且无法腾出位置，{actor.getName()} 无法突破");
                return false;
            }

            // 条件1：超能能量达标
            if (CultivationData.GetEnergy(actor) < _qiThresholds[nextTier])
            {
                failReason = BreakthroughResult.Fail_Qi;
                return false;
            }

            // 条件2：能力掌控度达到100（现代超能体系，替代印记）
            //  通过使用境界技能和年度修炼提升掌控度
            if (!CultivationData.HasCompleteMastery(actor))
            {
                failReason = BreakthroughResult.Fail_Mastery;
                return false;
            }

            // 条件2.5：基因图谱核心节点解锁——v0.41.1 已移除该条件（方案B：不再限制基因数量）

            // 条件3：失控指数 < 70（失控过高无法稳定突破）
            if (CultivationData.GetTurbulence(actor) >= 70f)
            {
                failReason = BreakthroughResult.Fail_Turbulence;
                return false;
            }

            // 条件4：高阶突破需要深度觉醒经验（8阶以上）
            // v0.19.16 西幻级难度：8阶5万、10阶20万、12阶100万（原5千/3万/20万）
            if (nextTier >= 8 && CultivationData.GetEnlightenmentExp(actor) < 20000f)   // v0.32.2：5万→2万
            {
                failReason = BreakthroughResult.Fail_Enlightenment;
                return false;
            }

            //  条件5：高境界突破门槛增加（10阶以上）
            // 10阶以上：深度觉醒>=200000
            if (nextTier >= 10 && CultivationData.GetEnlightenmentExp(actor) < 80000f)   // v0.32.2：20万→8万
            {
                failReason = BreakthroughResult.Fail_Enlightenment;
                return false;
            }
            // 12阶以上：深度觉醒>=1000000
            if (nextTier >= 12 && CultivationData.GetEnlightenmentExp(actor) < 300000f)   // v0.32.2：100万→30万
            {
                failReason = BreakthroughResult.Fail_Enlightenment;
                return false;
            }

            //  条件6：本质+机制基因分布要求（新基因组系统核心）
            // 基因是随机挂载的，正规突破要求本质和机制都要有足够数量（不能偏科）
            int essenceCount = Code.Realm.Genome.GenomeEffects.GetGroupGeneCount(actor, 0, 0);   // 本质基因数量
            int mechanismCount = Code.Realm.Genome.GenomeEffects.GetGroupGeneCount(actor, 1, 0); // 机制基因数量

            int requiredEssence = 0;
            int requiredMechanism = 0;
            if (nextTier >= 7) { requiredEssence = 2; requiredMechanism = 1; }
            if (nextTier >= 8) { requiredEssence = 3; requiredMechanism = 2; }
            if (nextTier >= 9) { requiredEssence = 4; requiredMechanism = 3; }
            if (nextTier >= 10) { requiredEssence = 5; requiredMechanism = 4; }
            if (nextTier >= 11) { requiredEssence = 7; requiredMechanism = 5; }
            if (nextTier >= 12) { requiredEssence = 10; requiredMechanism = 7; }
            if (nextTier >= 13) { requiredEssence = 15; requiredMechanism = 10; }

            if (essenceCount < requiredEssence || mechanismCount < requiredMechanism)
            {
                failReason = BreakthroughResult.Fail_GeneGraph;
                return false;
            }

            failReason = BreakthroughResult.Success;
            return true;
        }

        // ============================================================
        //  突破执行
        // ============================================================

        /// <summary>执行正规突破（满足三大硬性条件后调用）</summary>
        public static BreakthroughResult DoBreakthrough(Actor actor)
        {
            if (!CanBreakthrough(actor, out var reason))
                return reason;

            int nextTier = CultivationData.GetRealmTier(actor) + 1;
            int currentTier = nextTier - 1;

            //  突破风险判定（现代超能体系特色）
            // 境界越高，突破风险越大；失控指数越高，失败概率越大
            float riskChance = GetBreakthroughRiskChance(nextTier, CultivationData.GetTurbulence(actor));

            //  纪元突破加成：真神/超神纪元的主宰染色体降低全球突破失败率（幅度3%~10%）
            float eraBreakBonus = Code.Core.GeneEnergyCalculator.GetEraBreakthroughBonus();
            if (eraBreakBonus > 0f) riskChance = Mathf.Max(0f, riskChance - eraBreakBonus);

            //  13阶超神级全局影响：全球超能者突破成功率+5%（风险-5%），仅对9阶以下生效（高阶突破不应被真神光环大幅稀释难度）
            if (RealmFeatures.HasTrueGodInWorld() && currentTier <= 9)
            {
                riskChance -= 0.05f;
            }

            riskChance = Mathf.Clamp(riskChance, 0.03f, 0.95f); // v0.19.16 最低3%失败率，最高95%

            if (UnityEngine.Random.value < riskChance)
            {
                //  突破失败惩罚（v0.19.16 西幻级阶梯式加重：高阶失败九死一生）
                float currentTurb = CultivationData.GetTurbulence(actor);
                float currentEnergy = CultivationData.GetEnergy(actor);
                float currentMastery = CultivationData.GetMastery(actor);

                if (nextTier <= 5)
                {
                    // 低阶（1-5）：失控+15，能量-30%
                    CultivationData.SetTurbulence(actor, currentTurb + 15f);
                    CultivationData.SetEnergy(actor, currentEnergy * 0.7f);
                }
                else if (nextTier <= 9)
                {
                    // 中阶（6-9）：失控+30，能量-50%，掌控度-15
                    CultivationData.SetTurbulence(actor, currentTurb + 30f);
                    CultivationData.SetEnergy(actor, currentEnergy * 0.5f);
                    CultivationData.SetMastery(actor, Mathf.Max(0f, currentMastery - 15f));
                }
                else if (nextTier <= 12)
                {
                    // 高阶（10-12）：失控+50，能量-70%，掌控度-30，30%概率境界跌落
                    CultivationData.SetTurbulence(actor, currentTurb + 50f);
                    CultivationData.SetEnergy(actor, currentEnergy * 0.3f);
                    CultivationData.SetMastery(actor, Mathf.Max(0f, currentMastery - 30f));
                    if (UnityEngine.Random.value <= 0.30f && nextTier > 1)
                    {
                        // 30%概率境界跌落（原10%）
                        int fallenTier = nextTier - 2;
                        CultivationData.SetRealmTier(actor, fallenTier);
                        TraitManager.SetRealmTrait(actor, fallenTier);
                        DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 突破失败导致境界跌落至{fallenTier}阶！");
                    }
                }
                else
                {
                    // 13阶（超神级）：失控+80，能量-90%，深度觉醒-70%，50%概率掉阶，20%概率死亡
                    CultivationData.SetTurbulence(actor, currentTurb + 80f);
                    CultivationData.SetEnergy(actor, currentEnergy * 0.1f);
                    float enlightExp = CultivationData.GetEnlightenmentExp(actor);
                    CultivationData.SetEnlightenmentExp(actor, enlightExp * 0.3f);
                    if (UnityEngine.Random.value <= 0.50f && nextTier > 1)
                    {
                        int fallenTier = nextTier - 2;
                        CultivationData.SetRealmTier(actor, fallenTier);
                        TraitManager.SetRealmTrait(actor, fallenTier);
                        DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 超神突破失败导致境界跌落至{fallenTier}阶！");
                    }
                    if (UnityEngine.Random.value <= 0.20f)
                    {
                        // 20%概率突破失败死亡（逆天而行遭天谴）
                        try { actor.dieSimpleNone(); } catch { }
                        DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 超神突破失败·天谴死亡！");
                        return BreakthroughResult.Fail_Risk;
                    }
                }

                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 突破到{nextTier}阶失败！惩罚按境界阶梯式加重");
                return BreakthroughResult.Fail_Risk;
            }

            // 突破成功
            CultivationData.SetRealmTier(actor, nextTier);
                // v0.28.34：突破成功 → 四档晋升演出（纯视觉，不改数据）
                try { Code.Combat.Fx.CombatFxDirector.BreakthroughCeremony(actor, nextTier); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                // v0.28.45：虫族突破 → 原地换种族（保留名字与修炼数据）
                try { Code.Compat.ZergEvolution.TryEvolve(actor, nextTier); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            TraitManager.SetRealmTrait(actor, nextTier);
            // 立即应用境界特性：补全从1阶到新阶位的所有机制（跳阶突破不遗漏中间阶位）
            RealmFeatures.ApplyAllRealmFeaturesUpTo(actor, nextTier);

            //  组织贡献：突破境界额外+100
            try { if (CultivationData.GetSectRank(actor) > 0) CultivationData.AddSectContribution(actor, 100f); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoBreakthrough 组织贡献异常: " + dsEx.Message); }

            //  触发境界突破事件（天劫、异象、全局效果等）
            RealmEvents.OnBreakthrough(actor, nextTier);

            //  基因突变：突破境界时大概率发生基因突变（消耗能量）
            try { Code.Core.GeneMutationSystem.MutateOnBreakthrough(actor, nextTier); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoBreakthrough 异常: " + dsEx.Message); }

            //  原版深度交互：突破成功后授予对应境界的原版特质（strong/fast/smart/blessed等）
            VanillaInteractionManager.GrantVanillaTraitsForRealm(actor, nextTier);

            //  寿命加成：高境界超能者寿命更长（基因优化带来的寿命延长）
            VanillaInteractionManager.ApplyLifespanBonus(actor, nextTier);

            //  现代超能体系：突破后重置能力掌控度为0（开始掌握新境界的能力）
            //  替代原来的"自动掌握印记"逻辑
            CultivationData.ResetMasteryOnBreakthrough(actor);

            //  境界挂钩状态特质自动授予（关键修复：之前缺少这个互动）
            GrantTierLinkedStatusTraits(actor, nextTier);

            //  境界技能授予：每阶突破掌握对应超能状态（之前技能注册了但无人授予，形同虚设）
            DSStatusManager.AddTierAbility(actor, nextTier);

            //  动物开启智慧：非智慧生物达到3阶（强化者）后自动获得高级脑功能区·文明化特质
            // 现代超能体系特色：超能可以让动物开启高级脑功能区，变成智慧生物
            GrantAnimalIntelligence(actor, nextTier);

            //  真神诞生：统一处理（跨存档+立教+纪元+通知）
            if (nextTier == 13) HandleTrueGodBirth(actor);

            //  先驱记录 + 突破通知（13阶超神级已单独处理，此处跳过13阶避免双重记录；重大境界分支已删除，10/11阶走普通突破格式）
            if (nextTier < 13)
            {
                try
                {
                bool isFirst = CheckAndRecordPioneer(actor, nextTier);
                string tierName = UILocalization.GetTierName(nextTier);

                if (isFirst)
                {
                    // 先驱（任意阶首个突破者，使用DSEventTexts文案管理器）
                    string pioneerFullTitle = DSEventTexts.GetPioneerFullTitle(TitleSuffixManager.ExtractBaseName(actor.getName()), nextTier);
                    string pioneerHistoryTitle = DSEventTexts.GetPioneerHistoryTitle(TitleSuffixManager.ExtractBaseName(actor.getName()), nextTier);
                    string pioneerHistoryDesc = DSEventTexts.GetPioneerHistoryDesc(TitleSuffixManager.ExtractBaseName(actor.getName()), nextTier, tierName);

                    // v0.40.6：虫族 → 紫色（走 WorldTip 颜色参数，文本标签不生效）
                    DSNotificationManager.NotifyInfo(pioneerFullTitle, ZergColor(actor));
                    DSEventManager.RecordEvent(
                        DSEventType.Breakthrough,
                        pioneerHistoryTitle,
                        pioneerHistoryDesc,
                        Code.Realm.TitleSuffixManager.GetBaseName(actor),
                        ActorDataAccessor.GetData(actor).id, nextTier, actor, true); // suppressNotification：已手动弹过短通知，避免RecordEvent用历史标题补发长中央大字
                    // 播放突破音乐（如果安装了God's Gramophone模组）
                }
                else if (nextTier >= 8)
                {
                    // 普通突破（非先驱）：只有8阶及以上才有全局通知和历史记录
                    // 历史记录格式：标题=单位名+突破境界，描述=突破功能描述+收束语（合并显示）
                    string actorName = TitleSuffixManager.ExtractBaseName(actor.getName());
                    string breakthroughDesc = DSEventTexts.GetBreakthroughDesc(nextTier);
                    string epilogue = UILocalization.Get("Divine_" + nextTier + "_epilogue");
                    if (string.IsNullOrEmpty(epilogue) || epilogue == "Divine_" + nextTier + "_epilogue") epilogue = null;
                    // 历史记录标题：单位名 突破到X阶 境界名
                    string historyTitle = string.Format(UILocalization.Get("notify_breakthrough"), actorName, nextTier, tierName);
                    string historyDesc = breakthroughDesc;
                    if (!string.IsNullOrEmpty(epilogue))
                    {
                        string formattedEpilogue = string.Format(epilogue, actorName);
                        historyDesc += "\n" + formattedEpilogue;
                    }
                    // 全局通知：称号-名字 突破到X阶 境界名（不含功能描述）
                    DSNotificationManager.NotifyInfo(string.Format(UILocalization.Get("notify_breakthrough"), actorName, nextTier, tierName), ZergColor(actor));
                    // 历史记录
                    DSEventManager.RecordEvent(
                        DSEventType.Breakthrough,
                        historyTitle,
                        historyDesc,
                        Code.Realm.TitleSuffixManager.GetBaseName(actor),
                        ActorDataAccessor.GetData(actor).id, nextTier, actor, true); // suppressNotification：已手动弹过短通知，避免RecordEvent用合并长标题补发中央大字
                }
                // 8阶以下的普通突破不做全局通知和历史记录
                }
                catch (Exception e)
                {
                    DSDebug.Warning($"先驱/突破通知失败: {e.Message}");
                }
            }

            //  种族升华（4阶方碑进化/11阶登神升华）统一在 CultivationData.SetTier 中处理，
            //   覆盖正常突破、调试设阶等所有境界变化路径，避免重复调用

            DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 成功突破到{nextTier}阶 {UILocalization.GetTierName(nextTier)}！");
            // v0.27.36 大境界突破升级动画（按境界名五级演出）
            PlayBreakthroughAscension(actor, nextTier);
            return BreakthroughResult.Success;
        }

        /// <summary>
        /// 阶位回退（席位争夺机制）：只有登神级（11阶）及以上才允许回退，
        /// 回退一阶释放席位。挑战失败逃跑等场景由战斗协程调用。
        /// </summary>
        public static void DemoteActor(Actor actor, int targetTier)
        {
            if (actor == null) return;
            try
            {
                int currentTier = CultivationData.GetRealmTier(actor);
                // 只有登神级及以上才能回退，且回退目标不能低于10阶（使徒级）
                if (currentTier < 11) return;
                if (targetTier < 10) targetTier = 10;

                Code.Core.DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 阶位回退：{currentTier}阶 -> {targetTier}阶");

                // 设置境界 + 更新特质
                CultivationData.SetRealmTier(actor, targetTier, allowBigJump: true);
                TraitManager.SetRealmTrait(actor, targetTier);

                // 移除高阶技能状态
                try { DSStatusManager.RemoveTierAbilities(actor, currentTier); } catch (Exception e) { DSDebug.Warning($"[GeneCultivation] DemoteActor 移除技能异常: {e.Message}"); }

                // 更新称号
                try { TitleSuffixManager.UpdateTitleSuffix(actor); } catch { }

                // 记录事件
                try
                {
                    string tierName = UILocalization.GetTierName(targetTier);
                    string actorName = TitleSuffixManager.ExtractBaseName(actor.getName());
                    DSNotificationManager.NotifyInfo(string.Format(UILocalization.Get("judge_demote_notify"), actorName, targetTier, tierName));
                    DSEventManager.RecordEvent(
                        DSEventType.Warning,
                        string.Format(UILocalization.Get("judge_demote_title"), actorName, targetTier, tierName),
                        string.Format(UILocalization.Get("judge_demote_desc"), actorName, targetTier, tierName),
                        actorName, ActorDataAccessor.GetData(actor).id, targetTier, actor, true);
                }
                catch (Exception e) { DSDebug.Warning($"[GeneCultivation] DemoteActor 事件记录异常: {e.Message}"); }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] DemoteActor 异常: {e.Message}");
            }
        }


        /// <summary>动物开启智慧：非智慧生物达到3阶后通过超能获得高级脑功能区（civilized文明化特质）</summary>
        /// <remarks>
        /// 现代超能体系特色：超能可以让动物开启高级脑功能区，变成智慧生物。
        /// 注意：intelligent/smart/genius 是智力程度特质，不是脑功能区特质；
        /// 真正的高级脑功能区是 civilized（文明化）特质，让非智慧种族能使用工具、建立文明。
        /// </remarks>
        private static void GrantAnimalIntelligence(Actor actor, int tier)
        {
            if (actor == null) return;

            try
            {
                // 已经是智慧生物（种族有脑属性或已有civilized特质）
                if (AnnualTickManager.IsHumanoidCivilized(actor)) return;

                // 3阶（强化者）：超能开启高级脑功能区，获得civilized（文明化）特质
                if (tier >= 3 && !actor.hasTrait("civilized"))
                {
                    actor.addTrait("civilized", false);
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到{tier}阶，超能开启高级脑功能区，获得文明化特质！");
                }
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 动物开启智慧失败: {e.Message}");
            }
        }

        /// <summary>高境界（8阶+）突破后追加史诗收束记录（已改为合并进主记录描述，本方法已删除）</summary>

        /// <summary>计算突破失败概率（现代超能体系特色）</summary>
        public static float GetBreakthroughRiskChance(int targetTier, float turbulence)
        {
            // v0.19.16 西幻级突破风险：高阶突破九死一生
            // 1-3阶8%，4-6阶18%，7-9阶35%，10-11阶55%，12阶70%，13阶85%（原最高仅20%）
            float baseRisk = 0.08f;
            if (targetTier >= 4) baseRisk = 0.18f;
            if (targetTier >= 7) baseRisk = 0.35f;
            if (targetTier >= 10) baseRisk = 0.55f;
            if (targetTier >= 12) baseRisk = 0.70f;
            if (targetTier >= 13) baseRisk = 0.85f;

            // 失控指数加成：每10点失控增加3%失败概率（原2%）
            float turbulenceBonus = (turbulence / 10f) * 0.03f;

            // 后期制约：同境界存活者越多，突破到该境界的失败概率越大（8阶+生效）
            // 突破到X阶时看当前存活X阶单位数，每多一个失败概率+4%（原2%）
            int crowdingBonus = 0;
            if (targetTier >= 8)
            {
                int sameTierCount = CountAliveActorsAtTier(targetTier);
                crowdingBonus = sameTierCount * 4;
            }

            return Mathf.Clamp(baseRisk + turbulenceBonus + crowdingBonus / 100f, 0f, 0.95f);
        }

        /// <summary>统计世界上存活且境界恰好为指定境界的超能者数量</summary>
        private static int CountAliveActorsAtTier(int tier)
        {
            // v0.39.47：走境界计数缓存（原来每次突破都扫全图，10 阶大量突破时 N×K 次全表遍历）
            return GetTierCount(tier);
        }

        /// <summary>根据境界授予挂钩的状态特质（登神化身、维度投影等）</summary>
        private static void GrantTierLinkedStatusTraits(Actor actor, int tier)
        {
            if (actor == null) return;

            try
            {
                // === Buff技能改为被动特质（达到对应境界自动获得，永久生效）===
                // 2阶共振者：能量护盾（防御大增）
                if (tier >= 2 && !actor.hasTrait(TraitManager.STATUS_ENERGY_SHIELD))
                {
                    actor.addTrait(TraitManager.STATUS_ENERGY_SHIELD, false);
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到2阶，获得永久特质：能量护盾");
                }

                // 3阶强化者：身体强化（攻击速度大增）
                if (tier >= 3 && !actor.hasTrait(TraitManager.STATUS_BODY_BOOST))
                {
                    actor.addTrait(TraitManager.STATUS_BODY_BOOST, false);
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到3阶，获得永久特质：身体强化");
                }

                // 7阶具象者：能量武器（攻击射程大增）
                if (tier >= 7 && !actor.hasTrait(TraitManager.STATUS_ENERGY_WEAPON))
                {
                    actor.addTrait(TraitManager.STATUS_ENERGY_WEAPON, false);
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到7阶，获得永久特质：能量武器");
                }

                // 11阶登神级：登神化身标记存储在元数据中（境界特质已有属性加成）
                if (tier >= 11)
                {
            Code.Data.CultivationData.EnsureCustomDataInitialized(actor);
                    ActorDataAccessor.GetData(actor).custom_data_string["ds_sanctuary_avatar"] = "true";
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到{tier}阶，登神化身标记");
                }

                // 12阶真神级：维度投影标记存储在元数据中（境界特质已有属性加成）
                if (tier >= 12)
                {
            Code.Data.CultivationData.EnsureCustomDataInitialized(actor);
                    ActorDataAccessor.GetData(actor).custom_data_string["ds_divine_projection"] = "true";
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到{tier}阶，维度投影标记");
                }

                // 13阶超神级：神眷状态特质（特殊，真神可以孕育神眷，这里只标记能力）
                if (tier >= 13 && !actor.hasTrait(TraitManager.STATUS_DIVINE_BLESSING))
                {
                    // 注意：神眷是真神孕育的从属者，不是真神自己的状态
                    // 这里不授予真神神眷特质，只记录日志
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到真神，可孕育神眷从属者");
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 授予境界挂钩状态特质失败: {e.Message}");
            }
        }

        // ============================================================
        //  深度觉醒突破（无完整能力掌控度时的低成功率突破）
        // ============================================================

        /// <summary>
        /// 深度觉醒突破：无完整能力掌控度时可尝试，阶位越高成功率越低。
        /// 前置：超能能量达标 + 失控指数<70（能力掌控度条件豁免）。
        /// 成功：境界+1，自动提升能力掌控度。失败：失控指数大幅上涨，随机能力掌控度下降。
        /// </summary>
        /// <summary>
        /// 统一突破入口
        /// </summary>
        /// <param name="actor">突破单位</param>
        /// <param name="enlightenment">是否顿悟突破（false=正规突破）</param>
        public static BreakthroughResult TryBreakthrough(Actor actor, bool enlightenment = false)
        {
            if (enlightenment)
                return DoEnlightenmentBreakthrough(actor);
            else
                return DoBreakthrough(actor);
        }

        public static BreakthroughResult DoEnlightenmentBreakthrough(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return BreakthroughResult.Invalid;

            // 终身禁赛：同阶挑战逃跑过的单位不能再突破
            if (CultivationData.IsLifetimeBanned(actor)) return BreakthroughResult.Fail_LifetimeBanned;

            int currentTier = CultivationData.GetRealmTier(actor);
            if (currentTier <= 0) return BreakthroughResult.Invalid;

            int nextTier = currentTier + 1;
            if (nextTier > 13) return BreakthroughResult.AlreadyMax;

            // 11阶以上不支持顿悟突破（必须正规突破）
            if (nextTier >= 11) return BreakthroughResult.Fail_Enlightenment;

            //  成神可能性判定：深度觉醒突破到13阶也需要满足基因成神条件
            if (nextTier == 13 && !TraitManager.CanAscendToGod(actor))
            {
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 成神条件未满足（需≥12个基因、失控<50、深度觉醒经验≥500000），无法成神");
                return BreakthroughResult.Fail_AscensionLocked;
            }

            // 仍需超能能量达标和失控指数<70
            if (CultivationData.GetEnergy(actor) < _qiThresholds[nextTier]) return BreakthroughResult.Fail_Qi;
            if (CultivationData.GetTurbulence(actor) >= 70f) return BreakthroughResult.Fail_Turbulence;

            // 高位阶名额限制（与正常突破一致）：登神级16人、真神级7人、超神级3人
            // 深度觉醒突破也必须遵守名额限制，否则会导致高阶单位泛滥
            if (nextTier >= 10 && !EnsureTierSlot(nextTier, actor))
            {
                DSDebug.Verbose($"[GeneCultivation] {UILocalization.GetTierName(nextTier)}名额已满且无法腾出位置，{actor.getName()} 无法通过深度觉醒突破");
                return BreakthroughResult.Fail_AscensionLocked;
            }

            // 成功率：阶位越高越低（文档9.4节）
            // 突破成功率：阶梯式设计，高境界有难度但不是不可能
            // 低境界有一定失败率，高境界难度大但不是不可能
            // 加上深度觉醒+20%、专精+10%、幸运+10%、祝福+15%、天才+20%等加成
            // 接入基因能量统一公式（GE公式）：基因能量越高，突破成功率越高
float[] successRates = { 0f, 0.70f, 0.60f, 0.50f, 0.40f, 0.32f, 0.25f, 0.20f, 0.15f, 0.10f, 0.07f, 0.05f, 0.03f, 0.02f };
float successRate = (nextTier >= 0 && nextTier < successRates.Length) ? successRates[nextTier] : 0.02f;
            successRate += Mathf.Min(0.15f, CultivationData.GetEnlightenmentExp(actor) / 10000f);
            
            // 基因能量统一公式（GE公式）加成：基因能量越高，突破成功率越高（最多+30%）
            try
            {
                float geBreakthroughBonus = Code.Core.GeneEnergyCalculator.GetBreakthroughBonus(actor);
                successRate += geBreakthroughBonus;
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
            
            // 专精加成：只掌握2个基因（初始基因+觉醒第二基因）时，突破成功率+5%
            try
            {
                int elemCount = CultivationData.GetUnlockedElements(actor)?.Count ?? 0;
                if (elemCount <= 2) successRate += 0.05f;
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
            
            // 失控指数越低，突破成功率越高（失控指数<30时+5%）
            try
            {
                float turbulence = CultivationData.GetTurbulence(actor);
                if (turbulence < 30f) successRate += 0.05f;
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
            
            // 拥挤惩罚：同境界存活者越多，突破成功率越低（8阶+生效，与正规突破机制一致）
            // 突破到X阶时看当前存活X阶单位数，每多一个成功率-2%（抑制高阶泛滥）
            if (nextTier >= 8)
            {
                try
                {
                    int sameTierCount = CountAliveActorsAtTier(nextTier);
                    float crowdingPenalty = sameTierCount * 0.02f;
                    successRate -= crowdingPenalty;
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 拥挤惩罚异常: " + dsEx.Message); }
            }
            
            // 限制成功率范围（最低1%，最高90%）
            successRate = Mathf.Clamp(successRate, 0.01f, 0.90f);

            if (UnityEngine.Random.value <= successRate)
            {
                // 成功
                CultivationData.SetRealmTier(actor, nextTier);
                // v0.28.34：突破成功 → 四档晋升演出（纯视觉，不改数据）
                try { Code.Combat.Fx.CombatFxDirector.BreakthroughCeremony(actor, nextTier); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                // v0.28.45：虫族突破 → 原地换种族（保留名字与修炼数据）
                try { Code.Compat.ZergEvolution.TryEvolve(actor, nextTier); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                TraitManager.SetRealmTrait(actor, nextTier);
                // 立即应用境界特性：补全从1阶到新阶位的所有机制
                RealmFeatures.ApplyAllRealmFeaturesUpTo(actor, nextTier);
                CultivationData.SetEnlightenmentExp(actor, 0f);
                // 深度觉醒状态：修炼速度+100%，持续3年
                CultivationData.SetEnlightenmentDuration(actor, 10f);
                // 组织贡献：突破境界额外+100
                try { if (CultivationData.GetSectRank(actor) > 0) CultivationData.AddSectContribution(actor, 100f); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 组织贡献异常: " + dsEx.Message); }

                //  修复：深度觉醒突破成功后触发历史记录和全局通知（之前遗漏了）
                try
                {
                    string tierName = UILocalization.GetTierName(nextTier);
                    string actorName = TitleSuffixManager.ExtractBaseName(actor.getName());

                    // 先驱记录检查
                    bool isFirst = CheckAndRecordPioneer(actor, nextTier);

                    if (nextTier == 13) HandleTrueGodBirth(actor);
                    else if (isFirst)
                    {
                        // 先驱突破
                        string pioneerFullTitle = DSEventTexts.GetPioneerFullTitle(actorName, nextTier);
                        string pioneerHistoryTitle = DSEventTexts.GetPioneerHistoryTitle(actorName, nextTier);
                        string pioneerHistoryDesc = DSEventTexts.GetPioneerHistoryDesc(actorName, nextTier, tierName);

                        // v0.40.6：虫族 → 紫色（走 WorldTip 颜色参数，文本标签不生效）
                        DSNotificationManager.NotifyInfo(pioneerFullTitle, ZergColor(actor));
                        DSEventManager.RecordEvent(
                            DSEventType.Breakthrough,
                            pioneerHistoryTitle,
                            pioneerHistoryDesc,
                            Code.Realm.TitleSuffixManager.GetBaseName(actor),
                            ActorDataAccessor.GetData(actor).id, nextTier, actor, true);
                    }
                    else if (nextTier >= 8)
                    {
                        // 普通突破（8阶及以上）
                        string breakthroughDesc = DSEventTexts.GetBreakthroughDesc(nextTier);
                        string epilogue = UILocalization.Get("Divine_" + nextTier + "_epilogue");
                        if (string.IsNullOrEmpty(epilogue) || epilogue == "Divine_" + nextTier + "_epilogue") epilogue = null;

                        string historyTitle = string.Format(UILocalization.Get("notify_breakthrough"), actorName, nextTier, tierName);
                        string historyDesc = breakthroughDesc;
                        if (!string.IsNullOrEmpty(epilogue))
                        {
                            string formattedEpilogue = string.Format(epilogue, actorName);
                            historyDesc += "\n" + formattedEpilogue;
                        }

                        DSNotificationManager.NotifyInfo(string.Format(UILocalization.Get("notify_breakthrough"), actorName, nextTier, tierName), ZergColor(actor));
                        DSEventManager.RecordEvent(
                            DSEventType.Breakthrough,
                            historyTitle,
                            historyDesc,
                            Code.Realm.TitleSuffixManager.GetBaseName(actor),
                            ActorDataAccessor.GetData(actor).id, nextTier, actor, true);
                    }
                }
                catch (Exception e)
                {
                    DSDebug.Warning($"深度觉醒突破通知失败: {e.Message}");
                }

                return BreakthroughResult.Success;
            }
            else
            {
                // ============================================================
                //  突破失败惩罚（高境界惩罚更重）
                // ============================================================
                
                // 1. 失控指数大幅上涨
                CultivationData.SetTurbulence(actor,
                    CultivationData.GetTurbulence(actor) + 15f + nextTier * 2f);
                
                // 2. 触发能力失控（攻击+50%，防御-50%，持续3年）
                DSStatusManager.AddOutOfControl(actor);
                
                // 3. 深度觉醒经验清零
                CultivationData.SetEnlightenmentExp(actor, 0f);
                
                // 4. 寿命减少（高境界减少更多）
                try
                {
                    float lifespanLoss = nextTier * 2f; // 每阶减少2年寿命
                    // 使用反射访问actor.data字段（因为data字段是private/protected）
                    var dataField = actor.GetType().GetField("data",
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (dataField != null)
                    {
                        object actorData = dataField.GetValue(actor);
                        if (actorData != null)
                        {
                            // 尝试通过反射减少寿命
                            try
                            {
                                var lifespanField = actorData.GetType().GetField("lifespan",
                                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                                if (lifespanField != null)
                                {
                                    float currentLifespan = (float)lifespanField.GetValue(actorData);
                                    lifespanField.SetValue(actorData, Mathf.Max(1f, currentLifespan - lifespanLoss));
                                }
                            }
                            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
                        }
                    }
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
                
                // 5. 基因损伤状态（修炼速度-50%，进阶成功率-50%，持续10年）
                // 高境界突破失败时添加基因损伤状态
                if (nextTier >= 5)
                {
                    DSStatusManager.AddFoundationDamaged(actor);
                }
                
                // 6. 能量损失（损失一定比例的超能能量）
                try
                {
                    float currentEnergy = CultivationData.GetEnergy(actor);
                    float energyLossRate = Mathf.Min(0.5f, 0.1f + nextTier * 0.03f); // 1阶损失13%，12阶损失46%
                    CultivationData.SetEnergy(actor, currentEnergy * (1f - energyLossRate));
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
                
                // 7. 基因亲和降低（临时降低基因亲和，影响修炼速度）
                try
                {
                    // 基因亲和降低通过基因损伤状态间接实现
                    // 这里可以添加额外的基因亲和降低逻辑
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
                
                // 8. 基因崩溃率（接入GE公式，基因能量越高，崩溃率越高，崩溃即死亡）
                try
                {
                    float geneCollapseRate = Code.Core.GeneEnergyCalculator.GetGeneCollapseRate(actor);
                    if (UnityEngine.Random.value <= geneCollapseRate)
                    {
                        // 基因崩溃：基因序列彻底崩溃，单位无法存活，直接死亡
                        DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 突破失败时发生基因崩溃，死亡！境界：{nextTier}，崩溃率：{geneCollapseRate:P1}");

                        //  11阶及以上突破失败陨落是重大事件：全局通知 + 历史记录（灾变分类，写历史+中央通知）
                        if (nextTier >= 11)
                        {
                            try
                            {
                                // 基因崩溃记录：标题=崩溃描述（含单位名），描述=收束语（合并，不再独立青色记录）
                                Code.Core.DSEventManager.RecordEvent(
                                    Code.Core.DSEventType.Disaster,
                                    string.Format(UILocalization.Get("judge_gene_collapse_desc"), Code.Realm.TitleSuffixManager.GetBaseName(actor), nextTier),
                                    UILocalization.Get("gene_collapse_epilogue"),
                                    Code.Realm.TitleSuffixManager.GetBaseName(actor),
                                    Code.Data.ActorDataAccessor.GetData(actor) != null ? Code.Data.ActorDataAccessor.GetData(actor).id : 0L,
                                    nextTier, actor);
                            }
                            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 基因崩溃记录异常: " + dsEx.Message); }
                        }
                        
                        // 直接导致单位死亡
                        try
                        {
                            // WorldBox中单位死亡的方式：设置健康值为0或调用die方法
                            // 使用反射访问actor.data字段（因为data字段是private/protected）
                            var dataField = actor.GetType().GetField("data",
                                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                            if (dataField != null)
                            {
                                object actorData = dataField.GetValue(actor);
                                if (actorData != null)
                                {
                                    // 设置健康值为0（0.51.x 公开 API）
                                    try
                                    {
                                        actor.setHealth(0);
                                    }
                                    catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
                                }
                            }
                            // 调用死亡方法（如果存在）
                            try
                            {
                                var dieMethod = actor.GetType().GetMethod("die", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                                if (dieMethod != null)
                                {
                                    dieMethod.Invoke(actor, null);
                                }
                            }
                            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
                        }
                        catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
                        
                        // 基因崩溃后直接返回，不再执行其他惩罚
                        return BreakthroughResult.Fail_GeneCollapse;
                    }
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] DoEnlightenmentBreakthrough 异常: " + dsEx.Message); }
                
                return BreakthroughResult.Fail_Enlightenment;
            }
        }

        /// <summary>获取指定境界的存活数量（用缓存）</summary>
        public static int GetTierCount(int tier)
        {
            // v0.39.47：重建节流。SetRealmTier 每次突破都会 MarkDirty，
            // 而突破校验会频繁查计数；若每次都重建 = 每突破一次扫全图 → O(n²) 卡死。
            // 改为最多每 0.5 秒重建一次，期间返回旧值（计数短暂滞后可接受）。
            if (_tierCacheDirty && Time.unscaledTime >= _lastTierCacheRebuild + TIER_CACHE_REBUILD_INTERVAL)
            {
                _lastTierCacheRebuild = Time.unscaledTime;
                // v0.47.0：全图重建耗时归因（死亡风暴期间会 0.5 秒一次）
                long perfT0 = Code.Core.PerfMeter.Begin();
                try { RebuildTierCountCache(); }
                finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.TierCache, perfT0); }
            }
            
            int count;
            if (_tierCountCache.TryGetValue(tier, out count))
            {
                return count;
            }
            return 0;
        }

        /// <summary>重建境界计数缓存（游戏加载时调用一次）</summary>
        public static void RebuildTierCountCache()
        {
            try
            {
                _tierCountCache.Clear();
                // v0.39.47：同时缓存每阶的存活单位列表，避免"名额已满"时每次突破都扫全图找挑战者
                _tierActorsCache.Clear();
                
                foreach (var actor in World.world.units)
                {
                    if (actor != null && actor.isAlive())
                    {
                        int tier = CultivationData.GetRealmTier(actor);
                        if (tier > 0)
                        {
                            if (_tierCountCache.ContainsKey(tier))
                                _tierCountCache[tier]++;
                            else
                                _tierCountCache[tier] = 1;

                            List<Actor> list;
                            if (!_tierActorsCache.TryGetValue(tier, out list) || list == null)
                            {
                                list = new List<Actor>();
                                _tierActorsCache[tier] = list;
                            }
                            list.Add(actor);
                        }
                    }
                }
                
                _tierCacheDirty = false;
                DSDebug.Verbose($"[GeneCultivation] 境界计数缓存已重建：11阶={GetTierCount(11)}, 12阶={GetTierCount(12)}, 13阶={GetTierCount(13)}");
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 重建境界计数缓存失败: " + e.Message);
            }
        }

        /// <summary>标记缓存需要更新（突破/跌落/死亡时调用）</summary>
        public static void MarkTierCacheDirty()
        {
            _tierCacheDirty = true;
        }

        /// <summary>v0.27.36 大境界突破升级动画：按境界名/定义分五级演出（光柱升腾+星屑+场域环/冲击波+震屏+慢动作）。
        /// v0.27.52 觉醒（1阶）收敛：基因双螺旋光带从脚下升起+3星点（非圆贴身，无环无法阵无光晕）；2-3阶小光柱+基因双螺旋——4阶以下不过度。</summary>
        public static void PlayBreakthroughAscension(Actor actor, int tier)
        {
            try
            {
                if (actor == null || !actor.isAlive()) return;
                if (World.world == null || !MapBox.isRenderGameplay()) return;
                // v0.47.9：高倍速下突破/觉醒演出整体跳过（纯观感）。
                // 觉醒在高倍速下会连续发生，每次都要构造多段图元/精灵数组，是 GC 与单帧尖刺的来源之一。
                if (Code.Core.AnnualTickManager.IsHighSpeed) return;

                Vector2 pos = actor.current_position;

                // v0.27.52 觉醒（1阶）：基因双螺旋初醒微光——非圆贴身，不复用冲天光柱/法阵/圆环
                if (tier == 1)
                {
                    PlayAwakeningGlimmer(pos);
                    return;
                }

                float scale;
                Color pillar;
                bool domain = false, shock = false, shake = false;
                bool sigil = false; // v0.27.52 2-3阶：基因双螺旋光带（非圆图案）

                // 五级境界演出（贴合境界名与定义；v0.27.58 整体缩小两倍）
                if (tier <= 3)      { scale = 0.275f; pillar = new Color(1f, 0.9f, 0.5f); sigil = true; }   // 2-3 入门·E级/D级：小光柱+脚下符文法阵（1阶觉醒走 PlayAwakeningGlimmer）
                else if (tier <= 6) { scale = 0.5f;   pillar = new Color(0.55f, 0.8f, 1f); domain = true; }  // 4-6 蜕变·基因突变/B级/场域：蓝柱+场域环
                else if (tier <= 9) { scale = 0.625f; pillar = new Color(1f, 0.95f, 0.7f); shock = true; }   // 7-9 升华·具象/加冕/天灾：金白大柱+冲击波
                else if (tier <= 12){ scale = 0.75f;  pillar = new Color(0.75f, 0.7f, 1f); shock = true; shake = true; } // 10-12 权能·使徒/登神/不朽：紫金柱+震屏慢动作
                else                { scale = 0.95f; pillar = new Color(1f, 0.85f, 0.25f); shock = true; shake = true; } // 13 超神降世：白金光柱+天地级

                // 中央白核光柱（Burst 竖直拉伸，光柱核心）
                var core = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.Burst,
                    pos + new Vector2(0f, 0.2f), 0.08f, 0.55f, Code.Combat.Fx.FxLayer.Over, 11);
                if (core != null)
                {
                    core.Sized(0.18f * scale, 1.5f * scale);
                    core.Color(new Color(1f, 1f, 1f, 0.95f), pillar, new Color(0f, 0f, 0f, 0f));
                    core.Spin = (UnityEngine.Random.value - 0.5f) * 40f;
                    core.Fps = 10f;
                }

                // v0.27.59 漫画爆裂星芒：白核锯齿长芒爆开（2-13阶主爆发核心，随境界缩放）
                var manga = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.MangaBurstStar,
                    pos + new Vector2(0f, 0.15f), 0.012f, 0.5f, Code.Combat.Fx.FxLayer.Over, 13);
                if (manga != null)
                {
                    manga.Sized(0.6f * scale, 1.2f * scale);
                    manga.Spin = (UnityEngine.Random.value - 0.5f) * 60f;
                    manga.Fps = 12f;
                    manga.Color(new Color(1f, 1f, 1f, 0.95f), pillar, new Color(0f, 0f, 0f, 0f));
                }

                // 主光柱：火焰升腾（SoulFlame 竖长上升）
                var pillarP = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.SoulFlame,
                    pos + new Vector2(0f, 0.3f), 1f / 31f, 1.4f, Code.Combat.Fx.FxLayer.Over, 9);
                if (pillarP != null)
                {
                    pillarP.Sized(0.5f * scale, 2.8f * scale);
                    pillarP.Moving(new Vector2(0f, 1.6f * scale), 0.5f, 0.9f, 0f);
                    pillarP.Color(pillar, new Color(pillar.r, pillar.g, pillar.b, 0.35f), new Color(0f, 0f, 0f, 0f));
                    pillarP.Spin = (UnityEngine.Random.value - 0.5f) * 60f;
                }

                // 外层光雾（更大更淡，光柱轮廓）
                var halo = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.SoulFlame,
                    pos + new Vector2(0f, 0.4f), 1f / 31f, 1.2f, Code.Combat.Fx.FxLayer.Over, 8);
                if (halo != null)
                {
                    halo.Sized(1.0f * scale, 3.2f * scale);
                    halo.Moving(new Vector2(0f, 0.8f * scale), 0.4f, 0.9f, 0f);
                    halo.Color(new Color(pillar.r, pillar.g, pillar.b, 0.5f), new Color(pillar.r, pillar.g, pillar.b, 0.12f), new Color(0f, 0f, 0f, 0f));
                    halo.Spin = (UnityEngine.Random.value - 0.5f) * 30f;
                }

                // 星屑（上升粒子，数量随境界）
                int sparks = 4 + Mathf.Min(6, tier / 2);
                for (int i = 0; i < sparks; i++)
                {
                    var sp = Code.Combat.Fx.CombatFxCore.Spawn(
                        Code.Combat.Fx.CombatFxArt.Sparks[UnityEngine.Random.Range(0, Code.Combat.Fx.CombatFxArt.Sparks.Length)],
                        pos + new Vector2((UnityEngine.Random.value - 0.5f) * scale, 0.1f),
                        0.1f, UnityEngine.Random.Range(0.6f, 1.1f), Code.Combat.Fx.FxLayer.Over, 12);
                    if (sp != null)
                    {
                        sp.Sized(0.03f * scale, 0.015f * scale);
                        sp.Moving(new Vector2((UnityEngine.Random.value - 0.5f) * 1.5f, UnityEngine.Random.Range(2.5f, 5f) * scale), 0f, 0.6f, 0f);
                        sp.Color(pillar, new Color(pillar.r, pillar.g, pillar.b, 0f));
                    }
                }

                // v0.27.52 2-3阶：基因双螺旋光带贴身升起（非圆图案，替代符文法阵环）
                if (sigil)
                {
                    var sig = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.GeneHelix,
                        pos + new Vector2(0f, 0.06f), 0.004f, 0.55f, Code.Combat.Fx.FxLayer.Over, 10);
                    if (sig != null)
                    {
                        sig.Sized(0.5f, 0.675f); // v0.27.58 缩小两倍
                        sig.Moving(new Vector2(0f, 0.225f), 0f, 0.8f, 0f); // v0.27.58 上升距离同步减半
                        sig.Spin = 0f;
                        sig.Fps = 13f;
                        sig.Color(new Color(1f, 0.92f, 0.55f, 0.9f), new Color(1f, 0.88f, 0.5f, 0.2f), new Color(0f, 0f, 0f, 0f));
                    }
                }

                // 场域扩散环（4-6阶：基因突变/场域定义 → 蓝色场域环）
                if (domain)
                {
                    Code.Combat.Fx.CombatFxDirector.DomainCircle(pos, 1.2f * scale, pillar);

                    // v0.27.59 漫画集中线：领域威压背景（24 根聚焦放射线，淡）
                    var fc = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.MangaFocusLines,
                        pos, 0.01f, 0.6f, Code.Combat.Fx.FxLayer.Ground, 4);
                    if (fc != null)
                    {
                        fc.Sized(1.0f * scale, 1.6f * scale);
                        fc.Spin = (UnityEngine.Random.value - 0.5f) * 40f;
                        fc.Fps = 10f;
                        fc.Color(new Color(pillar.r, pillar.g, pillar.b, 0.45f), new Color(pillar.r, pillar.g, pillar.b, 0f), new Color(0f, 0f, 0f, 0f));
                    }
                }

                // 冲击波（7阶+：能量具象/加冕称号/天灾降临 → 大地冲击）
                if (shock)
                {
                    Code.Combat.Fx.CombatFxDirector.Shockwave(pos, 1.6f * scale);

                    // v0.27.59 漫画冲击环+速度线：震荡波叠加日漫冲击符号
                    var ir = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.MangaImpactRing,
                        pos, 0.012f, 0.45f, Code.Combat.Fx.FxLayer.Over, 14);
                    if (ir != null)
                    {
                        ir.Sized(0.9f * scale, 1.4f * scale);
                        ir.Spin = 10f;
                        ir.Fps = 12f;
                        ir.Color(new Color(1f, 1f, 1f, 0.8f), pillar, new Color(0f, 0f, 0f, 0f));
                    }
                    var sl = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.MangaSpeedLines[1],
                        pos, 0.01f, 0.4f, Code.Combat.Fx.FxLayer.Ground, 5);
                    if (sl != null)
                    {
                        sl.Sized(0.8f * scale, 1.3f * scale);
                        sl.Spin = (UnityEngine.Random.value - 0.5f) * 60f;
                        sl.Fps = 14f;
                        sl.Color(new Color(pillar.r, pillar.g, pillar.b, 0.5f), new Color(pillar.r, pillar.g, pillar.b, 0f), new Color(0f, 0f, 0f, 0f));
                    }
                }

                // 震屏+慢动作（10阶+：使徒进化/登神圣化/真神不朽/超神降世 → 天地异象级）
                if (shake)
                {
                    Code.Realm.RealmAbilities.BigSceneFxAt(pos, 1.8f * scale);

                    // v0.27.59 卡通闪电：登神级天雷（粗锯齿折线+双分支）
                    var bolt = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.ToonBolt,
                        pos + new Vector2(0f, 0.3f), 0.008f, 0.35f, Code.Combat.Fx.FxLayer.Over, 15);
                    if (bolt != null)
                    {
                        bolt.Sized(0.5f * scale, 1.3f * scale);
                        bolt.Spin = (UnityEngine.Random.value - 0.5f) * 25f;
                        bolt.Fps = 15f;
                        bolt.Color(new Color(1f, 1f, 1f, 0.9f), new Color(1f, 0.9f, 0.5f, 0f), new Color(0f, 0f, 0f, 0f));
                    }
                }

                // 13阶超神降世：二次冲击波错开（天地级威压）+ 漫画烟云 + 拟声框
                if (tier >= 13)
                {
                    Code.Combat.Fx.CombatFxDirector.Schedule(0.18f, () =>
                    {
                        if (World.world == null) return;
                        Code.Combat.Fx.CombatFxDirector.Shockwave(pos, 2.2f * scale);
                    });
                    // 漫画烟云（爆炸余烬）
                    var cld = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.MangaCloud,
                        pos + new Vector2(0f, 0.25f), 0.015f, 0.8f, Code.Combat.Fx.FxLayer.Over, 12);
                    if (cld != null)
                    {
                        cld.Sized(0.7f * scale, 1.1f * scale);
                        cld.Moving(new Vector2(0f, 0.3f * scale), 0.2f, 0.5f, 0f);
                        cld.Fps = 10f;
                        cld.Color(new Color(1f, 1f, 1f, 0.7f), new Color(1f, 0.9f, 0.5f, 0f), new Color(0f, 0f, 0f, 0f));
                    }
                    // 拟声框（大招定格边框）
                    var fr = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.ImpactFrame,
                        pos, 0.01f, 0.4f, Code.Combat.Fx.FxLayer.Over, 16);
                    if (fr != null)
                    {
                        fr.Sized(0.8f * scale, 1.5f * scale);
                        fr.Spin = (UnityEngine.Random.value - 0.5f) * 30f;
                        fr.Fps = 12f;
                        fr.Color(new Color(1f, 1f, 1f, 0.85f), pillar, new Color(0f, 0f, 0f, 0f));
                    }
                }
            }
            catch (System.Exception ascEx)
            {
                Code.Core.DSDebug.Warning("[GeneCultivation] 突破升级动画异常: " + ascEx.Message);
            }
        }

        /// <summary>v0.27.52 觉醒初醒微光（1阶）：基因双螺旋光带从脚下升起（DNA 双链+碱基对，非圆贴身图案）+ 3 基因星点——完全去掉环/法阵/光晕，收敛且贴"基因觉醒"主题。</summary>
        private static void PlayAwakeningGlimmer(Vector2 pos)
        {
            try
            {
                // v0.27.52 核心：基因双螺旋光带（非圆图案，从脚下升到胸口，总视觉高度≈0.6 世界单位）
                var helix = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.GeneHelix,
                    pos + new Vector2(0f, 0.06f), 0.004f, 0.55f, Code.Combat.Fx.FxLayer.Over, 10);
                if (helix != null)
                {
                    helix.Sized(0.425f, 0.55f); // v0.27.58 缩小两倍（宽≈0.22→0.28 单位，贴身）
                    helix.Moving(new Vector2(0f, 0.16f), 0f, 0.75f, 0f); // v0.27.58 上升距离同步减半
                    helix.Spin = 0f;
                    helix.Fps = 15f;
                    helix.Color(new Color(1f, 0.93f, 0.6f, 0.95f), new Color(1f, 0.88f, 0.5f, 0.25f), new Color(0f, 0f, 0f, 0f));
                }

                // v0.27.59 漫画觉醒微闪：贴身白核星芒（极小不铺屏，收敛在角色身周）
                var mg = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.MangaBurstStar,
                    pos + new Vector2(0f, 0.10f), 0.01f, 0.35f, Code.Combat.Fx.FxLayer.Over, 13);
                if (mg != null)
                {
                    mg.Sized(0.24f, 0.36f);
                    mg.Spin = (UnityEngine.Random.value - 0.5f) * 90f;
                    mg.Fps = 14f;
                    mg.Color(new Color(1f, 0.95f, 0.7f, 0.85f), new Color(1f, 0.9f, 0.5f, 0f), new Color(0f, 0f, 0f, 0f));
                }

                // 3 颗基因星点贴螺旋上升（短距离，不冲天）
                for (int i = 0; i < 3; i++)
                {
                    var sp = Code.Combat.Fx.CombatFxCore.Spawn(
                        Code.Combat.Fx.CombatFxArt.Sparks[UnityEngine.Random.Range(0, Code.Combat.Fx.CombatFxArt.Sparks.Length)],
                        pos + new Vector2((UnityEngine.Random.value - 0.5f) * 0.30f, 0.12f),
                        0.03f, UnityEngine.Random.Range(0.5f, 0.8f), Code.Combat.Fx.FxLayer.Over, 12);
                    if (sp != null)
                    {
                        sp.Sized(0.3f, 0.15f); // v0.27.58 缩小两倍
                        sp.Moving(new Vector2((UnityEngine.Random.value - 0.5f) * 0.3f, UnityEngine.Random.Range(0.275f, 0.45f)), 0f, 0.6f, 0f); // v0.27.58 上升距离同步减半
                        sp.Color(new Color(1f, 0.9f, 0.5f), new Color(1f, 0.85f, 0.4f, 0f));
                    }
                }
            }
            catch (System.Exception glEx)
            {
                Code.Core.DSDebug.Warning("[GeneCultivation] 觉醒初醒微光异常: " + glEx.Message);
            }
        }
    }
}










