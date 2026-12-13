using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 鬼火（上游 src/fx/critters/wisp.js 的移植）：一团带脸的灵魂火沿八字轨迹低空盘旋，
    /// 头顶三条火舌后掠，沿途撒下冷却的火球与上行火星，周身冷光包裹、心火发白。
    /// 128×104、原点 (64,96)、时长 3.2s 循环，地面底色。
    /// 火焰尾舌/火球/火星配方改编自 Sprite Fusion 开源 fire（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxWisp : IPxEffect
    {
        public const int FrameW = 128;
        public const int FrameH = 104;
        public const int FrameOx = 64;
        public const int FrameOy = 96;
        public const float Duration = 3.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("wisp", "鬼火",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;

        private readonly uint[] _C;
        private readonly float _hover;
        private readonly int _seed;
        private readonly PxParticles _ps;
        private float _t;

        private sealed class Loc
        {
            public float X, Y, VX, VY;
        }

        public PxWisp() : this(null, 36f, 1) { }

        public PxWisp(uint[] palette = null, float hover = 36f, int seed = 1)
        {
            _C = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#0a1f2e"), PxColor.Hex("#0f3d52"), PxColor.Hex("#14707e"), PxColor.Hex("#1fa8a8"),
                PxColor.Hex("#4fe0c8"), PxColor.Hex("#a8fff0"), PxColor.Hex("#ffffff")
            }, 7);
            _hover = hover;
            _seed = seed;
            _ps = new PxParticles(1, null, new[] { _C[6], _C[5], _C[4], _C[3] });
        }

        /// <summary>八字盘旋轨迹：位置与速度都闭合循环，供姿态、拖尾、粒子锚点共用。</summary>
        private Loc At(float t)
        {
            float a = (t / D) * PxMath.TAU;
            return new Loc
            {
                X = 34f * (float)Math.Sin(a),
                Y = -_hover - 10f * (float)Math.Sin(2f * a),
                VX = ((34f * PxMath.TAU) / D) * (float)Math.Cos(a),
                VY = ((-20f * PxMath.TAU) / D) * (float)Math.Cos(2f * a)
            };
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        public void DrawBack(PxPainter p)
        {
            float t = PxCritterShared.Shift(_t, D, _seed);
            Loc S = At(t);
            float near = PxMath.Clamp(1f - (-S.Y - 24f) / 30f);
            PxCritterShared.Shadow(p, S.X, 0f, 7f, 1.2f, _C[0], 0.4f);
            for (int x = -24; x <= 24; x += 6)
                p.Glow(S.X + x, -1f, 16f, _C[4], (0.08f + 0.1f * near) * (1f - Math.Abs(x) / 32f));
        }

        public void Draw(PxPainter p)
        {
            float t = PxCritterShared.Shift(_t, D, _seed);
            Loc S = At(t);
            uint[] heat = { _C[6], _C[6], _C[5], _C[5], _C[4], _C[4], _C[3], _C[3], _C[3] };

            float lean = PxMath.Clamp(-S.VX / 80f, -0.9f, 0.9f);
            float stretch = PxMath.Clamp(S.VY / 120f, -0.3f, 0.4f);
            float X = S.X, Y = S.Y;

            // 沿途撒下的火球，随上浮冷却退色
            PxCritterShared.Cycle(t, D, 30, _seed * 7 + 1, r => r.Range(0.3f, 0.6f), (age, L, r, i) =>
            {
                Loc S0 = At(PxMath.Wrap(t - age, D));
                PxCritterShared.Fly(S0.X + r.Range(-3f, 3f), S0.Y - r.Range(0f, 4f),
                    r.Range(-8f, 8f), -r.Range(6f, 16f), age, -40f, 2.5f, out float x, out float y);
                PxCritterShared.FirePuff(p, x, y, 1f - age / L, r.Range(1.2f, 2.6f), r.Next() * 100f, heat);
            });

            // 头顶三条火舌：随飞行方向后掠、随速度拉伸
            float[,] tails = { { -3.5f, 13f, 2.5f, 3f }, { 3.5f, 14f, 2.5f, 7f }, { 0f, 20f, 3.2f, 11f } };
            for (int li = 0; li < 4; li++)
                for (int k = 0; k < tails.GetLength(0); k++)
                {
                    float dx = tails[k, 0], h = tails[k, 1], w = tails[k, 2], n = tails[k, 3];
                    float hh = (h + 0.25f * h * PxCritterShared.Lnoise(t, D, 9, n, 5)) * (1f + stretch);
                    float sx = PxCritterShared.Lnoise(t, D, 6, n, 40) * 1.5f + lean * hh * 0.9f;
                    PxCritterShared.Tongue(p, X + dx, Y - 2f, hh, w, sx, t, D, (int)n, heat, li);
                }

            // 火头：白心、亮边，外缘随噪声闪动
            const float R = 7.5f;
            p.Shade(X - R - 2f, Y - R - 2f, X + R + 2f, Y + R + 2f, (x, y, o) =>
            {
                float dx = x - X, dy = y - Y;
                float ang = (float)Math.Atan2(dy, dx);
                float rr = R + 0.7f * PxCritterShared.Lnoise(t, D, 16, ang * 1.6f + 10f, 3) + (dy > 0f ? -0.6f : 0f);
                float d = (float)Math.Sqrt(dx * dx + dy * dy) / rr;
                if (d > 1f) { o.C = 0u; return; }
                o.C = d < 0.42f ? _C[6] : d < 0.68f ? _C[5] : d < 0.88f ? _C[4] : _C[3];
            });

            // 脸：眼睛朝向飞行方向，眨眼，小嘴
            int look = (int)Math.Round(PxMath.Clamp(S.VX / 60f, -1f, 1f));
            bool blink = PxMath.Wrap(t, D) > 2.2f && PxMath.Wrap(t, D) < 2.28f;
            foreach (int s in new[] { -1, 1 })
            {
                float ex = (float)Math.Round(X) + s * 2 - (s > 0 ? 0 : 1) + look;
                float ey = (float)Math.Round(Y) - 1f;
                if (blink)
                {
                    p.Px(ex, ey + 1f, _C[1]); p.Px(ex + 1, ey + 1f, _C[1]);
                }
                else
                {
                    for (int k = 0; k < 3; k++) { p.Px(ex, ey + k, _C[1]); p.Px(ex + 1, ey + k, _C[1]); }
                    p.Px(ex + (look > 0 ? 1f : 0f), ey, _C[6]);
                }
            }
            p.Px((float)Math.Round(X) + look, (float)Math.Round(Y) + 3f, _C[2]);
            p.Px((float)Math.Round(X) - 1 + look, (float)Math.Round(Y) + 3f, _C[2]);

            // 上行火星
            _ps.List.Clear();
            _ps.SetSimTime(t);
            PxCritterShared.Cycle(t, D, 26, _seed * 7 + 2, r => r.Range(0.8f, 1.6f), (age, L, r, i) =>
            {
                Loc S0 = At(PxMath.Wrap(t - age, D));
                float s = r.Next() * 100f;
                PxCritterShared.Fly(S0.X + r.Range(-5f, 5f), S0.Y - r.Range(4f, 12f),
                    r.Range(-20f, 20f), -r.Range(20f, 45f), age, -15f, 1.6f, out float x, out float y);
                var q = _ps.Spawn(PxKind.Ember, x + (float)Math.Sin(age * 2.3f + s) * 3f * Math.Min(1f, age), y,
                    0f, 0f, L, _C[4], r.Chance(0.3f) ? 2f : 1f, 0f, PxFlag.None);
                q.Seed = s;
                q.Life = L - age;
            });
            _ps.Draw(p);

            // 冷光包裹 + 心火
            float fl = 0.85f + 0.15f * PxCritterShared.Lnoise(t, D, 22, 0f, 9);
            p.Glow(X + lean * 3f, Y - 6f, 46f * fl, _C[4], 0.38f);
            p.Glow(X, Y - 1f, 13f, _C[5], 0.35f * fl);
        }
    }
}
