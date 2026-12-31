using System;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.UI;

namespace Code.Dimension
{
    /// <summary>
    /// 维度系统 v4「虚空底 + 虚空中开辟真实世界矩形」运行时：
    /// 始终只用唯一 World.world / MapBox.instance；空间区域由 SavedMap 保存→扩大→loadData 重载保留旧主世界，
    /// 矩形内全部是原版 tile / 真实单位 / 建筑 / 事件，由原版同帧模拟；跨区域只通过传送（维度之门/锚点）。
    /// 不再存在虚拟 token、冻结停放、离屏坐标、小地图 tick。
    /// </summary>
    public static partial class DimensionRealmManager
    {
        private static bool _layoutPending;

        // ===================== 真实地图布局 / 扩图重载 =====================

        private static DimensionTerrainPalette ResolveRuntimePalette()
        {
            return new DimensionTerrainPalette
            {
                VoidTileId = RequireTileId(DimensionTerrainPalette.DefaultVoidTileId, true),
                LandTileId = RequireTileId(DimensionTerrainPalette.DefaultLandTileId, false),
                WaterTileId = RequireTileId(DimensionTerrainPalette.DefaultWaterTileId, false, true),
                ForestTileId = RequireTileId(DimensionTerrainPalette.DefaultForestTileId, false),
                RockTileId = RequireTileId(DimensionTerrainPalette.DefaultRockTileId, true)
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

        /// <summary>确保所有空间已在真实地图上分配矩形；画布不够则保存→扩图→重载，足够则原地雕刻新增地形。</summary>
        private static void EnsureWorldRegions()
        {
            var layout = new DimensionLayout(_world, _spaces.Values, MapBox.width, MapBox.height);
            if (layout.Carves.Count == 0 && !layout.NeedExpand)
            {
                layout.Publish(_world, _spaces);
                return;
            }
            DimensionTerrainPalette palette = ResolveRuntimePalette();
            if (layout.NeedExpand)
            {
                ExpandMapAndReload(layout, palette);
                return;
            }
            // 先校验全部条带，避免后面的冲突让前面的条带只写了一半。
            foreach (var request in layout.Carves) CarveRegionStripLive(request, palette, true);
            foreach (var request in layout.Carves) CarveRegionStripLive(request, palette, false);
            layout.Publish(_world, _spaces);
        }

        private static void ExpandMapAndReload(DimensionLayout layout, DimensionTerrainPalette palette)
        {
            var saved = new SavedMap();
            saved.create();
            int oldZonesX = saved.width, oldZonesY = saved.height;
            int oldFlatCount = oldZonesX * 64 * oldZonesY * 64;
            var oldMap = new DimensionRleTerrainMap
            {
                ZonesX = oldZonesX, ZonesY = oldZonesY,
                TileIds = saved.tileMap != null ? new List<string>(saved.tileMap) : new List<string>(),
                TileArray = saved.tileArray, TileAmounts = saved.tileAmounts
            };
            DimensionMapExpansionPlan plan = DimensionRealMapRules.BuildExpansionPlan(
                oldMap, layout.Canvas.CanvasZonesX, layout.Canvas.CanvasZonesY, palette, layout.Carves);
            if (!DimensionRealMapRules.VerifyOldCanvasPreserved(oldMap, plan.NewMap, palette, layout.Carves))
                throw new InvalidOperationException("扩图计划破坏了旧画布地形，已中止重载");

            saved.width = plan.NewMap.ZonesX;
            saved.height = plan.NewMap.ZonesY;
            saved.tileMap = new List<string>(plan.NewMap.TileIds);
            saved.tileArray = plan.NewMap.TileArray;
            saved.tileAmounts = plan.NewMap.TileAmounts;
            saved.fire = DimensionRealMapRules.RemapFlatIndices(saved.fire, plan.OldFlatToNewFlat, oldFlatCount);
            saved.conwayEater = DimensionRealMapRules.RemapFlatIndices(saved.conwayEater, plan.OldFlatToNewFlat, oldFlatCount);
            saved.conwayCreator = DimensionRealMapRules.RemapFlatIndices(saved.conwayCreator, plan.OldFlatToNewFlat, oldFlatCount);
            saved.frozen_tiles = DimensionRealMapRules.RemapFlatIndices(saved.frozen_tiles, plan.OldFlatToNewFlat, oldFlatCount);

            BeginExpansion(saved, layout);
        }

        private static void CarveRegionStripLive(DimensionRealMapRules.CarveRequest request, DimensionTerrainPalette pPalette, bool validate)
        {
            DimensionSpaceRegion pRegion = request.Region;
            int x0 = request.CarveFromX;
            int x1 = pRegion.X + pRegion.Width;
            for (int y = pRegion.Y; y < pRegion.Y + pRegion.Height; y++)
            {
                for (int x = x0; x < x1; x++)
                {
                    WorldTile tile = World.world.GetTileSimple(x, y);
                    if (tile == null) throw new InvalidOperationException("雕刻真实区域时取不到 tile: " + x + "," + y);
                    if (validate)
                    {
                        if (tile.Type.id != pPalette.VoidTileId)
                            throw new InvalidOperationException($"新增区域覆盖已有地形 ({x},{y}) {tile.Type.id}");
                        continue;
                    }
                    DimensionRegionTerrain terrain = DimensionRealMapRules.TerrainAt(pRegion, x, y);
                    tile.setTileType(pPalette.TileIdFor(terrain));
                    tile.Height = tile.Type.height_min;
                }
            }
        }

        internal static void ReleaseActorToMainWorld(UnitDimensionSpace pSpace, long pActorId)
        {
            Actor actor = ActorLookup.ById(pActorId);
            if (actor != null && actor.isAlive() && IsActorInRegion(pSpace, actor))
                TeleportActorToMainWorld(actor);
        }

        internal static void ReleaseAllActorsToMainWorld(UnitDimensionSpace pSpace)
        {
            if (pSpace == null || pSpace.Residents == null) return;
            var ids = new List<long>(pSpace.Residents);
            if (pSpace.OwnerId > 0) ids.Add(pSpace.OwnerId);
            for (int i = 0; i < ids.Count; i++) ReleaseActorToMainWorld(pSpace, ids[i]);
        }

        public static bool EnterSpace(long pOwnerId, long pActorId)
        {
            if (!_initialized) Init();
            UnitDimensionSpace space = GetSpace(pOwnerId);
            if (space == null) return false;
            Actor actor = ActorLookup.ById(pActorId);
            if (actor == null || !actor.isAlive()) return false;
            if (actor.getID() != space.OwnerId && (space.Residents == null || !space.Residents.Contains(pActorId))) return false;
            if (IsBanned(pOwnerId, pActorId)) return false;
            if (DimensionRealmRules.StageForTier(CultivationData.GetRealmTier(actor)) == DimensionSpaceStage.None) return false;
            DimensionSpaceRegion r = space.Region;
            if (r == null || !r.IsValid || !r.Carved) throw new InvalidOperationException("EnterSpace: 空间无真实区域 owner=" + pOwnerId);
            TeleportActorTo(actor, r.GateX, r.GateY);
            CultivationData.SetInDimensionSpace(actor, true);
            return true;
        }

        public static bool EnterSpace(Actor pActor, long pOwnerId)
        {
            return pActor != null && EnterSpace(pOwnerId, pActor.getID());
        }

        public static bool ExitSpace(long pActorId)
        {
            if (!_initialized) Init();
            Actor actor = ActorLookup.ById(pActorId);
            if (actor == null || !actor.isAlive()) return false;
            foreach (UnitDimensionSpace s in _spaces.Values)
            {
                if (!IsActorInRegion(s, actor)) continue;
                TeleportActorToMainWorld(actor);
                RefreshPresence(pActorId);
                return true;
            }
            return false;
        }

        public static bool ExitSpace(Actor pActor)
        {
            return pActor != null && ExitSpace(pActor.getID());
        }

        /// <summary>单位当前是否在任一空间的真实矩形内（按真实地图坐标判定）。</summary>
        public static bool IsActorInsideSpaceRegion(long pActorId)
        {
            Actor actor = ActorLookup.ById(pActorId);
            if (actor == null || !actor.isAlive()) return false;
            foreach (UnitDimensionSpace s in _spaces.Values)
                if (IsActorInRegion(s, actor)) return true;
            return false;
        }

        /// <summary>保留旧 UI 调用的方法名，语义已切换为真实区域坐标判定。</summary>
        public static bool IsActorInsideMiniMap(long pActorId) { return IsActorInsideSpaceRegion(pActorId); }

        private static bool IsActorInRegion(UnitDimensionSpace pSpace, Actor pActor)
        {
            if (pSpace == null || pSpace.Region == null || pActor == null) return false;
            WorldTile t = pActor.current_tile;
            if (t == null || t.pos == null) return false;
            return pSpace.Region.Contains(t.pos.x, t.pos.y);
        }

        private static void TeleportActorTo(Actor pActor, int pX, int pY)
        {
            WorldTile tile = World.world.GetTileSimple(pX, pY);
            if (tile == null) throw new InvalidOperationException("TeleportActorTo: tile 不存在 " + pX + "," + pY);
            if (tile.Type == null || tile.Type.liquid || tile.Type.block)
                throw new InvalidOperationException("TeleportActorTo: 目标 tile 不可站立 " + pX + "," + pY);
            MoveToTile(pActor, tile);
        }

        private static void MoveToTile(Actor actor, WorldTile tile)
        {
            actor.stopMovement();
            actor.setCurrentTilePosition(tile);
        }

        private static void TeleportActorToMainWorld(Actor pActor)
        {
            DimensionMapRect main = _world.MainRegion;
            if (main == null || !main.IsValid) throw new InvalidOperationException("ExitSpace: 主世界矩形未初始化");
            int cx = main.X + main.Width / 2;
            int cy = main.Y + main.Height / 2;
            for (int radius = 0; radius < Math.Max(main.Width, main.Height); radius++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    for (int dx = -radius; dx <= radius; dx++)
                    {
                        if (Math.Abs(dx) != radius && Math.Abs(dy) != radius) continue;
                        int x = cx + dx, y = cy + dy;
                        if (!main.Contains(x, y)) continue;
                        WorldTile t = World.world.GetTileSimple(x, y);
                        if (t == null || t.Type == null || t.Type.liquid || t.Type.block) continue;
                        MoveToTile(pActor, t);
                        CultivationData.SetInDimensionSpace(pActor, false);
                        return;
                    }
                }
            }
            throw new InvalidOperationException("ExitSpace: 主世界矩形内找不到可站立落点");
        }

        // ===================== 实时模拟 / 事件 =====================

        /// <summary>原版加载队列清空后合并处理本轮的布局请求，禁止在读档回调中清队列或嵌套重载。</summary>
        public static void OnRealtimeWorldTick(double pWorldTime)
        {
            if (!_layoutPending || _expansion != null || SmoothLoader.isLoading()) return;
            _layoutPending = false;
            EnsureWorldRegions();
        }

        /// <summary>空间事件落到真实区域的绝对坐标：裂隙在落点撕开真实虚空 tile；入侵由真实单位承受伤害。</summary>
        internal static void ApplyMapEventAndProcessDeaths(UnitDimensionSpace pSpace, DimensionPendingEvent pEvent, int pAbsX, int pAbsY)
        {
            if (pSpace == null) return;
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
                _layoutPending = true;
                NotifyStageOpened(space, space.StageEnum);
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
