using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔骨横扫·Molten Sweep（px-tech-hengsao）：近范围宽弧破防。一道宽弧从身前扫过，
    /// 被扫到的目标甲片崩裂，碎屑带火甩出去；弧锋有厚度、有前后顺序，碎块带棱角，烟只作少量尾迹。
    /// 时序：弧锋从身后绕到身前（前缘白热、后缘橙红收边）→ 弧上崩出甲片/骨屑棱角碎块，
    /// 零星薄烟跟在弧后 → 收尾一点闪火，碎块落地滚停。不做对称双弧，不拿烟团压主体。
    /// 造型全部自绘：弧带为一条低压椭圆弧，碎块走粒子 Grit，余烬走 Mote，薄烟走 Smoke。
    /// 216×84、原点 (104,70)、1.2s 一次性、30fps、贴地。
    /// </summary>
    public sealed class PxTechHengsao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-hengsao", "熔骨横扫·Molten Sweep",
            216, 84, 104, 70, 1.2f, 30, "ground");

        private const float Sweep = 0.26f;   // 弧锋扫过
        private const float Hold = 0.05f;    // 弧锋停住一瞬
        private const float Trail = 0.26f;   // 弧带残迹冷却

        // 弧心与半径：低压宽弧，压扁贴地
        private const float CX = 0f, CY = -8f, R = 48f, SY = 0.36f;
        // 起角（身后左）→ 收角（身前右），角度单调减小扫过正面
        private const float A0 = (float)Math.PI + 0.55f;
        private const float A1 = -0.55f;
        private const float Span = A0 - A1;

        private readonly uint[] _hot;
        private readonly uint _dust;
        private readonly uint[] _grit;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private float _t;
        private float _lastS;
        private bool _done;

        public PxTechHengsao(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.White, PxColor.Hex("#FFE8C0"), PxColor.Hex("#FFB05A"),
                PxColor.Hex("#FF7A2A"), PxColor.Hex("#C83E12"), PxColor.Hex("#8F2B10"),
                PxColor.Hex("#3A1008")
            };
            _hot = PxColor.Fit(pal, 7);
            _dust = PxColor.Hex("#6B4A34");
            _grit = new[] { _hot[2], _hot[3], _hot[4] };
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            });
        }

        /// <summary>弧上 s∈[0,1] 处的点位与切向、外向。</summary>
        private void ArcAt(float s, out float x, out float y, out float tx, out float ty, out float nx, out float ny)
        {
            float a = A0 - Span * s;
            float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
            x = CX + R * ca;
            y = CY + R * sa * SY;
            tx = -sa; ty = ca * SY;
            float tl = (float)Math.Sqrt(tx * tx + ty * ty);
            if (tl < 1e-6f) tl = 1f;
            tx /= tl; ty /= tl;
            nx = ca; ny = sa * SY;
            float nl = (float)Math.Sqrt(nx * nx + ny * ny);
            if (nl < 1e-6f) nl = 1f;
            nx /= nl; ny /= nl;
        }

        public void Update(float dt)
        {
            _t += dt;
            float headS = PxMath.OutQuad(PxMath.Clamp(_t / Sweep));

            // 弧锋新扫过的弧段：沿途崩出棱角碎块、余烬，零星薄烟跟在弧后
            for (float s = _lastS; s <= headS; s += 0.07f)
            {
                ArcAt(s, out float x, out float y, out float tx, out float ty, out float nx, out float ny);

                if (_rng.Chance(0.32f))
                {
                    float sp = _rng.Range(55f, 130f);
                    float outv = _rng.Range(12f, 40f);
                    _ps.Spawn(PxKind.Grit, x, y,
                        tx * sp + nx * outv, ty * sp + ny * outv - _rng.Range(18f, 60f),
                        _rng.Range(0.18f, 0.26f), _rng.Pick(_grit),
                        _rng.Chance(0.4f) ? 1.9f : 1.4f);
                }
                if (_rng.Chance(0.22f))
                {
                    _ps.Spawn(PxKind.Mote, x, y,
                        tx * _rng.Range(30f, 70f) + nx * _rng.Range(10f, 26f),
                        ty * 40f - _rng.Range(5f, 18f),
                        _rng.Range(0.12f, 0.18f), _rng.Chance(0.5f) ? _hot[4] : _hot[3], 0.6f);
                }
                // 薄烟只做弧后尾迹：量小、寿命短，弧过之后几帧内基本散完
                if (_rng.Chance(0.04f))
                {
                    _ps.Spawn(PxKind.Smoke, x, y,
                        -tx * _rng.Range(8f, 24f), -_rng.Range(4f, 10f),
                        _rng.Range(0.16f, 0.24f), _dust, _rng.Range(1.5f, 1.9f));
                }
            }
            _lastS = headS;

            if (!_done && _t >= Sweep)
            {
                _done = true;
                ArcAt(1f, out float ex, out float ey, out float etx, out float ety, out _, out _);
                for (int i = 0; i < 4; i++)
                {
                    float a = (float)Math.Atan2(ety, etx) + _rng.Range(-0.5f, 0.3f);
                    float sp = _rng.Range(110f, 230f);
                    _ps.Spawn(PxKind.Spark, ex, ey, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 36f,
                        _rng.Range(0.12f, 0.22f));
                }
            }
            _ps.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            float headS = PxMath.OutQuad(PxMath.Clamp(_t / Sweep));
            float tailS = PxMath.Smooth(Sweep + Hold, Sweep + Hold + Trail, _t);
            float fade = 1f - PxMath.Smooth(Sweep + Hold + Trail, Sweep + Hold + Trail + 0.22f, _t);

            // 起手压势：身侧一道压紧的短热痕，随时间收淡
            if (_t < Sweep * 0.35f)
            {
                float k = PxMath.Clamp(1f - _t / (Sweep * 0.35f));
                ArcAt(0f, out float sx, out float sy, out float stx, out float sty, out _, out _);
                for (int i = 0; i < 4; i++)
                {
                    float q = i / 3f;
                    p.Dot(sx + stx * q * 4f, sy + sty * q * 4f, i == 0 ? _hot[1] : _hot[3], 0.5f + 0.4f * k);
                }
                p.Glow(sx, sy, 6f, _hot[3], 0.35f * k);
            }

            if (headS > 0f && fade > 0f)
            {
                // 弧锋：前缘白热芯线 + 紧贴橙红衬边连续贯过；后缘只散成棱角碎点
                float px0 = 0f, py0 = 0f;
                bool hasPrev = false;
                for (float s = tailS; s <= headS; s += 0.02f)
                {
                    float lag = headS <= tailS ? 0f : (headS - s) / (headS - tailS);
                    float taper = (float)Math.Pow(Math.Max(0f, Math.Sin(Math.PI * s)), 0.5f);
                    float th = 6.5f * Math.Max(0.40f, taper);

                    ArcAt(s, out float ax, out float ay, out _, out _, out float anx, out float any);

                    if (lag < 0.55f)
                    {
                        uint core = lag < 0.25f ? _hot[0] : _hot[2];
                        uint edge = lag < 0.25f ? _hot[1] : _hot[3];
                        if (hasPrev)
                        {
                            p.Line(px0, py0, ax, ay, core, fade);
                            p.Line(px0 + anx * 0.6f, py0 + any * 0.6f, ax + anx * 0.6f, ay + any * 0.6f, edge, 0.85f * fade);
                            p.Line(px0 - anx * 0.6f, py0 - any * 0.6f, ax - anx * 0.6f, ay - any * 0.6f, edge, 0.85f * fade);
                            p.Line(px0 + anx * 1.2f, py0 + any * 1.2f, ax + anx * 1.2f, ay + any * 1.2f, edge, 0.5f * fade);
                            p.Line(px0 - anx * 1.2f, py0 - any * 1.2f, ax - anx * 1.2f, ay - any * 1.2f, edge, 0.5f * fade);
                        }
                        else
                        {
                            p.Dot(ax, ay, core, fade);
                            p.Dot(ax + anx * 0.6f, ay + any * 0.6f, edge, 0.85f * fade);
                            p.Dot(ax - anx * 0.6f, ay - any * 0.6f, edge, 0.85f * fade);
                        }
                    }
                    else if (lag > 0.75f && PxMath.Noise(s * 26f, 91) > 0.68f)
                    {
                        float o = (PxMath.Noise(s * 13f, 17) - 0.5f) * th;
                        p.Dot(ax + anx * o, ay + any * o, _hot[5], 0.7f * fade);
                    }
                    px0 = ax; py0 = ay; hasPrev = true;
                }

                ArcAt(headS, out float hx, out float hy, out _, out _, out _, out _);
                p.Glow(hx, hy, 8f, _hot[2], 0.18f * fade);
            }

            // 收尾：地上一条被扫黑的连续弧痕 + 几粒余烬，不堆烟团
            if (_t > Sweep + Hold)
            {
                float markK = 1f - PxMath.Smooth(Sweep + Hold + Trail, Sweep + Hold + Trail + 0.25f, _t);
                if (markK > 0f)
                {
                    float mx0 = 0f, my0 = 0f;
                    bool hasPrev = false;
                    for (float s = 0f; s <= 1f; s += 0.03f)
                    {
                        ArcAt(s, out float mx, out float my, out _, out _, out float mnx, out float mny);
                        uint mark = PxMath.Noise(s * 18f, 41) > 0.5f ? _hot[5] : _hot[4];
                        if (hasPrev) p.Line(mx0, my0, mx, my, mark, 0.65f * markK);
                        if (PxMath.Noise(s * 22f, 91) > 0.6f)
                            p.Dot(mx + mnx * 0.6f, my + mny * 0.6f, _hot[4], 0.55f * markK);
                        mx0 = mx; my0 = my; hasPrev = true;
                    }
                }
            }

            // 收尾闪火：弧落处一簇亮点开合，不画放射星芒
            if (_done)
            {
                float g = _t - Sweep;
                if (g < 0.22f)
                {
                    ArcAt(1f, out float ex, out float ey, out _, out _, out _, out _);
                    float k = PxMath.OutBack(Math.Min(1f, g / 0.05f)) * (1f - g / 0.22f);
                    p.Px(ex, ey, _hot[0]);
                    p.Dot(ex - 1f, ey, _hot[1], k);
                    p.Dot(ex + 1f, ey, _hot[1], k);
                    p.Dot(ex, ey - 1f, _hot[1], k);
                    p.Dot(ex, ey + 1f, _hot[2], k);
                    p.Glow(ex, ey, 7f, _hot[2], 0.30f * k);
                }
            }

            _ps.Draw(p, "front");
        }
    }
}
