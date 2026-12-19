using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 拨灰·Rake Ash（px-tech-bohui）：WorldBox 单位逐帧动作重做。
    /// 母题：一脚/一手划地拨开灰层，露出缝隙，缝里窜出火。
    /// 关键姿态链：俯身蹲姿预备（手落到左侧地皮，脚边一摊灰）
    /// → 划地横扫（主体：右臂自左向右贴地拨灰，弓步前探，灰被拨向两侧，缝底透出贴地亮红）
    /// → 发力伸展（峰值：一排矮火舌顺缝窜起，人直起半身后撤，小冲击定格 + 火星）
    /// → 余韵（火舌塌成沿缝的暗红余烬线，两侧灰落回地皮，淡出）。
    /// 176×88、原点 (24,72)、1.0s、30fps、贴地。
    /// </summary>
    public sealed class PxTechBohui : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-bohui", "拨灰·Rake Ash", 176, 88, 24, 72, 1.0f, 30, "ground");

        private const float Dur = 1.00f;
        private const float SweepStart = 0.12f;
        private const float ScratchEnd = 0.45f;
        private const float FlameEnd = 0.62f;
        private const float Gone = 1.00f;

        private const float X0 = 10f;
        private const float X1 = 138f;

        private struct Push
        {
            public float X, Side, Off, Size, Seed;
        }

        private struct Tongue
        {
            public float X, H, Delay;
            public int Seed;
        }

        private readonly uint[] _ash;
        private readonly uint[] _redHot;
        private readonly uint _ember, _deep;
        private readonly Push[] _pushes;
        private readonly Tongue[] _tongues;
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f,  8f, -11f, 12f, -60f, -30f, 30f, -50f, -18f, 14f, 16f, -14f, 0.95f, // 俯身蹲姿
            0.150f,  8f, -12f, 16f, -55f, -25f, 44f, -55f, -18f, 14f, 16f, -14f, 0.95f, // 手落起点
            0.300f, 14f, -12f, 14f, -50f, -20f, 72f, -10f, -16f, 12f, 18f, -12f, 0.97f, // 横扫中
            0.450f, 18f, -13f,  8f, -44f, -16f, 82f,  -6f, -14f, 10f, 18f, -10f, 1.04f, // 发力伸展
            0.550f, 10f, -15f,  2f, -34f, -10f, 36f, -12f, -12f, 10f, 12f, -10f, 1.00f, // 直起后撤
            0.750f,  8f, -15f,  3f, -30f,  -8f, 30f,  -8f, -10f,  8f, 10f,  -8f, 0.98f, // 余韵收势
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.55f, 0.150f, 0.95f, 0.450f, 1.00f, 0.750f, 0.85f,
            0.900f, 0.30f, 1.000f, 0.00f
        };

        public PxTechBohui(uint[] palette = null, int seed = 7)
        {
            _ash = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#F2EAE0"), PxColor.Hex("#D8CBAE"), PxColor.Hex("#B0A088"),
                PxColor.Hex("#8A6A50"), PxColor.Hex("#6A2A10"), PxColor.Hex("#221008")
            }, 6);
            // 火舌色阶：本律只有一点暗红，不烧出白热头
            _redHot = new[]
            {
                PxColor.Hex("#C04818"), PxColor.Hex("#B4521E"), PxColor.Hex("#8A6A50"),
                PxColor.Hex("#6A2A10"), PxColor.Hex("#3A160C"), PxColor.Hex("#221008"),
                PxColor.Hex("#140805")
            };
            _ember = PxColor.Hex("#C04818");
            _deep = PxColor.Hex("#6A2A10");
            _seed = seed * 17 + 3;

            // 被拨开的灰：沿划痕两侧错缝排开，划到哪里拨到哪里
            _pushes = new Push[20];
            for (int i = 0; i < _pushes.Length; i++)
            {
                _pushes[i] = new Push
                {
                    X = X0 + (X1 - X0) * ((i + 0.5f) / _pushes.Length) + PxStick.HS(_seed, i, 1) * 1.4f,
                    Side = i % 2 == 0 ? 1f : -1f,
                    Off = 1.0f + 1.4f * PxStick.H(_seed, i, 2),
                    Size = 0.8f + 0.6f * PxStick.H(_seed, i, 3),
                    Seed = (int)(PxStick.H(_seed, i, 4) * 100000)
                };
            }

            // 顺划痕窜起的一排矮火舌：高低参差，错峰顶起
            _tongues = new Tongue[6];
            for (int i = 0; i < _tongues.Length; i++)
            {
                _tongues[i] = new Tongue
                {
                    X = X0 + (X1 - X0) * ((i + 0.5f) / _tongues.Length),
                    H = 7f + 5.5f * PxStick.H(_seed, i, 5),
                    Delay = 0.025f * i,
                    Seed = (int)(PxStick.H(_seed, i, 6) * 100000),
                };
            }
        }

        public void Update(float dt) { _t += dt; }

        // ======================= 背层：地皮灰床 =======================

        public void DrawBack(PxPainter p)
        {
            PxBrushAsh.Patch(p, (X0 + X1) * 0.5f, -0.5f, (X1 - X0) * 0.55f, 1.6f, _seed + 7, _ash, 0.42f);

            // 收尾：拨开的灰落回两侧地皮
            if (_t > FlameEnd)
            {
                float k = 1f - PxMath.Smooth(FlameEnd, Gone, _t);
                foreach (var q in _pushes)
                    p.Blend(q.X, -0.4f, _ash[3], 0.30f * k);
            }
        }

        // ======================= 前层：骨架 + 划缝 + 火舌 + 余烬 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            PxStick.Shake(t, ScratchEnd, 0.18f, 1.4f, _seed + 21, out float shx, out float shy);

            // 姿态残影（smear）：划地横扫段 2~3 个错位骨架淡影
            float sm = PxMath.Seg(u, 0.180f, 0.280f) * (1f - PxMath.Seg(u, 0.460f, 0.580f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.070f, 3, 0.50f, uu => DrawFigureLayer(p, uu, 0.85f * sm, shx, shy));

            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, shx, shy);

            DrawScratch(p, t);

            // 横扫平行速度线束：沿划地方向拖一道
            if (t > SweepStart && t < ScratchEnd)
            {
                float head = X0 + (X1 - X0) * PxMath.OutQuad(PxMath.Seg(t, SweepStart, ScratchEnd));
                PxStick.SpeedLines(p, head, -3f, 1f, 0f, 16f, 13f, 5, _seed + 51, _ash[2],
                    0.55f * (1f - PxMath.Seg(t, SweepStart, ScratchEnd)));
            }

            DrawPushedAsh(p, t);
            DrawTongues(p, t);
            DrawEmberLine(p, t);

            // 划缝中段小冲击定格 + 火星
            PxStick.Impact(p, 74f, -2f + shy, t, ScratchEnd, 12f, 0.80f,
                PxColor.White, _ember, _redHot[1], _seed + 31, 8, 0.16f);
            PxStick.Sparks(p, 74f, -2f, t, ScratchEnd, 0.50f, 14, -2.40f, 0.60f, 26f, 90f, 220f,
                _seed + 41, new[] { _redHot[0], _redHot[1], _ash[3] }, 1f, 1.3f, -1f);
        }

        /// <summary>画一层骨架（冷褐灰；发力瞬间前手偏暖）。</summary>
        private void DrawFigureLayer(PxPainter p, float u, float alpha, float shx, float shy)
        {
            PxStick.Figure pose = PxStick.SamplePose(u, PoseKeys);
            pose.Hx += shx;
            pose.Hy += shy;
            PxStick.DrawFigure(p, pose, _ash[3], 0u, alpha, 2);
        }

        /// <summary>划痕自左向右划开，缝底透出贴地亮红。</summary>
        private void DrawScratch(PxPainter p, float t)
        {
            if (t <= SweepStart) return;
            float u = PxMath.Seg(t, SweepStart, ScratchEnd);
            float head = X0 + (X1 - X0) * PxMath.OutQuad(u);
            p.GlowLine(X0, -0.5f, head, -0.5f, 2.4f, _ember, 0.30f);
            p.Line(X0, -0.5f, head, -0.5f, _ember, 0.85f);
            p.Line(X0, 0.4f, head, 0.4f, _deep, 0.55f);

            // 划缝头部卷起的两撮灰
            for (int i = 0; i < 4; i++)
            {
                float gx = head + (i - 1.5f) * 1.2f;
                float gy = -1f - (i % 2) * 1.4f;
                PxBrushAsh.Grain(p, gx, gy, 0.8f, 1f, _ash, i);
            }
        }

        /// <summary>被拨到两侧的灰粒：划过之后沿缝外移一点，随后落回。</summary>
        private void DrawPushedAsh(PxPainter p, float t)
        {
            float sweepU = PxMath.Seg(t, SweepStart, ScratchEnd);
            float settle = 1f - PxMath.Smooth(FlameEnd, Gone, t);
            foreach (var q in _pushes)
            {
                float past = PxMath.Seg(q.X, X0, X1) <= sweepU ? 1f : 0f;
                float y = q.Side * q.Off * past;
                PxBrushAsh.Grain(p, q.X, y - 0.4f, 0.85f * settle, q.Size, _ash, q.Seed);
            }
        }

        /// <summary>峰值：火顺着划痕窜起，一排矮火舌（一条线上的火）。</summary>
        private void DrawTongues(PxPainter p, float t)
        {
            if (t < ScratchEnd - 0.05f) return;
            foreach (var tg in _tongues)
            {
                float a = t - ScratchEnd - tg.Delay;
                if (a < 0f) continue;
                float rise = PxMath.Clamp(a / 0.09f);
                float fall = PxMath.Clamp(1f - (a - 0.22f) / 0.30f);
                float h = tg.H * rise * fall;
                if (h < 1.5f) continue;
                PxFlameBrush.Tongue(p, tg.X, -0.5f, h, 1.3f, 0f, tg.Seed, t, _redHot, 1f);
            }
        }

        /// <summary>余韵：塌成沿划痕的暗红余烬线，几点将熄的火心。</summary>
        private void DrawEmberLine(PxPainter p, float t)
        {
            if (t <= FlameEnd) return;
            float k = 1f - PxMath.Smooth(FlameEnd, Gone, t);
            PxCharBrush.Patch(p, (X0 + X1) * 0.5f, -0.5f, (X1 - X0) * 0.5f, 1.3f, 71,
                _ash[5], _ash[4], _ember, 0.18f * k);
            for (int i = 0; i < 3; i++)
            {
                float ex = X0 + (X1 - X0) * (0.25f + 0.25f * i);
                float blink = 0.5f + 0.5f * (float)Math.Sin(t * 6f + i * 2.1f);
                PxEmberBrush.Ember(p, ex, -0.6f, blink * k, 0.8f,
                    new[] { _ember, _deep, _ash[3], _ash[5] }, 0f);
            }
        }
    }
}
