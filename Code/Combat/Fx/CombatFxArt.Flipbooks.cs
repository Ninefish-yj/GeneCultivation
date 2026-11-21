// ============================================================
// 文件: CombatFxArt.Flipbooks.cs
// 职责: 元素序列帧（flipbook）——火/雷/水/风/烟/爆 六类 12 帧循环。
// 说明: v0.57.0。静态图元只能靠缩放旋转假装"在动"，形状本身不变；
//       这里用相位驱动的噪声/折线/螺旋程序化出 12 帧，粒子按 Fps 翻页，
//       才是动漫特效"形状在流动"的来源。
//       v0.58.0：128px（设计基准 96，PPU 补偿）＋12 帧，流动更顺、边缘更细。
//       全部在 EnsureInit 里一次性烘焙，运行时只切 sprite，不 new 纹理。
// ============================================================
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>序列帧种类。</summary>
    internal enum FxFlipKind
    {
        Flame = 0,
        Bolt = 1,
        Water = 2,
        Wind = 3,
        Smoke = 4,
        Blast = 5,
        Count = 6
    }

    internal struct FxFlipbook
    {
        internal Sprite[] Frames;
        internal float Fps;
        internal bool Loop;
        internal bool Ready { get { return Frames != null && Frames.Length > 0; } }
    }

    internal static partial class CombatFxArt
    {
        private const int FlipSize = 128;
        private const int FlipFrames = 12;
        private static readonly FxFlipbook[] _flipbooks = new FxFlipbook[(int)FxFlipKind.Count];

        /// <summary>取序列帧（惰性兜底：正常路径在 Init 已烘焙）。</summary>
        internal static FxFlipbook Flipbook(FxFlipKind pKind)
        {
            int i = (int)pKind;
            if (i < 0 || i >= _flipbooks.Length) return default(FxFlipbook);
            if (!_flipbooks[i].Ready) BuildFlipbook(pKind);
            return _flipbooks[i];
        }

        /// <summary>图元键 → 序列帧；不是元素类图元返回 false。</summary>
        internal static bool TryFlipForKey(string pKey, out FxFlipbook pBook)
        {
            pBook = default(FxFlipbook);
            if (_externalKeys.Contains(pKey)) return false;   // 玩家放了外部 PNG → 尊重自定义静态图
            switch (pKey)
            {
                case "DetailedFireVortex": pBook = Flipbook(FxFlipKind.Flame); return pBook.Ready;
                case "DetailedStormCloud": pBook = Flipbook(FxFlipKind.Bolt); return pBook.Ready;
                case "DetailedWaterSpout": pBook = Flipbook(FxFlipKind.Water); return pBook.Ready;
                case "DetailedWindCyclone": pBook = Flipbook(FxFlipKind.Wind); return pBook.Ready;
                case "DetailedPoisonBloom": pBook = Flipbook(FxFlipKind.Smoke); return pBook.Ready;
                case "DetailedCompositeShockRings": pBook = Flipbook(FxFlipKind.Blast); return pBook.Ready;
                default: return false;
            }
        }

        /// <summary>启动时一次性烘焙全部序列帧（在 Init 的 FlushAtlas 之前调用）。</summary>
        private static void WarmFlipbooks()
        {
            if (_flipbooks[(int)FxFlipKind.Flame].Ready) return;
            for (int k = 0; k < (int)FxFlipKind.Count; k++) BuildFlipbook((FxFlipKind)k);
        }

        private static void BuildFlipbook(FxFlipKind pKind)
        {
            int i = (int)pKind;
            if (_flipbooks[i].Ready) return;
            Sprite[] frames = new Sprite[FlipFrames];
            for (int f = 0; f < FlipFrames; f++)
            {
                float phase = f / (float)FlipFrames;
                FxFlipKind kind = pKind;
                frames[f] = BuildSprite(FlipSize, FlipSize,
                    delegate (int x, int y) { return FlipAlpha(kind, phase, x, y, FlipSize, FlipSize); },
                    DesignPpu(96, FlipSize), FilterMode.Bilinear, false);   // 序列帧保持平滑明暗，色阶只用形状表达
            }
            FxFlipbook book = default(FxFlipbook);
            book.Frames = frames;
            switch (pKind)
            {
                case FxFlipKind.Flame: book.Fps = 14f; book.Loop = true; break;
                case FxFlipKind.Bolt: book.Fps = 18f; book.Loop = true; break;
                case FxFlipKind.Water: book.Fps = 12f; book.Loop = true; break;
                case FxFlipKind.Wind: book.Fps = 16f; book.Loop = true; break;
                case FxFlipKind.Smoke: book.Fps = 9f; book.Loop = true; break;
                default: book.Fps = 16f; book.Loop = false; break;
            }
            _flipbooks[i] = book;
        }

        // ------------------------------------------------------ 帧内容 --

        private const float Tau = Mathf.PI * 2f;

        private static float FlipAlpha(FxFlipKind pKind, float pPhase, int x, int y, int w, int h)
        {
            switch (pKind)
            {
                case FxFlipKind.Flame: return FlipFlame(pPhase, x, y, w, h);
                case FxFlipKind.Bolt: return FlipBolt(pPhase, x, y, w, h);
                case FxFlipKind.Water: return FlipWater(pPhase, x, y, w, h);
                case FxFlipKind.Wind: return FlipWind(pPhase, x, y, w, h);
                case FxFlipKind.Smoke: return FlipSmoke(pPhase, x, y, w, h);
                default: return FlipBlast(pPhase, x, y, w, h);
            }
        }

        /// <summary>火焰：底部宽的泪滴主体 + 摆动 + 噪声侵蚀 + 上升火星。</summary>
        private static float FlipFlame(float pPhase, int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f;
            float ny = Mathf.Clamp01(y / (h - 1f));                 // 0 底 → 1 顶
            float halfW = w * 0.30f * Mathf.Pow(1f - ny, 0.72f) + w * 0.045f;
            float sway = Mathf.Sin(pPhase * Tau + ny * 4.2f) * w * 0.12f * ny;
            float d = Mathf.Abs(x - cx - sway);
            float body = Mathf.Clamp01(1f - d / halfW);
            if (body > 0f)
            {
                float n = Fbm(x * 0.075f + pPhase * 4.5f, y * 0.075f - pPhase * 1.9f, 3);
                body *= Mathf.Lerp(0.55f, 1.05f, n);
                body *= Mathf.Lerp(0.35f, 1f, Mathf.SmoothStep(0f, 0.55f, ny + 0.35f));
            }
            // 内焰（更窄更亮，反向摆动）
            float innerHalf = halfW * 0.52f;
            float innerSway = Mathf.Sin(pPhase * Tau + ny * 5.4f + 1.7f) * w * 0.06f * ny;
            float di = Mathf.Abs(x - cx - innerSway);
            float inner = Mathf.Clamp01(1f - di / innerHalf) * (1f - ny * 0.55f) * 0.75f;
            body = Mathf.Max(body, inner);
            // 上升火星
            for (int i = 0; i < 4; i++)
            {
                float t = (pPhase + i * 0.31f) % 1f;
                float sy = h * (0.10f + t * 0.78f);
                float sx = cx + Mathf.Sin(pPhase * Tau * 2f + i * 2.3f) * w * 0.20f;
                float dd = Mathf.Sqrt((x - sx) * (x - sx) + (y - sy) * (y - sy));
                body = Mathf.Max(body, Mathf.Clamp01(1f - dd / (w * 0.022f)) * (1f - t) * 0.9f);
            }
            return Mathf.Clamp01(body);
        }

        /// <summary>雷：竖向折线，横向抖动用帧相位驱动（同一帧内稳定，帧间闪动）。</summary>
        private static float FlipBolt(float pPhase, int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f;
            int segs = 6;
            float prevX = cx, prevY = h * 0.92f;
            float a = 0f;
            for (int s = 1; s <= segs; s++)
            {
                float t = s / (float)segs;
                float nx = cx
                    + Mathf.Sin(pPhase * Tau + s * 2.1f) * w * 0.085f
                    + Mathf.Sin(pPhase * Tau * 2f + s * 4.7f) * w * 0.035f;
                float ny = Mathf.Lerp(h * 0.92f, h * 0.10f, t);
                a = Mathf.Max(a, SegGlow(x, y, prevX, prevY, nx, ny, 2.9f));
                a = Mathf.Max(a, SegGlow(x, y, prevX, prevY, nx, ny, 9.3f) * 0.22f);
                prevX = nx;
                prevY = ny;
            }
            // 分支：每 3 帧出现一次，制造"电弧跳动"
            int branchMask = Mathf.FloorToInt(pPhase * FlipFrames);
            if (branchMask % 3 != 0)
            {
                float bx = cx + Mathf.Sin(pPhase * Tau + 1.3f) * w * 0.06f;
                float by = h * 0.50f;
                a = Mathf.Max(a, SegGlow(x, y, bx, by, bx + w * 0.16f, by + h * 0.12f, 2.3f));
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>水：旋转双螺旋 + 中心水核。</summary>
        private static float FlipWater(float pPhase, int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float rr = dist / (w * 0.46f);
            if (rr > 1f) return 0f;
            float ang = Mathf.Atan2(dy, dx);
            float spiral = Mathf.Sin(ang * 2f - pPhase * Tau + rr * 7.5f);
            float band = Mathf.Pow(Mathf.Clamp01(1f - Mathf.Abs(spiral) * 1.35f), 2.2f);
            float falloff = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(1f - rr));
            float core = Mathf.Clamp01(1f - rr * 3.4f);
            return Mathf.Clamp01(Mathf.Max(band * falloff * 0.95f, core));
        }

        /// <summary>风：三条高速旋转的弧刃。</summary>
        private static float FlipWind(float pPhase, int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float rr = Mathf.Sqrt(dx * dx + dy * dy) / (w * 0.46f);
            if (rr > 1f) return 0f;
            float ang = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
            float a = 0f;
            for (int i = 0; i < 3; i++)
            {
                float baseAng = i * 120f + pPhase * 360f;
                float rel = Mathf.Abs(Mathf.DeltaAngle(ang, baseAng));
                float arc = Mathf.Clamp01(1f - rel / 34f);
                float radial = Mathf.Clamp01(1f - Mathf.Abs(rr - (0.62f - i * 0.14f)) / 0.16f);
                a = Mathf.Max(a, arc * radial);
            }
            return Mathf.Clamp01(a * Mathf.SmoothStep(0f, 1f, 1f - rr * 0.55f));
        }

        /// <summary>烟：滚动的 FBM 团 + 径向衰减。</summary>
        private static float FlipSmoke(float pPhase, int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float rr = Mathf.Sqrt(dx * dx + dy * dy) / (w * 0.48f);
            if (rr > 1f) return 0f;
            float n = Fbm(x * 0.034f + pPhase * 3.2f, y * 0.034f - pPhase * 1.8f, 4);
            float body = Mathf.Clamp01((n - 0.34f) * 3.2f);
            return Mathf.Clamp01(body * Mathf.SmoothStep(0f, 1f, 1f - rr));
        }

        /// <summary>爆：单次扩散环 + 8 向尖刺 + 衰减亮核（不循环）。</summary>
        private static float FlipBlast(float pPhase, int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float rr = dist / (w * 0.46f);
            float radius = 0.18f + pPhase * 0.72f;
            float ring = Mathf.Exp(-((rr - radius) * (rr - radius)) / 0.0035f);
            float ang = Mathf.Atan2(dy, dx);
            float spikes = Mathf.Pow(Mathf.Max(0f, Mathf.Cos(ang * 8f)), 14f)
                * Mathf.Clamp01(1f - Mathf.Abs(rr - radius) / 0.22f);
            float core = Mathf.Exp(-rr * rr * 26f) * Mathf.Max(0f, 1f - pPhase * 1.6f);
            return Mathf.Clamp01(ring * 0.9f + spikes * 0.85f + core);
        }
    }
}
