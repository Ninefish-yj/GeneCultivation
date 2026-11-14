// ============================================================

using System;
using Code;
using Code.UI;
using Code.Core;
using System.Collections.Generic;
using Code.Data;
using Code.Realm;
using Code.Traits;
using UnityEngine;
using HarmonyLib;
using Code.Dimension;
using Code.Sect;
using Code.Combat.Fx;

namespace Code.Core
{
    public static class AnnualTickManager
    {
                // 全局年度结算标记（每年只执行一次全局结算：战乱失控指数、灾变、维度投影、持久化）
        private static int _globalSettledYear = -1;

        // 活跃超能者ID列表（运行时缓存，读档时重建）
        private static readonly List<long> _activeCultivatorIds = new List<long>();
        // v0.47.0：id → 在列表中的下标。原来 UnregisterCultivator 直接 List.Remove(id) 是 O(A)，
        // 死亡风暴（一次几百上千）会变成 O(死亡数 × A) 的纯搬移；加上下标表后删一个只要 O(1)。
        private static readonly Dictionary<long, int> _activeIndex = new Dictionary<long, int>();
        // v0.47.0：技能维持结算的复用缓冲（避免每单位每年 new List）
        private static readonly List<Realm.RealmAbility> _statusUpkeepBuffer = new List<Realm.RealmAbility>(16);
        // v0.47.7：凡人觉醒轮转游标（按时间预算分片扫描，保证所有单位几轮内都被检查）
        private static int _awakenCursor;

        // 性能统计
        public static int LastSettledCount { get; private set; }
        public static float LastSettleDurationMs { get; private set; }
        public static bool PerformanceDiagnosticsEnabled = false;

        // ============================================================
        //  活跃超能者列表维护
        // ============================================================

        /// <summary>注册超能者到活跃列表（凡人觉醒、玩家手动授予时调用）</summary>
        public static void RegisterCultivator(Actor actor)
        {
            if (actor == null) return;
            long id = actor.getID();
            if (!_activeCultivatorSet.Contains(id))
            {
                _activeCultivatorSet.Add(id);
                _activeIndex[id] = _activeCultivatorIds.Count;
                _activeCultivatorIds.Add(id);
            }
        }

        /// <summary>从活跃列表移除超能者（单位死亡时调用）</summary>
        public static void UnregisterCultivator(Actor actor)
        {
            if (actor == null) return;
            long id;
            try { id = actor.getID(); } catch { return; }
            RemoveActiveId(id);
        }

        /// <summary>v0.47.0：O(1) 摘除——与表尾交换后 RemoveAt(last)，同步维护下标表</summary>
        private static void RemoveActiveId(long id)
        {
            _activeCultivatorSet.Remove(id);
            int idx;
            if (!_activeIndex.TryGetValue(id, out idx)) return;
            int last = _activeCultivatorIds.Count - 1;
            if (idx != last)
            {
                long moved = _activeCultivatorIds[last];
                _activeCultivatorIds[idx] = moved;
                _activeIndex[moved] = idx;
            }
            _activeCultivatorIds.RemoveAt(last);
            _activeIndex.Remove(id);
        }

        /// <summary>
        /// 重建活跃超能者列表（读档、新世界加载后调用）。
        /// 遍历全部存活单位一次（加载时级别，非逐帧），找出超能者。
        /// 同时从特质同步数据，解决玩家手动赐予特质后统计不到的问题。
        /// </summary>
        private static readonly HashSet<long> _activeCultivatorSet = new HashSet<long>();
        // v0.46.12：增量轮转刷新已废弃，改为事件驱动（Register/Unregister）
        private const int ONE_SLICE = 128;
        private static int _rebuildCursor;
        private static readonly HashSet<long> _rebuildSeen = new HashSet<long>();

        /// <summary>全量重建（对外接口保留：切世界/读档时用）</summary>
        public static void RebuildActiveList()
        {
            long perfT0 = PerfMeter.Begin();
            try
            {
                RebuildActiveListCore();
            }
            finally { PerfMeter.End(PerfMeter.Section.RebuildActive, perfT0); }
        }

        private static void RebuildActiveListCore()
        {
            _activeCultivatorSet.Clear();
            _activeCultivatorIds.Clear();
            _activeIndex.Clear();
            _rebuildSeen.Clear();
            _rebuildCursor = 0;
            if (!WorldSafe.TryGetAliveUnits(out var units)) return;

            int syncedCount = 0;
            foreach (var actor in units)
            {
                if (actor == null) continue;
                if (CultivationData.HasAnyModTrait(actor) && CultivationData.SyncFromTraits(actor)) syncedCount++;
                if (CultivationData.IsAscended(actor) && Code.Realm.RealmJudge.CanAwaken(actor))
                {
                    long id = actor.getID();
                    if (_rebuildSeen.Add(id) && _activeCultivatorSet.Add(id))
                    {
                        _activeIndex[id] = _activeCultivatorIds.Count;
                        _activeCultivatorIds.Add(id);
                    }
                }
            }
            if (syncedCount > 0) DSDebug.Verbose($"RebuildActiveList: 从特质同步了{syncedCount}个单位，活跃超能者={_activeCultivatorIds.Count}");
        }

        /// <summary>v0.46.12：已废弃，改为事件驱动。保留空实现避免编译错误。</summary>
        public static void TickActiveListSlice()
        {
            // 已改为事件驱动：RegisterCultivator/UnregisterCultivator
            // 不再每帧遍历全图
        }

        private static readonly List<long> _rebuildNext = new List<long>();

        /// <summary>获取活跃超能者数量</summary>
        public static int GetActiveCultivatorCount()
        {
            return _activeCultivatorIds.Count;
        }

        private static float _lastRebuildTime = 0f;
        private const float REBUILD_COOLDOWN = 5f; // 5秒冷却，避免频繁重建

        /// <summary>获取活跃超能者ID列表（如果列表为空，自动重建）</summary>
        public static List<long> GetActiveCultivatorIds()
        {
            // 保护机制：如果列表为空，可能是世界加载时RebuildActiveList失败了
            // 加冷却时间，避免频繁重建卡
            if (_activeCultivatorIds.Count == 0 && World.world != null && World.world.units != null)
            {
                if (Time.time - _lastRebuildTime > REBUILD_COOLDOWN)
                {
                    DSDebug.Verbose("GetActiveCultivatorIds: 活跃列表为空，自动重建");
                    _lastRebuildTime = Time.time;
                    RebuildActiveList();
                }
            }
            return _activeCultivatorIds;
        }

        /// <summary>通过ID查找Actor（v0.47.3：改走原版 SystemManager.get(long)，等价于一次字典查；
        /// 原来用反射 FieldInfo.GetValue 取 dict 再查，单次多出数百纳秒，年度结算/回血里被调用上万次）</summary>
        private static Actor FindActorById(long id)
        {
            if (World.world == null || World.world.units == null) return null;
            try { return World.world.units.get(id) as Actor; }
            catch { return null; }
        }

        // ============================================================
        //  年度检测与触发
        // ============================================================

        // ============================================================
        //  v0.47.6：updateAge 事件队列
        //
        //  问题：Actor.updateAge 是"每单位每年"的钩子，10000x 下每秒可能几十万次；
        //        它在 Postfix 里直接做 getAge/GetLastSettledYear/全局结算节流判断，
        //        单次几百纳秒 × 巨大调用数 = 主线程可见开销。
        //  做法：Postfix 只做「去重入队」O(1)，真正的判定由 AnnualTickDriver 每帧按时间预算消费。
        //        顺带把同一单位同年的重复事件合并掉。
        // ============================================================
        private static readonly HashSet<Actor> _ageQueueSet = new HashSet<Actor>();
        private static readonly List<Actor> _ageQueue = new List<Actor>(256);
        private const int MaxAgeQueue = 8192;

        public static int AgeQueueCount => _ageQueue.Count;

        /// <summary>年龄事件入队（O(1)，热路径只调这个）</summary>
        public static void QueueAgeTick(Actor actor)
        {
            if (actor == null) return;
            if (!_ageQueueSet.Add(actor)) return;
            if (_ageQueue.Count >= MaxAgeQueue)
            {
                // 极端倍速下积压：整批丢弃比无限增长安全（下一年的 updateAge 会再次入队）
                _ageQueue.Clear();
                _ageQueueSet.Clear();
                return;
            }
            _ageQueue.Add(actor);
        }

        /// <summary>按时间预算消费年龄事件（由 AnnualTickDriver 每帧调用）</summary>
        public static void DrainAgeQueue(float pMsBudget, int pMaxItems = 512)
        {
            if (_ageQueue.Count == 0) return;
            float start = Time.realtimeSinceStartup;
            float budgetSec = Mathf.Max(0.1f, pMsBudget) * 0.001f;
            int done = 0;
            while (_ageQueue.Count > 0 && done < pMaxItems)
            {
                if (done > 0 && Time.realtimeSinceStartup - start >= budgetSec) break;
                int last = _ageQueue.Count - 1;
                Actor actor = _ageQueue[last];
                _ageQueue.RemoveAt(last);
                _ageQueueSet.Remove(actor);
                done++;
                try { OnActorAgeUpdated(actor); }
                catch (Exception e) { DSDebug.Verbose("[GeneCultivation] 年龄事件处理异常: " + e.Message); }
            }
        }

        /// <summary>
        /// 年龄驱动的年度Tick入口（由Harmony Patch Actor.updateAge Postfix调用）。
        /// 每个单位年龄增长时触发，检查该单位是否过了一年。
        /// 禁令4：不在Update中遍历任何单位，全部结算由年龄事件驱动。
        /// 返回true表示触发了年度结算，false表示未触发。
        /// </summary>
        public static bool OnActorAgeUpdated(Actor actor)        {
            if (actor == null || !actor.isAlive()) return false;
            if (World.world == null) return false;

            // 获取当前年龄整数（getAge()返回游戏内年龄，每年+1）
            int ageNow = Mathf.FloorToInt((float)actor.getAge());
            if (ageNow < 1) return false; // 1岁以下不结算

            // 读取该单位上一次结算年份
            int ageLast = CultivationData.GetLastSettledYear(actor);
            if (ageLast == 0) ageLast = ageNow; // 首次触发，初始化

            if (ageNow <= ageLast) return false; // 年龄未增长，不结算

            // 全局年度结算（每年只执行一次：凡人觉醒、活跃超能者修炼/突破、灾变、维度投影；内部按世界年防重）
            // 注意：不再执行单位级结算，因为全局结算已对所有活跃超能者执行SettleSingleCultivator
            // 之前的重复结算导致每个超能者每年被结算两次，能量积累速度是预期的两倍
            ExecuteGlobalAnnualSettlement();

            // 更新该单位的上一次结算年份（用于调试和追踪）
            CultivationData.SetLastSettledYear(actor, ageNow);
            return true;
        }

        /// <summary>重置年度检测状态（读档、新世界创建时调用）</summary>
        public static void ResetYearTracker()
        {
            _globalSettledYear = -1;
            // v0.47.12：换世界/读档时丢弃上一份世界的年度管线（否则会在新世界继续做旧世界的步骤）
            _annualStep = AnnualStep.None;
            _annualStepYear = -1;
            _annualRestartYears = 0;
            _pendingBreakthrough.Clear();
            _pendingBreakthroughSet.Clear();
            RebuildActiveList();
        }

        /// <summary>当前世界时间年（1年=60秒游戏时间），用于全局结算防重标记（与AnnualTickDriver的SECONDS_PER_YEAR一致）</summary>
        private static int GetWorldYear()
        {
            if (World.world == null) return -1;
            try { return Mathf.FloorToInt((float)(World.world.getCurWorldTime() / 60.0)); }
            catch { return -1; }
        }

        /// <summary>强制触发一次全局年度结算（v0.47.11：立即把分帧管线跑完，保持"点了就生效"）</summary>
        public static void ForceAnnualSettlement()
        {
            ExecuteGlobalAnnualSettlement(true);
            int guard = 0;
            while (HasPendingAnnualSteps && guard++ < 24) RunAnnualStep(_annualStep);

            // 对所有活跃超能者强制结算一次
            var snapshot = new List<long>(_activeCultivatorIds);
            foreach (long id in snapshot)
            {
                Actor actor = FindActorById(id);
                if (actor != null && actor.isAlive() && CultivationData.IsAscended(actor))
                {
                    ExecuteUnitAnnualSettlement(actor);
                }
            }
        }

        // ============================================================
        //  年度结算主流程（拆分为全局结算 + 单位结算）
        // ============================================================

        /// <summary>
        /// 公共入口：触发一次全局年度结算（由AnnualTickDriver全局时间驱动调用）。
        /// 不遍历单位，仅执行全局结算（凡人觉醒抽样、灾变、维度投影、持久化）。
        /// 单位级结算在AwakenMortals和活跃超能者列表中处理。
        /// </summary>
        public static void TriggerGlobalAnnualSettlement()
        {
            ExecuteGlobalAnnualSettlement();
        }

        /// <summary>全局年度结算（每年只执行一次：战乱失控指数、凡人觉醒、灾变、维度投影、持久化）</summary>
        private static float _lastHighSpeedSettleTime = -1f;

        /// <summary>当前倍速倍率（1=正常，10000=极速）。v0.45.2 高倍速适配。</summary>
        public static float CurrentSpeedMultiplier
        {
            get
            {
                try { return Config.time_scale_asset != null ? Config.time_scale_asset.multiplier : 1f; }
                catch { return 1f; }
            }
        }

        /// <summary>是否高倍速（>50倍）。高倍速下年度结算改为真实时间节流。</summary>
        /// <remarks>v0.47.15：按帧缓存。IsHighSpeed 被命中链（每次 getHit、每次粒子生成）、
        /// 每个单位每年的结算、演出闸门调用，每秒可达数千次；而 CurrentSpeedMultiplier 里带
        /// try/catch + 静态属性链。缓存到帧级后，热路径只剩一次 int 比较。</remarks>
        private static int _highSpeedFrame = -1;
        private static bool _highSpeedCached;

        public static bool IsHighSpeed
        {
            get
            {
                int frame = Time.frameCount;
                if (frame == _highSpeedFrame) return _highSpeedCached;
                _highSpeedFrame = frame;
                try { _highSpeedCached = CurrentSpeedMultiplier > 50f; }
                catch { _highSpeedCached = false; }
                return _highSpeedCached;
            }
        }

        // ============================================================
        //  v0.47.11：年度全局结算「分帧管线」
        //
        //  原实现把 7 个步骤塞在同一次调用里（实测单帧 20~40ms，觉醒大时上百 ms）。
        //  现在触发时只做节流/去重并标记"这一年的活待做"，由 AnnualTickDriver 每帧
        //  按预算执行一个步骤：单帧最多几毫秒，年度工作在若干帧内平滑完成。
        // ============================================================
        private enum AnnualStep
        {
            None = 0,
            Misc,
            Awaken,
            Lava,
            ProtoEvo,
            Enqueue,
            Disaster,
            Tail,
            Done,
        }

        private static AnnualStep _annualStep = AnnualStep.None;
        private static int _annualStepYear;
        private static int _annualRestartYears;   // 管线进行中又到来的年度触发数（做完一轮后补做）

        /// <summary>是否还有年度步骤待执行</summary>
        public static bool HasPendingAnnualSteps => _annualStep != AnnualStep.None && _annualStep != AnnualStep.Done;

        /// <summary>当前年度管线步骤序号（调试用）</summary>
        public static int AnnualStepIndex => (int)_annualStep;

        private static void ExecuteGlobalAnnualSettlement(bool force = false)
        {
            // v0.47.0：入口耗时归因（现在只包含节流/去重，真正的活由管线分摊）
            long perfT0 = PerfMeter.Begin();
            try { BeginGlobalAnnualSettlement(force); }
            finally { PerfMeter.End(PerfMeter.Section.AnnualGlobal, perfT0); }
        }

        private static void BeginGlobalAnnualSettlement(bool force)
        {
            int year = GetWorldYear();

            // v0.47.12：先过"这次触发到底该不该算一次结算"，再判断管线是否在忙。
            // 否则高倍速下 updateAge 每秒几百次触发，会在管线进行期间不断把"补做年数"顶到上限，
            // 管线一结束就连做 8 年，相当于自己给自己加活。
            if (IsHighSpeed && !force)
            {
                float now = Time.unscaledTime;
                const float settleInterval = 5f;
                if (_lastHighSpeedSettleTime > 0f && now - _lastHighSpeedSettleTime < settleInterval) return;
                _lastHighSpeedSettleTime = now;
            }
            else
            {
                if (!force && year >= 0 && _globalSettledYear == year) return;
            }

            // 上一年度的活还没做完：记下"完成后补做几年"（最多补 3 年），避免步骤交错或丢年
            if (HasPendingAnnualSteps)
            {
                if (_annualRestartYears < 3) _annualRestartYears++;
                return;
            }

            if (year >= 0) _globalSettledYear = year;

            _annualStepYear = year;
            _annualStep = AnnualStep.Misc;
            _annualRestartYears = 0;
            DSDebug.Verbose($"===== 全局年度结算开始（分帧，第{year}年） =====");
        }

        /// <summary>每帧消费年度步骤（由 AnnualTickDriver 调用）</summary>
        public static void DrainAnnualSteps(float pMsBudget)
        {
            if (!HasPendingAnnualSteps) return;
            float start = Time.realtimeSinceStartup;
            float budgetSec = Mathf.Max(0.5f, pMsBudget) * 0.001f;
            while (HasPendingAnnualSteps)
            {
                RunAnnualStep(_annualStep);
                if (Time.realtimeSinceStartup - start >= budgetSec) break;
            }
        }

        private static void RunAnnualStep(AnnualStep step)
        {
            try
            {
                switch (step)
                {
                    case AnnualStep.Misc: StepMisc(); break;
                    case AnnualStep.Awaken: StepAwaken(); break;
                    case AnnualStep.Lava: StepLava(); break;
                    case AnnualStep.ProtoEvo: StepProtoEvo(); break;
                    case AnnualStep.Enqueue: StepEnqueue(); break;
                    case AnnualStep.Disaster: StepDisaster(); break;
                    case AnnualStep.Tail: StepTail(); break;
                }
            }
            catch (Exception e)
            {
                DSDebug.Error($"全局年度结算步骤 {step} 异常: {e.Message}\n{e.StackTrace}");
            }

            _annualStep = NextStep(step);
            if (_annualStep == AnnualStep.Done)
            {
                DSDebug.Verbose($"===== 全局年度结算完成，活跃超能者={_activeCultivatorIds.Count} =====");
                if (_annualRestartYears > 0)
                {
                    // 结算期间又来过年度触发：立刻做下一年的（仍按步骤分摊）
                    _annualRestartYears--;
                    _annualStepYear = GetWorldYear();
                    _annualStep = AnnualStep.Misc;
                }
                else
                {
                    _annualStep = AnnualStep.None;
                }
            }
        }

        private static AnnualStep NextStep(AnnualStep step)
        {
            switch (step)
            {
                case AnnualStep.Misc: return AnnualStep.Awaken;
                case AnnualStep.Awaken: return AnnualStep.Lava;
                case AnnualStep.Lava: return AnnualStep.ProtoEvo;
                case AnnualStep.ProtoEvo: return AnnualStep.Enqueue;
                case AnnualStep.Enqueue: return AnnualStep.Disaster;
                case AnnualStep.Disaster: return AnnualStep.Tail;
                default: return AnnualStep.Done;
            }
        }

        // ---- 各步骤实现（从原来的整段结算拆出，顺序与语义保持不变） ----

        private static void StepMisc()
        {
            long t0 = PerfMeter.Begin();
            try
            {
                // 清理失效ID + 补充注册新单位的死亡回调
                CleanupInactiveCultivators();
                Events.EventHooks.CheckAndHookNewActors();

                // 动态真神纪元检查当前主宰是否存活，陨落则纪元更迭
                try { CheckDominatorAlive(); } catch (Exception e) { DSDebug.Warning($"主宰存活检查异常: {e.Message}"); }

                // 战乱+地形破坏失控指数结算
                Events.EventHooks.OnAnnualTick();

                // 神名念诵——登神级单位年度仪式，召唤回归池之神降临（v0.18.86）
                try { Code.Realm.PantheonSummon.AnnualSummonCheck(); }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 神名念诵异常: " + dsEx.Message); }
            }
            finally { PerfMeter.End(PerfMeter.Section.AnnualMisc, t0); }
        }

        private static void StepAwaken()
        {
            long t0 = PerfMeter.Begin();
            try { AwakenMortals(0.006f); }
            finally { PerfMeter.End(PerfMeter.Section.AnnualAwaken, t0); }
        }

        private static void StepLava()
        {
            long t0 = PerfMeter.Begin();
            try
            {
                // 自家岩浆的自然冷却（否则打完架满图岩浆永远不消）
                try { Code.Combat.DSTerrainDestruction.CoolOldLava(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            }
            finally { PerfMeter.End(PerfMeter.Section.AnnualLava, t0); }
        }

        private static void StepProtoEvo()
        {
            long t0 = PerfMeter.Begin();
            try
            {
                // 超能进阶（年度自动事件，极低概率，境界+年限门槛）
                try { Code.Realm.Prototype.PrototypeEvolution.AnnualSweep(); }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 超能进阶年度扫描异常: " + dsEx.Message); }
            }
            finally { PerfMeter.End(PerfMeter.Section.AnnualProtoEvo, t0); }
        }

        private static void StepEnqueue()
        {
            int year = _annualStepYear;
            // 活跃超能者年度结算只入队，真正的单位结算由 AnnualTickDriver 每帧按预算消费
            var snapshot = new List<long>(_activeCultivatorIds);
            // 高倍速时分成两组，每年只结算一组，两年轮完一圈
            if (IsHighSpeed && snapshot.Count > 100)
            {
                int group = year % 2; // 0=第一组，1=第二组
                var filtered = new List<long>(snapshot.Count / 2 + 1);
                for (int i = 0; i < snapshot.Count; i++)
                {
                    if ((i % 2) == group) filtered.Add(snapshot[i]);
                }
                snapshot = filtered;
            }
            // 组织清理提到循环外每年一次
            try { Code.Sect.SectManager.CleanupEmptySects(); } catch (Exception) { }
            // 兜底类维护（组织归属/自动收藏/定相补齐）按人口降频——大世界每 3 年做一次
            bool runBackfill = snapshot.Count < 200 || (year % 3 == 0);
            EnqueueUnitSettlement(snapshot, runBackfill);
        }

        private static void StepDisaster()
        {
            long t0 = PerfMeter.Begin();
            try
            {
                // 灾变系统年度结算（天地屏障、虚空裂隙）
                if (Code.Core.GeneCultivationConfig.EnableDisasterSystem) Disaster.DisasterManager.OnAnnualTick();
                // 宏观维度空间年度结算
                Dimension.DimensionRealmManager.OnAnnualTick();
            }
            finally { PerfMeter.End(PerfMeter.Section.AnnualDisaster, t0); }
        }

        private static void StepTail()
        {
            long t0 = PerfMeter.Begin();
            try
            {
                // 境界内容系统年度结算（技能冷却、事件、建筑效果）
                Realm.RealmAbilities.OnAnnualTick();
                Realm.RealmMechanics.OnAnnualTick(); // 基因化身回收 + 神眷清理
                if (Code.Core.GeneCultivationConfig.EnableRealmEvents) Realm.RealmEvents.OnAnnualTick();
                Realm.TitleSuffixManager.OnAnnualTick(); // v0.33.7：阶位之王年度结算

                // 年度信仰结算（登神级收集信徒贡献的信仰能量）
                Realm.VanillaIntegration.AnnualFaithSettlement();

                // 自动创办组织（高阶无组织超能者有概率自行组建组织）
                AutoFoundSects();
            }
            finally { PerfMeter.End(PerfMeter.Section.AnnualTitle, t0); }
        }

        /// <summary>动态真神纪元：检查当前主宰是否存活，陨落则纪元更迭</summary>
        private static void CheckDominatorAlive()
        {
            var dominator = Realm.RealmJudge.GetCurrentDominator();
            if (dominator == null) return;

            // 通过ID查找主宰Actor，检查是否存活
            long actorId;
            if (!long.TryParse(dominator.ActorId, out actorId)) return;

            Actor actor = FindActorById(actorId);
            if (actor == null || !actor.isAlive())
            {
                // 主宰陨落  纪元更迭
                string deadName = dominator.Name;
                int oldEra = Realm.RealmJudge.GetCurrentEra();
                Realm.RealmJudge.OnDominatorDeath(dominator.ActorId);
                int newEra = Realm.RealmJudge.GetCurrentEra();

                DSDebug.Verbose($"[GeneCultivation] 纪元主宰 {deadName} 陨落，第{oldEra}纪元终结，第{newEra}纪元开启（混沌无主）");

                // 全局通知 + 历史记录
                try
                {
                    DSNotificationManager.NotifyMajor(UILocalization.Get("era_change_god_death_title"),
    string.Format(UILocalization.Get("era_change_god_death_desc"), deadName, oldEra, newEra));
                    DSEventManager.RecordEvent(
                        DSEventType.Divine,
                        UILocalization.Get("era_change_title"),
                        string.Format(UILocalization.Get("era_change_desc"), deadName, oldEra, newEra),
                        deadName,
                        long.TryParse(dominator.ActorId, out long aid) ? aid : 0,
                        13
                    );
                }
                catch (Exception e)
                {
                    DSDebug.Warning($"纪元更迭通知失败: {e.Message}");
                }
            }
        }

        // ============================================================
        // v0.26.111：年度单位结算分帧摊还（按《性能优化架构》模板）
        // 全局步骤立即执行（组织/灾变/维度/境界事件等），单位级结算入队，
        // 由 AnnualTickDriver 每帧按 PerfGovernor.ProcessBudget 消费——
        // 1000+ 单位不会再把一帧卡死，高倍速只是队列消费更快。
        // ============================================================
        private struct UnitSettleJob
        {
            public long Id;
            public bool Backfill;
        }

        private static readonly Queue<UnitSettleJob> _pendingUnitSettle = new Queue<UnitSettleJob>(256);
        // v0.47.0：入队去重。原来同一单位可能在一个窗口里被重复入队 → 一年多结算，能量/掌控度双倍。
        private static readonly HashSet<long> _pendingUnitSet = new HashSet<long>();
        private const int MaxPendingUnits = 20000;
        private static int _pendingBackfilled;
        private static int _droppedUnitSettle;
        private static float _lastSlowUnitLog = -999f;   // v0.47.7：慢单位诊断限频

        public static bool HasPendingUnitWork => _pendingUnitSettle.Count > 0;
        public static int PendingUnitCount => _pendingUnitSettle.Count;
        /// <summary>累计因积压被丢弃的单位结算次数（可观测，便于定位"为什么某些单位不涨"）</summary>
        public static int DroppedUnitSettleCount => _droppedUnitSettle;

        /// <summary>把这一年的单位结算入队（分帧消费）</summary>
        public static void EnqueueUnitSettlement(List<long> pIds, bool pRunBackfill)
        {
            if (pIds == null || pIds.Count == 0) return;
            // v0.47.0：超容量时丢最老的一半（而不是 Clear 全部）。
            // 旧行为会把新旧批次一起清空 → 只有活跃列表头部单位被反复结算、尾部永远轮不到。
            int overflow = _pendingUnitSettle.Count + pIds.Count - MaxPendingUnits;
            if (overflow > 0) DropOldest(overflow);
            for (int i = 0; i < pIds.Count; i++)
            {
                long id = pIds[i];
                if (!_pendingUnitSet.Add(id)) continue;   // 已在队列里，去重
                _pendingUnitSettle.Enqueue(new UnitSettleJob { Id = id, Backfill = pRunBackfill });
            }
        }

        /// <summary>丢弃最老的 count 个待结算项（同步从去重集合移除）</summary>
        private static void DropOldest(int count)
        {
            int dropped = 0;
            for (int i = 0; i < count && _pendingUnitSettle.Count > 0; i++)
            {
                UnitSettleJob old = _pendingUnitSettle.Dequeue();
                _pendingUnitSet.Remove(old.Id);
                dropped++;
            }
            _droppedUnitSettle += dropped;
            if (dropped > 0)
            {
                DSDebug.Warning($"[GeneCultivation] 年度结算队列积压，丢弃最老 {dropped} 项（累计 {_droppedUnitSettle}），剩余 {_pendingUnitSettle.Count}");
            }
        }

        /// <summary>
        /// 每帧消费一批。v0.26.112：改为**时间预算**（默认 2ms/帧，档位越低越小）而不是固定个数——
        /// 慢机器上单位结算更贵时也不会超预算；快机器/队列积压时能一口气追平，延迟更低。
        /// v0.47.0：单单位超预算也立即收手（防单个 O(N) 单位吃光整帧）。
        /// </summary>
        public static void FlushUnitSettlement(float pMsBudget, int pHardCap = 400)
        {
            if (_pendingUnitSettle.Count == 0) return;
            float start = UnityEngine.Time.realtimeSinceStartup;
            float budgetSec = Mathf.Max(0.2f, pMsBudget) * 0.001f;
            float deadline = start + budgetSec;
            int done = 0;
            while (done < pHardCap && _pendingUnitSettle.Count > 0)
            {
                if (done > 0 && UnityEngine.Time.realtimeSinceStartup >= deadline) break;
                UnitSettleJob job = _pendingUnitSettle.Dequeue();
                _pendingUnitSet.Remove(job.Id);
                done++;
                // v0.47.4：按单位计时（calls=实际结算单位数，单次最差=最贵的那个单位，峰值窗口=每秒总耗时）
                long unitT0 = PerfMeter.Begin();
                Actor settledActor = null;
                try
                {
                    Actor actor = FindActorById(job.Id);
                    settledActor = actor;
                    if (actor == null || !actor.isAlive() || !CultivationData.IsAscended(actor)) continue;

                    if (job.Backfill)
                    {
                        try { Code.Sect.SectManager.EnsureSectMembership(actor); } catch (Exception) { }
                        try { Code.Core.AutoFavoriteManager.CheckAndAutoFavorite(actor); } catch (Exception) { }
                        try { CultivationData.UnlockGene(actor, ElementDef.SuperSourceGeneId); } catch (Exception) { }
                        try
                        {
                            if (!Code.Realm.Prototype.PrototypeRegistry.HasPrototype(actor))
                            {
                                Code.Realm.Prototype.GeneAffinityBridge.SyncAffinities(actor);
                                string newProto = Code.Realm.Prototype.GeneAffinityBridge.RollPrototype(actor);
                                if (!string.IsNullOrEmpty(newProto)) _pendingBackfilled++;
                            }
                        }
                        catch (Exception) { }
                    }

                    ExecuteUnitAnnualSettlement(actor);
                }
                catch (Exception e)
                {
                    DSDebug.Verbose("[年度结算] 分帧单位结算异常: " + e.Message);
                }
                finally { PerfMeter.End(PerfMeter.Section.UnitSettle, unitT0); }

                // v0.47.7：慢单位诊断（实测出现过单单位 40ms）。30 秒最多报一条，指明是谁、几阶。
                double unitMs = PerfMeter.ElapsedMs(unitT0);
                if (unitMs > 5.0 && Time.realtimeSinceStartup - _lastSlowUnitLog > 30f)
                {
                    _lastSlowUnitLog = Time.realtimeSinceStartup;
                    int slowTier = settledActor != null ? CultivationData.GetRealmTier(settledActor) : 0;
                    DSDebug.Warning($"[年度结算] 单单位结算 {unitMs:F1}ms：阶{slowTier} id={job.Id} name={(settledActor != null ? settledActor.getName() : "?")}");
                }
                // 单单位超预算：立刻收手，下一帧继续（避免一个全图扫描的单位把整帧吃光）
                if (UnityEngine.Time.realtimeSinceStartup - start >= budgetSec * 2f) break;
            }
            if (!HasPendingUnitWork && _pendingBackfilled > 0)
            {
                DSDebug.Verbose($"[GeneCultivation] 超能定相补齐: {_pendingBackfilled} 个");
                _pendingBackfilled = 0;
            }
        }

        /// <summary>单位年度结算（每个单位年龄增长时调用：超能者结算超能能量/失控指数/进阶，凡人检查觉醒）</summary>
        private static void ExecuteUnitAnnualSettlement(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;

            try
            {
                if (CultivationData.IsAscended(actor))
                {
                    // 超能者：执行超能能量/失控指数/深度觉醒/进阶/境界跌落/失控惩罚
                    SettleSingleCultivator(actor);
                }
                else
                {
                    // 凡人：单独检查觉醒（全局AwakenMortals已抽样，这里补漏）
                    TryAwakenSingleMortal(actor);
                }
            }
            catch (Exception e)
            {
                DSDebug.Error("[GeneCultivation] 单位年度结算异常: " + e.Message + "\n" + e.StackTrace);
            }
        }

        /// <summary>对单个超能者执行步骤2~7的完整结算</summary>
        private static void SettleSingleCultivator(Actor actor)
        {
            // v0.26.116：11 阶+ 年度兜底——保持飞行、清掉溺水/燃烧状态
            // v0.28.6：不再每年强制起飞（会造成"永远在飞"）；飞行只在突破时设置
            try { Code.Realm.HighTierFlight.ClearEnvironmentStatuses(actor); } catch (Exception) { }
            // v0.26.129：11 阶+ 年度主动造陆（站在水/岩浆上，或身处维度空间时）
            try
            {
                if (Code.Data.CultivationData.GetRealmTier(actor) >= 11)
                {
                    bool needLand = Code.Dimension.DimensionRealmManager.IsInDimension(actor);
                    try
                    {
                        var tile = World.world != null ? World.world.GetTileSimple((int)actor.current_position.x, (int)actor.current_position.y) : null;
                        if (tile != null && tile.Type != null && tile.Type.liquid) needLand = true;
                    }
                    catch (Exception) { }
                    // v0.27.4：改由 TickLandReshape 每秒处理，这里不再重复
                }
            }
            catch (Exception) { }
            // 神创基因旧存档适配：10阶以上单位自动解锁神创基因
            try
            {
                int tier = CultivationData.GetRealmTier(actor);
                if (tier >= 10 && !CultivationData.IsDivineGeneUnlocked(actor))
                {
                    CultivationData.UnlockDivineGene(actor);
                }
            }
            catch { }
            
            //  年度统计钩子：修炼年数+1，更新历史失控峰值
            try { CultivationData.AddCultivationYear(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleSingleCultivator 异常: " + dsEx.Message); }
            try { CultivationData.UpdateMaxTurbulence(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleSingleCultivator 异常: " + dsEx.Message); }

            if (Code.Core.GeneCultivationConfig.EnableAutoCultivation)
            {
                // 步骤2：超能能量结算（v0.47.10：细分归因，定位实测中 40ms 的慢单位）
                long qiT0 = PerfMeter.Begin();
                try { EnergyTurbulenceCalculator.SettleAnnualQi(actor); }
                finally { PerfMeter.End(PerfMeter.Section.SettleQi, qiT0); }

                long genesT0 = PerfMeter.Begin();
                try
                {
                    // 步骤2.1：更新基因能量缓存（年度Tick时计算，战斗时直接读取，减轻性能负担）
                    try { GeneEnergyCalculator.CalculateAndCacheGeneEnergy(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleSingleCultivator 异常: " + dsEx.Message); }
                    // 步骤2.1.1：更新基因连锁加成缓存（年度Tick时计算，战斗时直接读取，减轻性能负担）
                    try { GeneLinkageSystem.RefreshLinkageCaches(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleSingleCultivator 异常: " + dsEx.Message); }
                }
                finally { PerfMeter.End(PerfMeter.Section.SettleGenes, genesT0); }

                // 注：GE 攻速/射程/速度加成已改由 Actor.updateStats Postfix 应用（stats 每次重建自动带上），
                // 不在年度结算重复调用，避免双倍叠加（GeneEnergyAttributeApplier.ApplyAttributes）

                //  13阶超神级全局影响：全球超能者能量恢复+20%
                try
                {
                    if (Realm.RealmFeatures.HasTrueGodInWorld())
                    {
                        float currentQi = CultivationData.GetEnergy(actor);
                        float bonus = currentQi * 0.20f;
                        if (bonus > 1f)
                        {
                            CultivationData.SetEnergy(actor, currentQi + bonus);
                        }
                    }
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleSingleCultivator 异常: " + dsEx.Message); }

                //  v0.45.18：真神/超神创造世界能力
                // 真神（12阶）：每年在周围随机造山、种树、造水
                // 超神（13阶）：每年在周围随机造山、种树、造水，还能创造生物
                try
                {
                    int tier = CultivationData.GetRealmTier(actor);
                    if (tier >= 12 && World.world != null)
                    {
                        int cx = (int)actor.current_position.x;
                        int cy = (int)actor.current_position.y;
                        System.Random rng = new System.Random((int)(actor.id + World.world.map_stats.year));

                        // 真神/超神：在周围5格范围内随机改造地形
                        int radius = tier >= 13 ? 6 : 4;
                        int transformCount = tier >= 13 ? 5 : 3;

                        for (int i = 0; i < transformCount; i++)
                        {
                            int dx = rng.Next(-radius, radius + 1);
                            int dy = rng.Next(-radius, radius + 1);
                            WorldTile tile = World.world.GetTileSimple(cx + dx, cy + dy);
                            if (tile == null || tile.Type == null) continue;
                            if (tile.Type.liquid) continue;

                            int action = rng.Next(0, 3);
                            try
                            {
                                if (action == 0)
                                {
                                    // 造山（升高地形）
                                    MapAction.increaseTile(tile, false, "flash");
                                }
                                else if (action == 1)
                                {
                                    // 种树（种植物）
                                    TopTileType forest = AssetManager.top_tiles.get("forest");
                                    if (forest != null)
                                    {
                                        MapAction.growGreens(tile, forest);
                                    }
                                }
                                else
                                {
                                    // 造水（变成液体）
                                    MapAction.setOcean(tile);
                                }
                            }
                            catch { }
                        }

                        // 超神（13阶）：还能创造生物
                        if (tier >= 13)
                        {
                            int spawnCount = rng.Next(1, 3);
                            for (int i = 0; i < spawnCount; i++)
                            {
                                int dx = rng.Next(-2, 3);
                                int dy = rng.Next(-2, 3);
                                WorldTile tile = World.world.GetTileSimple(cx + dx, cy + dy);
                                if (tile == null || tile.Type == null) continue;
                                if (tile.Type.liquid) continue;

                                try
                                {
                                    // 在旁边创造一个普通人类
                                    World.world.units.spawnNewUnitByPlayer("human", tile, pSpawnSound: false);
                                }
                                catch { }
                            }
                        }
                    }
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleSingleCultivator 创造世界能力异常: " + dsEx.Message); }

                // 步骤3：失控指数结算
                float externalGain = EnergyTurbulenceCalculator.ConsumeAnnualTurbulenceGain(actor);
                EnergyTurbulenceCalculator.SettleAnnualTurbulence(actor, externalGain);

                //  自动进入/排斥维度空间
                try
                {
                    int tier = CultivationData.GetRealmTier(actor);
                    bool isInDimension = CultivationData.IsInDimensionSpace(actor);

                    // 11阶以上自动登记为空间居民（v0.13.0 世界级：登记不切图，进入空间时随行）
                    if (tier >= 11 && !isInDimension)
                    {
                        Code.Dimension.DimensionRealmManager.RegisterAsInhabitant(actor);
                    }
                    // 非11阶单位已登记 → 取消登记
                    else if (tier < 11 && isInDimension)
                    {
                        Code.Dimension.DimensionRealmManager.UnregisterInhabitant(actor);
                        // 扣血惩罚
                        // 扣血惩罚：当前血量存在 actor.data.health（int类型）
                        try
                        {
                            var hpData = Code.Data.ActorDataAccessor.GetData(actor);
                            if (hpData != null) hpData.health = (int)(hpData.health * 0.9f);
                        }
                        catch { }
                        DSDebug.Verbose($"[GeneCultivation] 非11阶单位 {actor.name} 被排斥出维度空间，扣10%血");
                    }
                }
                catch (Exception e)
                {
                    DSDebug.Verbose($"[GeneCultivation] 自动进入维度空间失败: {e.Message}");
                }

                //  维度空间效果：修炼加速+失控消解
                try
                {
                    if (CultivationData.IsInDimensionSpace(actor))
                    {
                        // 修炼加速：额外获得100%超能能量
                        float currentQi = CultivationData.GetEnergy(actor);
                        float spaceBonus = currentQi * 1.0f;
                        if (spaceBonus > 1f)
                        {
                            CultivationData.SetEnergy(actor, currentQi + spaceBonus);
                        }

                        // 失控消解：额外降低5点失控指数
                        float turb = CultivationData.GetTurbulence(actor);
                        if (turb > 0f)
                        {
                            CultivationData.SetTurbulence(actor, Mathf.Max(0f, turb - 5f));
                        }

                        // 空间能量自动恢复（每年+10）
                        float spaceEnergy = CultivationData.GetDimensionSpaceEnergy(actor);
                        CultivationData.SetDimensionSpaceEnergy(actor, spaceEnergy + 10f);
                    }
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleSingleCultivator 异常: " + dsEx.Message); }

                // 步骤4：深度觉醒经验积累
                EnergyTurbulenceCalculator.SettleEnlightenment(actor);
            // v0.35.3 (P2/P4)：按表达层级重算基因属性差 + 单属性上限
            try { Code.Realm.Genome.GeneStatBonus.ApplyAnnual(actor); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                // 步骤4.5：能力掌控度提升（现代超能体系，替代印记系统）
                //  掌控度通过年度修炼自动提升，达到100才能突破
                SettleAnnualMastery(actor);

                // 步骤4.6：《超能协定》年度结算（v0.25.86）
                //  控制力亚线性累积（C2：年增 1+0.5·ln(1+C)）；失衡缺口推高既有失控指数（S1）
                Code.Realm.SuperpowerPact.SettleAnnual(actor);

                // 步骤4.8：基因图谱解锁检查（检查当前境界的基因节点是否满足解锁条件）
                long graphT0 = PerfMeter.Begin();
                try { SettleGeneGraph(actor); }
                finally { PerfMeter.End(PerfMeter.Section.SettleGraph, graphT0); }
            }

            if (Code.Core.GeneCultivationConfig.EnableAutoBreakthrough)
            {
                // 步骤5：进阶判定（v0.47.13：只入队——实测单次突破链 12ms，
                // 由驱动每帧做 1~2 个，避免它把某一帧的单位结算撑到 30ms）
                QueueBreakthrough(actor);
            }

            // 步骤6：失控惩罚应用
            EnergyTurbulenceCalculator.ApplyTurbulencePenalties(actor);

            // 步骤8：战斗位格防护（跨阶伤害衰减回溯）
            // v0.18.3：即时境界压制接管后，回溯式只在关闭即时压制时兜底，避免双重结算
            if (!DSConfigManager.EnableRealmSuppression)
            {
                Combat.CombatRank.ApplyCombatRankProtection(actor);
            }

            // 步骤9：状态持续时间递减（深度觉醒等）
            SettleStatusDurations(actor);

            // 步骤10：境界特色机制（每个境界独特的年度效果）
            long featT0 = PerfMeter.Begin();
            try { Realm.RealmFeatures.ApplyAnnualRealmFeatures(actor); }
            finally { PerfMeter.End(PerfMeter.Section.SettleFeatures, featT0); }

            // 步骤11：年度刷新称号（组织职位/基因变化自动反映；基因称号已缓存不会变）
            try { Code.Realm.TitleSuffixManager.UpdateTitleSuffix(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleSingleCultivator 异常: " + dsEx.Message); }

            // 步骤12：组织贡献年度累积（按职位，供组织贡献榜/单位窗口显示）
            try
            {
                int sectRank = CultivationData.GetSectRank(actor);
                if (sectRank > 0)
                {
                    float contrib = Code.Sect.SectManager.GetAnnualContribution(sectRank);
                    if (contrib > 0f) CultivationData.AddSectContribution(actor, contrib);
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleSingleCultivator 组织贡献异常: " + dsEx.Message); }
        }

        /// <summary>年度能力掌控度提升（现代超能体系，替代印记系统）</summary>
        private static void SettleAnnualMastery(Actor actor)
        {
            if (actor == null || !CultivationData.IsAscended(actor)) return;

            try
            {
                int tier = CultivationData.GetRealmTier(actor);
                if (tier <= 0 || tier >= 13) return; // 真神不需要再提升掌控度

                float currentMastery = CultivationData.GetMastery(actor);
                if (currentMastery >= 100f) return; // 已经完全掌控

                // 基础掌控度提升：低阶快，高阶慢
                // 1-3阶：每年15点，4-6阶：每年10点，7-9阶：每年7点，10-12阶：每年5点
                float baseGain = 15f;
                if (tier >= 4) baseGain = 10f;
                if (tier >= 7) baseGain = 7f;
                if (tier >= 10) baseGain = 5f;

                // 深度觉醒状态：×2.0
                float enlightMultiplier = CultivationData.GetEnlightenmentDuration(actor) > 0f ? 2.0f : 1.0f;

                // 修炼配置倍率
                float configMultiplier = CultivationConfig.CultivationRateMultiplier;

                // 基因节点修炼效率加成
                var geneEffects = GeneGraphManager.CalculateEffects(actor);
                float geneCultBonus = 1f + geneEffects.CultivationBonus / 100f;

                //  原版智力属性加成：smart/genius/blessed/scholar/mage等特质提升修炼速度
                float vanillaIntBonus = VanillaInteractionManager.GetCultivationSpeedMultiplier(actor);

                //  真神/超神纪元修炼加成：纪元主宰的基因染色体决定全局掌控度提升速度
                float eraCultBonus = 1f + GeneEnergyCalculator.GetEraCultivationBonus();

                // 计算最终提升
                float finalGain = baseGain * 1.0f * enlightMultiplier * configMultiplier * geneCultBonus * vanillaIntBonus * eraCultBonus;
                // v0.45.8：高倍速下掌控度增长×10，不然200年都攒不够100掌控度
                if (IsHighSpeed) finalGain *= 10f;

                // 随机波动（±20%）
                finalGain *= UnityEngine.Random.Range(0.8f, 1.2f);

                CultivationData.AddMastery(actor, finalGain);

                // P2 桥接：修炼产出同时喂入基因填点进度（§4.3，复用同一次产出，不另造数值）
                try { Code.Realm.Genome.GenomeCultivationProgress.AddProgress(actor, finalGain); }
                catch (Exception ge) { DSDebug.Warning($"基因填点异常: {ge.Message}"); }

                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 能力掌控度提升 {finalGain:F1}  {CultivationData.GetMastery(actor):F1}/100");
            }
            catch (Exception e)
            {
                DSDebug.Warning($"SettleAnnualMastery异常: {actor.getName()}, {e.Message}");
            }
        }

        /// <summary>基因图谱解锁检查（检查当前境界的基因节点是否满足解锁条件）</summary>
        private static void SettleGeneGraph(Actor actor)
        {
            if (actor == null || !CultivationData.IsAscended(actor)) return;

            try
            {
                int tier = CultivationData.GetRealmTier(actor);
                if (tier <= 0 || tier > 13) return;

                // 更新进度数据
                CultivationData.AddGeneContinuousYear(actor);

                float corruption = CultivationData.GetTurbulence(actor);
                if (corruption < 40f)
                {
                    CultivationData.AddGeneLowCorrYear(actor);
                }
                else
                {
                    CultivationData.ResetGeneLowCorrYears(actor);
                    CultivationData.ResetGeneContinuousYears(actor); // 修炼失衡，连续修炼中断
                }

                // 如果有场域，增加场域维持天数（简化处理，每年365天）
                if (tier >= 6)
                {
                    CultivationData.AddGeneDomainDay(actor);
                }

                // 如果深度觉醒状态激活，增加深度觉醒次数
                if (CultivationData.GetEnlightenmentDuration(actor) > 0f)
                {
                    CultivationData.AddGeneDeepEnlight(actor);
                }

                // 检查当前境界的所有基因节点
                var nodes = Realm.GeneGraphManager.GetNodesByTier(tier);
                int newlyUnlocked = 0;

                foreach (var node in nodes)
                {
                    if (CultivationData.IsGeneUnlocked(actor, node.Id)) continue;

                    bool unlocked = false;

                    switch (node.UnlockType)
                    {
                        case Realm.GeneUnlockType.EnergyThreshold:
                            float energy = CultivationData.GetEnergy(actor);
                            unlocked = energy >= node.UnlockParam1;
                            break;

                        case Realm.GeneUnlockType.ContinuousCultivation:
                            unlocked = CultivationData.GetGeneContinuousYears(actor) >= node.UnlockParam1;
                            break;

                        case Realm.GeneUnlockType.CombatKills:
                            unlocked = CultivationData.GetGeneCombatKills(actor) >= node.UnlockParam1;
                            break;

                        case Realm.GeneUnlockType.CombatDefense:
                            unlocked = CultivationData.GetGeneCombatDefense(actor) >= node.UnlockParam1;
                            break;

                        case Realm.GeneUnlockType.AbilityUses:
                            unlocked = CultivationData.GetGeneAbilityUses(actor) >= node.UnlockParam1;
                            break;

                        case Realm.GeneUnlockType.LowCorruption:
                            unlocked = CultivationData.GetGeneLowCorrYears(actor) >= node.UnlockParam2 &&
                                       corruption < node.UnlockParam1;
                            break;

                        case Realm.GeneUnlockType.AgeRequirement:
                            unlocked = actor.getAge() >= node.UnlockParam1;
                            break;

                        case Realm.GeneUnlockType.DeepEnlightenment:
                            unlocked = CultivationData.GetGeneDeepEnlightCount(actor) >= node.UnlockParam1;
                            break;

                        case Realm.GeneUnlockType.DomainMaintain:
                            unlocked = CultivationData.GetGeneDomainDays(actor) >= node.UnlockParam1;
                            break;

                                                case Realm.GeneUnlockType.Ritual:
                            // 顶点基因（第6表达层级·离终极最近）：同染色体链式递进解锁
                            // 必须走完本染色体前5表达层级递进链（15）才能触及本染色体顶点（6）
                            unlocked = CanUnlockRitualElement(actor, node.Id);
                            break;

                                                case Realm.GeneUnlockType.Special:
                            // 特殊条件：达到境界自动解锁
                            unlocked = true;
                            break;

                        case Realm.GeneUnlockType.SourceUnknown:
                            // 未知：本源未展开，当前无法主动获得
                            unlocked = false;
                            break;
                    }

                    if (unlocked)
                    {
                        CultivationData.UnlockGene(actor, node.Id);
                        newlyUnlocked++;
                        DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 解锁基因节点: {node.NameZh} ({node.Id})");
                    }
                }

                if (newlyUnlocked > 0)
                {
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 年度基因图谱解锁: {newlyUnlocked}个新节点");
                }

                //  基因突变机制：完成基因任务后按概率获得，未获得可重复尝试（下一年度）
                try { GeneMutationSystem.AnnualMutationCheck(actor); } catch (Exception e) { DSDebug.Warning($"基因突变异常: {e.Message}"); }
                //  P2 桥接：突变激活的新基因位点有空立即挂载（位点满则留待填点队列）
                try { Code.Realm.Genome.GenomeMutation.SyncAfterMutation(actor); } catch (Exception e) { DSDebug.Warning($"基因挂载异常: {e.Message}"); }
                // 修炼时缓慢提升基因表达层级
                try { Code.Realm.GeneExpressionSystem.CultivationExpressionUpgrade(actor); } catch (Exception e) { DSDebug.Warning($"基因表达提升异常: {e.Message}"); }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"SettleGeneGraph异常: {actor.getName()}, {e.Message}");
            }
        }

        /// <summary>
        /// 顶点基因（第6表达层级·各染色体终点）解锁判定 = 同染色体链式递进 + 各基因差异化条件：
        /// 同染色体前5表达层级全部解锁走完本染色体递进链（15）才能触及本染色体顶点（6）。
        /// 在此基础上，每个第6表达层级基因有各自的额外解锁条件（利用UnlockParam作为阈值参数）：
        ///   超越=金色染色体/登神种族达成；暗物质=基因接近全解锁；
        ///   辐射=累计击杀达标；核力=连续修炼年数达标；折叠=低失控指数；
        ///   量子=深度觉醒经验达标；共鸣=组织高层；真理=全基因图鉴接近完成。
        /// 真理（48号·宇宙终极法则）成神判定在 TraitManager.CanAscendToGod 中单独把关。
        /// </summary>
        private static bool CanUnlockRitualElement(Actor actor, string elementId)
        {
            var elem = ElementDef.GetById(elementId);
            if (elem == null) return false;

            var unlocked = CultivationData.GetUnlockedElements(actor);
            if (unlocked == null || unlocked.Count == 0) return false;

            // 深度：同染色体前5表达层级全部解锁（所有第6表达层级基因的共同基础条件）
            for (int p = 1; p <= 5; p++)
            {
                var prev = ElementDef.GetByGroupPeriod(elem.Group, p);
                if (prev == null) continue;
                if (!unlocked.Contains(prev.Id)) return false;
            }

            // 差异化：各基因额外解锁条件（UnlockParam作为阈值参数，40~54）
            float param = elem.UnlockParam;
            switch (elementId)
            {
                case "gene_organ_function": // 超越（生命染色体顶点）：金色染色体/登神种族达成
                    if (!Code.Realm.TranscendentSpeciesSystem.IsTranscendent(actor))
                    {
                        // 未达登神种族则检查完美生命基因特质
                        if (!actor.hasTrait("ds_perfect_life")) return false;
                    }
                    break;

                case "gene_energy_supply": // 能量供给（超能染色体顶点）：解锁至少20个基因
                    if (unlocked.Count < 20) return false;
                    break;

                case "gene_reaction_speed": // 辐射（能量染色体顶点）：累计击杀数达标
                    if (CultivationData.GetGeneCombatKills(actor) < (int)param) return false;
                    break;

                case "gene_creativity": // 核力（力场染色体顶点）：连续修炼年数达标
                    if (CultivationData.GetGeneContinuousYears(actor) < (int)param) return false;
                    break;

                case "gene_proprioception": // 折叠（时空染色体顶点）：低失控指数（空间折叠需要精密控制）
                    if (CultivationData.GetTurbulence(actor) > param) return false;
                    break;

                case "gene_energy_manipulation": // 量子（信息染色体顶点）：深度觉醒经验达标（param×100）
                    if (CultivationData.GetEnlightenmentExp(actor) < param * 100f) return false;
                    break;

                case "gene_willpower": // 共鸣（意识染色体顶点）：组织高层（职位3，共鸣需要组织连接）
                    if (CultivationData.GetSectRank(actor) < 3) return false;
                    break;

                case "gene_life_sublimation": // 真理（概念染色体顶点）：全基因图鉴接近完成（40/48已知基因）
                    if (unlocked.Count < 40) return false;
                    break;

                default:
                    // 未知第6表达层级基因：仅需同染色体前5表达层级（向后兼容）
                    break;
            }

            return true;
        }

        /// <summary>状态持续时间递减（深度觉醒等有持续时间的状态）</summary>
        private static void SettleStatusDurations(Actor actor)
        {
            // 深度觉醒状态递减
            float enlightDur = CultivationData.GetEnlightenmentDuration(actor);
            if (enlightDur > 0f)
            {
                enlightDur -= 1f;
                if (enlightDur <= 0f)
                {
                    enlightDur = 0f;
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 深度觉醒状态结束");
                }
                CultivationData.SetEnlightenmentDuration(actor, enlightDur);
            }

            //  技能状态效果能量维持消耗
            // 活跃技能状态（ds_ability_*）每年消耗能量维持，能量不足则状态效果提前消失
            try
            {
                if (actor != null && actor.isAlive() && CultivationData.IsAscended(actor))
                {
                    var allAbilities = Realm.RealmAbilities.GetAllAbilities();
                    if (allAbilities != null)
                    {
                        float totalUpkeepCost = 0f;
                        // v0.47.0：复用静态列表，避免每单位每年 new 一个 List
                        var activeAbilities = _statusUpkeepBuffer;
                        activeAbilities.Clear();

                        foreach (var kvp in allAbilities)
                        {
                            var ability = kvp.Value;
                            if (ability == null) continue;
                            // 只对增益型/持续型技能收取维持消耗（伤害型是瞬时的，不维持）
                            if (ability.Type != Realm.AbilityType.Buff &&
                                ability.Type != Realm.AbilityType.Ultimate &&
                                ability.Type != Realm.AbilityType.Heal)
                                continue;

                            // 直接调用hasStatus方法
                            bool hasStatus = false;
                            try
                            {
                                hasStatus = actor.hasStatus(ability.Id);
                            } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleStatusDurations 异常: " + dsEx.Message); }
                            
                            if (hasStatus)
                            {
                                activeAbilities.Add(ability);
                                // 维持消耗 = 技能释放消耗的10%/年
                                totalUpkeepCost += ability.EnergyCost * 0.10f;
                            }
                        }

                        if (activeAbilities.Count > 0 && totalUpkeepCost > 0f)
                        {
                            float currentEnergy = CultivationData.GetEnergy(actor);
                            if (currentEnergy >= totalUpkeepCost)
                            {
                                // 能量足够，扣除维持消耗
                                CultivationData.SetEnergy(actor, currentEnergy - totalUpkeepCost);
                            }
                            else
                            {
                                // 能量不足，移除所有活跃技能状态效果
                                foreach (var ability in activeAbilities)
                                {
                                    try { Code.Core.DSStatusManager.RemoveStatus(actor, ability.Id); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleStatusDurations 异常: " + dsEx.Message); }
                                }
                                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 超能能量不足，{activeAbilities.Count}个技能状态效果提前消散");
                            }
                        }
                    }
                }
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"技能维持消耗结算异常: {e.Message}");
            }
        }

        // ============================================================
        //  进阶判定
        // ============================================================

        // ============================================================
        //  v0.47.13：突破判定队列
        //  实测「结算·突破判定」单次 12ms、峰值窗口 32ms——它内部是完整的突破链
        //  （名额检查/挑战、SetRealmTier 特性、通知、历史、演出）。
        //  改为单位结算只入队，由 AnnualTickDriver 每帧做 1~2 个，单个突破不再撑爆一帧。
        // ============================================================
        private static readonly Queue<Actor> _pendingBreakthrough = new Queue<Actor>();
        private static readonly HashSet<Actor> _pendingBreakthroughSet = new HashSet<Actor>();
        public static int PendingBreakthroughCount => _pendingBreakthrough.Count;

        private static void QueueBreakthrough(Actor actor)
        {
            if (actor == null) return;
            if (!_pendingBreakthroughSet.Add(actor)) return;
            if (_pendingBreakthrough.Count >= 4096)
            {
                _pendingBreakthrough.Clear();
                _pendingBreakthroughSet.Clear();
                return;
            }
            _pendingBreakthrough.Enqueue(actor);
        }

        /// <summary>每帧消费突破队列（默认最多 2 个，每个单独计时）</summary>
        public static void DrainBreakthroughQueue(float pMsBudget, int pMaxItems = 2)
        {
            if (_pendingBreakthrough.Count == 0) return;
            float start = Time.realtimeSinceStartup;
            float budgetSec = Mathf.Max(1f, pMsBudget) * 0.001f;
            int done = 0;
            while (_pendingBreakthrough.Count > 0 && done < pMaxItems)
            {
                if (done > 0 && Time.realtimeSinceStartup - start >= budgetSec) break;
                Actor actor = _pendingBreakthrough.Dequeue();
                _pendingBreakthroughSet.Remove(actor);
                done++;
                if (actor == null || !actor.isAlive()) continue;
                long t0 = PerfMeter.Begin();
                try { TryBreakthrough(actor); }
                catch (Exception e) { DSDebug.Verbose("[GeneCultivation] 突破队列处理异常: " + e.Message); }
                finally { PerfMeter.End(PerfMeter.Section.SettleBreak, t0); }
            }
        }

        private static void TryBreakthrough(Actor actor)
        {
            int tier = CultivationData.GetRealmTier(actor);
            if (tier >= 13) return;
            if (CultivationData.GetTurbulence(actor) >= CultivationConfig.BreakthroughTurbulenceLimit) return;

            // v0.45.2 高倍速适配：高倍速下年龄涨了几百岁但只突破一阶，会出现"人老死了还没到使徒"。
            // 改为循环突破，直到不能突破为止，一次性补完几十年/几百年的境界进度。
            int maxLoops = IsHighSpeed ? 13 : 1; // 高倍速最多循环13次（从0到13），正常只跑1次
            for (int i = 0; i < maxLoops; i++)
            {
                // 优先正规突破
                if (RealmJudge.CanBreakthrough(actor, out _))
                {
                    RealmJudge.DoBreakthrough(actor);
                    continue;
                }

                // 深度觉醒经验足够则尝试深度觉醒突破
                int nextTier = CultivationData.GetRealmTier(actor) + 1;
                if (nextTier <= 13 && CultivationData.GetEnlightenmentExp(actor) >= CultivationData.EnlightenmentNeedFor(nextTier))
                {
                    RealmJudge.DoEnlightenmentBreakthrough(actor);
                    continue;
                }

                break; // 都不满足就退出循环
            }
        }

        // ============================================================
        //  凡人觉醒
        // ============================================================

        /// <summary>
        /// 年度凡人觉醒。每年抽样检查部分凡人，按概率觉醒。
        /// 年度级别的遍历是允许的（禁令4禁止的是逐帧遍历）。
        /// </summary>
        private static void AwakenMortals(float budgetSec)
        {
            if (!Code.Core.GeneCultivationConfig.EnableAutoAwakening)
            {
                DSDebug.Verbose("[GeneCultivation] 自动觉醒已关闭，跳过凡人觉醒抽样");
                return;
            }
            if (World.world == null || World.world.units == null)
            {
                DSDebug.Warning("[GeneCultivation] AwakenMortals: World或units为null");
                return;
            }

            // v0.45.7 高倍速适配：高倍速下放开觉醒上限，所有智慧生物都能觉醒，不然人口多了很快到10%上限就不再觉醒
            int capTotal, capAwakened;
            CountCultivablePopulation(out capTotal, out capAwakened);
            CacheCapCounts(capTotal, capAwakened);   // v0.47.6：供补漏路径复用，避免再扫一遍全图
            if (!IsHighSpeed && AwakenCapReached(capTotal, capAwakened))
            {
                DSDebug.Verbose("[GeneCultivation] 觉醒人口到达上限（" + capAwakened + "/" + capTotal +                     "，上限 " + (Code.Core.GeneCultivationConfig.MaxAwakenedRatio * 100f).ToString("F0") + "%），本年度跳过凡人觉醒");
                return;
            }

            int checkedCount = 0;
            int awakenedCount = 0;
            // v0.45.7：高倍速下每年检查所有凡人，不限制2000个
            int maxCheckPerYear = IsHighSpeed ? 999999 : 2000;
            int totalUnits = 0;
            int errorCount = 0;
            bool budgetHit = false;

            // v0.47.7：按时间预算 + 轮转游标。
            // 实测「年度·凡人觉醒」峰值可达 358ms（觉醒链本身很重），不能再"每次结算把所有单位扫一遍"。
            // 单次最多花 8ms（正常速度 25ms），从上次停下的位置继续，几轮之内所有单位都会被检查到。
            float awakenStart = Time.realtimeSinceStartup;
            // v0.47.11：预算由调用方给（分帧管线里给 6ms，强制结算给 30ms），
            // 这样年度管线单帧不会因为一次性扫完所有单位而超时。
            float awakenBudget = budgetSec > 0f ? budgetSec : (IsHighSpeed ? 0.012f : 0.03f);
            int scanned = 0;

            try
            {
                if (!WorldSafe.TryGetAliveUnits(out var aliveUnits))
                {
                    DSDebug.Warning("[GeneCultivation] AwakenMortals: WorldSafe.TryGetAliveUnits失败");
                    return;
                }

                int total = aliveUnits.Count;
                if (total > 0)
                {
                    int start = _awakenCursor % total;
                    for (int k = 0; k < total; k++)
                    {
                        if (checkedCount >= maxCheckPerYear) break;
                        if (Time.realtimeSinceStartup - awakenStart >= awakenBudget) { budgetHit = true; break; }
                        int idx = start + k;
                        if (idx >= total) idx -= total;
                        scanned++;
                        totalUnits++;
                        Actor actor = aliveUnits[idx];
                        if (actor == null || !actor.isAlive()) continue;

                        try
                        {
                            if (CultivationData.IsAscended(actor)) continue;
                            // v0.18.96 圣所派遣单位：即使境界意外丢失也不当凡人重新觉醒（防"放置登神被播报觉醒"）
                            if (Code.Realm.TrueGodManager.IsSanctuaryBorn(actor)) continue;

                            // 动物也可以觉醒超能（现代超能体系特色），达到3阶后自动获得高级脑功能区·文明化
                            if (actor.isAnimal() && !Code.Core.GeneCultivationConfig.EnableAnimalAwakening) continue;
                            checkedCount++;

                            // 随机觉醒
                            if (UnityEngine.Random.value <= CultivationConfig.MortalAwakenChance)
                            {
                                if (RealmJudge.AwakenMortal(actor))
                                {
                                    RegisterCultivator(actor);
                                    awakenedCount++;
                                    capAwakened++;   // v0.26.31：随觉醒推进实时判断占比，避免单年冲过上限
                                    // v0.27.53 觉醒演出由 RealmJudge.AwakenMortal 内部统一播放（收敛版），不再叠加年度炸裂演出
                                }
                                if (AwakenCapReached(capTotal, capAwakened) && !IsHighSpeed) break;   // 高倍速下不限制觉醒上限
                            }
                        }
                        catch (Exception e)
                        {
                            errorCount++;
                            if (errorCount <= 3) // 只输出前3个错误，避免刷屏
                            {
                                DSDebug.Error($"[GeneCultivation] AwakenMortals处理单位异常: {e.Message}\n{e.StackTrace}");
                            }
                        }
                    }
                    _awakenCursor = total > 0 ? (start + scanned) % total : 0;
                }
            }
            catch (Exception e)
            {
                DSDebug.Error($"[GeneCultivation] AwakenMortals遍历异常: {e.Message}\n{e.StackTrace}");
            }

            // 详细调试日志（仅在调试模式下输出）
            DSDebug.Verbose($"凡人觉醒结算: 总单位={totalUnits}, 抽样检查={checkedCount}, 觉醒成功={awakenedCount}, 错误={errorCount}, 预算用尽={budgetHit}, 概率={CultivationConfig.MortalAwakenChance}");
        }

        // v0.27.53 已删除 TryPlayAwakenBurst（Px=1f 巨型金环/冲击波覆盖整屏，用户多次否决"觉醒大场面"）；
        // 觉醒演出统一走 RealmJudge.AwakenMortal 内部的 PlayBreakthroughAscension(tier=1) 收敛特效（基因双螺旋）。

        /// <summary>v0.26.31：统计"可修炼人口"与其中已超能者（觉醒占比软上限的分子/分母）</summary>
        private static void CountCultivablePopulation(out int total, out int awakened)
        {
            total = 0;
            awakened = 0;
            try
            {
                if (!WorldSafe.TryGetAliveUnits(out var aliveUnits)) return;
                foreach (var actor in aliveUnits)
                {
                    if (actor == null || !actor.isAlive()) continue;
                    if (!IsCultivableUnit(actor)) continue;
                    total++;
                    if (CultivationData.IsAscended(actor)) awakened++;
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[GeneCultivation] 觉醒人口统计失败: " + e.Message);
            }
        }

        /// <summary>与 RealmJudge.CanAwaken 同口径（不看境界）：智人；或开启动物觉醒时的动物</summary>
        private static bool IsCultivableUnit(Actor actor)
        {
            if (actor.isSapient()) return true;
            if (actor.isAnimal()) return Code.Core.GeneCultivationConfig.EnableAnimalAwakening;
            return false;
        }

        /// <summary>v0.26.31：是否已达觉醒人口占比上限（MaxAwakenedRatio ≤ 0 视为不限制）</summary>
        private static bool AwakenCapReached(int total, int awakened)
        {
            float cap = Code.Core.GeneCultivationConfig.MaxAwakenedRatio;
            if (cap <= 0f || total <= 0) return false;
            return (float)awakened / total >= cap;
        }
        /// <summary>单个凡人觉醒检查（年龄增长时调用，补漏全局抽样）</summary>
        // v0.47.6：占比门禁改用缓存计数。原来这里每次都 CountCultivablePopulation()（全图遍历），
        // 一旦补漏路径进入单位结算，就是 O(N²)。现在按 5 秒 TTL 复用觉醒结算算好的数字。
        private static int _capTotalCache;
        private static int _capAwakenedCache;
        private static float _capCacheAt = -999f;

        private static void CacheCapCounts(int total, int awakened)
        {
            _capTotalCache = total;
            _capAwakenedCache = awakened;
            _capCacheAt = Time.unscaledTime;
        }

        private static void EnsureCapCounts()
        {
            if (Time.unscaledTime - _capCacheAt < 5f) return;
            int t, a;
            CountCultivablePopulation(out t, out a);
            CacheCapCounts(t, a);
        }

        private static void TryAwakenSingleMortal(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;
            if (CultivationData.IsAscended(actor)) return;
            // v0.18.96 圣所派遣单位：即使境界意外丢失也不当凡人重新觉醒
            if (Code.Realm.TrueGodManager.IsSanctuaryBorn(actor)) return;

            // v0.26.31：与全局抽样同一口径的占比门禁（补漏路径也不能突破上限）
            EnsureCapCounts();
            if (AwakenCapReached(_capTotalCache, _capAwakenedCache)) return;

            // 检查是否是智慧生物（有种族脑属性或高级脑功能区·文明化特质）
            bool isIntelligent = IsHumanoidCivilized(actor);

            // 年龄越大觉醒概率越高
            int age = Mathf.FloorToInt((float)actor.getAge());

            // 智慧生物：18岁以上才可能觉醒
            // 非智慧生物（动物）：1岁以上就可能觉醒（动物寿命短）
            int minAge = isIntelligent ? 18 : 1;
            if (age < minAge) return;

            // 动物觉醒概率更低（没有智慧，难以觉醒超能）
            float awakenChance = CultivationConfig.MortalAwakenChance * Mathf.Clamp(age / 30f, 0.5f, 2f);
            if (!isIntelligent) awakenChance *= 0.3f; // 动物觉醒概率为智慧生物的30%

            if (UnityEngine.Random.value <= awakenChance)
            {
                if (RealmJudge.AwakenMortal(actor))
                {
                    RegisterCultivator(actor);
                    // v0.27.53 觉醒演出由 RealmJudge.AwakenMortal 内部统一播放（收敛版），不再叠加年度炸裂演出
                }
            }
        }

        /// <summary>
        /// 自动创立组织（年度Tick调用）
        /// 高阶无组织超能者有概率自动创立组织，不需要玩家手动操作
        /// </summary>
        private static void AutoFoundSects()
        {
            // v0.26.28：异能组织系统关闭时不做任何自动创立/招募
            try
            {
                int foundedCount = 0;
                // 组织数量上限：全局最多10个，满了不再自动创立（防组织爆炸）
                if (Sect.SectManager.GetAllSects().Count >= 10) return;
                var snapshot = new List<long>(_activeCultivatorIds);

                foreach (long id in snapshot)
                {
                    Actor actor = FindActorById(id);
                    if (actor == null || !actor.isAlive()) continue;
                    if (!CultivationData.IsAscended(actor)) continue;

                    int tier = CultivationData.GetRealmTier(actor);
                    string sectId = CultivationData.GetSectId(actor);

                    // 只有3阶以上、无组织的超能者才可能自动创立组织
                    if (tier < 3 || !string.IsNullOrEmpty(sectId)) continue;

                    // 创立概率：境界越高概率越大
                    // 3阶: 2%, 4阶: 3%, 5阶: 5%, 6阶: 8%, 7阶: 12%, 8阶+: 15%
                    float foundChance = tier switch
                    {
                        3 => 0.02f,
                        4 => 0.03f,
                        5 => 0.05f,
                        6 => 0.08f,
                        7 => 0.12f,
                        _ => 0.15f
                    };

                    if (UnityEngine.Random.value <= foundChance)
                    {
                        // 自动生成组织名称
                        string sectName = Sect.SectManager.GenerateRandomSectName();

                        // 创立组织
                        var sect = Sect.SectManager.FoundSect(actor, sectName);
                        if (sect != null)
                        {
                            foundedCount++;
                            DSDebug.Verbose($"[GeneCultivation] {actor.getName()}({tier}阶) 自动创立组织 [{sectName}]");

                            // 记录到事件管理器（个人史诗风格）
                            DSEventManager.RecordEvent(
                                DSEventType.Faction,
                                string.Format(UILocalization.Get("sect_founded_notify"), TitleSuffixManager.ExtractBaseName(actor.getName()), tier, sectName),
                                "",
                                Code.Realm.TitleSuffixManager.GetBaseName(actor),
                                actor.getID(), 0, actor);
                        }
                    }
                }

                if (foundedCount > 0)
                {
                    DSDebug.Verbose($"自动创立组织: {foundedCount}个");
                }
            }
            catch (Exception e)
            {
                DSDebug.Error("自动创立组织异常: " + e.Message);
            }
        }

        // ============================================================
        //  工具方法
        // ============================================================

        private static void CleanupInactiveCultivators()
        {
            // v0.47.0：倒序 + O(1) 摘除，同时把 set 里的失联 id 一起清掉
            // （旧实现只清 List 不清 Set，id 一旦被动过，之后 RegisterCultivator 会因为 set 里还有而拒绝重新登记）
            for (int i = _activeCultivatorIds.Count - 1; i >= 0; i--)
            {
                long id = _activeCultivatorIds[i];
                Actor actor = FindActorById(id);
                if (actor == null || !actor.isAlive())
                {
                    _activeCultivatorSet.Remove(id);
                    int last = _activeCultivatorIds.Count - 1;
                    if (i != last)
                    {
                        long moved = _activeCultivatorIds[last];
                        _activeCultivatorIds[i] = moved;
                        _activeIndex[moved] = i;
                    }
                    _activeCultivatorIds.RemoveAt(last);
                    _activeIndex.Remove(id);
                }
            }
        }

        /// <summary>判断是否为智慧生物（凡人觉醒前置）</summary>
        /// <remarks>
        /// 判定标准（严格接轨原版游戏）：
        /// 1. 种族 brain 属性为 true（原版智慧种族：人类/精灵/矮人/兽人等）
        /// 2. 拥有 civilized（文明化）特质（非智慧种族通过超能/进化开智后）
        /// 注意：动物天生不是智慧生物，必须通过超能觉醒达到3阶后获得 civilized 特质才能修炼
        /// </remarks>
        // v0.47.7：brain 字段按 asset 类型缓存。IsHumanoidCivilized 在「每单位每年」的结算里被调用
        // （EnergyTurbulenceCalculator.SettleAnnualQi 也会问一次），原来每次 GetField 两次反射。
        private static readonly Dictionary<Type, System.Reflection.FieldInfo> _brainFieldCache =
            new Dictionary<Type, System.Reflection.FieldInfo>();

        private static bool HasBrainFlag(object asset)
        {
            if (asset == null) return false;
            Type t = asset.GetType();
            System.Reflection.FieldInfo f;
            if (!_brainFieldCache.TryGetValue(t, out f))
            {
                f = t.GetField("brain",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                _brainFieldCache[t] = f;
            }
            if (f == null) return false;
            object v = f.GetValue(asset);
            return v is bool b && b;
        }

        public static bool IsHumanoidCivilized(Actor actor)
        {
            if (actor == null) return false;

            // 判断标准1：种族脑属性（原版智慧种族天生具有脑属性）
            try
            {
                // 有王国时通过 kingdom.asset.brain 判断
                if (actor.kingdom != null && actor.kingdom.asset != null)
                {
                    if (HasBrainFlag(actor.kingdom.asset)) return true;
                }
                // 无王国时通过种族 asset 判断
                if (actor.asset != null)
                {
                    if (HasBrainFlag(actor.asset)) return true;
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] IsHumanoidCivilized 异常: " + dsEx.Message); }

            // 判断标准2：civilized（文明化）特质非智慧种族通过超能或进化开智后获得
            if (actor.hasTrait("civilized"))
                return true;

            return false;
        }

        /// <summary>
        /// 获取全局修行统计快照（用于超能图鉴面板）。
        /// 面板读取快照，不实时全图遍历。
        /// </summary>
        public static CultivationStats GetStatsSnapshot()
        {
            var stats = new CultivationStats();
            var snapshot = new List<long>(_activeCultivatorIds);

            foreach (long id in snapshot)
            {
                Actor actor = FindActorById(id);
                if (actor == null) continue;

                stats.TotalCultivators++;
                int tier = CultivationData.GetRealmTier(actor);
                if (tier >= 1 && tier <= 4) stats.MortalRealm++;
                else if (tier >= 5 && tier <= 9) stats.CultivatorRealm++;
                else if (tier == 10 || tier == 11) stats.SanctuaryCount++;
                else if (tier == 12) stats.Demigod++;
                else if (tier == 13) stats.TrueGod++;

                stats.TotalTurbulence += CultivationData.GetTurbulence(actor);
            }

            if (stats.TotalCultivators > 0)
                stats.AverageTurbulence = stats.TotalTurbulence / stats.TotalCultivators;

            return stats;
        }
    }

    /// <summary>修行统计快照</summary>
    public class CultivationStats
    {
        public int TotalCultivators;
        public int MortalRealm;
        public int CultivatorRealm;
        public int SanctuaryCount;
        public int Demigod;
        public int TrueGod;
        public float TotalTurbulence;
        public float AverageTurbulence;
    }

    /// <summary>
    /// Harmony Patch: Actor.updateAge Postfix
    /// 每个单位年龄增长时触发年度Tick（替代原来的getCurWorldTime/365帧检测）。
    /// getAge()每年+1，比世界时间换算更可靠。
    /// </summary>
    [HarmonyPatch(typeof(Actor), "updateAge")]
    public static class ActorUpdateAgePatch
    {
        private static int _patchCallCount = 0;
        private static int _patchExceptionCount = 0; // 异常限频，防止日志爆炸
        static void Postfix(object __instance)
        {
            try
            {
                // v0.47.4：只计次数——用于判断"每单位每年"的钩子在高倍速下到底被调了多少次
                PerfMeter.Count(PerfMeter.Section.AgeHook);
                _patchCallCount++;
                // 前10次调用输出日志，确认Patch生效
                if (_patchCallCount <= 10)
                {
                    DSDebug.Verbose($"[GeneCultivation] updateAge Patch触发 #{_patchCallCount}");
                }

                Actor actor = __instance as Actor;
                if (actor != null)
                {
                    // v0.47.6：热路径只入队（O(1)，无 getAge / custom_data 读取）；
                    // 判定与全局结算触发由 AnnualTickDriver 的 DrainAgeQueue 按预算消费。
                    AnnualTickManager.QueueAgeTick(actor);
                }
            }
            catch (System.Exception e)
            {
                // 静默失败，不影响游戏原生逻辑
                if (_patchExceptionCount < 20)
                {
                    _patchExceptionCount++;
                DSDebug.Warning("[GeneCultivation] updateAge Patch异常: " + e.Message);
                }
            }
        }
    }
}



















