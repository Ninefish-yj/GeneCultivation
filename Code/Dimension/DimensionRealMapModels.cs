using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    /// <summary>真实地图上的地形类别（与 SavedMap 的原版 tile id 一一映射，由地形板提供 id）。</summary>
    public enum DimensionRegionTerrain : byte
    {
        Void = 0,
        Land = 1,
        Water = 2,
        Forest = 3,
        Rock = 4
    }

    /// <summary>真实地图上的半开矩形（tile 坐标，[X, X+Width) × [Y, Y+Height)）。</summary>
    [Serializable]
    public class DimensionMapRect
    {
        public int X;
        public int Y;
        public int Width;
        public int Height;

        public DimensionMapRect() { }
        public DimensionMapRect(int pX, int pY, int pWidth, int pHeight)
        {
            X = pX; Y = pY; Width = pWidth; Height = pHeight;
        }

        public int Right => X + Width;
        public int Bottom => Y + Height;
        public bool IsValid => Width > 0 && Height > 0 && X >= 0 && Y >= 0;

        public bool Contains(int pX, int pY)
        {
            return pX >= X && pY >= Y && pX < Right && pY < Bottom;
        }

        public bool Intersects(DimensionMapRect pOther)
        {
            if (pOther == null) return false;
            return X < pOther.Right && Right > pOther.X && Y < pOther.Bottom && Bottom > pOther.Y;
        }

        public DimensionMapRect Clone() { return new DimensionMapRect(X, Y, Width, Height); }
    }

    /// <summary>
    /// 一个维度空间在扩大的唯一真实地图上占据的矩形区域。
    /// Height 在开辟时确定为该空间的专属横向巷道高度，扩张只向右延伸 Width，保证永远不会与其它空间/主世界重叠。
    /// Gate / Anchor 为绝对 tile 坐标（维度之门、空间锚点落在真实地形上）。
    /// </summary>
    [Serializable]
    public class DimensionSpaceRegion
    {
        public int LayoutVersion = 1;
        public int X;
        public int Y;
        public int Width;
        public int Height;
        public int GateX;
        public int GateY;
        public int AnchorX;
        public int AnchorY;
        public int TerrainSeed;
        public int TerrainVersion = 1;
        public bool Carved;

        public bool IsValid => Width > 0 && Height > 0 && X >= 0 && Y >= 0;

        public DimensionMapRect ToRect() { return new DimensionMapRect(X, Y, Width, Height); }

        public bool Contains(int pX, int pY)
        {
            return pX >= X && pY >= Y && pX < X + Width && pY < Y + Height;
        }

        public DimensionSpaceRegion Clone()
        {
            return new DimensionSpaceRegion
            {
                LayoutVersion = LayoutVersion, X = X, Y = Y, Width = Width, Height = Height,
                GateX = GateX, GateY = GateY, AnchorX = AnchorX, AnchorY = AnchorY,
                TerrainSeed = TerrainSeed, TerrainVersion = TerrainVersion, Carved = Carved
            };
        }
    }

    /// <summary>WorldBox 0.51.2 原版 TileLibrary 中真实存在的地形 id（纯逻辑校验口径）。</summary>
    public static class DimensionVanillaTileIds
    {
        public static readonly string[] Known =
        {
            "deep_ocean", "close_ocean", "shallow_waters", "sand", "soil_low", "soil_high",
            "hills", "mountains", "summit", "ice", "frozen_low", "frozen_high",
            "snow_sand", "snow_hills", "snow_block", "snow_summit", "lava0", "grey_goo",
            "border_pit", "border_water", "border_water_runup",
            "pit_deep_ocean", "pit_close_ocean", "pit_shallow_waters"
        };

        public static bool IsKnown(string pId)
        {
            for (int i = 0; i < Known.Length; i++)
                if (Known[i] == pId) return true;
            return false;
        }
    }

    /// <summary>纯逻辑的地形 tile id 板（运行时由 AssetManager 解析，单测传入固定值）。</summary>
    [Serializable]
    public class DimensionTerrainPalette
    {
        public const string DefaultVoidTileId = "summit";   // 原版 block=true 阻挡地形，作真实虚空隔离带
        public const string DefaultLandTileId = "soil_low";
        public const string DefaultWaterTileId = "shallow_waters";
        public const string DefaultForestTileId = "hills";   // 原版可达地形，不依赖不存在的 forest_low
        public const string DefaultRockTileId = "mountains"; // 原版山体，block=true

        public static readonly string[] RequiredTileIds =
        {
            DefaultVoidTileId, DefaultLandTileId, DefaultWaterTileId, DefaultForestTileId, DefaultRockTileId
        };

        public string VoidTileId = DefaultVoidTileId;
        public string LandTileId = DefaultLandTileId;
        public string WaterTileId = DefaultWaterTileId;
        public string ForestTileId = DefaultForestTileId;
        public string RockTileId = DefaultRockTileId;

        public string TileIdFor(DimensionRegionTerrain pTerrain)
        {
            switch (pTerrain)
            {
                case DimensionRegionTerrain.Void: return VoidTileId;
                case DimensionRegionTerrain.Land: return LandTileId;
                case DimensionRegionTerrain.Water: return WaterTileId;
                case DimensionRegionTerrain.Forest: return ForestTileId;
                case DimensionRegionTerrain.Rock: return RockTileId;
                default: throw new ArgumentOutOfRangeException(nameof(pTerrain));
            }
        }

        public DimensionRegionTerrain TerrainFor(string pTileId, string pVoidTileId)
        {
            if (pTileId == pVoidTileId) return DimensionRegionTerrain.Void;
            if (pTileId == WaterTileId) return DimensionRegionTerrain.Water;
            if (pTileId == ForestTileId) return DimensionRegionTerrain.Forest;
            if (pTileId == RockTileId) return DimensionRegionTerrain.Rock;
            if (pTileId == LandTileId) return DimensionRegionTerrain.Land;
            throw new ArgumentException("未登记的维度地形: " + pTileId, nameof(pTileId));
        }
    }

    /// <summary>SavedMap 的 RLE 地形快照（纯逻辑，可由运行时适配器双向转换）。</summary>
    [Serializable]
    public class DimensionRleTerrainMap
    {
        /// <summary>SavedMap.width/height：zone 数（每 zone 64 tile）。</summary>
        public int ZonesX;
        public int ZonesY;
        public List<string> TileIds = new List<string>();
        /// <summary>每行一段或多段 RLE：TileArray[y][run] 是 TileIds 下标，TileAmounts[y][run] 是该段 tile 数。</summary>
        public int[][] TileArray = new int[0][];
        public int[][] TileAmounts = new int[0][];

        public int WidthTiles => ZonesX * 64;
        public int HeightTiles => ZonesY * 64;
    }

    /// <summary>一次扩图/开辟的纯逻辑结果：新地图、需保留的平铺索引重映射（fire/frozen/conway）。</summary>
    public class DimensionMapExpansionPlan
    {
        public DimensionRleTerrainMap NewMap;
        public int OldWidthTiles;
        public int OldHeightTiles;
        public int NewWidthTiles;
        public int NewHeightTiles;
        /// <summary>旧平铺索引 → 新平铺索引（按旧行主序）；仅主世界旧区域内的 tile 有效。</summary>
        public int[] OldFlatToNewFlat;
    }

    /// <summary>把 runtime 构造的新 SavedMap 地形元数据回传给调用方。</summary>
    public struct DimensionMapCanvasSnapshot
    {
        public int WidthZones;
        public int HeightZones;
        public int MainWidthTiles;
        public int MainHeightTiles;
    }
}
