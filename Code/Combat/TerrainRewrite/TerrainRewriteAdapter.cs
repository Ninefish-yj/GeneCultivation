using System;

namespace Code.Combat.TerrainRewrite
{
    /// <summary>单格地形改写前的原样快照：主类型 / 表层 / 烧灼阶段 / 热量，供运行时还原。</summary>
    internal struct TileSnapshot
    {
        public TileType Main;
        public TopTileType Top;
        public int BurnedStages;
        public int Heat;
    }

    /// <summary>
    /// 地形改写运行时 ↔ WorldBox 地形 API 的适配层：读快照、按用途改写、按快照还原。
    /// 只有地块真的发生变化才返回 true，由运行时决定是否记快照；原版调用异常直接抛出，由测试/开发期暴露。
    /// </summary>
    internal static class TerrainRewriteAdapter
    {
        /// <summary>读当前地块快照；tile / 类型为空或非 TileType 返回 false。</summary>
        internal static bool TryRead(WorldTile pTile, out TileSnapshot pSnap)
        {
            pSnap = default(TileSnapshot);
            if (pTile == null || pTile.Type == null) return false;
            TileType main = pTile.Type as TileType;
            if (main == null) return false;
            pSnap.Main = main;
            pSnap.Top = pTile.top_type;
            pSnap.BurnedStages = pTile.burned_stages;
            pSnap.Heat = pTile.heat;
            return true;
        }

        /// <summary>
        /// 按用途改写地块。返回是否真的改了（主类型 / 表层 / 烧灼 / 热量任一真变才算）。
        /// pCurState 为纯逻辑状态上下文（预留，便于以后按状态门控；当前判定以地块真实类型为准）。
        /// </summary>
        internal static bool Apply(WorldTile pTile, TerrainRewriteKind pKind, TerrainCellState? pCurState)
        {
            if (pTile == null || pTile.Type == null) return false;
            TileSnapshot before;
            if (!TryRead(pTile, out before)) return false;

            bool changed;
            switch (pKind)
            {
                case TerrainRewriteKind.Scorch: changed = ApplyScorch(pTile, before); break;
                case TerrainRewriteKind.Lava: changed = ApplyLava(pTile); break;
                case TerrainRewriteKind.Rift: changed = ApplyRift(pTile); break;
                case TerrainRewriteKind.WaterToLand: changed = ApplyWaterToLand(pTile); break;
                case TerrainRewriteKind.LandToWater: changed = ApplyLandToWater(pTile); break;
                case TerrainRewriteKind.WaterToPit: changed = ApplyWaterToPit(pTile); break;
                default: throw new ArgumentOutOfRangeException("pKind", pKind, "未知的地形改写用途");
            }

            if (!changed) return false;
            TileSnapshot after;
            if (!TryRead(pTile, out after)) return false;
            return !Same(before, after);
        }

        /// <summary>按快照强制还原主类型 / 表层 / 烧灼 / 热量（与 DisasterManager 裂隙还原同口径，不跳过已有建筑）。</summary>
        internal static bool Restore(WorldTile pTile, TileSnapshot pSnap)
        {
            if (pTile == null || pSnap.Main == null) return false;
            TerraformOptions opt = AssetManager.terraform.get("nothing");
            MapAction.terraformTile(pTile, pSnap.Main, pSnap.Top, opt);
            if (pSnap.BurnedStages <= 0) pTile.removeBurn();
            else pTile.setBurnedStage(pSnap.BurnedStages);
            pTile.heat = pSnap.Heat;
            return true;
        }

        private static bool ApplyScorch(WorldTile pTile, TileSnapshot pBefore)
        {
            if (pTile.Type.liquid) return false;
            if (pBefore.BurnedStages >= 15) return false;
            pTile.setBurnedStage(15);
            if (World.world != null) World.world.heat.addTile(pTile, 20);
            return true;
        }

        private static bool ApplyLava(WorldTile pTile)
        {
            if (pTile.Type.liquid) return false;
            LavaHelper.addLava(pTile, "lava3");
            return true;
        }

        private static bool ApplyRift(WorldTile pTile)
        {
            TileType rift = ResolveRiftTile();
            if (rift == null) return false;
            MapAction.terraformMain(pTile, rift, AssetManager.terraform.get("nothing"));
            if (pTile.top_type != null) MapAction.removeGreens(pTile);
            return true;
        }

        private static bool ApplyWaterToLand(WorldTile pTile)
        {
            TileType land = AssetManager.tiles.get("soil_low") ?? TileLibrary.soil_low;
            if (land == null) return false;
            MapAction.terraformMain(pTile, land, AssetManager.terraform.get("nothing"));
            if (pTile.top_type != null) MapAction.removeGreens(pTile);
            return true;
        }

        private static bool ApplyLandToWater(WorldTile pTile)
        {
            // 已是水 / 岩浆的地块不动。
            if (pTile.Type.liquid || pTile.Type.lava) return false;
            TileType water = AssetManager.tiles.get("shallow_waters") ?? TileLibrary.shallow_waters;
            if (water == null) return false;
            MapAction.terraformMain(pTile, water, AssetManager.terraform.get("nothing"));
            return true;
        }

        private static bool ApplyWaterToPit(WorldTile pTile)
        {
            if (!pTile.Type.liquid) return false;
            TileType pit = pTile.Type.decrease_to as TileType;
            if (pit == null) pit = AssetManager.tiles.get("pit_shallow_waters");
            if (pit == null) pit = TileLibrary.pit_shallow_waters;
            if (pit == null) return false;
            MapAction.terraformMain(pTile, pit, AssetManager.terraform.get("nothing"));
            return true;
        }

        /// <summary>解析原版裂谷 / 虚空地块：void → canyon → pit 兜底（口径同 DisasterManager.ResolveRiftTile）。</summary>
        private static TileType ResolveRiftTile()
        {
            TileType canyon = null;
            TileType fallback = null;
            foreach (TileType tt in AssetManager.tiles.list)
            {
                if (tt == null) continue;
                string id = tt.id ?? string.Empty;
                if (id.IndexOf("void", StringComparison.OrdinalIgnoreCase) >= 0) return tt;
                if (canyon == null && id.IndexOf("canyon", StringComparison.OrdinalIgnoreCase) >= 0) canyon = tt;
                if (fallback == null && id.IndexOf("pit", StringComparison.OrdinalIgnoreCase) >= 0) fallback = tt;
            }
            if (canyon != null) return canyon;
            return fallback ?? TileLibrary.pit_shallow_waters;
        }

        private static bool Same(TileSnapshot pA, TileSnapshot pB)
        {
            return ReferenceEquals(pA.Main, pB.Main)
                && ReferenceEquals(pA.Top, pB.Top)
                && pA.BurnedStages == pB.BurnedStages
                && pA.Heat == pB.Heat;
        }
    }
}
