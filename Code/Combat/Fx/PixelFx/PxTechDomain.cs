using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 九域开域六阶场域技 · 共用绘制器（internal，仅供同目录 9 个 PxTech<Cls> 薄类使用）。
    /// 共用骨架（九条都有，保证"是个域"）：地被烧开的贴地盘（噪声抖动边缘、余烬星点、放射裂纹）
    /// ＋ 外圈一道追逐亮弧追上把一圈墙立起来（双环 + 16 处刻度 + 一处缺口）＋ 存续期一呼一吸。
    /// 盘内火态按各自现象句分化，见 <see cref="InnerMode"/>。
    /// 禁画任何字形（59 字未烘焙，造假字=字谜）：环带只用刻度 / 亮弧 / 缺口表达"墙"。
    /// 造型全自绘：只调 PxCharBrush / PxEmberBrush / PxFlameBrush 与 PxPainter 通用手法。
    /// 画布 288×190、原点 (144,160)、3.8–4.0s、30fps、贴地俯视盘。
    /// </summary>
    internal static class DomainField
    {
        public const float CX = 0f;      // 盘心（局部坐标，y 向上为负）
        public const float CY = -16f;
        public const int TickCount = 16;
        private const float GapAngle = -0.6f;   // 环带缺口朝向（弧度）
        private const float GapRad = 0.34f;     // 缺口弧宽

        /// <summary>盘内火态分化（对应九条现象句，互不混用）。</summary>
        public enum InnerMode
        {
            /// <summary>留温：边沿贴地舔火，盘内低矮余温斑，没有高火。</summary>
            RimLick = 0,
            /// <summary>续薪：火苗一簇簇上抬，外圈火往里续，越靠里越旺。</summary>
            InwardFeed = 1,
            /// <summary>焦风：地皮压实干裂，火全贴地矮伏吹向一侧，尘烬横抽。</summary>
            WindSweep = 2,
            /// <summary>熔窟：骨白焦土，裂隙里渗出流动发亮熔线，不画火苗。</summary>
            MoltenCrack = 3,
            /// <summary>原火：火墙沿边立起，火头一浪接一浪往外压，整盘同烧。</summary>
            OutWave = 4,
            /// <summary>心炉：深红火收在盘心，一胀一缩像心跳，边上只剩零星。</summary>
            Heartbeat = 5,
            /// <summary>天焚：先撕天幕垂火雨落地炸面，再落成盘（起手独特）。</summary>
            SkyRain = 6,
            /// <summary>不熄：盘面灰冷，一簇簇熄下去又从灰里冒回，明灭反复。</summary>
            AshFlicker = 7,
            /// <summary>归位：金白盘亮而不烫，无火舌无爆点，贴一层薄壳合拢再张开。</summary>
            Shell = 8
        }

        /// <summary>一条域技的造型参数：色板 + 盘体尺寸 + 火态模式 + 节奏强度。</summary>
        public sealed class Spec
        {
            public uint[] Hot;
            public uint[] Spark;
            public float Duration;
            public float Rx, Ry;          // 焦土盘半径
            public float RingRx, RingRy;  // 外圈墙半径
            public InnerMode Mode;
            public float EmberDensity;    // 0..1 余烬密度
            public float EmberRise;       // 旋升高度档（px）
            public float FlameH;           // 火舌基准高度
            public float CoreHeat;         // 盘心热度 0..1
            public float Wind;            // 横风（正向右）
            public float ChaseSpeed;       // 亮弧扫圈速度（圈/秒）
            public float BreathRate;       // 呼吸频率（次/秒）
            public float HeartRate;        // 心炉脉动频率（次/秒）
            public int Seed;
        }

        public static DomainFx Build(Spec s)
        {
            return new DomainFx(s);
        }

        /// <summary>环带上与参考角的角距离（0..π）。</summary>
        private static float AngleDist(float a, float b)
        {
            float d = Math.Abs(PxMath.Wrap(a - b, PxMath.TAU));
            return Math.Min(d, PxMath.TAU - d);
        }

        /// <summary>共用开域演出：背层焦土盘/裂纹/星点，前层环墙 + 各模式盘内火态。</summary>
        internal sealed class DomainFx : IPxEffect
        {
            private struct Speck
            {
                public float Ang, Rr, Phase, Size;
            }

            private struct Tongue
            {
                public float Ang, Rr, Phase, Lean, Size;
            }

            private struct Rise
            {
                public float Ang, Rr, Phase, Drift, Size;
            }

            private struct Crack
            {
                public float Ang, Len;
                public int Seed;
            }

            private readonly Spec _s;
            private readonly uint _soot, _charCol, _ember, _warm, _hotCol;
            private readonly Speck[] _specks;
            private readonly Tongue[] _tongues;
            private readonly Rise[] _risers;
            private readonly Crack[] _cracks;
            private readonly float _growEnd, _wallStart, _wallEnd, _riseEnd;
            private float _t;

            public DomainFx(Spec s)
            {
                _s = s;
                _soot = s.Hot[6];
                _ember = s.Hot[4];
                _warm = s.Hot[2];
                _hotCol = s.Hot[1];

                // 熔窟偏骨白、不熄偏灰冷：盘体炭色在色板内向亮/暖灰一端混
                if (s.Mode == InnerMode.MoltenCrack)
                    _charCol = PxColor.Mix(s.Hot[6], s.Hot[2], 0.55f);
                else if (s.Mode == InnerMode.AshFlicker)
                    _charCol = PxColor.Mix(s.Hot[6], s.Hot[2], 0.50f);
                else if (s.Mode == InnerMode.Shell)
                    _charCol = PxColor.Mix(s.Hot[6], s.Hot[1], 0.45f);
                else
                    _charCol = s.Hot[6];

                var r = new PxMath.Rng(s.Seed * 17 + 3);

                int speckN = 16 + (int)(10 * s.EmberDensity);
                _specks = new Speck[speckN];
                for (int i = 0; i < speckN; i++)
                {
                    _specks[i] = new Speck
                    {
                        Ang = r.Range(0f, PxMath.TAU),
                        Rr = r.Range(0.18f, 0.95f),
                        Phase = r.Range(0f, 1f),
                        Size = r.Range(1f, 1.8f)
                    };
                }

                int tongueN = 8 + (int)(6 * s.EmberDensity);
                _tongues = new Tongue[tongueN];
                for (int i = 0; i < tongueN; i++)
                {
                    _tongues[i] = new Tongue
                    {
                        Ang = (i / (float)tongueN) * PxMath.TAU + r.Range(-0.14f, 0.14f),
                        Rr = r.Range(0.30f, 0.92f),
                        Phase = r.Range(0f, 1f),
                        Lean = s.Wind * r.Range(0.5f, 1f),
                        Size = r.Range(0.7f, 1.15f)
                    };
                }

                int riseN = 4 + (int)(9 * s.EmberDensity);
                _risers = new Rise[riseN];
                for (int i = 0; i < riseN; i++)
                {
                    _risers[i] = new Rise
                    {
                        Ang = r.Range(0f, PxMath.TAU),
                        Rr = r.Range(0.25f, 0.85f),
                        Phase = r.Range(0f, 1f),
                        Drift = r.Range(-0.35f, 0.35f) + s.Wind * 0.3f,
                        Size = r.Range(1.1f, 1.6f)
                    };
                }

                _cracks = new Crack[8];
                for (int i = 0; i < _cracks.Length; i++)
                {
                    _cracks[i] = new Crack
                    {
                        Ang = (i / (float)_cracks.Length) * PxMath.TAU + r.Range(-0.13f, 0.13f),
                        Len = r.Range(0.55f, 0.95f),
                        Seed = s.Seed + i * 31
                    };
                }

                // 四拍时间轴（按各条时长折算）
                float D = s.Duration;
                if (s.Mode == InnerMode.SkyRain)
                {
                    _wallStart = 0.16f * D;
                    _growEnd = 0.38f * D;
                    _wallEnd = 0.58f * D;
                    _riseEnd = 0.80f * D;
                }
                else if (s.Mode == InnerMode.Shell)
                {
                    _wallStart = 0.14f * D;
                    _growEnd = 0.34f * D;
                    _wallEnd = 0.54f * D;
                    _riseEnd = 0.78f * D;
                }
                else
                {
                    _wallStart = 0.12f * D;
                    _growEnd = 0.30f * D;
                    _wallEnd = 0.52f * D;
                    _riseEnd = 0.78f * D;
                }
            }

            public void Update(float dt) { _t += dt; }

            /// <summary>壳域收拢系数：归位域先向内收一段再张开，其余直接落成满盘。</summary>
            private float RingFactor()
            {
                if (_s.Mode != InnerMode.Shell) return 1f;
                return 0.70f + 0.30f * PxMath.OutBack(PxMath.Seg(_t, 0.10f * _s.Duration, 0.45f * _s.Duration));
            }

            private void DiskPoint(float ang, float rr, out float x, out float y)
            {
                x = CX + (float)Math.Cos(ang) * rr * _s.Rx;
                y = CY + (float)Math.Sin(ang) * rr * _s.Ry;
            }

            /// <summary>背层：焦土盘、放射裂纹、盘面余烬星点（按火态调整亮度与数量）。</summary>
            public void DrawBack(PxPainter p)
            {
                float g = PxMath.OutQuad(PxMath.Seg(_t, 0.04f * _s.Duration, _growEnd));
                if (g <= 0f) return;

                float breath = 0.5f + 0.5f * (float)Math.Sin(PxMath.TAU * _s.BreathRate * _t);
                float heat = _s.CoreHeat * (0.75f + 0.25f * breath) * g;

                PxCharBrush.Patch(p, CX, CY, _s.Rx * g, _s.Ry * g, _s.Seed, _soot, _charCol, _ember, heat);

                // 裂纹：熔窟的裂隙是熔线载体；焦风地皮更干、裂纹更多
                if (_t > 0.5f * _growEnd)
                {
                    float ck = PxMath.Seg(_t, 0.5f * _growEnd, _growEnd) * 0.85f * g;
                    int cracks = _s.Mode == InnerMode.WindSweep ? 9 : 6;
                    PxCharBrush.Cracks(p, CX, CY, _s.Rx * 0.8f, _s.Ry * 0.8f, _s.Seed + 7, _ember, cracks, ck);
                }

                // 星点：心炉边上只剩零星；熔窟走熔线不撒星点；壳域是柔和光斑
                float speckK = 1f;
                if (_s.Mode == InnerMode.Heartbeat) speckK = 0.35f;
                else if (_s.Mode == InnerMode.MoltenCrack) speckK = 0.25f;
                else if (_s.Mode == InnerMode.Shell) speckK = 0.5f;

                for (int i = 0; i < _specks.Length; i++)
                {
                    Speck sp = _specks[i];
                    float flick = 0.5f + 0.5f * (float)Math.Sin(PxMath.TAU * (1.8f * _t + sp.Phase));
                    if (flick < 0.45f || g < 0.5f) continue;
                    // 心炉：星点只留外圈；壳域：光斑压暗压柔
                    if (_s.Mode == InnerMode.Heartbeat && sp.Rr < 0.55f) continue;
                    DiskPoint(sp.Ang, sp.Rr * g, out float x, out float y);
                    uint c = flick > 0.86f ? _warm : _ember;
                    if (_s.Mode == InnerMode.Shell) c = PxColor.Mix(_warm, _hotCol, 0.5f);
                    p.Dot(x, y, c, (0.55f + 0.45f * flick) * g * speckK);
                    if (sp.Size > 1.5f) p.Dot(x + 1f, y, _ember, 0.4f * g * speckK);
                }
            }

            /// <summary>前层：天焚雨幕（仅天焚）、共用环墙、各模式盘内火态、呼吸中心光。</summary>
            public void Draw(PxPainter p)
            {
                float g = PxMath.OutQuad(PxMath.Seg(_t, 0.04f * _s.Duration, _growEnd));
                float wall = PxMath.Seg(_t, _wallStart, _wallEnd);

                if (_s.Mode == InnerMode.SkyRain && _t < _growEnd)
                {
                    Rain(p, 1f - PxMath.Seg(_t, _growEnd - 0.06f * _s.Duration, _growEnd));
                }

                // —— 共用骨架：外圈墙（追逐亮弧 + 双环 + 16 刻度 + 缺口）——
                if (wall > 0f)
                {
                    float rf = RingFactor();
                    float chase = PxMath.TAU * _s.ChaseSpeed * PxMath.Seg(_t, _wallStart, _wallEnd)
                                  + PxMath.TAU * 0.05f * Math.Max(0f, _t - _wallEnd);

                    RingBand(p, _s.RingRx * rf, _s.RingRy * rf, chase, 0.55f, _s.Hot[5], _hotCol, 0.85f * wall);
                    RingBand(p, (_s.RingRx - 9f) * rf, (_s.RingRy - 7f) * rf, chase + 0.3f, 0.40f,
                             _s.Hot[6], _ember, 0.60f * wall);
                    Ticks(p, rf, wall);
                }

                // —— 盘内火态：按模式分化 ——
                switch (_s.Mode)
                {
                    case InnerMode.RimLick: RimLick(p, wall, g); break;
                    case InnerMode.InwardFeed: InwardFeed(p, wall, g); break;
                    case InnerMode.WindSweep: WindSweep(p, wall, g); break;
                    case InnerMode.MoltenCrack: MoltenLines(p, g); break;
                    case InnerMode.OutWave: OutWave(p, wall, g); break;
                    case InnerMode.Heartbeat: Heartbeat(p, wall, g); break;
                    case InnerMode.SkyRain: RainEmber(p, wall); break;
                    case InnerMode.AshFlicker: AshFlicker(p, wall, g); break;
                    case InnerMode.Shell: Shell(p, wall, g); break;
                }

                // —— 存续期呼吸：盘心暗红一明一暗（壳域是柔光脉动）——
                if (g > 0f)
                {
                    float breath = 0.5f + 0.5f * (float)Math.Sin(PxMath.TAU * _s.BreathRate * _t);
                    p.Glow(CX, CY, _s.Rx * 0.5f, _ember, 0.14f * breath * g);
                }
            }

            // ---- 各模式盘内火态 ----

            /// <summary>留温：边沿贴地小火舌一圈圈舔着盘边，盘内只有低矮余温斑。</summary>
            private void RimLick(PxPainter p, float wall, float g)
            {
                if (_t <= _wallStart) return;
                float chase = PxMath.TAU * 0.12f * _t;
                foreach (Tongue tg in _tongues)
                {
                    float flick = 0.5f + 0.5f * (float)Math.Sin(PxMath.TAU * (1.5f * _t + tg.Phase));
                    float h = _s.FlameH * 0.7f * (0.35f + 0.65f * flick) * wall * g;
                    if (h < 1.6f) continue;
                    DiskPoint(tg.Ang + chase, 0.92f, out float x, out float y);
                    PxFlameBrush.Tongue(p, x, y, h, 1.5f, tg.Lean * 0.4f, _s.Seed + (int)(tg.Phase * 900), _t, _s.Hot, 0.4f);
                }
                RiseEmbers(p, wall, 0.5f);
            }

            /// <summary>续薪：火苗一簇簇上抬，越靠里越旺，余烬有向内补偿流。</summary>
            private void InwardFeed(PxPainter p, float wall, float g)
            {
                if (_t <= _wallStart) return;
                foreach (Tongue tg in _tongues)
                {
                    float flick = 0.5f + 0.5f * (float)Math.Sin(PxMath.TAU * (1.7f * _t + tg.Phase));
                    // 越靠里越高：rr 越小 h 越大
                    float h = _s.FlameH * (1.25f - 0.7f * tg.Rr) * (0.45f + 0.55f * flick) * wall * g;
                    if (h < 1.6f) continue;
                    DiskPoint(tg.Ang, tg.Rr, out float x, out float y);
                    PxFlameBrush.Tongue(p, x, y, h, 1.6f, tg.Lean, _s.Seed + (int)(tg.Phase * 900), _t, _s.Hot, 0.6f);
                }
                RiseEmbers(p, wall, 1f, inward: true);
            }

            /// <summary>焦风：火全贴地矮伏吹向一侧，尘与烬屑横向抽走。</summary>
            private void WindSweep(PxPainter p, float wall, float g)
            {
                if (_t <= _wallStart) return;
                foreach (Tongue tg in _tongues)
                {
                    float flick = 0.5f + 0.5f * (float)Math.Sin(PxMath.TAU * (1.9f * _t + tg.Phase));
                    float h = _s.FlameH * 0.65f * (0.3f + 0.5f * flick) * wall * g;
                    if (h < 1.4f) continue;
                    DiskPoint(tg.Ang, tg.Rr, out float x, out float y);
                    PxFlameBrush.Tongue(p, x, y, h, 1.4f, _s.Wind, _s.Seed + (int)(tg.Phase * 900), _t, _s.Hot, 0.4f);
                }
                // 尘与烬屑：横向被抽向一侧，短拖尾
                foreach (Rise rs in _risers)
                {
                    float period = 1.0f + 0.4f * PxMath.Rand(_s.Seed, (int)(rs.Phase * 90), 9);
                    float life = PxMath.Fract(_t / period + rs.Phase);
                    float x = CX + (float)Math.Cos(rs.Ang) * rs.Rr * _s.Rx + _s.Wind * 22f * life;
                    float y = CY + (float)Math.Sin(rs.Ang) * rs.Rr * _s.Ry - 2f * life;
                    float k = (1f - life) * wall;
                    if (k < 0.06f) continue;
                    PxEmberBrush.Ember(p, x, y, k, rs.Size, _s.Spark, _s.Wind);
                }
            }

            /// <summary>熔窟：裂隙里渗出流动发亮熔线（不是火苗），沿裂纹走向缓慢涌光。</summary>
            private void MoltenLines(PxPainter p, float g)
            {
                foreach (Crack ck in _cracks)
                {
                    int steps = 8;
                    float px = CX, py = CY;
                    for (int s = 1; s <= steps; s++)
                    {
                        float u = s / (float)steps * ck.Len;
                        float wob = (PxMath.Noise(u * 6f + ck.Seed, ck.Seed) - 0.5f) * 2.2f;
                        float nx = CX + (float)Math.Cos(ck.Ang) * _s.Rx * u + (float)Math.Cos(ck.Ang + 1.57f) * wob;
                        float ny = CY + (float)Math.Sin(ck.Ang) * _s.Ry * u * 1.5f + (float)Math.Sin(ck.Ang + 1.57f) * wob * 0.5f;
                        float flow = 0.5f + 0.5f * (float)Math.Sin(PxMath.TAU * (1.4f * _t) - u * 5f + ck.Seed);
                        uint c = flow > 0.6f ? _hotCol : _warm;
                        p.Line(px, py, nx, ny, c, (0.35f + 0.55f * flow) * g);
                        px = nx; py = ny;
                    }
                    // 裂隙交汇处一潭亮熔
                    float pool = 0.5f + 0.5f * (float)Math.Sin(PxMath.TAU * 1.2f * _t + ck.Seed);
                    DiskPoint(ck.Ang, 0.55f, out float qx, out float qy);
                    p.Dot(qx, qy, _hotCol, 0.5f * pool * g);
                }
            }

            /// <summary>原火：火墙沿边立起，火头一浪接一浪往外压，整盘同烧。</summary>
            private void OutWave(PxPainter p, float wall, float g)
            {
                if (_t <= _wallStart) return;
                foreach (Tongue tg in _tongues)
                {
                    // 波浪前锋：沿半径向外推进的亮峰
                    float wave = 0.6f + 0.4f * (float)Math.Sin(PxMath.TAU * (1.2f * _t) - tg.Rr * 6f);
                    float flick = 0.5f + 0.5f * (float)Math.Sin(PxMath.TAU * (2.0f * _t + tg.Phase));
                    float h = _s.FlameH * wave * (0.5f + 0.5f * flick) * wall * g;
                    if (h < 1.6f) continue;
                    DiskPoint(tg.Ang, 0.88f, out float x, out float y);
                    PxFlameBrush.Tongue(p, x, y, h, 1.8f, tg.Lean, _s.Seed + (int)(tg.Phase * 900), _t, _s.Hot, 0.8f);
                }
                RiseEmbers(p, wall, 1f, outward: true);
            }

            /// <summary>心炉：深红火收在盘心，一胀一缩像心跳，火簇往中间聚，边上零星。</summary>
            private void Heartbeat(PxPainter p, float wall, float g)
            {
                if (_t <= _wallStart) return;
                // 双跳脉动：一胀一缩
                float beat = 0.72f + 0.28f * (float)Math.Max(0f, Math.Sin(PxMath.TAU * _s.HeartRate * _t));
                foreach (Tongue tg in _tongues)
                {
                    if (tg.Rr > 0.6f) continue; // 火簇都往中间聚
                    float flick = 0.5f + 0.5f * (float)Math.Sin(PxMath.TAU * (1.6f * _t + tg.Phase));
                    float h = _s.FlameH * beat * (1.15f - 0.7f * tg.Rr) * (0.5f + 0.5f * flick) * wall * g;
                    if (h < 1.6f) continue;
                    DiskPoint(tg.Ang, tg.Rr, out float x, out float y);
                    PxFlameBrush.Tongue(p, x, y, h, 1.7f, tg.Lean * 0.3f, _s.Seed + (int)(tg.Phase * 900), _t, _s.Hot, 0.7f);
                }
                // 盘心一团最亮，随心跳胀缩
                p.Glow(CX, CY, _s.Rx * 0.42f * beat, _s.Hot[3], 0.30f * beat * g);
                p.Dot(CX, CY, _hotCol, 0.85f * beat * g);
                RiseEmbers(p, wall, 0.4f);
            }

            /// <summary>天焚落地后：盘边 moderate 火舌 + 旋升余烬。</summary>
            private void RainEmber(PxPainter p, float wall)
            {
                if (_t <= _wallStart) return;
                foreach (Tongue tg in _tongues)
                {
                    float flick = 0.5f + 0.5f * (float)Math.Sin(PxMath.TAU * (1.8f * _t + tg.Phase));
                    float h = _s.FlameH * (0.4f + 0.6f * flick) * wall;
                    if (h < 1.6f) continue;
                    DiskPoint(tg.Ang, tg.Rr, out float x, out float y);
                    PxFlameBrush.Tongue(p, x, y, h, 1.6f, tg.Lean, _s.Seed + (int)(tg.Phase * 900), _t, _s.Hot, 0.6f);
                }
                RiseEmbers(p, wall, 0.9f);
            }

            /// <summary>不熄：灰冷盘面，一簇簇熄下去又从灰里冒回，明灭反复。</summary>
            private void AshFlicker(PxPainter p, float wall, float g)
            {
                foreach (Tongue tg in _tongues)
                {
                    float cycle = PxMath.Fract(_t * 0.55f + tg.Phase);
                    bool lit = cycle < 0.52f; // 一半时间在灰里
                    float flick = 0.5f + 0.5f * (float)Math.Sin(PxMath.TAU * (2.2f * _t + tg.Phase));
                    DiskPoint(tg.Ang, tg.Rr, out float x, out float y);
                    if (lit)
                    {
                        float h = _s.FlameH * 0.8f * flick * wall * g;
                        if (h >= 1.6f)
                            PxFlameBrush.Tongue(p, x, y, h, 1.4f, tg.Lean * 0.3f, _s.Seed + (int)(tg.Phase * 900), _t, _s.Hot, 0.5f);
                    }
                    else
                    {
                        // 熄下去：只剩一点暗灰余温
                        p.Dot(x, y, _s.Hot[5], 0.5f * g);
                    }
                }
                RiseEmbers(p, wall * 0.5f, 0.5f);
            }

            /// <summary>归位：金白盘亮而不烫，无火舌无爆点，贴一层薄壳护住。</summary>
            private void Shell(PxPainter p, float wall, float g)
            {
                float rf = RingFactor();
                // 薄壳：内圈一道贴地的柔光壳边
                float shellRx = (_s.RingRx - 16f) * rf;
                float shellRy = (_s.RingRy - 12f) * rf;
                for (int i = 0; i < 160; i++)
                {
                    float a = PxMath.TAU * i / 160f;
                    if (GapRad > 0f && AngleDist(a, GapAngle) < GapRad) continue;
                    float x = CX + (float)Math.Cos(a) * shellRx;
                    float y = CY + (float)Math.Sin(a) * shellRy;
                    p.Dot(x, y, _hotCol, 0.55f * wall * g);
                }
                // 盘面柔光：亮而不烫，没有爆点
                p.Glow(CX, CY, _s.Rx * 0.6f, _warm, 0.20f * g);
            }

            // ---- 共用小构件 ----

            private void RingBand(PxPainter p, float rx, float ry, float chase, float arcW,
                uint baseCol, uint litCol, float k)
            {
                const int N = 220;
                for (int i = 0; i < N; i++)
                {
                    float a = PxMath.TAU * i / N;
                    if (GapRad > 0f && AngleDist(a, GapAngle) < GapRad) continue;
                    float x = CX + (float)Math.Cos(a) * rx;
                    float y = CY + (float)Math.Sin(a) * ry;
                    bool lit = AngleDist(a, chase) < arcW;
                    p.Dot(x, y, lit ? litCol : baseCol, k * (lit ? 1f : 0.55f));
                }
            }

            private void Ticks(PxPainter p, float rf, float wall)
            {
                for (int j = 0; j < TickCount; j++)
                {
                    float a = PxMath.TAU * j / TickCount + 0.2f;
                    if (GapRad > 0f && AngleDist(a, GapAngle) < GapRad + 0.08f) continue;
                    float rx = (_s.RingRx + 7f) * rf;
                    float ry = (_s.RingRy + 6f) * rf;
                    float x = CX + (float)Math.Cos(a) * rx;
                    float y = CY + (float)Math.Sin(a) * ry;
                    float len = (j % 2 == 0) ? 3f : 2f;
                    p.Line(x, y, x + (float)Math.Cos(a) * len, y + (float)Math.Sin(a) * len,
                           _warm, 0.80f * wall);
                }
            }

            /// <summary>天焚雨幕：上部锯齿亮缝 + 下垂火雨 Streak，落地溅小火星。</summary>
            private void Rain(PxPainter p, float k)
            {
                const int Streaks = 7;
                float top = -150f;
                for (int i = 0; i < Streaks; i++)
                {
                    float off = (i - (Streaks - 1) * 0.5f) * 5.5f;
                    float phase = PxMath.Fract(_t * 0.85f + i / (float)Streaks);
                    float y = top + phase * (CY - top + 6f);
                    float x = CX + off * (1f - 0.25f * phase);
                    float fade = (1f - phase) * k;
                    if (fade <= 0.03f) continue;
                    p.Line(x, y - 7f, x, y, _s.Hot[3], 0.75f * fade);
                    p.Dot(x, y, _hotCol, 0.85f * fade);
                    if (phase > 0.82f)
                        PxEmberBrush.Ember(p, x, CY + 1f, (1f - phase) * 4f, 1.2f, _s.Spark, _s.Wind);
                }

                for (int y = (int)top; y <= -44; y += 2)
                {
                    float wob = PxMath.Noise(y * 0.15f, _s.Seed) * 2.5f;
                    p.Dot(CX + wob, y, _hotCol, 0.9f * k);
                    p.Dot(CX + wob + 1f, y, _s.Hot[2], 0.5f * k);
                }
            }

            /// <summary>旋升余烬：抛物线先升后落；inward 向内收、outward 向外推。</summary>
            private void RiseEmbers(PxPainter p, float active, float kScale, bool inward = false, bool outward = false)
            {
                foreach (Rise rs in _risers)
                {
                    float period = 0.95f + 0.5f * PxMath.Rand(_s.Seed, (int)(rs.Phase * 90), 9);
                    float life = PxMath.Fract(_t / period + rs.Phase);
                    float up = (float)Math.Sin(Math.PI * life);
                    if (up < 0.06f) continue;
                    float ang = rs.Ang + rs.Drift * life * 2f;
                    float rr = rs.Rr;
                    if (inward) rr *= (1f - 0.4f * life);
                    if (outward) rr *= (1f + 0.35f * life);
                    float x = CX + (float)Math.Cos(ang) * rr * _s.Rx;
                    float y = CY - _s.EmberRise * up * (0.7f + 0.3f * rs.Rr);
                    PxEmberBrush.Ember(p, x, y, up * active * kScale, rs.Size, _s.Spark, _s.Wind);
                }
            }
        }
    }
}
