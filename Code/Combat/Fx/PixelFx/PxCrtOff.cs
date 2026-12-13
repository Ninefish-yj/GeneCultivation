using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// CRT 关机（上游 src/fx/transitions/crt-off.js 移植）：画面挤成白热亮线，收成一颗余辉圆点；
    /// 再由点到线到画面重新点亮，带起辉光、刷新横带与扫描线。320×180、原点 (0,0)、时长 2.0s、30fps、夜空底。
    /// 亮线（白芯/浅边/外沿/沿线光）改编自 Sprite Fusion 开源闪电（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxCrtOff : IPxEffect
    {
        public const int FrameW = PxTransitionsLib.W;
        public const int FrameH = PxTransitionsLib.H;
        public const int FrameOx = 0;
        public const int FrameOy = 0;
        public const float Duration = 2.0f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("crt-off", "CRT 关机",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const float YC = FrameH / 2f, XC = FrameW / 2f;
        private const float SQ0 = 0.06f, SQ1 = 0.34f, LN1 = 0.56f, DOT1 = 0.86f;
        private const float ON0 = 1.06f, ON1 = 1.16f, OPEN1 = 1.42f;

        private readonly uint[] _C;
        private readonly uint _ink;
        private readonly int _s;
        private float _t;

        public PxCrtOff() : this(null, 1) { }

        public PxCrtOff(uint[] palette = null, int seed = 1)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#060a14"), PxColor.Hex("#0e1a33"), PxColor.Hex("#1a3360"), PxColor.Hex("#2a5a9a"),
                PxColor.Hex("#4a8fd0"), PxColor.Hex("#8cc4f0"), PxColor.Hex("#d4ecff"), PxColor.White
            };
            _C = PxColor.Fit(pal, 8);
            _ink = PxColor.Hex("#0b0a10");
            _s = seed;
        }

        public void Update(float dt) { _t += dt; }

        private void Shape(float t, out float h, out float w)
        {
            if (t < SQ0) { h = FrameH; w = XC; }
            else if (t < SQ1) { h = Math.Max(1f, FrameH * (1f - PxMath.InCubic((t - SQ0) / (SQ1 - SQ0)))); w = XC; }
            else if (t < LN1) { h = 1f; w = XC * (1f - PxMath.InQuad((t - SQ1) / (LN1 - SQ1))); }
            else if (t < ON0) { h = 0f; w = 0f; }
            else if (t < ON1) { h = 1f; w = XC * PxMath.OutExpo((t - ON0) / (ON1 - ON0)); }
            else { h = Math.Max(1f, FrameH * PxMath.OutCubic(PxMath.Clamp((t - ON1) / (OPEN1 - ON1)))); w = XC; }
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = _t;
            Shape(t, out float h, out float w);
            float fl = 0.85f + 0.15f * PxMath.Rand((int)Math.Floor(t * 30f), 7, _s);

            if (t >= OPEN1 + 0.02f && t < OPEN1 + 0.6f)
            {
                // 重新点亮：一层起辉光、一条刷新横带滚下、扫描线
                float u = (t - OPEN1) / 0.6f;
                float band = -20f + u * (FrameH + 40f);
                for (int y = 0; y < FrameH; y++)
                {
                    float k = 0.22f * (1f - u) * (1f - u)
                        + 0.3f * Math.Max(0f, 1f - Math.Abs(y - band) / 10f) * Math.Max(0f, 1f - Math.Abs(y - band) / 10f) * (1f - u)
                        + ((y & 1) != 0 ? 0.05f * (1f - u) : 0f);
                    if (k > 0.01f)
                        for (int x = 0; x < FrameW; x++) p.Light(x, y, _C[5], k);
                }
                return;
            }

            if (h >= FrameH) return;

            int top = (int)Math.Round(YC - h / 2f);
            int bot = (int)Math.Round(YC + h / 2f);
            if (top > 0) p.Rect(0, 0, FrameW, top, _ink);
            if (bot < FrameH) p.Rect(0, bot, FrameW, FrameH - bot, _ink);

            if (h > 2f)
            {
                // 被挤扁的画面：越窄越亮，带扫描线，边缘在明暗交界处发光
                float sq = 1f - h / FrameH;
                for (int y = top; y < bot; y++)
                {
                    int e = Math.Min(y - top, bot - 1 - y);
                    float k = 0.55f * sq * sq + ((y & 1) != 0 ? 0.08f * sq : 0f)
                        + 0.35f * Math.Max(0f, 1f - e / 6f) * Math.Max(0f, 1f - e / 6f);
                    for (int x = 0; x < FrameW; x++) p.Light(x, y, _C[5], k * fl);
                }
                uint edge = sq > 0.6f ? _C[6] : _C[5];
                if (top - 1 >= 0) p.Rect(0, top - 1, FrameW, 1, edge);
                if (bot < FrameH) p.Rect(0, bot, FrameW, 1, edge);
                return;
            }

            bool dotPhase = t >= LN1 && t < ON0;
            int x0 = (int)Math.Floor(XC - w), x1 = (int)Math.Ceiling(XC + w);
            bool fresh = t < SQ1 + 0.08f || (t > ON0 && t < ON1 + 0.04f);

            if (h > 0f && w >= 1f)
            {
                int fr = (int)Math.Floor(t * 30f);
                for (int x = Math.Max(0, x0); x < Math.Min(FrameW, x1); x++)
                {
                    float u = Math.Abs(x + 0.5f - XC) / w;
                    int y = (int)Math.Round(YC + PxMath.Noise(x / 23f + t * 9f, _s) * (0.7f + 0.5f * u));
                    p.Px(x, y, u < 0.85f ? PxColor.White : _C[6]);
                    if (u < 0.92f)
                    {
                        p.Px(x, y - 1, _C[6]);
                        p.Px(x, y + 1, u < 0.6f ? _C[6] : _C[5]);
                    }
                    if (fresh && u < 0.8f)
                    {
                        p.Dot(x, y - 2, _C[4], 0.5f);
                        p.Dot(x, y + 2, _C[4], 0.5f);
                    }
                    if (PxMath.Rand(x, fr, _s + 3) < 0.06f)
                    {
                        int dy = (PxMath.Rand(x, fr, _s + 4) < 0.5f ? -1 : 1)
                            * (2 + (int)Math.Floor(PxMath.Rand(x, fr, _s + 5) * 4f));
                        p.Px(x, y + dy, PxMath.Rand(x, fr, 6) < 0.5f ? PxColor.White : _C[5]);
                    }
                    p.Light(x, y, _C[6], 0.5f * fl * (1f - u * 0.6f));
                }
                for (int x = x0; x <= x1; x += 9) p.Glow(x, YC, 10, _C[5], 0.35f * fl);
                p.Glow(XC, YC, Math.Min(70f, 16f + w * 0.4f), _C[5], 0.4f * fl);
            }

            if (dotPhase)
            {
                float u = (t - LN1) / (DOT1 - LN1);
                if (u < 0.35f) PxTransitionsLib.Glint(p, XC, YC, 10f * (1f - u / 0.35f) + 3f, 0.2f + u * 2f, _C[6], _C[5]);
                if (u < 1f)
                {
                    p.Px(XC, YC, u < 0.5f ? PxColor.White : u < 0.75f ? _C[6] : _C[4]);
                    p.Px(XC - 1, YC, u < 0.4f ? _C[6] : _C[4]);
                    int sm = (int)Math.Round(9f * (1f - u));
                    for (int k = 2; k <= sm; k++)
                    {
                        p.Dot(XC - k, YC, _C[4], 1f - k / (sm + 1f));
                        p.Dot(XC + k - 1, YC, _C[4], 1f - k / (sm + 1f));
                    }
                    p.Glow(XC, YC, 22f * (1f - u * 0.5f), _C[5], 0.55f * (float)Math.Pow(1f - u, 1.5));
                }
            }

            float s = t - ON0;
            if (s >= 0f && s < 0.14f)
            {
                PxTransitionsLib.Glint(p, XC, YC, 12f * (1f - s / 0.14f) + 2f, 0.4f + s * 6f, _C[6], _C[5]);
                p.Glow(XC, YC, 40, PxColor.White, 0.5f * (1f - s / 0.14f));
            }
        }
    }
}
