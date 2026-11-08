// ============================================================
// 地面纹路（v0.28.48：13 阶 13 种不同结构 + 14 元素纹路）
// 组成方式：由"环/多边形/星形/辐条/符文带/螺旋"六种motif组合，
// 每阶的组合与线数都不同，不是同一张图缩放。
// ============================================================

using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class ElementSigilFx
    {
        private const int Size = 160;
        private static readonly Dictionary<string, Sprite> _cache = new Dictionary<string, Sprite>();

        private static Sprite Get(string pKey)
        {
            if (string.IsNullOrEmpty(pKey)) return null;
            Sprite sp;
            if (_cache.TryGetValue(pKey, out sp)) return sp;
            sp = Build(pKey);
            _cache[pKey] = sp;
            return sp;
        }

        // ---------- motif ----------
        private static float Ring(float d, float r, float w) { return Mathf.Clamp01(1f - Mathf.Abs(d - r) / w); }

        private static float Polygon(float ang, float d, float r, int sides, float rot, float w)
        {
            float seg = Mathf.PI * 2f / sides;
            float a = Mathf.Repeat(ang + rot, seg) - seg * 0.5f;
            float apothem = r * Mathf.Cos(seg * 0.5f);
            float dist = d * Mathf.Cos(a);           // 到边的投影距离
            return Mathf.Clamp01(1f - Mathf.Abs(dist - apothem) / w);
        }

        private static float Star(float ang, float d, float rOut, float rIn, int pts, float w)
        {
            float seg = Mathf.PI * 2f / pts;
            float k = Mathf.Repeat(ang, seg) / seg;
            float edge = Mathf.Lerp(rOut, rIn, Mathf.Abs(k - 0.5f) * 2f);
            return Mathf.Clamp01(1f - Mathf.Abs(d - edge) / w);
        }

        private static float Spokes(float ang, float d, int n, float rIn, float rOut, float w)
        {
            if (d < rIn || d > rOut) return 0f;
            float seg = Mathf.PI * 2f / n;
            float k = Mathf.Repeat(ang, seg) / seg;
            float lateral = Mathf.Abs(k - 0.5f) * seg * d;   // 到辐条中心线距离
            return Mathf.Clamp01(1f - lateral / w);
        }

        private static float RuneBand(float ang, float d, float rIn, float rOut, int cells, float w)
        {
            if (d < rIn || d > rOut) return 0f;
            float seg = Mathf.PI * 2f / cells;
            float k = Mathf.Repeat(ang, seg) / seg;
            float edge = Mathf.Min(k, 1f - k) * seg * d;
            if (edge < w) return 1f;                          // 格子竖边
            float radial = Mathf.Clamp01(1f - Mathf.Min(d - rIn, rOut - d) / w);
            return radial * 0.65f;                            // 带体淡线
        }

        private static float Spiral(float ang, float d, float turns, float w)
        {
            float want = Mathf.Repeat(d * turns * Mathf.PI * 2f, Mathf.PI * 2f);
            float diff = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, want * Mathf.Rad2Deg)) * Mathf.Deg2Rad;
            return Mathf.Clamp01(1f - diff / (w / Mathf.Max(0.1f, d)));
        }

        // ---------- 每阶组合 ----------
        private static float TierAlpha(int tier, float ang, float d)
        {
            float w = 0.016f;
            float a = 0f;
            switch (tier)
            {
                case 1:  // 单环 + 4 短辐
                    a = Mathf.Max(a, Ring(d, 0.52f, w));
                    a = Mathf.Max(a, Spokes(ang, d, 4, 0.30f, 0.52f, 1.6f));
                    break;
                case 2:  // 双环
                    a = Mathf.Max(a, Ring(d, 0.60f, w));
                    a = Mathf.Max(a, Ring(d, 0.38f, w) * 0.8f);
                    break;
                case 3:  // 三角 + 外环
                    a = Mathf.Max(a, Polygon(ang, d, 0.46f, 3, 0f, w));
                    a = Mathf.Max(a, Ring(d, 0.70f, w) * 0.9f);
                    break;
                case 4:  // 方形 + 内环
                    a = Mathf.Max(a, Polygon(ang, d, 0.48f, 4, Mathf.PI * 0.25f, w));
                    a = Mathf.Max(a, Ring(d, 0.28f, w) * 0.8f);
                    break;
                case 5:  // 五边 + 外环
                    a = Mathf.Max(a, Polygon(ang, d, 0.50f, 5, 0f, w));
                    a = Mathf.Max(a, Ring(d, 0.72f, w) * 0.9f);
                    break;
                case 6:  // 六边 + 6 辐
                    a = Mathf.Max(a, Polygon(ang, d, 0.52f, 6, 0f, w));
                    a = Mathf.Max(a, Spokes(ang, d, 6, 0.52f, 0.74f, 1.4f) * 0.85f);
                    break;
                case 7:  // 六芒星
                    a = Mathf.Max(a, Star(ang, d, 0.62f, 0.30f, 6, w));
                    a = Mathf.Max(a, Ring(d, 0.76f, w) * 0.8f);
                    break;
                case 8:  // 八边 + 8 辐 + 环
                    a = Mathf.Max(a, Polygon(ang, d, 0.44f, 8, 0f, w));
                    a = Mathf.Max(a, Spokes(ang, d, 8, 0.44f, 0.72f, 1.3f));
                    a = Mathf.Max(a, Ring(d, 0.78f, w) * 0.8f);
                    break;
                case 9:  // 八角星 + 环
                    a = Mathf.Max(a, Star(ang, d, 0.66f, 0.34f, 8, w));
                    a = Mathf.Max(a, Ring(d, 0.40f, w) * 0.75f);
                    break;
                case 10: // 12 辐轮 + 符文带
                    a = Mathf.Max(a, Spokes(ang, d, 12, 0.26f, 0.70f, 1.2f));
                    a = Mathf.Max(a, RuneBand(ang, d, 0.74f, 0.88f, 12, w));
                    break;
                case 11: // 16 辐 + 双环
                    a = Mathf.Max(a, Spokes(ang, d, 16, 0.30f, 0.70f, 1.1f));
                    a = Mathf.Max(a, Ring(d, 0.74f, w));
                    a = Mathf.Max(a, Ring(d, 0.46f, w) * 0.8f);
                    break;
                case 12: // 六芒 + 18 符文带 + 外环
                    a = Mathf.Max(a, Star(ang, d, 0.54f, 0.26f, 6, w));
                    a = Mathf.Max(a, RuneBand(ang, d, 0.66f, 0.80f, 18, w));
                    a = Mathf.Max(a, Ring(d, 0.88f, w) * 0.85f);
                    break;
                default: // 13：八芒 + 24 辐 + 三环 + 24 符文带
                    a = Mathf.Max(a, Star(ang, d, 0.50f, 0.22f, 8, w));
                    a = Mathf.Max(a, Spokes(ang, d, 24, 0.50f, 0.68f, 1.0f) * 0.9f);
                    a = Mathf.Max(a, RuneBand(ang, d, 0.70f, 0.84f, 24, w));
                    a = Mathf.Max(a, Ring(d, 0.90f, w));
                    a = Mathf.Max(a, Ring(d, 0.34f, w) * 0.7f);
                    break;
            }
            return Mathf.Clamp01(a);
        }

        // ---------- 元素纹路（保留原有 14 系识别） ----------
        private static float ElementAlpha(string id, float ang, float d)
        {
            float w = 0.016f;
            float a = 0f;
            switch (id)
            {
                case "fire":
                    for (int i = 0; i < 6; i++)
                    {
                        float da = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, (i * 60f + 11f))) * Mathf.Deg2Rad;
                        if (da < w * 3f && d < 0.92f) a = Mathf.Max(a, 1f - d * 0.4f);
                    }
                    return a;
                case "ice":
                    for (int i = 0; i < 6; i++)
                    {
                        float da = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, i * 60f)) * Mathf.Deg2Rad;
                        if (da < w * 2.4f && d < 0.9f) a = Mathf.Max(a, 0.9f);
                    }
                    return Mathf.Max(a, Ring(d, 0.72f, w) * 0.8f);
                case "thunder":
                    return Mathf.Max(Spokes(ang, d, 4, 0.15f, 0.86f, 2.2f), Ring(d, 0.8f, w) * 0.7f);
                case "wood":
                    return Mathf.Max(Spiral(ang, d, 3.2f, 0.10f) * 0.9f, Ring(d, 0.9f, w) * 0.6f);
                case "earth":
                    return Mathf.Max(Polygon(ang, d, 0.62f, 4, 0f, w * 1.4f) * 0.9f, Ring(d, 0.88f, w) * 0.7f);
                case "metal":
                    return Mathf.Max(Spokes(ang, d, 4, 0.2f, 0.82f, 1.8f), Ring(d, 0.6f, w) * 0.8f);
                case "water":
                    for (int i = 0; i < 3; i++) a = Mathf.Max(a, Ring(d, 0.35f + i * 0.24f + 0.03f * Mathf.Sin(ang * 6f), w * 1.6f) * (1f - i * 0.2f));
                    return a;
                case "wind":
                    for (int i = 0; i < 4; i++) a = Mathf.Max(a, Ring(d, 0.30f + i * 0.18f + 0.04f * Mathf.Sin(ang * 5f + i), w * 1.5f));
                    return a;
                case "light":
                    return Mathf.Max(Spokes(ang, d, 12, 0.25f, 0.92f, 1.2f), Ring(d, 0.25f, w) * 0.8f);
                case "dark":
                    return Mathf.Max(Star(ang, d, 0.55f, 0.30f, 3, w), Ring(d, 0.85f, w) * 0.6f);
                case "space":
                    return Mathf.Max(Mathf.Max(Ring(d, 0.9f, w), Ring(d, 0.62f, w * 0.9f)), Ring(d, 0.34f, w * 0.8f));
                case "spirit":
                    return Spiral(ang, d, 2.6f, 0.10f);
                case "blood":
                    for (int i = 0; i < 5; i++)
                    {
                        float da = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, i * 72f + 18f)) * Mathf.Deg2Rad;
                        if (da < w * 2.2f && d < 0.78f) a = Mathf.Max(a, 1f - d * 0.5f);
                    }
                    return a;
                case "machine":
                    return Mathf.Max(RuneBand(ang, d, 0.78f, 0.90f, 16, w), Ring(d, 0.66f, w) * 0.8f);
                default:
                    return Ring(d, 0.85f, w * 1.5f) * 0.7f;
            }
        }

        /// <summary>v0.28.72：新增场域 motif —— 双环符文带 / 眼形 / 六方网格</summary>
        private static float DomeMotif(string key, float ang, float d)
        {
            float w = 0.016f;
            switch (key)
            {
                case "m1":   // 双环符文带
                    {
                        float a = Mathf.Max(Ring(d, 0.55f, w), Ring(d, 0.86f, w));
                        a = Mathf.Max(a, RuneBand(ang, d, 0.60f, 0.82f, 20, w));
                        a = Mathf.Max(a, Spokes(ang, d, 10, 0.86f, 0.96f, 1.4f) * 0.8f);
                        return a;
                    }
                case "m2":   // 眼形（上下弧 + 中央瞳孔）
                    {
                        float lensTop = Mathf.Clamp01(1f - Mathf.Abs(d * Mathf.Abs(Mathf.Sin(ang)) * 0.9f - 0.55f) / 0.09f);
                        float lensBot = Mathf.Clamp01(1f - Mathf.Abs(d * Mathf.Abs(Mathf.Cos(ang)) * 0.9f - 0.55f) / 0.09f);
                        float pupil = Mathf.Clamp01(1f - Mathf.Abs(d - 0.22f) / 0.07f);
                        return Mathf.Max(Mathf.Max(lensTop, lensBot), pupil);
                    }
                case "m3":   // 六方网格
                    {
                        float cell = 0.22f;
                        float gx = (d * Mathf.Cos(ang)) / cell, gy = (d * Mathf.Sin(ang)) / cell;
                        float hx = Mathf.Abs(Mathf.Repeat(gx, 1f) - 0.5f);
                        float hy = Mathf.Abs(Mathf.Repeat(gy, 1f) - 0.5f);
                        return Mathf.Max(Mathf.Clamp01(1f - hx / 0.12f), Mathf.Clamp01(1f - hy / 0.12f)) * Mathf.Clamp01(1f - d * 0.35f);
                    }
                case "m4":   // 三层环 + 双符文带（12 阶以上主用）
                    {
                        float a = Mathf.Max(Ring(d, 0.30f, w), Mathf.Max(Ring(d, 0.58f, w), Ring(d, 0.88f, w)));
                        a = Mathf.Max(a, RuneBand(ang, d, 0.62f, 0.72f, 24, w) * 0.9f);
                        a = Mathf.Max(a, RuneBand(ang, d, 0.78f, 0.84f, 36, w) * 0.8f);
                        return a;
                    }
                case "m5":   // 方位罗盘（八向刻线 + 指北菱）
                    {
                        float a = Mathf.Max(Ring(d, 0.80f, w), Spokes(ang, d, 8, 0.58f, 0.86f, 1.6f));
                        a = Mathf.Max(a, Star(ang, d, 0.34f, 0.16f, 4, w));
                        return a;
                    }
                case "m6":   // 六芒网格 + 外环
                    {
                        float a = Mathf.Max(Star(ang, d, 0.62f, 0.32f, 6, w), Ring(d, 0.86f, w));
                        float gx = (d * Mathf.Cos(ang)) / 0.18f, gy = (d * Mathf.Sin(ang)) / 0.18f;
                        a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(Mathf.Repeat(gx, 1f) - 0.5f) / 0.1f) * 0.35f);
                        a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(Mathf.Repeat(gy, 1f) - 0.5f) / 0.1f) * 0.35f);
                        return a;
                    }
                case "m7":   // 缠枝螺旋（木/灵）
                    {
                        float a = Spiral(ang, d, 3.4f, 0.09f);
                        a = Mathf.Max(a, Ring(d, 0.90f, w) * 0.8f);
                        a = Mathf.Max(a, Spokes(ang, d, 6, 0.1f, 0.3f, 1.4f) * 0.6f);
                        return a;
                    }
                case "m8":   // 齿轮阵（机械/星辰）
                    {
                        float a = Mathf.Max(Ring(d, 0.72f, w), Ring(d, 0.40f, w) * 0.9f);
                        a = Mathf.Max(a, Spokes(ang, d, 18, 0.72f, 0.84f, 1.8f));
                        a = Mathf.Max(a, RuneBand(ang, d, 0.20f, 0.34f, 10, w) * 0.7f);
                        return a;
                    }
                case "m10":  // hex crystal lattice + double outer ring
                    {
                        float a = Mathf.Max(Ring(d, 0.92f, w), Ring(d, 0.86f, w) * 0.7f);
                        float gx = (d * Mathf.Cos(ang)) / 0.16f, gy = (d * Mathf.Sin(ang)) / 0.16f;
                        float cell = Mathf.Min(Mathf.Abs(Mathf.Repeat(gx, 1f) - 0.5f), Mathf.Abs(Mathf.Repeat(gy, 1f) - 0.5f));
                        a = Mathf.Max(a, Mathf.Clamp01(1f - cell / 0.10f) * 0.42f);
                        a = Mathf.Max(a, Spokes(ang, d, 12, 0.78f, 0.86f, 1.2f) * 0.8f);
                        return a;
                    }
                case "m11":  // triple concentric rings + 24-segment rune band
                    {
                        float a = Mathf.Max(Ring(d, 0.90f, w), Mathf.Max(Ring(d, 0.66f, w) * 0.9f, Ring(d, 0.42f, w) * 0.8f));
                        a = Mathf.Max(a, RuneBand(ang, d, 0.70f, 0.88f, 24, w) * 0.85f);
                        return a;
                    }
                case "m12":  // star orbit + 4 axis ticks + 8-point star
                    {
                        float a = Mathf.Max(Ring(d, 0.88f, w), Ring(d, 0.30f, w) * 0.9f);
                        a = Mathf.Max(a, Spokes(ang, d, 4, 0.30f, 0.88f, 2.2f) * 0.75f);
                        a = Mathf.Max(a, Star(ang, d, 0.55f, 0.22f, 8, w) * 0.85f);
                        return a;
                    }
                case "m13":  // overgod seal: two interlocked triangles + 24-tooth ring + core
                    {
                        float a = Mathf.Max(Ring(d, 0.94f, w), Ring(d, 0.58f, w) * 0.8f);
                        a = Mathf.Max(a, Star(ang, d, 0.70f, 0.30f, 3, w));
                        a = Mathf.Max(a, Star(ang + Mathf.PI / 3f, d, 0.70f, 0.30f, 3, w) * 0.9f);
                        a = Mathf.Max(a, Spokes(ang, d, 24, 0.86f, 0.94f, 1.4f) * 0.85f);
                        a = Mathf.Max(a, Mathf.Clamp01(1f - d / 0.10f));
                        return a;
                    }
                case "m9":   // 星轨环
                    {
                        float a = Mathf.Max(Ring(d, 0.86f, w), Ring(d, 0.52f, w) * 0.85f);
                        a = Mathf.Max(a, Spokes(ang, d, 4, 0.52f, 0.86f, 2.0f) * 0.8f);
                        a = Mathf.Max(a, Ring(d, 0.14f, w) * 0.9f);
                        return a;
                    }                default:
                    return TierAlpha(6, ang, d);
            }
        }
        private static Sprite Build(string pKey)
        {
            bool domeKey = pKey.Length >= 2 && pKey[0] == 'm' && char.IsDigit(pKey[1]);
            bool tierKey = pKey.Length > 1 && pKey[0] == 't' && char.IsDigit(pKey[1]);
            int tier = 1;
            if (tierKey) int.TryParse(pKey.Substring(1), out tier);

            var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            var px = new Color32[Size * Size];
            float c = (Size - 1) * 0.5f, R = c * 0.96f;
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float dx = x - c, dy = y - c;
                    float d = Mathf.Sqrt(dx * dx + dy * dy) / R;
                    float ang = Mathf.Atan2(dy, dx);
                    float al = d > 1f ? 0f : (domeKey ? DomeMotif(pKey, ang, d) : (tierKey ? TierAlpha(tier, ang, d) : ElementAlpha(pKey, ang, d)));
                    px[y * Size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Clamp01(al) * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        /// <summary>v0.28.69：**场域法阵**——大小由调用方给（跟随领域半径），不再固定。
        /// 图案按原素优先，其次阶位；同一原素在场域里使用放大版本，避免"小圆点"。</summary>
        public static void ShowDomain(Vector2 pPos, string pElement, Color pColor, int pTier, float pRadius, float pLife = 1.4f)
        {
            try
            {
                if (!CombatFxCore.OnScreen(pPos, pRadius + 1f)) return;
                if (pTier < 6) return;   // v0.28.72：场域 6 阶才开，低阶没有场域
                // 场域图案：6/9/12 阶用新增 motif（双环符文带 / 眼形 / 六方网格），其余按原素
                string domeKey = null;
                // v0.29.6：场域图案按阶位轮换（m3~m8）
                if (pTier >= 13) domeKey = "m13";
                else if (pTier == 12) domeKey = "m12";
                else if (pTier == 11) domeKey = "m11";
                else if (pTier == 10) domeKey = "m10";
                else if (pTier >= 9) domeKey = "m5";
                else if (pTier >= 6) domeKey = "m3";
                Sprite sp = Get(pTier >= 9 && domeKey != null ? domeKey : (!string.IsNullOrEmpty(pElement) ? pElement : (domeKey ?? ("t" + Mathf.Clamp(pTier, 1, 13)))));
                if (sp == null) return;
                float diameter = Mathf.Clamp(pRadius * 2f, 2.5f, 40f);   // 与领域半径同尺度
                var p = FxEase.SpawnFadeIn(sp, pPos, 1f / Size, pLife, FxLayer.Ground, 8,
                    new Color(pColor.r, pColor.g, pColor.b, 0.5f), diameter * 0.85f, diameter);
                if (p != null) p.Spin = 3f + pTier * 0.8f;
                // v0.39.28：原素碎屑层——纹章之上再铺一层元素微粒（随领域寿命淡出）
                CombatElementFx.DomainAddon(pPos, pColor, pElement, pRadius, pLife);
            }
            catch (System.Exception) { }
        }
        /// <summary>v0.39.38：**持续场域纹路**——供 DomainAuraFx 每 0.1s 补一张。
        /// 与 ShowDomain 的区别：按"元素"取图（异能小类差异化），alpha 由调用方按能量算，
        /// 不再是一次性大范围演出。Sprite 仍走 Get() 的缓存，不重建纹理。</summary>
        public static void ShowPersistent(Vector2 pPos, string pElement, Color pColor, int pTier,
            float pRadius, float pAlpha)
        {
            try
            {
                if (pTier < 6) return;
                if (!CombatFxCore.OnScreen(pPos, pRadius + 0.5f)) return;

                // 元素优先（异能小类 → 14 系），没有元素才按阶位
                string key = !string.IsNullOrEmpty(pElement) ? pElement : ("t" + Mathf.Clamp(pTier, 1, 13));
                Sprite sp = Get(key);          // ← 缓存命中，绝不重建
                if (sp == null) return;

                float diameter = Mathf.Clamp(pRadius * 2f, 2.2f, 8f);
                var p = FxEase.SpawnFadeIn(sp, pPos, 1f / Size, 0.45f, FxLayer.Ground, 8,
                    new Color(pColor.r, pColor.g, pColor.b, Mathf.Clamp01(pAlpha)),
                    diameter * 0.90f, diameter);
                if (p != null) p.Spin = 3f + pTier * 0.5f;
            }
            catch (System.Exception) { }
        }

        /// <summary>在地面淡入纹路；pElement 为空时按阶位取 13 种之一</summary>
        public static void Show(Vector2 pPos, string pElement, Color pColor, int pTier, float pLife = 0.9f)
        {
            try
            {
                if (!CombatFxCore.OnScreen(pPos, 0.8f)) return;
                string key = string.IsNullOrEmpty(pElement) ? ("t" + Mathf.Clamp(pTier, 1, 13)) : pElement;
                Sprite sp = Get(key);
                if (sp == null) return;
                int t = Mathf.Clamp(pTier, 1, 13);
                float scale = 1.0f + t * 0.05f;   // v0.28.57：收小，最多约 1.65 格
                var p = FxEase.SpawnFadeIn(sp, pPos, 1f / Size, pLife, FxLayer.Ground, 8,
                    new Color(pColor.r, pColor.g, pColor.b, 0.55f), scale * 0.92f, scale);
                if (p != null) p.Spin = 4f + t;
            }
            catch (System.Exception) { }
        }
    }
}
