using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 守薪·Guard the Hearth（px-tech-shouxin）：Boon·护盾，薪火律·三阶。
    /// 现象：一圈余烬从脚边卷上身前，贴成一层薄亮的壳，壳面火星明灭。
    /// 四拍：起手（余烬从脚边旋起）→ 主体（旋流卷上身前、贴上半椭圆薄壳）
    ///      → 定帧（壳面最亮一拍）→ 余韵（壳维持微光，火星明灭，缓缓冷却）。
    /// 不画人体/躯干/四肢剪影：壳只是身前一道半椭圆弧层，上下起止 + 弧的弧度表达空间，
    /// 不闭合成人形；不画圆/椭圆闭合包裹、盾形、网格、蓝膜、六边形。
    /// 造型全自绘：只调 PxEmberBrush / PxCharBrush 与 PxPainter 通用手法。
    /// 112×100、原点 (56,88)、2.2s、30fps、贴地。
    /// </summary>
    public sealed class PxTechShouxin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-shouxin", "守薪·Guard the Hearth", 112, 100, 56, 88, 2.2f, 30, "ground");

        private const float Rise = 0.22f;     // 脚边余烬旋起
        private const float SweepEnd = 1.15f; // 卷上身前贴壳
        private const float PeakEnd = 1.45f;
        private const float Gone = 2.20f;

        // 身前半椭圆壳：中心 CY、横半径 Rx、竖半径 Ry（只走上半弧，底部在脚边开口）
        private const float ShellCY = -13f;
        private const float ShellRx = 11f;
        private const float ShellRy = 15f;

        // [拍点, 强度, 是否重拍(lub)]：壳面两拍明灭
        private static readonly float[][] Beats =
        {
            new[] { 0.55f, 1f, 1f }, new[] { 0.75f, 0.5f, 0f },
            new[] { 1.15f, 1f, 1f }, new[] { 1.35f, 0.5f, 0f }
        };

        private struct Spiral
        {
            public float Side, H0, H1, B0, Life, Size, Seed;
        }

        private struct Spot
        {
            public float X, Y, Ph, W;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _char, _ember, _smoke;
        private readonly Spiral[] _spirals;
        private readonly Spot[] _spots;
        private float _t;

        public PxTechShouxin(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFF8E2"), PxColor.Hex("#FFE7A8"), PxColor.Hex("#FFC258"),
                PxColor.Hex("#FF9128"), PxColor.Hex("#D05711"), PxColor.Hex("#7E300B"),
                PxColor.Hex("#33110A")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFFBCC"), PxColor.Hex("#FFE07A"),
                PxColor.Hex("#FFA032"), PxColor.Hex("#E8601A")
            };
            _soot = PxColor.Hex("#33110A");
            _char = PxColor.Hex("#241006");
            _ember = PxColor.Hex("#D05711");
            _smoke = PxColor.Hex("#6B5A50");

            var r = new PxMath.Rng(seed * 17 + 5);

            // 旋流余烬：贴着身前弧从脚边卷到胸前，左右错峰
            _spirals = new Spiral[11];
            for (int i = 0; i < _spirals.Length; i++)
            {
                _spirals[i] = new Spiral
                {
                    Side = i % 2 == 0 ? 1f : -1f,
                    H0 = 0f,
                    H1 = -r.Range(12f, 26f),
                    B0 = Rise + 0.05f + 0.07f * i,
                    Life = r.Range(0.55f, 0.85f),
                    Size = r.Range(0.9f, 1.2f),
                    Seed = r.Int(0, 9000)
                };
            }

            // 壳面火星：高低错开，不成左右对称两点（避免读成面孔）
            _spots = new Spot[4];
            float[][] sp =
            {
                new[] { 4.5f, -10f }, new[] { -3.5f, -16f },
                new[] { 1.5f, -21f }, new[] { -5.5f, -7f }
            };
            for (int i = 0; i < _spots.Length; i++)
            {
                _spots[i] = new Spot
                {
                    X = sp[i][0], Y = sp[i][1],
                    Ph = r.Range(0f, PxMath.TAU), W = r.Range(0.7f, 1.1f)
                };
            }
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>壳的总体显隐：旋流段贴上、定帧最亮、收尾冷却。</summary>
        private float ShellK()
        {
            float inK = PxMath.Smooth(Rise, SweepEnd, _t);
            float cool = 1f - PxMath.Smooth(PeakEnd, Gone, _t);
            return inK * cool;
        }

        /// <summary>当前最强重拍（快涨 0.06s、慢落 0.26s）。</summary>
        private void Beat(out float h)
        {
            h = 0f;
            foreach (var b in Beats)
            {
                float age = _t - b[0];
                if (age < 0f) continue;
                float env = age < 0.06f ? PxMath.Smooth(0f, 0.06f, age)
                    : 1f - PxMath.Smooth(0.06f, 0.26f, age);
                env = Math.Max(0f, env) * b[1];
                if (b[2] > 0.5f) h = Math.Max(h, env);
            }
            h = PxMath.Clamp(h);
        }

        /// <summary>背层：脚边一小摊余热炭痕（贴地，不画人形）。</summary>
        public void DrawBack(PxPainter p)
        {
            float heat = 0.10f + 0.22f * ShellK();
            PxCharBrush.Patch(p, 0f, 0.5f, 8.5f, 1.6f, 217, _soot, _char, _ember, heat);
        }

        public void Draw(PxPainter p)
        {
            float k = ShellK();
            float h;
            Beat(out h);
            float peak = PxMath.Bump(_t, Rise, PeakEnd);

            DrawSpiral(p, k);
            DrawShell(p, k, h, peak);
            DrawSpots(p, k, h, peak);

            // 收尾一缕暖灰烟
            if (_t > PeakEnd)
            {
                float sk = 1f - PxMath.Smooth(PeakEnd, Gone, _t);
                float st = PxMath.Smooth(PeakEnd + 0.1f, Gone, _t);
                p.Dot(-1f - 2f * st, -26f - 4f * st, _smoke, 0.18f * sk);
            }
        }

        /// <summary>旋流余烬：贴身前弧从脚边卷到胸前，贴壳后落成壳面火星。</summary>
        private void DrawSpiral(PxPainter p, float k)
        {
            for (int i = 0; i < _spirals.Length; i++)
            {
                Spiral s = _spirals[i];
                float age = _t - s.B0;
                if (age < 0f || age > s.Life) continue;
                float u = age / s.Life;
                float y = s.H0 + (s.H1 - s.H0) * u;
                // 落到半椭圆弧上
                float q = (y - ShellCY) / ShellRy;
                float x = s.Side * ShellRx * (float)Math.Sqrt(Math.Max(0f, 1f - q * q));
                float life = 1f - u;
                PxEmberBrush.Ember(p, x, y, life * s.Size, s.Size, _spark, 2f);
            }
        }

        /// <summary>半椭圆薄壳：身前弧一层半透暖雾 + 弧沿薄亮边，随两拍明灭；不闭合成人形。</summary>
        private void DrawShell(PxPainter p, float k, float h, float peak)
        {
            if (k <= 0.02f) return;
            float pulse = 0.70f + 0.45f * h;

            // 弧内半透暖雾：只取半椭圆上半，噪声咬孔压密度
            p.Shade(-ShellRx, ShellCY - ShellRy, ShellRx, 1f, (x, y, o) =>
            {
                float dx = x / ShellRx, dy = (y - ShellCY) / ShellRy;
                if (dx * dx + dy * dy > 1f) return;
                if (y > 0f) return; // 底部开口，不在脚边封底
                float n = PxMath.Noise(x * 0.4f + y * 0.3f, 733);
                if (n < -0.30f) return;
                float depth = 1f - (dx * dx + dy * dy) * 0.78f;
                o.C = depth > 0.6f ? _hot[3] : _hot[4];
                o.A = Math.Min(0.55f, (0.16f + 0.20f * depth) * k * pulse);
            });

            // 弧沿薄亮边：走上半椭圆一圈，底部留开口
            const int Steps = 26;
            for (int i = 0; i <= Steps; i++)
            {
                float th = 0.10f * PxMath.PI + (0.80f * PxMath.PI) * i / Steps;
                float jag = 0.8f + 0.5f * (PxMath.Noise(i * 0.5f + _t * 1.2f, 611) - 0.5f) * 2f;
                float x = ShellRx * jag * (float)Math.Cos(th);
                float y = ShellCY + ShellRy * jag * (float)Math.Sin(th);
                float blink = 0.5f + 0.5f * (float)Math.Sin(_t * 5.2f + i * 0.4f);
                uint col = peak > 0.5f ? _hot[1] : _hot[2];
                p.Dot(x, y, col, (0.45f + 0.40f * blink) * k * pulse);
                if (blink > 0.7f) p.Dot(x - (float)Math.Cos(th), y, _hot[3], 0.5f * k * pulse);
            }
        }

        /// <summary>壳面明灭火星：两拍一明，重拍透一点白热。</summary>
        private void DrawSpots(PxPainter p, float k, float h, float peak)
        {
            if (k <= 0.02f) return;
            for (int i = 0; i < _spots.Length; i++)
            {
                Spot s = _spots[i];
                float blink = 0.5f + 0.5f * (float)Math.Sin(_t * 6.0f + s.Ph);
                float sk = blink * k * s.W * (0.70f + 0.40f * h);
                if (sk <= 0.04f) continue;
                p.Glow(s.X, s.Y, 2.6f, _hot[3], 0.22f * sk);
                p.Dot(s.X, s.Y, blink > 0.72f ? _hot[1] : _hot[2], sk);
                if (peak > 0.6f) p.Px(s.X, s.Y, _hot[0]);
            }
        }
    }
}
