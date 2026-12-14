using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 复燃·Rekindle（px-tech-furan）：目标身上被烫出一处火记——一块不规则凹陷焦面贴在体表，
    /// 一侧塌得更狠、边缘带缺口；中心暗红余烬按两拍明灭，2–3 条从边缘起步、中途分叉的不对称细裂，
    /// 只飘 2–3 颗剥下来的烬屑；火记本体不碎、不散。
    /// 不画符号、不画法阵星阵、不做左右对称几何图案、不从中心均匀放射裂纹。
    /// 112×84、原点 (56,72)、4.2s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechFuran : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-furan", "复燃·Rekindle",
            112, 84, 56, 72, 4.2f, 30, "ground");

        private const float Duration = 4.2f;
        private const float BurnEnd = 0.45f;
        private const float HoldPeriod = 1.25f;
        private const float CY = -22f;
        private const float Rx = 13f;
        private const float Ry = 10f;
        private const int Seed = 917;

        // [拍点, 强度, 是否重拍(lub)]：lub 整记亮一下，dub 轻一点
        private static readonly float[][] Beats =
        {
            new[] { 0.0f, 1f, 1f }, new[] { 0.30f, 0.5f, 0f }
        };

        // 不对称分叉细裂：都从焦边起步、走向不规则，中途分叉，不从中心均匀放射
        private static readonly List<float[]> CrackA = new List<float[]>
        {
            new[] { -9f, -7f }, new[] { -5f, -3f }, new[] { -2f, 1f }, new[] { 1f, 5f }
        };
        private static readonly List<float[]> ForkA = new List<float[]>
        {
            new[] { -5f, -3f }, new[] { -2f, -1f }, new[] { 2f, -4f }
        };
        private static readonly List<float[]> CrackB = new List<float[]>
        {
            new[] { 10f, -3f }, new[] { 6f, 0f }, new[] { 3f, 4f }
        };

        private struct Ash
        {
            public float X0, Y0, Vx, Vy, B0, Life, Ph;
        }

        private readonly uint[] _c;
        private readonly uint[] _spark;
        private readonly List<Ash> _ashes = new List<Ash>();
        private readonly float[][] _rim;
        private float _t;

        public PxTechFuran(uint[] palette = null, int seed = 7)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#160503"), PxColor.Hex("#381007"), PxColor.Hex("#6E1B0B"),
                PxColor.Hex("#A82E0E"), PxColor.Hex("#E85A1A"), PxColor.Hex("#FF8A3A"),
                PxColor.Hex("#FFC88A"), PxColor.Hex("#FFF3D8")
            }, 8);
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };

            var r = new PxMath.Rng(seed * 41 + 13);

            // 焦边：不规则焦黑点，右下方留出缺口不挂满，读成塌掉的一边
            int n = 16;
            _rim = new float[n][];
            for (int i = 0; i < n; i++)
            {
                float a = (i / (float)n) * PxMath.TAU + r.Range(-0.16f, 0.16f);
                _rim[i] = new[]
                {
                    a, Rx * r.Range(0.92f, 1.12f), Ry * r.Range(0.92f, 1.12f),
                    r.Range(0f, PxMath.TAU)
                };
            }

            // 剥下来的烬屑：只 3 颗，错峰从焦边脱开，缓缓上飘再被风带偏；火记本身留在原地
            for (int i = 0; i < 3; i++)
            {
                float a = r.Range(0.3f, 2.6f);
                _ashes.Add(new Ash
                {
                    X0 = (float)Math.Cos(a) * Rx,
                    Y0 = CY + (float)Math.Sin(a) * Ry,
                    Vx = r.Range(-7f, 7f),
                    Vy = -r.Range(8f, 20f),
                    B0 = 0.6f + i * 1.2f,
                    Life = r.Range(0.9f, 1.4f),
                    Ph = r.Range(0f, PxMath.TAU)
                });
            }
        }

        public void Update(float dt)
        {
            _t += dt;
        }

        /// <summary>两拍包络：up 重拍、light 轻拍、h 当前最强重拍（快涨慢落）。</summary>
        private void Beat(out float up, out float light, out float h)
        {
            up = light = h = 0f;
            if (_t < BurnEnd) return;
            float hold = _t - BurnEnd;
            foreach (var b in Beats)
            {
                float age = PxMath.Wrap(hold - b[0], HoldPeriod);
                if (age < 0f) continue;
                float env = age < 0.055f ? PxMath.Smooth(0f, 0.055f, age)
                    : 1f - PxMath.Smooth(0.055f, 0.24f, age);
                env = Math.Max(0f, env) * b[1];
                if (b[2] > 0.5f) { up += env; h = Math.Max(h, env); }
                else light += env;
            }
            up = PxMath.Clamp(up);
            light = PxMath.Clamp(light);
            h = PxMath.Clamp(h);
        }

        /// <summary>一条不对称细裂：暗底裂一层，暖烬芯一层，沿长度渐暗。</summary>
        private void DrawCrack(PxPainter p, List<float[]> pts, float k, float heat)
        {
            for (int i = 1; i < pts.Count; i++)
            {
                var a = pts[i - 1]; var b = pts[i];
                float fade = 1f - i / (float)pts.Count * 0.45f;
                p.Line(a[0], CY + a[1], b[0], CY + b[1], _c[0], 0.9f * k * fade);
                p.Line(a[0], CY + a[1], b[0], CY + b[1],
                    _c[2], k * fade * (0.55f + 0.45f * heat));
            }
        }

        public void DrawBack(PxPainter p)
        {
            float up, light, h;
            Beat(out up, out light, out h);
            // 焦记周围一缕暗红火晕，随拍鼓一下；首帧就在，不黑屏
            float g = 0.10f + 0.20f * h + 0.08f * light;
            p.Glow(0f, CY, 16f + 4f * h, _c[3], g);
        }

        public void Draw(PxPainter p)
        {
            float up, light, h;
            Beat(out up, out light, out h);

            // 烙记段：一小簇火点从上方压下来，把焦面烫出来
            if (_t < BurnEnd)
            {
                float u = PxMath.Smooth(0f, 0.4f, _t);
                float y = CY - 18f + 18f * u;
                p.Line(0f, CY - 18f, 0f, y, _c[5], 0.6f * (1f - u * 0.4f));
                p.Glow(0f, y, 5f, _c[6], 0.55f);
                p.Px(0f, y, _c[7]);
            }

            float heat = 0.22f + 0.48f * h + 0.16f * light;

            // 凹陷焦面：不规则边缘 + 内部余热斑块；整体略向左塌，右下留缺口
            PxCharBrush.Patch(p, -1.5f, CY, Rx, Ry, Seed, _c[0], _c[1], _c[3], heat);
            // 右下缺口：压一层 soot 把边缘咬掉一块
            for (int i = 0; i < 7; i++)
            {
                float nx = Rx * 0.55f + i * 1.1f;
                float ny = CY + Ry * 0.45f + (i % 2) * 1.2f;
                p.Dot(nx, ny, _c[0], 0.85f);
            }
            // 焦面内部炭粒余烬斑点
            for (int i = 0; i < 9; i++)
            {
                float a = PxMath.Rand(Seed, i, 3) * PxMath.TAU;
                float rr = PxMath.Rand(Seed, i, 5) * 0.85f;
                float sx = -1.5f + (float)Math.Cos(a) * Rx * rr;
                float sy = CY + (float)Math.Sin(a) * Ry * rr;
                float n = PxMath.Noise(sx * 0.5f + Seed, i * 7);
                p.Dot(sx, sy, n > 0.55f ? _c[2] : _c[1], 0.7f * heat + 0.2f);
            }

            // 不对称分叉细裂：从边缘起步、中途分叉，不从中心放射
            float ck = 0.35f + 0.55f * h;
            DrawCrack(p, CrackA, ck, heat);
            if (ck > 0.5f) DrawCrack(p, ForkA, ck * 0.7f, heat);
            DrawCrack(p, CrackB, ck * 0.9f, heat);

            // 焦边焦黑点：右下缺口段不挂
            foreach (var e in _rim)
            {
                if (e[0] > 0.2f && e[0] < 1.9f) continue;
                float x = (float)Math.Cos(e[0]) * e[1] - 1.5f;
                float y = CY + (float)Math.Sin(e[0]) * e[2];
                float blink = 0.55f + 0.45f * (float)Math.Sin(_t * 5f + e[3]);
                uint col = h > 0.55f ? _c[4] : blink > 0.7f ? _c[3] : _c[2];
                p.Dot(x, y, col, 0.55f + 0.45f * h);
            }

            // 记心：暗红余烬明灭，重拍中心透一点白热
            p.Dot(0f, CY, h > 0.5f ? _c[4] : _c[3], 0.85f);
            if (h > 0.55f)
            {
                p.Px(0f, CY, _c[6]);
                p.Glow(0f, CY, 4f, _c[4], 0.30f * h);
            }

            // 剥下来的烬屑：从焦边脱开，上飘后被风带偏；记本体不随之碎裂
            foreach (var a in _ashes)
            {
                float age = _t - a.B0;
                if (age < 0f || age > a.Life) continue;
                float k = 1f - age / a.Life;
                float x, y;
                PxEmberBrush.Fly(a.X0, a.Y0, a.Vx, a.Vy, age, 4f, -9f, out x, out y);
                PxEmberBrush.Ember(p, x, y, k, 1f + 0.6f * k, _spark, 2f);
            }
        }
    }
}
