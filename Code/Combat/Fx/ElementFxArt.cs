// ============================================================
// 原素专属图元（v0.28.58）
// 目的：不再让所有招式共用 Sparks/HitStars/Burst 这几个"通用件"，
//       每个原素有自己的火星、爆点形状（程序化生成、缓存、无外部素材）。
// ============================================================

using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class ElementFxArt
    {
        private const int S = 48;   // v0.29.1：火星纹理放大到 48px，避免"小图放大"的糊感
        private static readonly Dictionary<string, Sprite[]> _sparks = new Dictionary<string, Sprite[]>();
        private static readonly Dictionary<string, Sprite> _bursts = new Dictionary<string, Sprite>();

        /// <summary>原素的火星（3 帧随机取，形状随原素）</summary>
        public static Sprite[] Sparks(string pElement)
        {
            string key = string.IsNullOrEmpty(pElement) ? "default" : pElement;
            Sprite[] arr;
            if (_sparks.TryGetValue(key, out arr)) return arr;
            arr = new Sprite[3];
            for (int i = 0; i < 3; i++) arr[i] = BuildSpark(key, i);
            _sparks[key] = arr;
            return arr;
        }

        /// <summary>原素的爆点</summary>
        public static Sprite Burst(string pElement)
        {
            string key = string.IsNullOrEmpty(pElement) ? "default" : pElement;
            Sprite sp;
            if (_bursts.TryGetValue(key, out sp)) return sp;
            sp = BuildBurst(key);
            _bursts[key] = sp;
            return sp;
        }

        /// <summary>v0.28.61：带"厚度"的图元绘制——中心高光、内描边、边缘冷透光，
        /// 用来摆脱"纯白剪影贴图"的平面感（着色由粒子 color 再乘，所以这里给亮度层次即可）。</summary>
        private static Sprite Make(int w, int h, System.Func<int, int, float> pAlpha)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,   // v0.30.4：Point 放大成大色块，改平滑
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            var px = new Color32[w * h];
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float maxR = Mathf.Min(cx, cy);
            int grainSeed = (w * 31 + h * 17) & 255;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float a = Mathf.Clamp01(pAlpha(x, y));
                    if (a <= 0.001f) { px[y * w + x] = new Color32(255, 255, 255, 0); continue; }

                    // 距离归一（0=中心 1=边缘）
                    float dx = (x - cx) / Mathf.Max(1f, maxR);
                    float dy = (y - cy) / Mathf.Max(1f, maxR);
                    float r = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));

                    // ① 中心高光：越靠中心越亮
                    float core = Mathf.Lerp(1.30f, 0.92f, r);
                    // ② 内描边：a 处于"半透边缘"的窄带提亮，形成轮廓线
                    float rim = Mathf.Clamp01(1f - Mathf.Abs(a - 0.55f) / 0.18f) * 0.55f;
                    // ③ 边缘透光：外沿略偏冷（蓝白），模拟发光边
                    float edge = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 1f, r)) * 0.12f;
                    // ④ 细颗粒：避免大面积纯色像色块
                    float grain = ((x * 13 + y * 7 + grainSeed) & 7) / 7f - 0.5f;

                    float lum = Mathf.Clamp(core + rim + edge + grain * 0.06f, 0.75f, 1.45f);
                    byte R = (byte)Mathf.Clamp(255f * lum, 0f, 255f);
                    byte G = (byte)Mathf.Clamp(255f * (lum - edge * 0.6f), 0f, 255f);
                    byte B = (byte)Mathf.Clamp(255f * (lum + edge), 0f, 255f);
                    px[y * w + x] = new Color32(R, G, B, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        // ---- 火星：不同原素不同轮廓 ----
        private static readonly Dictionary<string, Sprite> _rings = new Dictionary<string, Sprite>();

        /// <summary>v0.28.63：原素专属环形（边缘按原素起伏：火锯齿、冰六边、雷折线、木螺旋…）</summary>
        public static Sprite Ring(string pElement)
        {
            string key = string.IsNullOrEmpty(pElement) ? "default" : pElement;
            Sprite sp;
            if (_rings.TryGetValue(key, out sp)) return sp;
            sp = BuildRing(key);
            _rings[key] = sp;
            return sp;
        }

        private static Sprite BuildRing(string el)
        {
            const int R = 96;
            return Make(R, R, (x, y) =>
            {
                float c = (R - 1) * 0.5f;
                float nx = (x - c) / c, ny = (y - c) / c;
                float d = Mathf.Sqrt(nx * nx + ny * ny);
                float ang = Mathf.Atan2(ny, nx);
                float baseR = 0.74f;
                float wobble;
                switch (el)
                {
                    case "fire": wobble = 0.05f * Mathf.Sin(ang * 9f + d * 12f); break;      // 火：锯齿起伏
                    case "ice": wobble = 0.05f * Mathf.Cos(ang * 6f); break;                 // 冰：六角
                    case "thunder": wobble = 0.07f * Mathf.Sign(Mathf.Sin(ang * 4f)); break; // 雷：折线
                    case "wood": wobble = 0.05f * Mathf.Sin(ang * 2f + d * 8f); break;       // 木：螺旋
                    case "earth": wobble = 0.045f * Mathf.Cos(ang * 4f); break;              // 土：方形
                    case "metal": wobble = 0.05f * Mathf.Cos(ang * 8f); break;               // 金：八棱
                    case "water": wobble = 0.045f * Mathf.Sin(ang * 3f + d * 6f); break;     // 水：波纹
                    case "wind": wobble = 0.06f * Mathf.Sin(ang * 2f); break;                // 风：双弧
                    case "light": wobble = 0f; break;                                        // 光：正圆
                    case "dark": wobble = 0.05f * Mathf.Sin(ang * 3f); break;                // 暗：三瓣
                    case "space": wobble = 0.04f * Mathf.Cos(ang * 12f); break;              // 空间：刻度
                    case "spirit": wobble = 0.05f * Mathf.Sin(ang * 5f + d * 10f); break;    // 灵：缠绕
                    case "blood": wobble = 0.05f * Mathf.Sin(ang * 4f + 1.2f); break;        // 血：四瓣
                    case "machine": wobble = 0.045f * Mathf.Sign(Mathf.Sin(ang * 8f)); break;// 机械：齿
                    default: wobble = 0.03f * Mathf.Sin(ang * 6f); break;
                }
                float r = baseR + wobble;
                return Mathf.Clamp01(1f - Mathf.Abs(d - r) / 0.075f);
            });
        }
        private static readonly Dictionary<string, Sprite> _shatters = new Dictionary<string, Sprite>();
        private static readonly Dictionary<string, Sprite> _focus = new Dictionary<string, Sprite>();

        /// <summary>v0.28.66：原素专属碎裂（火=火星团、冰=冰晶、雷=电弧裂、木=藤裂…）</summary>
        public static Sprite Shatter(string pElement)
        {
            string key = string.IsNullOrEmpty(pElement) ? "default" : pElement;
            Sprite sp;
            if (_shatters.TryGetValue(key, out sp)) return sp;
            sp = BuildShatter(key);
            _shatters[key] = sp;
            return sp;
        }

        /// <summary>v0.28.66：原素专属集中线（条数与走向随原素）</summary>
        public static Sprite Focus(string pElement)
        {
            string key = string.IsNullOrEmpty(pElement) ? "default" : pElement;
            Sprite sp;
            if (_focus.TryGetValue(key, out sp)) return sp;
            sp = BuildFocus(key);
            _focus[key] = sp;
            return sp;
        }

        private static Sprite BuildShatter(string el)
        {
            const int W = 128;
            return Make(W, W, (x, y) =>
            {
                float c = (W - 1) * 0.5f;
                float nx = (x - c) / c, ny = (y - c) / c;
                float d = Mathf.Sqrt(nx * nx + ny * ny);
                float ang = Mathf.Atan2(ny, nx);
                if (d > 0.95f) return 0f;
                switch (el)
                {
                    case "ice":
                        return (Mathf.Abs(Mathf.Cos(ang * 3f)) > 0.9f && d > 0.2f) ? 0.95f : (d < 0.2f ? 0.8f : 0f);
                    case "thunder":
                        return (Mathf.Abs(Mathf.Sin(ang * 3f + d * 9f)) > 0.86f) ? 0.9f : 0f;
                    case "fire":
                        return (Mathf.Repeat(ang * 5f + d * 7f, 1f) < 0.35f && d > 0.15f) ? 0.85f : (d < 0.18f ? 1f : 0f);
                    case "wood":
                        return (Mathf.Abs(Mathf.Sin(ang * 2f + d * 5f)) > 0.75f && d > 0.1f) ? 0.85f : 0f;
                    case "metal":
                        return (Mathf.Abs(Mathf.Cos(ang * 4f)) > 0.93f && d > 0.18f) ? 0.95f : 0f;
                    case "earth":
                        return (Mathf.Repeat(ang * 6f, 1f) < 0.5f && d < 0.8f && d > 0.25f) ? 0.8f : 0f;
                    case "water":
                        return (Mathf.Abs(d - 0.55f) < 0.06f || Mathf.Abs(d - 0.75f) < 0.04f) ? 0.8f : 0f;
                    case "light":
                        return (Mathf.Abs(Mathf.Sin(ang * 6f)) > 0.9f && d > 0.15f) ? 0.95f : 0f;
                    case "dark":
                        return (d > 0.25f && Mathf.Repeat(ang * 3f, 1f) < 0.4f) ? 0.85f : 0f;
                    case "space":
                        return (Mathf.Abs(d - 0.5f) < 0.03f || Mathf.Abs(d - 0.82f) < 0.03f) ? 0.9f : 0f;
                    case "blood":
                        return (d > 0.2f && Mathf.Repeat(ang * 4f + 0.3f, 1f) < 0.45f) ? 0.85f : 0f;
                    default:
                        return (Mathf.Abs(Mathf.Sin(ang * 4f)) > 0.85f && d > 0.2f) ? 0.85f : (d < 0.15f ? 0.7f : 0f);
                }
            });
        }

        private static Sprite BuildFocus(string el)
        {
            const int W = 256, H = 256;
            int lines = el == "light" ? 18 : el == "thunder" ? 8 : el == "space" ? 10 : el == "dark" ? 12 : 14;
            float twist = el == "wood" || el == "spirit" ? 0.35f : 0f;
            return Make(W, H, (x, y) =>
            {
                float c = (W - 1) * 0.5f;
                float nx = (x - c) / c, ny = (y - c) / c;
                float d = Mathf.Sqrt(nx * nx + ny * ny);
                float ang = Mathf.Atan2(ny, nx);
                float seg = Mathf.PI * 2f / lines;
                float off = Mathf.Abs(Mathf.Repeat(ang + seg * 0.5f, seg) - seg * 0.5f) * d;
                float w = 0.02f + twist * 0.02f * Mathf.Sin(d * 6f);
                float lane = Mathf.Clamp01(1f - off / Mathf.Max(0.005f, w));
                float fade = Mathf.Clamp01((1f - d) * 1.6f) * Mathf.Clamp01((d - 0.12f) * 4f);
                return lane * fade;
            });
        }
        private static Sprite BuildSpark(string el, int frame)
        {
            float jitter = frame * 0.7f;
            return Make(S, S, (x, y) =>
            {
                float nx = x / (S - 1f) * 2f - 1f;
                float ny = y / (S - 1f) * 2f - 1f;
                float d = Mathf.Sqrt(nx * nx + ny * ny);
                float ang = Mathf.Atan2(ny, nx);
                switch (el)
                {
                    case "fire":   // 火舌：上尖下圆
                        return (d < 0.9f - 0.5f * Mathf.Abs(ny + 0.2f) && ny > -0.7f) ? Mathf.Clamp01(1f - d) : 0f;
                    case "ice":    // 冰棱：六角
                        return (Mathf.Abs(Mathf.Cos(ang * 3f)) > 0.75f && d < 0.9f) ? 0.9f : (d < 0.35f ? 1f : 0f);
                    case "thunder":// 闪电：折线
                        return (Mathf.Abs(Mathf.Sin(ny * 7f + jitter)) > 0.85f && Mathf.Abs(nx) < 0.35f) ? 1f : 0f;
                    case "wood":   // 叶片
                        return (Mathf.Abs(ny) < 0.55f * Mathf.Cos(nx * 1.4f) && Mathf.Abs(nx) < 0.9f) ? Mathf.Clamp01(1f - Mathf.Abs(nx)) : 0f;
                    case "earth":  // 碎石
                        return (d < 0.7f && (d < 0.45f || Mathf.Abs(Mathf.Sin(ang * 5f)) > 0.5f)) ? 0.95f : 0f;
                    case "metal":  // 刃片
                        return (Mathf.Abs(nx * 0.35f - ny) < 0.18f && Mathf.Abs(nx) < 0.85f) ? 1f : 0f;
                    case "water":  // 水滴
                        return (d < 0.75f - 0.3f * ny) ? Mathf.Clamp01(1f - d * 0.6f) : 0f;
                    case "wind":   // 弯弧
                        return (Mathf.Abs(d - 0.75f) < 0.16f && Mathf.Abs(ang) < 2.2f) ? 0.95f : 0f;
                    case "light":  // 十字星
                        return (Mathf.Abs(nx) < 0.12f || Mathf.Abs(ny) < 0.12f) && d < 0.95f ? 1f : 0f;
                    case "dark":   // 月牙
                        return (Mathf.Abs(d - 0.7f) < 0.22f && nx < 0.25f) ? 0.95f : 0f;
                    case "space":  // 环点
                        return (Mathf.Abs(d - 0.8f) < 0.12f) ? 1f : (d < 0.18f ? 0.9f : 0f);
                    case "spirit": // 螺旋头
                        return (Mathf.Abs(Mathf.Sin(ang * 2f + d * 6f)) > 0.7f && d < 0.85f) ? 0.9f : 0f;
                    case "blood":  // 血滴带尾
                        return (d < 0.7f - 0.25f * ny || (Mathf.Abs(nx) < 0.12f && ny > 0f && ny < 0.95f)) ? 1f : 0f;
                    case "machine": // 齿形
                        return (Mathf.Abs(d - 0.7f) < 0.18f && Mathf.Abs(Mathf.Sin(ang * 8f)) > 0.4f) ? 1f : (d < 0.3f ? 0.8f : 0f);
                    default:
                        return Mathf.Clamp01(1f - d) > 0.35f ? 0.8f : 0f;
                }
            });
        }

        // ---- 爆点：不同原素不同放射结构 ----
        private static Sprite BuildBurst(string el)
        {
            return Make(96, 96, (x, y) =>
            {
                float c = (96 - 1) * 0.5f;
                float nx = (x - c) / c, ny = (y - c) / c;
                float d = Mathf.Sqrt(nx * nx + ny * ny);
                float ang = Mathf.Atan2(ny, nx);
                float core = Mathf.Clamp01(1f - d * 2.2f);
                float a = core;
                int rays = el == "light" ? 12 : el == "thunder" ? 6 : el == "space" ? 4 : 8;
                float seg = Mathf.PI * 2f / rays;
                float off = Mathf.Abs(Mathf.Repeat(ang + seg * 0.5f, seg) - seg * 0.5f) * d;
                float rayW = el == "fire" ? 0.20f : el == "ice" ? 0.12f : 0.16f;
                if (off < rayW && d < 0.92f) a = Mathf.Max(a, Mathf.Lerp(1f, 0.25f, d));
                if (el == "ice" && Mathf.Abs(d - 0.55f) < 0.06f) a = Mathf.Max(a, 0.8f);
                if (el == "space" && Mathf.Abs(d - 0.7f) < 0.05f) a = Mathf.Max(a, 0.85f);
                if (el == "blood" && Mathf.Abs(d - 0.4f) < 0.05f) a = Mathf.Max(a, 0.75f);
                return a;
            });
        }
    }
}