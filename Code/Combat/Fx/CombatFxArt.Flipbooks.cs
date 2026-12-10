using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    // 内置程序化帧书（9 种 FxFlipKind）：加载期按像素原语烘焙帧序列，运行时由
    // TryFlipForKey / TryFlipAny 按 art 键匹配消费，是当前帧书演出的唯一实际来源。
    //
    // 与外部手绘素材的分界（#307 / #346）：
    // - gc_space_tear 裂隙帧书：灾变裂隙专用，已进包 GameResources/effects/gc_space_tear/，
    //   经 RiftTearBook 加载、VoidRiftFx 三段演出，是唯一接通的外部帧书。
    // - 其余 gc_* 帧书 id：运行时不接通；Spec.FrameBook 与 framebook_map.json 仅作蓝图留档，
    //   不会进入本类。
    // - Hand* 贴图：见 CombatFxArt.Handdrawn.cs，是加载期程序化烘焙单帧贴图，被多处在用，
    //   与死绑定帧书不是同一类，禁止误删/替换/改名。
    //
    // 不新增人形手绘帧书（美术资源线，外部目录已出包）；如需强化程序化虚影，只复用既有原语，不新造图元/帧书。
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
        private const int FlipFrames = 16;
        private const int SlashArcFrames = 14;
        private const int BlastBurstFrames = 16;
        private const int LightningStrikeFrames = 16;
        private static readonly FxFlipbook[] _flipbooks = new FxFlipbook[(int)FxFlipKind.Count];

        internal static FxFlipbook Flipbook(FxFlipKind pKind)
        {
            int i = (int)pKind;
            if (i < 0 || i >= _flipbooks.Length) return default(FxFlipbook);
            if (!_flipbooks[i].Ready) BuildFlipbook(pKind);
            return _flipbooks[i];
        }

        internal static bool TryFlipForKey(string pKey, out FxFlipbook pBook)
        {            pBook = default(FxFlipbook);
            // 外部图标键（Ext 命中过的）不进内置帧书；gc_* 死绑定帧书 id 同样匹配不到任何
            // case，走 default 返回 false——本类不做外部目录查找，外部素材已出包（#307）。
            if (_externalKeys.Contains(pKey)) return false;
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
                    DesignPpu(96, FlipSize), FilterMode.Bilinear, false);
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

        private static float FlipFlame(float pPhase, int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f;
            float ny = Mathf.Clamp01(y / (h - 1f));
            float halfW = w * 0.30f * Mathf.Pow(1f - ny, 0.72f) + w * 0.045f;
            float sway = Mathf.Sin(pPhase * Tau + ny * 4.2f) * w * 0.12f * ny;
            float d = Mathf.Abs(x - cx - sway);
            float body = Mathf.Clamp01(1f - d / halfW);
            if (body > 0f)
            {
                float cp = Mathf.Cos(pPhase * Tau), sp = Mathf.Sin(pPhase * Tau);
                float n = Fbm(x * 0.075f + cp * 2.6f, y * 0.075f + sp * 2.6f, 3);
                body *= Mathf.Lerp(0.55f, 1.05f, n);
                body *= Mathf.Lerp(0.35f, 1f, Mathf.SmoothStep(0f, 0.55f, ny + 0.35f));
            }
            float innerHalf = halfW * 0.52f;
            float innerSway = Mathf.Sin(pPhase * Tau + ny * 5.4f + 1.7f) * w * 0.06f * ny;
            float di = Mathf.Abs(x - cx - innerSway);
            float inner = Mathf.Clamp01(1f - di / innerHalf) * (1f - ny * 0.55f) * 0.75f;
            body = Mathf.Max(body, inner);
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
            float fade = 1f - Mathf.SmoothStep(0.55f, 1f, pPhase);
            return Mathf.Clamp01((ring * 0.9f + spikes * 0.85f + core) * fade);
        }

        private static float FlipSlashArc(float pPhase, int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float ang = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;

            const float halfWin = 58f;
            float rel = ang / halfWin;
            if (rel < -1f || rel > 1f) return 0f;
            float grow = Mathf.SmoothStep(0f, 0.28f, pPhase);
            if (rel > -1f + grow * 2f) return 0f;
            float s = (rel + 1f) * 0.5f;
            float R = w * 0.32f + w * 0.05f * Mathf.SmoothStep(0.55f, 1f, pPhase);
            float along = 0.35f + 0.65f * Mathf.Pow(1f - Mathf.Abs(2f * s - 1f), 1.4f);
            float thick = w * 0.018f + w * 0.012f * along;
            float radial = Mathf.Clamp01(1f - Mathf.Abs(dist - R) / thick);
            float a = radial * along;
            float core = Mathf.Clamp01(1f - Mathf.Abs(dist - R) / (thick * 0.45f)) * along;
            a = Mathf.Max(a, core * 0.8f);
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
            float fadeIn = Mathf.SmoothStep(0f, 0.10f, pPhase);
            float fadeOut = 1f - Mathf.SmoothStep(0.55f, 0.90f, pPhase);
            return Mathf.Clamp01(a * fadeIn * fadeOut);
        }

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
            float rin = (0.42f - 0.26f * gather) * (1f - boom);
            float ringIn = Mathf.Exp(-((rr - rin) * (rr - rin)) / 0.004f) * gather * (1f - boom);
            a = Mathf.Max(a, ringIn * 0.8f);

            float rout = 0.16f + 0.32f * Mathf.SmoothStep(0.31f, 0.75f, pPhase);
            float ringOut = Mathf.Exp(-((rr - rout) * (rr - rout)) / 0.005f) * boom;
            a = Mathf.Max(a, ringOut * 0.9f);

            float coreEnv = Mathf.SmoothStep(0.16f, 0.22f, pPhase) * (1f - Mathf.SmoothStep(0.28f, 0.34f, pPhase));
            if (coreEnv > 0.01f)
            {
                float rcore = 0.16f - 0.09f * gather;
                float core = Mathf.Exp(-(rr / rcore) * (rr / rcore)) * coreEnv;
                a = Mathf.Max(a, core);
            }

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

            float fadeIn = Mathf.SmoothStep(0f, 0.08f, pPhase);
            float fadeOut = 1f - Mathf.SmoothStep(0.68f, 0.92f, pPhase);
            return Mathf.Clamp01(a * fadeIn * fadeOut);
        }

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

            if (lead > 0.01f)
            {
                for (int i = 0; i < segs; i++)
                    a = Mathf.Max(a, SegGlow(x, y, NodeX(i), NodeY(i), NodeX(i + 1), NodeY(i + 1), 1.6f) * 0.5f * lead);
            }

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

            if (sizzle > 0.01f)
            {
                float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - yBot) * (y - yBot));
                a = Mathf.Max(a, Mathf.Exp(-(d / (w * 0.06f)) * (d / (w * 0.06f))) * 0.6f * sizzle);
            }

            float fadeIn = Mathf.SmoothStep(0f, 0.08f, pPhase);
            float fadeOut = 1f - Mathf.SmoothStep(0.82f, 0.95f, pPhase);
            return Mathf.Clamp01(a * fadeIn * fadeOut);
        }
    }
}
