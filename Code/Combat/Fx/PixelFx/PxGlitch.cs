using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 信号撕裂（上游 src/fx/scifi/glitch.js 的移植）：角色信号在突发中解体——RGB 分离、横切撕裂、
    /// 隔行抽掉、行搓边、色阶化、滚动条、杂块与死像素，随后回清。88×64、原点 (44,54)、时长 2.4s 循环、30fps、地面底。
    /// 角色掩膜按前序（PxFreeze）内联近似：沿用 stockActor(2) 的 HERO2 24×38 ASCII 位图与 DUMMY_PAL，
    /// 裸帧比对口径与无 actor 渲染一致。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxGlitch : IPxEffect
    {
        public const int FrameW = 88;
        public const int FrameH = 64;
        public const int FrameOx = 44;
        public const int FrameOy = 54;
        public const float Duration = 2.4f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("glitch", "信号撕裂",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const int NF = 72;

        // ---- stockActor(2) 掩膜：HERO2 24×38（脚在 0,0，左上角 x=-12,y=-38）----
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
        private readonly uint[] _px;
        private readonly int _seed;
        private float _t;

        public PxGlitch() : this(null, 7) { }

        public PxGlitch(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#14101f"), PxColor.Hex("#3b1f5c"), PxColor.Hex("#ff2e63"), PxColor.Hex("#ff7aa8"),
                PxColor.Hex("#2ef2ff"), PxColor.Hex("#b4fbff"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 7);
            _seed = seed;

            _H = Hero2.Length;
            _W = Hero2[0].Length;
            _Ax = -_W / 2;
            _Ay = -_H;
            _mask = new bool[_H, _W];
            _px = new uint[_W * _H];
            for (int y = 0; y < _H; y++)
                for (int x = 0; x < _W; x++)
                {
                    char ch = x < Hero2[y].Length ? Hero2[y][x] : '.';
                    _mask[y, x] = ch != '.';
                    _px[y * _W + x] = Pal(ch);
                }
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            uint[] C = _C;
            int S = _seed;
            int f = (int)Math.Floor(_t * Fps + 1e-6f) % NF;

            // 突发段：[首帧, 末帧, 强度]
            float[][] bursts =
            {
                new[] { 9f, 16f, 0.8f }, new[] { 33f, 37f, 0.5f }, new[] { 51f, 62f, 1f }
            };
            float[] burst = null;
            foreach (var b in bursts) if (f >= b[0] && f <= b[1]) { burst = b; break; }
            float k = burst != null ? burst[2] : 0f;

            float Rr(params int[] n)
            {
                var arr = new int[n.Length + 2];
                arr[0] = S; arr[1] = f;
                Array.Copy(n, 0, arr, 2, n.Length);
                return PxMath.Rand(arr);
            }

            // 红绿分离偏移
            float split = 0f;
            if (burst != null)
                split = (float)Math.Round(1f + Rr(1) * 3f * k) * (Rr(2) < 0.5f ? -1f : 1f);

            var tears = new System.Collections.Generic.List<float[]>();
            if (burst != null)
            {
                int n = 1 + (int)Math.Floor(Rr(3) * 4f * k);
                for (int i = 0; i < n; i++)
                    tears.Add(new[] { _Ay + (float)Math.Floor(Rr(4, i) * _H), 1f + (float)Math.Floor(Rr(5, i) * 5f),
                        (float)Math.Round((Rr(6, i) - 0.5f) * 16f * k), Rr(7, i) });
            }
            if (burst == null && Rr(8) < 0.07f)
                tears.Add(new[] { _Ay + (float)Math.Floor(Rr(9) * _H), 1f, Rr(10) < 0.5f ? -2f : 2f, 1f });

            bool interlace = burst != null && Rr(11) < 0.3f;
            float roll = burst != null && Rr(12) < 0.15f ? -2f - (float)Math.Floor(Rr(13) * 2f) : 0f;
            bool poster = burst != null && Rr(14) < 0.15f * k;

            float[] TearAt(float y)
            {
                foreach (var tr in tears) if (y >= tr[0] && y < tr[0] + tr[1]) return tr;
                return null;
            }

            // 平静时一道沿身体下滚的弱光条
            float bar = _Ay + ((_t / D) * 2f * (_H + 12f)) % (_H + 12f) - 6f;

            uint RED = C[2], CYAN = C[4];

            // 分离：先左右各投一道红/青残影
            if (split != 0f)
                for (int my = 0; my < _H; my++)
                    for (int mx = 0; mx < _W; mx++)
                    {
                        if (!_mask[my, mx]) continue;
                        float y = _Ay + my + roll;
                        var tr = TearAt(_Ay + my);
                        float dx = tr != null ? tr[0] : 0f;
                        p.Px(_Ax + mx + dx - split, y, RED);
                        p.Px(_Ax + mx + dx + split, y, CYAN);
                    }

            // 本体：逐行撕裂、隔行、滚动、色阶化、光条染色
            for (int my = 0; my < _H; my++)
            {
                float ry = _Ay + my, y = ry + roll;
                if (interlace && (my & 1) != 0) continue;
                var tr = TearAt(ry);
                float dx = tr != null ? tr[0] : 0f;
                uint tint = tr != null && tr[1] < 0.35f ? (tr[1] < 0.18f ? RED : CYAN) : 0u;
                float near = Math.Abs(ry - bar);
                for (int mx = 0; mx < _W; mx++)
                {
                    uint c = _px[my * _W + mx];
                    if (c == 0u) continue;
                    uint col = c;
                    if (poster) col = PxColor.Luma(c) > 0.32f ? C[5] : C[1];
                    else if (tint != 0u) col = PxColor.Mix(c, tint, 0.6f);
                    else if (near < 1f) col = PxColor.Mix(c, C[5], 0.35f);
                    p.Px(_Ax + mx + dx, y, col);
                }
                // 撕裂行把边缘像素向侧面搓出，渐隐
                if (tr != null && Math.Abs(dx) > 2f && PxMath.Rand(S, f, (int)ry) < 0.6f)
                {
                    bool right = dx > 0f;
                    int mx = -1;
                    if (right)
                    {
                        for (int x = _W - 1; x >= 0; x--) if (_mask[my, x]) { mx = x; break; }
                    }
                    else
                    {
                        for (int x = 0; x < _W; x++) if (_mask[my, x]) { mx = x; break; }
                    }
                    if (mx >= 0 && mx < _W)
                    {
                        uint c = _px[my * _W + mx];
                        int L = 4 + (int)Math.Floor(PxMath.Rand(S, f, (int)ry, 1) * 10f);
                        for (int i = 1; i <= L; i++)
                            p.Dot(_Ax + mx + dx + (right ? i : -i), y, c, 1f - i / (L + 1f));
                    }
                }
            }

            // 滚动：顶部一片重复到底部
            if (roll != 0f)
                for (int my = 0; my < -roll; my++)
                    for (int mx = 0; mx < _W; mx++)
                    {
                        uint c = _px[my * _W + mx];
                        if (c != 0u && ((mx + my) & 1) != 0)
                            p.Px(_Ax + mx, _Ay + _H + roll + my, PxColor.Mix(c, C[1], 0.5f));
                    }

            // 身体周围的杂块
            if (burst != null)
            {
                int n = 2 + (int)Math.Floor(Rr(20) * 5f * k);
                for (int i = 0; i < n; i++)
                {
                    int w = 2 + (int)Math.Floor(Rr(21, i) * 9f), h = 1 + (int)Math.Floor(Rr(22, i) * 3f);
                    float x = _Ax - 6f + (float)Math.Floor(Rr(23, i) * (_W + 12f));
                    float y = _Ay + (float)Math.Floor(Rr(24, i) * _H);
                    uint c = new[] { PxColor.White, RED, CYAN, C[5], C[3] }[(int)Math.Floor(Rr(25, i) * 5f)];
                    if (Rr(26, i) < 0.4f)
                        for (int yy = 0; yy < h; yy++)
                            for (int xx = 0; xx < w; xx++)
                                p.Px(x + xx, y + yy, ((xx + yy) & 1) != 0 ? c : C[0]);
                    else p.Rect(x, y, w, h, c);
                }
            }

            // 突发甩出的死像素，漂移闪烁后熄掉
            foreach (var b in bursts)
            {
                float age = (f - b[0] + NF) % NF;
                if (age > b[1] - b[0] + 8f) continue;
                for (int i = 0; i < 10 * b[2]; i++)
                {
                    float life = 4f + (float)Math.Floor(PxMath.Rand(S, (int)b[0], i) * 6f);
                    float at = (float)Math.Floor(PxMath.Rand(S, (int)b[0], i, 1) * (b[1] - b[0] + 1f));
                    float q = age - at;
                    if (q < 0f || q > life || (q > life / 2f && ((int)q & 1) != 0)) continue;
                    float x0 = _Ax + PxMath.Rand(S, (int)b[0], i, 2) * _W;
                    float y0 = _Ay + PxMath.Rand(S, (int)b[0], i, 3) * _H;
                    float side = PxMath.Rand(S, (int)b[0], i, 4) < 0.5f ? -1f : 1f;
                    p.Px(x0 + side * q * (1f + PxMath.Rand(S, (int)b[0], i, 5) * 2f), y0 - q * 0.5f,
                        new[] { PxColor.White, RED, CYAN }[i % 3]);
                }
            }

            // 冷光闪烁：分离色在边缘辉光
            if (burst != null)
            {
                if (f == (int)burst[0]) p.Glow(_Ax + _W / 2f, _Ay + _H / 2f, 26f, C[5], 0.4f);
                p.Glow(_Ax + _W / 2f - split * 4f, _Ay + _H / 2f, 18f, RED, 0.18f * k);
                p.Glow(_Ax + _W / 2f + split * 4f, _Ay + _H / 2f, 18f, CYAN, 0.18f * k);
            }
            if (Math.Abs(bar - (_Ay + _H / 2f)) < _H / 2f + 3f)
                p.GlowLine(_Ax - 2f, bar, _Ax + _W + 2f, bar, 4f, C[4], 0.12f);
        }
    }
}
