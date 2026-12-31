using System;
using System.IO;
using System.Collections.Generic;
using Code.Core;
using Code.Data;

namespace Code.Dimension
{
    /// <summary>
    /// 维度空间 v2 持久化（部分类）：meta.json schema v2（world + spaces）、旧 v1 单空间迁移与字段归一化。
    /// 字段只增不删：旧档缺字段按默认值归一化；迁移写回 v2 后不再触发迁移（幂等）。
    /// </summary>
    public static partial class DimensionRealmManager
    {
        [Serializable]
        private class DimensionMetaFile
        {
            // v2
            public int SchemaVersion = 0;
            public WorldDimensionMeta World = null;
            public List<UnitDimensionSpace> Spaces = null;
            // v1（只读迁移用，v2 不再写这些字段；默认值仅用于反序列化与消除未赋值警告）
            public int Level = 0;
            public float Energy = 0f;
            public int Size = 0;
            public long OwnerId = 0;
            public string OwnerName = null;
            public List<long> Banned = null;
            public List<long> Members = null;
            public float Bonus = 0f;
            public int UnstableYears = 0;
            public int LastEventYear = 0;
            public int LastTideYear = 0;
            public int PendingEventType = 0;
            public int PendingEventYear = 0;
            public float PendingEventX = 0f;
            public float PendingEventY = 0f;
        }

        // ===================== 载入 / 保存 =====================

        public static void LoadMetaFromDisk()
        {
            try
            {
                string path = DimensionWorldManager.MetaFilePath;
                if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
                string json = File.ReadAllText(path);
                Newtonsoft.Json.Linq.JObject root = Newtonsoft.Json.Linq.JObject.Parse(json);
                MigrateLegacyMiniMapJson(root);
                var file = root.ToObject<DimensionMetaFile>();
                if (file == null) return;

                if (file.SchemaVersion >= DimensionRealmRules.SchemaVersion)
                {
                    LoadCurrent(file);
                }
                else if (file.SchemaVersion == 3)
                {
                    LoadV3LegacyAndMigrate(file);
                }
                else if (file.SchemaVersion == 2)
                {
                    LoadV2(file);
                    MigrateV2ToV4OnLoad();
                }
                else
                {
                    bool hasV1 = file.Level > 0 || file.OwnerId > 0 || file.Energy > 0f || file.Size > 0 || file.Bonus > 0f
                        || (file.Members != null && file.Members.Count > 0) || (file.Banned != null && file.Banned.Count > 0);
                    if (hasV1) MigrateV1OnLoad(file, path);
                }

                // 读档解析并落盘每个空间的主人主超能 id（源头写入，无 UI 懒查兜底），随后持久化回写。
                ResolveOwnerAbilityIdsOnLoad();
                SaveMetaToDisk();

                DSDebug.Verbose($"[维度空间] v4 元数据已载入: 空间 {_spaces.Count} 处 · 天幕 {_world.VeilIntegrity:F0}");
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
        }

        /// <summary>
        /// 旧 v3 虚拟小地图 JSON 字段兼容：只重命名旧字段（保留坐标/能量/累计值），虚拟地形字节会在
        /// LoadV3LegacyAndMigrate 中并入空间钱包并整体清空，v4 不再读取小地图网格。
        /// </summary>
        private static void MigrateLegacyMiniMapJson(Newtonsoft.Json.Linq.JObject pRoot)
        {
            if (pRoot == null) return;
            Newtonsoft.Json.Linq.JArray spaces = pRoot["Spaces"] as Newtonsoft.Json.Linq.JArray;
            if (spaces == null) return;
            for (int i = 0; i < spaces.Count; i++)
            {
                Newtonsoft.Json.Linq.JObject space = spaces[i] as Newtonsoft.Json.Linq.JObject;
                if (space == null) continue;
                Newtonsoft.Json.Linq.JObject map = space["Map"] as Newtonsoft.Json.Linq.JObject;
                if (map == null) continue;
                RenameLegacyMapProp(map, "GateX", "PortalX");
                RenameLegacyMapProp(map, "GateY", "PortalY");
                RenameLegacyMapProp(map, "CoreX", "AnchorX");
                RenameLegacyMapProp(map, "CoreY", "AnchorY");
                RenameLegacyMapProp(map, "Resource", "EnergyYield");
                RenameLegacyMapProp(map, "StoredResources", "StoredEnergy");
                RenameLegacyMapProp(map, "TotalGathered", "TotalEnergyGathered");
                RenameLegacyMapProp(map, "TotalDeposited", "TotalEnergyDeposited");
                Newtonsoft.Json.Linq.JArray units = map["Units"] as Newtonsoft.Json.Linq.JArray;
                if (units != null)
                {
                    for (int u = 0; u < units.Count; u++)
                    {
                        Newtonsoft.Json.Linq.JObject unit = units[u] as Newtonsoft.Json.Linq.JObject;
                        if (unit != null) RenameLegacyMapProp(unit, "CarryResource", "CarryEnergy");
                    }
                }
                map.Remove("Buildings");
            }
        }

        private static void RenameLegacyMapProp(Newtonsoft.Json.Linq.JObject pObj, string pLegacy, string pCurrent)
        {
            if (pObj == null || !pObj.ContainsKey(pLegacy)) return;
            if (!pObj.ContainsKey(pCurrent)) pObj[pCurrent] = pObj[pLegacy];
            pObj.Remove(pLegacy);
        }

        private static void LoadV2(DimensionMetaFile pFile)
        {
            _spaces.Clear();
            _world = NormalizeWorld(pFile.World);
            if (pFile.Spaces != null)
            {
                for (int i = 0; i < pFile.Spaces.Count; i++)
                {
                    UnitDimensionSpace s = NormalizeSpace(pFile.Spaces[i]);
                    if (s == null || s.OwnerId <= 0) continue;
                    _spaces[s.OwnerId] = s;
                }
            }
        }

        /// <summary>v4 当前 schema：直接读取空间与真实区域（Region）；旧 Map 字段若仍残留必须迁移清空。</summary>
        private static void LoadCurrent(DimensionMetaFile pFile)
        {
            _spaces.Clear();
            _world = NormalizeWorld(pFile.World);
            if (pFile.Spaces != null)
            {
                for (int i = 0; i < pFile.Spaces.Count; i++)
                {
                    UnitDimensionSpace s = NormalizeSpace(pFile.Spaces[i]);
                    if (s == null || s.OwnerId <= 0) continue;
                    if (s.Map != null) DimensionRealMapRules.MigrateLegacyMiniMap(s);
                    _spaces[s.OwnerId] = s;
                }
            }
        }

        /// <summary>v3 → v4：虚拟小地图并入空间能量钱包后清空，保留全部 v2/v3 数值与晋升状态；真实区域在运行时由 LayoutWorld 分配。</summary>
        private static void LoadV3LegacyAndMigrate(DimensionMetaFile pFile)
        {
            LoadV2(pFile);
            var snapshot = new List<UnitDimensionSpace>(_spaces.Values);
            for (int i = 0; i < snapshot.Count; i++)
            {
                UnitDimensionSpace s = snapshot[i];
                DimensionRealMapRules.MigrateLegacyMiniMap(s);
                s.Region = null;
            }
            SaveMetaToDisk();
            DSDebug.Verbose($"[维度空间] 旧 v3 虚拟小地图已迁移到 v4 真实地图区域: {_spaces.Count} 处（数值与晋升状态保留）");
        }

        /// <summary>旧 v2 数值空间 → v4：保留全部 v2 字段，旧档已达标阶段标记 LegacyStageGranted，不降级、不补当阶仪式。</summary>
        private static void MigrateV2ToV4OnLoad()
        {
            var snapshot = new List<UnitDimensionSpace>(_spaces.Values);
            for (int i = 0; i < snapshot.Count; i++)
            {
                UnitDimensionSpace s = snapshot[i];
                s.Map = null;
                s.Region = null;
                s.PromotionPhase = (int)DimensionPromotionPhase.None;
                s.PromotionTargetStage = 0;
                s.PromotionPreparedYear = 0;
                s.PromotionLockedEnergy = 0;
                s.PromotionCooldownUntilYear = 0;
                s.LegacyStageGranted = true;
            }
            // 立刻写回 v4，后续读取不再触发 v2 迁移（幂等）。
            SaveMetaToDisk();
            DSDebug.Verbose($"[维度空间] 旧 v2 空间已迁移到 v4 真实地图区域: {_spaces.Count} 处（旧阶段保留）");
        }

        /// <summary>
        /// 读档后逐空间直接落盘 OwnerAbilityId（源头写入，无 UI 懒查兜底）：
        /// 主人存活 → 写入当前合法主超能 id（无则当场唤醒补齐）；主人已死/无主遗迹 → 沿用存档原主人合法 id；
        /// 两者都拿不到合法 id 属于旧档源头损坏，显式报错并抛异常，不写占位/不静默留空。
        /// </summary>
        private static void ResolveOwnerAbilityIdsOnLoad()
        {
            foreach (UnitDimensionSpace s in _spaces.Values)
            {
                Actor owner = ActorLookup.ById(s.OwnerId);
                if (owner != null && owner.isAlive())
                {
                    RefreshOwnerAbility(s, owner);
                    continue;
                }
                if (string.IsNullOrEmpty(s.OwnerAbilityId) || !Code.Realm.AbilityCodex.AbilityIconDb.Has(s.OwnerAbilityId))
                {
                    DSDebug.Error("[DimensionRealm] 旧档空间 " + s.OwnerId + " 主人已陨落/无主遗迹，且存档缺失合法 OwnerAbilityId");
                    throw new InvalidOperationException("旧档空间缺少合法 OwnerAbilityId: owner=" + s.OwnerId);
                }
            }
        }

        private static WorldDimensionMeta NormalizeWorld(WorldDimensionMeta pWorld)
        {
            var w = pWorld ?? new WorldDimensionMeta();
            if (float.IsNaN(w.VeilIntegrity) || w.VeilIntegrity < 0f) w.VeilIntegrity = 0f;
            if (w.VeilIntegrity > DimensionRealmRules.VeilMax) w.VeilIntegrity = DimensionRealmRules.VeilMax;
            if (w.MainRegion != null && !w.MainRegion.IsValid) w.MainRegion = null;
            if (w.CanvasZonesX < 0) w.CanvasZonesX = 0;
            if (w.CanvasZonesY < 0) w.CanvasZonesY = 0;
            return w;
        }

        private static UnitDimensionSpace NormalizeSpace(UnitDimensionSpace pSpace)
        {
            if (pSpace == null) return null;
            if (pSpace.OwnerId <= 0) return null;
            if (pSpace.Stage < (int)DimensionSpaceStage.Embryo || pSpace.Stage > (int)DimensionSpaceStage.Solidified)
                pSpace.Stage = (int)DimensionSpaceStage.Embryo;
            if (pSpace.Level < 1) pSpace.Level = 1;
            if (float.IsNaN(pSpace.Energy) || pSpace.Energy < 0f) pSpace.Energy = 0f;
            pSpace.BaseBonus = DimensionRealmRules.ClampBonus(pSpace.BaseBonus <= 0f ? 1f : pSpace.BaseBonus);
            pSpace.Size = Math.Max(pSpace.Size, DimensionRealmRules.SizeForLevel(pSpace.StageEnum, pSpace.Level));
            if (pSpace.UnstableYears < 0) pSpace.UnstableYears = 0;
            pSpace.Stable = pSpace.UnstableYears <= 0;
            if (pSpace.HeirlessYears < 0) pSpace.HeirlessYears = 0;
            if (pSpace.HeirlessYears > DimensionRealmRules.HeirlessRuinYears) pSpace.HeirlessYears = DimensionRealmRules.HeirlessRuinYears;
            int pe = pSpace.PendingEventType;
            if (pe != (int)DimensionPendingEvent.SpaceRift && pe != (int)DimensionPendingEvent.VoidInvasion) pSpace.PendingEventType = 0;
            if (pSpace.OwnerName == null) pSpace.OwnerName = "";
            if (pSpace.Region != null && !pSpace.Region.IsValid) pSpace.Region = null;
            pSpace.Residents = CleanIdList(pSpace.Residents, pSpace.OwnerId);
            pSpace.Banned = CleanIdList(pSpace.Banned, pSpace.OwnerId);
            // v3 晋升字段归一化（旧档缺省按未准备处理）
            if (pSpace.PromotionPhase < 0 || pSpace.PromotionPhase > (int)DimensionPromotionPhase.Resolved)
                pSpace.PromotionPhase = (int)DimensionPromotionPhase.None;
            if (pSpace.PromotionLockedEnergy < 0) pSpace.PromotionLockedEnergy = 0;
            if (pSpace.PromotionCooldownUntilYear < 0) pSpace.PromotionCooldownUntilYear = 0;
            if (pSpace.PromotionPhase != (int)DimensionPromotionPhase.Preparing)
            {
                pSpace.PromotionTargetStage = 0;
                pSpace.PromotionPreparedYear = 0;
                pSpace.PromotionLockedEnergy = 0;
            }
            return pSpace;
        }

        private static List<long> CleanIdList(List<long> pList, long pOwnerId)
        {
            var result = new List<long>();
            if (pList == null) return result;
            for (int i = 0; i < pList.Count; i++)
            {
                long id = pList[i];
                if (id > 0 && id != pOwnerId && !result.Contains(id)) result.Add(id);
            }
            return result;
        }

        /// <summary>
        /// 旧 v1 单空间 meta 迁移：归原主人（在世且 ≥11 阶），否则归世界内阶位最高的 11 阶+ 存活者，无则不保留。
        /// 迁移后立刻按 v2 写回，之后读到的都是 SchemaVersion=2，幂等。
        /// </summary>
        private static void MigrateV1OnLoad(DimensionMetaFile pFile, string pPath)
        {
            var snapshot = new DimensionV1Snapshot
            {
                Level = pFile.Level,
                Energy = pFile.Energy,
                Size = pFile.Size,
                OwnerId = pFile.OwnerId,
                OwnerName = pFile.OwnerName ?? "",
                Banned = pFile.Banned,
                Members = pFile.Members,
                Bonus = pFile.Bonus,
                UnstableYears = pFile.UnstableYears,
                LastEventYear = pFile.LastEventYear,
                LastTideYear = pFile.LastTideYear,
                PendingEventType = pFile.PendingEventType,
                PendingEventYear = pFile.PendingEventYear,
                PendingEventX = pFile.PendingEventX,
                PendingEventY = pFile.PendingEventY
            };

            var candidates = new List<DimensionActorInfo>();
            int year = GetCurrentYear();
            try
            {
                if (WorldSafe.TryGetAliveUnits(out var units))
                {
                    for (int i = 0; i < units.Count; i++)
                    {
                        Actor a = units[i];
                        if (a == null || !a.isAlive()) continue;
                        int tier = CultivationData.GetRealmTier(a);
                        if (tier < 11) continue;
                        candidates.Add(new DimensionActorInfo(a.getID(), tier, CultivationData.GetEnergy(a)));
                        // v1 成员全部并入迁移空间：旧版成员名单字段可能为空，实际在域名单以 ds_dim_space_active 标记为准。
                        if (CultivationData.IsInDimensionSpace(a))
                        {
                            if (snapshot.Members == null) snapshot.Members = new List<long>();
                            if (!snapshot.Members.Contains(a.getID())) snapshot.Members.Add(a.getID());
                        }
                    }
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }

            long ownerId = DimensionRealmRules.PickMigrationOwner(snapshot.OwnerId, candidates);
            bool anyMemberFlag = false;
            for (int i = 0; i < candidates.Count; i++)
            {
                if (snapshot.Members != null && snapshot.Members.Contains(candidates[i].Id)) { anyMemberFlag = true; break; }
            }

            _spaces.Clear();
            _world = new WorldDimensionMeta();
            if (ownerId > 0)
            {
                DimensionActorInfo ownerInfo = new DimensionActorInfo(ownerId, 0, 0f);
                for (int i = 0; i < candidates.Count; i++)
                {
                    if (candidates[i].Id == ownerId) { ownerInfo = candidates[i]; break; }
                }
                Actor ownerActor = ActorLookup.ById(ownerId);
                if (ownerActor == null || !ownerActor.isAlive())
                    throw new InvalidOperationException("MigrateV1OnLoad: 迁移主人单位不存在或已陨落 owner=" + ownerId);
                string ownerAbilityId = EnsureOwnerAbilityId(ownerActor);
                UnitDimensionSpace migrated = DimensionSpaceMigration.MigrateV1(snapshot, ownerInfo, year, ownerAbilityId);
                migrated.OwnerName = Code.Realm.TitleSuffixManager.GetBaseName(ownerActor);
                if (!anyMemberFlag) migrated.Residents.Clear();
                migrated.LegacyStageGranted = true;
                _spaces[ownerId] = migrated;
                DSDebug.Verbose($"[维度空间] 旧 v1 单空间已迁移给 {migrated.OwnerName}（{migrated.StageEnum} Lv.{migrated.Level}）");
            }
            else
            {
                DSDebug.Verbose("[维度空间] 旧 v1 单空间无 ≥11 阶存活者可归属，已按规则不再保留");
            }
            SaveMetaToDisk();
        }

        public static void SaveMetaToDisk()
        {
            try
            {
                string path = DimensionWorldManager.MetaFilePath;
                if (string.IsNullOrEmpty(path)) return;
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                var keys = new List<long>(_spaces.Keys);
                keys.Sort();
                var list = new List<UnitDimensionSpace>(keys.Count);
                for (int i = 0; i < keys.Count; i++) list.Add(_spaces[keys[i]]);
                var file = new DimensionMetaFile
                {
                    SchemaVersion = DimensionRealmRules.SchemaVersion,
                    World = _world ?? new WorldDimensionMeta(),
                    Spaces = list
                };
                AtomicFile.WriteAllText(path, Newtonsoft.Json.JsonConvert.SerializeObject(file, Newtonsoft.Json.Formatting.Indented));
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
        }
    }
}
