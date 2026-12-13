using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 宝箱开启（上游 pickups/chest-open）：木箱随金光从缝里漏出而抖动，箱盖踹开、光柱扇出，
    /// 金币宝石抛弧、弹跳、高光闪烁并被收走；最后空箱散成上升金尘。176×112、原点 (88,96)、
    /// 时长 4.6s 一次性、地面背景。
    /// 收集爆开（白压、弹环、星芒）与高光改编自 Sprite Fusion 的开源拾取物
    /// （https://www.spritefusion.com/pixel-art-vfx/pickup），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxChestOpen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("chest-open", "宝箱开启", 176, 112, 88, 96, 4.6f, 30, "ground");

        // 随金带出的宝石：红、绿、蓝、紫（暗→亮）
        private static readonly uint[][] Gems =
        {
            new[] { PxColor.Hex("#2a0612"), PxColor.Hex("#6e0f2a"), PxColor.Hex("#b81c3c"), PxColor.Hex("#f0405a"), PxColor.Hex("#ff8a96"), PxColor.Hex("#ffd2d6") },
            new[] { PxColor.Hex("#06200f"), PxColor.Hex("#0f4a26"), PxColor.Hex("#1a8040"), PxColor.Hex("#34c060"), PxColor.Hex("#8af0a0"), PxColor.Hex("#d8ffe0") },
            new[] { PxColor.Hex("#0a1030"), PxColor.Hex("#142a70"), PxColor.Hex("#2050c0"), PxColor.Hex("#3a8cf0"), PxColor.Hex("#8ccaff"), PxColor.Hex("#dcf0ff") },
            new[] { PxColor.Hex("#1a0a2a"), PxColor.Hex("#3e1466"), PxColor.Hex("#6a28a8"), PxColor.Hex("#a050e0"), PxColor.Hex("#d09cff"), PxColor.Hex("#f0e0ff") }
        };

        private static readonly float[][] Rattles =
        {
            new[] { 0.1f, 0.4f }, new[] { 0.32f, 0.62f }, new[] { 0.5f, 0.8f }, new[] { 0.64f, 1f }
        };

        private const float TOpen = 0.8f, TCollect = 2.55f, TPoof = 3.3f;
        // 木箱：24px 宽、9px 正面，略俯视（tilt sin 0.34）露出开盖的顶
        private const int HW = 12, FH = 9;
        private const float CS = 0.94f, SN = 0.34f, LA = 6f, LB = 5.5f;
        private static readonly float HB = FH / CS;
        private static readonly float[] Straps = { -9f, 7f };

        private readonly uint[] _c;
        private readonly uint[] _w;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxParticles _dust;
        private readonly PxLights _lights = new PxLights();
        private readonly List<LootQ> _loot = new List<LootQ>();
        private readonly List<RingQ> _rings = new List<RingQ>();
        private readonly List<BitQ> _bits = new List<BitQ>();
        private readonly List<RayQ> _rays = new List<RayQ>();
        private readonly PxPickupLib.PxPickupLayer _layer = new PxPickupLib.PxPickupLayer(40, 44);
        private readonly PxPickupLib.PxPickupLayer _il = new PxPickupLib.PxPickupLayer(16, 16);
        private static readonly uint DustCol = PxColor.Hex("#5e5068");

        private float _t;
        private bool _opened, _poofed;

        private sealed class LootQ
        {
            public bool Gem;
            public uint[] G;
            public float X, Y, Vx, Vy, T0, Ax, Spin, Vs, R, Settle, Ph, Pop;
            public bool Up, Rest, Gone;
        }

        private sealed class RingQ { public float X, Y, T0; }
        private sealed class BitQ { public float X, Y, Td; public uint C; public bool Mote, Done; }
        private sealed class RayQ { public float A, Len, W, D, F, Ph; }

        private sealed class RowQ
        {
            public int Row;
            public float Al, Dep, Lit;
            public bool Out, Crest, Seam;
        }

        public PxChestOpen(uint[] palette = null, uint[] wood = null, int coins = 12, int seed = 3)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#1e1206"), PxColor.Hex("#4a2c08"), PxColor.Hex("#86520c"), PxColor.Hex("#c48412"),
                PxColor.Hex("#f0b424"), PxColor.Hex("#ffe066"), PxColor.Hex("#fff6c4"), PxColor.Hex("#ffffff")
            }, 8);
            _w = PxColor.Fit(wood ?? new[]
            {
                PxColor.Hex("#110a10"), PxColor.Hex("#24131a"), PxColor.Hex("#3a1f1f"), PxColor.Hex("#552d24"),
                PxColor.Hex("#73402c"), PxColor.Hex("#925737"), PxColor.Hex("#b07246")
            }, 7);
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { _c[7], _c[6], _c[5], _c[4] }, _c[4]);
            _dust = new PxParticles(seed, x => 0f, new[] { _c[5], _c[5], _c[4], _c[3] });
            // 从开盖扇出的光柱
            for (int i = 0; i < 9; i++)
            {
                float u = (i / 8f) * 2f - 1f;
                _rays.Add(new RayQ
                {
                    A = u * 1.05f + _r.Range(-0.06f, 0.06f),
                    Len = _r.Range(46f, 64f) * (1.2f - 0.4f * Math.Abs(u)),
                    W = _r.Range(0.035f, 0.08f),
                    D = _r.Range(0f, 0.06f),
                    F = _r.Range(5f, 10f),
                    Ph = _r.Range(0f, PxMath.TAU)
                });
            }
            // 战利品：金币与宝石从口内成扇抛出
            int n = coins;
            for (int i = 0; i < n + 4; i++)
            {
                bool gem = i >= n;
                float s = i % 2 != 0 ? 1f : -1f;
                float a = s * _r.Range(0.1f, 0.5f);
                float sp = _r.Range(190f, 270f);
                _loot.Add(new LootQ
                {
                    Gem = gem,
                    G = gem ? Gems[(i - n) % Gems.Length] : null,
                    X = _r.Range(-7f, 7f), Y = -12f,
                    Vx = (float)Math.Sin(a) * sp, Vy = -(float)Math.Cos(a) * sp,
                    T0 = TOpen + 0.03f + _r.Range(0f, 0.2f),
                    Ax = _r.Range(-0.6f, 0.6f), Spin = _r.Range(0f, PxMath.TAU),
                    Vs = _r.Sign() * _r.Range(14f, 24f),
                    R = gem ? 2.6f : 3f, Ph = _r.Next()
                });
            }
            // 从外往里依次被收走
            _loot.Sort((a, b) => Math.Abs(b.Vx).CompareTo(Math.Abs(a.Vx)));
            for (int k = 0; k < _loot.Count; k++)
                _loot[k].Pop = TCollect + k * 0.04f + _r.Range(0f, 0.02f);
        }

        // 箱盖各行：曲面轮廓取哪个点、哪一侧、受光多少；摆到箱沿以下（后墙后）的点隐藏
        private List<RowQ> LidRows(float th)
        {
            var best = new Dictionary<int, RowQ>();
            float ct = (float)Math.Cos(th), st = (float)Math.Sin(th);
            for (int i = 0; i <= 260; i++)
            {
                float al = (i / 260f) * (float)Math.PI;
                float dz = LA + LA * (float)Math.Cos(al), dy = LB * (float)Math.Sin(al);
                float z = -LA + dz * ct - dy * st, y = HB + dz * st + dy * ct;
                if (y < HB - 0.05f) continue;
                float nz = (float)Math.Cos(al) / LA, ny = (float)Math.Sin(al) / LB;
                float nl = (float)Math.Sqrt(nz * nz + ny * ny);
                nz /= nl; ny /= nl;
                float Nz = nz * ct - ny * st, Ny = nz * st + ny * ct;
                float v = y * CS + (LA - z) * SN, dep = z * CS + y * SN;
                int row = (int)Math.Floor(-v);
                RowQ cur;
                if (!best.TryGetValue(row, out cur) || dep > cur.Dep)
                    best[row] = new RowQ { Row = row, Al = al, Dep = dep, Out = Nz * CS + Ny * SN > 0, Lit = Ny * 0.95f + Nz * 0.3f - 0.2f };
            }
            var rows = new List<RowQ>(best.Values);
            rows.Sort((a, b) => a.Row.CompareTo(b.Row));
            RowQ hi = null;
            foreach (var r in rows) if (r.Out && (hi == null || r.Lit > hi.Lit)) hi = r;
            if (hi != null && hi.Lit > 0.5f) hi.Crest = true;
            foreach (var s in new[] { (float)Math.PI / 3f, (2f * (float)Math.PI) / 3f })
            {
                RowQ k = null;
                foreach (var r in rows) if (k == null || Math.Abs(r.Al - s) < Math.Abs(k.Al - s)) k = r;
                if (k != null && Math.Abs(k.Al - s) < 0.4f) k.Seam = true;
            }
            return rows;
        }

        private static uint Tone(uint[] R, float l, int[] steps)
        {
            return R[steps[l > 0.6f ? 0 : l > 0.25f ? 1 : l > -0.1f ? 2 : l > -0.45f ? 3 : 4]];
        }

        private static readonly uint[] Iron =
        {
            PxColor.Hex("#0e0d16"), PxColor.Hex("#1d1c28"), PxColor.Hex("#2f2e3e"), PxColor.Hex("#474658"),
            PxColor.Hex("#6a6a7e"), PxColor.Hex("#9898ac")
        };

        // 开盖后箱内的金堆：自内发光
        private void PaintHoard(uint[] C, uint[] W, float g)
        {
            Func<float, uint> heat = k => C[PxMath.ClampInt((int)Math.Round(k + g * 2.2f), 0, 7)];
            for (int y = -13; y <= -10; y++)
                for (int x = -HW; x < HW; x++)
                {
                    float h = PxMath.Rand(x, y, 7);
                    int k = h < 0.18f ? 5 : h < 0.55f ? 4 : 3;
                    _layer.Set(x, y, y == -13 && Math.Abs(x + 0.5f) > 9f ? W[2] : heat(k - (y == -13 ? 1 : 0)));
                }
            for (int x = -9; x < 9; x++)
            {
                int top = -13 - (int)Math.Round(2.2f * (float)Math.Pow((float)Math.Cos(((x + 0.5f) / 10f) * ((float)Math.PI / 2f)), 1.4f));
                for (int y = top; y < -13; y++)
                    _layer.Set(x, y, heat(y == top ? 5 : 4 + (PxMath.Rand(x, y, 3) < 0.3f ? 1 : 0)));
            }
        }

        // 盖在 th 角：木板条、铁箍、外侧金边与锁扣；内侧被下方金堆照亮
        private void PaintLid(uint[] C, uint[] W, float th, float g)
        {
            var rows = LidRows(th);
            Func<float, uint> heat = k => C[PxMath.ClampInt((int)Math.Round(k + g * 2.2f), 0, 7)];
            int top = rows.Count > 0 ? rows[0].Row : 0;
            foreach (var r in rows)
            {
                float u = r.Al;
                for (int x = -HW; x < HW; x++)
                {
                    bool strap = Array.Exists(Straps, s => x == s || x == s + 1);
                    bool left = Array.Exists(Straps, s => x == s);
                    float side = (x + HW + 0.5f) / (2 * HW);
                    bool corner = x == -HW || x == HW - 1;
                    uint c;
                    if (r.Out)
                    {
                        if (r.Row == top && corner && th < 0.6f) continue;
                        float l = r.Lit + 0.2f - side * 0.35f - (r.Row == top ? 0.45f : 0f);
                        if (u < 0.3f || (u < 0.55f && x >= -2 && x <= 1))
                            c = Tone(C, l + (x >= -2 && x <= 1 ? 0.15f : 0.1f), new[] { 6, 5, 5, 4, 3 });
                        else if (corner) c = x < 0 ? Iron[4] : Iron[2];
                        else if (strap) c = Tone(Iron, l + (left ? 0.3f : -0.3f), new[] { 5, 4, 3, 2, 1 });
                        else if (r.Seam) c = W[0];
                        else
                        {
                            c = r.Crest && side < 0.62f ? W[6] : Tone(W, l, new[] { 5, 4, 3, 2, 1 });
                            if (PxMath.Rand(x >> 1, (int)Math.Round(u * 6), 11) < 0.2f)
                                c = W[Math.Max(0, Array.IndexOf(W, c) - 1)];
                        }
                    }
                    else
                    {
                        float k = g * (float)Math.Pow(u / (float)Math.PI, 1.3f);
                        if (u < 0.3f) c = heat(1);
                        else if (r.Seam) c = W[0];
                        else c = k > 0.6f ? PxColor.Mix(W[4], C[5], 0.3f) : k > 0.35f ? W[3] : k > 0.15f ? W[2] : W[1];
                        if (corner) c = W[0];
                    }
                    _layer.Set(x, r.Row, c);
                }
            }
        }

        // 正面：金边、两块板、铁箍与铆钉、金锁板与钥匙孔
        private void PaintFront(uint[] C, uint[] W, float g)
        {
            for (int y = -FH; y <= -1; y++)
                for (int x = -HW; x < HW; x++)
                {
                    float side = (x + HW + 0.5f) / (2 * HW);
                    uint c;
                    if (y == -FH) c = side < 0.3f ? C[6] : side < 0.7f ? C[5] : C[4];
                    else if (y == -1) c = W[1];
                    else if (y == -5) c = W[0];
                    else
                    {
                        bool top = y == -8 || y == -4, bot = y == -6 || y == -2;
                        c = W[top ? (side < 0.45f ? 4 : 3) : bot ? 2 : 3];
                        if (!top && PxMath.Rand(x >> 1, y, 5) < 0.2f) c = W[bot ? 1 : 2];
                    }
                    if (x == -HW) c = y == -FH ? C[5] : Iron[4];
                    if (x == HW - 1) c = y == -FH ? C[3] : Iron[2];
                    foreach (float s in Straps)
                    {
                        if (x == s && y > -FH) c = y == -7 || y == -3 ? Iron[5] : Iron[4];
                        if (x == s + 1 && y > -FH) c = Iron[2];
                    }
                    _layer.Set(x, y, c);
                }
            for (int y = -FH; y <= -4; y++)
                for (int x = -2; x <= 1; x++)
                    _layer.Set(x, y, x == 1 || y == -4 ? C[3] : x == -2 && y == -FH ? C[7] : C[5]);
            uint kh = g < 0.15f ? W[0] : g < 0.4f ? C[4] : g < 0.7f ? C[6] : PxColor.White;
            _layer.Set(-1, -7, kh);
            _layer.Set(0, -7, kh);
            _layer.Set(-1, -6, kh);
            _layer.Set(0, -6, PxColor.Scale(kh, 0.85f));
        }

        // 整箱：盖过直立角度后立在金堆后，之前盖在金堆上
        private void PaintChest(uint[] C, uint[] W, float th, float g)
        {
            if (th > 1.2f) { PaintLid(C, W, th, g); PaintHoard(C, W, g); }
            else { PaintHoard(C, W, g); PaintLid(C, W, th, g); }
            PaintFront(C, W, g);
        }

        private (int dx, int hop, float lid) Shake()
        {
            float dx = 0, hop = 0, lid = 0;
            foreach (var rt in Rattles)
            {
                float t0 = rt[0], s = rt[1];
                float u = _t - t0;
                if (u < 0 || u > 0.18f) continue;
                float e = 1f - u / 0.18f;
                dx += (float)Math.Sin(u * 90f) * 1.6f * s * e;
                if (u < 0.06f && s > 0.5f) hop = 1;
                lid = Math.Max(lid, Math.Max(0f, (float)Math.Sin(u * 38f)) * 0.13f * s * e);
            }
            if (_t >= TOpen && _t < TOpen + 0.08f) hop = 1;
            // 最后一搏：爆开前箱盖先从缝里悄悄顶起
            float strain = PxMath.Smooth(TOpen - 0.14f, TOpen, _t);
            if (_t < TOpen)
            {
                lid = Math.Max(lid, 0.07f * strain);
                if (strain > 0.2f) dx += ((int)Math.Floor(_t * 60) % 2 != 0 ? 1 : -1) * 0.6f;
            }
            return ((int)Math.Round(dx), (int)hop, lid);
        }

        private float LidAngle(float lid)
        {
            if (_t < TOpen) return lid;
            float u = _t - TOpen, w = 30f, z = 0.55f, wd = w * (float)Math.Sqrt(1 - z * z);
            return 1.98f * (1f - (float)Math.Exp(-z * w * u) * ((float)Math.Cos(wd * u) + (z * w / wd) * (float)Math.Sin(wd * u)));
        }

        // 箱内光：随抖动攒起，盖开时 flare，随后回落变淡
        private float Inner()
        {
            if (_t < TOpen)
            {
                float k = 0.1f + 0.45f * PxMath.Smooth(0f, TOpen, _t) + 0.5f * PxMath.Smooth(TOpen - 0.14f, TOpen, _t);
                foreach (var rt in Rattles)
                    if (_t > rt[0]) k += 0.45f * rt[1] * (float)Math.Exp(-(_t - rt[0]) * 9f);
                return k;
            }
            return (0.62f + 0.3f * (float)Math.Exp(-(_t - TOpen) * 5f)) * (1f - PxMath.Smooth(TCollect - 0.3f, TPoof, _t))
                + 0.05f * (float)Math.Sin(_t * 9f);
        }

        private float RayK(RayQ r)
        {
            float u = _t - TOpen - r.D;
            if (u < 0f) return 0f;
            return PxMath.OutCubic(PxMath.Clamp(u / 0.1f)) * (1f - PxMath.Smooth(1.0f, 2.1f, u)) * (0.72f + 0.28f * (float)Math.Sin(_t * r.F + r.Ph));
        }

        public void Update(float dt)
        {
            _t += dt;
            float g = Inner();
            foreach (var rt in Rattles)
            {
                float t0 = rt[0], s = rt[1];
                if (s > 0.5f && _t - dt < t0 + 0.05f && _t >= t0 + 0.05f)
                    for (int i = 0; i < 4; i++)
                    {
                        float sd = i % 2 != 0 ? 1f : -1f;
                        _ps.Spawn(PxKind.Dust, sd * _r.Range(9f, 13f), -1f, sd * _r.Range(20f, 50f),
                            -_r.Range(2f, 8f), _r.Range(0.3f, 0.5f), DustCol, _r.Range(1.2f, 2.2f) * s);
                    }
            }
            // 蓄势：星点从缝和钥匙孔里挤出来
            if (_t < TOpen && _r.Chance(g * 0.08f))
            {
                float x = _r.Range(-11f, 11f);
                _ps.Spawn(PxKind.Star, x, -10f, x * 1.5f, -_r.Range(8f, 30f), _r.Range(0.3f, 0.6f),
                    _r.Chance(0.5f) ? _c[6] : _c[5], _r.Range(0.4f, 1.2f));
            }
            if (!_opened && _t >= TOpen)
            {
                _opened = true;
                _lights.Add(0f, -18f, 64f, _c[5], 0.45f, 0.7f);
                _lights.Add(0f, -16f, 22f, PxColor.White, 0.35f, 0.1f);
                for (int i = 0; i < 7; i++)
                {
                    float a = -(float)Math.PI / 2f + _r.Range(-1.1f, 1.1f), sp = _r.Range(120f, 260f);
                    _ps.Spawn(PxKind.Spark, _r.Range(-8f, 8f), -13f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.12f, 0.26f));
                }
                for (int i = 0; i < 8; i++)
                {
                    float s = _r.Sign();
                    _ps.Spawn(PxKind.Dust, s * _r.Range(10f, 14f), -1f, s * _r.Range(30f, 80f),
                        -_r.Range(2f, 10f), _r.Range(0.4f, 0.7f), DustCol, _r.Range(1.6f, 3f));
                }
            }
            // 相持：金尘从金堆里升起，光里闪着星点
            if (_t > TOpen && _t < TCollect)
            {
                if (_r.Chance(0.22f))
                    _ps.Spawn(PxKind.Ember, _r.Range(-9f, 9f), -13f, _r.Range(-12f, 12f), -_r.Range(25f, 60f),
                        _r.Range(0.8f, 1.5f), _c[5], _r.Range(0.8f, 1.6f));
                if (_r.Chance(0.12f))
                {
                    float a = _r.Range(-1f, 1f), d = _r.Range(10f, 40f);
                    _ps.Spawn(PxKind.Star, (float)Math.Sin(a) * d, -12f - (float)Math.Cos(a) * d, 0f, -_r.Range(4f, 12f),
                        _r.Range(0.3f, 0.7f), _r.Chance(0.5f) ? PxColor.White : _c[6], _r.Range(0.5f, 2f));
                }
            }
            // 战利品飞、弹跳、落定
            foreach (var it in _loot)
            {
                if (it.Gone || _t < it.T0) continue;
                it.Up = true;
                if (_t >= it.Pop + 0.13f)
                {
                    it.Gone = true;
                    float y = it.Y - 6f;
                    if (it.Gem) _rings.Add(new RingQ { X = it.X, Y = y, T0 = _t });
                    _lights.Add(it.X, y, 18f, it.Gem ? it.G[4] : _c[5], 0.65f, 0.25f);
                    for (int i = 0; i < 4; i++)
                    {
                        float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(25f, 55f);
                        _ps.Spawn(PxKind.Star, it.X, y, (float)Math.Cos(a) * sp - it.X * 0.25f, (float)Math.Sin(a) * sp - 20f,
                            _r.Range(0.3f, 0.55f), i != 0 ? (it.Gem ? it.G[5] : _c[6]) : PxColor.White, _r.Range(0.6f, 1.5f));
                    }
                    continue;
                }
                if (it.Rest)
                {
                    it.Settle += dt;
                    it.Vx -= it.Vx * 9f * dt;
                    it.X = PxMath.Clamp(it.X + it.Vx * dt, -74f, 74f);
                    continue;
                }
                it.Vy += 950f * dt;
                it.X += it.Vx * dt;
                if (Math.Abs(it.X) > 74f) { it.X = Math.Sign(it.X) * 74f; it.Vx *= -0.3f; }
                it.Y += it.Vy * dt;
                it.Spin += it.Vs * dt;
                float bottom = it.Y + it.R;
                if (bottom >= -0.5f && it.Vy > 0f)
                {
                    it.Y = -0.5f - it.R;
                    if (it.Vy > 110f)
                    {
                        _ps.Spawn(PxKind.Dust, it.X, -1f, _r.Range(-20f, 20f), -_r.Range(4f, 12f), _r.Range(0.25f, 0.45f), DustCol, _r.Range(1f, 1.8f));
                        if (it.Vy > 220f)
                        {
                            for (int i = 0; i < 2; i++)
                                _ps.Spawn(PxKind.Spark, it.X, -1f, _r.Range(-90f, 90f), -_r.Range(60f, 140f), _r.Range(0.1f, 0.22f));
                            _lights.Add(it.X, -2f, 9f, _c[5], 0.5f, 0.12f);
                        }
                        it.Vy = -it.Vy * 0.42f;
                        it.Vx *= 0.5f;
                        it.Vs *= 0.55f;
                    }
                    else { it.Rest = true; it.Vy = 0f; }
                }
            }
            for (int i = _rings.Count - 1; i >= 0; i--)
                if (_t - _rings[i].T0 > 0.3f) _rings.RemoveAt(i);
            if (!_poofed && _t >= TPoof)
            {
                // 空箱从盖往下散成上升金尘
                _poofed = true;
                _lights.Add(0f, -12f, 40f, _c[5], 0.5f, 0.6f);
                _layer.Begin(-20f, -32f);
                PaintChest(_c, _w, LidAngle(0f), 0.3f);
                _layer.Outline(_w[0]);
                var f = _layer.Frame;
                int top = 0;
                for (int i = 0; i < f.Color.Length; i++)
                    if (f.Color[i] != 0u) top = Math.Min(top, (int)Math.Floor(i / (float)f.W) + f.Oy);
                for (int i = 0; i < f.Color.Length; i++)
                {
                    uint c = f.Color[i];
                    if (c == 0u) continue;
                    float x = (i % f.W) + f.Ox, y = (float)Math.Floor(i / (float)f.W) + f.Oy;
                    _bits.Add(new BitQ
                    {
                        X = x, Y = y, C = c,
                        Td = TPoof + ((y - top) / -top) * 0.32f + PxMath.Rand((int)x, (int)y, 21) * 0.05f,
                        Mote = c != _w[0] && PxMath.Rand((int)x, (int)y, 23) < 0.14f
                    });
                }
            }
            foreach (var b in _bits)
                if (!b.Done && _t >= b.Td)
                {
                    b.Done = true;
                    if (b.Mote) _dust.Spawn(PxKind.Ember, b.X + 0.5f, b.Y + 0.5f, _r.Range(-28f, 28f), -_r.Range(14f, 50f),
                        _r.Range(0.4f, 0.8f), _c[5], _r.Range(0.5f, 1.1f));
                }
            _ps.Update(dt);
            _dust.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            if (_t < TPoof + 0.2f)
                PxPickupLib.BlobShadow(p, 0f, 15f, 1f - PxMath.Smooth(TPoof, TPoof + 0.2f, _t));
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            float g = Inner();
            var sh = Shake();
            float th = LidAngle(sh.lid);
            float open = _t >= TOpen ? 1f : 0f;
            // 地上与箱周的光
            PxPickupLib.Pool(p, 0f, 0f, 30f + 10f * g, 4f, _c[4], (0.1f + 0.18f * open) * g);
            p.Glow(0f, -16f, 24f + 8f * g, _c[4], (0.1f + 0.2f * open) * g);
            if (_t < TPoof)
            {
                _layer.Begin(-20f, -32f);
                PaintChest(_c, _w, th, Math.Min(1.2f, g));
                _layer.Outline(_w[0]);
                _layer.Draw(p, sh.dx, -sh.hop);
            }
            else
                foreach (var b in _bits)
                    if (!b.Done) p.Px(b.X, b.Y, b.Td - _t < 0.04f ? (b.C == _w[0] ? _c[3] : _c[6]) : b.C);

            // 开盖前从缝里漏光
            if (_t < TOpen)
            {
                p.GlowLine(-11f, -9.5f - sh.hop, 11f, -9.5f - sh.hop, 5f, _c[5], 0.22f * g);
                if (g > 0.35f && sh.lid < 0.015f)
                    p.Line(-10f + sh.dx, -10f - sh.hop, 9f + sh.dx, -10f - sh.hop,
                        u => Math.Abs(u - 0.5f) < 0.2f ? PxColor.White : _c[6],
                        u => (g - 0.35f) * 2.2f * (1f - Math.Abs(u - 0.5f) * 0.9f));
                p.Glow(sh.dx, -7f - sh.hop, 6f, _c[6], 0.35f * g);
                // 每记顶起把箱盖抬离缝，细光从缝里射出
                if (sh.lid > 0.015f)
                    for (int i = 0; i < 8; i++)
                    {
                        float x = -10.5f + i * 3f + sh.dx + (PxMath.Rand(i, 3) - 0.5f) * 1.5f;
                        float a = -(float)Math.PI / 2f + (x / 11f) * 1.25f;
                        float l = (7f + PxMath.Rand(i, (int)Math.Floor(_t * 30f), 1) * 12f) * Math.Min(1f, sh.lid / 0.05f);
                        float y0 = -10f - sh.hop;
                        p.Line(x, y0, x + (float)Math.Cos(a) * l, y0 + (float)Math.Sin(a) * l,
                            u => u < 0.25f ? PxColor.White : u < 0.6f ? _c[6] : _c[5],
                            u => 1.15f - u);
                        p.GlowLine(x, y0, x + (float)Math.Cos(a) * l * 0.7f, y0 + (float)Math.Sin(a) * l * 0.7f, 3f, _c[5], 0.25f);
                    }
            }
            // 光柱：从开盖扇出的光楔
            foreach (var r in _rays)
            {
                float k = RayK(r);
                if (k <= 0.01f) continue;
                float ox = (float)Math.Sin(r.A) * 7f, oy = -12f;
                float dx = (float)Math.Sin(r.A), dy = -(float)Math.Cos(r.A);
                float len = r.Len * (0.88f + 0.12f * (float)Math.Sin(_t * r.F * 0.7f + r.Ph));
                float tw = (float)Math.Tan(r.W);
                float x1 = ox + dx * len, y1 = oy + dy * len;
                p.Shade(Math.Min(ox, x1) - 8f, Math.Min(oy, y1) - 8f, Math.Max(ox, x1) + 8f, Math.Max(oy, y1) + 8f, (x, y, o) =>
                {
                    float rx = x - ox, ry = y - oy, d = rx * dx + ry * dy;
                    if (d < 0f || d > len) return;
                    float q = Math.Abs(rx * dy - ry * dx), hw = 0.6f + d * tw;
                    float f = q < hw ? 1f - 0.35f * (q / hw) : 0.65f * (1f - (q - hw) / 1.6f);
                    if (f <= 0f) return;
                    o.L = q < hw * 0.45f ? _c[6] : _c[5];
                    o.K = k * 0.55f * f * (float)Math.Pow(1f - d / len, 1.4f) * PxMath.Smooth(5f, 14f, d);
                });
            }
            // 释放：口内一记 flare
            if (_t >= TOpen && _t < TOpen + 0.2f)
            {
                float a = (_t - TOpen) / 0.2f;
                PxSim.Flare(p, 0f, -14f, 22f * (float)Math.Pow(1f - a, 1.4f), 1f - a, _c);
            }
            // 战利品
            foreach (var it in _loot)
            {
                if (!it.Up || it.Gone) continue;
                float pu = _t - it.Pop;
                float lift = pu > 0f ? 6f * PxMath.OutCubic(PxMath.Clamp(pu / 0.1f)) : 0f;
                bool wh = pu > 0.095f;
                float y = it.Y - lift, ax = it.Ax, spin = it.Spin;
                bool flat = false;
                if (it.Rest && !it.Gem)
                {
                    // 金币平着落下、晃一下，然后躺成一枚金透镜
                    float w = (float)Math.Exp(-it.Settle * 8f) * Math.Abs((float)Math.Cos(it.Settle * 22f));
                    ax = 0f;
                    spin = (float)Math.Acos(PxMath.Clamp(0.5f + 0.5f * w, 0f, 1f));
                    flat = w < 0.12f;
                    y = flat ? -1.5f - lift : -it.R * (float)Math.Cos(spin) - lift;
                }
                if (it.Y > -10f) PxPickupLib.BlobShadow(p, it.X, 3f, 0.7f * (1f - PxMath.Clamp(-it.Y / 30f)));
                if (it.Gem)
                    PxPickupLib.Gemlet(_il, p, it.X, y, it.R, it.Rest ? 0.4f * Math.Sign(it.Vs) : it.Spin, it.G, wh);
                else
                    PxPickupLib.Coin(_il, p, flat ? (float)Math.Round(it.X) + 0.5f : it.X, y, it.R, ax, flat ? (float)Math.Acos(0.5f) : spin, _c, wh, 1f, !flat);
                p.Glow(it.X, y, 9f, it.Gem ? it.G[4] : _c[5], it.Rest ? 0.26f : 0.18f);
                p.Glow(it.X, y, 3f, PxColor.White, 0.12f);
                // 落定的战利品轮流高光
                if (it.Rest && _t < it.Pop)
                {
                    float u = (_t * 0.9f + it.Ph) % 1f;
                    if (u < 0.16f)
                        PxPickupLib.Glint(p, it.X - 1f, y - 1.5f, 2.6f * (float)Math.Sin((u / 0.16f) * Math.PI), it.Gem ? it.G[5] : _c[6], 0.5f);
                }
            }
            foreach (var r in _rings)
            {
                float k = (_t - r.T0) / 0.3f, e = PxMath.OutCubic(k);
                PxArt.Ring(p, r.X, r.Y, 2f + 5f * e, 1f, k < 0.3f ? PxColor.White : _c[6], 1.15f - k);
                p.Glow(r.X, r.Y, 12f, _c[5], 0.45f * (1f - k));
                if (k < 0.5f) PxPickupLib.Glint(p, r.X, r.Y, 3.4f * (1f - k / 0.5f), _c[6], 0.55f);
            }
            _ps.Draw(p, "front");
            _dust.Draw(p);
            _lights.Draw(p);
        }
    }
}
