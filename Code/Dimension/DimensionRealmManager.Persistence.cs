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
                var file = Newtonsoft.Json.JsonConvert.DeserializeObject<DimensionMetaFile>(json);
                if (file == null) return;

                if (file.SchemaVersion >= DimensionRealmRules.SchemaVersion)
                {
                    LoadV2(file);
                }
                else
                {
                    bool hasV1 = file.Level > 0 || file.OwnerId > 0 || file.Energy > 0f || file.Size > 0 || file.Bonus > 0f
                        || (file.Members != null && file.Members.Count > 0) || (file.Banned != null && file.Banned.Count > 0);
                    if (hasV1) MigrateV1OnLoad(file, path);
                }

                DSDebug.Verbose($"[维度空间] v2 元数据已载入: 空间 {_spaces.Count} 处 · 天幕 {_world.VeilIntegrity:F0}");
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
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

        private static WorldDimensionMeta NormalizeWorld(WorldDimensionMeta pWorld)
        {
            var w = pWorld ?? new WorldDimensionMeta();
            if (float.IsNaN(w.VeilIntegrity) || w.VeilIntegrity < 0f) w.VeilIntegrity = 0f;
            if (w.VeilIntegrity > DimensionRealmRules.VeilMax) w.VeilIntegrity = DimensionRealmRules.VeilMax;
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
            pSpace.Residents = CleanIdList(pSpace.Residents, pSpace.OwnerId);
            pSpace.Banned = CleanIdList(pSpace.Banned, pSpace.OwnerId);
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
                UnitDimensionSpace migrated = DimensionSpaceMigration.MigrateV1(snapshot, ownerInfo, year);
                Actor ownerActor = ActorLookup.ById(ownerId);
                if (ownerActor != null) migrated.OwnerName = Code.Realm.TitleSuffixManager.GetBaseName(ownerActor);
                if (!anyMemberFlag) migrated.Residents.Clear();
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
                File.WriteAllText(path, Newtonsoft.Json.JsonConvert.SerializeObject(file, Newtonsoft.Json.Formatting.Indented));
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
        }
    }
}
