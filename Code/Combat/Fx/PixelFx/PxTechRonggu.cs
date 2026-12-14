using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔骨穿·Molten Pierce（px-tech-ronggu）：近单体穿甲破防。一点白热顺着直线捅进去，
    /// 命中端炸出熔蚀亮圈，目标甲片在接触处软化下塌；熔边不规则、带熔滴下淌。
    /// 时序：手侧凝热一点 → 白热尖沿直线捅到接触处（轴迹橙红收边）→
    /// 接触端熔蚀团化开：炭核 + 熔亮裂边 + 下坠熔滴，周围甲片棱角内塌 → 冷却成一摊焦痕。
    /// 不画圆形光斑、不画靶心、不画规则圆环、不画放射星芒。
    /// 造型全部自绘：炭痕走 PxCharBrush，烬屑火星走 PxEmberBrush，崩落碎块走粒子 Grit。
    /// 196×76、原点 (34,62)、0.75s 一次性、30fps、贴地。
    /// </summary>
    public sealed class PxTechRonggu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-ronggu", "熔骨穿·Molten Pierce",
            196, 76, 34, 62, 0.75f, 30, "ground");

        private const float Windup = 0.06f;   // 手侧凝热
        private const float Thrust = 0.10f;    // 直线捅出
        private const float Hit = Windup + Thrust;
        private const float MeltEnd = 0.55f;

        private sealed class Drip
        {
            public float Off, Len, Max, B0;
        }

        private readonly uint[] _hot;
        private readonly uint _char, _soot, _ember;
        private readonly uint[] _spark;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly List<Drip> _drips = new List<Drip>();
        private readonly float _hx, _hy, _tx, _ty;
        private float _t;
        private bool _struck;

        public PxTechRonggu() : this(null, 4) { }

        public PxTechRonggu(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.White, PxColor.Hex("#FFE8C0"), PxColor.Hex("#FFB05A"),
                PxColor.Hex("#FF7A2A"), PxColor.Hex("#C83E12"), PxColor.Hex("#8F2B10"),
                PxColor.Hex("#3A1008")
            };
            _hot = PxColor.Fit(pal, 7);
            _char = PxColor.Hex("#1E0D06");
            _soot = PxColor.Hex("#3E2118");
            _ember = PxColor.Hex("#B03A10");
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, _spark);

            _hx = 8f; _hy = -22f; _tx = 70f; _ty = -22f;

            // 接触端下坠的熔滴：位置错开，长短不一
            for (int i = 0; i < 4; i++)
            {
                _drips.Add(new Drip
                {
                    Off = -5.1f + i * 3.4f + _rng.Range(-0.8f, 0.8f),
                    Max = _rng.Range(4.0f, 6.0f),
                    Len = 0f,
                    B0 = Hit + 0.03f + i * 0.025f
                });
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            if (!_struck && _t >= Hit)
            {
                _struck = true;
                // 命中一击：向前扇出火星，几点余烬贴着接触端飘，碎块向外下塌
                for (int i = 0; i < 6; i++)
                {
                    float a = _rng.Range(-0.65f, 0.65f) + (_rng.Chance(0.25f) ? (float)Math.PI : 0f);
                    float sp = _rng.Range(140f, 300f);
                    _ps.Spawn(PxKind.Spark, _tx + _rng.Range(-3f, 3f), _ty + _rng.Range(-2f, 2f),
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 26f,
                        _rng.Range(0.10f, 0.22f));
                }
                for (int i = 0; i < 6; i++)
                {
                    _ps.Spawn(PxKind.Mote, _tx + _rng.Range(-5f, 4f), _ty + _rng.Range(-3f, 3f),
                        _rng.Range(-16f, 20f), -_rng.Range(8f, 26f),
                        _rng.Range(0.25f, 0.5f), _rng.Chance(0.5f) ? _hot[4] : _hot[3], 0.6f);
                }
                for (int i = 0; i < 5; i++)
                {
                    float a = _rng.Range(0.3f, (float)Math.PI - 0.3f);
                    float sp = _rng.Range(50f, 130f);
                    _ps.Spawn(PxKind.Grit, _tx + _rng.Range(-4f, 4f), _ty + _rng.Range(-2f, 2f),
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 40f,
                        _rng.Range(0.4f, 0.6f), _rng.Pick(new[] { _hot[2], _hot[3], _hot[4] }),
                        _rng.Chance(0.4f) ? 2f : 1.5f);
                }
            }

            // 熔滴长到极限后脱离坠落
            foreach (var d in _drips)
            {
                float age = _t - d.B0;
                if (age < 0f) continue;
                if (age < 0.28f) d.Len = d.Max * PxMath.OutCubic(age / 0.28f);
                else if (d.Len > 0.1f)
                {
                    d.Len = Math.Max(0f, d.Len - dt * 14f);
                    if (d.Len <= 0.1f)
                        _ps.Spawn(PxKind.Grit, _tx + d.Off, _ty + 4f,
                            _rng.Range(-12f, 12f), _rng.Range(20f, 50f),
                            _rng.Range(0.25f, 0.4f), _hot[4], 1.2f);
                }
            }
            _ps.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            // 手侧凝热：一点白热压在出手位置，随即被捅出
            if (_t < Windup + 0.04f)
            {
                float k = PxMath.Clamp(1f - _t / (Windup + 0.04f));
                p.Px(_hx, _hy, _hot[0]);
                p.Glow(_hx, _hy, 7f, _hot[3], 0.45f * k);
            }

            // 直线突刺：白热尖沿直线推进，轴迹橙红，命中后轴迹收回
            if (_t >= Windup && _t < Hit + 0.14f)
            {
                float u = PxMath.OutExpo(PxMath.Clamp((_t - Windup) / Thrust));
                float pull = PxMath.Smooth(Hit, Hit + 0.12f, _t);
                float tipX = _hx + (_tx - _hx) * u;
                float endX = _hx + (tipX - _hx) * (1f - pull);
                for (float x = _hx; x <= endX; x += 0.5f)
                {
                    float q = (x - _hx) / Math.Max(1f, endX - _hx);
                    float wob = 0.7f * (PxMath.Noise(x * 0.5f, 13) - 0.5f);
                    float y = _hy + wob;
                    uint col = q > 0.85f ? _hot[0] : q > 0.55f ? _hot[2] : q > 0.25f ? _hot[3] : _hot[4];
                    p.Dot(x, y, col, q < 0.12f ? q / 0.12f : 1f);
                    if (q > 0.55f) p.Dot(x, y + 1f, _hot[3], 0.6f);
                }
                if (u >= 1f) p.Px(_tx, _ty, _hot[0]);
            }

            // 接触端熔蚀团：不规则炭核 + 熔亮裂边，边缘随角度抖动
            float meltK = 1f - PxMath.Smooth(MeltEnd - 0.10f, MeltEnd, _t);
            if (_struck && meltK > 0f)
            {
                float bloom = PxMath.OutBack(PxMath.Clamp((_t - Hit) / 0.05f), 2.2f);
                float rx = 8.5f * bloom, ry = 6.0f * bloom;
                if (rx > 1f)
                {
                    p.Shade(_tx - rx - 2f, _ty - ry - 2f, _tx + rx + 2f, _ty + ry + 2f, (x, y, o) =>
                    {
                        float dx = (x - _tx) / rx, dy = (y - _ty) / ry;
                        float ang = (float)Math.Atan2(dy, dx);
                        float edge = 1f + 0.22f * (PxMath.Noise(ang * 2.3f + 3.1f, 61) - 0.5f) * 2f;
                        float d = (float)Math.Sqrt(dx * dx + dy * dy);
                        if (d > edge) return;
                        float inner = 1f - d / edge;
                        float n = PxMath.Noise(x * 0.30f + 7, (int)(y * 0.34f + 19));
                        // 熔亮裂斑：上缘与前侧更亮，读成被烧软外翻的甲边
                        bool rim = inner < 0.38f && dy < 0.30f;
                        uint c;
                        if (rim) c = n > 0.45f ? _hot[2] : _hot[3];
                        else if (inner < 0.14f) c = _soot;
                        else if (n > 0.52f) c = inner > 0.45f ? _hot[1] : _hot[2];
                        else if (n > 0.32f) c = _hot[4];
                        else c = PxColor.Mix(_char, _hot[5], 0.5f);
                        o.C = c;
                        o.A = meltK;
                    });

                    // 熔团内的灼裂细缝：几道熔红裂纹从接触点向外撕开
                    PxCharBrush.Cracks(p, _tx, _ty, rx * 0.8f, ry * 0.8f, 317, _hot[3], 3, meltK * 0.8f);

                    // 周围甲片棱角内塌：三块暗甲片贴着熔团边缘，朝熔团一边下塌、留一条熔亮缝
                    DrawChunk(p, new[]
                    {
                        new[] { _tx - 10f, _ty - 1.5f }, new[] { _tx - 4.5f, _ty - 3.5f },
                        new[] { _tx - 3.5f, _ty + 3.0f }, new[] { _tx - 7.5f, _ty + 3.5f }
                    }, _hot[3]);
                    DrawChunk(p, new[]
                    {
                        new[] { _tx + 5f, _ty - 2.5f }, new[] { _tx + 10.5f, _ty - 1f },
                        new[] { _tx + 8.5f, _ty + 3.5f }, new[] { _tx + 4f, _ty + 2.5f }
                    }, _hot[4]);
                    DrawChunk(p, new[]
                    {
                        new[] { _tx - 3f, _ty - 5f }, new[] { _tx + 3.5f, _ty - 5f },
                        new[] { _tx + 2.5f, _ty - 1.5f }, new[] { _tx - 2.5f, _ty - 1.5f }
                    }, _hot[4]);

                    // 下坠熔滴：竖条熔浆，头亮尾暗，滴头一颗亮红火珠、旁侧带小液珠
                    foreach (var d in _drips)
                    {
                        if (d.Len < 0.4f) continue;
                        float dx0 = _tx + d.Off;
                        for (float dd = 0f; dd <= d.Len; dd += 0.5f)
                        {
                            float q = dd / d.Len;
                            p.Dot(dx0, _ty + 3f + dd, q < 0.3f ? _hot[2] : q < 0.65f ? _hot[4] : _hot[5], meltK * (1f - q * 0.25f));
                        }
                        p.Dot(dx0, _ty + 3f + d.Len, _hot[3], meltK);
                        p.Dot(dx0, _ty + 3f + d.Len - 0.5f, _hot[1], meltK * 0.8f);
                        if (PxMath.Noise(d.Off * 7f, 53) > 0.5f)
                            p.Dot(dx0 + 0.6f, _ty + 3f + d.Len * 0.6f, _hot[4], meltK * 0.7f);
                    }

                    p.Glow(_tx, _ty, 8f, _hot[3], 0.22f * meltK);
                }
            }

            // 收尾：接触端留一摊焦痕，余热暗红慢慢退掉
            if (_struck)
            {
                float heat = PxMath.Clamp(1f - (_t - Hit) / 0.5f);
                PxCharBrush.Patch(p, _tx, _ty, 9f, 3.2f, 211, _soot, _char, _ember, heat);
            }

            _ps.Draw(p);
        }

        /// <summary>一块内塌的暗甲片：棱角多边形填暗褐色，内侧一条熔亮缝。</summary>
        private void DrawChunk(PxPainter p, float[][] pts, uint seam)
        {
            p.Poly(pts, _char, 0.95f);
            for (int i = 0; i < pts.Length; i++)
            {
                var a = pts[i]; var b = pts[(i + 1) % pts.Length];
                p.Line(a[0], a[1], b[0], b[1], PxColor.Mix(_soot, _char, 0.5f), 0.8f);
            }
            // 朝熔团的缝：内侧两条边各留一条暖线，读出甲片被烧软外翻
            p.Line(pts[1][0], pts[1][1], pts[2][0], pts[2][1], seam, 0.7f);
            p.Line(pts[0][0], pts[0][1], pts[1][0], pts[1][1], seam, 0.45f);
        }
    }
}
