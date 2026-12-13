using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 暴击（上游 src/fx/impacts/crit-hit.js 的移植）：锯齿星芒白热砸进来、过冲再收，
    /// 一圈环碎成飞散的弧、火花拉成线、碎片翻滚落地，底下压一大团镜面光晕。
    /// 216×136、原点 (84, 106)、时长 0.9s 一次性。
    /// 星芒与其关键帧、火花喷射改编自 Sprite Fusion 的开源撞击（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxCritHit : IPxEffect
    {
        public const int FrameW = 216;
        public const int FrameH = 136;
        public const int FrameOx = 84;
        public const int FrameOy = 106;
        public const float Duration = 0.9f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("crit-hit", "暴击",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private static readonly uint[] Palette =
        {
            PxColor.Hex("#2a0510"), PxColor.Hex("#5c0a1c"), PxColor.Hex("#a3142a"), PxColor.Hex("#e0302c"),
            PxColor.Hex("#ff7a2a"), PxColor.Hex("#ffc23d"), PxColor.Hex("#fff09a"), PxColor.Hex("#ffffff")
        };

        /// <summary>星芒关键帧：[起始时刻, 缩放, 粗细, 透明度, 四色（描边/体/内/芯）色阶下标]；最后一帧只有时刻。</summary>
        private static readonly float[][] Keys =
        {
            new[] { 0f, 1f, 1f, 1f },
            new[] { 0.025f, 1.3f, 1f, 1f },
            new[] { 0.058f, 1.05f, 0.72f, 1f },
            new[] { 0.092f, 1.22f, 0.3f, 1f },
            new[] { 0.125f }
        };

        private static readonly int[][] KeyCols =
        {
            new[] { 6, 7, 7, 7 }, new[] { 2, 5, 6, 7 }, new[] { 2, 4, 5, 6 }, new[] { 1, 2, 3, 4 }
        };

        private readonly uint[] _c;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxLights _lights;
        private readonly List<PxSpike> _sp;
        private readonly PxRingSeg[] _segs = new PxRingSeg[7];
        private readonly float _y, _a;
        private float _t;

        public PxCritHit(uint[] palette = null, float height = 26f, float aim = 0.12f, int seed = 3)
        {
            _c = PxColor.Fit(palette ?? Palette, 8);
            var r = new PxMath.Rng(seed);
            _y = -height;
            _a = aim;
            _ps = new PxParticles(seed, x => 0f, new[] { _c[7], _c[6], _c[5], _c[3] });
            _bits = new PxBits(x => 0f);
            _lights = new PxLights();
            _sp = PxImpactsLib.Spikes(r, 14, aim, 11f, 15f, 1.8f, 2.5f, 1.4f, 0.6f, 0.5f);
            var order = new List<int>();
            for (int i = 0; i < _sp.Count; i++) order.Add(i);
            order.Sort((x, y) => _sp[y].Len.CompareTo(_sp[x].Len));
            for (int i = 0; i < Math.Min(2, order.Count); i++)
            {
                var s = _sp[order[i]];
                s.Len *= 1.3f;
                _sp[order[i]] = s;
            }
            for (int i = 0; i < _segs.Length; i++)
            {
                float a = aim + (i / (float)_segs.Length) * PxMath.TAU;
                _segs[i] = new PxRingSeg
                {
                    A = a,
                    Gap = r.Range(0.55f, 0.85f),
                    Dr = r.Range(0.08f, 0.4f) + 0.15f * Math.Max(0f, (float)Math.Cos(a - aim)),
                    W = 0.7f + 0.5f * Math.Max(0f, (float)Math.Cos(a - aim))
                };
            }

            _lights.Add(0f, _y, 84f, _c[5], 0.6f, 0.5f);
            _lights.Add(0f, _y, 30f, PxColor.White, 0.7f, 0.1f);
            _lights.Add(0f, -4f, 44f, _c[4], 0.3f, 0.45f);
            // 火花：多数顺着力道喷，少数反着崩回来
            for (int i = 0; i < 36; i++)
            {
                bool back = r.Chance(0.22f);
                float a = (back ? aim + (float)Math.PI : aim) + r.Range(-1f, 1f) * (back ? 0.6f : 0.8f);
                float v = r.Range(170f, 430f) * (back ? 0.6f : 1f);
                _ps.Spawn(PxKind.Spark, 0f, _y, (float)Math.Cos(a) * v, (float)Math.Sin(a) * v - 50f,
                    r.Range(0.15f, 0.5f), PxColor.White, 1f, r.Chance(0.3f) ? r.Range(0f, 0.04f) : 0f);
            }
            // 碎片：亮晶晶的细片翻滚下落、弹跳、停住
            for (int i = 0; i < 10; i++)
            {
                float a = aim + r.Range(-1f, 1f) * 1.1f - 0.35f, v = r.Range(110f, 280f);
                _bits.Add(new PxBit
                {
                    Kind = PxBitKind.Shard, X = 0f, Y = _y,
                    VX = (float)Math.Cos(a) * v, VY = (float)Math.Sin(a) * v - 40f,
                    G = 0.8f, Drag = 0.7f, Bounce = 0.35f, Life = r.Range(0.55f, 0.85f),
                    A = r.Range(0f, PxMath.TAU), VA = r.Range(-25f, 25f), S = r.Range(2f, 4.5f),
                    Col = r.Pick(new[] { _c[7], _c[6], _c[6], _c[5] })
                });
            }
            // 往上飘散的光屑，和命中后绕着环炸开的小星点
            for (int i = 0; i < 12; i++)
            {
                float a = aim - (float)Math.PI / 2f + r.Range(-1.4f, 1.4f), v = r.Range(35f, 110f);
                _ps.Spawn(PxKind.Mote, (float)Math.Cos(a) * 4f, _y + (float)Math.Sin(a) * 4f,
                    (float)Math.Cos(a) * v, (float)Math.Sin(a) * v - 15f, r.Range(0.35f, 0.7f),
                    r.Pick(new[] { _c[6], _c[5], _c[5] }), 0.6f, r.Range(0f, 0.05f));
            }
            for (int i = 0; i < 5; i++)
            {
                float a = r.Range(0f, PxMath.TAU), d = r.Range(14f, 34f);
                _ps.Spawn(PxKind.Star, (float)Math.Cos(a) * d, _y + (float)Math.Sin(a) * d * 0.8f, 0f, -4f,
                    r.Range(0.22f, 0.38f), r.Chance(0.5f) ? _c[6] : PxColor.White, r.Range(1.6f, 3f), r.Range(0.08f, 0.32f));
            }
        }

        /// <summary>镜面光晕：一道横的长条（心里最厚最白）、一道较短的竖条，压在一片光底上。</summary>
        private void Flare(PxPainter p, float x, float y, float l, float k)
        {
            float[][] rays = { new[] { 1f, 0f, l }, new[] { 0f, 1f, l * 0.45f }, new[] { 0.7f, 0.7f, l * 0.16f }, new[] { 0.7f, -0.7f, l * 0.16f } };
            foreach (var ray in rays)
            {
                float dx = ray[0], dy = ray[1], len = ray[2];
                for (int s = -1; s <= 1; s += 2)
                    for (float d = 1f; d <= len; d += 1f)
                    {
                        float u = d / len, al = u < 0.7f ? 1f : k * (1.6f - u);
                        p.Dot(x + s * dx * d, y + s * dy * d, u < 0.35f ? PxColor.White : u < 0.7f ? _c[6] : _c[5], al);
                        if (dy == 0f && u < 0.42f)
                            for (int e = -1; e <= 1; e += 2)
                                p.Dot(x + s * d, y + e, u < 0.2f ? _c[6] : _c[5], u < 0.3f ? 1f : k);
                    }
            }
            p.GlowLine(x - l, y, x + l, y, 6f, _c[6], 0.5f * k);
            p.GlowLine(x, y - l * 0.45f, x, y + l * 0.45f, 4f, _c[6], 0.3f * k);
        }

        public void Update(float dt)
        {
            _t += dt;
            _ps.Update(dt);
            _bits.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            // 环：从星心鼓出去，再碎成继续飞散、冷却的弧
            float u = PxMath.Clamp((_t - 0.03f) / 0.37f);
            if (_t >= 0.03f && u < 1f)
            {
                float r = 10f + 30f * PxMath.OutCubic(u), brk = PxMath.Smooth(0.12f, 0.6f, u);
                float th = Math.Max(1f, 3.6f * (float)Math.Pow(1f - u, 1.2));
                int i = u < 0.12f ? 7 : u < 0.3f ? 6 : u < 0.5f ? 5 : u < 0.75f ? 4 : 3;
                PxImpactsLib.BrokenRing(p, 0f, _y, r, th, _segs, brk, _c[i], _c[Math.Max(2, i - 2)],
                    u < 0.6f ? 1f : (1f - u) / 0.4f, 1f, 0f);
                if (u < 0.6f) p.GlowRing(0f, _y, r, 6f, _c[5], 0.35f * (float)Math.Pow(1f - u / 0.6f, 2.0));
            }
            _bits.Draw(p);
            _ps.Draw(p);
            // 星塌陷的一瞬，镜面光晕炸开
            float f = (_t - 0.04f) / 0.28f;
            if (f > 0f && f < 1f)
            {
                Flare(p, 0f, _y, 64f * (float)Math.Pow(1f - f, 1.3), 1f - f);
                p.Glow(0f, _y, 56f, _c[5], 0.4f * (1f - f));
            }
            // 星芒砸入：白帧、过冲、收住、散开
            for (int i = 0; i < Keys.Length - 1; i++)
                if (_t >= Keys[i][0] && _t < Keys[i + 1][0])
                {
                    var k = Keys[i];
                    var cc = KeyCols[i];
                    PxImpactsLib.Star(p, 0f, _y, _sp, k[1], k[2],
                        new[] { _c[cc[0]], _c[cc[1]], _c[cc[2]], _c[cc[3]] }, k[3], 2.6f);
                }
            float pop = (float)Math.Exp(-_t / 0.05f);
            if (pop > 0.02f)
            {
                p.Glow(0f, _y, 44f, _c[5], 0.4f * pop);
                p.Glow(0f, _y, 12f, PxColor.White, 0.6f * pop);
            }
            _lights.Draw(p);
        }
    }
}
