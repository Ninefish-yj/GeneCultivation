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
        SlashArc = 6,
        BlastBurst = 7,
        LightningStrike = 8,
        Count = 9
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
        // v0.59.32：循环帧 12→16。火焰的摆动/噪声侵蚀是双频叠加，12 帧在 14fps 下
        // 第二频（相位×2）会出现可感知的顿挫；16 帧后帧间步进角从 30° 收窄到 22.5°。
        private const int FlipFrames = 16;
        private const int SlashArcFrames = 14;
        private const int BlastBurstFrames = 16;
        private const int LightningStrikeFrames = 16;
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
        {            pBook = default(FxFlipbook);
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

        /// <summary>v0.59.32：全部帧书按约定键名解析（含非循环三种），
        /// 供图库窗口实播与业务侧直接取用；未命中返回 false。</summary>
        internal static bool TryFlipAny(string pKey, out FxFlipbook pBook)
        {
            pBook = default(FxFlipbook);
            switch (pKey)
            {
                case "FlipSlashArc": pBook = Flipbook(FxFlipKind.SlashArc); break;
                case "FlipBlastBurst": pBook = Flipbook(FxFlipKind.BlastBurst); break;
                case "FlipLightningStrike": pBook = Flipbook(FxFlipKind.LightningStrike); break;
                default: return TryFlipForKey(pKey, out pBook);
            }
            return pBook.Ready;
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
            int frameCount = pKind == FxFlipKind.SlashArc ? SlashArcFrames
                : pKind == FxFlipKind.BlastBurst ? BlastBurstFrames
                : pKind == FxFlipKind.LightningStrike ? LightningStrikeFrames
                : FlipFrames;
            Sprite[] frames = new Sprite[frameCount];
            for (int f = 0; f < frameCount; f++)
            {
                float phase = f / (float)frameCount;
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
                case FxFlipKind.SlashArc: book.Fps = 24f; book.Loop = false; break;
                case FxFlipKind.BlastBurst: book.Fps = 24f; book.Loop = false; break;
                case FxFlipKind.LightningStrike: book.Fps = 24f; book.Loop = false; break;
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
                case FxFlipKind.SlashArc: return FlipSlashArc(pPhase, x, y, w, h);
                case FxFlipKind.BlastBurst: return FlipBlastBurst(pPhase, x, y, w, h);
                case FxFlipKind.LightningStrike: return FlipLightningStrike(pPhase, x, y, w, h);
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
                // 噪声沿闭合圆周轨道滑动（cos/sin 包绕相位），phase 0↔1 采样同值，循环回绕不跳变；
                // 原线性单向平移在首尾会落到不同噪声点，造成帧末颗粒硬闪。
                float cp = Mathf.Cos(pPhase * Tau), sp = Mathf.Sin(pPhase * Tau);
                float n = Fbm(x * 0.075f + cp * 2.6f, y * 0.075f + sp * 2.6f, 3);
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
            // 分支：周期性淡入淡出（平滑包络），不再按帧号 mask 硬切有/无；
            // 原 floor(phase*Frames)%3 会让分支在两帧间整条出现/消失，形状突变。
            float branchWave = 0.5f + 0.5f * Mathf.Sin(pPhase * Tau * 3f + 1.3f);
            float branchK = Mathf.SmoothStep(0.35f, 0.65f, branchWave);
            if (branchK > 0.01f)
            {
                float bx = cx + Mathf.Sin(pPhase * Tau + 1.3f) * w * 0.06f;
                float by = h * 0.50f;
                a = Mathf.Max(a, SegGlow(x, y, bx, by, bx + w * 0.16f, by + h * 0.12f, 2.3f) * branchK);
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
                float arc = Mathf.Clamp01(1f - rel / 42f);
                float radial = Mathf.Clamp01(1f - Mathf.Abs(rr - (0.62f - i * 0.14f)) / 0.20f);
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
            float cp = Mathf.Cos(pPhase * Tau), sp = Mathf.Sin(pPhase * Tau);
            float n = Fbm(x * 0.034f + cp * 3.0f, y * 0.034f + sp * 3.0f, 4);
            float body = Mathf.Clamp01((n - 0.34f) * 3.2f);
            return Mathf.Clamp01(body * Mathf.SmoothStep(0f, 1f, 1f - rr));
        }

        /// <summary>爆：单次扩散环 + 8 向尖刺 + 衰减亮核（不循环）。末段整体淡出到全透明，避免寿命到硬藏。</summary>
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
            // 一次性包络：前半段保持强度，后半段平滑淡出，末帧全透明后再回收。
            float fade = 1f - Mathf.SmoothStep(0.55f, 1f, pPhase);
            return Mathf.Clamp01((ring * 0.9f + spikes * 0.85f + core) * fade);
        }

        /// <summary>弧刃斩：单端起笔生长成满弧 → 中段最亮带两条电光丝缕 → 末段外扩散逸淡出（一次性，末帧全透明）。
        /// 本地朝右，挂出时由调用方 Rot 对齐挥击方向；只给 alpha 形体，颜色由粒子染色。
        /// 所有几何量（生长角窗/半径/刃厚/支线强度/透明度）均为 phase 平滑函数，帧间不做有/无硬切。</summary>
        private static float FlipSlashArc(float pPhase, int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float ang = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;

            const float halfWin = 58f;
            float rel = ang / halfWin;                       // -1..1（弧在右侧，不跨 ±180 边界）
            if (rel < -1f || rel > 1f) return 0f;
            // 单端起笔：左端固定，右端随生长进度推进到满弧（连续展开，不跳形）
            float grow = Mathf.SmoothStep(0f, 0.28f, pPhase);
            if (rel > -1f + grow * 2f) return 0f;
            float s = (rel + 1f) * 0.5f;                     // 弧上进度 0..1
            // 弧半径：成形后段轻微外扩，表现散逸
            float R = w * 0.32f + w * 0.05f * Mathf.SmoothStep(0.55f, 1f, pPhase);
            // 刃厚：中段厚、两端薄；沿弧长亮度中段最亮、两端渐隐（留地板避免端段全黑）
            float along = 0.35f + 0.65f * Mathf.Pow(1f - Mathf.Abs(2f * s - 1f), 1.4f);
            float thick = w * 0.018f + w * 0.012f * along;
            float radial = Mathf.Clamp01(1f - Mathf.Abs(dist - R) / thick);
            float a = radial * along;
            // 内芯窄亮刃
            float core = Mathf.Clamp01(1f - Mathf.Abs(dist - R) / (thick * 0.45f)) * along;
            a = Mathf.Max(a, core * 0.8f);
            // 电光丝缕：两条径向短支线，平滑起收（branchK 为 0 时整条不出现，无硬切）
            float branchK = Mathf.SmoothStep(0.28f, 0.40f, pPhase) * (1f - Mathf.SmoothStep(0.62f, 0.82f, pPhase));
            if (branchK > 0.01f)
            {
                for (int i = 0; i < 2; i++)
                {
                    float bs = i == 0 ? 0.34f : 0.68f;
                    float ba = (-1f + bs * 2f) * halfWin * Mathf.Deg2Rad;
                    float bx = cx + Mathf.Cos(ba) * R, by = cy + Mathf.Sin(ba) * R;
                    float ex = cx + Mathf.Cos(ba) * (R + w * 0.10f), ey = cy + Mathf.Sin(ba) * (R + w * 0.10f);
                    a = Mathf.Max(a, SegGlow(x, y, bx, by, ex, ey, 2.2f) * branchK * 0.7f);
                }
            }
            // 一次性包络：淡入 → 保持 → 末段全透明后回收
            float fadeIn = Mathf.SmoothStep(0f, 0.10f, pPhase);
            float fadeOut = 1f - Mathf.SmoothStep(0.55f, 0.90f, pPhase);
            return Mathf.Clamp01(a * fadeIn * fadeOut);
        }

        /// <summary>元素爆裂：内收白核能量汇聚 → 白核炸开元素色冲击环外扩、8 向径向碎片外抛 → 环变淡碎片消散（一次性，末帧全透明）。
        /// 只给 alpha 形体，颜色由粒子染色；各几何量均为 phase 平滑函数，帧间不做有/无硬切，白核仅存在短暂窗口后由环与碎片接管。</summary>
        private static float FlipBlastBurst(float pPhase, int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float rr = dist / (w * 0.46f);

            float gather = Mathf.SmoothStep(0f, 0.31f, pPhase);
            float boom = Mathf.SmoothStep(0.31f, 0.42f, pPhase);
            float tt = Mathf.SmoothStep(0.31f, 0.85f, pPhase);

            float a = 0f;
            // 内收能量环（炸开前向内汇聚）
            float rin = (0.42f - 0.26f * gather) * (1f - boom);
            float ringIn = Mathf.Exp(-((rr - rin) * (rr - rin)) / 0.004f) * gather * (1f - boom);
            a = Mathf.Max(a, ringIn * 0.8f);

            // 炸开冲击环（外扩）
            float rout = 0.16f + 0.32f * Mathf.SmoothStep(0.31f, 0.75f, pPhase);
            float ringOut = Mathf.Exp(-((rr - rout) * (rr - rout)) / 0.005f) * boom;
            a = Mathf.Max(a, ringOut * 0.9f);

            // 白核：仅 3~4 帧窗口，内收压缩后随炸开熄灭
            float coreEnv = Mathf.SmoothStep(0.16f, 0.22f, pPhase) * (1f - Mathf.SmoothStep(0.28f, 0.34f, pPhase));
            if (coreEnv > 0.01f)
            {
                float rcore = 0.16f - 0.09f * gather;
                float core = Mathf.Exp(-(rr / rcore) * (rr / rcore)) * coreEnv;
                a = Mathf.Max(a, core);
            }

            // 8 向外抛碎片（环外径向短光丝）
            if (boom > 0.01f)
            {
                for (int i = 0; i < 8; i++)
                {
                    float ba = i * Tau / 8f;
                    float cb = Mathf.Cos(ba), sb = Mathf.Sin(ba);
                    float u = dx * cb + dy * sb;
                    float v = -dx * sb + dy * cb;
                    float u0 = (0.30f + 0.22f * tt) * w * 0.46f;
                    float length = w * 0.07f;
                    float halfW = w * 0.013f;
                    if (v > -halfW && v < halfW && u > u0 - 0.02f * w && u < u0 + length)
                    {
                        float along = (u - u0) / length;
                        float rad = Mathf.Exp(-(v / halfW) * (v / halfW));
                        float shard = rad * (1f - along) * boom * (1f - tt * 0.55f);
                        a = Mathf.Max(a, shard * 0.9f);
                    }
                }
            }

            // 一次性包络：淡入 → 保持 → 末段全透明后回收
            float fadeIn = Mathf.SmoothStep(0f, 0.08f, pPhase);
            float fadeOut = 1f - Mathf.SmoothStep(0.68f, 0.92f, pPhase);
            return Mathf.Clamp01(a * fadeIn * fadeOut);
        }

        /// <summary>落雷：细引线闪落 → 主雷贯通折线（粗壮外辉光+窄亮内芯+两条分叉）→ 落点炸射 6 条短雷 → 骤灭留落点残电微光（一次性，末帧全透明）。
        /// 折线拐点为硬直线段，不画曲线；节点横向偏移随相位平滑摆动，帧间不跳形。只给 alpha 形体，颜色由粒子染色。</summary>
        private static float FlipLightningStrike(float pPhase, int x, int y, int w, int h)
        {
            const int segs = 7;
            float cx = (w - 1) * 0.5f;
            float yTop = h * 0.08f, yBot = h * 0.88f;

            float lead = Mathf.SmoothStep(0f, 0.20f, pPhase) * (1f - Mathf.SmoothStep(0.20f, 0.30f, pPhase));
            float main = Mathf.SmoothStep(0.22f, 0.32f, pPhase) * (1f - Mathf.SmoothStep(0.56f, 0.70f, pPhase));
            float burst = Mathf.SmoothStep(0.56f, 0.64f, pPhase) * (1f - Mathf.SmoothStep(0.80f, 0.92f, pPhase));
            float sizzle = Mathf.SmoothStep(0.70f, 0.78f, pPhase) * (1f - Mathf.SmoothStep(0.86f, 0.95f, pPhase));

            float NodeX(int idx)
            {
                return cx + Mathf.Sin(idx * 2.39f + 1.1f) * w * 0.075f
                    + Mathf.Sin(pPhase * Tau * 1.5f + idx * 1.7f) * w * 0.022f;
            }
            float NodeY(int idx) { return yTop + (yBot - yTop) * (idx / (float)segs); }

            float a = 0f;

            // 细引线（起手）
            if (lead > 0.01f)
            {
                for (int i = 0; i < segs; i++)
                    a = Mathf.Max(a, SegGlow(x, y, NodeX(i), NodeY(i), NodeX(i + 1), NodeY(i + 1), 1.6f) * 0.5f * lead);
            }

            // 主雷：外辉光 + 内芯窄亮 + 两条分叉
            if (main > 0.01f)
            {
                for (int i = 0; i < segs; i++)
                {
                    a = Mathf.Max(a, SegGlow(x, y, NodeX(i), NodeY(i), NodeX(i + 1), NodeY(i + 1), 3.4f) * 0.6f * main);
                    a = Mathf.Max(a, SegGlow(x, y, NodeX(i), NodeY(i), NodeX(i + 1), NodeY(i + 1), 1.5f) * main);
                }
                for (int bi = 0; bi < 2; bi++)
                {
                    float s0 = bi == 0 ? 0.42f : 0.60f;
                    int idx = Mathf.Min(segs - 2, (int)(s0 * segs));
                    float dir = bi == 0 ? -1f : 1f;
                    float bx = NodeX(idx), by = NodeY(idx);
                    float mx = bx + dir * w * 0.08f, my = by + h * 0.05f;
                    float ex = bx + dir * w * 0.17f, ey = by + h * 0.13f;
                    a = Mathf.Max(a, SegGlow(x, y, bx, by, mx, my, 1.8f) * 0.8f * main);
                    a = Mathf.Max(a, SegGlow(x, y, mx, my, ex, ey, 1.4f) * 0.8f * main);
                }
            }

            // 落点炸射：6 方向短雷（上半扇形）
            if (burst > 0.01f)
            {
                float rd = 0.10f + 0.16f * burst;
                for (int i = 0; i < 6; i++)
                {
                    float ba = Mathf.PI * (0.15f + 0.70f * i / 5f);
                    float cb = Mathf.Cos(ba), sb = Mathf.Sin(ba);
                    float mx = cx + cb * rd * w * 0.25f, my = yBot - sb * rd * w * 0.25f;
                    float ex = cx + cb * rd * w * 0.5f, ey = yBot - sb * rd * w * 0.5f;
                    a = Mathf.Max(a, SegGlow(x, y, cx, yBot, mx, my, 1.7f) * 0.85f * burst);
                    a = Mathf.Max(a, SegGlow(x, y, mx, my, ex, ey, 1.3f) * 0.85f * burst);
                }
            }

            // 落点残电微光
            if (sizzle > 0.01f)
            {
                float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - yBot) * (y - yBot));
                a = Mathf.Max(a, Mathf.Exp(-(d / (w * 0.06f)) * (d / (w * 0.06f))) * 0.6f * sizzle);
            }

            // 一次性包络：淡入 → 保持 → 末段全透明后回收
            float fadeIn = Mathf.SmoothStep(0f, 0.08f, pPhase);
            float fadeOut = 1f - Mathf.SmoothStep(0.82f, 0.95f, pPhase);
            return Mathf.Clamp01(a * fadeIn * fadeOut);
        }
    }
}
