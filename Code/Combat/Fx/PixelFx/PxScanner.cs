using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 扫描锁定（上游 src/fx/scifi/scanner.js 的移植）：四角 L 形夹扣到身体，一道扫描线从头到脚扫过、
    /// 留下冷却轮廓，读数计数到 OK 后松开。112×78、原点 (42,58)、时长 3.2s 循环、30fps、地面底。
    /// 角色掩膜按前序（PxFreeze）内联近似：沿用 stockActor(2) 的 HERO2 24×38 ASCII 位图与 DUMMY_PAL。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxScanner : IPxEffect
    {
        public const int FrameW = 112;
        public const int FrameH = 78;
        public const int FrameOx = 42;
        public const int FrameOy = 58;
        public const float Duration = 3.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("scanner", "扫描锁定",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float LOCK = 0.3f, SCAN0 = 0.42f, SCAN1 = 1.6f, DONE = 1.75f, LET = 2.5f;

        private static readonly string[] Hero2 =
        {
            "...........kkk..........",
            "..........kAABk.........",
            ".........kAAABJk........",
            ".........kABBJJk........",
            ".........kBBBJCDk.......",
            ".........kBCJDDDk.......",
            ".........kkJJJDk........",
            ".......kkkkABBJCkk......",
            "......kAABCJBCCCkDk.....",
            "......kABBCJCCCmDkDk....",
            "......kBBCDDJCDDDkDk....",
            "......kABCDJDDDDDkk.....",
            ".....kAABDkDDDDJkk......",
            ".....kABCDkDDJJGkk......",
            ".....kABCkJJJGGGkk......",
            "....kJJCDkFFFGGGk.......",
            "....kAJJDkJJJGGGk.......",
            "....kJCJJkABBJGGk.......",
            ".....kJCCkBBCDJJJk......",
            ".....kCCCJBBCDJJDk......",
            ".....kCCCDJCCDkJDDk.....",
            "......kCDDJBCDkDDDk.....",
            ".......kDJJJCDkDDDkk....",
            ".......kJBCJCDkDDDkk....",
            ".......kBDJBCDkCDDkk....",
            "........kJJBCDkCDDk.....",
            "........kBBBCDkCCDDk....",
            "........kBBBCDkCCDDk....",
            ".........kBBCDkJDDDk....",
            "........kBJJJJkCJJJk....",
            "........kBBCCDkCCDDk....",
            "........kBBCDDkCDDk.....",
            "........kBBCDkCCDDk.....",
            "........kBCCDkCCDDk.....",
            "........kBCDDkCDDDk.....",
            ".......kJBCJkkkDJkkkk...",
            ".......kAJJAAAAkCCCCCk..",
            "........kkkkkkkkkkkkk...",
        };

        private static uint Pal(char ch)
        {
            switch (ch)
            {
                case 'k': return PxColor.Hex("#0e0c14");
                case 'A': return PxColor.Hex("#e4e6ec");
                case 'B': return PxColor.Hex("#b6b9c3");
                case 'C': return PxColor.Hex("#868995");
                case 'D': return PxColor.Hex("#5c5e6a");
                case 'E': return PxColor.Hex("#6e707c");
                case 'F': return PxColor.Hex("#4b4d58");
                case 'G': return PxColor.Hex("#34353f");
                case 'J': return PxColor.Hex("#2a2b33");
                case 'm': return PxColor.Hex("#f53cd1");
                default: return 0u;
            }
        }

        private readonly uint[] _C;
        private readonly int _W, _H, _Ax, _Ay;
        private readonly bool[,] _mask;
        private readonly List<(float X, float Y)> _edge;
        private readonly Dictionary<int, float[]> _rows;
        private readonly PxGhosts _ghosts;
        private readonly int _seed;
        private float _t;

        public PxScanner() : this(null, 22) { }

        public PxScanner(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#03140a"), PxColor.Hex("#06301a"), PxColor.Hex("#0c5a2c"), PxColor.Hex("#16893e"),
                PxColor.Hex("#2cc256"), PxColor.Hex("#7cf08c"), PxColor.Hex("#d0ffd4"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _seed = seed;

            _H = Hero2.Length;
            _W = Hero2[0].Length;
            _Ax = -_W / 2;
            _Ay = -_H;
            _mask = new bool[_H, _W];
            for (int y = 0; y < _H; y++)
                for (int x = 0; x < _W; x++)
                    _mask[y, x] = (x < Hero2[y].Length && Hero2[y][x] != '.');

            bool On(int x, int y) => x >= 0 && y >= 0 && x < _W && y < _H && _mask[y, x];
            _edge = new List<(float, float)>();
            _rows = new Dictionary<int, float[]>();
            for (int y = -1; y <= _H; y++)
                for (int x = -1; x <= _W; x++)
                {
                    if (On(x, y))
                    {
                        float sx = _Ax + x, sy = _Ay + y;
                        if (!_rows.TryGetValue((int)sy, out var r)) r = new[] { sx, sx };
                        _rows[(int)sy] = new[] { Math.Min(r[0], sx), Math.Max(r[1], sx) };
                    }
                    else if (On(x - 1, y) || On(x + 1, y) || On(x, y - 1) || On(x, y + 1))
                        _edge.Add((_Ax + x, _Ay + y));
                }

            _ghosts = BuildGhosts();
        }

        private static float InOutSine(float t) =>
            -(float)(Math.Cos(Math.PI * t) - 1.0) / 2f;

        private float ScanY(float t) => PxMath.Lerp(_Ay - 3f, 1f,
            InOutSine(PxMath.Clamp((t - SCAN0) / (SCAN1 - SCAN0))));

        private float ScanT(float y)
        {
            float v = PxMath.Clamp((y + 0.5f - (_Ay - 3f)) / (4f - _Ay), 0f, 1f);
            return SCAN0 + ((SCAN1 - SCAN0) * (float)Math.Acos(1f - 2f * v)) / (float)Math.PI;
        }

        private PxGhosts BuildGhosts()
        {
            var g = new PxGhosts(D, _ => 0f, (x, y) => x >= -40f && x <= 28f && y >= -58f && y <= 9f, _C);
            foreach (var ykv in _rows)
            {
                int y = ykv.Key;
                var r = ykv.Value;
                foreach (var (x, s) in new[] { (r[0] - 1f, -1f), (r[1] + 1f, 1f) })
                {
                    if (PxMath.Rand(_seed, y, (int)s) >= 0.6f) continue;
                    g.Add(ScanT(y), PxKind.Mote, x, y,
                        s * (30f + 50f * PxMath.Rand(y, (int)s, 3)), -10f + 20f * PxMath.Rand(y, (int)s, 4),
                        0.2f + 0.15f * PxMath.Rand(y, (int)s, 5),
                        PxMath.Rand(y, (int)s, 6) < 0.4f ? PxColor.White : _C[5], 0.6f);
                }
            }
            return g;
        }

        private void Bracket(PxPainter p, float x, float y, float sx, float sy, float L, uint c, uint hot, float a)
        {
            p.Line(x, y, x + sx * L, y, c, a);
            p.Line(x, y, x, y + sy * L, c, a);
            p.Line(x + sx, y + sy, x + sx * 3f, y + sy, c, a * 0.6f);
            p.Dot(x, y, hot, a);
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            _ghosts.At(_t).Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            uint[] C = _C;
            float t = _t;

            float bx0 = _Ax - 4f, bx1 = _Ax + _W + 3f, by0 = _Ay - 4f, by1 = 3f;
            float lockK = PxMath.OutBack(PxMath.Clamp(t / LOCK), 2.2f);
            float outv = PxMath.InCubic(PxMath.Clamp((t - LET) / 0.45f));
            float spread = (1f - lockK) * 14f + outv * 12f;
            bool gone = t > LET + 0.45f || (t > LET + 0.25f && ((int)Math.Floor((t - LET) * 20f) & 1) != 0);
            float vis = gone ? 0f : 1f;
            bool flash = (t > LOCK && t < LOCK + 0.07f) || (t > DONE && t < DONE + 0.05f)
                || (t > DONE + 0.12f && t < DONE + 0.17f);
            uint bc = flash ? PxColor.White : C[5];
            const float L = 7f;

            if (vis > 0f)
            {
                float[,] corners =
                {
                    { bx0 - spread, by0 - spread, 1f, 1f }, { bx1 + spread, by0 - spread, -1f, 1f },
                    { bx0 - spread, by1 + spread, 1f, -1f }, { bx1 + spread, by1 + spread, -1f, -1f }
                };
                for (int i = 0; i < 4; i++)
                {
                    Bracket(p, corners[i, 0], corners[i, 1], corners[i, 2], corners[i, 3], L, bc, PxColor.White, vis);
                    p.Glow(corners[i, 0], corners[i, 1], 6f, C[4], 0.35f * vis);
                }
            }

            // 扣住时从夹角闪出一道框
            float lk = (t - LOCK) / 0.3f;
            if (lk >= 0f && lk < 1f)
            {
                float e = 3f + 10f * PxMath.OutCubic(lk);
                uint c = lk < 0.25f ? PxColor.White : lk < 0.5f ? C[6] : lk < 0.75f ? C[5] : C[3];
                p.Line(bx0 - e, by0 - e, bx1 + e, by0 - e, c);
                p.Line(bx0 - e, by1 + e, bx1 + e, by1 + e, c);
                p.Line(bx0 - e, by0 - e, bx0 - e, by1 + e, c);
                p.Line(bx1 + e, by0 - e, bx1 + e, by1 + e, c);
            }

            // 轮廓：线扫到逐行点亮，身后冷却
            float pulse = PxScifiLib.Since(t, DONE, D) < 0.3f ? 1f - PxScifiLib.Since(t, DONE, D) / 0.3f : 0f;
            float offY = PxMath.Lerp(_Ay - 2f, 2f, PxMath.Clamp((t - LET) / 0.4f));
            if (t > SCAN0)
                foreach (var (x, y) in _edge)
                {
                    float a = t - ScanT(y);
                    if (a < 0f || (t > LET && y < offY)) continue;
                    uint c = pulse > 0.4f ? PxColor.White : a < 0.07f ? PxColor.White : a < 0.25f ? C[6]
                        : a < 0.6f ? C[5] : t > LET - 0.3f ? C[3] : C[4];
                    p.Px(x, y, c);
                }

            // 扫描线与其上方一道光
            if (t > SCAN0 && t < SCAN1)
            {
                int y = (int)Math.Floor(ScanY(t));
                for (int k = 1; k <= 5; k++)
                {
                    int my = (y - k) - _Ay;
                    if (my < 0 || my >= _H) continue;
                    if (_rows.TryGetValue(y - k, out var r))
                        for (int x = (int)r[0]; x <= r[1]; x++)
                        {
                            int mx = x - _Ax;
                            if (mx < 0 || mx >= _W) continue;
                            if (_mask[my, mx])
                                p.Blend(x + 0.5f, y - k + 0.5f, k < 2 ? C[6] : C[5], 0.55f - k * 0.09f);
                        }
                }
                for (int x = (int)bx0 - 2; x <= (int)bx1 + 2; x++)
                {
                    bool inside = _rows.TryGetValue(y, out var r) && x >= r[0] && x <= r[1];
                    p.Px(x, y, inside ? PxColor.White : C[6]);
                    p.Blend(x + 0.5f, y - 0.5f, C[5], 0.35f);
                }
                p.GlowLine(bx0, y, bx1, y, 6f, C[5], 0.45f);
                if (_rows.TryGetValue(y, out var r2))
                    foreach (var x in new[] { r2[0] - 0.5f, r2[1] + 1.5f })
                        PxSim.Sparkle(p, x, y + 0.5f, 2f, C[6], C[5], 0.3f);
            }

            // 读数：引线到面板、计数、进度条、OK
            float lead = PxMath.Clamp((t - LOCK) / 0.1f);
            if (vis > 0f && lead > 0f)
            {
                float px = bx1 + spread + 6f, py = by0 - spread + 2f;
                float k = PxMath.Clamp((t - SCAN0) / (SCAN1 - SCAN0));
                bool ok = t > DONE;
                p.Line(bx1 + spread, by0 - spread, PxMath.Lerp(bx1 + spread, px - 1f, lead),
                    PxMath.Lerp(by0 - spread, py + 4f, lead), C[3]);
                if (lead < 1f)
                {
                    _ghosts.At(t).Draw(p, "front");
                    return;
                }
                p.Line(px - 1f, py + 4f, px + 1f, py + 4f, C[3]);
                float del = PxMath.Clamp((t - LET) / 0.25f);
                string full = ok ? "OK" : $"{(int)Math.Floor(k * 100)}%";
                string label = full.Substring(0, (int)Math.Ceiling(full.Length * (1f - del)));
                bool blinkOk = ok && ((int)Math.Floor((t - DONE) * 8f) & 1) == 0 && t < DONE + 0.5f;
                if (label.Length > 0)
                    PxFont.DrawText(p, label, px + 2f, py, blinkOk ? PxColor.White : C[6], 2);
                for (int i = 0; i < 10; i++)
                {
                    if (i >= 10 * (1f - del)) break;
                    bool on = (i + 1) / 10f <= k + 1e-6f || ok;
                    p.Rect(px + 2f + i * 3f, py + 13f, 2f, 3f, on ? (ok ? C[6] : C[5]) : C[2]);
                }
                p.Glow(px + 16f, py + 6f, 18f, C[4], 0.2f * vis);
            }
            _ghosts.At(t).Draw(p, "front");
        }
    }
}
