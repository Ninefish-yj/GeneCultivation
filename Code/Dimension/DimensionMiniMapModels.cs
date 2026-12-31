using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    /// <summary>维度空间 v3 轻量沙盒小地图的地形类型（与原版 WorldBox 地形类别口径一致：陆地/草地、水域、林地、岩石/山体、虚空）。</summary>
    public enum DimensionMiniTerrain : byte
    {
        Void = 0,
        Land = 1,
        Water = 2,
        Forest = 3,
        Rock = 4
    }

    /// <summary>小地图上的现役概念地标/事件热点：维度之门、空间锚点、虚空裂隙。</summary>
    public enum DimensionMiniFeature : byte
    {
        None = 0,
        DimensionGate = 1,
        SpaceAnchor = 2,
        VoidRift = 4
    }

    /// <summary>轻量单位 token 的行为状态。</summary>
    public enum DimensionMiniUnitState : int
    {
        Idle = 0,
        Moving = 1,
        Gathering = 2,
        Combat = 3,
        Dead = 4
    }

    /// <summary>晋升状态机阶段（持久化只记 None/Preparing；其余由规则推导）。</summary>
    public enum DimensionPromotionPhase : int
    {
        None = 0,
        Eligible = 1,
        Preparing = 2,
        RitualReady = 3,
        Resolved = 4
    }

    /// <summary>小地图上的轻量单位 token，关联真实 Actor 的唯一 id。</summary>
    [Serializable]
    public class DimensionMiniUnit
    {
        public long ActorId;
        public int X;
        public int Y;
        public int Hp = 100;
        public int MaxHp = 100;
        public int Energy = 0;
        public int State = (int)DimensionMiniUnitState.Idle;
        public int TargetX = -1;
        public int TargetY = -1;
        public int MoveCooldown = 0;
        public int CarryEnergy = 0;
        public int BornTick = 0;
        public int LastMainX = -1;
        public int LastMainY = -1;
    }

    /// <summary>
    /// 每个次级维度空间自带的轻量网格小地图（自管 tile 数据；不占用、不扩容原版 WorldBox 地图）。
    /// 持久化随 meta.json schema v3 一起写入，字段只增不删。
    /// </summary>
    [Serializable]
    public class DimensionSpaceMap
    {
        public int MapVersion = 2;
        public int Seed;
        public int Width;
        public int Height;
        public byte[] Terrain = new byte[0];
        public byte[] Feature = new byte[0];
        /// <summary>每格可归仓为「空间能量」的蕴含量（0~100），由原版地形类别决定，不设独立能源点。</summary>
        public byte[] EnergyYield = new byte[0];
        /// <summary>维度之门（主世界↔空间进出点）在小地图上的坐标。</summary>
        public int PortalX;
        public int PortalY;
        /// <summary>空间锚点（稳定节点/归仓点）在小地图上的坐标。</summary>
        public int AnchorX;
        public int AnchorY;
        public int ExpansionEpoch = 0;
        public int LastTick = 0;
        public int StoredEnergy = 0;
        public int TotalEnergyGathered = 0;
        public int TotalEnergyDeposited = 0;
        public int EventX = 0;
        public int EventY = 0;
        public int LastEventType = 0;
        public int LastEventTick = 0;
        public List<DimensionMiniUnit> Units = new List<DimensionMiniUnit>();

        public bool HasUsableGrid()
        {
            if (Width <= 0 || Height <= 0) return false;
            int n = Width * Height;
            return Terrain != null && Feature != null && EnergyYield != null
                && Terrain.Length == n && Feature.Length == n && EnergyYield.Length == n;
        }
    }

    /// <summary>单次小地图 tick 的轻量统计（纯逻辑返回，便于测试与通知）。</summary>
    public struct DimensionMiniTickResult
    {
        public int DeadUnits;
        public int EnergyGathered;
        public int EnergyDeposited;
        public int EnergyRegenerated;
    }
}
