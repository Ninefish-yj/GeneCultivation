// ============================================================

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
    /// <summary>维度空间中的单位数据</summary>
    public class DimensionInhabitant
    {
        public long ActorId;
        public string ActorName;
        public int RealmTier;
        public float X;  // 在维度空间中的位置
        public float Y;
        public float Energy;
        public bool IsOwner;  // 是否是空间主人
    }

    /// <summary>
    /// 宏观维度空间管理器
    /// 管理共享的维度空间，所有11阶以上单位可进入
    /// </summary>
    public static class DimensionRealmManager
    {
        private static readonly List<DimensionInhabitant> _inhabitants = new List<DimensionInhabitant>();
        private static bool _initialized = false;

        // 维度空间全局状态
        private static int _realmLevel = 1;
        private static float _realmEnergy = 0f;
        private static int _realmSize = 100;
        private static long _ownerId = -1;  // 空间主人（第一个进入的真神）
        private static string _ownerName = "";
        private static bool _energyStable = true;   // 空间能量是否足以维持（影响修炼加速）
        private static readonly HashSet<long> _bannedIds = new HashSet<long>();  // 被主宰封禁的单位
        // v0.26.120：**空间成员**（去空间才随行）。退出主世界时清的是"当前在空间"标记，
        // 成员身份保留，否则再进空间时 CollectTravelers 找不到人 → 单位像是被吞了
        private static readonly HashSet<long> _memberIds = new HashSet<long>();
        private static float _cultivationBonus = CULTIVATION_BONUS;  // 主宰调控的修炼倍率（0.5~3）

        // 常量
        private const float CULTIVATION_BONUS = 1.0f;  // 修炼加速100%
        private const float TURBULENCE_DECAY = 5f;     // 失控消解5/年
        private const float ENERGY_REGEN = 10f;         // 空间能量基础恢复10/年
        private const float ENERGY_PER_INHABITANT = 50f;  // 每位居民每年贡献空间能量
        private const float ENERGY_MAINTENANCE = 100f;    // 空间每级每年维持成本
        private const float ENERGY_ACCEL_COST = 50f;      // 修炼加速每人每年消耗
        private const float ENERGY_OWNER_BONUS = 500f;    // 主宰每年额外注入

        // ============================================================
        // v0.26.108：维度空间元数据（等级/能量/主人/封禁/倍率）随主存档持久化
        // 以前只存在内存，重开游戏空间等级会掉回 1；现在写 <主存档>/dim_<key>/meta.json
        // ============================================================
        [Serializable]
        private class RealmMeta
        {
            public int Level;
            public float Energy;
            public int Size;
            public long OwnerId;
            public string OwnerName;
            public List<long> Banned;
            public List<long> Members;   // v0.26.120：空间成员（随存档）
            public float Bonus;
        }


        /// <summary>读取当前主存档的维度元数据（文件不存在返回 null）</summary>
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
            catch (Exception e) { DSDebug.Verbose("[维度空间] 元数据载入跳过: " + e.Message); }
        }

        /// <summary>把当前维度元数据写到当前主存档目录</summary>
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
            catch (Exception e) { DSDebug.Verbose("[维度空间] 元数据保存跳过: " + e.Message); }
        }
        /// <summary>初始化维度空间</summary>
        public static void Init()
        {
            if (_initialized) return;
            _inhabitants.Clear();
            _initialized = true;
            // 挂载多世界切换系统（存档目录/原存档路径记录）
            DimensionWorldManager.Init();
            RebuildInhabitants();
            DSDebug.Verbose("[维度空间] 宏观维度空间系统初始化完成");
        }

        /// <summary>从单位数据重建空间居民列表（空间地图运行时按地图实况刷新；主世界保留最近快照，供查看与移出）</summary>
        public static void RebuildInhabitants()
        {
            // v0.26.92：主世界视角不清空列表——之前 `!IsInDimensionWorld → Clear+return` 导致
            // 放进空间的单位在主世界打开窗口时永远空态（"看不见、放不出"）。现改为：
            // 空间地图时按地图实况重建刷新；主世界时保留最近快照。
            // v0.27.0：世界切换已移除——主世界内按"空间成员"重建列表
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
                    catch { /* 跳过世界切换中半销毁的单位，不中断整个重建 */ }
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning("[维度空间] 重建居民列表失败: " + e.Message);
            }
        }

        /// <summary>v0.26.120：是否空间成员（成员身份跨进出保留）</summary>
        public static bool IsMember(long pActorId) => _memberIds.Contains(pActorId);

        /// <summary>v0.26.120：全部成员 id 快照</summary>
        public static List<long> GetMemberIds() => new List<long>(_memberIds);

        /// <summary>v0.26.120：加入成员</summary>
        public static void AddMember(long pActorId)
        {
            if (pActorId <= 0) return;
            _memberIds.Add(pActorId);
        }

        /// <summary>v0.26.120：移出成员</summary>
        public static void RemoveMember(long pActorId) => _memberIds.Remove(pActorId);
        /// <summary>立即登记空间居民（v0.26.92：世界切换进入时调用——写入存档标记 + 进居民列表，
        /// 星图/空间内列表即刻可见，不再等年度结算）</summary>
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
                DSDebug.Warning("[GeneCultivation] 立即登记空间居民失败: " + e.Message);
                return false;
            }
        }

        /// <summary>获取所有可进入维度空间但尚未进入的单位（11阶以上存活单位）</summary>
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
            {
                DSDebug.Verbose("[维度空间] 获取可进入单位失败: " + e.Message);
            }
            return result;
        }

        /// <summary>登记空间居民（世界级自动登记，不切图；进入空间时随行）</summary>
        public static bool RegisterAsInhabitant(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return false;
            try
            {
                try { CultivationData.SyncFromTraits(actor); } catch (Exception) { }
                int tier = CultivationData.GetRealmTier(actor);
                if (tier < 11) return false;
                if (_bannedIds.Contains(actor.getID())) return false;
                if (CultivationData.IsInDimensionSpace(actor)) return false;

                CultivationData.SetInDimensionSpace(actor, true);

                // 初始化空间数据（首次）
                if (CultivationData.GetDimensionSpaceLevel(actor) == 0)
                {
                    CultivationData.SetDimensionSpaceLevel(actor, tier >= 13 ? 2 : 1);
                    CultivationData.SetDimensionSpaceSize(actor, tier >= 13 ? 100 : 50);
                }

                // 设置全局空间主人（第一个登记的真神）
                if (_ownerId == -1 && tier >= 13)
                {
                    _ownerId = actor.getID();
                    _ownerName = Code.Realm.TitleSuffixManager.GetBaseName(actor);   // v0.26.73：只记本名
                    _realmLevel = 2;
                    _realmSize = 200;
                }
                // v0.26.95：登记即入居民索引——否则自动登记的 12+ 单位在主世界隐形（看不见/选不中/放不出）
                AddInhabitant(actor);
                return true;
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 登记空间居民失败: " + e.Message);
                return false;
            }
        }

        /// <summary>取消空间居民登记（排斥出空间）</summary>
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
                DSDebug.Warning("[GeneCultivation] 取消空间居民登记失败: " + e.Message);
                return false;
            }
        }

        /// <summary>切换维度空间成员身份（v0.27.22：世界切换已移除——入口改接成员登记，不在空间→登记，已在空间→移出）</summary>
        public static bool ToggleDimension(Actor actor)
        {
            if (actor == null) return false;
            // v0.27.22 修复：原实现走 EnterDimension→TryEnterDimensionWorld（v0.27.0 后为废弃占位，
            // 直接 return false 不登记任何单位），表现就是"点进入/纳入没反应、空间一直空、左列表单位一直可进入"。
            if (IsInDimension(actor))
                return UnregisterInhabitant(actor);
            return RegisterAsInhabitant(actor);
        }

        /// <summary>添加空间居民</summary>
        private static void AddInhabitant(Actor actor)
        {
            long id = actor.getID();
            if (_inhabitants.Exists(i => i.ActorId == id)) return;

            // v0.27.7：位置按主世界坐标等比映射（与大地图方位一致），同 id 微抖动防叠字
            float x, y;
            try
            {
                float wx = Mathf.Max(1f, MapBox.width);
                float wy = Mathf.Max(1f, MapBox.height);
                float jitter = (actor.getID() % 7) - 3;
                x = Mathf.Clamp(actor.current_position.x / wx * _realmSize + jitter, 6f, _realmSize - 6f);
                y = Mathf.Clamp(actor.current_position.y / wy * _realmSize + jitter, 6f, _realmSize - 6f);
            }
            catch (Exception)
            {
                x = UnityEngine.Random.Range(10f, _realmSize - 10f);
                y = UnityEngine.Random.Range(10f, _realmSize - 10f);
            }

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

        /// <summary>年度结算：应用维度空间效果（v0.13.0：仅在维度空间地图运行时结算）</summary>
        public static void OnAnnualTick()
        {
            if (!_initialized) Init();

            // 世界级守卫：不在维度空间地图时不结算空间效果（能量经济暂停）
            // v0.26.95：主世界不再清空居民索引——否则自动登记/随行的空间单位在主世界隐形（看不见、选不中、放不出）。
            // v0.28.1：世界切换已移除，这段守卫恒 false 会让年度结算直接返回——删除
            try
            {
                // 清理已死亡或已退出的居民
                _inhabitants.RemoveAll(i =>
                {
                    Actor actor = FindActorById(i.ActorId);
                    return actor == null || !actor.isAlive() || !CultivationData.IsInDimensionSpace(actor);
                });

                // 对空间内的单位应用效果
                foreach (var inhabitant in _inhabitants)
                {
                    Actor actor = FindActorById(inhabitant.ActorId);
                    if (actor == null || !actor.isAlive()) continue;

                    ApplyDimensionEffects(actor, inhabitant);
                }

                // 自动出入逻辑
                AutoEnterExitLogic();

                // 能量经济闭环：基础恢复 + 居民产出 + 主宰注入 - 等级维持 - 加速消耗
                float income = _inhabitants.Count * ENERGY_PER_INHABITANT;
                if (_ownerId != -1) income += ENERGY_OWNER_BONUS;
                float maintenance = _realmLevel * ENERGY_MAINTENANCE;
                float accelCost = _inhabitants.Count * ENERGY_ACCEL_COST;
                float delta = income - maintenance - accelCost;
                _realmEnergy += ENERGY_REGEN + delta;
                if (_realmEnergy < 0f) { _realmEnergy = 0f; _energyStable = false; }
                else if (income > 0f) { _energyStable = (_realmEnergy >= maintenance); }
                else { _energyStable = (_realmEnergy >= maintenance); }

                // 空间随机事件
                ProcessDimensionEvent();
            }
            catch (Exception e)
            {
                DSDebug.Warning("[维度空间] 年度结算失败: " + e.Message);
            }
        }

        /// <summary>自动登记/排斥空间居民（v0.13.0：登记制，不切图——进入空间仍手动，登记者在进入时随行）</summary>
        private static void AutoEnterExitLogic()
        {
            try
            {
                // 1. 排斥：空间居民中非11阶单位 → 取消登记
                var inhabitantsCopy = new List<DimensionInhabitant>(_inhabitants);
                foreach (var inhabitant in inhabitantsCopy)
                {
                    Actor actor = FindActorById(inhabitant.ActorId);
                    if (actor == null || !actor.isAlive()) continue;

                    int tier = CultivationData.GetRealmTier(actor);
                    if (tier < 11)
                    {
                        // 非11阶单位在维度空间里 → 取消登记（世界级：切回主世界后不再随行）
                        DSDebug.Verbose($"[维度空间] 非11阶单位 {actor.getName()} 被维度空间排斥");
                        UnregisterInhabitant(actor);
                    }
                }

                // 2. 登记：遍历所有存活单位，11阶以上修炼中的自动登记为空间居民（不切图）
                // v0.28.22：World.world / units 可能为 null（世界卸载、切档瞬间），逐项判空并对每个单位单独兜底
                if (World.world == null || World.world.units == null) return;
                var alive = World.world.units.units_only_alive;
                if (alive == null) return;

                for (int i = 0; i < alive.Count; i++)
                {
                    Actor actor = null;
                    try { actor = alive[i]; } catch (Exception) { continue; }
                    if (actor == null) continue;
                    try
                    {
                        if (!actor.isAlive()) continue;
                        // 已经是空间居民，跳过
                        if (CultivationData.IsInDimensionSpace(actor)) continue;

                        int tier = CultivationData.GetRealmTier(actor);
                        if (tier < 11) continue;

                        // 修炼中 → 自动登记（进入空间时随行）
                        bool shouldRegister = false;
                        try { if (actor.hasTrait("ds_cultivating")) shouldRegister = true; } catch (Exception) { }

                        if (shouldRegister) RegisterAsInhabitant(actor);
                    }
                    catch (Exception) { }   // 单个单位半销毁时不影响其它单位
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning("[维度空间] 自动登记/排斥逻辑失败: " + e.Message);
            }
        }

        /// <summary>维度空间随机事件（每年触发，影响能量与居民失控）</summary>
        private static void ProcessDimensionEvent()
        {
            if (_inhabitants.Count == 0) return;
            float roll = UnityEngine.Random.value;
            if (roll < 0.10f) TriggerEnergySurge();
            else if (roll < 0.22f) TriggerSpaceRift();
            else if (roll < 0.32f) TriggerInvasion();
            // 其余年份空间平静
        }

        /// <summary>能量潮汐：空间能量爆发（正事件）</summary>
        private static void TriggerEnergySurge()
        {
            float surge = _realmLevel * 500f;
            _realmEnergy += surge;
            _energyStable = true;
            DSNotificationManager.NotifyMajor("维度空间·能量潮汐",
                string.Format("空间能量爆发，充盈 {0:F0} 点能量。居民修炼加速恢复满额。", surge));
            DSDebug.Verbose("[GeneCultivation] 维度空间能量潮汐: +" + surge.ToString("F0"));
        }

        /// <summary>空间裂缝：能量流失 + 居民失控（负事件）</summary>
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
            foreach (var inh in _inhabitants)
            {
                Actor a0 = FindActorById(inh.ActorId);
                if (a0 != null && a0.isAlive())
                {
                    if (Code.Core.FxBridge.SpaceTear != null) Code.Core.FxBridge.SpaceTear(a0.current_position, new Color(0.75f, 0.55f, 1f), 10);
                    break;
                }
            }
        }
        catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

        DSNotificationManager.NotifyMajor("维度空间·空间裂缝",
                "空间出现裂缝，能量流失20%，居民失控指数小幅上升。");
            DSDebug.Warning("[GeneCultivation] 维度空间空间裂缝: 能量流失");
        }

        /// <summary>入侵者：空间能量被掠夺（负事件）</summary>
        private static void TriggerInvasion()
        {
            float loss = _realmLevel * 300f;
            _realmEnergy = Mathf.Max(0f, _realmEnergy - loss);
            if (_realmEnergy < _realmLevel * ENERGY_MAINTENANCE) _energyStable = false;
            DSNotificationManager.NotifyMajor("维度空间·入侵者",
                string.Format("虚空生物入侵维度空间，掠夺了 {0:F0} 点能量。", loss));
            DSDebug.Verbose("[GeneCultivation] 维度空间入侵者: -" + loss.ToString("F0"));
        }

        /// <summary>应用维度空间效果到单个单位</summary>
        private static void ApplyDimensionEffects(Actor actor, DimensionInhabitant inhabitant)
        {
            // 1. 修炼加成（额外超能能量；空间能量不足时减半；倍率受主宰调控）
            float accelRatio = _energyStable ? 1f : 0.5f;
            float bonusQi = CultivationData.GetEnergy(actor) * _cultivationBonus * accelRatio * 0.01f;
            if (bonusQi > 0.1f)
            {
                CultivationData.SetEnergy(actor, CultivationData.GetEnergy(actor) + bonusQi);
            }

            // 2. 失控指数自动消解
            float turb = CultivationData.GetTurbulence(actor);
            if (turb > 0f)
            {
                float decay = Mathf.Min(turb, TURBULENCE_DECAY);
                CultivationData.SetTurbulence(actor, turb - decay);
            }

            // 3. 更新居民能量
            inhabitant.Energy = CultivationData.GetEnergy(actor);
        }

        /// <summary>空间升级</summary>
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

            // 全局空间也升级
            _realmLevel = Math.Max(_realmLevel, level + 1);
            _realmSize = Math.Max(_realmSize, size + 20);

            DSNotificationManager.NotifyInfo(string.Format(UILocalization.Get("dim_upgrade_success"), level + 1, size + 20));
            return true;
        }

        /// <summary>能量充能</summary>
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

        /// <summary>创造能量生命体（仅13阶超神级）</summary>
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

            // 获得临时属性加成（持续1年）
            try
            {
                DSReflectionHelper.SafeAddStatusEffect(actor, Code.Core.DSStatusManager.STATUS_ENERGY_LIFEFORM, 60f, true);
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] CreateEnergyLifeform 异常: " + dsEx.Message); }

            DSNotificationManager.NotifyMajor(UILocalization.Get("dim_life_born"),
                string.Format(UILocalization.Get("dim_life_born_macro"), Code.Realm.TitleSuffixManager.GetBaseName(actor)));

            DSHistoryManager.LogEvent("divine", UILocalization.Get("dim_life_born"),
                string.Format(UILocalization.Get("dim_life_born_simple"), Code.Realm.TitleSuffixManager.GetBaseName(actor)), Code.Realm.TitleSuffixManager.GetBaseName(actor));

            return true;
        }

        // ============================================================
        //  公共查询
        // ============================================================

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
        /// <summary>v0.26.125：空间内修炼总倍率（主宰倍率 × 等级收益），UI 只显示这一个数</summary>
        public static float GetTotalCultivationMultiplier() => _cultivationBonus * (1f + Mathf.Max(0, _realmLevel - 1) * 0.2f);

        public static bool IsBanned(long actorId) { return _bannedIds.Contains(actorId); }

        public static bool IsOwner(Actor actor)
        {
            // 世界切换/卸载中 actor 可能非空但内部 data 已销毁，getID() 会 NRE——包 try 兜底，不中断 UI 绘制
            try { return actor != null && actor.getID() == _ownerId; }
            catch { return false; }
        }

        /// <summary>主宰封禁单位（逐出空间并禁止再入）</summary>
        public static bool BanInhabitant(Actor owner, Actor target)
        {
            if (owner == null || target == null) return false;
            if (owner.getID() != _ownerId)
            {
                DSNotificationManager.NotifyInfo("维度空间封禁失败：仅空间主宰可行使此权限");
                return false;
            }
            if (target.getID() == _ownerId)
            {
                DSNotificationManager.NotifyInfo("维度空间封禁失败：不能封禁空间主宰");
                return false;
            }
            if (CultivationData.IsInDimensionSpace(target)) UnregisterInhabitant(target);
            _bannedIds.Add(target.getID());
            DSNotificationManager.NotifyMajor("维度空间·封禁",
                string.Format("{0} 已被空间主宰封禁，驱逐出维度空间。", Code.Realm.TitleSuffixManager.GetBaseName(target)));
            DSDebug.Warning("[GeneCultivation] 主宰封禁: " + target.getName());
            return true;
        }

        /// <summary>主宰解除封禁</summary>
        public static bool UnbanInhabitant(Actor owner, long targetId)
        {
            if (owner == null || owner.getID() != _ownerId) return false;
            _bannedIds.Remove(targetId);
            DSNotificationManager.NotifyInfo("维度空间封禁已解除。");
            return true;
        }

        /// <summary>主宰调控修炼倍率（0.5~3倍）</summary>
        public static bool SetCultivationBonus(Actor owner, float multiplier)
        {
            if (owner == null || owner.getID() != _ownerId) return false;
            _cultivationBonus = Mathf.Clamp(multiplier, 0.5f, 3f);
            DSNotificationManager.NotifyMajor("维度空间·规则调整",
                string.Format("空间主宰将修炼加速调整为 {0:F1} 倍。", _cultivationBonus));
            DSDebug.Warning("[GeneCultivation] 主宰调控修炼倍率: x" + _cultivationBonus.ToString("F1"));
            return true;
        }

        /// <summary>UI便捷：封禁指定居民（宏观面板=主宰操作）</summary>
        public static bool BanSelectedInhabitant(long targetId)
        {
            if (targetId == _ownerId)
            {
                DSNotificationManager.NotifyInfo("维度空间封禁失败：不能封禁空间主宰");
                return false;
            }
            Actor target = FindActorById(targetId);
            if (target == null)
            {
                DSNotificationManager.NotifyInfo("维度空间封禁失败：目标不存在");
                return false;
            }
            if (CultivationData.IsInDimensionSpace(target)) UnregisterInhabitant(target);
            _bannedIds.Add(targetId);
            DSNotificationManager.NotifyMajor("维度空间·封禁",
                string.Format("{0} 已被空间主宰封禁，驱逐出维度空间。", Code.Realm.TitleSuffixManager.GetBaseName(target)));
            DSDebug.Warning("[GeneCultivation] 主宰封禁(UI): " + target.getName());
            return true;
        }

        /// <summary>UI便捷：修炼倍率循环档位（0.5/1/1.5/2/2.5/3）</summary>
        public static void CycleCultivationBonus()
        {
            float[] steps = { 0.5f, 1f, 1.5f, 2f, 2.5f, 3f };
            int idx = System.Array.IndexOf(steps, _cultivationBonus);
            int next = idx < 0 ? 1 : (idx + 1) % steps.Length;
            _cultivationBonus = steps[next];
            DSNotificationManager.NotifyMajor("维度空间·规则调整",
                string.Format("空间主宰将修炼加速调整为 {0:F1} 倍。", _cultivationBonus));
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

        /// <summary>检查单位是否在维度空间中</summary>
        public static bool IsInDimension(Actor actor)
        {
            if (actor == null) return false;
            // 世界切换中 actor 可能半销毁，IsInDimensionSpace 内部读字段 NRE——包 try 兜底
            try { return CultivationData.IsInDimensionSpace(actor); }
            catch { return false; }
        }

        // ============================================================
        //  工具方法
        // ============================================================

        private static Actor FindActorById(long id)
        {
            return Code.Data.ActorLookup.ById(id);
        }
    }
}



