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
        private const int S = 32;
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

        private static Sprite Make(int w, int h, System.Func<int, int, float> pAlpha)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float a = Mathf.Clamp01(pAlpha(x, y));
                    px[y * w + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        // ---- 火星：不同原素不同轮廓 ----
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