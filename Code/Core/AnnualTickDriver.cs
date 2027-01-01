
using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Data;
using Code.UI;
using Code.Combat;
using Code.Realm;

namespace Code.Core
{
    public class AnnualTickDriver : MonoBehaviour
    {
        private const float SECONDS_PER_YEAR = 60f;

        private double _accumulatedTime = 0f;
		private double _lastWorldTime = 0f;
        private double _lastSettleTime = 0f;
        private bool _initialized = false;

        private int _debugFrameCounter = 0;
        private const int DEBUG_INTERVAL = 600;

        private static double _regenAccumulator = 0f;
        private const double REGEN_INTERVAL = 1.0;

        private static double _lastSettleReal = 0f;
        private static double _lastRegenReal = 0f;
        private const double SETTLE_REAL_INTERVAL = 0.25;
        private const double REGEN_REAL_INTERVAL = 0.5;
        private static float _lastSettleCost;
        private static float _lastRegenCost;
        private static float _nextSettleAllowed;
        private static float _nextRegenAllowed;

        public static bool _challengeDuelActive = false;
        private int _runningDuels;

        internal static readonly Dictionary<long, float> _lastKnownHealth = new Dictionary<long, float>();
        internal static readonly Dictionary<long, float> _lastDamagedTime = new Dictionary<long, float>();
        private static float _lastCombatStatePrune;
        private static readonly List<long> _expiredCombatStates = new List<long>();
        private readonly List<long> _regenIds = new List<long>();
        private int _regenCursor;
        private float _regenEraBonus;

        public static bool IsInCombatSuppression(long actorId)
        {
            if (_challengeDuelActive) return true;
            float t;
            if (_lastDamagedTime.TryGetValue(actorId, out t))
                return Time.time - t < 10f;
            return false;
        }

        private static void PruneCombatStates()
        {
            if (_lastDamagedTime.Count <= 0) return;
            float now = Time.time;
            if (now - _lastCombatStatePrune < 60f) return;
            _lastCombatStatePrune = now;
            var dead = _expiredCombatStates;
            dead.Clear();
            foreach (var kv in _lastDamagedTime)
            {
                if (now - kv.Value > 120f) dead.Add(kv.Key);
            }
            for (int i = 0; i < dead.Count; i++)
            {
                _lastDamagedTime.Remove(dead[i]);
                _lastKnownHealth.Remove(dead[i]);
            }
        }

        private static readonly float[] _regenRatePerSecond =
        {
            0f,
            0.0003f,
            0.0004f,
            0.0005f,
            0.0006f,
            0.0007f,
            0.0008f,
            0.001f,
            0.0012f,
            0.0015f,
            0.002f,
            0.003f,
            0.012f,
            0.025f
        };

        public static double AccumulatedTime { get; private set; }
        public static double LastSettleTime { get; private set; }
        public static bool TickInitialized { get; private set; }
        public static int UpdateCallCount { get; private set; }

        void Start()
        {
            DontDestroyOnLoad(gameObject);
        }

        private static float _nextLevelA = 0f;
        private static float _nextLevelB = 0f;
        private static float _nextLevelC = 0f;
        private static int _frameCounter = 0;

        void Update()
        {
            UpdateCallCount++;
            AccumulatedTime = _accumulatedTime;
            LastSettleTime = _lastSettleTime;
            TickInitialized = _initialized;

            _frameCounter++;
            bool highSpeed = AnnualTickManager.IsHighSpeed;

            Code.Core.Safe.Run("AnnualTickDriver", () => { PerfGovernor.Tick(); });
            Code.Core.Safe.Run("AnnualTickDriver", () => { PerfMeter.Tick(); });

            try
            {
                if (GeneCultivationConfig.EnablePerfProbe)
                    PerfProbe.Tick();
            }
            catch (System.Exception __dsEx) { Code.Core.Safe.Report("AnnualTickDriver", __dsEx); }

            if (World.world == null || SmoothLoader.isLoading()) return;

            try { TechniqueBarHost.Ensure(); }
            catch (System.Exception __dsEx) { Code.Core.Safe.Report("AnnualTickDriver", __dsEx); }

            try { Code.UI.UltimateBarHost.Ensure(); }
            catch (System.Exception __dsEx) { Code.Core.Safe.Report("AnnualTickDriver", __dsEx); }

            double worldTime = (double)World.world.getCurWorldTime();
            long sceneStart = PerfMeter.Begin();
            try { Code.Dimension.DimensionRealmManager.AdvanceLiveWorlds(worldTime); }
            finally { PerfMeter.End(PerfMeter.Section.DimensionFrame, sceneStart); }
            if (!_initialized)
            {
                _lastWorldTime = worldTime;
                _accumulatedTime = worldTime % SECONDS_PER_YEAR;
                _lastSettleTime = 0.0;
                _initialized = true;
                DSDebug.Verbose($"AnnualTickDriver年度Tick初始化: 游戏时间={_accumulatedTime:F1}天");
                return;
            }
            double timeDiff = (double)worldTime - (double)_lastWorldTime;
            _lastWorldTime = worldTime;
            if (timeDiff < 0.0)
            {
                return;
            }
            _accumulatedTime += timeDiff;

            DrainAnnualWork();

            // 同一帧排空年度队列即可响应切图，避免下帧新的年龄事件再次阻塞。
            if (!AnnualTickManager.HasPendingAnnualSteps && AnnualTickManager.PendingUnitCount == 0 &&
                AnnualTickManager.PendingBreakthroughCount == 0 && AnnualTickManager.AgeQueueCount == 0 &&
                !_challengeDuelActive && _runningDuels == 0)
            {
                Code.Dimension.DimensionRealmManager.OnRealtimeWorldTick(worldTime);
                if (SmoothLoader.isLoading()) return;
            }

            if (Time.realtimeSinceStartup >= _nextLevelA)
            {
                _nextLevelA = Time.realtimeSinceStartup + (highSpeed ? 0.033f : 0.016f);

                PruneCombatStates();

                Code.Core.Safe.Run("AnnualTickDriver", () => { StaticDictionaryCleaner.Update(); });

                Code.Core.Safe.Run("AnnualTickDriver", () => { Code.Combat.OffhandWeaponSystem.UpdateCleanup(Time.deltaTime); });
            }

            if (Time.realtimeSinceStartup >= _nextLevelB)
            {
                _nextLevelB = Time.realtimeSinceStartup + (highSpeed ? 2.0f : 0.5f);

                if (!_challengeDuelActive)
                {
                    _regenAccumulator += timeDiff;
                    if (_regenIds.Count == 0 && _regenAccumulator >= REGEN_INTERVAL && Time.realtimeSinceStartup - _lastRegenReal >= REGEN_REAL_INTERVAL
                        && Time.realtimeSinceStartup >= _nextRegenAllowed)
                    {
                        _regenAccumulator -= REGEN_INTERVAL;
                        _lastRegenReal = Time.realtimeSinceStartup;
                        _regenCursor = 0;
                        _lastRegenCost = 0;
                        _regenEraBonus = GeneEnergyCalculator.GetEraLifeRegenBonus();
                        _regenIds.AddRange(AnnualTickManager.GetActiveCultivatorIds());
                    }
                }

            }

            if (Time.realtimeSinceStartup >= _nextLevelC)
            {
                _nextLevelC = Time.realtimeSinceStartup + (highSpeed ? 4.0f : 1.0f);

                Code.Core.Safe.Run("AnnualTickDriver", () => { Code.Disaster.DisasterManager.TickRiftPulse(); });

                Code.Core.Safe.Run("AnnualTickDriver", () => { Code.Realm.TrueGodManager.FlushPendingGlobalData(); });
            }

            _debugFrameCounter++;
            if (_debugFrameCounter % DEBUG_INTERVAL == 0)
            {
                DSDebug.Verbose($"AnnualTickDriver心跳: 帧{_debugFrameCounter}, 累计时间={_accumulatedTime:F1}天 ({_accumulatedTime / SECONDS_PER_YEAR:F1}年), 上次结算={_lastSettleTime:F1}天");
            }

            if (Time.realtimeSinceStartup - _lastSettleReal >= SETTLE_REAL_INTERVAL
                && Time.realtimeSinceStartup >= _nextSettleAllowed)
            {
                _lastSettleReal = Time.realtimeSinceStartup;
                float _lastSettleStart = Time.realtimeSinceStartup;
                int yearsToSettle = Mathf.FloorToInt((float)((_accumulatedTime - _lastSettleTime) / SECONDS_PER_YEAR));
                int activeCount = AnnualTickManager.GetActiveCultivatorIds().Count;
                int maxYearsPerSettle = activeCount > 600 ? 1 : (activeCount > 200 ? 2 : 5);
                if (_lastSettleCost > 0.012f) maxYearsPerSettle = 1;
                double backlogYears = (_accumulatedTime - _lastSettleTime) / SECONDS_PER_YEAR;
                if (backlogYears > 20.0)
                {
                    _lastSettleTime = _accumulatedTime - SECONDS_PER_YEAR;
                    DSDebug.Verbose($"[年度结算] 积压 {backlogYears:F0} 年过多，已丢弃补算（防止高倍速卡死）");
                }
                yearsToSettle = Mathf.Clamp(yearsToSettle, 0, maxYearsPerSettle);

                if (yearsToSettle > 0)
                {
                    _lastSettleTime += yearsToSettle * SECONDS_PER_YEAR;
                    for (int i = 0; i < yearsToSettle; i++)
                    {
                        AnnualTickManager.TriggerGlobalAnnualSettlement();
                    }
                    DSDebug.Verbose($"AnnualTickDriver全局年度Tick触发: {yearsToSettle}年, 累计时间={_accumulatedTime:F1}天");
                }
                _lastSettleCost = Mathf.Max(0.001f, (float)(Time.realtimeSinceStartup - _lastSettleStart));
                _nextSettleAllowed = (float)Time.realtimeSinceStartup + Mathf.Clamp(_lastSettleCost * 4f, 0.25f, 3f);
            }
        }


        private AnnualFrameBudget _workBudget;

        private void DrainAnnualWork()
        {
            if (AnnualTickManager.PendingUnitCount == 0 && AnnualTickManager.AgeQueueCount == 0 &&
                !AnnualTickManager.HasPendingAnnualSteps && AnnualTickManager.PendingBreakthroughCount == 0 &&
                _regenIds.Count == 0) return;

            var timer = WorkTimer.Start();
            float target = PerfGovernor.ProcessBudgetMs;
            _workBudget.Begin(target + 1f);
            while (_workBudget.Next(timer.ElapsedMs, out int queue, out float remaining))
            {
                switch (queue)
                {
                    case 0:
                        if (AnnualTickManager.PendingUnitCount != 0)
                            AnnualTickManager.FlushUnitSettlement(Mathf.Min(remaining, target));
                        break;
                    case 1:
                        int age = AnnualTickManager.AgeQueueCount;
                        if (age == 0) break;
                        long started = PerfMeter.Begin();
                        try { AnnualTickManager.DrainAgeQueue(Mathf.Min(remaining, age > 2000 ? 0.8f : 0.25f)); }
                        finally { PerfMeter.End(PerfMeter.Section.AgeDrain, started); }
                        break;
                    case 2:
                        if (AnnualTickManager.HasPendingAnnualSteps)
                            AnnualTickManager.DrainAnnualSteps(remaining);
                        break;
                    case 3:
                        if (AnnualTickManager.PendingBreakthroughCount != 0)
                            AnnualTickManager.DrainBreakthroughQueue(remaining, 2);
                        break;
                    case 4:
                        if (_regenIds.Count == 0 || _challengeDuelActive) break;
                        long regenStart = PerfMeter.Begin();
                        try { ApplyContinuousRegeneration(Mathf.Min(remaining, 1f)); }
                        finally { PerfMeter.End(PerfMeter.Section.Regen, regenStart); }
                        break;
                }
            }
        }

        // 一轮使用同一份单位编号快照，受伤抑制和当前生命值仍在处理时读取。
        private void ApplyContinuousRegeneration(float budgetMs)
        {
            var timer = WorkTimer.Start();
            int start = _regenCursor;
            float now = Time.time;
            while (_regenCursor < _regenIds.Count)
            {
                if (_regenCursor > start && timer.ElapsedMs >= budgetMs) break;
                long id = _regenIds[_regenCursor++];
                try
                {
                    Actor actor = World.world.units.get(id);
                    if (actor == null || !actor.isAlive()) continue;

                    int tier = CultivationData.GetRealmTier(actor);
                    if (tier <= 0 || tier >= _regenRatePerSecond.Length) continue;

                    float regenRate = _regenRatePerSecond[tier];
                    if (regenRate <= 0f) continue;

                    float currentHp = actor.getHealth();
                    float maxHp = actor.getMaxHealth();
                    if (maxHp <= 0f || currentHp >= maxHp) continue;

                    if (!_lastKnownHealth.TryGetValue(id, out float lastHp))
                    {
                        _lastKnownHealth[id] = currentHp;
                        _lastDamagedTime[id] = now;
                    }
                    else
                    {
                        if (currentHp < lastHp - 1f)
                        {
                            _lastDamagedTime[id] = now;
                        }
                        _lastKnownHealth[id] = currentHp;

                        if (now - _lastDamagedTime[id] < 10f)
                        {
                            continue;
                        }
                    }

                    float geLifeRegenBonus = GeneEnergyCalculator.GetLifeRegenBonus(actor);
                    float totalRegenRate = regenRate * (1f + geLifeRegenBonus + _regenEraBonus);
                    float healAmount = Mathf.Max(1f, maxHp * totalRegenRate);
                    float newHp = Mathf.Min(currentHp + healAmount, maxHp);

                    var actorData = ActorDataAccessor.GetData(actor);
                    if (actorData != null)
                    {
                        actorData.health = (int)newHp;
                    }

                }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("AnnualTickDriver", __safeEx); }
            }
            _lastRegenCost += (float)(timer.ElapsedMs / 1000d);
            if (_regenCursor < _regenIds.Count) return;
            _regenIds.Clear();
            _nextRegenAllowed = (float)_lastRegenReal + Mathf.Clamp((float)REGEN_REAL_INTERVAL +
                Mathf.Max(0.001f, _lastRegenCost) * 20f, (float)REGEN_REAL_INTERVAL, 4f);

        }

        public void ResetTracker()
        {
            _initialized = false;
            _accumulatedTime = 0f;
            _lastSettleTime = 0f;
            _lastKnownHealth.Clear();
            _lastDamagedTime.Clear();
            _expiredCombatStates.Clear();
            _lastCombatStatePrune = 0;
            _regenIds.Clear();
            _lastSettleReal = _lastRegenReal = 0;
            _nextSettleAllowed = _nextRegenAllowed = 0;
            _lastSettleCost = _lastRegenCost = 0;
            _nextLevelA = _nextLevelB = _nextLevelC = 0;
            _regenCursor = 0;
            _workBudget = default;
            _regenAccumulator = 0;
        }

        public System.Collections.IEnumerator ChallengeDuelRealCoroutine(Actor challenger, Actor defender, int tier)
        {
            // 挑战跨帧持有两名单位，原版手动换档后不能再对旧引用结算。
            MapStats world = World.world.map_stats;
            var duel = RunDuel(challenger, defender, tier);
            _runningDuels++;
            try
            {
                while (World.world != null && ReferenceEquals(world, World.world.map_stats) && duel.MoveNext())
                    yield return duel.Current;
            }
            finally { _runningDuels--; }
        }

        private System.Collections.IEnumerator RunDuel(Actor challenger, Actor defender, int tier)
        {
            if (challenger == null || defender == null) yield break;

            string tierName = Code.UI.UILocalization.GetTierName(tier);
            string challengerName = challenger.getName();
            string defenderName = defender.getName();

            Vector2 challengerOrigPos = challenger.current_position;
            Vector2 defenderOrigPos = defender.current_position;

            PlayTeleportEffect(challenger);
            PlayTeleportEffect(defender);

            try
            {
                Vector2 duelPos = new Vector2(defender.current_position.x + 1, defender.current_position.y);
                TeleportActor(challenger, duelPos);
            }
            catch (Exception e)
            { Code.Core.Safe.Report("AnnualTickDriver", e); }

            yield return new WaitForSeconds(0.1f);

            PlayTeleportEffect(challenger);

            try
            {
                SetAttackTarget(challenger, defender);
                SetAttackTarget(defender, challenger);
            }
            catch (Exception e)
            { Code.Core.Safe.Report("AnnualTickDriver", e); }

            float duelDeadline = Time.realtimeSinceStartup + 120f;
            bool duelTimedOut = false;
            while (true)
            {
                yield return new WaitForSeconds(0.5f);

                if (challenger == null || defender == null) break;
                if (!challenger.isAlive() || !defender.isAlive()) break;

                if (Time.realtimeSinceStartup > duelDeadline)
                {
                    duelTimedOut = true;
                    Code.Core.DSDebug.Verbose($"[GeneCultivation] 席位挑战 {challengerName} vs {defenderName} 僵持超时，判平");
                    try
                    {
                        if (challenger != null) challenger.clearAttackTarget();
                        if (defender != null) defender.clearAttackTarget();
                    }
                    catch (System.Exception __dsEx) { Code.Core.Safe.Report("AnnualTickDriver", __dsEx); }
                    break;
                }

                try
                {
                    if (challenger != null && defender != null)
                    {
                        bool isFleeing = false;
                        try
                        {
                            isFleeing = challenger.isTask("flee");
                        }
                        catch (System.Exception __dsEx) { Code.Core.Safe.Report("AnnualTickDriver", __dsEx); }

                        if (isFleeing)
                        {
                            int chTier = Code.Data.CultivationData.GetRealmTier(challenger);
                            int dfTier = Code.Data.CultivationData.GetRealmTier(defender);
                            if (chTier == dfTier)
                            {
                                Code.Core.DSDebug.Verbose($"[GeneCultivation] 同阶挑战 {challengerName} 逃跑了！终身不能再突破");
                                Code.Data.CultivationData.SetLifetimeBan(challenger);
                            }
                            else
                            {
                                Code.Core.DSDebug.Verbose($"[GeneCultivation] 跨阶挑战 {challengerName} 逃跑了，不禁止突破");
                            }
                            defender.clearAttackTarget();
                            break;
                        }
                    }
                }
                catch (System.Exception __dsEx) { Code.Core.Safe.Report("AnnualTickDriver", __dsEx); }
            }

            bool challengerWins = challenger != null && challenger.isAlive() && (defender == null || !defender.isAlive());

            bool isSameTierChallenge = false;
            try
            {
                int chTier = Code.Data.CultivationData.GetRealmTier(challenger);
                int dfTier = Code.Data.CultivationData.GetRealmTier(defender);
                isSameTierChallenge = (chTier == dfTier);
            }
            catch (System.Exception __dsEx) { Code.Core.Safe.Report("AnnualTickDriver", __dsEx); }

            bool defenderFled = false;
            try
            {
                if (defender != null && defender.isAlive())
                {
                    defenderFled = defender.isTask("flee");
                }
            }
            catch (System.Exception __dsEx) { Code.Core.Safe.Report("AnnualTickDriver", __dsEx); }

            bool challengerFled = false;
            try
            {
                if (challenger != null && challenger.isAlive())
                {
                    challengerFled = challenger.isTask("flee");
                }
            }
            catch (System.Exception __dsEx) { Code.Core.Safe.Report("AnnualTickDriver", __dsEx); }

            try
            {
                if (challengerWins)
                {
                    Code.Core.DSDebug.Verbose($"[GeneCultivation] {tierName}名额已满，{challengerName} 挑战上位成功，{defenderName} 陨落腾出位置");

                    try
                    {
                        Code.Realm.RealmJudge.DoBreakthrough(challenger);
                    }
                    catch (Exception e)
                    { Code.Core.Safe.Report("AnnualTickDriver", e); }

                    Code.Core.DSEventManager.RecordEvent(
                        Code.Core.DSEventType.Warning,
                        string.Format(Code.UI.UILocalization.Get("tier_cap_kill_title"), tierName, challengerName, defenderName),
                        string.Format(Code.UI.UILocalization.Get("tier_cap_kill_desc"), tierName, Code.Realm.RealmJudge.GetTierCap(tier), challengerName, defenderName),
                        defenderName, defender.getID(), tier, defender, true);
                }
                else if (defenderFled && isSameTierChallenge)
                {
                    Code.Core.DSDebug.Verbose($"[GeneCultivation] 同阶被挑战者 {defenderName} 逃跑了，回退一阶");
                    Code.Realm.RealmJudge.DemoteActor(defender, tier - 1);

                    try
                    {
                        Code.Realm.RealmJudge.DoBreakthrough(challenger);
                    }
                    catch (Exception e)
                    { Code.Core.Safe.Report("AnnualTickDriver", e); }
                }
                else if (defenderFled)
                {
                    Code.Core.DSDebug.Verbose($"[GeneCultivation] 跨阶被挑战者 {defenderName} 逃跑了，不回退");
                    try
                    {
                        Code.Realm.RealmJudge.DoBreakthrough(challenger);
                    }
                    catch (Exception e)
                    { Code.Core.Safe.Report("AnnualTickDriver", e); }
                }
                else if (challengerFled)
                {
                    Code.Core.DSDebug.Verbose($"[GeneCultivation] 挑战者 {challengerName} 逃跑，挑战失败");
                    if (isSameTierChallenge)
                    {
                        Code.Data.CultivationData.SetLifetimeBan(challenger);
                        Code.Core.DSDebug.Verbose($"[GeneCultivation] 同阶挑战逃跑，{challengerName} 终身不能再突破");
                    }
                }
                else if (duelTimedOut)
                {
                    Code.Core.DSDebug.Verbose($"[GeneCultivation] 席位挑战 {challengerName} 与 {defenderName} 僵持超时，本轮挑战作废");
                }
                else if (challenger != null && challenger.isAlive())
                {
                    if (isSameTierChallenge)
                    {
                        Code.Core.DSDebug.Verbose($"[GeneCultivation] 同阶挑战 {challengerName} 失败但没死，回退一阶");
                        Code.Realm.RealmJudge.DemoteActor(challenger, tier - 1);
                    }
                    else
                    {
                        Code.Core.DSDebug.Verbose($"[GeneCultivation] 跨阶挑战 {challengerName} 失败但没死，不回退不禁止突破");
                    }
                }
                else
                {
                    Code.Core.DSDebug.Verbose($"[GeneCultivation] {tierName}名额已满，{challengerName} 挑战上位失败，被 {defenderName} 反杀陨落");
                    Code.Core.DSEventManager.RecordEvent(
                        Code.Core.DSEventType.Warning,
                        string.Format(Code.UI.UILocalization.Get("tier_cap_challenge_fail_title"), tierName, challengerName, defenderName),
                        string.Format(Code.UI.UILocalization.Get("tier_cap_challenge_fail_desc"), tierName, Code.Realm.RealmJudge.GetTierCap(tier), challengerName, defenderName),
                        challengerName, challenger.getID(), tier, challenger, true);
                }
            }
            catch (System.Exception __dsEx) { Code.Core.Safe.Report("AnnualTickDriver", __dsEx); }

            try
            {
                if (challenger != null && challenger.hasTrait(Code.Traits.TraitManager.STATUS_BREAKTHROUGH_MOMENTUM))
                {
                    challenger.removeTrait(Code.Traits.TraitManager.STATUS_BREAKTHROUGH_MOMENTUM);
                }
            }
            catch (System.Exception __dsExM) { Code.Core.Safe.Report("AnnualTickDriver", __dsExM); }

            try
            {
                if (challenger != null && challenger.isAlive())
                {
                    PlayTeleportEffect(challenger);
                    TeleportActor(challenger, challengerOrigPos);
                    PlayTeleportEffect(challenger);
                }
                if (defender != null && defender.isAlive())
                {
                    PlayTeleportEffect(defender);
                    TeleportActor(defender, defenderOrigPos);
                    PlayTeleportEffect(defender);
                }
            }
            catch (System.Exception __dsEx) { Code.Core.Safe.Report("AnnualTickDriver", __dsEx); }
        }
        private void TeleportActor(Actor actor, Vector2 pos)
        {
            try
            {
                if (actor == null) return;

                var teleportMethod = actor.GetType().GetMethod("teleport",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (teleportMethod != null)
                {
                    teleportMethod.Invoke(actor, new object[] { pos });
                    return;
                }

                var moveToMethod = actor.GetType().GetMethod("moveTo",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (moveToMethod != null)
                {
                    moveToMethod.Invoke(actor, new object[] { pos });
                    return;
                }

                var posProperty = actor.GetType().GetProperty("current_position",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                if (posProperty != null && posProperty.CanWrite)
                {
                    posProperty.SetValue(actor, pos);
                }
            }
            catch (System.Exception __dsEx) { Code.Core.Safe.Report("AnnualTickDriver", __dsEx); }
        }

        private void PlayTeleportEffect(Actor actor)
        {
            try
            {
                if (actor == null) return;
                var effectMethod = actor.GetType().GetMethod("teleportEffect",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (effectMethod != null)
                {
                    effectMethod.Invoke(actor, null);
                }
            }
            catch (System.Exception __dsEx) { Code.Core.Safe.Report("AnnualTickDriver", __dsEx); }
        }

        private void SetAttackTarget(Actor attacker, Actor target)
        {
            try
            {
                if (attacker == null || target == null) return;

                var attackMethod = attacker.GetType().GetMethod("setAttackTarget",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (attackMethod != null)
                {
                    attackMethod.Invoke(attacker, new object[] { target });
                    return;
                }

                var setTargetMethod = attacker.GetType().GetMethod("setTarget",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (setTargetMethod != null)
                {
                    setTargetMethod.Invoke(attacker, new object[] { target });
                    return;
                }

                DSDebug.Warning("[GeneCultivation] 找不到setAttackTarget/setTarget方法");
            }
            catch (Exception e)
            { Code.Core.Safe.Report("AnnualTickDriver", e); }
        }
    }
}


