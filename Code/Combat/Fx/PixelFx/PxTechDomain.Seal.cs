using System;

namespace Code.Combat.Fx.PixelFx
{
    // PxTechDomain.cs 的分册（partial）：小篆环带/悬空箴言/弧长表/旋升余烬
    internal static partial class DomainField
    {
        internal sealed partial class DomainFx
        {
            /// <summary>环带字位椭圆的弧长表：_arcU[j] = θ=j·TAU/ArcSteps 处的归一化累积弧长（0..1）。</summary>
            private void BuildArcTable()
            {
                float rx = _s.RingRx - 12f;
                float ry = _s.RingRy - 9f;
                float acc = 0f, lx = rx, ly = 0f;
                _arcU[0] = 0f;
                for (int j = 1; j <= ArcSteps; j++)
                {
                    float th = PxMath.TAU * j / ArcSteps;
                    float x = (float)Math.Cos(th) * rx;
                    float y = (float)Math.Sin(th) * ry;
                    float dx = x - lx, dy = y - ly;
                    acc += (float)Math.Sqrt(dx * dx + dy * dy);
                    _arcU[j] = acc;
                    lx = x; ly = y;
                }
                if (acc > 0f) for (int j = 0; j <= ArcSteps; j++) _arcU[j] /= acc;
            }

            /// <summary>归一化弧长 u∈[0,1) → 椭圆参数角 θ（二分查表 + 段内线性）。</summary>
            private float AngleAtArc(float pU)
            {
                float u = pU - (float)Math.Floor(pU);
                int lo = 0, hi = ArcSteps;
                while (hi - lo > 1)
                {
                    int mid = (lo + hi) >> 1;
                    if (_arcU[mid] <= u) lo = mid; else hi = mid;
                }
                float span = _arcU[hi] - _arcU[lo];
                float f = span > 1e-6f ? (u - _arcU[lo]) / span : 0f;
                return PxMath.TAU * (lo + f) / ArcSteps;
            }

            /// <summary>环带 18 字位：小篆沿环带绕盘走（整段恰好一周），远侧暗一档、近侧亮一档，按深度远→近叠压。</summary>
            private void SealBand(PxPainter p)
            {
                if (_sealIdx == null || _sealIdx.Length == 0) return;
                float appear = PxMath.Seg(_t, (0.56f + _s.SealLag) * _D, (0.74f + _s.SealLag) * _D);
                float vanish = 1f - PxMath.Seg(_t, 0.92f * _D, _D);
                float k = appear * vanish;
                if (k <= 0f) return;

                float rot = _t / _D;
                float rx = _s.RingRx - 12f;
                float ry = _s.RingRy - 9f;
                for (int i = 0; i < BandSlots; i++)
                {
                    float ang = AngleAtArc(rot + i / (float)BandSlots);
                    _order[i] = i;
                    _depthTmp[i] = (float)Math.Sin(ang);
                    _fxTmp[i] = CX + (float)Math.Cos(ang) * rx;
                    _fyTmp[i] = CY + (float)Math.Sin(ang) * ry;
                }
                SortByDepth(BandSlots);
                for (int j = 0; j < BandSlots; j++)
                {
                    int i = _order[j];
                    bool near = _depthTmp[i] > 0f;
                    uint col = near ? _s.Hot[1] : _s.Hot[2];
                    int glyph = _sealIdx[i % _sealIdx.Length];
                    PxSealGlyphs.Draw(p, glyph, false, _fxTmp[i], _fyTmp[i], col, k);
                }
            }

            /// <summary>盘内箴言：两句 4 字各自在盘面上空环绕 + 上下飘荡。</summary>
            private void SealFloaters(PxPainter p)
            {
                if (_floaters == null || _floaters.Length == 0) return;
                float appear = PxMath.Seg(_t, (0.46f + _s.SealLag) * _D, (0.66f + _s.SealLag) * _D);
                float vanish = 1f - PxMath.Seg(_t, 0.92f * _D, _D);
                float k = appear * vanish;
                if (k <= 0f) return;

                int n = _floaters.Length;
                float tt = _t / _D;
                for (int i = 0; i < n; i++)
                {
                    Floater f = _floaters[i];
                    float ang = f.A0 + PxMath.TAU * f.Turns * tt;
                    float rr = f.Orbit + f.OrbitAmp * (float)Math.Sin(PxMath.TAU * tt + f.OrbitPh);
                    float h = f.Rise + f.RiseAmp * (float)Math.Sin(PxMath.TAU * f.RiseRate * tt + f.Ph);
                    _order[i] = i;
                    _depthTmp[i] = (float)Math.Sin(ang);
                    _fxTmp[i] = CX + (float)Math.Cos(ang) * _s.Rx * rr;
                    _fyTmp[i] = CY + (float)Math.Sin(ang) * _s.Ry * rr - h;
                }
                SortByDepth(n);
                for (int j = 0; j < n; j++)
                {
                    int i = _order[j];
                    Floater f = _floaters[i];
                    bool near = _depthTmp[i] > 0f;
                    uint col = near ? _s.Hot[0] : _s.Hot[1];
                    p.Glow(_fxTmp[i], _fyTmp[i], near ? 12f : 9f, near ? _warm : _ember, (near ? 0.20f : 0.12f) * k);
                    PxSealGlyphs.Draw(p, f.Glyph, near, _fxTmp[i], _fyTmp[i], col, k);
                }
            }

            /// <summary>按 _depthTmp 升序排 _order[0..n)：远的先画，近的后画压在上面。</summary>
            private void SortByDepth(int pCount)
            {
                for (int a = 1; a < pCount; a++)
                {
                    int cur = _order[a];
                    int b = a - 1;
                    while (b >= 0 && _depthTmp[_order[b]] > _depthTmp[cur])
                    {
                        _order[b + 1] = _order[b];
                        b--;
                    }
                    _order[b + 1] = cur;
                }
            }

            /// <summary>旋升余烬：抛物线先升后落；inward 向内收、outward 向外推。</summary>
            private void RiseEmbers(PxPainter p, float t, float kScale, float kGate, bool inward = false, bool outward = false)
            {
                foreach (Rise rs in _risers)
                {
                    float period = 0.95f + 0.5f * PxStick.H(_s.Seed, (int)(rs.Phase * 90), 9);
                    float life = PxMath.Fract(t / period + rs.Phase);
                    float up = (float)Math.Sin(Math.PI * life);
                    if (up < 0.06f) continue;
                    float ang = rs.Ang + rs.Drift * life * 2f;
                    float rr = rs.Rr;
                    if (inward) rr *= (1f - 0.4f * life);
                    if (outward) rr *= (1f + 0.35f * life);
                    float x = CX + (float)Math.Cos(ang) * rr * _s.Rx;
                    float y = CY - _s.EmberRise * up * (0.7f + 0.3f * rs.Rr);
                    PxEmberBrush.Ember(p, x, y, up * kGate, rs.Size, _s.Spark, _s.Wind);
                }
            }
        }
    }
}
