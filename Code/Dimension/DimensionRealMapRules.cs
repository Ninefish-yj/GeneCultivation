using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    /// <summary>独立维度的地形、地标、域内寻路和原版按行压缩的地形数据。</summary>
    public static class DimensionRealMapRules
    {
        public const int ZoneTileSize = 64;
        public const int TileScalePerSize = 4;
        public const int MinRegionSide = 64;
        public const int TerrainVersion = 3;

        // ===================== 尺寸 / 对齐 =====================

        public static int RegionSideForSize(int pSize)
        {
            if (pSize <= 0) throw new ArgumentOutOfRangeException(nameof(pSize), "空间 Size 必须为正数");
            int side = checked(pSize * TileScalePerSize);
            return side < MinRegionSide ? MinRegionSide : side;
        }

        public static int SnapZonesUp(int pTiles)
        {
            if (pTiles <= 0) return 0;
            return (pTiles - 1) / ZoneTileSize + 1;
        }

        public static int SnapTilesUp(int pTiles)
        {
            return checked(SnapZonesUp(pTiles) * ZoneTileSize);
        }

        // 原版按总格数决定是否重建二维地块数组，等面积的不同长宽需要单独清理。
        internal static bool NeedsShapeReset(int width, int height, int nextZonesX, int nextZonesY)
        {
            int nextWidth = checked(nextZonesX * ZoneTileSize);
            int nextHeight = checked(nextZonesY * ZoneTileSize);
            return width != nextWidth && (long)width * height == (long)nextWidth * nextHeight;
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
            // 扩建后保留原有门和锚点之间的横向陆桥
            int cy = pRegion.GateY - pRegion.Y;
            if (Math.Abs(ly - cy) <= 1 && lx >= pRegion.GateX - pRegion.X && lx <= pRegion.AnchorX - pRegion.X)
                return DimensionRegionTerrain.Land;

            // 多尺度连续高度场形成海盆与大陆，局部起伏形成河湾、丘陵和连贯山脊。
            // 生成只针对未归档格子，坐标与种子固定，扩建不会重写已存在地形。
            int seed = pRegion.TerrainSeed;
            double broad = Sample(seed, lx, ly, 56) * 0.62 + Sample(seed ^ 531, lx, ly, 28) * 0.38;
            double detail = Sample(seed ^ 127, lx, ly, 13) * 0.65 + Sample(seed ^ 991, lx, ly, 6) * 0.35;
            double elevation = broad * 0.78 + detail * 0.22;
            if (elevation < 0.27) return DimensionRegionTerrain.DeepWater;
            if (elevation < 0.35) return DimensionRegionTerrain.CoastalWater;
            if (elevation < 0.39) return DimensionRegionTerrain.Water;
            if (elevation < 0.42) return DimensionRegionTerrain.Shore;
            if (elevation > 0.62 && RidgeField(seed, lx, ly)) return DimensionRegionTerrain.Rock;
            if (elevation > 0.70) return DimensionRegionTerrain.Rock;
            if (elevation > 0.58) return DimensionRegionTerrain.Forest;
            return DimensionRegionTerrain.Land;
        }

        public static bool IsPassable(DimensionRegionTerrain pTerrain)
        {
            return pTerrain == DimensionRegionTerrain.Land || pTerrain == DimensionRegionTerrain.Forest || pTerrain == DimensionRegionTerrain.Shore;
        }

        public static bool IsPassableAt(DimensionSpaceRegion pRegion, int pAbsX, int pAbsY)
        {
            return pRegion != null && pRegion.Contains(pAbsX, pAbsY) && IsPassable(TerrainAt(pRegion, pAbsX, pAbsY));
        }

        private static double Sample(int seed, int x, int y, int spacing)
        {
            int a = x / spacing, b = y / spacing;
            double u = (x % spacing) / (double)spacing, v = (y % spacing) / (double)spacing;
            u = u * u * (3 - 2 * u);
            v = v * v * (3 - 2 * v);
            double low = (1 - u) * Hash(seed, a, b) + u * Hash(seed, a + 1, b);
            double high = (1 - u) * Hash(seed, a, b + 1) + u * Hash(seed, a + 1, b + 1);
            return ((1 - v) * low + v * high) / uint.MaxValue;
        }

        private static bool RidgeField(int seed, int x, int y)
        {
            double ridge = 1d - Math.Abs(Sample(seed ^ 733, x, y, 23) * 2d - 1d);
            return ridge > 0.82;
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
        /// v3 虚拟小地图 → 独立世界：保留全部现役数值字段，只把旧小地图本地储能并入空间钱包并清空虚拟网格。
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

        // 保留带上层地形的完整 id。迁移只解码旧区域覆盖的行，避免为每个维度展开整个旧世界。
        internal static void ValidateRows(DimensionRleTerrainMap map)
        {
            if (map == null) throw new ArgumentNullException(nameof(map));
            if (map.ZonesX <= 0 || map.ZonesY <= 0 || map.TileArray == null || map.TileAmounts == null ||
                map.TileArray.Length != map.HeightTiles || map.TileAmounts.Length != map.HeightTiles || map.TileIds == null)
                throw new InvalidOperationException("SavedMap 尺寸或地形数组无效");
        }

        internal static void CopyRow(DimensionRleTerrainMap map, int y, int left, int width, string[] destination)
        {
            int[] indices = map.TileArray[y];
            int[] amounts = map.TileAmounts[y];
            if (indices == null || amounts == null || indices.Length != amounts.Length)
                throw new InvalidOperationException("SavedMap 第 " + y + " 行 RLE 数组不一致");
            int x = 0;
            for (int k = 0; k < indices.Length; k++)
            {
                int amount = amounts[k];
                if (amount <= 0 || amount > map.WidthTiles - x)
                    throw new InvalidOperationException("SavedMap 第 " + y + " 行 RLE 长度越界");
                int index = indices[k];
                if (index < 0 || index >= map.TileIds.Count || string.IsNullOrEmpty(map.TileIds[index]))
                    throw new InvalidOperationException($"SavedMap 第 {y} 行地形索引或 id 无效: {index}");
                int end = Math.Min(x + amount, left + width);
                for (int src = Math.Max(x, left); src < end; src++)
                    destination[src - left] = map.TileIds[index];
                x += amount;
            }
            if (x != map.WidthTiles) throw new InvalidOperationException("SavedMap 第 " + y + " 行 RLE 未覆盖整行");
        }

        public static string[][] DecodeRows(DimensionRleTerrainMap map, DimensionTerrainPalette palette)
        {
            ValidateRows(map);
            var rows = new string[map.HeightTiles][];
            for (int y = 0; y < rows.Length; y++)
            {
                rows[y] = new string[map.WidthTiles];
                CopyRow(map, y, 0, map.WidthTiles, rows[y]);
            }
            return rows;
        }

        internal static void EncodeRow(string[] pRow, Dictionary<string, int> pIndex, List<string> pTileIds,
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
    }
}
