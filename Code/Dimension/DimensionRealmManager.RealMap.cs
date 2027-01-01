using System;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.UI;

namespace Code.Dimension
{
    /// <summary>独立世界布局、维度事件与晋升。主世界只记录原始边界。</summary>
    public static partial class DimensionRealmManager
    {
        private static DimensionTerrainPalette ResolveRuntimePalette()
        {
            return new DimensionTerrainPalette
            {
                VoidTileId = RequireTileId(DimensionTerrainPalette.DefaultVoidTileId, true),
                LandTileId = RequireTileId(DimensionTerrainPalette.DefaultLandTileId, false),
                WaterTileId = RequireTileId(DimensionTerrainPalette.DefaultWaterTileId, false, true),
                ForestTileId = RequireTileId(DimensionTerrainPalette.DefaultForestTileId, false),
                RockTileId = RequireTileId(DimensionTerrainPalette.DefaultRockTileId, true),
                DeepWaterTileId = RequireTileId(DimensionTerrainPalette.DefaultDeepWaterTileId, false, true),
                CoastalWaterTileId = RequireTileId(DimensionTerrainPalette.DefaultCoastalWaterTileId, false, true),
                ShoreTileId = RequireTileId(DimensionTerrainPalette.DefaultShoreTileId, false)
            };
        }

        private static string RequireTileId(string pId, bool pRequireBlock, bool pLiquid = false)
        {
            if (!DimensionVanillaTileIds.IsKnown(pId))
                throw new InvalidOperationException("地形 id 不在 WorldBox 0.51.2 原版 TileLibrary 清单内: " + pId);
            if (AssetManager.tiles == null) throw new InvalidOperationException("AssetManager.tiles 尚未就绪，无法解析地形 id: " + pId);
            TileType t = AssetManager.tiles.get(pId);
            if (t == null || t.id != pId || t.block != pRequireBlock || t.liquid != pLiquid)
                throw new InvalidOperationException("原版地形 id 或通行属性不符 " + pId);
            return pId;
        }

        private static void EnsureWorldRegions()
        {
            if (_world.MainRegion == null) _world.MainRegion = new DimensionMapRect(0, 0, MapBox.width, MapBox.height);
            foreach (var space in _spaces.Values) DimensionLayout.Ensure(space);
        }

        /// <summary>年度队列排空后处理显式切换或崩解并图，开辟和升级均不触发加载。</summary>
        public static void OnRealtimeWorldTick(double pWorldTime)
        {
            if (SmoothLoader.isLoading()) return;
            ProcessTravel();
        }

        /// <summary>事件只能落在正在模拟的独立地图内。</summary>
        internal static void ApplyMapEventAndProcessDeaths(UnitDimensionSpace pSpace, DimensionPendingEvent pEvent, int pAbsX, int pAbsY)
        {
            if (!IsVisiting || pSpace != VisitingSpace) throw new InvalidOperationException("维度事件与运行中的地图不符");
            DimensionSpaceRegion r = pSpace.Region;
            if (r == null || !r.Carved || !r.Contains(pAbsX, pAbsY))
                throw new InvalidOperationException("维度事件落点不在所属真实区域 " + pSpace.OwnerId);
            int x = pAbsX, y = pAbsY;
            if (pEvent == DimensionPendingEvent.SpaceRift)
            {
                DimensionTerrainPalette palette = ResolveRuntimePalette();
                for (int dy = -2; dy <= 2; dy++)
                {
                    for (int dx = -2; dx <= 2; dx++)
                    {
                        if (Math.Abs(dx) + Math.Abs(dy) > 2) continue;
                        int tx = x + dx, ty = y + dy;
                        if (!r.Contains(tx, ty) || (tx == r.GateX && ty == r.GateY) || (tx == r.AnchorX && ty == r.AnchorY)) continue;
                        WorldTile t = World.world.GetTileSimple(tx, ty);
                        if (t == null) continue;
                        t.setTileType(palette.VoidTileId);
                        t.Height = t.Type.height_min;
                    }
                }
            }
            else if (pEvent == DimensionPendingEvent.VoidInvasion)
            {
                List<Actor> dwellers = GetDwellers(pSpace);
                for (int i = 0; i < dwellers.Count; i++)
                {
                    Actor a = dwellers[i];
                    if (a == null || !a.isAlive()) continue;
                    WorldTile t = a.current_tile;
                    if (t == null || t.pos == null) continue;
                    if (Math.Abs(t.pos.x - x) <= 8 && Math.Abs(t.pos.y - y) <= 8)
                        DealDamage(a, a.getHealth() * 0.10f);
                }
            }
        }

        // ===================== 晋升操作（保留 v2/v3 主动准备 + 仪式） =====================

        public static DimensionPromotionPhase GetPromotionPhase(UnitDimensionSpace pSpace)
        {
            Actor owner = GetOwnerActor(pSpace);
            int tier = owner != null ? CultivationData.GetRealmTier(owner) : 0;
            return DimensionPromotionRules.EvaluatePhase(pSpace, tier, GetCurrentYear());
        }

        public static bool PreparePromotion(long pOwnerId)
        {
            if (!_initialized) Init();
            UnitDimensionSpace space = GetSpace(pOwnerId);
            if (space == null) return false;
            Actor owner = GetOwnerActor(space);
            if (owner == null) { NotifyNeedOwner(null, space); return false; }
            int tier = CultivationData.GetRealmTier(owner);
            int year = GetCurrentYear();
            if (!DimensionPromotionRules.BeginPrepare(space, tier, year, out int cost))
            {
                NotifyMinor("dim_evt_promotion_cannot_prepare");
                return false;
            }
            string ownerName = GetOwnerDisplayName(space);
            NotifyMinor("dim_evt_promotion_prepared", ownerName, cost, pSpaceTargetName(space));
            return true;
        }

        public static bool PerformPromotionRitual(long pOwnerId)
        {
            if (!_initialized) Init();
            UnitDimensionSpace space = GetSpace(pOwnerId);
            if (space == null) return false;
            Actor owner = GetOwnerActor(space);
            if (owner == null) { NotifyNeedOwner(null, space); return false; }
            int tier = CultivationData.GetRealmTier(owner);
            int year = GetCurrentYear();
            float roll = UnityEngine.Random.value;
            if (!DimensionPromotionRules.PerformRitual(space, tier, year, roll, out bool success))
            {
                NotifyMinor("dim_evt_promotion_cannot_ritual");
                return false;
            }
            string ownerName = GetOwnerDisplayName(space);
            if (success)
            {
                DimensionLayout.Ensure(space);
                NotifyStageOpened(space, space.StageEnum, tier);
                DimensionSpectacle.PlayStageOpen(owner, space.StageEnum);
            }
            else
            {
                DealDamage(owner, owner.getHealth() * 0.10f);
                NotifyMinor("dim_evt_promotion_failed", ownerName, GetStageName(space));
            }
            return true;
        }

        public static bool CancelPromotionPrepare(long pOwnerId)
        {
            if (!_initialized) Init();
            UnitDimensionSpace space = GetSpace(pOwnerId);
            if (space == null) return false;
            bool ok = DimensionPromotionRules.CancelPrepare(space);
            return ok;
        }

        private static string pSpaceTargetName(UnitDimensionSpace pSpace)
        {
            DimensionSpaceStage next = DimensionPromotionRules.NextStage(pSpace != null ? pSpace.StageEnum : DimensionSpaceStage.None);
            return GetStageName(next);
        }

        public static int GetPromotionPrepareCost(UnitDimensionSpace pSpace)
        {
            if (pSpace == null) return 0;
            DimensionSpaceStage next = DimensionPromotionRules.NextStage(pSpace.StageEnum);
            return next == DimensionSpaceStage.None ? 0 : DimensionPromotionRules.PrepareCost(next, pSpace.Level);
        }
    }
}
