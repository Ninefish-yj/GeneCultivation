// ============================================================
// 脚下法阵环·图元生成（v0.59.28）
//
// 背景：原来的"脚下金环"是 RealmAuraFx 里一张 32×32 的柔光圆盘
//   （alpha = (1 - d/r)²，中心最亮、边缘透明），放大看就是个发光圆饼，
//   三阶只是同一张图叠 1/2/3 层再换颜色，没有任何"法阵"结构。
//
// 现在：按境界各生成专属法阵环，全部**镂空**（环与环之间、圆心全透明），
//   线宽统一 1.2~2px 并按归一化半径柔化，远处缩小也不会糊成一块。
//   · 登神（11）：单层完整环——外细环 + 36 刻度 + 主/次环 + 4 菱形节点
//   · 真神（12）：两层——内层(核心环+8 菱形)；外层(24 段符文带 + 12 辐条 + 6 尖角标)
//   · 超神（13）：三层——心层(六芒星+双内环)；中层(双层反向刻度)；外层(符文带+8 节点)
//   分层是为了让"三层旋转"转的是三种不同结构，而不是同一张图缩放三次。
//
// 纹理统一白色 RGB，颜色由 SpriteRenderer.color 染（与描边共用 TierColor）；
// 一张 = 1 世界单位（ppu = 边长），与旧实现同口径，RealmAuraFx 的缩放数学不用改。
// ============================================================

using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static class RealmHaloArt
    {
        /// <summary>纹理边长（一张 = 1 格）。160 足够画 2px 线条，缩到 0.6 格仍有结构。</summary>
        private const int Size = 160;

        /// <summary>key = 境界档(0=11,1=12,2=13) * 4 + 层号</summary>
        private static readonly Dictionary<int, Sprite> _cache = new Dictionary<int, Sprite>(8);

        /// <summary>取某境界某层的法阵环（白图，颜色由调用方染）。</summary>
        internal static Sprite Get(int pTier, int pLayer)
        {
            int tierIdx = pTier >= 13 ? 2 : (pTier >= 12 ? 1 : 0);
            int layer = pLayer;
            if (layer < 0) layer = 0;
            // 11 阶只有一张（单层完整环），12 阶 2 张，13 阶 3 张
            int maxLayer = tierIdx;
            if (layer > maxLayer) layer = maxLayer;
            int key = tierIdx * 4 + layer;
            Sprite s;
            if (_cache.TryGetValue(key, out s) && s != null) return s;
            s = Build(tierIdx, layer);
            _cache[key] = s;
            return s;
        }

        // ------------------------------------------------------ 生成 --

        private static Sprite Build(int pTierIdx, int pLayer)
        {
            Texture2D tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            Color32[] px = new Color32[Size * Size];
            Color32 clear = new Color32(255, 255, 255, 0);
            for (int i = 0; i < px.Length; i++) px[i] = clear;

            float half = Size * 0.5f;
            float aa = 1.35f / half;                 // 约 1.35px 的柔边（归一化半径单位）
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float dx = (x - half + 0.5f) / half;
                    float dy = (y - half + 0.5f) / half;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d > 0.995f) continue;
                    float ang = Mathf.Atan2(dy, dx);
                    float a;
                    if (pTierIdx == 0) a = HaloGod(d, ang, aa);
                    else if (pTierIdx == 1) a = pLayer == 0 ? HaloTrueCore(d, ang, aa) : HaloTrueOuter(d, ang, aa);
                    else a = pLayer == 0 ? HaloOverCore(d, ang, aa) : (pLayer == 1 ? HaloOverMid(d, ang, aa) : HaloOverOuter(d, ang, aa));
                    if (a <= 0.003f) continue;
                    px[y * Size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a) * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0f, 0f, Size, Size), new Vector2(0.5f, 0.5f), Size, 0, SpriteMeshType.FullRect);
        }

        // ------------------------------------------------------ 三档造型 --

        /// <summary>登神（11）：单层完整环。外细环 → 36 刻度 → 主环 → 4 菱形节点 → 次环 → 菱形 → 内环 → 芯点。
        /// 几何符号用 4 边（菱形），与真神的 6 边、超神的六芒星形成"越高越复杂"的递进。</summary>
        private static float HaloGod(float d, float ang, float aa)
        {
            float a = 0f;
            a = Mathf.Max(a, Ring(d, 0.945f, aa * 1.4f) * 0.85f);                 // 最外细环
            a = Mathf.Max(a, Ticks(ang, d, 32, 0.858f, 0.925f, 0.0090f, aa) * 0.9f);
            a = Mathf.Max(a, Ring(d, 0.822f, aa * 1.9f));                          // 主环
            a = Mathf.Max(a, Nodes(d, ang, 4, 0.731f, 0.042f, aa, 0f) * 0.95f);    // 4 菱形节点
            a = Mathf.Max(a, Ring(d, 0.640f, aa * 1.5f) * 0.9f);                   // 次环
            a = Mathf.Max(a, Polygon(d, ang, 4, 0.575f, aa * 1.7f, Mathf.PI * 0.25f) * 0.82f); // 菱形骨架（转 45° 才是菱，否则是方框）
            a = Mathf.Max(a, Ring(d, 0.300f, aa * 1.4f) * 0.7f);                   // 内环
            a = Mathf.Max(a, Ring(d, 0.120f, aa * 1.2f) * 0.45f);                  // 芯点
            return a;
        }

        /// <summary>真神·内层：核心环 + 六边形骨架 + 8 菱形节点，尺寸偏小、转得慢。</summary>
        private static float HaloTrueCore(float d, float ang, float aa)
        {
            float a = 0f;
            a = Mathf.Max(a, Ring(d, 0.900f, aa * 1.6f));
            a = Mathf.Max(a, Ring(d, 0.760f, aa * 1.5f) * 0.85f);
            a = Mathf.Max(a, Polygon(d, ang, 6, 0.620f, aa * 1.7f, 0f) * 0.82f);   // 六边形轮廓
            a = Mathf.Max(a, Nodes(d, ang, 8, 0.830f, 0.040f, aa, 0.15f));
            a = Mathf.Max(a, Ring(d, 0.430f, aa * 1.4f) * 0.7f);
            a = Mathf.Max(a, Ring(d, 0.200f, aa * 1.2f) * 0.45f);
            return a;
        }

        /// <summary>真神·外层：24 段符文带 + 8 辐条 + 6 尖角标。</summary>
        private static float HaloTrueOuter(float d, float ang, float aa)
        {
            float a = 0f;
            a = Mathf.Max(a, Ring(d, 0.965f, aa * 1.3f) * 0.8f);
            a = Mathf.Max(a, RuneBand(ang, d, 24, 0.795f, 0.905f, 0.30f) * 0.95f);  // 符文带
            a = Mathf.Max(a, Ring(d, 0.775f, aa * 1.3f) * 0.7f);
            a = Mathf.Max(a, Spokes(ang, d, 8, 0.660f, 0.760f, 0.0060f, aa) * 0.6f);
            a = Mathf.Max(a, Chevrons(d, ang, 6, 0.700f, 0.042f, aa, 0.35f) * 0.9f); // 6 尖角标
            return a;
        }

        /// <summary>超神·心层：六芒星 + 双内环，最亮的一层。</summary>
        private static float HaloOverCore(float d, float ang, float aa)
        {
            float a = 0f;
            a = Mathf.Max(a, Star6Ang(d, ang, 0.660f, aa * 1.5f));
            a = Mathf.Max(a, Ring(d, 0.720f, aa * 1.4f) * 0.8f);
            a = Mathf.Max(a, Ring(d, 0.300f, aa * 1.5f) * 0.9f);
            a = Mathf.Max(a, Ring(d, 0.140f, aa * 1.3f) * 0.6f);
            return a;
        }

        /// <summary>超神·中层：双层反向刻度（48 细 + 24 粗）+ 两道环。</summary>
        private static float HaloOverMid(float d, float ang, float aa)
        {
            float a = 0f;
            a = Mathf.Max(a, Ring(d, 0.930f, aa * 1.5f) * 0.9f);
            a = Mathf.Max(a, Ticks(ang, d, 48, 0.842f, 0.905f, 0.0060f, aa) * 0.8f);
            a = Mathf.Max(a, Ticks(ang, d, 24, 0.790f, 0.836f, 0.011f, aa) * 0.95f);
            a = Mathf.Max(a, Ring(d, 0.760f, aa * 1.3f) * 0.65f);
            return a;
        }

        /// <summary>超神·外层：符文带 + 8 菱形节点（转速反向）。</summary>
        private static float HaloOverOuter(float d, float ang, float aa)
        {
            float a = 0f;
            a = Mathf.Max(a, Ring(d, 0.975f, aa * 1.2f) * 0.7f);
            a = Mathf.Max(a, RuneBand(ang, d, 32, 0.870f, 0.950f, 0.26f) * 0.85f);
            a = Mathf.Max(a, Nodes(d, ang, 8, 0.812f, 0.034f, aa, 0f) * 0.9f);
            return a;
        }

        // ------------------------------------------------------ 形状工具 --

        /// <summary>以 r 为半径、半宽 w（归一化）的柔边环。</summary>
        private static float Ring(float d, float r, float w)
        {
            float x = Mathf.Abs(d - r);
            return 1f - Mathf.SmoothStep(w * 0.45f, w, x);
        }

        /// <summary>径向刻度：count 根，均匀分布在 [rIn, rOut]，半宽 halfW（弧长）。</summary>
        private static float Ticks(float ang, float d, int count, float rIn, float rOut, float halfW, float aa)
        {
            if (d < rIn || d > rOut) return 0f;
            float cell = Mathf.PI * 2f / count;
            float rel = Mathf.Repeat(ang + cell * 0.5f, cell) - cell * 0.5f;
            float lateral = Mathf.Abs(rel) * Mathf.Max(0.4f, d);
            float lateralA = 1f - Mathf.SmoothStep(halfW * 0.5f, halfW, lateral);
            float endA = Mathf.SmoothStep(0f, aa * 0.9f, Mathf.Min(d - rIn, rOut - d));
            return lateralA * endA;
        }

        /// <summary>辐条：count 根细径向线。</summary>
        private static float Spokes(float ang, float d, int count, float rIn, float rOut, float halfW, float aa)
        {
            return Ticks(ang, d, count, rIn, rOut, halfW, aa);
        }

        /// <summary>菱形节点：count 个，位于半径 r、按 rotDeg 起始角分布。</summary>
        private static float Nodes(float d, float ang, int count, float r, float half, float aa, float rotRad)
        {
            float cell = Mathf.PI * 2f / count;
            float idxF = Mathf.Floor((ang - rotRad) / cell + 0.5f);
            float rel = ang - rotRad - idxF * cell;
            float u = d - r;                    // 径向
            float v = rel * r;                  // 切向（弧长近似）
            float m = Mathf.Abs(u) + Mathf.Abs(v);
            return 1f - Mathf.SmoothStep(half * 0.55f, half, m);
        }

        /// <summary>尖角标：count 个，由两条斜线组成的 "∧"（指向外侧）。</summary>
        private static float Chevrons(float d, float ang, int count, float r, float size, float aa, float rotRad)
        {
            float cell = Mathf.PI * 2f / count;
            float idxF = Mathf.Floor((ang - rotRad) / cell + 0.5f);
            float rel = ang - rotRad - idxF * cell;
            float u = d - r;
            if (Mathf.Abs(u) > size * 1.8f || Mathf.Abs(rel * r) > size * 1.8f) return 0f;
            float v = rel * r;
            float w = Mathf.Max(0.0045f, aa * 1.1f);
            float a = Segment(u, v, -size * 0.55f, -size, 0f, size, w);   // 左斜线
            a = Mathf.Max(a, Segment(u, v, 0f, size, size * 0.55f, -size, w)); // 右斜线
            return a;
        }

        /// <summary>符文带：count 个单元格，每格 2~3 根径向短划（长度/位置按格哈希抖动）。</summary>
        private static float RuneBand(float ang, float d, int count, float rIn, float rOut, float fill)
        {
            if (d < rIn || d > rOut) return 0f;
            float cell = Mathf.PI * 2f / count;
            float idxF = Mathf.Floor(ang / cell + 0.5f);
            int idx = ((int)idxF % count + count) % count;
            float rel = ang - idxF * cell;
            float lateral = Mathf.Abs(rel) * d;
            float span = cell * d * 0.5f * fill;         // 单元可用半宽
            if (lateral > span) return 0f;
            float endFade = 1f - Mathf.SmoothStep(span * 0.72f, span, lateral);

            int bars = 2 + (int)(Hash(idx) * 2f);        // 2~3 根
            float a = 0f;
            for (int i = 0; i < bars; i++)
            {
                float h1 = Hash(idx * 37 + i * 11);
                float h2 = Hash(idx * 7 + i * 5);
                float rr = Mathf.Lerp(rIn, rOut, (i + 1f) / (bars + 1f)) + (h2 - 0.5f) * (rOut - rIn) * 0.18f;
                float halfLen = Mathf.Lerp(0.010f, 0.022f, Hash(idx * 13 + i * 3));
                float w = Mathf.Lerp(0.004f, 0.0058f, h1);
                float band = 1f - Mathf.SmoothStep(w * 0.5f, w, Mathf.Abs(d - rr));
                float lenA = 1f - Mathf.SmoothStep(halfLen * 0.55f, halfLen, Mathf.Abs(rel * d));
                a = Mathf.Max(a, band * lenA);
            }
            return a * endFade;
        }

        /// <summary>正多边形轮廓（sides=4 时顶点落在主轴 → 菱形）。只画边本身，不延伸。</summary>
        private static float Polygon(float d, float ang, int sides, float r, float w, float rotRad)
        {
            float cell = Mathf.PI * 2f / sides;
            float rel = Mathf.Repeat(ang - rotRad + cell * 0.5f, cell) - cell * 0.5f;
            if (Mathf.Abs(rel) > cell * 0.5f * 1.05f) return 0f;
            float apothem = r * Mathf.Cos(cell * 0.5f);
            float perp = d * Mathf.Cos(rel);                 // 到该边法线方向的投影
            float dist = Mathf.Abs(perp - apothem);
            return 1f - Mathf.SmoothStep(w * 0.45f, w, dist);
        }

        /// <summary>六芒星：两条等边三角形边线（边法线间隔 120°，第二组错开 60°）。</summary>
        private static float Star6Ang(float d, float ang, float r, float w)
        {
            float a = 0f;
            const float spacing = Mathf.PI * 2f / 3f;
            for (int t = 0; t < 2; t++)
            {
                float rot = t * (Mathf.PI / 3f);
                float rel = Mathf.Repeat(ang - rot + spacing * 0.5f, spacing) - spacing * 0.5f;
                float perp = d * Mathf.Cos(rel);                 // 到该边法线方向的投影
                if (d > r * 1.04f) continue;                     // 只画三角形内切区域，避免边线外延
                float dist = Mathf.Abs(perp - r * 0.5f);
                a = Mathf.Max(a, 1f - Mathf.SmoothStep(w * 0.45f, w, dist));
            }
            return a;
        }

        /// <summary>点到线段距离的柔化遮罩（局部坐标）。</summary>
        private static float Segment(float px, float py, float ax, float ay, float bx, float by, float w)
        {
            float vx = bx - ax, vy = by - ay;
            float wx = px - ax, wy = py - ay;
            float len2 = vx * vx + vy * vy;
            float t = len2 > 1e-6f ? Mathf.Clamp01((wx * vx + wy * vy) / len2) : 0f;
            float dx = wx - vx * t, dy = wy - vy * t;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            return 1f - Mathf.SmoothStep(w * 0.45f, w, dist);
        }

        /// <summary>整型哈希 → 0..1（符文抖动，稳定不随机）。</summary>
        private static float Hash(int n)
        {
            unchecked
            {
                uint h = (uint)n * 2654435761u;
                h ^= h >> 15;
                h *= 2246822519u;
                h ^= h >> 13;
                return (h & 0xFFFFFF) / 16777215f;
            }
        }
    }
}
