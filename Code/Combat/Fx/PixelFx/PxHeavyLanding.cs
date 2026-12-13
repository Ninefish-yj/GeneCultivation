using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 重落地（上游 impacts/heavy-landing，逐函数移植）：脚下压出一个浅碟并裂开，
    /// 两圈沿地滚出的尘环一快一慢（远半圈在身后、近半圈和碎屑在身前），卵石与砂砾弹跳。1.6s。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxHeavyLanding : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("heavy-landing", "重落地", 176, 80, 88, 60, 1.6f, 30, "ground");

        private readonly uint[] _c;
        private readonly PxStone _st;
        private readonly PxParticles _back;
        private readonly PxParticles _front;
        private readonly PxBits _bits;
        private readonly List<PxCrack> _cracks;
        private readonly uint _dust, _lit;
        private readonly float _ph;
        private readonly PxMath.Rng _r;
        private float _t;

        public PxHeavyLanding(uint[] palette = null, uint stone = 0u, int seed = 14)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#1c1a24"), PxColor.Hex("#2f2a3a"), PxColor.Hex("#4a4258"), PxColor.Hex("#6b6280"),
                PxColor.Hex("#9088a4"), PxColor.Hex("#bdb6cc"), PxColor.Hex("#e6e1ee")
            };
            _c = PxColor.Fit(pal, 7);
            _st = PxStone.From(stone != 0u ? stone : PxColor.Hex("#4a3f69"));
            _r = new PxMath.Rng(seed);
            _back = new PxParticles(seed, x => 0f);
            _front = new PxParticles(seed + 1, x => 0f);
            _bits = new PxBits(x => 0f);
            _cracks = PxImpactsLib.MakeCracks(_r, 6, 8f, 20f, 0.7f, 12f, 0.4f, 2f, 6f);
            _dust = PxColor.Mix(_st.Dust, _c[5], 0.4f);
            _lit = PxColor.Mix(_dust, PxColor.White, 0.3f);
            _ph = _r.Range(0f, PxMath.TAU);

            Ring(20, 140f, 190f, 2.2f, 3.4f, 0.01f);
            Ring(18, 70f, 110f, 3.4f, 5.4f, 0.12f);

            // 脚下那团低尘：先抬一点再挂住
            for (int i = 0; i < 12; i++)
            {
                float s = _r.Sign();
                bool up = i < 6;
                (i % 2 == 1 ? _front : _back).Spawn(PxKind.Dust, s * _r.Range(2f, 10f), -_r.Range(1f, 4f),
                    s * _r.Range(10f, 35f) * (up ? 0.6f : 1f), -(up ? _r.Range(25f, 60f) : _r.Range(4f, 12f)),
                    _r.Range(0.55f, 0.9f), _r.Chance(0.5f) ? _lit : _dust, _r.Range(3f, 5f), _r.Range(0.02f, 0.1f));
            }

            // 沿地弹出去的卵石与砂砾
            for (int i = 0; i < 12; i++)
            {
                float s = _r.Sign(), v = _r.Range(50f, 130f);
                _bits.Add(new PxBit
                {
                    Kind = PxBitKind.Chunk, X = s * _r.Range(3f, 8f), Y = -1f, VX = s * v, VY = -_r.Range(140f, 230f),
                    G = 1f, Drag = 0.5f, Bounce = 0.55f, Life = _r.Range(1f, 1.45f), A = _r.Range(0f, PxMath.TAU),
                    VA = s * _r.Range(8f, 16f), S = _r.Chance(0.3f) ? 2f : 1f, Pts = PxImpactsLib.RockShape(_r)
                });
            }
            for (int i = 0; i < 24; i++)
            {
                float s = _r.Sign(), a = -(float)Math.PI / 2f + s * _r.Range(0.3f, 1.2f), v = _r.Range(60f, 170f);
                _front.Spawn(PxKind.Grit, s * _r.Range(2f, 7f), -1f, (float)Math.Cos(a) * v, (float)Math.Sin(a) * v,
                    _r.Range(0.6f, 1.1f), _r.Pick(new[] { _st.Light, _st.Body, _st.Lip }), _r.Chance(0.3f) ? 2f : 1f);
            }
        }

        /// <summary>一圈骑在尘环上的尘团：远半圈放到背层，近半圈留前层。</summary>
        private void Ring(int n, float v0, float v1, float s0, float s1, float delay)
        {
            for (int i = 0; i < n; i++)
            {
                float g = (i / (float)n) * PxMath.TAU + _r.Range(-0.1f, 0.1f), v = _r.Range(v0, v1);
                bool far = (float)Math.Sin(g) < 0f;
                (far ? _back : _front).Spawn(PxKind.Dust, (float)Math.Cos(g) * 4f, (float)Math.Sin(g) * 0.7f - 1f,
                    (float)Math.Cos(g) * v, (float)Math.Sin(g) * v * 0.16f - _r.Range(2f, 10f),
                    _r.Range(0.45f, 0.8f), _r.Chance(0.45f) ? _lit : _dust, _r.Range(s0, s1), delay + _r.Range(0f, 0.03f));
            }
        }

        /// <summary>脚下被压出的浅碟：底暗、唇亮。</summary>
        private void Dent(PxPainter p, float k)
        {
            for (int x = -10; x <= 9; x++)
            {
                float q = Math.Abs(x + 0.5f) / 10f;
                int dep = (int)Math.Round(1.8f * (1f - q * q));
                if (q < 0.82f)
                {
                    for (int y = 0; y < dep; y++) p.Dot(x, y, PxImpactsLib.Soot, k);
                    p.Dot(x, dep, _st.Lip, k);
                }
                else p.Dot(x, -1f, q > 0.92f ? _st.Light : _st.Lip, k);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            foreach (var b in _bits.List) b.PrevVy = b.VY;
            _bits.Update(dt);
            foreach (var b in _bits.List)
                if (b.PrevVy > 70f && b.VY <= 0f)
                {
                    _front.Spawn(PxKind.Dust, b.X, -0.5f, _r.Sign() * _r.Range(6f, 20f), -_r.Range(2f, 10f),
                        _r.Range(0.25f, 0.45f), _dust, _r.Range(1f, 1.8f));
                    b.PrevVy = 0f;
                }
            _back.Update(dt);
            _front.Update(dt);
        }

        private void Rings(PxPainter p, bool far)
        {
            float[] t0 = { 0.01f, 0.12f }, dur = { 0.45f, 0.85f }, r1 = { 58f, 42f }, w = { 4.5f, 6f }, k0 = { 0.75f, 0.8f };
            bool[] edge = { true, false };
            for (int i = 0; i < 2; i++)
            {
                float g = (_t - t0[i]) / dur[i];
                if (g <= 0f || g >= 1f) continue;
                float r = 6f + r1[i] * PxMath.OutCubic(g);
                PxImpactsLib.DustRing(p, 0f, 0f, r, w[i] * (1f + g), k0[i] * (float)Math.Pow(1f - g, 1.2) * Math.Min(1f, g / 0.06f),
                    _dust, 0.2f, _ph + t0[i] * 10f, g * 0.8f, 0.35f, float.PositiveInfinity, far ? -1 : 1);
                // 快圈的锋：贴地一条清晰的受光带
                if (edge[i] && g < 0.75f)
                    PxSim.Band(p, 0f, 0.5f, r + 2f, 0.2f, Math.Max(1f, 2.5f * (1f - g)), 1.1f - g / 0.75f,
                        new[] { _st.Body, _st.Light, _lit, PxColor.White }, a => (((float)Math.Sin(a) < 0f) == far));
            }
        }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(Meta.Duration - 0.5f, Meta.Duration - 0.1f, _t);
            Dent(p, fade);
            PxImpactsLib.DrawCracks(p, _cracks, c => c.Len * PxMath.OutCubic(PxMath.Clamp((_t - c.T0) / 0.08f)),
                d => 0f, new[] { PxColor.White, PxColor.White, PxColor.White, PxColor.White }, PxImpactsLib.Soot, _st.Light, fade);
            Rings(p, true);
            _back.Draw(p);
        }

        public void Draw(PxPainter p)
        {
            Rings(p, false);
            _front.Draw(p);
            foreach (var b in _bits.List) PxImpactsLib.Rock(p, b, _st);

            // 闷响：贴地的一道扁光，只亮一两帧
            if (_t < 0.035f)
                p.Ellipse(0f, 0f, 15f, 2.5f, d => d < 0.55f ? PxColor.White : _c[6]);
            else if (_t < 0.07f)
                for (int x = -22; x <= 22; x++)
                    p.Dot(x, 0f, Math.Abs(x) < 10 ? PxColor.White : _c[5], 1f - Math.Abs(x) / 24f);
            if (_t < 0.12f) p.GlowLine(-20f, 0f, 20f, 0f, 8f, _c[6], 0.45f * (1f - _t / 0.12f));
        }
    }
}
