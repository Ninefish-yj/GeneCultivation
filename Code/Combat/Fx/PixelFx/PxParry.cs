using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 兵刃相格（上游 src/fx/impacts/parry.js 的移植）：两把刀刃撞出一个 X 形的白闪，
    /// 四角硬星炸开、一圈环碎成弧、两扇金色火花冲上去再落下来在地上弹跳。
    /// 200×112、原点 (100, 96)、时长 1s 一次性。
    /// 星芒关键帧与火花喷射改编自 Sprite Fusion 的开源撞击（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxParry : IPxEffect
    {
        public const int FrameW = 200;
        public const int FrameH = 112;
        public const int FrameOx = 100;
        public const int FrameOy = 96;
        public const float Duration = 1f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("parry", "格挡",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private static readonly uint[] Palette =
        {
            PxColor.Hex("#2a1a08"), PxColor.Hex("#6a4410"), PxColor.Hex("#b07a1a"), PxColor.Hex("#e8b030"),
            PxColor.Hex("#ffe066"), PxColor.Hex("#fff6c4"), PxColor.Hex("#ffffff")
        };

        private readonly uint[] _c;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly List<PxSpike> _sp = new List<PxSpike>();
        private readonly PxRingSeg[] _segs = new PxRingSeg[6];
        private readonly float[] _edges = new float[2];
        private readonly float _y;
        private float _t;

        public PxParry(uint[] palette = null, float height = 30f, int seed = 11)
        {
            _c = PxColor.Fit(palette ?? Palette, 7);
            var r = new PxMath.Rng(seed);
            _y = -height;
            _ps = new PxParticles(seed, x => 0f, new[] { _c[4], _c[4], _c[3], _c[2] });
            _lights = new PxLights();
            // 一颗硬四角星：轴上长臂、对角短臂
            for (int i = 0; i < 8; i++)
                _sp.Add(new PxSpike
                {
                    A = i * (float)Math.PI / 4f + r.Range(-0.04f, 0.04f),
                    Len = i % 2 == 1 ? r.Range(6f, 8f) : i % 4 == 0 ? r.Range(19f, 22f) : r.Range(14f, 17f),
                    W = i % 2 == 1 ? 1.2f : 2.2f
                });
            for (int i = 0; i < _segs.Length; i++)
                _segs[i] = new PxRingSeg
                {
                    A = (i / (float)_segs.Length) * PxMath.TAU + r.Range(-0.1f, 0.1f),
                    Gap = r.Range(0.55f, 0.8f),
                    Dr = r.Range(0.1f, 0.35f),
                    W = 1f
                };
            // 相交的两道刃线：一个 X
            _edges[0] = -0.62f + r.Range(-0.08f, 0.08f);
            _edges[1] = (float)Math.PI + 0.62f + r.Range(-0.08f, 0.08f);

            _lights.Add(0f, _y, 60f, _c[4], 0.65f, 0.4f);
            _lights.Add(0f, _y, 22f, PxColor.White, 0.8f, 0.08f);
            // 火花扇：往两侧斜上方甩出去、越过顶再落下来在地上弹
            for (int i = 0; i < 24; i++)
            {
                int s = i % 2 == 1 ? 1 : -1;
                float a = -(float)Math.PI / 2f + s * r.Range(0.3f, 1.3f), v = r.Range(130f, 290f);
                _ps.Spawn(PxKind.Spark, s * r.Range(1f, 3f), _y, (float)Math.Cos(a) * v, (float)Math.Sin(a) * v,
                    r.Range(0.45f, 0.85f), PxColor.White, 1f, i > 17 ? r.Range(0.02f, 0.07f) : 0f);
            }
            for (int i = 0; i < 8; i++)
            {
                float a = r.Range(0f, PxMath.TAU), v = r.Range(40f, 110f);
                _ps.Spawn(PxKind.Mote, 0f, _y, (float)Math.Cos(a) * v, (float)Math.Sin(a) * v - 20f,
                    r.Range(0.3f, 0.55f), r.Pick(new[] { _c[5], _c[6] }), 0.6f, r.Range(0f, 0.04f));
            }
            for (int i = 0; i < 3; i++)
            {
                float a = r.Range(0f, PxMath.TAU), d = r.Range(12f, 26f);
                _ps.Spawn(PxKind.Star, (float)Math.Cos(a) * d, _y + (float)Math.Sin(a) * d, 0f, -3f,
                    r.Range(0.22f, 0.34f), PxColor.White, r.Range(1.6f, 2.6f), r.Range(0.1f, 0.3f));
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            // 环：从星心荡出去再碎成继续飞散、冷却的弧
            float u = (_t - 0.03f) / 0.36f;
            if (u >= 0f && u < 1f)
            {
                float r = 8f + 24f * PxMath.OutCubic(u), brk = PxMath.Smooth(0.15f, 0.6f, u);
                int i = u < 0.15f ? 6 : u < 0.35f ? 5 : u < 0.6f ? 4 : 3;
                PxImpactsLib.BrokenRing(p, 0f, _y, r, Math.Max(1f, 2.6f * (float)Math.Pow(1f - u, 1.2)), _segs, brk,
                    _c[i], _c[Math.Max(2, i - 2)], u < 0.6f ? 1f : (1f - u) / 0.4f, 1f, 0f);
                if (u < 0.5f) p.GlowRing(0f, _y, r, 5f, _c[4], 0.3f * (1f - u / 0.5f));
            }
            _ps.Draw(p);
            // 两刃相交处闪一下
            if (_t < 0.058f)
                foreach (float a in _edges)
                {
                    float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
                    float l = _t < 0.025f ? 26f : 32f, k = _t < 0.025f ? 1f : 0.6f;
                    for (float d = -l; d <= l; d += 0.5f)
                    {
                        float q = Math.Abs(d) / l;
                        p.Dot(ca * d, _y + sa * d, q < 0.4f ? PxColor.White : q < 0.75f ? _c[5] : _c[4],
                            q < 0.6f ? 1f : k * (1.3f - q));
                    }
                    p.GlowLine(-ca * l, _y - sa * l, ca * l, _y + sa * l, 4f, _c[5], 0.35f * k);
                }
            // 星芒：先白，再变大变金，最后只剩一点闪
            if (_t < 0.025f) PxImpactsLib.Star(p, 0f, _y, _sp, 1f, 1f, new[] { _c[4], PxColor.White, PxColor.White, PxColor.White }, 1f, 2.6f);
            else if (_t < 0.058f) PxImpactsLib.Star(p, 0f, _y, _sp, 1.25f, 0.65f, new[] { _c[2], _c[5], _c[6], PxColor.White }, 1f, 2.6f);
            else if (_t < 0.092f) PxImpactsLib.Star(p, 0f, _y, _sp, 1.4f, 0.3f, new[] { _c[2], _c[4], _c[5], _c[6] }, 1f, 2f);
            float pop = (float)Math.Exp(-_t / 0.05f);
            if (pop > 0.02f)
            {
                p.Glow(0f, _y, 30f, _c[4], 0.5f * pop);
                p.Glow(0f, _y, 10f, PxColor.White, 0.4f * pop);
            }
            _lights.Draw(p);
        }
    }
}
