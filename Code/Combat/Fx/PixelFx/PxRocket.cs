using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火箭（上游 projectiles/rocket）：一枚弹体悬在右侧，尾喷鼓着一截脉动的烟尾焰，火星、余烬与翻涌的烟
    /// 被向后拽出。288×76、原点 (252,42)、时长 1.2s 循环、夜空背景。
    /// 烟尾、余烬与火光配方改编自 Sprite Fusion 的开源爆炸与火箭尾焰
    /// （https://www.spritefusion.com/pixel-art-vfx/explosion），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxRocket : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("rocket", "火箭", 288, 76, 252, 42, 1.2f, 30, "sky");

        private const float Speed = 120f;
        private const int Seed = 5;
        private const float Nozzle = -14f, Jet0 = 22f;

        private readonly uint[] _f;
        private readonly uint[] _m;
        private readonly uint[] _a;
        private readonly uint[] _sm;
        private readonly uint _outline;
        private readonly PxProjectileLib.PixelShape _ship;
        private float _t;

        public PxRocket()
        {
            _f = PxColor.Fit(new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"), PxColor.Hex("#f2561d"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"), PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"),
                PxColor.White
            }, 9);
            _m = PxColor.Fit(new[]
            {
                PxColor.Hex("#0f0d16"), PxColor.Hex("#25243a"), PxColor.Hex("#3e4058"), PxColor.Hex("#61667f"),
                PxColor.Hex("#8e97b0"), PxColor.Hex("#c4cce0"), PxColor.Hex("#f2f6ff")
            }, 7);
            _a = PxColor.Fit(new[]
            {
                PxColor.Hex("#3a0d14"), PxColor.Hex("#7c1a22"), PxColor.Hex("#bd2f2c"), PxColor.Hex("#ec5a45"),
                PxColor.Hex("#ff9b7e")
            }, 5);
            _sm = PxColor.Fit(new[]
            {
                PxColor.Hex("#26222e"), PxColor.Hex("#3d3846"), PxColor.Hex("#5a5463"), PxColor.Hex("#7e7887"),
                PxColor.Hex("#a7a1ad"), PxColor.Hex("#d0cad2"), PxColor.Hex("#f1ecee")
            }, 7);
            _outline = PxColor.Hex("#100d17");

            _ship = PxProjectileLib.BuildShape(-15f, -9f, 30, 19, set =>
            {
                var body = new Dictionary<int, char>
                {
                    { -3, '4' }, { -2, '6' }, { -1, '5' }, { 0, '4' }, { 1, '3' }, { 2, '2' }, { 3, '1' }
                };
                var seam = new Dictionary<int, char>
                {
                    { -3, '3' }, { -2, '4' }, { -1, '4' }, { 0, '3' }, { 1, '2' }, { 2, '1' }, { 3, '1' }
                };
                var paint = new Dictionary<int, char>
                {
                    { -3, 'd' }, { -2, 'e' }, { -1, 'e' }, { 0, 'd' }, { 1, 'c' }, { 2, 'b' }, { 3, 'a' }
                };
                for (int y = -3; y <= 3; y++)
                    for (int x = -11; x <= 5; x++)
                        set(x, y, body[y]);
                for (int y = -3; y <= 3; y++)
                {
                    set(-3, y, seam[y]);
                    set(-9, y, paint[y]);
                    set(-8, y, paint[y]);
                }
                var nose = new Dictionary<int, int>
                {
                    { 6, 3 }, { 7, 3 }, { 8, 2 }, { 9, 2 }, { 10, 1 }, { 11, 1 }, { 12, 0 }, { 13, 0 }
                };
                foreach (var kv in nose)
                    for (int y = -kv.Value; y <= kv.Value; y++)
                        set(kv.Key, y, paint[y]);
                set(7, -2, 'w');
                set(8, -2, 'w');
                set(9, -1, 'e');
                set(13, 0, 'e');
                var fins = new[] { new[] { -13, -8 }, new[] { -13, -9 }, new[] { -13, -10 }, new[] { -13, -11 } };
                for (int i = 0; i < fins.Length; i++)
                    for (int x = fins[i][0]; x <= fins[i][1]; x++)
                    {
                        set(x, -4 - i, x == fins[i][1] ? '5' : i > 1 ? '4' : '3');
                        set(x, 4 + i, x == fins[i][1] ? '3' : i > 1 ? '1' : '2');
                    }
                for (int y = -2; y <= 2; y++) set(-12, y, y < 0 ? '3' : '2');
                for (int y = -3; y <= 3; y++) set(-13, y, y < -1 ? '2' : '1');
                set(-14, -3, 'h');
                set(-14, 3, 'h');
                for (int y = -2; y <= 2; y++) set(-14, y, Math.Abs(y) < 2 ? 'x' : 'h');
            });
        }

        private uint Palette(char ch)
        {
            switch (ch)
            {
                case 'o': return _outline;
                case '1': return _m[1];
                case '2': return _m[2];
                case '3': return _m[3];
                case '4': return _m[4];
                case '5': return _m[5];
                case '6': return _m[6];
                case 'a': return _a[0];
                case 'b': return _a[1];
                case 'c': return _a[2];
                case 'd': return _a[3];
                case 'e': return _a[4];
                case 'w': return PxColor.White;
                case 'h': return _f[5];
                case 'x': return _f[8];
                default: return 0u;
            }
        }

        // 尾焰：喷口后一截鼓胀、随帧抖动的热锥，内藏脉动的同心烟环
        private void Jet(PxPainter p, float x0, float y0, float J, float wob, int fr)
        {
            var dia = new float[4];
            for (int i = 0; i < 4; i++)
                dia[i] = 3.6f + i * 4.3f + (PxMath.Rand(fr, i, 41) - 0.5f) * 0.7f;
            p.Shade(x0 - J - 2f, y0 - 6f, x0, y0 + 6f, (x, y, o) =>
            {
                float u = x0 - x;
                if (u < 0f) return;
                float q = u / J;
                if (q > 1.05f) return;
                float ady = Math.Abs(y - y0), qq = Math.Min(q, 1f);
                float w = (2.6f + 2.4f * (float)Math.Pow(qq, 0.7f)) * (1f - qq * qq) * wob;
                float m = w - ady + (PxMath.Rand((int)Math.Floor(x) * 7 + (int)Math.Floor(y) * 131, fr) - 0.5f)
                    * 0.9f * Math.Min(1f, 0.25f + q * 2f);
                if (m < -0.5f) return;
                if (m < 0.5f) { o.C = _f[q < 0.45f ? 3 : 2]; o.A = 1f; return; }
                for (int i = 0; i < dia.Length; i++)
                {
                    if (dia[i] > J * 0.72f) break;
                    float d = Math.Abs(u - dia[i]) / (1.9f - i * 0.15f) + ady / (1.7f - i * 0.25f);
                    if (d < 1f) { o.C = d < 0.55f && i < 3 ? _f[8] : _f[7]; o.A = 1f; return; }
                }
                if (u < 1.6f && ady < 1.6f) { o.C = _f[8]; o.A = 1f; return; }
                float lvl = (1f - ady / Math.Max(0.6f, w)) * (1f - (float)Math.Pow(qq, 1.5f));
                o.C = lvl > 0.62f ? (u < 3f ? _f[7] : _f[5]) : lvl > 0.38f ? _f[5] : lvl > 0.16f ? _f[4] : _f[3];
                o.A = 1f;
            });
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            const float V = Speed, D = 1.2f;
            float t = _t % D;
            int fr = (int)Math.Floor(t * 30f + 1e-6f);
            float Bob(float tt) => (float)Math.Round((float)Math.Sin((tt / D) * PxMath.TAU) * 0.62f);
            float by = Bob(t);
            float J = Jet0 * (0.84f + 0.32f * PxMath.Rand(fr, Seed, 1));
            float wob = 0.92f + 0.16f * PxMath.Rand(fr, Seed, 2);
            float fl = J / Jet0;
            float left = -Meta.Ox + 2;
            uint[] sp = { _f[7], _f[6], _f[4], _f[3] };

            // 烟：喷出后被尾流向后拽，鼓胀、翻涌、升起，贴着左侧边缘裁干净
            var list = new List<PxProjectileLib.PuffQ>();
            PxProjectileLib.Beat(t, D, 66, Seed + 1, r => r.Range(1.1f, 1.45f), (age, life, r, idx) =>
            {
                var w = PxProjectileLib.Wake(Nozzle - Jet0 * r.Range(0.62f, 0.8f), Bob(t - age) + r.Range(-1f, 1f),
                    -r.Range(75f, 105f), r.Range(-20f, 20f), age, V, 3f, 0f);
                float k = age / life;
                float rise = 0.5f * r.Range(6f, 16f) * age * age;
                float sway = (float)Math.Sin(age * 2.3f + r.Range(0f, PxMath.TAU)) * age * 2f;
                float rad = r.Range(2.2f, 3f) + ((r.Chance(0.25f) ? r.Range(14f, 19f) : r.Range(8f, 13f)) - 2.6f)
                    * (1f - (float)Math.Exp(-2.2f * age));
                if (w[0] - rad < left + 1f) return;
                float a = Math.Min(1f, age * 16f) * (float)Math.Pow(1f - k, 1.25f) * 0.68f
                    * PxMath.Smooth(left, left + 40f, w[0] - rad);
                list.Add(new PxProjectileLib.PuffQ
                {
                    X = w[0], Y = w[1] - rise + sway, R = rad, A = a,
                    B = PxMath.Clamp(0.95f - k * 0.75f + r.Range(-0.08f, 0.08f)),
                    W = (float)Math.Exp(-age * r.Range(3.5f, 6f))
                });
            });
            PxProjectileLib.Cloud(p, list, _sm, new[]
            {
                PxColor.Mix(_f[0], _sm[0], 0.5f), PxColor.Mix(_f[1], _sm[1], 0.45f),
                PxColor.Mix(_f[2], _sm[2], 0.35f), _f[3], _f[4], _f[6], _f[7]
            }, 1.3f, 0.86f, null, 1.5f);
            p.Glow(Nozzle - Jet0 - 6f, by, 26f, _f[4], 0.24f * fl);

            // 余烬：喷出后放慢、冷却，零星熄在尾流里
            PxProjectileLib.Beat(t, D, 9, Seed + 4, r => r.Range(0.6f, 1.1f), (age, life, r, idx) =>
            {
                float k = 1f - age / life;
                var w = PxProjectileLib.Wake(Nozzle - Jet0 * 0.6f, Bob(t - age),
                    -r.Range(40f, 120f), r.Range(-40f, 30f), age, V, 2.5f, -8f);
                if (w[0] < left + 2f || (k < 0.3f && PxMath.Rand(fr, r.Int(0, 999)) < 0.5f)) return;
                uint c = k > 0.6f ? _f[6] : k > 0.3f ? _f[4] : _f[2];
                p.Px(w[0], w[1], c);
                p.Glow(w[0], w[1], 3f, c, 0.35f * k);
            });

            // 火舌：一小团团从喷口吐出，向后拖短、熄灭
            PxProjectileLib.Beat(t, D, 30, Seed + 3, r => r.Range(0.08f, 0.16f), (age, life, r, idx) =>
            {
                float k = age / life;
                var w = PxProjectileLib.Wake(Nozzle - Jet0 * r.Range(0.6f, 0.9f), Bob(t - age) + r.Range(-1.5f, 1.5f),
                    -r.Range(10f, 50f), r.Range(-12f, 12f), age, V, 4f, -30f);
                int idx2 = 7 - (int)Math.Floor((float)Math.Pow(k, 0.7f) * 4f);
                float rad = r.Range(1.2f, 2.2f) * (1f - k * 0.6f);
                p.Circle(w[0], w[1], rad, _f[idx2 - 2]);
                p.Circle(w[0] + rad * 0.25f, w[1] - rad * 0.1f, rad * 0.65f, _f[idx2]);
                p.Glow(w[0], w[1], rad * 2.4f + 2f, _f[idx2], 0.2f * (1f - k));
            });

            // 火星：主尾流里的亮线，少量长尾被拽出
            PxProjectileLib.Beat(t, D, 30, Seed + 2, r => r.Range(0.18f, 0.45f), (age, life, r, idx) =>
            {
                var w = PxProjectileLib.Wake(Nozzle - r.Range(2f, Jet0 * 0.7f), Bob(t - age) + r.Range(-1.5f, 1.5f),
                    -r.Range(20f, 190f), r.Range(-80f, 50f), age, V, 2.6f, 160f);
                if (w[0] > left + 10f)
                    PxProjectileLib.Spark(p, w[0], w[1], w[2], w[3], 1f - age / life, sp);
            });
            PxProjectileLib.Beat(t, D, 8, Seed + 6, r => r.Range(0.5f, 0.8f), (age, life, r, idx) =>
            {
                var w = PxProjectileLib.Wake(Nozzle - r.Range(4f, Jet0 * 0.8f), Bob(t - age) + r.Range(-1f, 1f),
                    -r.Range(10f, 80f), r.Range(-60f, 10f), age, V, 1.8f, 170f);
                if (w[0] > left + 10f)
                    PxProjectileLib.Spark(p, w[0], w[1], w[2], w[3], 1f - age / life, sp, 0.5f);
            });

            Jet(p, Nozzle, by + 0.5f, J, wob, fr + Seed * 31);

            // 弹体：金属筒身、涂装鼻锥、尾翼与喷口环
            PxArt.Sprite(p, _ship.Rows, Palette, _ship.X0, _ship.Y0 + by);

            // 光：尾流一团柔光，喷口白热，地面与翼下接住一抹
            p.Glow(Nozzle - 10f, by, 60f, _f[4], 0.28f * fl);
            p.GlowLine(Nozzle - 3f, by + 0.5f, Nozzle - J * 0.9f, by + 0.5f, 11f, _f[4], 0.2f);
            p.Glow(Nozzle - 1f, by + 0.5f, 8f, _f[7], 0.45f);
            p.Glow(Nozzle + 3f, by + 5f, 12f, _f[4], 0.22f * fl);
        }
    }
}
