// ============================================================
// 超能小类二级图元（v0.29.5）
// 目的：
//   B 同质化 —— 同一大类里，不同小类（火/冰/雷…）各有**第二层图元**，形状不同
//   H 二级形态 —— 398 个超能按小类落到 30+ 种"第二形态"，不再只按 12 大类分
//   C 死代码 —— 把此前生成却没被引用的图元（魂焰/裂纹/火花/星芒…）真正用上
// ============================================================

using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class PrototypeVariantArt
    {
        private static readonly Dictionary<string, Sprite> _cache = new Dictionary<string, Sprite>();

        /// <summary>按小类取"第二层"图元（叠在主图元之上，提供识别度）</summary>
        public static Sprite Variant(string pSubCategory, int pTier)
        {
            string key = (string.IsNullOrEmpty(pSubCategory) ? "default" : pSubCategory) + "#" + Mathf.Clamp(pTier, 1, 13);
            Sprite sp;
            if (_cache.TryGetValue(key, out sp)) return sp;
            sp = Build(pSubCategory, pTier);
            _cache[key] = sp;
            return sp;
        }

        private static Sprite Build(string sub, int tier)
        {
            const int S = 128;   // v0.30.4：提高分辨率，避免放大后成块
            string s = sub ?? "";
            int spokes = 6 + (tier % 4) * 2;      // 阶位改变辐条数 → 同小类不同阶也不同
            return Make(S, S, (x, y) =>
            {
                float c = (S - 1) * 0.5f;
                float nx = (x - c) / c, ny = (y - c) / c;
                float d = Mathf.Sqrt(nx * nx + ny * ny);
                float ang = Mathf.Atan2(ny, nx);

                if (s.Contains("火") || s.Contains("炎"))
                    return Mathf.Clamp01(1f - Mathf.Abs(d - (0.6f + 0.08f * Mathf.Sin(ang * 7f))) / 0.08f);   // 火焰瓣
                if (s.Contains("冰") || s.Contains("霜"))
                    return (Mathf.Abs(Mathf.Cos(ang * 3f)) > 0.9f && d > 0.25f) ? 0.9f : 0f;                  // 六棱
                if (s.Contains("雷") || s.Contains("电"))
                    return (Mathf.Abs(Mathf.Sin(ang * 4f + d * 8f)) > 0.85f) ? 0.9f : 0f;                     // 电弧
                if (s.Contains("水"))
                    return Mathf.Clamp01(1f - Mathf.Abs(d - (0.55f + 0.06f * Mathf.Sin(ang * 3f))) / 0.05f); // 水波
                if (s.Contains("风"))
                    return (d > 0.3f && d < 0.85f && Mathf.Abs(Mathf.Sin(ang * 2f)) > 0.6f) ? 0.8f : 0f;        // 风弧
                if (s.Contains("土") || s.Contains("岩"))
                    return (Mathf.Repeat(ang * 4f, 1f) < 0.5f && d > 0.2f && d < 0.8f) ? 0.8f : 0f;             // 岩块
                if (s.Contains("木") || s.Contains("草"))
                    return Mathf.Clamp01(1f - Mathf.Abs(d - (0.5f + 0.12f * Mathf.Sin(ang * 2f + d * 6f))) / 0.06f); // 藤蔓
                if (s.Contains("金"))
                    return (Mathf.Abs(Mathf.Cos(ang * 8f)) > 0.93f && d > 0.2f) ? 0.9f : 0f;                   // 刃轮
                if (s.Contains("光") || s.Contains("圣"))
                    return (Mathf.Abs(Mathf.Sin(ang * spokes)) > 0.9f && d > 0.15f) ? 0.95f : 0f;              // 圣芒
                if (s.Contains("暗") || s.Contains("影"))
                    return (Mathf.Repeat(ang * 3f, 1f) < 0.4f && d > 0.25f) ? 0.85f : 0f;                     // 暗瓣
                if (s.Contains("空") || s.Contains("虚"))
                    return (Mathf.Abs(d - 0.5f) < 0.03f || Mathf.Abs(d - 0.8f) < 0.03f) ? 0.9f : 0f;          // 空间环
                if (s.Contains("灵") || s.Contains("魂"))
                    return (Mathf.Abs(Mathf.Sin(ang * 5f + d * 10f)) > 0.9f) ? 0.85f : 0f;                     // 灵丝
                if (s.Contains("血"))
                    return (Mathf.Repeat(ang * 4f + 0.3f, 1f) < 0.45f && d > 0.2f) ? 0.85f : 0f;               // 血纹
                if (s.Contains("机") || s.Contains("械"))
                    return (Mathf.Abs(d - 0.62f) < 0.05f && Mathf.Abs(Mathf.Sin(ang * 12f)) > 0.5f) ? 0.9f : 0f; // 齿轮
                if (s.Contains("星") || s.Contains("辰"))
                    return (Mathf.Abs(d - 0.7f) < 0.04f) ? 0.85f : ((d < 0.12f) ? 1f : 0f);                   // 星轨
                if (s.Contains("兽") || s.Contains("爪"))
                    return (Mathf.Abs(Mathf.Cos(ang * 5f)) > 0.9f && d > 0.3f) ? 0.85f : 0f;                   // 爪痕
                return (Mathf.Abs(d - 0.6f) < 0.05f) ? 0.7f : 0f;
            });
        }

        /// <summary>与 CombatFxArt 相同的明暗绘制（中心高光/内描边/边缘透光）</summary>
        private static Sprite Make(int w, int h, System.Func<int, int, float> pAlpha)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            var px = new Color32[w * h];
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float maxR = Mathf.Max(1f, Mathf.Min(cx, cy));
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float a = Mathf.Clamp01(pAlpha(x, y));
                    if (a <= 0.004f) { px[y * w + x] = new Color32(255, 255, 255, 0); continue; }
                    float dx = (x - cx) / maxR, dy = (y - cy) / maxR;
                    float r = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
                    float lum = Mathf.Lerp(1.28f, 0.9f, r) + Mathf.Clamp01(1f - Mathf.Abs(a - 0.55f) / 0.2f) * 0.4f;
                    byte v = (byte)Mathf.Clamp(255f * lum, 0f, 255f);
                    px[y * w + x] = new Color32(v, v, (byte)Mathf.Clamp(v + 10, 0, 255), (byte)(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }
    }
}