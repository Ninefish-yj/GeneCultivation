using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 眩晕（上游 status/stunned）：三枚旋转星星与两只小鸟沿倾斜的椭圆环绕头飞行，
    /// 时而绕到脑后、时而扫到眼前，身后拖一串碎光，环周还不时跳出小闪光。60×64、原点 (30,56)、
    /// 时长 2.0s 循环、地面背景。
    /// 注：上游 actor=2，环心/环半径按角色头部轮廓推算；本工程无 actor 剪影，本移植按头部固定位置布环，
    /// 身体姿态摇摆层省略，此为已知差异。
    /// 描边图标与星光改编自 Sprite Fusion 的开源治愈（https://www.spritefusion.com/pixel-art-vfx/heal），
    /// MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxStunned : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("stunned", "眩晕", 60, 64, 30, 56, 2.0f, 30, "ground");

        private const float D = 2.0f;
        private const int TURNS = 2;
        private const int N = 5;
        // 无 actor 固定锚点：环心 (0,-30)，rx≈15、ry=4.5（对应上游 a.w*0.62 / 4.5）
        private const float CY = -30f;
        private const float RX = 15f;
        private const float RY = 4.5f;

        private readonly uint[] _c;
        private readonly uint[] _bd;
        private readonly uint _beak;
        private readonly int _seed;
        private readonly Func<float, float, string> _star7;
        private readonly Func<float, float, string>[] _bird;

        private float _t;

        public PxStunned(uint[] palette = null, uint[] birds = null, string beak = "#ffae35", int seed = 2)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#3a1e0c"), PxColor.Hex("#8a4a12"), PxColor.Hex("#d88a1c"), PxColor.Hex("#f5c030"),
                PxColor.Hex("#ffe36e"), PxColor.Hex("#fff6c8"), PxColor.Hex("#ffffff")
            }, 7);
            _bd = PxColor.Fit(birds ?? new[]
            {
                PxColor.Hex("#1a1422"), PxColor.Hex("#6a7fae"), PxColor.Hex("#b8c8e8"), PxColor.Hex("#f4f8ff")
            }, 4);
            _beak = PxColor.Hex(beak);
            _seed = seed;
            _star7 = PxStatusLib.Bitmap(new[] { "...#...", "..###..", "#######", ".#####.", "..###..", ".##.##.", ".#...#." });
            _bird = new[] { Bird(true), Bird(false) };
        }

        public void Update(float dt) { _t += dt; }

        // 一只朝右的小鸟：身体、头、眼、喙、尾，翅膀按 up 上下拍动
        private static Func<float, float, string> Bird(bool up)
        {
            return (dx, dy) =>
            {
                float x = dx + 0.5f, y = dy + 0.5f;
                if (dx == 3 && dy == -2) return "e";
                if (dx == 5 && dy == -1) return "b";
                if (dx == 4 && dy == -1) return "#";
                int[,] wing = up
                    ? new[,] { { -1, -1 }, { -1, -2 }, { -2, -2 }, { -2, -3 }, { -3, -3 }, { -3, -4 } }
                    : new[,] { { -1, 1 }, { -1, 2 }, { -2, 2 }, { -2, 3 }, { 0, 1 } };
                for (int i = 0; i < wing.GetLength(0); i++)
                    if (wing[i, 0] == dx && wing[i, 1] == dy) return "w";
                if ((x / 3.3f) * (x / 3.3f) + ((y - 0.6f) / 1.9f) * ((y - 0.6f) / 1.9f) <= 1f
                    || (x - 2.8f) * (x - 2.8f) + (y + 1.2f) * (y + 1.2f) <= 1.7f * 1.7f) return "#";
                if ((dx == -4 && (dy == -1 || dy == 0)) || (dx == -5 && dy == -1)) return "#";
                return "";
            };
        }

        private struct Item { public int I; public float Th, X, Y, Depth; public bool Near, Bird; }

        private List<Item> Ring()
        {
            var list = new List<Item>(N);
            for (int i = 0; i < N; i++)
            {
                float th = PxMath.TAU * ((TURNS * _t) / D + i / (float)N);
                float s = (float)Math.Sin(th);
                list.Add(new Item
                {
                    I = i, Th = th, X = (float)Math.Cos(th) * RX, Y = CY + s * RY,
                    Near = s >= 0f, Depth = 0.5f + 0.5f * s, Bird = i % 2 == 1
                });
            }
            return list;
        }

        private void Draw1(PxPainter p, bool far)
        {
            var C = _c;
            var Bd = _bd;
            uint dim(uint c) => far ? PxColor.Mix(c, Bd[0], 0.3f) : c;

            foreach (var it in Ring())
            {
                if (it.Near == far) continue;

                // 星星身后拖的碎光
                if (!it.Bird)
                {
                    for (int k = 1; k <= 12; k++)
                    {
                        float th = it.Th - k * 0.085f;
                        float x = (float)Math.Cos(th) * RX;
                        float y = CY - 1f + (float)Math.Sin(th) * RY;
                        if (Math.Sin(th) >= 0 == far
                            || PxMath.Rand(it.I, k, (int)Math.Floor(((TURNS * _t) / D + k * 0.37f) * 9f)) < 0.25f) continue;
                        p.Dot(x, y, dim(k < 4 ? C[6] : k < 8 ? C[5] : C[4]), 1.1f - k / 13f);
                        if (k < 6) p.Light(x, y, C[4], 0.3f * (1f - k / 6f));
                    }
                }

                if (it.Bird)
                {
                    bool up = Math.Floor(_t * 8f + it.I * 0.5f) % 2 == 0;
                    float bob = (float)Math.Sin((_t / D) * PxMath.TAU * 4f + it.I) * 0.7f;
                    bool flip = it.Near;
                    var f = _bird[up ? 0 : 1];
                    Func<float, float, string> ins = flip ? (dx, dy) => f(-dx, dy) : f;
                    var paint = new Dictionary<string, uint>
                    {
                        ["e"] = Bd[0], ["b"] = dim(_beak), ["w"] = dim(Bd[1])
                    };
                    PxStatusLib.Icon(p, it.X, it.Y - 3f + bob, 7, ins,
                        new[] { Bd[0], dim(Bd[1]), dim(Bd[2]), dim(Bd[3]) }, 1f, paint);
                }
                else
                {
                    float spin = (_t / D) * PxMath.TAU * 3f + it.I;
                    var R = new[] { C[0], dim(C[3]), dim(C[4]), dim(C[5]) };
                    if (it.Depth > 0.55f)
                    {
                        var star = PxStatusLib.Shaped((u, v) => PxStatusLib.StarShape(0.44f, u, v), 4f + 0.8f * it.Depth, spin);
                        PxStatusLib.Icon(p, it.X, it.Y - 1f, 7, star, R);
                    }
                    else
                    {
                        PxStatusLib.Icon(p, it.X, it.Y - 1f, 5, _star7, R);
                    }
                    p.Px(it.X, it.Y - 1f, far ? C[5] : C[6]);
                    p.Glow(it.X, it.Y - 1f, 11f, C[4], 0.24f + 0.3f * it.Depth);
                    p.Glow(it.X, it.Y - 1f, 4f, C[6], 0.3f * it.Depth);
                    // 扫到眼前最近处闪一记星光
                    float da = (float)Math.Atan2(Math.Sin(it.Th - Math.PI / 2), Math.Cos(it.Th - Math.PI / 2));
                    float fr = (float)Math.Exp(-(float)Math.Pow(da / 0.32, 2));
                    if (!far && fr > 0.08f)
                        PxSim.Flare(p, it.X, it.Y - 1f, 9f * fr, fr, new[] { C[3], C[4], C[5], C[6] });
                }
            }
        }

        public void DrawBack(PxPainter p) { Draw1(p, true); }

        public void Draw(PxPainter p)
        {
            var C = _c;
            Draw1(p, false);

            // 环周跳出的小闪光
            PxStatusLib.Cycle(_t, D, 14, _seed + 3, 0.25f, 0.5f, (age, life, r, i) =>
            {
                float th = r.Range(0f, PxMath.TAU);
                float u = age / life;
                float x = (float)Math.Cos(th) * r.Range(-12f, 12f);
                float y = CY + 1f + (float)Math.Sin(th) * 7f - r.Range(0f, 9f);
                float arm = (float)Math.Round(r.Range(1f, 2.6f) * (float)Math.Sin(Math.PI * u));
                if (arm < 1f) p.Dot(x, y, C[6], (float)Math.Sin(Math.PI * u) * 1.4f);
                PxSim.Sparkle(p, x, y, arm, C[5], C[4], 0.35f * (float)Math.Sin(Math.PI * u));
            });
            p.Glow(0f, CY + 1f, 26f, C[4], 0.13f);
        }
    }
}
