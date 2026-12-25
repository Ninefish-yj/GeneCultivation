using System;
using System.IO;
using System.Collections.Generic;
using Code.UI;
using Code.Core;
using Code.Data;
using UnityEngine;

namespace Code.Dimension
{
    public class DimensionInhabitant
    {
        public long ActorId;
        public string ActorName;
        public int RealmTier;
        public float X;
        public float Y;
        public float Energy;
        public bool IsOwner;
    }

    /// <summary>
    /// 维度空间核心状态与年度结算（部分类）：
    /// 这里是唯一的"空间能量"钱包（全局 _realmEnergy）与唯一居民名录。
    /// 收益换风险口径见 <see cref="DimensionRealmRules"/>：倍率接入年度修炼结算（SettleAnnualQi/SettleAnnualMastery），
    /// 维持费付不起即能量不稳（倍率腰斩 + 年度反噬），升级/充能/造能量生命都从全局空间能量走账。
    /// </summary>
    public static partial class DimensionRealmManager
    {
        private static readonly List<DimensionInhabitant> _inhabitants = new List<DimensionInhabitant>();
        private static bool _initialized = false;

        private static int _realmLevel = 1;
        private static float _realmEnergy = 0f;
        private static int _realmSize = DimensionRealmRules.BaseSize;
        private static long _ownerId = -1;
        private static string _ownerName = "";
        private static bool _energyStable = true;
        private static readonly HashSet<long> _bannedIds = new HashSet<long>();
        private static readonly HashSet<long> _memberIds = new HashSet<long>();
        private static float _cultivationBonus = 1.0f;

        // 年度状态与事件调度（持久化到 meta.json；旧档缺字段走默认值）
        private static int _unstableYears = 0;
        private static int _lastEventYear = 0;
        private static int _lastTideYear = 0;
        private static DimensionPendingEvent _pendingEvent = DimensionPendingEvent.None;
        private static int _pendingEventYear = 0;
        private static float _pendingEventX = 0f;
        private static float _pendingEventY = 0f;

        [Serializable]
        private class RealmMeta
        {
            public int Level;
            public float Energy;
            public int Size;
            public long OwnerId;
            public string OwnerName;
            public List<long> Banned;
            public List<long> Members;
            public float Bonus;
            // v2 新增字段：旧档缺失时为 0/空，Load 时归一化为默认值。
            public int UnstableYears;
            public int LastEventYear;
            public int LastTideYear;
            public int PendingEventType;
            public int PendingEventYear;
            public float PendingEventX;
            public float PendingEventY;
        }

        public static void LoadMetaFromDisk()
        {
            try
            {
                string path = DimensionWorldManager.MetaFilePath;
                if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
                string json = File.ReadAllText(path);
                var meta = Newtonsoft.Json.JsonConvert.DeserializeObject<RealmMeta>(json);
                if (meta == null) return;
                _realmLevel = Mathf.Max(1, meta.Level);
                _realmEnergy = Mathf.Max(0f, meta.Energy);
                _realmSize = Mathf.Max(meta.Size > 0 ? meta.Size : 0, DimensionRealmRules.SizeForLevel(_realmLevel));
                _ownerId = meta.OwnerId;
                _ownerName = meta.OwnerName ?? "";
                _cultivationBonus = DimensionRealmRules.ClampBonus(meta.Bonus <= 0f ? 1f : meta.Bonus);
                _bannedIds.Clear();
                if (meta.Banned != null) foreach (long id in meta.Banned) _bannedIds.Add(id);
                _memberIds.Clear();
                if (meta.Members != null) foreach (long id in meta.Members) _memberIds.Add(id);

                _unstableYears = Mathf.Max(0, meta.UnstableYears);
                _energyStable = _unstableYears <= 0;
                _lastEventYear = meta.LastEventYear;
                _lastTideYear = meta.LastTideYear;
                int pe = meta.PendingEventType;
                _pendingEvent = (pe == (int)DimensionPendingEvent.SpaceRift || pe == (int)DimensionPendingEvent.VoidInvasion)
                    ? (DimensionPendingEvent)pe : DimensionPendingEvent.None;
                _pendingEventYear = meta.PendingEventYear;
                _pendingEventX = meta.PendingEventX;
                _pendingEventY = meta.PendingEventY;

                DSDebug.Verbose($"[维度空间] 元数据已载入: Lv.{_realmLevel} 空间能量 {_realmEnergy:F0} 主人 {_ownerName}");
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
        }

        public static void SaveMetaToDisk()
        {
            try
            {
                string path = DimensionWorldManager.MetaFilePath;
                if (string.IsNullOrEmpty(path)) return;
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                var meta = new RealmMeta
                {
                    Level = _realmLevel,
                    Energy = _realmEnergy,
                    Size = _realmSize,
                    OwnerId = _ownerId,
                    OwnerName = _ownerName,
                    Banned = new List<long>(_bannedIds),
                    Members = new List<long>(_memberIds),
                    Bonus = _cultivationBonus,
                    UnstableYears = _unstableYears,
                    LastEventYear = _lastEventYear,
                    LastTideYear = _lastTideYear,
                    PendingEventType = (int)_pendingEvent,
                    PendingEventYear = _pendingEventYear,
                    PendingEventX = _pendingEventX,
                    PendingEventY = _pendingEventY
                };
                File.WriteAllText(path, Newtonsoft.Json.JsonConvert.SerializeObject(meta, Newtonsoft.Json.Formatting.Indented));
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
        }

        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;
            DimensionWorldManager.Init();
            LoadMetaFromDisk();
            RebuildInhabitants();
            DSDebug.Verbose("[维度空间] 宏观维度空间系统初始化完成");
        }

        /// <summary>读档/新世界加载：清空上一世界的运行态，再从本存档的 meta.json 载入。</summary>
        public static void ReloadForWorld()
        {
            ResetStateToDefaults();
            _initialized = false;
            Init();
        }

        private static void ResetStateToDefaults()
        {
            _inhabitants.Clear();
            _realmLevel = 1;
            _realmEnergy = 0f;
            _realmSize = DimensionRealmRules.SizeForLevel(1);
            _ownerId = -1;
            _ownerName = "";
            _energyStable = true;
            _cultivationBonus = 1.0f;
            _bannedIds.Clear();
            _memberIds.Clear();
            _unstableYears = 0;
            _lastEventYear = 0;
            _lastTideYear = 0;
            _pendingEvent = DimensionPendingEvent.None;
            _pendingEventYear = 0;
            _pendingEventX = 0f;
            _pendingEventY = 0f;
        }

        public static void RebuildInhabitants()
        {
            _inhabitants.Clear();
            try
            {
                if (!Code.Core.WorldSafe.TryGetAliveUnits(out var units)) return;
                foreach (Actor actor in units)
                {
                    if (actor == null || !actor.isAlive()) continue;
                    try
                    {
                        if (CultivationData.IsInDimensionSpace(actor))
                        {
                            AddInhabitant(actor);
                        }
                    }
                    catch (System.Exception __safeEx) { Code.Core.Safe.Report("DimensionRealm", __safeEx); }
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("DimensionRealm", e); }
        }

        public static bool IsMember(long pActorId) => _memberIds.Contains(pActorId);

        public static List<long> GetMemberIds() => new List<long>(_memberIds);

        public static void AddMember(long pActorId)
        {
            if (pActorId <= 0) return;
            _memberIds.Add(pActorId);
        }

        public static void RemoveMember(long pActorId) => _memberIds.Remove(pActorId);

        public static bool MarkInhabitant(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return false;
            try
            {
                CultivationData.SetInDimensionSpace(actor, true);
                AddInhabitant(actor);
                return true;
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("DimensionRealm", e);
                return false;
            }
        }

        public static List<Actor> GetEligibleActors()
        {
            var result = new List<Actor>();
            try
            {
                if (World.world == null || World.world.units == null) return result;
                foreach (Actor actor in World.world.units.units_only_alive)
                {
                    if (actor == null || !actor.isAlive()) continue;
                    if (CultivationData.IsInDimensionSpace(actor)) continue;
                    if (_bannedIds.Contains(actor.getID())) continue;
                    int tier = CultivationData.GetRealmTier(actor);
                    if (tier >= 11) result.Add(actor);
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("DimensionRealm", e); }
            return result;
        }

        /// <summary>
        /// 准入是玩家决策：UI 点名进入，或单位带 ds_cultivating 特性（显式自动准入）。
        /// 不再"所有 11 阶以上无条件自动纳入"。
        /// </summary>
        public static bool RegisterAsInhabitant(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return false;
            try
            {
                Code.Core.Safe.Run("DimensionRealm", () => { CultivationData.SyncFromTraits(actor); });
                int tier = CultivationData.GetRealmTier(actor);
                if (tier < 11) return false;
                if (_bannedIds.Contains(actor.getID())) return false;
                if (CultivationData.IsInDimensionSpace(actor)) return false;

                CultivationData.SetInDimensionSpace(actor, true);

                if (CultivationData.GetDimensionSpaceLevel(actor) == 0)
                {
                    CultivationData.SetDimensionSpaceLevel(actor, tier >= 13 ? 2 : 1);
                    CultivationData.SetDimensionSpaceSize(actor, tier >= 13 ? 100 : 50);
                }

                AddInhabitant(actor);

                string name = Code.Realm.TitleSuffixManager.GetBaseName(actor);
                DSNotificationManager.NotifyInfo(UILocalization.Format("dim_evt_enter_desc", name));

                if (_ownerId == -1 && tier >= 13)
                {
                    SetOwner(actor, false, "");
                }

                SaveMetaToDisk();
                return true;
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("DimensionRealm", e);
                return false;
            }
        }

        public static bool UnregisterInhabitant(Actor actor)
        {
            return UnregisterInhabitant(actor, true);
        }

        public static bool UnregisterInhabitant(Actor actor, bool pNotify)
        {
            if (actor == null) return false;
            try
            {
                bool wasOwner = actor.getID() == _ownerId;
                CultivationData.SetInDimensionSpace(actor, false);
                _inhabitants.RemoveAll(i => i.ActorId == actor.getID());
                if (pNotify)
                {
                    string name = Code.Realm.TitleSuffixManager.GetBaseName(actor);
                    DSNotificationManager.NotifyInfo(UILocalization.Format("dim_evt_exit_desc", name));
                }
                if (wasOwner)
                {
                    ResolveSovereignty(actor);
                }
                SaveMetaToDisk();
                return true;
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("DimensionRealm", e);
                return false;
            }
        }

        public static bool ToggleDimension(Actor actor)
        {
            if (actor == null) return false;
            if (IsInDimension(actor))
                return UnregisterInhabitant(actor);
            return RegisterAsInhabitant(actor);
        }

        private static void AddInhabitant(Actor actor)
        {
            long id = actor.getID();
            if (_inhabitants.Exists(i => i.ActorId == id)) return;

            float x, y;
            try
            {
                float wx = Mathf.Max(1f, MapBox.width);
                float wy = Mathf.Max(1f, MapBox.height);
                float jitter = (actor.getID() % 7) - 3;
                x = Mathf.Clamp(actor.current_position.x / wx * _realmSize + jitter, 6f, _realmSize - 6f);
                y = Mathf.Clamp(actor.current_position.y / wy * _realmSize + jitter, 6f, _realmSize - 6f);
            }
            catch (System.Exception __safeEx)
            { Code.Core.Safe.Report("DimensionRealm", __safeEx); x = UnityEngine.Random.Range(10f, _realmSize - 10f); y = UnityEngine.Random.Range(10f, _realmSize - 10f); }

            var inhabitant = new DimensionInhabitant
            {
                ActorId = id,
                ActorName = actor.getName(),
                RealmTier = CultivationData.GetRealmTier(actor),
                X = x,
                Y = y,
                Energy = CultivationData.GetEnergy(actor),
                IsOwner = (id == _ownerId)
            };
            _inhabitants.Add(inhabitant);
        }

        // ===================== 年度结算 =====================

        public static void OnAnnualTick()
        {
            if (!_initialized) Init();

            try
            {
                RemoveInvalidInhabitants();
                MigrateLegacySpaceEnergy();
                ResolveSovereignty(null);

                if (_inhabitants.Count == 0)
                {
                    _energyStable = true;
                    _unstableYears = 0;
                    _pendingEvent = DimensionPendingEvent.None;
                    AutoEnterExitLogic();
                    SaveMetaToDisk();
                    return;
                }

                // 1) 收支结算（空间能量唯一钱包）
                var tiers = new List<int>(_inhabitants.Count);
                for (int i = 0; i < _inhabitants.Count; i++)
                {
                    Actor a = FindActorById(_inhabitants[i].ActorId);
                    tiers.Add(a != null ? CultivationData.GetRealmTier(a) : _inhabitants[i].RealmTier);
                }
                bool hasOwner = HasLivingOwner();
                float income = DimensionRealmRules.AnnualIncome(tiers, hasOwner);
                float upkeep = DimensionRealmRules.AnnualUpkeep(_realmLevel, _cultivationBonus);
                float before = _realmEnergy;
                bool stableNow = DimensionRealmRules.IsStableAfterSettle(before, income, upkeep, _inhabitants.Count);
                _realmEnergy = DimensionRealmRules.SettleEnergy(before, income, upkeep);

                bool becameUnstable = !stableNow;
                if (stableNow)
                {
                    bool recovered = _unstableYears > 0;
                    _unstableYears = 0;
                    _energyStable = true;
                    if (recovered) NotifyStabilized();
                }
                else
                {
                    _unstableYears++;
                    _energyStable = false;
                }

                // 2) 年度反噬 / 稳定收益（倍率已在 SettleAnnualQi/SettleAnnualMastery 里按 _energyStable 生效）
                int expelled = ApplyAnnualEffects(stableNow);

                if (becameUnstable)
                {
                    if (_unstableYears >= 2) NotifyUnstableGrave(expelled, upkeep);
                    else NotifyUnstable(upkeep);
                }

                // 3) 事件（潮汐 / 前兆→发生）
                ProcessAnnualEvents();

                // 4) 自动进出（特性 ds_cultivating 才自动入；低于 11 阶被排斥）
                AutoEnterExitLogic();

                SaveMetaToDisk();
            }
            catch (Exception e)
            { Code.Core.Safe.Report("DimensionRealm", e); }
        }

        private static void RemoveInvalidInhabitants()
        {
            _inhabitants.RemoveAll(i =>
            {
                Actor actor = FindActorById(i.ActorId);
                return actor == null || !actor.isAlive() || !CultivationData.IsInDimensionSpace(actor);
            });
        }

        /// <summary>
        /// 旧档兼容：旧版把"空间能量"存在每个单位身上（ds_dim_space_energy）。
        /// 现在空间能量只有全局钱包一份，读档后首个年度把旧值一次性并入全局并清零，不丢旧档积累。
        /// </summary>
        private static void MigrateLegacySpaceEnergy()
        {
            try
            {
                if (World.world == null || World.world.units == null) return;
                var alive = World.world.units.units_only_alive;
                if (alive == null) return;
                float moved = 0f;
                for (int i = 0; i < alive.Count; i++)
                {
                    Actor actor = alive[i];
                    if (actor == null || !actor.isAlive()) continue;
                    float legacy = CultivationData.GetDimensionSpaceEnergy(actor);
                    if (legacy <= 0.5f) continue;
                    moved += legacy;
                    CultivationData.SetDimensionSpaceEnergy(actor, 0f);
                }
                if (moved > 0f)
                {
                    _realmEnergy += moved;
                    DSDebug.Verbose($"[维度空间] 旧档空间能量并入全局钱包: +{moved:F0}");
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
        }

        private static bool HasLivingOwner()
        {
            if (_ownerId == -1) return false;
            Actor owner = FindActorById(_ownerId);
            return owner != null && owner.isAlive() && CultivationData.IsInDimensionSpace(owner);
        }

        private static int ApplyAnnualEffects(bool pStable)
        {
            var snapshot = new List<DimensionInhabitant>(_inhabitants);
            int expelled = 0;

            for (int i = 0; i < snapshot.Count; i++)
            {
                DimensionInhabitant inh = snapshot[i];
                Actor actor = FindActorById(inh.ActorId);
                if (actor == null || !actor.isAlive()) continue;
                if (!CultivationData.IsInDimensionSpace(actor)) continue;

                try
                {
                    if (pStable)
                    {
                        float turb = CultivationData.GetTurbulence(actor);
                        if (turb > 0f)
                        {
                            CultivationData.SetTurbulence(actor, Mathf.Max(0f, turb - DimensionRealmRules.StableTurbulenceDecay));
                        }
                    }
                    else
                    {
                        float energy = CultivationData.GetEnergy(actor);
                        int loss = DimensionRealmRules.InhabitantUnstableEnergyLoss(energy);
                        if (loss > 0)
                            CultivationData.SetEnergy(actor, Mathf.Max(0f, energy - loss));

                        float turb = CultivationData.GetTurbulence(actor);
                        CultivationData.SetTurbulence(actor, Mathf.Min(100f, turb + DimensionRealmRules.UnstableTurbulenceGain));

                        if (_unstableYears >= 2)
                        {
                            bool isOwner = actor.getID() == _ownerId;
                            float hp = actor.getHealth();
                            float rate = isOwner ? DimensionRealmRules.UnstableOwnerHpLossRate : DimensionRealmRules.UnstableExpelHpLossRate;
                            DealDamage(actor, hp * rate);
                            if (!isOwner && actor.isAlive() && UnityEngine.Random.value < DimensionRealmRules.UnstableExpelChance)
                            {
                                UnregisterInhabitant(actor, false);
                                expelled++;
                            }
                        }
                    }

                    inh.Energy = CultivationData.GetEnergy(actor);
                    inh.RealmTier = CultivationData.GetRealmTier(actor);
                }
                catch (Exception e)
                { Code.Core.Safe.Report("DimensionRealm", e); }
            }

            return expelled;
        }

        /// <summary>低于 11 阶者承受不住维度夹层：逐出并扣 10% 当前生命；由 UnitSettle / 年度结算调用。</summary>
        public static void HandleTierSuppression(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;
            try
            {
                if (!CultivationData.IsInDimensionSpace(actor)) return;
                if (CultivationData.GetRealmTier(actor) >= 11) return;

                UnregisterInhabitant(actor, false);
                float hp = actor.getHealth();
                DealDamage(actor, hp * 0.10f);
                string name = Code.Realm.TitleSuffixManager.GetBaseName(actor);
                DSNotificationManager.NotifyInfo(UILocalization.Format("dim_evt_expel_desc", name, 10));
                DSDebug.Verbose($"[维度空间] 非11阶单位 {name} 被维度空间排斥，扣10%生命");
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
        }

        private static void AutoEnterExitLogic()
        {
            try
            {
                var inhabitantsCopy = new List<DimensionInhabitant>(_inhabitants);
                foreach (var inhabitant in inhabitantsCopy)
                {
                    Actor actor = FindActorById(inhabitant.ActorId);
                    if (actor == null || !actor.isAlive()) continue;
                    if (CultivationData.GetRealmTier(actor) < 11) HandleTierSuppression(actor);
                }

                if (World.world == null || World.world.units == null) return;
                var alive = World.world.units.units_only_alive;
                if (alive == null) return;

                for (int i = 0; i < alive.Count; i++)
                {
                    Actor actor = null;
                    try { actor = alive[i]; } catch (System.Exception __safeEx) { Code.Core.Safe.Report("DimensionRealm", __safeEx); continue; }
                    if (actor == null) continue;
                    try
                    {
                        if (!actor.isAlive()) continue;
                        if (CultivationData.IsInDimensionSpace(actor)) continue;
                        if (CultivationData.GetRealmTier(actor) < 11) continue;
                        if (_bannedIds.Contains(actor.getID())) continue;

                        bool shouldRegister = false;
                        Code.Core.Safe.Run("DimensionRealm", () => { if (actor.hasTrait("ds_cultivating")) shouldRegister = true; });
                        if (shouldRegister) RegisterAsInhabitant(actor);
                    }
                    catch (System.Exception __safeEx) { Code.Core.Safe.Report("DimensionRealm", __safeEx); }
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("DimensionRealm", e); }
        }

        private static void DealDamage(Actor actor, float damage)
        {
            if (actor == null || !actor.isAlive() || damage <= 0f) return;
            try
            {
                int hpLoss = (int)Math.Floor(damage);
                if (hpLoss <= 0) return;
                actor.changeHealth(-hpLoss);
                if (!actor.hasHealth())
                {
                    if (actor.batch != null && actor.batch.c_check_deaths != null)
                    {
                        if (!actor.batch.c_check_deaths.Contains(actor)) actor.batch.c_check_deaths.Add(actor);
                    }
                    actor.checkCallbacksOnDeath();
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
        }

        // ===================== 查询 API =====================

        public static List<DimensionInhabitant> GetAllInhabitants()
        {
            return new List<DimensionInhabitant>(_inhabitants);
        }

        public static int GetInhabitantCount()
        {
            return _inhabitants.Count;
        }

        public static int GetRealmLevel()
        {
            return _realmLevel;
        }

        public static bool GetRealmEnergyStable() { return _energyStable; }

        public static int GetUnstableYears() { return _unstableYears; }

        public static float GetCultivationBonus() { return _cultivationBonus; }

        /// <summary>展示用总倍率 = 主宰基础倍率 × 等级加成；实际生效值见 <see cref="GetEffectiveCultivationMultiplier"/>。</summary>
        public static float GetTotalCultivationMultiplier() => DimensionRealmRules.TotalMultiplier(_cultivationBonus, _realmLevel);

        /// <summary>年度修炼结算真正相乘的倍率：能量不稳时腰斩。</summary>
        public static float GetEffectiveCultivationMultiplier() => DimensionRealmRules.EffectiveMultiplier(_cultivationBonus, _realmLevel, _energyStable);

        public static float GetAnnualUpkeep() => DimensionRealmRules.AnnualUpkeep(_realmLevel, _cultivationBonus);

        public static int GetChargeCost() => DimensionRealmRules.ChargeCost(_realmLevel);

        public static DimensionPendingEvent GetPendingEvent() { return _pendingEvent; }

        public static bool IsBanned(long actorId) { return _bannedIds.Contains(actorId); }

        public static bool IsOwner(Actor actor)
        {
            try { return actor != null && actor.getID() == _ownerId; }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("DimensionRealm", __safeEx); return false; }
        }

        public static float GetRealmEnergy()
        {
            return _realmEnergy;
        }

        public static int GetRealmSize()
        {
            return _realmSize;
        }

        public static string GetOwnerName()
        {
            return _ownerName;
        }

        public static bool IsInDimension(Actor actor)
        {
            if (actor == null) return false;
            try { return CultivationData.IsInDimensionSpace(actor); }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("DimensionRealm", __safeEx); return false; }
        }

        private static Actor FindActorById(long id)
        {
            return Code.Data.ActorLookup.ById(id);
        }

        private static int GetCurrentYear()
        {
            try
            {
                if (World.world == null) return 0;
                return (int)(World.world.getCurWorldTime() / 365.0);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("DimensionRealm", __safeEx); return 0; }
        }

        // ===================== 通知辅助 =====================

        private static void NotifyMajorEvent(string pTitleKey, string pDescKey, params object[] pArgs)
        {
            string title = UILocalization.Get(pTitleKey);
            string desc = pDescKey != null
                ? (pArgs != null && pArgs.Length > 0 ? UILocalization.Format(pDescKey, pArgs) : UILocalization.Get(pDescKey))
                : "";
            DSNotificationManager.NotifyMajor(title, desc);
        }

        private static void NotifyMinorEvent(string pDescKey, params object[] pArgs)
        {
            string desc = pArgs != null && pArgs.Length > 0
                ? UILocalization.Format(pDescKey, pArgs)
                : UILocalization.Get(pDescKey);
            DSNotificationManager.NotifyInfo(desc);
        }
    }
}