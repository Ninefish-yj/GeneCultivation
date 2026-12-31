using System;

namespace Code.Combat.Fx.BigFx
{
    /// <summary>整屏级演出所属元素系（决定配色与母题，不绑定具体招式）。</summary>
    public enum BigFxElement
    {
        Thunder = 0,
        Fire = 1,
        Water = 2
    }

    /// <summary>
    /// 整屏级演出的瓦片画布几何口径（纯逻辑，无 Unity / WorldBox 依赖）。
    /// 约定：1 格 = 32 画布像素；单张瓦片画布 256×160（= 8×5 格），大画幅由多张小瓦片拼成，不建单张巨图。
    /// 画布坐标：x 向右、y 向下；世界坐标（Unity，y 向上）换算 = 锚点 + (x/32, -y/32)。
    /// </summary>
    public static class TiledFxGeometry
    {
        public const int TileW = 256;
        public const int TileH = 160;
        public const int PixelsPerTile = 32;
        public const int TilesPerTileX = TileW / PixelsPerTile;
        public const int TilesPerTileY = TileH / PixelsPerTile;

        /// <summary>单条整屏演出允许的最大瓦片列/行/总数（内存与上传预算上限）。</summary>
        public const int MaxTileColumns = 6;
        public const int MaxTileRows = 3;
        public const int MaxTileCount = MaxTileColumns * MaxTileRows;

        /// <summary>覆盖 widthPx 宽需要几列瓦片（至少 1 列，封顶 MaxTileColumns）。</summary>
        public static int ColumnsFor(float pWidthPx)
        {
            if (pWidthPx <= 0f) return 1;
            int n = (int)Math.Ceiling(pWidthPx / TileW);
            if (n < 1) n = 1;
            return Math.Min(n, MaxTileColumns);
        }

        /// <summary>覆盖 heightPx 高需要几行瓦片（至少 1 行，封顶 MaxTileRows）。</summary>
        public static int RowsFor(float pHeightPx)
        {
            if (pHeightPx <= 0f) return 1;
            int n = (int)Math.Ceiling(pHeightPx / TileH);
            if (n < 1) n = 1;
            return Math.Min(n, MaxTileRows);
        }

        public static float ToTiles(float pPx) { return pPx / PixelsPerTile; }

        public static float ToPx(float pTiles) { return pTiles * PixelsPerTile; }

        /// <summary>整条演出的总画布像素宽（列数 × 瓦片宽）。</summary>
        public static float StripWidthPx(int pCols) { return Math.Max(1, pCols) * TileW; }

        /// <summary>整条演出的总画布像素高（行数 × 瓦片高）。</summary>
        public static float StripHeightPx(int pRows) { return Math.Max(1, pRows) * TileH; }
    }
}