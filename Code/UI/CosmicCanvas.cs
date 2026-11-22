// ============================================================
// 文件: CosmicCanvas.cs
// 职责: 星海视觉原子层——色板、程序化纹理、基础绘制
// 说明: 无业务、无状态查询；所有纹理所首次调用生成并缓存，OnGUI 内零 new Texture2D。
//       供排行榜（CultivationRankWindow）与登神录（AbilityCodexPanel）共用。
// 参考: 星海命途界面——深空紫黑 + 双色星云 + 金色星芒 + 建筑剪影 + 暗角
// ============================================================

using System;
using UnityEngine;

namespace Code.UI
{
    public static class CosmicCanvas
    {
        // === 色板（深空紫黑 + 暖金，避免高饱和刺眼）===
        public static readonly Color Void        = new Color(0.043f, 0.027f, 0.078f, 1f);  // #0B0714
        public static readonly Color VoidDeep    = new Color(0.027f, 0.016f, 0.047f, 1f);  // 更暗的底
        public static readonly Color Panel       = new Color(0.082f, 0.055f, 0.133f, 0.94f); // 玻璃底
        public static readonly Color PanelSoft   = new Color(0.118f, 0.082f, 0.196f, 0.72f);
        public static readonly Color PanelActive = new Color(0.165f, 0.118f, 0.235f, 0.96f);
        public static readonly Color Gold        = new Color(0.910f, 0.784f, 0.478f, 1f);  // #E8C87A
        public static readonly Color GoldBright  = new Color(0.957f, 0.875f, 0.659f, 1f);  // #F4DFA8
        public static readonly Color GoldDim     = new Color(0.478f, 0.388f, 0.220f, 1f);
        public static readonly Color Text        = new Color(0.902f, 0.882f, 0.941f, 1f);
        public static readonly Color Body        = new Color(0.718f, 0.690f, 0.784f, 1f);
        public static readonly Color Muted       = new Color(0.486f, 0.459f, 0.565f, 1f);
        public static readonly Color Danger      = new Color(0.831f, 0.416f, 0.416f, 1f);
        public static readonly Color Success     = new Color(0.561f, 0.780f, 0.600f, 1f);
        public static readonly Color Hairline    = new Color(0.910f, 0.784f, 0.478f, 0.16f);
        public static readonly Color HairlineLit = new Color(0.910f, 0.784f, 0.478f, 0.55f);
        public static readonly Color NebulaViolet = new Color(0.286f, 0.153f, 0.443f, 1f);
        public static readonly Color NebulaBlue   = new Color(0.106f, 0.169f, 0.353f, 1f);
        public static readonly Color Silhouette   = new Color(0.055f, 0.031f, 0.102f, 1f);

        private static Texture2D _white, _disc, _glow, _ring, _spark, _diamond, _vignette, _nebula, _skyline;
        private static Font _serif;
        private static bool _serifTried;

        // === 纹理（懒加载 + 缓存）===
        public static Texture2D White
        {
            get { if (_white == null) _white = Solid(); return _white; }
        }
        public static Texture2D Disc
        {
            get
            {
                if (_disc == null) _disc = Build(64, 64, (x, y) =>
                {
                    float d = Norm(x, y, 64);
                    return Mathf.Clamp01((1f - d) * 9f);
                });
                return _disc;
            }
        }
        public static Texture2D Glow
        {
            get
            {
                if (_glow == null) _glow = Build(64, 64, (x, y) =>
                {
                    float d = Norm(x, y, 64);
                    float v = Mathf.Clamp01(1f - d);
                    return v * v * v;
                });
                return _glow;
            }
        }
        public static Texture2D Ring
        {
            get
            {
                if (_ring == null) _ring = Build(64, 64, (x, y) =>
                {
                    float d = Norm(x, y, 64);
                    float a = Mathf.Clamp01(1f - Mathf.Abs(d - 0.84f) / 0.06f);
                    return a * a * (3f - 2f * a);
                });
                return _ring;
            }
        }
        public static Texture2D Spark
        {
            get
            {
                if (_spark == null) _spark = Build(64, 64, (x, y) =>
                {
                    float dx = Mathf.Abs((x + 0.5f - 32f) / 32f);
                    float dy = Mathf.Abs((y + 0.5f - 32f) / 32f);
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float core = Mathf.Clamp01(1f - d / 0.20f);
                    float h = Mathf.Clamp01(1f - dy / 0.045f) * Mathf.Clamp01(1f - dx);
                    float v = Mathf.Clamp01(1f - dx / 0.045f) * Mathf.Clamp01(1f - dy);
                    float diag = Mathf.Clamp01(1f - Mathf.Abs(dx - dy) / 0.05f) * Mathf.Clamp01(1f - d);
                    float diag2 = Mathf.Clamp01(1f - Mathf.Abs(dx + dy - 1f) / 0.05f) * Mathf.Clamp01(1f - d);
                    return Mathf.Max(core, Mathf.Max(h, Mathf.Max(v, Mathf.Max(diag, diag2) * 0.6f)));
                });
                return _spark;
            }
        }
        public static Texture2D Diamond
        {
            get
            {
                if (_diamond == null) _diamond = Build(64, 64, (x, y) =>
                {
                    float dx = Mathf.Abs((x + 0.5f - 32f) / 32f);
                    float dy = Mathf.Abs((y + 0.5f - 32f) / 32f);
                    return Mathf.Clamp01((1f - (dx + dy)) * 10f);
                });
                return _diamond;
            }
        }
        public static Texture2D Vignette
        {
            get
            {
                if (_vignette == null) _vignette = Build(64, 64, (x, y) =>
                {
                    float d = Norm(x, y, 64);
                    return Mathf.Clamp01((d - 0.28f) / 0.72f);
                });
                return _vignette;
            }
        }
        public static Texture2D Nebula
        {
            get { if (_nebula == null) _nebula = BuildNebula(192); return _nebula; }
        }
        public static Texture2D Skyline
        {
            get { if (_skyline == null) _skyline = BuildSkyline(512, 128); return _skyline; }
        }

        /// <summary>标题用衬线字体（宋体优先），失败回退默认字体。</summary>
        public static Font SerifFont
        {
            get
            {
                if (_serifTried) return _serif;
                _serifTried = true;
                try
                {
                    _serif = Font.CreateDynamicFontFromOSFont(new[]
                    {
                        "Source Han Serif SC", "Noto Serif CJK SC", "Songti SC",
                        "SimSun", "STSong", "宋体", "Microsoft YaHei"
                    }, 32);
                }
                catch { _serif = null; }
                return _serif;
            }
        }

        // === 绘制原语 ===

        /// <summary>整窗星海底：底 → 双色星云 → 星点 → 大星芒 → 建筑剪影 → 暗角。</summary>
        public static void DrawBackdrop(Rect r, float starX01 = 0.74f, float starY01 = 0.20f, float dim = 0f)
        {
            Color prev = GUI.color;
            GUI.color = Void;
            GUI.DrawTexture(r, White);

            if (Nebula != null)
            {
                GUI.color = new Color(NebulaViolet.r, NebulaViolet.g, NebulaViolet.b, 0.60f);
                GUI.DrawTexture(new Rect(r.x - r.width * 0.18f, r.y - r.height * 0.30f,
                    r.width * 0.95f, r.height * 0.95f), Nebula);
                GUI.color = new Color(NebulaBlue.r, NebulaBlue.g, NebulaBlue.b, 0.50f);
                GUI.DrawTexture(new Rect(r.x + r.width * 0.34f, r.y - r.height * 0.22f,
                    r.width * 0.86f, r.height * 0.86f), Nebula);
            }

            DrawStars(r);
            DrawStarBurst(new Vector2(r.x + r.width * starX01, r.y + r.height * starY01),
                Mathf.Min(r.width, r.height) * 0.34f, 0.90f);
            DrawSkyline(r);
            DrawVignette(r, 0.62f);

            if (dim > 0.001f)
            {
                GUI.color = new Color(0f, 0f, 0f, Mathf.Clamp01(dim));
                GUI.DrawTexture(r, White);
            }
            GUI.color = prev;
        }

        /// <summary>确定性星点（不随时间闪烁，避免每帧不同）。</summary>
        public static void DrawStars(Rect r)
        {
            Color prev = GUI.color;
            for (int i = 0; i < 14; i++)
            {
                int h = (i * 73856093) ^ 0x5F3759DF;
                float fx = ((h & 0xFFFF) / 65535f);
                float fy = (((h >> 8) & 0xFFFF) / 65535f);
                float a = 0.18f + ((h >> 4) & 7) * 0.045f;
                float sz = ((h >> 7) & 3) == 0 ? 9f : 5f;
                GUI.color = new Color(GoldBright.r, GoldBright.g, GoldBright.b, a);
                GUI.DrawTexture(new Rect(r.x + fx * r.width, r.y + fy * r.height * 0.72f, sz, sz), Spark);
            }
            GUI.color = prev;
        }

        /// <summary>金色星芒：三层同心环 + 大型十字/斜向光芒 + 亮核。</summary>
        public static void DrawStarBurst(Vector2 center, float radius, float alpha)
        {
            if (radius <= 1f) return;
            Color prev = GUI.color;

            DrawHalo(center, radius * 0.98f, new Color(Gold.r, Gold.g, Gold.b, 0.10f * alpha));
            DrawHalo(center, radius * 0.66f, new Color(Gold.r, Gold.g, Gold.b, 0.20f * alpha));
            DrawHalo(center, radius * 0.36f, new Color(GoldBright.r, GoldBright.g, GoldBright.b, 0.34f * alpha));

            GUI.color = new Color(Gold.r, Gold.g, Gold.b, 0.42f * alpha);
            GUI.DrawTexture(new Rect(center.x - radius, center.y - radius, radius * 2f, radius * 2f), Spark);
            GUI.color = new Color(GoldBright.r, GoldBright.g, GoldBright.b, 0.85f * alpha);
            float core = radius * 0.22f;
            GUI.DrawTexture(new Rect(center.x - core, center.y - core, core * 2f, core * 2f), Glow);
            GUI.color = prev;
        }

        public static void DrawHalo(Vector2 center, float radius, Color c)
        {
            Color prev = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(new Rect(center.x - radius, center.y - radius, radius * 2f, radius * 2f), Ring);
            GUI.color = prev;
        }

        /// <summary>底部建筑剪影：塔柱 + 拱门 + 地平线。</summary>
        public static void DrawSkyline(Rect r)
        {
            if (Skyline == null) return;
            Color prev = GUI.color;
            GUI.color = Silhouette;
            float h = r.height * 0.34f;
            GUI.DrawTexture(new Rect(r.x, r.yMax - h, r.width, h), Skyline);
            GUI.color = new Color(0f, 0f, 0f, 0.35f);
            GUI.DrawTexture(new Rect(r.x, r.yMax - 2f, r.width, 2f), White);
            GUI.color = prev;
        }

        public static void DrawVignette(Rect r, float strength)
        {
            Color prev = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, Mathf.Clamp01(strength));
            GUI.DrawTexture(r, Vignette);
            GUI.color = prev;
        }

        /// <summary>玻璃卡：外层描边 + 内层填充，圆角由 DSUIRoundArt 九宫格保证。</summary>
        public static void DrawGlass(Rect r, Color fill, Color border, float radius = 8f, float borderW = 1f)
        {
            if (border.a > 0.001f) DSUIRoundArt.DrawRound(r, border, radius + 0.5f, 16);
            Rect inner = new Rect(r.x + borderW, r.y + borderW, r.width - borderW * 2f, r.height - borderW * 2f);
            if (inner.width > 1f && inner.height > 1f)
                DSUIRoundArt.DrawRound(inner, fill, radius, 16);
        }

        public static void DrawDiamond(Rect r, Color c)
        {
            Color prev = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, Diamond);
            GUI.color = prev;
        }

        public static void DrawDiamondOutline(Rect r, Color c, float thickness = 1f)
        {
            // 用两层菱形叠出空心效果：外层描边色，内层底色调
            Color prev = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, Diamond);
            float inset = Mathf.Max(1f, thickness);
            if (r.width > inset * 2f + 1f)
            {
                GUI.color = Void;
                GUI.DrawTexture(new Rect(r.x + inset, r.y + inset, r.width - inset * 2f, r.height - inset * 2f), Diamond);
            }
            GUI.color = prev;
        }

        public static void DrawHLine(Rect r, Color c)
        {
            Color prev = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(new Rect(r.x, r.y, r.width, 1f), White);
            GUI.color = prev;
        }

        public static void DrawVLine(Rect r, Color c)
        {
            Color prev = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(new Rect(r.x, r.y, 1f, r.height), White);
            GUI.color = prev;
        }

        // === 纹理生成 ===

        private static Texture2D Solid()
        {
            var px = new Color32[16];
            for (int i = 0; i < 16; i++) px[i] = new Color32(255, 255, 255, 255);
            return Upload(4, 4, px);
        }

        private static Texture2D Build(int w, int h, Func<int, int, float> alpha)
        {
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    px[y * w + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Clamp01(alpha(x, y)) * 255f));
            return Upload(w, h, px);
        }

        private static Texture2D Upload(int w, int h, Color32[] px)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            t.SetPixels32(px);
            t.Apply(false, false);
            return t;
        }

        private static float Norm(int x, int y, int size)
        {
            float half = size * 0.5f;
            float dx = (x + 0.5f - half) / half;
            float dy = (y + 0.5f - half) / half;
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        private static Texture2D BuildNebula(int size)
        {
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = x / (float)size;
                    float ny = y / (float)size;
                    float n = 0.55f * Noise(nx * 3.1f, ny * 3.1f, 11)
                            + 0.28f * Noise(nx * 7.3f, ny * 7.3f, 23)
                            + 0.17f * Noise(nx * 15.7f, ny * 15.7f, 37);
                    float dx = nx - 0.70f;
                    float dy = ny - 0.26f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float mask = Mathf.Clamp01(1f - d / 0.80f);
                    float a = Mathf.Clamp01((n - 0.30f) * 2.1f) * mask;
                    px[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            return Upload(size, size, px);
        }

        private static float Noise(float x, float y, int seed)
        {
            int xi = Mathf.FloorToInt(x);
            int yi = Mathf.FloorToInt(y);
            float fx = x - xi;
            float fy = y - yi;
            float u = fx * fx * (3f - 2f * fx);
            float v = fy * fy * (3f - 2f * fy);
            float a = Hash(xi, yi, seed);
            float b = Hash(xi + 1, yi, seed);
            float c = Hash(xi, yi + 1, seed);
            float d = Hash(xi + 1, yi + 1, seed);
            return Mathf.Lerp(Mathf.Lerp(a, b, u), Mathf.Lerp(c, d, u), v);
        }

        private static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + seed * 1442695041;
                h = (h ^ (h >> 13)) * 1274126177;
                h ^= h >> 16;
                return (h & 0x7FFFFFFF) / (float)0x7FFFFFFF;
            }
        }

        private static Texture2D BuildSkyline(int w, int h)
        {
            var px = new Color32[w * h];
            // 塔：中心 x、半宽、高、是否拱门
            int[,] towers =
            {
                { 30, 20, 92, 0 }, { 82, 34, 64, 1 }, { 168, 12, 56, 0 },
                { 208, 24, 40, 0 }, { 290, 16, 80, 0 }, { 338, 40, 50, 1 },
                { 452, 18, 66, 0 }, { 500, 26, 34, 0 }
            };
            int archTowerCx = 0, archTowerHalf = 0, archTowerH = 0, archCx2 = 0, archHalf2 = 0, archH2 = 0;
            for (int t = 0; t < towers.GetLength(0); t++)
            {
                if (towers[t, 3] == 1)
                {
                    if (archTowerCx == 0) { archTowerCx = towers[t, 0]; archTowerHalf = towers[t, 1]; archTowerH = towers[t, 2]; }
                    else { archCx2 = towers[t, 0]; archHalf2 = towers[t, 1]; archH2 = towers[t, 2]; }
                }
            }

            for (int x = 0; x < w; x++)
            {
                float ground = h * 0.17f;
                for (int y = 0; y < h; y++)
                {
                    float yy = y;
                    bool solid = yy < ground;
                    for (int t = 0; t < towers.GetLength(0); t++)
                    {
                        int cx = towers[t, 0], half = towers[t, 1], th = towers[t, 2];
                        if (Mathf.Abs(x - cx) > half) continue;
                        if (yy < th) solid = true;
                        // 塔尖三角
                        float peakBase = th - half * 0.9f;
                        if (yy >= peakBase && yy < th + 6f)
                        {
                            float k = 1f - (yy - peakBase) / (th + 6f - peakBase);
                            if (Mathf.Abs(x - cx) <= half * k) solid = true;
                        }
                    }
                    // 挖拱门（塔身下部椭圆）
                    solid = ArchCut(x, y, archTowerCx, archTowerHalf, archTowerH, solid);
                    solid = ArchCut(x, y, archCx2, archHalf2, archH2, solid);
                    px[y * w + x] = solid
                        ? new Color32(255, 255, 255, 255)
                        : new Color32(255, 255, 255, 0);
                }
            }
            return Upload(w, h, px);
        }

        private static bool ArchCut(int x, int y, int cx, int half, int towerH, bool solid)
        {
            if (cx <= 0 || half <= 0) return solid;
            float aw = half * 0.85f;
            float ah = towerH * 0.42f;
            if (Mathf.Abs(x - cx) > aw * 0.5f) return solid;
            if (y < ah) return false;
            float dx = x - cx;
            if (y >= ah && dx * dx + (y - ah) * (y - ah) < (aw * 0.5f) * (aw * 0.5f)) return false;
            return solid;
        }
    }
}
