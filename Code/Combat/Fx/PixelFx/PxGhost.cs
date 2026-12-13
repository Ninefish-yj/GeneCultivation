using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 小鬼魂（上游 src/fx/critters/ghost.js 的移植）：白布鬼魂在地面上方左右漂浮、上下起伏，
    /// 波浪裙摆随漂移拖曳，小手扑扇，眼珠转动眨眼，裙摆落下微光浮尘。96×100、原点 (48,90)、
    /// 时长 2.4s 循环，地面底色。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxGhost : IPxEffect
    {
        public const int FrameW = 96;
        public const int FrameH = 100;
        public const int FrameOx = 48;
        public const int FrameOy = 90;
        public const float Duration = 2.4f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("ghost", "鬼魂",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float R = 10.5f;
        private const float Top = 2f * R + 9f;

        private readonly uint[] _C;
        private readonly float _hover;
        private readonly int _seed;
        private readonly PxCritterGrid _g = new PxCritterGrid(-20, -40, 40, 46);
        private float _t;

        public PxGhost() : this(null, 14f, 1) { }

        public PxGhost(uint[] palette = null, float hover = 14f, int seed = 1)
        {
            _C = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#10142a"), PxColor.Hex("#232c52"), PxColor.Hex("#3e4f86"), PxColor.Hex("#6b84bb"),
                PxColor.Hex("#a3b8e2"), PxColor.Hex("#d8e4ff"), PxColor.Hex("#ffffff")
            }, 7);
            _hover = hover;
            _seed = seed;
        }

        /// <summary>悬浮位置：缓慢左右漂移 + 上下起伏，都闭合循环。</summary>
        private void At(float t, out float x, out float y)
        {
            float a = (t / D) * PxMath.TAU;
            x = 4f * (float)Math.Sin(a);
            y = -_hover - 3f * (float)Math.Sin(2f * a + 0.8f);
        }

        /// <summary>裙摆高度 h 处的半宽：圆顶接向裙身，越靠近裙摆越放宽。</summary>
        private static float HalfW(float h)
        {
            if (h > Top || h < -1f) return -1f;
            if (h > Top - R)
                return (float)Math.Sqrt(Math.Max(0f, R * R - (h - (Top - R)) * (h - (Top - R))));
            return PxMath.Lerp(R + 2.2f, R, (float)Math.Pow(h / (Top - R), 0.7f));
        }

        private void Sheet(float lagX, out float top)
        {
            var g = _g;
            g.Clear();
            float ph = (tRef / D) * PxMath.TAU * 2f;
            const int NL = 4;
            float HW = R + 2.2f, LW = (2f * HW) / NL;

            // 下层裙身随头部漂移滞后拖曳
            float Off(float h) => lagX * (float)Math.Pow(1f - PxMath.Clamp(h / Top), 1.4f);

            // 裙摆四个圆瓣，依次抬起形成波纹
            (int j, float u, float d) Lobe(float X)
            {
                int j = PxMath.ClampInt((int)Math.Floor((X + HW) / LW), 0, NL - 1);
                float c = -HW + (j + 0.5f) * LW;
                float u = (X - c) / (LW / 2f);
                float d = (2.2f + 1.1f * (float)Math.Sin(ph - j * 1.5f))
                    * (float)Math.Sqrt(Math.Max(0f, 1f - u * u));
                return (j, u, d);
            }

            bool Inside(float x, float y)
            {
                float h = -y, X = x - Off(h);
                if (h < 0 && -h > Lobe(X).d) return false;
                float hw = HalfW(Math.Max(0f, h));
                return hw >= 0f && Math.Abs(X) <= hw;
            }

            // 小手：扑扇的圆突
            bool Arm(float x, float y)
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    float ax = s * (R + 1.2f) + Off(13f);
                    float ay = -13f + 1.6f * (float)Math.Sin(ph + s * 1.3f);
                    if (((x - ax) / 3f) * ((x - ax) / 3f) + ((y - ay) / 2.2f) * ((y - ay) / 2.2f) <= 1f) return true;
                }
                return false;
            }

            bool Any(float x, float y) => Inside(x, y) || Arm(x, y);

            float lx = -9f, ly = -Top - 1f;
            bool Lit(float x, float y, float k) => Any(lx + (x - lx) / k, ly + (y - ly) / k);

            g.Shade(-19, -Top - 2, 19, 5, (x, y, o) =>
            {
                if (!Any(x, y)) return 0u;
                float h = -y, X = x - Off(h);
                int i = Lit(x, y, 0.62f) ? 5 : 4;
                if (!Any(x + 2.4f, y + 1.8f)) i = 3;
                if (!Any(x + 1.2f, y + 1f) && X > 2f) i = 2;
                // 圆顶左上内侧的一道亮弧
                if (h > Top - R - 2f && X < 1f && !Any(x - 1.5f, y - 1.5f) && Any(x - 0.6f, y - 0.6f)) i = 6;
                // 裙摆：瓣下与瓣右更暗，瓣与瓣交界处有折痕
                if (h < 1f)
                {
                    var L = Lobe(X);
                    if (L.u > 0.1f || -h > L.d - 1.2f) i = Math.Min(i, 3);
                }
                // 褶皱：自瓣间缺口向下的短折痕，左侧受光
                if (h < 7f && h >= -0.5f)
                {
                    for (int j = 1; j < NL; j++)
                    {
                        float cx = -HW + j * LW + 0.6f * (float)Math.Sin(ph - j);
                        float w = (7f - h) * 0.09f;
                        if (Math.Abs(X - cx) <= w + 0.3f) i = Math.Min(i, 3);
                        else if (cx - X > w + 0.3f && cx - X < w + 1.3f && i == 4) i = 5;
                    }
                }
                o.A = h < 2f ? 0.86f : 0.95f;
                return _C[i];
            });
            top = Top;
        }

        private float tRef;

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        public void DrawBack(PxPainter p)
        {
            float t = PxCritterShared.Shift(_t, D, _seed);
            At(t, out float sx, out float sy);
            float hgt = PxMath.Clamp((-sy - 8f) / 16f);
            PxCritterShared.Shadow(p, sx, 0f, 11f - 3f * hgt, 1.6f, _C[0], 0.55f - 0.2f * hgt);
            for (int x = -24; x <= 24; x += 6)
                p.Glow(sx + x, -1f, 16f, _C[4], 0.14f * (1f - Math.Abs(x) / 34f) * (1f - 0.4f * hgt));
        }

        public void Draw(PxPainter p)
        {
            float t = PxCritterShared.Shift(_t, D, _seed);
            tRef = t;
            At(t, out float sx, out float sy);
            At(t - 0.3f, out float px, out _);
            float lagX = px - sx;

            Sheet(lagX, out float top);

            // 眼睛左右瞟、眨眼，小嘴 O 形
            float wrap = PxMath.Wrap(t, D);
            int look = wrap < 0.7f ? 0 : wrap < 1.3f ? 1 : wrap < 1.9f ? -1 : 0;
            bool blink = wrap > 1.95f && wrap < 2.03f;
            float ey = -top + R - 1f;
            float mo = 0.5f + 0.5f * (float)Math.Sin((t / D) * PxMath.TAU * 2f);

            for (int s = -1; s <= 1; s += 2)
            {
                float ex = s * 4f - (s > 0 ? 1f : 0f) + look;
                if (blink)
                {
                    _g.Set(ex, ey + 2f, _C[1]);
                    _g.Set(ex + 1, ey + 2f, _C[1]);
                }
                else
                {
                    for (int k = 0; k < 4; k++)
                    {
                        _g.Set(ex, ey + k, _C[0]);
                        _g.Set(ex + 1, ey + k, _C[0]);
                    }
                    _g.Set(ex + (look < 0 ? 0f : 1f), ey, _C[2]);
                }
            }
            float my = ey + 6f;
            _g.Set(look - 1, my, _C[1]);
            _g.Set(look, my, _C[1]);
            if (mo > 0.4f)
            {
                _g.Set(look - 1, my + 1, _C[0]);
                _g.Set(look, my + 1, _C[0]);
            }
            _g.Outline((x, y, nx, ny) => ny > 0f ? _C[2] : _C[1], 0.95f);
            _g.Draw(p, 1f, sx, sy);

            // 浮尘自裙摆落下，边沉边飘边淡
            PxCritterShared.Cycle(t, D, 12, _seed * 3 + 1, r => r.Range(1f, 1.7f), (age, L, r, i) =>
            {
                At(PxMath.Wrap(t - age, D), out float x0, out float y0);
                float k = age / L;
                x0 += r.Range(-10f, 10f);
                y0 += 1.5f;
                float x = x0 + (float)Math.Sin(age * 2.2f + i) * 2.4f;
                float y = y0 + r.Range(5f, 11f) * age - 3f * age * age;
                float a = Math.Min(1f, k * 6f) * Math.Min(1f, (1f - k) * 2.2f);
                float tw = 0.6f + 0.4f * (float)Math.Sin(age * 8f + i * 1.7f);
                p.Dot(x, y, tw > 0.8f ? _C[6] : _C[5], a);
                if (r.Chance(0.3f)) p.Dot(x, y - 1f, _C[4], a * 0.7f);
                p.Glow(x, y, 7f, _C[4], 0.42f * a * tw);
            });

            // 周身冷光
            p.Glow(sx, sy - top * 0.55f, 54f, _C[3], 0.3f);
            p.Glow(sx - 3f, sy - top * 0.72f, 14f, _C[5], 0.12f);
        }
    }
}
