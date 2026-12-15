using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 拨灰·Rake Ash（px-tech-bohui）：Melee·Damage/Burst，余烬不熄·三阶，斩击边侧。
    /// 现象：手往地上一划，灰被拨开，底下露出一道亮红，火顺着划痕窜起来。
    /// 四拍：起手（左侧地皮盖着一摊灰，手位落到起点）→ 主体（一道划痕自左向右划开，
    ///      灰被拨向划痕两侧，缝底露出一道贴地亮红）→ 峰值（火顺着这道划痕窜起，一排矮火舌，
    ///      是一条线上的火、不是一片火）→ 余韵（火舌塌成沿划痕的暗红余烬线，两侧灰落回地皮）。
    /// 造型全自绘：只调 <see cref="PxBrushAsh"/> 灰系原语、PxFlameBrush 与 PxPainter 通用手法。
    /// 176×88、原点 (24,72)、1.0s、30fps、贴地。
    /// </summary>
    public sealed class PxTechBohui : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-bohui", "拨灰·Rake Ash", 176, 88, 24, 72, 1.0f, 30, "ground");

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
            public float X, H, Delay, Seed;
        }

        private readonly uint[] _ash;
        private readonly uint[] _redHot;
        private readonly uint _ember, _deep;
        private readonly Push[] _pushes;
        private readonly Tongue[] _tongues;
        private float _t;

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

            var r = new PxMath.Rng(seed * 17 + 3);

            // 被拨开的灰：沿划痕两侧错缝排开，划到哪里拨到哪里
            _pushes = new Push[20];
            for (int i = 0; i < _pushes.Length; i++)
            {
                _pushes[i] = new Push
                {
                    X = X0 + (X1 - X0) * ((i + 0.5f) / _pushes.Length) + r.Range(-1.4f, 1.4f),
                    Side = i % 2 == 0 ? 1f : -1f,
                    Off = r.Range(1.0f, 2.4f),
                    Size = r.Range(0.8f, 1.4f),
                    Seed = r.Int(0, 100000)
                };
            }

            // 顺划痕窜起的一排矮火舌：高低参差，错峰顶起
            _tongues = new Tongue[6];
            for (int i = 0; i < _tongues.Length; i++)
            {
                _tongues[i] = new Tongue
                {
                    X = X0 + (X1 - X0) * ((i + 0.5f) / _tongues.Length),
                    H = r.Range(6f, 10.5f),
                    Delay = 0.025f * i,
                    Seed = r.Int(0, 100000)
                };
            }
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>背层：划痕两侧摊开的灰床；划开后中段留出暗地皮。</summary>
        public void DrawBack(PxPainter p)
        {
            // 未划到的灰床：一条贴地薄灰，噪声斑驳
            PxBrushAsh.Patch(p, (X0 + X1) * 0.5f, -0.5f, (X1 - X0) * 0.55f, 1.6f, 71, _ash, 0.42f);

            // 收尾：拨开的灰落回两侧地皮
            if (_t > FlameEnd)
            {
                float k = 1f - PxMath.Smooth(FlameEnd, Gone, _t);
                foreach (var q in _pushes)
                {
                    p.Blend(q.X, -0.4f, _ash[3], 0.30f * k);
                }
            }
        }

        /// <summary>前层：划开的亮红缝、两侧拨灰、顺缝窜起的火舌、余烬线。</summary>
        public void Draw(PxPainter p)
        {
            // —— 主体：划痕自左向右划开，缝底透出一道贴地亮红 ——
            if (_t > SweepStart)
            {
                float u = PxMath.Seg(_t, SweepStart, ScratchEnd);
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

            // 被拨到两侧的灰粒：划过之后沿缝外移一点，随后落回
            foreach (var q in _pushes)
            {
                float past = PxMath.Seg(q.X, X0, X1) <= PxMath.Seg(_t, SweepStart, ScratchEnd) ? 1f : 0f;
                float y = q.Side * q.Off * past;
                float settle = 1f - PxMath.Smooth(FlameEnd, Gone, _t);
                PxBrushAsh.Grain(p, q.X, y - 0.4f, 0.85f * settle, q.Size, _ash, q.Seed);
            }

            // —— 峰值：火顺着划痕窜起，一排矮火舌（一条线上的火） ——
            if (_t > ScratchEnd - 0.05f)
            {
                foreach (var tg in _tongues)
                {
                    float a = _t - ScratchEnd - tg.Delay;
                    if (a < 0f) continue;
                    float rise = PxMath.Clamp(a / 0.09f);
                    float fall = PxMath.Clamp(1f - (a - 0.22f) / 0.30f);
                    float h = tg.H * rise * fall;
                    if (h < 1.5f) continue;
                    PxFlameBrush.Tongue(p, tg.X, -0.5f, h, 1.3f, 0f, (int)tg.Seed, _t, _redHot, 1f);
                }
            }

            // —— 余韵：塌成沿划痕的暗红余烬线，几点将熄的火心 ——
            if (_t > FlameEnd)
            {
                float k = 1f - PxMath.Smooth(FlameEnd, Gone, _t);
                PxCharBrush.Patch(p, (X0 + X1) * 0.5f, -0.5f, (X1 - X0) * 0.5f, 1.3f, 71,
                    _ash[5], _ash[4], _ember, 0.18f * k);
                for (int i = 0; i < 3; i++)
                {
                    float ex = X0 + (X1 - X0) * (0.25f + 0.25f * i);
                    float blink = 0.5f + 0.5f * (float)Math.Sin(_t * 6f + i * 2.1f);
                    PxEmberBrush.Ember(p, ex, -0.6f, blink * k, 0.8f,
                        new[] { _ember, _deep, _ash[3], _ash[5] }, 0f);
                }
            }
        }
    }
}
