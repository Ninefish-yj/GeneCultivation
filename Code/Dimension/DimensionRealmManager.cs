
using System;
using System.IO;
using System.Linq;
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

    public static class DimensionRealmManager
    {
        private static readonly List<DimensionInhabitant> _inhabitants = new List<DimensionInhabitant>();
        private static bool _initialized = false;

        private static int _realmLevel = 1;
        private static float _realmEnergy = 0f;
        private static int _realmSize = 100;
        private static long _ownerId = -1;
        private static string _ownerName = "";
        private static bool _energyStable = true;
        private static readonly HashSet<long> _bannedIds = new HashSet<long>();
        private static readonly HashSet<long> _memberIds = new HashSet<long>();
        private static float _cultivationBonus = CULTIVATION_BONUS;

        private const float CULTIVATION_BONUS = 1.0f;
        private const float TURBULENCE_DECAY = 5f;
        private const float ENERGY_REGEN = 10f;
        private const float ENERGY_PER_INHABITANT = 50f;
        private const float ENERGY_MAINTENANCE = 100f;
        private const float ENERGY_ACCEL_COST = 50f;
        private const float ENERGY_OWNER_BONUS = 500f;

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
                _realmSize = meta.Size > 0 ? meta.Size : _realmSize;
                _ownerId = meta.OwnerId;
                _ownerName = meta.OwnerName ?? "";
                _cultivationBonus = Mathf.Clamp(meta.Bonus <= 0f ? CULTIVATION_BONUS : meta.Bonus, 0.5f, 3f);
                _bannedIds.Clear();
                if (meta.Banned != null) foreach (long id in meta.Banned) _bannedIds.Add(id);
                _memberIds.Clear();
                if (meta.Members != null) foreach (long id in meta.Members) _memberIds.Add(id);
                DSDebug.Verbose($"[维度空间] 元数据已载入: Lv.{_realmLevel} 能量 {_realmEnergy:F0} 主人 {_ownerName}");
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
                    Bonus = _cultivationBonus
                };
                File.WriteAllText(path, Newtonsoft.Json.JsonConvert.SerializeObject(meta, Newtonsoft.Json.Formatting.Indented));
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
        }
        public static void Init()
        {
            if (_initialized) return;
            _inhabitants.Clear();
            _initialized = true;
            DimensionWorldManager.Init();
            RebuildInhabitants();
            DSDebug.Verbose("[维度空间] 宏观维度空间系统初始化完成");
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
                    int tier = CultivationData.GetRealmTier(actor);
                    if (tier >= 11) result.Add(actor);
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("DimensionRealm", e); }
            return result;
        }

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

                if (_ownerId == -1 && tier >= 13)
                {
                    _ownerId = actor.getID();
                    _ownerName = Code.Realm.TitleSuffixManager.GetBaseName(actor);
                    _realmLevel = 2;
                    _realmSize = 200;
                }
                AddInhabitant(actor);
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
            if (actor == null) return false;
            try
            {
                CultivationData.SetInDimensionSpace(actor, false);
                _inhabitants.RemoveAll(i => i.ActorId == actor.getID());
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

        public static void OnAnnualTick()
        {
            if (!_initialized) Init();

            try
            {
                _inhabitants.RemoveAll(i =>
                {
                    Actor actor = FindActorById(i.ActorId);
                    return actor == null || !actor.isAlive() || !CultivationData.IsInDimensionSpace(actor);
                });

                foreach (var inhabitant in _inhabitants)
                {
                    Actor actor = FindActorById(inhabitant.ActorId);
                    if (actor == null || !actor.isAlive()) continue;

                    ApplyDimensionEffects(actor, inhabitant);
                }

                AutoEnterExitLogic();

                float income = _inhabitants.Count * ENERGY_PER_INHABITANT;
                if (_ownerId != -1) income += ENERGY_OWNER_BONUS;
                float maintenance = _realmLevel * ENERGY_MAINTENANCE;
                float accelCost = _inhabitants.Count * ENERGY_ACCEL_COST;
                float delta = income - maintenance - accelCost;
                _realmEnergy += ENERGY_REGEN + delta;
                if (_realmEnergy < 0f) { _realmEnergy = 0f; _energyStable = false; }
                else if (income > 0f) { _energyStable = (_realmEnergy >= maintenance); }
                else { _energyStable = (_realmEnergy >= maintenance); }

                ProcessDimensionEvent();
            }
            catch (Exception e)
            { Code.Core.Safe.Report("DimensionRealm", e); }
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

                    int tier = CultivationData.GetRealmTier(actor);
                    if (tier < 11)
                    {
                        DSDebug.Verbose($"[维度空间] 非11阶单位 {actor.getName()} 被维度空间排斥");
                        UnregisterInhabitant(actor);
                    }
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

                        int tier = CultivationData.GetRealmTier(actor);
                        if (tier < 11) continue;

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

        private static void ProcessDimensionEvent()
        {
            if (_inhabitants.Count == 0) return;
            float roll = UnityEngine.Random.value;
            if (roll < 0.10f) TriggerEnergySurge();
            else if (roll < 0.22f) TriggerSpaceRift();
            else if (roll < 0.32f) TriggerInvasion();
        }

        private static void TriggerEnergySurge()
        {
            float surge = _realmLevel * 500f;
            _realmEnergy += surge;
            _energyStable = true;
            DSNotificationManager.NotifyMajor(UILocalization.Tr("维度空间·能量潮汐", "Dimension · Energy Tide"),
                UILocalization.Tr(string.Format("空间能量爆发，充盈 {0:F0} 点能量。居民修炼加速恢复满额。", surge),
                    string.Format("Spatial energy surges, restoring {0:F0} energy. Residents' cultivation speed returns to full.", surge)));
            DSDebug.Verbose("[GeneCultivation] 维度空间能量潮汐: +" + surge.ToString("F0"));
        }

        private static void TriggerSpaceRift()
        {
            _realmEnergy *= 0.8f;
            foreach (var inhabitant in _inhabitants)
            {
                Actor actor = FindActorById(inhabitant.ActorId);
                if (actor == null || !actor.isAlive()) continue;
                float turb = CultivationData.GetTurbulence(actor);
                CultivationData.SetTurbulence(actor, turb + 2f);
            }
            try
        {
            // 空间撕裂演出已下线；居民湍流与能量流失机制保留。
        }
        catch (System.Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }

        DSNotificationManager.NotifyMajor(UILocalization.Tr("维度空间·空间裂缝", "Dimension · Space Rift"),
                UILocalization.Tr("空间出现裂缝，能量流失20%，居民失控指数小幅上升。",
                    "A rift opens in space: 20% energy lost and inhabitants' instability rises slightly."));
            DSDebug.Warning("[GeneCultivation] 维度空间空间裂缝: 能量流失");
        }

        private static void TriggerInvasion()
        {
            float loss = _realmLevel * 300f;
            _realmEnergy = Mathf.Max(0f, _realmEnergy - loss);
            if (_realmEnergy < _realmLevel * ENERGY_MAINTENANCE) _energyStable = false;
            DSNotificationManager.NotifyMajor(UILocalization.Tr("维度空间·入侵者", "Dimension · Invaders"),
                UILocalization.Tr(string.Format("虚空生物入侵维度空间，掠夺了 {0:F0} 点能量。", loss),
                    string.Format("Void creatures invade the dimension and plunder {0:F0} energy.", loss)));
            DSDebug.Verbose("[GeneCultivation] 维度空间入侵者: -" + loss.ToString("F0"));
        }

        private static void ApplyDimensionEffects(Actor actor, DimensionInhabitant inhabitant)
        {
            float accelRatio = _energyStable ? 1f : 0.5f;
            float bonusQi = CultivationData.GetEnergy(actor) * _cultivationBonus * accelRatio * 0.01f;
            if (bonusQi > 0.1f)
            {
                CultivationData.SetEnergy(actor, CultivationData.GetEnergy(actor) + bonusQi);
            }

            float turb = CultivationData.GetTurbulence(actor);
            if (turb > 0f)
            {
                float decay = Mathf.Min(turb, TURBULENCE_DECAY);
                CultivationData.SetTurbulence(actor, turb - decay);
            }

            inhabitant.Energy = CultivationData.GetEnergy(actor);
        }

        public static bool UpgradeRealm(Actor actor)
        {
            if (actor == null) return false;
            float energy = CultivationData.GetDimensionSpaceEnergy(actor);
            if (energy < 10000f)
            {
                DSNotificationManager.NotifyInfo(UILocalization.Get("dim_upgrade_fail"));
                return false;
            }

            CultivationData.SetDimensionSpaceEnergy(actor, energy - 10000f);
            int level = CultivationData.GetDimensionSpaceLevel(actor);
            CultivationData.SetDimensionSpaceLevel(actor, level + 1);
            int size = CultivationData.GetDimensionSpaceSize(actor);
            CultivationData.SetDimensionSpaceSize(actor, size + 20);

            _realmLevel = Math.Max(_realmLevel, level + 1);
            _realmSize = Math.Max(_realmSize, size + 20);

            DSNotificationManager.NotifyInfo(string.Format(UILocalization.Get("dim_upgrade_success"), level + 1, size + 20));
            return true;
        }

        public static bool ChargeEnergy(Actor actor)
        {
            if (actor == null) return false;
            float qi = CultivationData.GetEnergy(actor);
            if (qi < 1000f)
            {
                DSNotificationManager.NotifyInfo(UILocalization.Get("dim_charge_fail"));
                return false;
            }

            CultivationData.SetEnergy(actor, qi - 1000f);
            float spaceEnergy = CultivationData.GetDimensionSpaceEnergy(actor);
            CultivationData.SetDimensionSpaceEnergy(actor, spaceEnergy + 100f);
            _realmEnergy += 100f;

            DSNotificationManager.NotifyInfo(UILocalization.Get("dim_charge_success"));
            return true;
        }

        public static bool CreateEnergyLifeform(Actor actor)
        {
            if (actor == null) return false;
            int tier = CultivationData.GetRealmTier(actor);
            if (tier < 13)
            {
                DSNotificationManager.NotifyInfo(UILocalization.Get("dim_create_fail_tier"));
                return false;
            }

            float energy = CultivationData.GetDimensionSpaceEnergy(actor);
            if (energy < 50000f)
            {
                DSNotificationManager.NotifyInfo(UILocalization.Get("dim_create_fail_energy"));
                return false;
            }

            CultivationData.SetDimensionSpaceEnergy(actor, energy - 50000f);

            try
            {
                DSReflectionHelper.SafeAddStatusEffect(actor, Code.Core.DSStatusManager.STATUS_ENERGY_LIFEFORM, 60f, true);
            }
            catch (System.Exception dsEx) { Code.Core.Safe.Report("DimensionRealm", dsEx); }

            DSNotificationManager.NotifyMajor(UILocalization.Get("dim_life_born"),
                string.Format(UILocalization.Get("dim_life_born_macro"), Code.Realm.TitleSuffixManager.GetBaseName(actor)));

            DSHistoryManager.LogEvent("divine", UILocalization.Get("dim_life_born"),
                string.Format(UILocalization.Get("dim_life_born_simple"), Code.Realm.TitleSuffixManager.GetBaseName(actor)), Code.Realm.TitleSuffixManager.GetBaseName(actor));

            return true;
        }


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

        public static float GetCultivationBonus() { return _cultivationBonus; }
        public static float GetTotalCultivationMultiplier() => _cultivationBonus * (1f + Mathf.Max(0, _realmLevel - 1) * 0.2f);

        public static bool IsBanned(long actorId) { return _bannedIds.Contains(actorId); }

        public static bool IsOwner(Actor actor)
        {
            try { return actor != null && actor.getID() == _ownerId; }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("DimensionRealm", __safeEx); return false; }
        }

        public static bool BanInhabitant(Actor owner, Actor target)
        {
            if (owner == null || target == null) return false;
            if (owner.getID() != _ownerId)
            {
                DSNotificationManager.NotifyInfo(UILocalization.Tr("维度空间封禁失败：仅空间主宰可行使此权限", "Ban failed: only the Space Overlord can use this authority"));
                return false;
            }
            if (target.getID() == _ownerId)
            {
                DSNotificationManager.NotifyInfo(UILocalization.Tr("维度空间封禁失败：不能封禁空间主宰", "Ban failed: cannot ban the Space Overlord"));
                return false;
            }
            if (CultivationData.IsInDimensionSpace(target)) UnregisterInhabitant(target);
            _bannedIds.Add(target.getID());
            DSNotificationManager.NotifyMajor(UILocalization.Tr("维度空间·封禁", "Dimension · Ban"),
                UILocalization.Tr(string.Format("{0} 已被空间主宰封禁，驱逐出维度空间。", Code.Realm.TitleSuffixManager.GetBaseName(target)),
                    string.Format("{0} was banned by the Space Overlord and expelled from the dimension.", Code.Realm.TitleSuffixManager.GetBaseName(target))));
            DSDebug.Warning("[GeneCultivation] 主宰封禁: " + target.getName());
            return true;
        }

        public static bool UnbanInhabitant(Actor owner, long targetId)
        {
            if (owner == null || owner.getID() != _ownerId) return false;
            _bannedIds.Remove(targetId);
            DSNotificationManager.NotifyInfo(UILocalization.Tr("维度空间封禁已解除。", "The dimension ban has been lifted."));
            return true;
        }

        public static bool SetCultivationBonus(Actor owner, float multiplier)
        {
            if (owner == null || owner.getID() != _ownerId) return false;
            _cultivationBonus = Mathf.Clamp(multiplier, 0.5f, 3f);
            DSNotificationManager.NotifyMajor(UILocalization.Tr("维度空间·规则调整", "Dimension · Rule Change"),
                UILocalization.Tr(string.Format("空间主宰将修炼加速调整为 {0:F1} 倍。", _cultivationBonus),
                    string.Format("The Space Overlord set cultivation acceleration to x{0:F1}.", _cultivationBonus)));
            DSDebug.Warning("[GeneCultivation] 主宰调控修炼倍率: x" + _cultivationBonus.ToString("F1"));
            return true;
        }

        public static bool BanSelectedInhabitant(long targetId)
        {
            if (targetId == _ownerId)
            {
                DSNotificationManager.NotifyInfo(UILocalization.Tr("维度空间封禁失败：不能封禁空间主宰", "Ban failed: cannot ban the Space Overlord"));
                return false;
            }
            Actor target = FindActorById(targetId);
            if (target == null)
            {
                DSNotificationManager.NotifyInfo(UILocalization.Tr("维度空间封禁失败：目标不存在", "Ban failed: target does not exist"));
                return false;
            }
            if (CultivationData.IsInDimensionSpace(target)) UnregisterInhabitant(target);
            _bannedIds.Add(targetId);
            DSNotificationManager.NotifyMajor(UILocalization.Tr("维度空间·封禁", "Dimension · Ban"),
                UILocalization.Tr(string.Format("{0} 已被空间主宰封禁，驱逐出维度空间。", Code.Realm.TitleSuffixManager.GetBaseName(target)),
                    string.Format("{0} was banned by the Space Overlord and expelled from the dimension.", Code.Realm.TitleSuffixManager.GetBaseName(target))));
            DSDebug.Warning("[GeneCultivation] 主宰封禁(UI): " + target.getName());
            return true;
        }

        public static void CycleCultivationBonus()
        {
            float[] steps = { 0.5f, 1f, 1.5f, 2f, 2.5f, 3f };
            int idx = System.Array.IndexOf(steps, _cultivationBonus);
            int next = idx < 0 ? 1 : (idx + 1) % steps.Length;
            _cultivationBonus = steps[next];
            DSNotificationManager.NotifyMajor(UILocalization.Tr("维度空间·规则调整", "Dimension · Rule Change"),
                UILocalization.Tr(string.Format("空间主宰将修炼加速调整为 {0:F1} 倍。", _cultivationBonus),
                    string.Format("The Space Overlord set cultivation acceleration to x{0:F1}.", _cultivationBonus)));
            DSDebug.Warning("[GeneCultivation] 主宰调控(UI): x" + _cultivationBonus.ToString("F1"));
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
    }
}



