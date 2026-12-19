using System;

namespace Code.Combat.Fx.PixelFx
{
    // PxTechDomain.cs 的分册（partial）：盘内九种火态（RimLick/InwardFeed/WindSweep/MoltenCrack/OutWave/Heartbeat/SkyRain/AshFlicker/Shell）+ 域壁/穹顶/天焚雨幕
    internal static partial class DomainField
    {
        internal sealed partial class DomainFx
        {
            // =================== 盘内火态（背景：贴地/低位部分） ===================

            private void DrawInnerBack(PxPainter p, float t, float inK)
            {
                switch (_s.Mode)
                {
                    case InnerMode.WindSweep: WindDust(p, t, inK); break;
                    case InnerMode.Heartbeat: HeartBeatRings(p, t, inK); break;
                    case InnerMode.MoltenCrack: MoltenLines(p, t, inK); break;
                }
            }

            // =================== 前层：域壁 + 盘内火态 + 小篆 + 呼吸 ===================

            public void Draw(PxPainter p)
            {
                float t = _t;
                float live = Live();
                float inK = PxMath.Seg(t, _tIn0, _tIn1) * live;

                // 天焚独特起手：天幕撕缝 + 垂火雨（落地炸面）
                if (_s.Mode == InnerMode.SkyRain) Rain(p, t);

                // 域壁升起合拢（壳域走穹顶）
                DrawWall(p, t, live);

                // 盘内火态（前层火舌部分）
                if (inK > 0.01f) DrawInnerFront(p, t, inK);

                // 小篆：环带 18 字位绕盘走 + 盘内两句箴言悬空游移
                SealBand(p);
                SealFloaters(p);

                // 存续期呼吸：盘心暗红一明一暗（壳域是柔光脉动）
                if (inK > 0f)
                {
                    float breath = 0.5f + 0.5f * (float)Math.Sin(PxStick.Tau * _s.BreathRate * t);
                    p.Glow(CX, CY, _s.Rx * 0.5f, _ember, 0.14f * breath * inK);
                }
            }

            /// <summary>域壁：沿外环一圈竖起的火帘（扫过一圈升起、OutBack 过冲回稳）；壳域走金白穹顶合拢。</summary>
            private void DrawWall(PxPainter p, float t, float live)
            {
                if (t < _tWall0) return;
                float rise = PxMath.Seg(t, _tWall0, _tWall1);
                float late = 1f - PxMath.Seg(t, _tEnd0, _tEnd0 + 0.055f * _D);   // 收域时壁塌下
                float k = live * late;
                if (k <= 0.01f) return;

                if (_s.Mode == InnerMode.Shell) { DrawDome(p, t, rise, k); return; }

                const int N = 84;
                float hBase = 14f + _s.FlameH * 1.45f;
                if (_s.Mode == InnerMode.Heartbeat) hBase += 5f;
                if (_s.Mode == InnerMode.WindSweep) hBase *= 0.72f;
                float rx = _s.RingRx, ry = _s.RingRy;
                int frame = (int)(t * 12f);
                float prevTopX = 0f, prevTopY = 0f;
                bool prevOn = false;
                for (int i = 0; i <= N; i++)
                {
                    int ii = i % N;
                    float ang = PxStick.Tau * ii / N;
                    if (AngleDist(ang, GapAngle) < GapRad) { prevOn = false; continue; }
                    // 绕圈扫过：从缺口对侧起，先后错开半圈
                    float frac = (float)((ang - GapAngle) / PxStick.Tau);
                    frac -= (float)Math.Floor(frac);
                    float q = PxMath.Seg(rise, 0.50f * frac, 0.45f + 0.50f * frac);
                    if (q <= 0f) { prevOn = false; continue; }
                    float h = hBase * PxStick.EaseT(PxStick.Ease.OutBack, q) * k;
                    float flick = 0.62f + 0.38f * PxStick.H(_s.Seed + 17, ii, frame);
                    h *= flick;
                    int segn = (int)h;
                    if (segn < 2) { prevOn = false; continue; }
                    float x0 = CX + (float)Math.Cos(ang) * rx;
                    float y0 = CY + (float)Math.Sin(ang) * ry;
                    float lean = _s.Mode == InnerMode.WindSweep ? _s.Wind * 0.30f : 0.10f * (float)Math.Cos(ang);
                    for (int j = 0; j < segn; j++)
                    {
                        float uu = j / Math.Max(1f, h);
                        float wob = PxMath.Noise(t * 4f + j * 0.5f, _s.Seed + ii) * 0.9f * uu;
                        uint col = uu < 0.35f ? _s.Hot[4] : uu < 0.72f ? _s.Hot[3] : uu < 0.90f ? _s.Hot[2] : _hotCol;
                        p.Dot(x0 + lean * j + wob, y0 - j, col, (0.85f - 0.45f * uu) * k);
                    }
                    // 壁顶亮头（过冲时最亮）
                    float wobT = PxMath.Noise(t * 4f + segn * 0.5f, _s.Seed + ii) * 0.9f;
                    float tx = x0 + lean * segn + wobT, ty = y0 - segn;
                    p.Dot(tx, ty, _hotCol, 0.85f * k * Math.Min(1f, q));
                    // 壁顶火线：相邻两列壁顶连成一道起伏的帘沿
                    if (prevOn)
                    {
                        for (int m = 1; m <= 2; m++)
                        {
                            float mm = m / 3f;
                            p.Dot(PxMath.Lerp(prevTopX, tx, mm), PxMath.Lerp(prevTopY, ty, mm), _s.Hot[2], 0.55f * k);
                        }
                    }
                    // 壁脚亮弧：贴外环一圈把火帘的根连成一道边
                    p.Dot(x0, y0, _hotCol, 0.55f * k);
                    prevOn = true; prevTopX = tx; prevTopY = ty;
                }
            }

            /// <summary>归位·金白穹顶：两支亮笔头自地左右两侧向上合拢，合拢顿点在顶（一点白闪 + 冲击环）。</summary>
            private void DrawDome(PxPainter p, float t, float rise, float live)
            {
                float sweep = PxStick.EaseT(PxStick.Ease.InOut, rise);
                float rx = _s.RingRx, ry = DomeH;
                // 左臂自左基脚(PI)沿上半圈经顶(1.5PI)行进；右臂自右基脚(0)向上到顶(-0.5PI)
                float aTop = -0.5f * PxMath.PI;
                float aL = PxMath.PI + 0.5f * PxMath.PI * sweep;
                float aR = aTop * sweep;
                float breath = 0.5f + 0.5f * (float)Math.Sin(PxStick.Tau * _s.BreathRate * t);
                float a = (0.72f + 0.28f * breath) * live;

                DrawDomeArm(p, rx, ry, PxMath.PI, aL, a, 1);
                DrawDomeArm(p, rx, ry, 0f, aR, a, -1);

                // 合拢后：罩壳三道纬线（水平弧）随呼吸微胀，撑出"罩"的体积
                if (sweep >= 0.98f)
                {
                    float grow = 1f + 0.03f * breath;
                    for (int lat = 1; lat <= 3; lat++)
                    {
                        float u = lat / 4f;
                        float y = CY - ry * u;
                        float hw = rx * (float)Math.Sqrt(Math.Max(0.02f, 1f - u * u)) * grow;
                        int n = Math.Max(8, (int)(hw * 2f));
                        for (int i = 0; i <= n; i++)
                        {
                            float ux = (i / (float)n) * 2f - 1f;
                            uint col = lat == 2 ? _s.Hot[1] : _s.Hot[3];
                            p.Dot(CX + ux * hw, y, col, (lat == 2 ? 0.62f : 0.45f) * a);
                        }
                    }
                }

                // 顶合拢顿点
                float slam = PxStick.Hit(t, _tSlam, 0.033f, 0.18f);
                if (slam > 0.02f && sweep >= 1f)
                {
                    p.Dot(CX, CY - ry, _s.Hot[0], Math.Min(1f, slam));
                    p.Glow(CX, CY - ry, 8f + 6f * slam, _hotCol, 0.55f * slam);
                    PxStick.Ring(p, CX, CY, _s.RingRx * (1f + 0.10f * (1f - slam)), _s.RingRy * (1f + 0.10f * (1f - slam)),
                        1.8f, _hotCol, 0.60f * slam, 0f, 0f, 0);
                }
                // 穹顶内三条经线（淡），撑出罩的体积
                if (sweep > 0.5f)
                {
                    float kk = (sweep - 0.5f) * 2f * a * 0.55f;
                    for (int m = -1; m <= 1; m++)
                    {
                        float ox = m * rx * 0.45f;
                        float orx = rx * (float)Math.Sqrt(Math.Max(0.05f, 1f - 0.45f * 0.45f * m * m));
                        for (int i = 0; i <= 48; i++)
                        {
                            float ang = PxMath.PI + PxMath.PI * i / 48f;
                            p.Dot(CX + ox + (float)Math.Cos(ang) * orx * 0.55f, CY + (float)Math.Sin(ang) * ry,
                                _s.Hot[3], kk);
                        }
                    }
                }
            }

            private void DrawDomeArm(PxPainter p, float rx, float ry, float a0, float a1, float alpha, int dir)
            {
                float span = a1 - a0;
                if (Math.Abs(span) < 0.01f) return;
                int n = Math.Max(2, (int)(Math.Abs(span) * rx * 0.8f));
                for (int i = 0; i <= n; i++)
                {
                    float uu = i / (float)n;
                    float ang = a0 + span * uu;
                    float k = 0.30f + 0.70f * Math.Min(1f, uu / 0.30f);
                    uint col = uu > 0.86f ? _s.Hot[1] : _s.Hot[3];
                    float cx = (float)Math.Cos(ang), sy = (float)Math.Sin(ang);
                    p.Dot(CX + cx * rx, CY + sy * ry, col, k * alpha);
                    p.Dot(CX + cx * (rx - 2f), CY + sy * (ry - 2f), _s.Hot[4], 0.55f * k * alpha);
                    p.Dot(CX + cx * (rx - 4f), CY + sy * (ry - 4f), _s.Hot[5], 0.35f * k * alpha);
                }
                if (Math.Abs(a1) > 0.02f && Math.Abs(span) < 0.5f * PxMath.PI - 0.02f)
                {
                    float hx = CX + (float)Math.Cos(a1) * rx, hy = CY + (float)Math.Sin(a1) * ry;
                    p.Dot(hx, hy, _s.Hot[0], alpha);
                    p.Glow(hx, hy, 5f, _hotCol, 0.5f * alpha);
                    for (int k = 1; k <= 2; k++)
                    {
                        float aa = a1 - dir * 0.07f * k;
                        p.Dot(CX + (float)Math.Cos(aa) * rx, CY + (float)Math.Sin(aa) * ry, _hotCol,
                            (0.5f - 0.16f * k) * alpha);
                    }
                }
            }

            // =================== 盘内火态（前层：火舌/熔线/心跳环等） ===================

            private void DrawInnerFront(PxPainter p, float t, float inK)
            {
                switch (_s.Mode)
                {
                    case InnerMode.RimLick: RimLick(p, t, inK); break;
                    case InnerMode.InwardFeed: InwardFeed(p, t, inK); break;
                    case InnerMode.WindSweep: WindSweep(p, t, inK); break;
                    case InnerMode.MoltenCrack: break;                       // 熔线在背层画
                    case InnerMode.OutWave: OutWave(p, t, inK); break;
                    case InnerMode.Heartbeat: Heartbeat(p, t, inK); break;
                    case InnerMode.SkyRain: RainEmber(p, t, inK); break;
                    case InnerMode.AshFlicker: AshFlicker(p, t, inK); break;
                    case InnerMode.Shell: Shell(p, t, inK); break;
                }
            }

            /// <summary>留温：边沿贴地小火舌一圈圈舔着盘边，盘内只有低矮余温斑。</summary>
            private void RimLick(PxPainter p, float t, float k0)
            {
                float chase = PxStick.Tau * 0.12f * t;
                foreach (Tongue tg in _tongues)
                {
                    float flick = 0.5f + 0.5f * (float)Math.Sin(PxStick.Tau * (1.5f * t + tg.Phase));
                    float h = _s.FlameH * 0.7f * (0.35f + 0.65f * flick) * k0;
                    if (h < 1.6f) continue;
                    DiskPoint(tg.Ang + chase, 0.92f, out float x, out float y);
                    PxFlameBrush.Tongue(p, x, y, h, 1.5f, tg.Lean * 0.4f, _s.Seed + (int)(tg.Phase * 900), t, _s.Hot, 0.4f);
                }
                PxStick.Ring(p, CX, CY, _s.Rx * 0.90f, _s.Ry * 0.90f, 1.2f, _s.Hot[3], 0.35f * k0, 0.16f, chase, 0);
                RiseEmbers(p, t, k0, 0.5f);
            }

            /// <summary>续薪：火苗一簇簇上抬，越靠里越旺，余烬有向内补偿流。</summary>
            private void InwardFeed(PxPainter p, float t, float k0)
            {
                foreach (Tongue tg in _tongues)
                {
                    float flick = 0.5f + 0.5f * (float)Math.Sin(PxStick.Tau * (1.7f * t + tg.Phase));
                    float h = _s.FlameH * (1.25f - 0.7f * tg.Rr) * (0.45f + 0.55f * flick) * k0;
                    if (h < 1.6f) continue;
                    DiskPoint(tg.Ang, tg.Rr, out float x, out float y);
                    PxFlameBrush.Tongue(p, x, y, h, 1.6f, tg.Lean, _s.Seed + (int)(tg.Phase * 900), t, _s.Hot, 0.6f);
                }
                RiseEmbers(p, t, k0, 1f, inward: true);
            }

            /// <summary>焦风：火全贴地矮伏吹向一侧，尘与烬屑横向抽走。</summary>
            private void WindSweep(PxPainter p, float t, float k0)
            {
                foreach (Tongue tg in _tongues)
                {
                    float flick = 0.5f + 0.5f * (float)Math.Sin(PxStick.Tau * (1.9f * t + tg.Phase));
                    float h = _s.FlameH * 0.65f * (0.3f + 0.5f * flick) * k0;
                    if (h < 1.4f) continue;
                    DiskPoint(tg.Ang, tg.Rr, out float x, out float y);
                    PxFlameBrush.Tongue(p, x, y, h, 1.4f, _s.Wind, _s.Seed + (int)(tg.Phase * 900), t, _s.Hot, 0.4f);
                }
                // 风线：贴地盘面几道横向被抽走的短流线
                for (int i = 0; i < 5; i++)
                {
                    float ph = PxStick.H(_s.Seed, i, 31);
                    float yy = CY - _s.Ry * 0.5f + _s.Ry * 1.1f * ph;
                    float xx = -_s.Rx * 0.9f + PxMath.Fract(t * (0.7f + 0.4f * ph) + ph) * _s.Rx * 1.8f;
                    float len = 8f + 10f * PxStick.H(_s.Seed, i, 32);
                    p.Line(xx, yy, xx - len, yy + 0.5f, _s.Hot[3], 0.55f * k0);
                }
            }

            /// <summary>焦风背层：尘与烬屑被横抽（带轻微上浮）。</summary>
            private void WindDust(PxPainter p, float t, float k0)
            {
                foreach (Rise rs in _risers)
                {
                    float period = 1.0f + 0.4f * PxStick.H(_s.Seed, (int)(rs.Phase * 90), 9);
                    float life = PxMath.Fract(t / period + rs.Phase);
                    float x = CX + (float)Math.Cos(rs.Ang) * rs.Rr * _s.Rx + _s.Wind * 22f * life;
                    float y = CY + (float)Math.Sin(rs.Ang) * rs.Rr * _s.Ry - 2f * life;
                    float k = (1f - life) * k0;
                    if (k < 0.06f) continue;
                    PxEmberBrush.Ember(p, x, y, k, rs.Size, _s.Spark, _s.Wind);
                }
            }

            /// <summary>熔窟：裂隙里渗出流动发亮熔线（不是火苗），沿裂纹走向缓慢涌光。</summary>
            private void MoltenLines(PxPainter p, float t, float k0)
            {
                foreach (Crack ck in _cracks)
                {
                    int steps = 8;
                    float px = CX, py = CY;
                    for (int ss = 1; ss <= steps; ss++)
                    {
                        float uu = ss / (float)steps * ck.Len;
                        float wob = (PxMath.Noise(uu * 6f + ck.Seed, ck.Seed) - 0.5f) * 2.2f;
                        float nx = CX + (float)Math.Cos(ck.Ang) * _s.Rx * uu + (float)Math.Cos(ck.Ang + 1.57f) * wob;
                        float ny = CY + (float)Math.Sin(ck.Ang) * _s.Ry * uu * 1.5f + (float)Math.Sin(ck.Ang + 1.57f) * wob * 0.5f;
                        float flow = 0.5f + 0.5f * (float)Math.Sin(PxStick.Tau * (1.4f * t) - uu * 5f + ck.Seed);
                        uint c = flow > 0.6f ? _hotCol : _warm;
                        p.Line(px, py, nx, ny, c, (0.45f + 0.55f * flow) * k0);
                        if (flow > 0.50f) p.Dot((px + nx) * 0.5f, (py + ny) * 0.5f, _hotCol, 0.85f * k0);
                        px = nx; py = ny;
                    }
                    float pool = 0.5f + 0.5f * (float)Math.Sin(PxStick.Tau * 1.2f * t + ck.Seed);
                    DiskPoint(ck.Ang, 0.55f, out float qx, out float qy);
                    p.Dot(qx, qy, _hotCol, 0.5f * pool * k0);
                }
            }

            /// <summary>原火：火墙沿边立起，火头一浪接一浪往外压，整盘同烧。</summary>
            private void OutWave(PxPainter p, float t, float k0)
            {
                foreach (Tongue tg in _tongues)
                {
                    float wave = 0.6f + 0.4f * (float)Math.Sin(PxStick.Tau * (1.2f * t) - tg.Rr * 6f);
                    float flick = 0.5f + 0.5f * (float)Math.Sin(PxStick.Tau * (2.0f * t + tg.Phase));
                    float h = _s.FlameH * wave * (0.5f + 0.5f * flick) * k0;
                    if (h < 1.6f) continue;
                    DiskPoint(tg.Ang, 0.88f, out float x, out float y);
                    PxFlameBrush.Tongue(p, x, y, h, 1.8f, tg.Lean, _s.Seed + (int)(tg.Phase * 900), t, _s.Hot, 0.8f);
                }
                // 火头一浪接一浪往外压：每 0.62s 推出一圈亮弧
                for (int k = 0; k < 2; k++)
                {
                    float cyc = PxMath.Fract(t / 0.62f + k * 0.5f);
                    float rr = 0.16f + 0.84f * PxMath.OutQuad(cyc);
                    float aa = (1f - cyc) * 0.7f * k0;
                    if (aa > 0.03f)
                        PxStick.Ring(p, CX, CY, _s.Rx * rr, _s.Ry * rr, 2.0f, k == 0 ? _hotCol : _s.Hot[3], aa, 0.10f, t * 2f, 0);
                }
                RiseEmbers(p, t, k0, 1f, outward: true);
            }

            /// <summary>心炉：深红火收在盘心，一胀一缩像心跳，火簇往中间聚，边上零星。</summary>
            private void Heartbeat(PxPainter p, float t, float k0)
            {
                float beat = 0.72f + 0.28f * (float)Math.Max(0f, Math.Sin(PxStick.Tau * _s.HeartRate * t));
                foreach (Tongue tg in _tongues)
                {
                    if (tg.Rr > 0.6f) continue;
                    float flick = 0.5f + 0.5f * (float)Math.Sin(PxStick.Tau * (1.6f * t + tg.Phase));
                    float h = _s.FlameH * beat * (1.15f - 0.7f * tg.Rr) * (0.5f + 0.5f * flick) * k0;
                    if (h < 1.6f) continue;
                    DiskPoint(tg.Ang, tg.Rr, out float x, out float y);
                    PxFlameBrush.Tongue(p, x, y, h, 1.7f, tg.Lean * 0.3f, _s.Seed + (int)(tg.Phase * 900), t, _s.Hot, 0.7f);
                }
                p.Glow(CX, CY, _s.Rx * 0.42f * beat, _s.Hot[3], 0.30f * beat * k0);
                p.Dot(CX, CY, _hotCol, 0.85f * beat * k0);
                RiseEmbers(p, t, k0, 0.4f);
            }

            /// <summary>心炉背层：每跳一拍，盘心向外推一圈脉冲环（胀）再消散（缩）。</summary>
            private void HeartBeatRings(PxPainter p, float t, float k0)
            {
                float hr = Math.Max(0.2f, _s.HeartRate);
                for (int k = 0; k < 2; k++)
                {
                    float cyc = PxMath.Fract(hr * t - k * 0.5f);
                    float rx = _s.Rx * (0.10f + 0.82f * PxMath.OutQuad(cyc));
                    float a = (1f - cyc) * (1f - cyc) * 0.75f * k0;
                    if (a < 0.03f) continue;
                    PxStick.Ring(p, CX, CY, rx, rx * (_s.Ry / _s.Rx), 2.4f - 1.4f * cyc,
                        k == 0 ? _hotCol : _s.Hot[3], a, 0f, 0f, 0);
                }
            }

            /// <summary>天焚落地后：盘边 moderate 火舌 + 旋升余烬。</summary>
            private void RainEmber(PxPainter p, float t, float k0)
            {
                foreach (Tongue tg in _tongues)
                {
                    float flick = 0.5f + 0.5f * (float)Math.Sin(PxStick.Tau * (1.8f * t + tg.Phase));
                    float h = _s.FlameH * (0.4f + 0.6f * flick) * k0;
                    if (h < 1.6f) continue;
                    DiskPoint(tg.Ang, tg.Rr, out float x, out float y);
                    PxFlameBrush.Tongue(p, x, y, h, 1.6f, tg.Lean, _s.Seed + (int)(tg.Phase * 900), t, _s.Hot, 0.6f);
                }
                RiseEmbers(p, t, k0, 0.9f);
            }

            /// <summary>不熄：灰冷盘面，一簇簇熄下去又从灰里冒回，明灭反复。</summary>
            private void AshFlicker(PxPainter p, float t, float k0)
            {
                foreach (Tongue tg in _tongues)
                {
                    float cycle = PxMath.Fract(t * 0.55f + tg.Phase);
                    bool lit = cycle < 0.52f;
                    float flick = 0.5f + 0.5f * (float)Math.Sin(PxStick.Tau * (2.2f * t + tg.Phase));
                    DiskPoint(tg.Ang, tg.Rr, out float x, out float y);
                    if (lit)
                    {
                        float h = _s.FlameH * 1.05f * (0.45f + 0.55f * flick) * k0;
                        if (h >= 1.6f)
                            PxFlameBrush.Tongue(p, x, y, h, 1.4f, tg.Lean * 0.3f, _s.Seed + (int)(tg.Phase * 900), t, _s.Hot, 0.5f);
                    }
                    else
                    {
                        p.Dot(x, y, _s.Hot[5], 0.5f * k0);
                        p.Dot(x + 1f, y, _s.Hot[4], 0.35f * k0);
                    }
                }
                RiseEmbers(p, t, k0 * 0.6f, 0.5f);
            }

            /// <summary>归位：金白盘亮而不烫，无火舌无爆点，贴一层薄壳护住。</summary>
            private void Shell(PxPainter p, float t, float k0)
            {
                float rf = 0.82f + 0.18f * PxStick.EaseT(PxStick.Ease.OutBack, PxMath.Seg(t, _tWall0, _tWall1));
                float shellRx = (_s.RingRx - 16f) * rf;
                float shellRy = (_s.RingRy - 12f) * rf;
                const int N = 160;
                for (int i = 0; i < N; i++)
                {
                    float a = PxStick.Tau * i / N;
                    if (AngleDist(a, GapAngle) < GapRad) continue;
                    p.Dot(CX + (float)Math.Cos(a) * shellRx, CY + (float)Math.Sin(a) * shellRy, _hotCol, 0.55f * k0);
                }
                // 盘面柔光：亮而不烫，没有爆点
                p.Glow(CX, CY, _s.Rx * 0.6f, _warm, 0.20f * k0);
                // 壳面巡逻亮斑：一道柔弧沿壳绕圈
                float chase = PxStick.Tau * _s.ChaseSpeed * t;
                ArcSeg(p, shellRx, shellRy, chase, 0.40f, _s.Hot[0], 0.55f * k0, 1f);
            }

            /// <summary>天焚雨幕：天幕先撕一条锯齿亮缝（0.05D–0.20D），火雨 9 道自缝垂落，落地炸小圈。</summary>
            private void Rain(PxPainter p, float t)
            {
                float D = _D;
                float tear0 = 0.045f * D, tear1 = 0.20f * D, land1 = 0.42f * D;
                float tear = PxStick.EaseT(PxStick.Ease.Snap, PxMath.Seg(t, tear0, tear1));
                float tearFade = 1f - PxMath.Seg(t, land1, land1 + 0.16f * D);
                if (tear <= 0f || tearFade <= 0.01f) return;

                // 天幕裂线：横向锯齿缝，从中间向两侧撕开
                float top = -126f;
                int half = (int)(46f * tear);
                for (int x = -half; x <= half; x++)
                {
                    float wob = PxMath.Noise(x * 0.16f, _s.Seed) * 3.5f;
                    float yy = top + wob + Math.Abs(x) * 0.10f;
                    uint c = Math.Abs(x) < half - 5 ? _s.Hot[1] : _s.Hot[0];
                    p.Dot(CX + x, yy, c, 0.95f * tearFade);
                    p.Dot(CX + x, yy + 1f, _s.Hot[3], 0.6f * tearFade);
                }
                // 裂缝上沿一点白闪
                float flash = PxStick.Hit(t, tear0 + 0.06f * D, 0.033f, 0.12f);
                if (flash > 0.02f) p.Glow(CX, top, 12f, _s.Hot[1], 0.5f * flash * tearFade);

                // 火雨：9 道细长火线自缝垂落，落地溅小圈
                const int N = 9;
                float fallT0 = 0.20f * D, fallT1 = 0.40f * D;
                for (int i = 0; i < N; i++)
                {
                    float xx = CX + ((i - (N - 1) * 0.5f) * 6.5f) * (0.5f + 0.5f * tear);
                    float delay = 0.016f * D * (i % 3);
                    float q = PxMath.Clamp((t - fallT0 - delay) / (fallT1 - fallT0));
                    if (q <= 0f || q >= 1f) continue;
                    float y0 = top + 4f, y1 = CY - _s.Ry * 0.2f;
                    float headY = PxMath.Lerp(y0, y1, PxMath.InQuad(q));
                    float tail = Math.Min(18f, 6f + 30f * q);
                    float fade = 1f - PxMath.Seg(q, 0.86f, 1f);
                    p.Line(xx, headY - tail, xx, headY, _s.Hot[2], 0.85f * fade);
                    p.Line(xx + 0.5f, headY - tail * 0.5f, xx + 0.5f, headY, _s.Hot[0], 0.85f * fade);
                    p.Dot(xx, headY, _s.Hot[0], fade);
                    if (q > 0.90f)
                    {
                        float hq = PxMath.Seg(q, 0.90f, 1f);
                        float rr = 2f + 12f * PxMath.OutQuad(hq);
                        PxStick.Ring(p, xx, y1, rr, rr * 0.35f, 1.6f, _s.Hot[1], 0.85f * (1f - hq * 0.7f), 0f, 0f, 0);
                        p.Dot(xx, y1, _s.Hot[0], 0.9f * (1f - hq));
                    }
                }
                // 落地炸点：对盘面推一个大一点的冲击环
                float land = PxStick.Hit(t, fallT1, 0.033f, 0.20f * D);
                if (land > 0.03f)
                {
                    float rr = 0.55f + 0.55f * (1f - land);
                    PxStick.Ring(p, CX, CY - _s.Ry * 0.2f, _s.Rx * rr, _s.Ry * rr, 2.0f, _s.Hot[1], 0.7f * land, 0f, 0f, 0);
                }
            }

        }
    }
}

