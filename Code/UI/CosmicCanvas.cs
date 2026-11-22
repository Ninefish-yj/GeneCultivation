// ============================================================
// 文件: CosmicCanvas.cs
// 职责: 星海视觉原子层——色板、程序化纹理、基础绘制
// 说明: 无业务、无状态查询；所有纹理所首次调用生成并缓存，OnGUI 内零 new Texture2D。
//       供排行榜（CultivationRankWindow）与登神录（AbilityCodexPanel）共用。
// v0.59.16 重做：
//   1) 所有背景绘制统一进 GUI.BeginClip，星云/星芒不再溢出窗口盖到地图上（此前外扩 rect 直接画到屏幕）；
//   2) 星海底改为「纵向渐变 + 三团星云 + 双层星点 + 大星芒（环 + 十字光 + 亮核）」，明度层次拉开；
//   3) 新增玻璃面板（含顶部高光/四角刻度）、半环、发丝分隔带菱形等母题。
// ============================================================

using System;
using UnityEngine;

namespace Code.UI
{
    public static class CosmicCanvas
    {
        // === 色板（深空蓝紫 + 暖金）===
        public static readonly Color Void        = new Color(0.031f, 0.027f, 0.063f, 1f);  // #080710 天顶
        public static readonly Color VoidDeep    = new Color(0.016f, 0.012f, 0.035f, 1f);  // 更暗的底
        public static readonly Color VoidLift    = new Color(0.086f, 0.055f, 0.145f, 1f);  // #160E25 近地平线提亮
        public static readonly Color Panel       = new Color(0.075f, 0.055f, 0.125f, 0.92f);
        public static readonly Color PanelSoft   = new Color(0.125f, 0.090f, 0.200f, 0.70f);
        public static readonly Color PanelActive = new Color(0.180f, 0.135f, 0.075f, 0.92f); // 选中：金褐暗染
        public static readonly Color Gold        = new Color(0.910f, 0.784f, 0.478f, 1f);   // #E8C87A
        public static readonly Color GoldBright  = new Color(0.980f, 0.902f, 0.690f, 1f);   // #FAE6B0
        public static readonly Color GoldDim     = new Color(0.529f, 0.435f, 0.255f, 1f);
        public static readonly Color Text        = new Color(0.933f, 0.914f, 0.965f, 1f);
        public static readonly Color Body        = new Color(0.741f, 0.714f, 0.804f, 1f);
        public static readonly Color Muted       = new Color(0.510f, 0.478f, 0.596f, 1f);
        public static readonly Color Danger      = new Color(0.831f, 0.416f, 0.416f, 1f);
        public static readonly Color Success     = new Color(0.561f, 0.780f, 0.600f, 1f);
        public static readonly Color Hairline    = new Color(0.910f, 0.784f, 0.478f, 0.18f);
        public static readonly Color HairlineLit = new Color(0.980f, 0.902f, 0.690f, 0.65f);
        public static readonly Color NebulaViolet = new Color(0.353f, 0.169f, 0.545f, 1f);
        public static readonly Color NebulaBlue   = new Color(0.110f, 0.196f, 0.427f, 1f);
        public static readonly Color NebulaWarm   = new Color(0.545f, 0.353f, 0.180f, 1f);
        public static readonly Color Silhouette   = new Color(0.043f, 0.031f, 0.078f, 1f);
        public static readonly Color SkyRim       = new Color(0.910f, 0.784f, 0.478f, 0.10f);

        private static Texture2D _white, _disc, _glow, _ring, _spark, _diamond, _vignette, _nebula, _skyline, _vgGrad;
        private static Font _serif;
        private static bool _serifTried;

        // === 裁剪作用域：保证成对 EndClip，异常也不会泄漏 GUIClip ===
        public struct ClipScope : IDisposable
        {
            private readonly bool _on;
            private ClipScope(bool pOn) { _on = pOn; }
            public static ClipScope Begin(Rect r)
            {
                bool on = r.width > 1f && r.height > 1f;
                if (on) GUI.BeginClip(r);
                return new ClipScope(on);
            }
            public void Dispose() { if (_on) GUI.EndClip(); }
        }

        // === 纹理（懒加载 + 缓存）===
        private static Texture2D _panelTex;
        /// <summary>
        /// v0.59.22：9 段切片用的玻璃面板贴图（48×48，圆角 10，1px 金色发丝边 + 顶部内高光）。
        /// 供 GUIStyle 当 normal.background 用——GUILayout 流式页签（超能/统计/宗门/灾变/神力）
        /// 之前用的是 Unity 默认 "box"（深灰方角），和星海主题完全不是一套。
        /// 注意：必须带真实颜色（不能只做 alpha 遮罩），因为 9 段切片不能被 GUI.color 染出边框色。
        /// </summary>
        public static Texture2D PanelTex
        {
            get
            {
                if (_panelTex == null) _panelTex = RoundedTex(48, 10f, Panel, Hairline, 0.055f);
                return _panelTex;
            }
        }

        private static Texture2D[] _pillTex;
        /// <summary>
        /// v0.59.23：胶囊按钮底（九段切片，圆角 8）：0=常态 1=悬停 2=按下。
        /// 页签内的行内按钮原来直接拿 label 样式当按钮，等于没有底——所以才"违和"。
        /// </summary>
        public static Texture2D PillTex(int kind)
        {
            if (_pillTex == null) _pillTex = new Texture2D[3];
            int i = Mathf.Clamp(kind, 0, 2);
            if (_pillTex[i] != null) return _pillTex[i];
            Color fill, edge;
            switch (i)
            {
                case 1:
                    fill = new Color(0.150f, 0.110f, 0.235f, 0.96f);
                    edge = new Color(Gold.r, Gold.g, Gold.b, 0.62f);
                    break;
                case 2:
                    fill = new Color(0.235f, 0.175f, 0.095f, 0.98f);
                    edge = Gold;
                    break;
                default:
                    fill = new Color(0.105f, 0.078f, 0.170f, 0.92f);
                    edge = new Color(Gold.r, Gold.g, Gold.b, 0.30f);
                    break;
            }
            _pillTex[i] = RoundedTex(32, 8f, fill, edge, 0.06f);
            return _pillTex[i];
        }

        /// <summary>生成一张圆角矩形贴图（9 段切片用）：填充 + 1px 边 + 可选顶部内高光。</summary>
        private static Texture2D RoundedTex(int size, float radius, Color fill, Color edge, float highLight)
        {
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = RoundDist(x, y, size, radius);
                    Color c;
                    if (d > 0.55f) c = new Color(0f, 0f, 0f, 0f);
                    else if (d > -1.1f) c = edge;
                    else c = fill;
                    if (highLight > 0f && c.a > 0f && d <= -1.1f && y > size - 8)
                    {
                        float k = Mathf.Clamp01((y - (size - 8)) / 6f) * highLight;
                        c = Color.Lerp(c, new Color(c.r + 0.16f, c.g + 0.14f, c.b + 0.20f, c.a), k);
                    }
                    px[y * size + x] = c;
                }
            }
            return Upload(size, size, px);
        }

        /// <summary>圆角矩形有符号距离（&lt;0 在内部）。</summary>
        private static float RoundDist(int x, int y, int size, float radius)
        {
            float half = size * 0.5f;
            float cxp = Mathf.Abs(x + 0.5f - half) - (half - radius);
            float cyp = Mathf.Abs(y + 0.5f - half) - (half - radius);
            float ox = Mathf.Max(cxp, 0f), oy = Mathf.Max(cyp, 0f);
            return Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(cxp, cyp), 0f) - radius;
        }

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
                if (_ring == null) _ring = Build(128, 128, (x, y) =>
                {
                    float d = Norm(x, y, 128);
                    float a = Mathf.Clamp01(1f - Mathf.Abs(d - 0.92f) / 0.035f);
                    return a * a * (3f - 2f * a);
                });
                return _ring;
            }
        }
        public static Texture2D Spark
        {
            get
            {
                if (_spark == null) _spark = Build(128, 128, (x, y) =>
                {
                    float dx = Mathf.Abs((x + 0.5f - 64f) / 64f);
                    float dy = Mathf.Abs((y + 0.5f - 64f) / 64f);
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float core = Mathf.Clamp01(1f - d / 0.16f);
                    float h = Mathf.Clamp01(1f - dy / 0.022f) * Mathf.Clamp01(1f - dx);
                    float v = Mathf.Clamp01(1f - dx / 0.022f) * Mathf.Clamp01(1f - dy);
                    float diag = Mathf.Clamp01(1f - Mathf.Abs(dx - dy) / 0.028f) * Mathf.Clamp01(1f - d);
                    float diag2 = Mathf.Clamp01(1f - Mathf.Abs(dx + dy - 1f) / 0.028f) * Mathf.Clamp01(1f - d);
                    return Mathf.Max(core, Mathf.Max(h, Mathf.Max(v, Mathf.Max(diag, diag2) * 0.55f)));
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
                    return Mathf.Clamp01((d - 0.30f) / 0.70f);
                });
                return _vignette;
            }
        }
        public static Texture2D Nebula
        {
            get { if (_nebula == null) _nebula = BuildNebula(256); return _nebula; }
        }
        public static Texture2D Skyline
        {
            get { if (_skyline == null) _skyline = BuildSkyline(512, 128); return _skyline; }
        }
        /// <summary>纵向渐变（天顶暗 → 地平线提亮），叠在星云下面拉开层次。</summary>
        public static Texture2D VGrad
        {
            // Unity 纹理 (0,0) 在左下：y=0 行是画面底部，故用 (h-1-y) 让底部更亮
            get { if (_vgGrad == null) _vgGrad = Build(4, 128, (x, y) => (127f - y) / 127f); return _vgGrad; }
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

        /// <summary>整窗星海底（自动裁剪到 r 内，绝不外溢）：渐变 → 三团星云 → 星点 → 大星芒 → 剪影 → 暗角。</summary>
        public static void DrawBackdrop(Rect r, float starX01 = 0.74f, float starY01 = 0.20f, float dim = 0f, bool withBurst = true)
        {
            if (r.width <= 1f || r.height <= 1f) return;
            Color prev = GUI.color;
            using (ClipScope.Begin(r))
            {
                Rect local = new Rect(0f, 0f, r.width, r.height);
                GUI.color = VoidDeep;
                GUI.DrawTexture(local, White);

                // 纵向渐变：底部抬起一点紫，避免整片死黑
                GUI.color = new Color(VoidLift.r, VoidLift.g, VoidLift.b, 0.85f);
                GUI.DrawTexture(local, VGrad);

                DrawNebulae(local);
                DrawStars(local);
                // v0.59.18：允许关掉窗口级星芒——页面自己要画主徽记时，两团叠在一起会变成"双眼"
                if (withBurst)
                {
                    DrawStarBurst(new Vector2(local.width * starX01, local.height * starY01),
                        Mathf.Min(local.width, local.height) * 0.26f, 0.85f);
                }
                DrawSkyline(local);
                DrawVignette(local, 0.55f);

                if (dim > 0.001f)
                {
                    GUI.color = new Color(0f, 0f, 0f, Mathf.Clamp01(dim));
                    GUI.DrawTexture(local, White);
                }
            }
            GUI.color = prev;
        }

        /// <summary>三团星云：左上紫、右上蓝、右下暖金（对应星芒位置，形成冷暖对比）。</summary>
        public static void DrawNebulae(Rect r)
        {
            if (Nebula == null) return;
            Color prev = GUI.color;

            GUI.color = new Color(NebulaViolet.r, NebulaViolet.g, NebulaViolet.b, 0.55f);
            GUI.DrawTexture(new Rect(-r.width * 0.28f, -r.height * 0.42f, r.width * 1.10f, r.height * 1.10f), Nebula);

            GUI.color = new Color(NebulaBlue.r, NebulaBlue.g, NebulaBlue.b, 0.55f);
            GUI.DrawTexture(new Rect(r.width * 0.38f, -r.height * 0.30f, r.width * 0.95f, r.height * 1.00f), Nebula);

            GUI.color = new Color(NebulaWarm.r, NebulaWarm.g, NebulaWarm.b, 0.22f);
            GUI.DrawTexture(new Rect(r.width * 0.30f, r.height * 0.16f, r.width * 0.85f, r.height * 0.85f), Nebula);

            GUI.color = prev;
        }

        /// <summary>确定性星点（不随时间闪烁）；两层：细密小星 + 少量亮星。</summary>
        public static void DrawStars(Rect r)
        {
            Color prev = GUI.color;
            for (int i = 0; i < 42; i++)
            {
                int h = (i * 73856093) ^ 0x5F3759DF ^ (i * 19349663);
                float fx = ((h & 0xFFFF) / 65535f);
                float fy = (((h >> 9) & 0xFFFF) / 65535f);
                float a = 0.16f + ((h >> 4) & 7) * 0.055f;
                float sz = ((h >> 7) & 3) == 0 ? 7f : 3.5f;
                GUI.color = new Color(GoldBright.r, GoldBright.g, GoldBright.b, a);
                GUI.DrawTexture(new Rect(fx * r.width, fy * r.height * 0.86f, sz, sz), Spark);
            }
            for (int i = 0; i < 7; i++)
            {
                int h = (i * 1274126177) ^ 0x2545F491;
                float fx = ((h & 0xFFFF) / 65535f);
                float fy = (((h >> 11) & 0xFFFF) / 65535f);
                float sz = 11f + (h & 3) * 3f;
                GUI.color = new Color(1f, 0.97f, 0.90f, 0.5f);
                GUI.DrawTexture(new Rect(fx * r.width - sz * 0.5f, fy * r.height * 0.9f - sz * 0.5f, sz, sz), Spark);
            }
            GUI.color = prev;
        }

        /// <summary>金色星芒：三层同心环 + 大型十字/斜向光芒 + 亮核 + 环绕光点。</summary>
        public static void DrawStarBurst(Vector2 center, float radius, float alpha)
        {
            if (radius <= 1f) return;
            Color prev = GUI.color;

            // 外发光（大范围柔和）
            GUI.color = new Color(Gold.r, Gold.g, Gold.b, 0.055f * alpha);
            float halo = radius * 1.55f;
            GUI.DrawTexture(new Rect(center.x - halo, center.y - halo, halo * 2f, halo * 2f), Glow);

            DrawHalo(center, radius * 1.00f, new Color(Gold.r, Gold.g, Gold.b, 0.16f * alpha));
            DrawHalo(center, radius * 0.74f, new Color(Gold.r, Gold.g, Gold.b, 0.22f * alpha));
            DrawHalo(center, radius * 0.48f, new Color(GoldBright.r, GoldBright.g, GoldBright.b, 0.30f * alpha));

            // 光芒本体（Spark 自带十字 + 斜向臂，拉伸后即长光芒）
            GUI.color = new Color(Gold.r, Gold.g, Gold.b, 0.28f * alpha);
            GUI.DrawTexture(new Rect(center.x - radius * 1.35f, center.y - radius * 1.35f, radius * 2.7f, radius * 2.7f), Spark);
            GUI.color = new Color(GoldBright.r, GoldBright.g, GoldBright.b, 0.55f * alpha);
            GUI.DrawTexture(new Rect(center.x - radius * 0.62f, center.y - radius * 0.62f, radius * 1.24f, radius * 1.24f), Spark);

            // 亮核
            GUI.color = new Color(1f, 0.96f, 0.86f, 0.92f * alpha);
            float core = Mathf.Max(3f, radius * 0.14f);
            GUI.DrawTexture(new Rect(center.x - core, center.y - core, core * 2f, core * 2f), Glow);

            // 环绕光点（命途感）
            for (int i = 0; i < 8; i++)
            {
                float ang = (i / 8f) * Mathf.PI * 2f + 0.35f;
                float rr = radius * (i % 2 == 0 ? 1.28f : 1.52f);
                float sx = center.x + Mathf.Cos(ang) * rr;
                float sy = center.y + Mathf.Sin(ang) * rr;
                float sz = i % 2 == 0 ? 7f : 5f;
                GUI.color = new Color(GoldBright.r, GoldBright.g, GoldBright.b, 0.45f * alpha);
                GUI.DrawTexture(new Rect(sx - sz * 0.5f, sy - sz * 0.5f, sz, sz), Spark);
            }
            GUI.color = prev;
        }

        public static void DrawHalo(Vector2 center, float radius, Color c)
        {
            Color prev = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(new Rect(center.x - radius, center.y - radius, radius * 2f, radius * 2f), Ring);
            GUI.color = prev;
        }

        /// <summary>半环（上/下半圆），用作节点链上方的轨道装饰。</summary>
        public static void DrawHalfRing(Rect r, Color c, bool top)
        {
            if (r.width <= 2f || r.height <= 2f) return;
            Color prev = GUI.color;
            GUI.color = c;
            Rect clip = top
                ? new Rect(r.x, r.y, r.width, r.height * 0.5f)
                : new Rect(r.x, r.y + r.height * 0.5f, r.width, r.height * 0.5f);
            using (ClipScope.Begin(clip))
            {
                Vector2 off = top ? Vector2.zero : new Vector2(0f, -r.height * 0.5f);
                GUI.DrawTexture(new Rect(off.x, off.y, r.width, r.height), Ring);
            }
            GUI.color = prev;
        }

        /// <summary>底部建筑剪影：塔柱 + 拱门 + 地平线（带一圈极淡金色轮廓光）。</summary>
        public static void DrawSkyline(Rect r)
        {
            if (Skyline == null) return;
            Color prev = GUI.color;
            float h = Mathf.Min(r.height * 0.34f, 220f);
            GUI.color = Silhouette;
            GUI.DrawTexture(new Rect(r.x, r.yMax - h, r.width, h), Skyline);
            GUI.color = SkyRim;
            GUI.DrawTexture(new Rect(r.x, r.yMax - 1f, r.width, 1f), White);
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

        /// <summary>玻璃面板：描边 + 填充 + 顶部内高光，比纯色块多一层体积感。</summary>
        public static void DrawGlassPanel(Rect r, Color fill, Color border, float radius = 10f)
        {
            DrawGlass(r, fill, border, radius, 1f);
            Color prev = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, 0.05f);
            GUI.DrawTexture(new Rect(r.x + radius, r.y + 1f, Mathf.Max(0f, r.width - radius * 2f), 1f), White);
            GUI.color = prev;
        }

        /// <summary>发丝线中央带一枚小菱形（参考图的制表线母题）。</summary>
        public static void DrawHairlineWithDiamond(Rect r, Color c, float diamondSize = 5f)
        {
            float cy = r.y + r.height * 0.5f;
            float gap = diamondSize * 1.6f;
            Color prev = GUI.color;
            GUI.color = c;
            float half = r.width * 0.5f;
            GUI.DrawTexture(new Rect(r.x, cy, Mathf.Max(0f, half - gap), 1f), White);
            GUI.DrawTexture(new Rect(r.x + half + gap, cy, Mathf.Max(0f, half - gap), 1f), White);
            GUI.color = prev;
            DrawDiamond(new Rect(r.center.x - diamondSize * 0.5f, cy - diamondSize * 0.5f, diamondSize, diamondSize), c);
        }

        /// <summary>四角直角刻度（HUD 边框签名元素）。</summary>
        public static void DrawCornerBrackets(Rect r, Color c, float len, float t = 2f)
        {
            Color prev = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(new Rect(r.x, r.y, len, t), White);
            GUI.DrawTexture(new Rect(r.x, r.y, t, len), White);
            GUI.DrawTexture(new Rect(r.xMax - len, r.y, len, t), White);
            GUI.DrawTexture(new Rect(r.xMax - t, r.y, t, len), White);
            GUI.DrawTexture(new Rect(r.x, r.yMax - t, len, t), White);
            GUI.DrawTexture(new Rect(r.x, r.yMax - len, t, len), White);
            GUI.DrawTexture(new Rect(r.xMax - len, r.yMax - t, len, t), White);
            GUI.DrawTexture(new Rect(r.xMax - t, r.yMax - len, t, len), White);
            GUI.color = prev;
        }

        public static void DrawDiamond(Rect r, Color c)
        {
            Color prev = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, Diamond);
            GUI.color = prev;
        }

        /// <summary>菱形 + 背部柔光（选中态用）。</summary>
        public static void DrawDiamondGlow(Rect r, Color c, Color glow)
        {
            Color prev = GUI.color;
            float pad = r.width * 1.9f;
            GUI.color = glow;
            GUI.DrawTexture(new Rect(r.center.x - pad, r.center.y - pad, pad * 2f, pad * 2f), Glow);
            GUI.color = prev;
            DrawDiamond(r, c);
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
                GUI.color = new Color(VoidDeep.r, VoidDeep.g, VoidDeep.b, 1f);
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
                    float n = 0.50f * Noise(nx * 2.6f, ny * 2.6f, 11)
                            + 0.30f * Noise(nx * 6.1f, ny * 6.1f, 23)
                            + 0.20f * Noise(nx * 13.7f, ny * 13.7f, 37);
                    float dx = nx - 0.62f;
                    float dy = ny - 0.30f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float mask = Mathf.Clamp01(1f - d / 0.92f);
                    // 提高中段对比，让星云有"丝"的走向而不是一片灰雾
                    float a = Mathf.Clamp01((n - 0.24f) * 2.6f) * mask;
                    a = a * a * (3f - 2f * a);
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
