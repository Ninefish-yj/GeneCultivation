using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    /// <summary>
    /// 一份次级维度空间（每个 11 阶+ 开辟者各持一份）。
    /// 世界主维度空间只做容器与天幕维护，不再有全局唯一主宰 / 全局钱包。
    /// </summary>
    [Serializable]
    public class UnitDimensionSpace
    {
        public long OwnerId = -1;
        public string OwnerName = "";
        /// <summary>
        /// 空间主人（开辟者）的主超能 id（如 "sprite_037"，来自 AbilityCodexIdentity.GetId）。
        /// 星盘节点/详情页的图标 = 该超能对应的「维度空间图标」ui/dimension_icons/&lt;id&gt;。
        /// 持久化保存，主人陨落/无主遗迹时仍沿用原主人的超能 id；为空时兜底 ui/ds_dimension_space。
        /// </summary>
        public string OwnerAbilityId = "";
        /// <summary>(int)DimensionSpaceStage：1 雏形 / 2 投影 / 3 固化。</summary>
        public int Stage = (int)DimensionSpaceStage.Embryo;
        public int Level = 1;
        public int Size = DimensionRealmRules.EmbryoBaseSize;
        public float Energy = 0f;
        public bool Stable = true;
        public float BaseBonus = 1.0f;
        /// <summary>非主人居民 id 列表；空间之主由 OwnerId 表示，不在此列。</summary>
        public List<long> Residents = new List<long>();
        public List<long> Banned = new List<long>();

        // 年度调度与事件（旧档缺失按 0/None 归一化）
        public int UnstableYears = 0;
        public int LastEventYear = 0;
        public int LastTideYear = 0;
        public int PendingEventType = 0;
        public int PendingEventYear = 0;
        public float PendingEventX = 0f;
        public float PendingEventY = 0f;

        /// <summary>固化小世界主人陨落且无继承人时，剩余苦撑年数（>0 即「无主遗迹」状态）。</summary>
        public int HeirlessYears = 0;
        public int OpenedYear = 0;

        public DimensionSpaceStage StageEnum
        {
            get { return (DimensionSpaceStage)Stage; }
            set { Stage = (int)value; }
        }

        public bool IsHeirlessRuin => HeirlessYears > 0;
    }

    /// <summary>世界主维度空间文档层状态（随存档、世界级、无主）。</summary>
    [Serializable]
    public class WorldDimensionMeta
    {
        /// <summary>天幕壁障稳定度 0~100；低于 30 为「天幕稀薄」，所有空间维持费 +25%。</summary>
        public float VeilIntegrity = DimensionRealmRules.VeilMax;
        public bool VeilThinNotified = false;
        public int LastWorldEventYear = 0;
    }

    /// <summary>维度空间窗口展示用的居民快照。</summary>
    public class DimensionInhabitant
    {
        public long ActorId;
        public string ActorName;
        public int RealmTier;
        public float Energy;
        public bool IsOwner;
    }

    /// <summary>旧 v1 单空间 meta 的数据快照（仅供迁移，不再写入）。</summary>
    public class DimensionV1Snapshot
    {
        public int Level = 1;
        public float Energy = 0f;
        public int Size = 0;
        public long OwnerId = -1;
        public string OwnerName = "";
        public List<long> Banned;
        public List<long> Members;
        public float Bonus = 1f;
        public int UnstableYears = 0;
        public int LastEventYear = 0;
        public int LastTideYear = 0;
        public int PendingEventType = 0;
        public int PendingEventYear = 0;
        public float PendingEventX = 0f;
        public float PendingEventY = 0f;
    }

    /// <summary>
    /// 旧 v1 单空间 → v2 次级空间的纯迁移逻辑（无 Unity 依赖，可单测）。
    /// 幂等性由存储层保证：v2 文件带 SchemaVersion=2，读完不再触发迁移；字段只增不删。
    /// </summary>
    public static class DimensionSpaceMigration
    {
        /// <summary>把旧 v1 快照迁成归属 owner 的一份次级空间；owner 的阶位决定阶段，等级/能量/倍率/封禁/居民全部保留。</summary>
        public static UnitDimensionSpace MigrateV1(DimensionV1Snapshot pV1, DimensionActorInfo pOwner, int pCurrentYear = 0)
        {
            var space = new UnitDimensionSpace();
            if (pV1 == null) return space;

            DimensionSpaceStage stage = DimensionRealmRules.StageForTier(pOwner.Tier);
            if (stage == DimensionSpaceStage.None) stage = DimensionSpaceStage.Embryo;
            int level = pV1.Level < 1 ? 1 : pV1.Level;

            space.OwnerId = pOwner.Id;
            space.OwnerName = "";
            space.OwnerAbilityId = "";
            space.StageEnum = stage;
            space.Level = level;
            space.Energy = pV1.Energy < 0f ? 0f : pV1.Energy;
            space.Size = Math.Max(pV1.Size, DimensionRealmRules.SizeForLevel(stage, level));
            space.BaseBonus = DimensionRealmRules.ClampBonus(pV1.Bonus <= 0f ? 1f : pV1.Bonus);
            space.UnstableYears = pV1.UnstableYears < 0 ? 0 : pV1.UnstableYears;
            space.Stable = space.UnstableYears <= 0;
            space.LastEventYear = pV1.LastEventYear;
            space.LastTideYear = pV1.LastTideYear;
            int pe = pV1.PendingEventType;
            space.PendingEventType = (pe == (int)DimensionPendingEvent.SpaceRift || pe == (int)DimensionPendingEvent.VoidInvasion) ? pe : 0;
            space.PendingEventYear = pV1.PendingEventYear;
            space.PendingEventX = pV1.PendingEventX;
            space.PendingEventY = pV1.PendingEventY;
            space.HeirlessYears = 0;
            space.OpenedYear = pCurrentYear;

            if (pV1.Banned != null)
            {
                for (int i = 0; i < pV1.Banned.Count; i++)
                {
                    long id = pV1.Banned[i];
                    if (id > 0 && id != space.OwnerId && !space.Banned.Contains(id)) space.Banned.Add(id);
                }
            }
            if (pV1.Members != null)
            {
                for (int i = 0; i < pV1.Members.Count; i++)
                {
                    long id = pV1.Members[i];
                    if (id > 0 && id != space.OwnerId && !space.Banned.Contains(id) && !space.Residents.Contains(id)) space.Residents.Add(id);
                }
            }
            return space;
        }
    }
}