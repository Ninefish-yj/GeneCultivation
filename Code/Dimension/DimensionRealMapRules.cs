using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    /// <summary>
    /// 维度系统 v4「真实地图区域」纯规则（不依赖 UnityEngine / WorldBox，可单测）：
    /// 唯一 MapBox 总画布布局、虚空隔离、矩形地形雕刻、SavedMap RLE 扩图迁移、边界寻路。
    /// 主世界固定在 [0, MainWidth) × [0, MainHeight)；每个维度空间在右侧独立横向巷道里，只向右扩张，永不与任何区域重叠。
    /// </summary>
    public static class DimensionRealMapRules
    {
        public const int ZoneTileSize = 64;
        public const int VoidGapTiles = 64;
        public const int TileScalePerSize = 4;
        public const int MinRegionSide = 64;
        public const int TerrainVersion = 1;

        // ===================== 尺寸 / 对齐 =====================

        public static int RegionSideForSize(int pSize)
        {
            if (pSize <= 0) throw new ArgumentOutOfRangeException(nameof(pSize), "空间 Size 必须为正数");
            int side = pSize * TileScalePerSize;
            return side < MinRegionSide ? MinRegionSide : side;
        }

        public static int SnapZonesUp(int pTiles)
        {
            if (pTiles <= 0) return 0;
            return (pTiles + ZoneTileSize - 1) / ZoneTileSize;
        }

        public static int SnapTilesUp(int pTiles)
        {
            return SnapZonesUp(pTiles) * ZoneTileSize;
        }

        // ===================== 总画布布局 =====================

        /// <summary>
        /// 初始化/更新世界总画布布局：
        /// 1) 主世界矩形缺失时取当前 MapBox 尺寸（初始画布即主世界，整块保留）；
        /// 2) 已分配的空间保持 X/Y/Height 不变，只随 Size 向右扩 Width；
        /// 3) 未分配的空间追加到已有巷道下方的新横向巷道（X=主世界右缘+隔离带，Y=已用最底+隔离带）；
        /// 4) 画布宽高按 zone(64 tile) 向上取整，只增不减。
        /// 返回 true 表示需要「保存→扩大 MapBox→重载」。
        /// </summary>
        public static bool LayoutWorld(WorldDimensionMeta pWorld, IList<UnitDimensionSpace> pSpaces,
            int pCurrentTilesW, int pCurrentTilesH)
        {
            if (pWorld == null) throw new ArgumentNullException(nameof(pWorld));
            if (pCurrentTilesW <= 0 || pCurrentTilesH <= 0)
                throw new ArgumentOutOfRangeException(nameof(pCurrentTilesW), "当前 MapBox 尺寸必须有效");

            if (pWorld.MainRegion == null)
                pWorld.MainRegion = new DimensionMapRect(0, 0, pCurrentTilesW, pCurrentTilesH);

            DimensionMapRect main = pWorld.MainRegion;
            if (!main.IsValid || main.X != 0 || main.Y != 0 || main.Width > pCurrentTilesW || main.Height > pCurrentTilesH ||
                pWorld.CanvasZonesX < 0 || pWorld.CanvasZonesY < 0 || pWorld.LastLaneBottom < 0)
                throw new InvalidOperationException("主世界矩形或画布尺寸与真实地图不符");
            if (pSpaces == null || pSpaces.Count == 0)
            {
                // 没有次级空间时不为主世界单独扩出隔离带。
                pWorld.CanvasZonesX = SnapZonesUp(pCurrentTilesW);
                pWorld.CanvasZonesY = SnapZonesUp(pCurrentTilesH);
                return false;
            }
            int maxRight = main.Right;
            int maxBottom = Math.Max(main.Bottom, pWorld.LastLaneBottom);

            if (pSpaces != null)
            {
                // 先收纳已分配区域，验证互不重叠且在主世界之外
                var existing = new List<DimensionSpaceRegion>();
                for (int i = 0; i < pSpaces.Count; i++)
                {
                    UnitDimensionSpace s = pSpaces[i];
                    if (s == null || s.Region == null) continue;
                    if (!s.Region.IsValid) throw new InvalidOperationException("维度区域尺寸无效 " + s.OwnerId);
                    DimensionSpaceRegion r = s.Region;
                    if (r.X < main.Right + VoidGapTiles || r.Y < main.Bottom + VoidGapTiles)
                        throw new InvalidOperationException("维度区域与主世界矩形重叠: owner=" + s.OwnerId);
                    for (int j = 0; j < existing.Count; j++)
                    {
                        DimensionSpaceRegion other = existing[j];
                        if (r.Y < other.Y + other.Height + VoidGapTiles && other.Y < r.Y + r.Height + VoidGapTiles)
                            throw new InvalidOperationException("维度区域互相重叠: owner=" + s.OwnerId);
                    }
                    int desiredW = Math.Max(r.Width, RegionSideForSize(s.Size));
                    if (desiredW != r.Width)
                    {
                        r.Width = desiredW;
                        // 只雕刻新增条带，旧门与锚点必须留在原先的可通行地形上。
                    }
                    existing.Add(r);
                    if (r.X + r.Width > maxRight) maxRight = r.X + r.Width;
                    if (r.Y + r.Height > maxBottom) maxBottom = r.Y + r.Height;
                }
            }

            if (pSpaces != null)
            {
                for (int i = 0; i < pSpaces.Count; i++)
                {
                    UnitDimensionSpace s = pSpaces[i];
                    if (s == null || (s.Region != null && s.Region.IsValid)) continue;
                    int side = RegionSideForSize(s.Size);
                    int laneX = main.Right + VoidGapTiles;
                    int laneY = maxBottom + VoidGapTiles;
                    var region = new DimensionSpaceRegion
                    {
                        LayoutVersion = 1,
                        X = laneX,
                        Y = laneY,
                        Width = side,
                        Height = side,
                        TerrainSeed = StableSeed(s.OwnerId),
                        TerrainVersion = TerrainVersion,
                        Carved = false
                    };
                    RefreshLandmarks(region);
                    s.Region = region;
                    maxRight = Math.Max(maxRight, region.X + region.Width);
                    maxBottom = region.Y + region.Height;
                }
            }

            int neededZonesX = Math.Max(pWorld.CanvasZonesX, Math.Max(SnapZonesUp(pCurrentTilesW), SnapZonesUp(maxRight + VoidGapTiles)));
            int neededZonesY = Math.Max(pWorld.CanvasZonesY, Math.Max(SnapZonesUp(pCurrentTilesH), SnapZonesUp(maxBottom + VoidGapTiles)));
            bool needExpand = neededZonesX > SnapZonesUp(pCurrentTilesW) || neededZonesY > SnapZonesUp(pCurrentTilesH);
            pWorld.CanvasZonesX = neededZonesX;
            pWorld.CanvasZonesY = neededZonesY;
            return needExpand;
        }

        public static void RefreshLandmarks(DimensionSpaceRegion pRegion)
        {
            if (pRegion == null) throw new ArgumentNullException(nameof(pRegion));
            pRegion.GateX = pRegion.X + Math.Max(1, pRegion.Width / 4);
            pRegion.GateY = pRegion.Y + pRegion.Height / 2;
            pRegion.AnchorX = pRegion.X + pRegion.Width / 2;
            pRegion.AnchorY = pRegion.Y + pRegion.Height / 2;
        }

        public static int StableSeed(long pOwnerId)
        {
            unchecked
            {
                uint h = 2166136261u;
                ulong v = (ulong)pOwnerId;
                for (int i = 0; i < 8; i++)
                {
                    h ^= (byte)(v >> (i * 8));
                    h *= 16777619u;
                }
                return (int)(h & 0x7fffffff);
            }
        }

        // ===================== 真实地形生成 =====================

        public static DimensionRegionTerrain TerrainAt(DimensionSpaceRegion pRegion, int pAbsX, int pAbsY)
        {
            if (pRegion == null || !pRegion.Contains(pAbsX, pAbsY)) return DimensionRegionTerrain.Void;
            int lx = pAbsX - pRegion.X;
            int ly = pAbsY - pRegion.Y;
            // 维度之门 / 空间锚点周围 3×3 铺成陆地
            if (Math.Abs(lx - (pRegion.GateX - pRegion.X)) <= 1 && Math.Abs(ly - (pRegion.GateY - pRegion.Y)) <= 1)
                return DimensionRegionTerrain.Land;
            if (Math.Abs(lx - (pRegion.AnchorX - pRegion.X)) <= 1 && Math.Abs(ly - (pRegion.AnchorY - pRegion.Y)) <= 1)
                return DimensionRegionTerrain.Land;
            // 门到锚点的中央横向陆桥，保证域内寻路连通
            int cy = pRegion.Height / 2;
            if (Math.Abs(ly - cy) <= 1 && lx >= pRegion.GateX - pRegion.X && lx <= pRegion.AnchorX - pRegion.X)
                return DimensionRegionTerrain.Land;

            uint h = Hash(pRegion.TerrainSeed, pAbsX, pAbsY);
            int roll = (int)(h % 100u);
            if (roll < 10) return DimensionRegionTerrain.Water;
            if (roll < 28) return DimensionRegionTerrain.Forest;
            if (roll < 40) return DimensionRegionTerrain.Rock;
            return DimensionRegionTerrain.Land;
        }

        public static bool IsPassable(DimensionRegionTerrain pTerrain)
        {
            return pTerrain == DimensionRegionTerrain.Land || pTerrain == DimensionRegionTerrain.Forest;
        }

        public static bool IsPassableAt(DimensionSpaceRegion pRegion, int pAbsX, int pAbsY)
        {
            return pRegion != null && pRegion.Contains(pAbsX, pAbsY) && IsPassable(TerrainAt(pRegion, pAbsX, pAbsY));
        }

        private static uint Hash(int pSeed, int pX, int pY)
        {
            unchecked
            {
                uint h = (uint)pSeed * 2654435761u;
                h ^= (uint)pX * 2246822519u;
                h = (h << 13) | (h >> 19);
                h ^= (uint)pY * 3266489917u;
                h *= 668265263u;
                h ^= h >> 15;
                return h;
            }
        }

        // ===================== 边界寻路（不越虚空） =====================

        /// <summary>在单个空间矩形内做 4 邻域 BFS；任何一步都要求目标在矩形内且可通行，绝不越过边界/虚空。</summary>
        public static List<int[]> FindPathInRegion(DimensionSpaceRegion pRegion, int pStartX, int pStartY, int pEndX, int pEndY)
        {
            if (pRegion == null || !pRegion.IsValid) throw new ArgumentNullException(nameof(pRegion));
            if (!pRegion.Contains(pStartX, pStartY) || !pRegion.Contains(pEndX, pEndY))
                throw new InvalidOperationException("起终点必须在同一空间矩形内");
            if (!IsPassableAt(pRegion, pStartX, pStartY) || !IsPassableAt(pRegion, pEndX, pEndY))
                return null;

            int w = pRegion.Width, h = pRegion.Height;
            var prev = new int[w * h];
            for (int i = 0; i < prev.Length; i++) prev[i] = -2;
            int startIdx = (pStartY - pRegion.Y) * w + (pStartX - pRegion.X);
            int endIdx = (pEndY - pRegion.Y) * w + (pEndX - pRegion.X);
            var queue = new Queue<int>();
            prev[startIdx] = -1;
            queue.Enqueue(startIdx);
            while (queue.Count > 0)
            {
                int cur = queue.Dequeue();
                if (cur == endIdx) break;
                int cx = cur % w, cy = cur / w;
                TryVisit(cx + 1, cy, cur, pRegion, w, h, prev, queue);
                TryVisit(cx - 1, cy, cur, pRegion, w, h, prev, queue);
                TryVisit(cx, cy + 1, cur, pRegion, w, h, prev, queue);
                TryVisit(cx, cy - 1, cur, pRegion, w, h, prev, queue);
            }
            if (prev[endIdx] == -2) return null;
            var path = new List<int[]>();
            int node = endIdx;
            while (node != -1)
            {
                path.Add(new[] { pRegion.X + node % w, pRegion.Y + node / w });
                node = prev[node];
            }
            path.Reverse();
            return path;
        }

        private static void TryVisit(int pLx, int pLy, int pFromIdx, DimensionSpaceRegion pRegion, int pW, int pH,
            int[] pPrev, Queue<int> pQueue)
        {
            if (pLx < 0 || pLy < 0 || pLx >= pW || pLy >= pH) return;
            int idx = pLy * pW + pLx;
            if (pPrev[idx] != -2) return;
            if (!IsPassableAt(pRegion, pRegion.X + pLx, pRegion.Y + pLy)) return;
            pPrev[idx] = pFromIdx;
            pQueue.Enqueue(idx);
        }

        // ===================== 旧 v3 虚拟小地图迁移 =====================

        /// <summary>
        /// v3 虚拟小地图 → v4 真实区域：保留全部现役数值字段，只把旧小地图本地储能并入空间钱包并清空虚拟网格。
        /// 返回 true 表示该空间确实做过迁移。幂等：已迁移空间 Map==null 时返回 false。
        /// </summary>
        public static bool MigrateLegacyMiniMap(UnitDimensionSpace pSpace)
        {
            if (pSpace == null) throw new ArgumentNullException(nameof(pSpace));
            if (pSpace.Map == null) return false;
            if (pSpace.Map.StoredEnergy > 0)
                pSpace.Energy += pSpace.Map.StoredEnergy;
            pSpace.Map = null;
            return true;
        }

        // ===================== SavedMap RLE 扩图/开辟 =====================

        /// <summary>待雕刻进新地图的空间矩形（已有主世界与旧区域由旧地图原样保留）。</summary>
        public class CarveRequest
        {
            public DimensionSpaceRegion Region;
            public int Seed;
            /// <summary>只雕刻 [CarveFromX, X+Width) 区间；已存在的旧区域扩张时保留左侧旧地形与建筑。</summary>
            public int CarveFromX = int.MinValue;
        }

        /// <summary>
        /// 把当前 RLE 地图扩为 pNewZonesX × pNewZonesY（zone 对齐）并雕刻 pCarves 指定的空间矩形：
        /// - 旧画布所有 tile 原位原样保留（主世界与既有空间区域不丢）；
        /// - 旧画布之外的新增列/行全部填虚空；
        /// - 只有 pCarves 的矩形内按真实地形规则铺陆地/水域/林地/岩石；
        /// - 旧平铺索引（fire/frozen/conway）按新行宽重算，不丢状态。
        /// </summary>
        public static DimensionMapExpansionPlan BuildExpansionPlan(DimensionRleTerrainMap pOld, int pNewZonesX, int pNewZonesY,
            DimensionTerrainPalette pPalette, IList<CarveRequest> pCarves)
        {
            if (pOld == null) throw new ArgumentNullException(nameof(pOld));
            if (pPalette == null) throw new ArgumentNullException(nameof(pPalette));
            if (pOld.ZonesX <= 0 || pOld.ZonesY <= 0) throw new InvalidOperationException("旧地图尺寸无效");
            if (pNewZonesX < pOld.ZonesX || pNewZonesY < pOld.ZonesY)
                throw new InvalidOperationException("扩图只允许增大，不允许缩小 MapBox");

            int oldW = pOld.WidthTiles, oldH = pOld.HeightTiles;
            int newW = pNewZonesX * ZoneTileSize, newH = pNewZonesY * ZoneTileSize;
            var plan = new DimensionMapExpansionPlan
            {
                OldWidthTiles = oldW, OldHeightTiles = oldH,
                NewWidthTiles = newW, NewHeightTiles = newH,
                OldFlatToNewFlat = new int[oldW * oldH]
            };
            for (int y = 0; y < oldH; y++)
                for (int x = 0; x < oldW; x++)
                    plan.OldFlatToNewFlat[y * oldW + x] = y * newW + x;

            if (pCarves != null)
            {
                foreach (CarveRequest request in pCarves)
                {
                    DimensionSpaceRegion region = request?.Region;
                    if (region == null || !region.IsValid || region.X + region.Width > newW || region.Y + region.Height > newH)
                        throw new InvalidOperationException("雕刻区域无效或超过新画布");
                }
            }
            var oldRows = DecodeRows(pOld, pPalette);
            var newMap = new DimensionRleTerrainMap
            {
                ZonesX = pNewZonesX, ZonesY = pNewZonesY,
                TileArray = new int[newH][], TileAmounts = new int[newH][]
            };
            var tileIndex = new Dictionary<string, int>();
            string voidId = pPalette.VoidTileId;

            for (int y = 0; y < newH; y++)
            {
                string[] row;
                if (y < oldH)
                {
                    row = new string[newW];
                    Array.Copy(oldRows[y], row, oldW);
                    for (int x = oldW; x < newW; x++) row[x] = voidId;
                }
                else
                {
                    row = new string[newW];
                    for (int x = 0; x < newW; x++) row[x] = voidId;
                }

                if (pCarves != null)
                {
                    for (int c = 0; c < pCarves.Count; c++)
                    {
                        DimensionSpaceRegion r = pCarves[c].Region;
                        if (y < r.Y || y >= r.Y + r.Height) continue;
                        int x0 = Math.Max(0, Math.Max(r.X, pCarves[c].CarveFromX));
                        int x1 = Math.Min(newW, r.X + r.Width);
                        for (int x = x0; x < x1; x++)
                        {
                            if (row[x] != voidId)
                                throw new InvalidOperationException($"扩图不能覆盖已有地形 ({x},{y}): {row[x]}");
                            DimensionRegionTerrain t = TerrainAt(r, x, y);
                            row[x] = pPalette.TileIdFor(t);
                        }
                    }
                }

                EncodeRow(row, tileIndex, newMap.TileIds, out int[] idx, out int[] amounts);
                newMap.TileArray[y] = idx;
                newMap.TileAmounts[y] = amounts;
            }
            plan.NewMap = newMap;
            return plan;
        }

        /// <summary>读取 SavedMap 的 RLE 行并展开为 tile id 行（用于保存现有地图/验证保持）。</summary>
        public static string[][] DecodeRows(DimensionRleTerrainMap pMap, DimensionTerrainPalette pPalette)
        {
            if (pMap == null) throw new ArgumentNullException(nameof(pMap));
            if (pMap.TileArray == null || pMap.TileAmounts == null || pMap.TileArray.Length != pMap.HeightTiles ||
                pMap.TileAmounts.Length != pMap.HeightTiles || pMap.TileIds == null)
                throw new InvalidOperationException("SavedMap tileArray 行数与地图高度不一致");
            int w = pMap.WidthTiles;
            var rows = new string[pMap.HeightTiles][];
            for (int y = 0; y < rows.Length; y++)
            {
                int[] idxRow = pMap.TileArray[y];
                int[] amtRow = pMap.TileAmounts[y];
                if (idxRow == null || amtRow == null || idxRow.Length != amtRow.Length)
                    throw new InvalidOperationException("SavedMap 第 " + y + " 行 RLE 数组不一致");
                var row = new string[w];
                int x = 0;
                for (int k = 0; k < idxRow.Length; k++)
                {
                    int amount = amtRow[k];
                    if (amount <= 0 || amount > w - x)
                        throw new InvalidOperationException("SavedMap 第 " + y + " 行 RLE 长度越界");
                    if (idxRow[k] < 0 || idxRow[k] >= pMap.TileIds.Count || string.IsNullOrEmpty(pMap.TileIds[idxRow[k]]))
                        throw new InvalidOperationException($"SavedMap 第 {y} 行地形索引或 id 无效: {idxRow[k]}");
                    string id = pMap.TileIds[idxRow[k]];
                    for (int n = 0; n < amount; n++) row[x++] = id;
                }
                if (x != w) throw new InvalidOperationException("SavedMap 第 " + y + " 行 RLE 未覆盖整行: " + x + "/" + w);
                rows[y] = row;
            }
            return rows;
        }

        private static void EncodeRow(string[] pRow, Dictionary<string, int> pIndex, List<string> pTileIds,
            out int[] pIdx, out int[] pAmounts)
        {
            var idx = new List<int>();
            var amounts = new List<int>();
            int i = 0;
            while (i < pRow.Length)
            {
                string id = pRow[i];
                int j = i + 1;
                while (j < pRow.Length && pRow[j] == id) j++;
                if (!pIndex.TryGetValue(id, out int ti))
                {
                    ti = pTileIds.Count;
                    pTileIds.Add(id);
                    pIndex[id] = ti;
                }
                idx.Add(ti);
                amounts.Add(j - i);
                i = j;
            }
            pIdx = idx.ToArray();
            pAmounts = amounts.ToArray();
        }

        /// <summary>把旧平铺索引列表按扩图映射改写到新画布索引。</summary>
        public static List<int> RemapFlatIndices(IList<int> pOldIndices, int[] pOldFlatToNewFlat, int pOldFlatCount)
        {
            var result = new List<int>();
            if (pOldIndices == null) return result;
            for (int i = 0; i < pOldIndices.Count; i++)
            {
                int oldIdx = pOldIndices[i];
                if (oldIdx < 0 || oldIdx >= pOldFlatCount)
                    throw new InvalidOperationException("旧平铺索引越界: " + oldIdx);
                result.Add(pOldFlatToNewFlat[oldIdx]);
            }
            return result;
        }

        /// <summary>旧图逐格核对。仅允许本次条带内的隔离格变为计划指定的地形。</summary>
        public static bool VerifyOldCanvasPreserved(DimensionRleTerrainMap pOld, DimensionRleTerrainMap pNew,
            DimensionTerrainPalette pPalette, IList<CarveRequest> pCarves = null)
        {
            var oldRows = DecodeRows(pOld, pPalette);
            var newRows = DecodeRows(pNew, pPalette);
            if (pNew.WidthTiles < pOld.WidthTiles || pNew.HeightTiles < pOld.HeightTiles) return false;
            if (pCarves != null)
            {
                foreach (CarveRequest request in pCarves)
                {
                    DimensionSpaceRegion r = request.Region;
                    int endX = Math.Min(r.X + r.Width, pOld.WidthTiles);
                    int endY = Math.Min(r.Y + r.Height, pOld.HeightTiles);
                    for (int y = r.Y; y < endY; y++)
                        for (int x = Math.Max(r.X, request.CarveFromX); x < endX; x++)
                        {
                            if (oldRows[y][x] != pPalette.VoidTileId) return false;
                            oldRows[y][x] = pPalette.TileIdFor(TerrainAt(r, x, y));
                        }
                }
            }
            for (int y = 0; y < oldRows.Length; y++)
                for (int x = 0; x < oldRows[y].Length; x++)
                    if (oldRows[y][x] != newRows[y][x]) return false;
            return true;
        }
    }
}
