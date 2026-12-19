using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 九域开域六阶场域技 · 共用绘制器（internal，仅供同目录 9 个 PxTech&lt;Cls&gt; 薄类使用）。
    /// WorldBox 单位逐帧动作风重做，共用骨架是一出有仪式的"开域"：
    ///   ① 预压（蓄势）：一圈暗环向心压紧，压到最紧一顿（压点白闪）；
    ///   ② 起阵（分阶段点阵）：亮笔头绕出内环 → 12 根辐条依次射出 → 缺口两侧两支亮笔头对向绕外环合拢（合拢即阵成：一点白闪＋小冲击环）；
    ///   ③ 立壁（域壁升起合拢）：沿外环一圈竖起火帘/火柱（绕圈扫过升起，OutBack 过冲回稳）；壳域走金白穹顶两支笔头自地两侧向上合拢；
    ///   ④ 场域（内部特征）：盘内火态按 <see cref="InnerMode"/> 分化（九种互不混用）；
    ///   ⑤ 涌动：呼吸脉动 + 追逐亮弧 + 刻度呼吸 + 小篆环带与箴言悬字；
    ///   ⑥ 收域：外环向心一缩、壁塌下、向心流光收束后熄灭。
    /// 造型全自绘：只调 PxStick / PxCharBrush / PxEmberBrush / PxFlameBrush / PxSealGlyphs 与 PxPainter 通用手法。
    /// 画布 288×190、原点 (144,160)、3.8–4.0s、30fps、贴地俯视盘。
    /// </summary>
    internal static partial class DomainField
    {
        public const float CX = 0f;      // 盘心（局部坐标，y 向下为正）
        public const float CY = -16f;
        public const int TickCount = 16;
        private const float GapAngle = -0.6f;   // 环带缺口朝向（弧度）
        private const float GapRad = 0.30f;     // 缺口弧宽
        private const float DomeH = 56f;        // 金白穹顶高度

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
            public float FlameH;          // 火舌基准高度
            public float CoreHeat;        // 盘心热度 0..1
            public float Wind;            // 横风（正向右）
            public float ChaseSpeed;      // 亮弧扫圈速度（圈/秒）
            public float BreathRate;      // 呼吸频率（次/秒）
            public float HeartRate;       // 心炉脉动频率（次/秒）
            public int Seed;
            /// <summary>本域 12 字小篆：域称(4)+上句(4)+下句(4)，取自 <see cref="PxSealGlyphs.DomainTexts"/>；null=不画字。</summary>
            public string SealText;
            /// <summary>小篆显字整体后移（占时长比例，0=默认节奏）：原火盘面本已最密，字晚一点浮出以免糊成一片。</summary>
            public float SealLag;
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

        /// <summary>共用开域演出：背层焦土盘/阵纹/盘内火态，前层域壁 + 各模式火态 + 小篆。</summary>
        internal sealed partial class DomainFx : IPxEffect
        {
            private struct Speck { public float Ang, Rr, Phase, Size; }
            private struct Tongue { public float Ang, Rr, Phase, Lean, Size; }
            private struct Rise { public float Ang, Rr, Phase, Drift, Size; }
            private struct Crack { public float Ang, Len; public int Seed; }

            private readonly Spec _s;
            private readonly uint _soot, _charCol, _ember, _warm, _hotCol;
            private readonly Speck[] _specks;
            private readonly Tongue[] _tongues;
            private readonly Rise[] _risers;
            private readonly Crack[] _cracks;
            private readonly float _D;
            // 分镜时间轴（秒）
            private readonly float _tPress1, _tRing0, _tRing1, _tSpoke0, _tSpoke1, _tOuter0, _tOuter1;
            private readonly float _tTick0, _tWall0, _tWall1, _tSlam, _tIn0, _tIn1, _tGrow1, _tEnd0, _tEnd1;
            private float _t;

            // 小篆：环带 18 字位 + 盘内悬空箴言（两句 4 字）
            private const int BandSlots = 18;
            private readonly int[] _sealIdx;
            private readonly Floater[] _floaters;
            private readonly int[] _order = new int[BandSlots];
            private readonly float[] _depthTmp = new float[BandSlots];
            private readonly float[] _fxTmp = new float[BandSlots];
            private readonly float[] _fyTmp = new float[BandSlots];
            private const int ArcSteps = 512;
            private readonly float[] _arcU = new float[ArcSteps + 1];

            private struct Floater
            {
                public int Glyph;
                public float A0, Turns, Orbit, OrbitAmp, OrbitPh, Rise, RiseAmp, RiseRate, Ph;
            }

            public DomainFx(Spec s)
            {
                _s = s;
                _D = s.Duration;
                _soot = s.Hot[6];
                _ember = s.Hot[4];
                _warm = s.Hot[2];
                _hotCol = s.Hot[1];

                // 熔窟偏骨白、不熄偏灰冷：盘体炭色在色板内向亮/暖灰一端混
                if (s.Mode == InnerMode.MoltenCrack) _charCol = PxColor.Mix(s.Hot[6], s.Hot[2], 0.55f);
                else if (s.Mode == InnerMode.AshFlicker) _charCol = PxColor.Mix(s.Hot[6], s.Hot[2], 0.50f);
                else if (s.Mode == InnerMode.Shell) _charCol = PxColor.Mix(s.Hot[6], s.Hot[1], 0.45f);
                else _charCol = s.Hot[6];

                var r = new PxMath.Rng(s.Seed * 17 + 3);

                int speckN = 16 + (int)(10 * s.EmberDensity);
                _specks = new Speck[speckN];
                for (int i = 0; i < speckN; i++)
                    _specks[i] = new Speck
                    {
                        Ang = r.Range(0f, PxMath.TAU), Rr = r.Range(0.18f, 0.95f),
                        Phase = r.Range(0f, 1f), Size = r.Range(1f, 1.8f)
                    };

                int tongueN = 8 + (int)(6 * s.EmberDensity);
                _tongues = new Tongue[tongueN];
                for (int i = 0; i < tongueN; i++)
                    _tongues[i] = new Tongue
                    {
                        Ang = (i / (float)tongueN) * PxMath.TAU + r.Range(-0.14f, 0.14f),
                        Rr = r.Range(0.30f, 0.92f), Phase = r.Range(0f, 1f),
                        Lean = s.Wind * r.Range(0.5f, 1f), Size = r.Range(0.7f, 1.15f)
                    };

                int riseN = 4 + (int)(9 * s.EmberDensity);
                _risers = new Rise[riseN];
                for (int i = 0; i < riseN; i++)
                    _risers[i] = new Rise
                    {
                        Ang = r.Range(0f, PxMath.TAU), Rr = r.Range(0.25f, 0.85f),
                        Phase = r.Range(0f, 1f), Drift = r.Range(-0.35f, 0.35f) + s.Wind * 0.3f,
                        Size = r.Range(1.1f, 1.6f)
                    };

                _cracks = new Crack[8];
                for (int i = 0; i < _cracks.Length; i++)
                    _cracks[i] = new Crack
                    {
                        Ang = (i / (float)_cracks.Length) * PxMath.TAU + r.Range(-0.13f, 0.13f),
                        Len = r.Range(0.55f, 0.95f), Seed = s.Seed + i * 31
                    };

                // 小篆字表：独立 Rng，避免动到上面 specks/tongues/risers 的既有随机序列
                _sealIdx = string.IsNullOrEmpty(s.SealText) ? null : PxSealGlyphs.Indices(s.SealText);
                if (_sealIdx != null && _sealIdx.Length >= 5)
                {
                    int fn = Math.Min(8, _sealIdx.Length - 4);
                    _floaters = new Floater[fn];
                    var sr = new PxMath.Rng(s.Seed * 29 + 11);
                    for (int i = 0; i < fn; i++)
                    {
                        float t01 = (i + 0.5f) / fn;
                        _floaters[i] = new Floater
                        {
                            Glyph = _sealIdx[4 + i],
                            A0 = PxMath.TAU * i / fn + sr.Range(-0.20f, 0.20f),
                            Turns = (i % 2 == 0 ? 1f : -1f) * sr.Range(0.20f, 0.40f),
                            Orbit = 0.30f + 0.46f * (((i * 3) % fn) / (fn - 1f)),
                            OrbitAmp = sr.Range(0.04f, 0.09f),
                            OrbitPh = sr.Range(0f, PxMath.TAU),
                            Rise = 24f + 32f * t01 + sr.Range(-3.5f, 3.5f),
                            RiseAmp = sr.Range(3f, 7f),
                            RiseRate = sr.Range(0.45f, 0.85f),
                            Ph = sr.Range(0f, PxMath.TAU)
                        };
                    }
                    BuildArcTable();
                }

                // 分镜时间轴（按各条时长 D 折算）
                _tPress1 = 0.085f * _D;                            // 预压环压到最紧
                _tRing0 = 0.055f * _D; _tRing1 = 0.20f * _D;       // 内环亮笔绕圈
                _tSpoke0 = 0.12f * _D; _tSpoke1 = 0.30f * _D;      // 12 根辐条依次射出
                _tOuter0 = 0.17f * _D; _tOuter1 = 0.36f * _D;      // 外环双笔头合拢
                _tTick0 = 0.27f * _D;                              // 16 刻度依次点亮
                _tWall0 = 0.31f * _D; _tWall1 = 0.49f * _D;        // 域壁升起合拢
                _tSlam = 0.475f * _D;                              // 壁合拢一顿
                _tIn0 = 0.34f * _D; _tIn1 = 0.46f * _D;            // 盘内火态起势
                _tGrow1 = 0.36f * _D;                              // 焦土盘摊满
                _tEnd0 = 0.87f * _D; _tEnd1 = 0.985f * _D;         // 收域崩解
            }

            public void Update(float dt) { _t += dt; }

            /// <summary>收域进度 0→1（InQuad 加速向心收）。</summary>
            private float CollapseQ() { return PxStick.EaseT(PxStick.Ease.In, PxMath.Seg(_t, _tEnd0, _tEnd1)); }

            /// <summary>主线存活度：收域时整体淡出，末帧归零。</summary>
            private float Live() { return 1f - CollapseQ(); }

            private void DiskPoint(float ang, float rr, out float x, out float y)
            {
                x = CX + (float)Math.Cos(ang) * rr * _s.Rx;
                y = CY + (float)Math.Sin(ang) * rr * _s.Ry;
            }

            // =================== 背层：焦土盘 + 阵纹 + 盘内火态（贴地部分） ===================

            public void DrawBack(PxPainter p)
            {
                float t = _t;
                float live = Live();

                // ① 贴地焦土盘：随阵纹点亮从中心向外摊开；收域时往回收缩
                float grow = PxMath.OutQuad(PxMath.Seg(t, 0.04f * _D, _tGrow1));
                if (grow > 0.01f)
                {
                    float breath = 0.5f + 0.5f * (float)Math.Sin(PxStick.Tau * _s.BreathRate * t);
                    float slam = PxStick.Hit(t, _tSlam, 0.033f, 0.20f);
                    float heat = (_s.CoreHeat * (0.72f + 0.28f * breath) + 0.20f * slam) * Math.Min(1f, grow);
                    float shrink = 1f - 0.30f * CollapseQ();
                    PxCharBrush.Patch(p, CX, CY, _s.Rx * grow * shrink, _s.Ry * grow * shrink, _s.Seed,
                        _soot, _charCol, _ember, heat);

                    // 裂纹：阵纹亮过半才开始裂，收域时变暗
                    if (t > 0.50f * _tGrow1)
                    {
                        float ck = PxMath.Seg(t, 0.50f * _tGrow1, _tGrow1) * 0.85f * live;
                        int cracks = _s.Mode == InnerMode.WindSweep ? 9 : 6;
                        PxCharBrush.Cracks(p, CX, CY, _s.Rx * 0.8f * shrink, _s.Ry * 0.8f * shrink,
                            _s.Seed + 7, _ember, cracks, ck);
                    }

                    // 盘内星点：心炉边上只剩零星；熔窟走熔线；壳域是柔和光斑
                    float speckK = 1f;
                    if (_s.Mode == InnerMode.Heartbeat) speckK = 0.35f;
                    else if (_s.Mode == InnerMode.MoltenCrack) speckK = 0.25f;
                    else if (_s.Mode == InnerMode.Shell) speckK = 0.5f;
                    float spGate = PxMath.Seg(t, _tIn0, _tIn1);
                    for (int i = 0; i < _specks.Length; i++)
                    {
                        Speck sp = _specks[i];
                        float flick = 0.5f + 0.5f * (float)Math.Sin(PxStick.Tau * (1.8f * t + sp.Phase));
                        if (flick < 0.45f || spGate < 0.5f) continue;
                        if (_s.Mode == InnerMode.Heartbeat && sp.Rr < 0.55f) continue;
                        DiskPoint(sp.Ang, sp.Rr * grow * shrink, out float x, out float y);
                        uint c = flick > 0.86f ? _warm : _ember;
                        if (_s.Mode == InnerMode.Shell) c = PxColor.Mix(_warm, _hotCol, 0.5f);
                        p.Dot(x, y, c, (0.55f + 0.45f * flick) * grow * speckK * live);
                        if (sp.Size > 1.5f) p.Dot(x + 1f, y, _ember, 0.4f * grow * speckK * live);
                    }
                }

                // ② 阵纹：预压 → 内环 → 辐条 → 外环合拢 → 刻度 + 常驻追逐亮弧
                DrawArray(p, t, live);

                // ③ 盘内火态（贴地部分）
                float inK = PxMath.Seg(t, _tIn0, _tIn1) * live;
                if (inK > 0.01f) DrawInnerBack(p, t, inK);
            }

            /// <summary>阵纹分阶段点亮：每一笔都有亮笔头 + 拖影（smear）+ 落笔顿点。</summary>
            private void DrawArray(PxPainter p, float t, float live)
            {
                float D = _D;

                // —— 预压环（蓄势）：一圈暗环向心压紧，压到最紧一顿（压点白闪）——
                float press = PxMath.Seg(t, 0f, _tPress1);
                if (press > 0f && press < 1f)
                {
                    float k = 1f - PxStick.EaseT(PxStick.Ease.In, press);
                    float rr = 0.44f + 0.46f * k;                       // 0.90 → 0.44 向心压
                    float a = 0.30f + 0.55f * press;
                    PxStick.Ring(p, CX, CY, _s.Rx * rr, _s.Ry * rr, 1.6f, _s.Hot[4], a, 0.10f, 0f, 0);
                    PxStick.Ring(p, CX, CY, _s.Rx * (rr + 0.06f), _s.Ry * (rr + 0.06f), 1f, _s.Hot[5], a * 0.7f, 0f, 0f, 0);
                }
                float pressHit = PxStick.Hit(t, _tPress1, 0.033f, 0.14f);
                if (pressHit > 0.02f)
                {
                    p.Dot(CX, CY, _s.Hot[0], Math.Min(1f, pressHit));
                    p.Glow(CX, CY, 7f + 6f * pressHit, _hotCol, 0.55f * pressHit);
                }

                // —— 第一笔：内环（亮笔头绕一圈画出来，尾迹渐显）——
                float ir = PxMath.Seg(t, _tRing0, _tRing1);
                float irx = _s.Rx * 0.56f, iry = _s.Ry * 0.56f;
                if (ir > 0f)
                {
                    float sweep = PxStick.EaseT(PxStick.Ease.InOut, ir);
                    const int N = 84;
                    for (int i = 0; i <= N; i++)
                    {
                        float uu = i / (float)N;
                        if (uu > sweep) break;
                        float ang = uu * PxStick.Tau;
                        bool near = uu > sweep - 0.14f;
                        p.Dot(CX + (float)Math.Cos(ang) * irx, CY + (float)Math.Sin(ang) * iry,
                            near ? _hotCol : _s.Hot[3], (near ? 1f : 0.72f) * live);
                    }
                    if (ir < 1f)
                    {
                        float endA = sweep * PxStick.Tau;
                        float hx = CX + (float)Math.Cos(endA) * irx, hy = CY + (float)Math.Sin(endA) * iry;
                        p.Dot(hx, hy, _s.Hot[0], live);
                        p.Glow(hx, hy, 4.5f, _hotCol, 0.5f * live);
                        for (int k = 1; k <= 2; k++)
                        {
                            float aa = endA - 0.10f * k;
                            p.Dot(CX + (float)Math.Cos(aa) * irx, CY + (float)Math.Sin(aa) * iry, _hotCol,
                                (0.50f - 0.16f * k) * live);
                        }
                    }
                    else PxStick.Ring(p, CX, CY, irx, iry, 1.2f, _s.Hot[3], 0.55f * live, 0f, 0f, 0);
                }

                // —— 第二笔：12 根辐条依次从内环射出扎到外环（Out 冲刺，扎到一点亮点）——
                const int Spokes = 12;
                if (t > _tSpoke0)
                {
                    for (int i = 0; i < Spokes; i++)
                    {
                        float delay = (i / (float)Spokes) * 0.58f;
                        float span = _tSpoke1 - _tSpoke0;
                        float q = PxMath.Seg(t, _tSpoke0 + delay * span, _tSpoke0 + (delay + 0.40f) * span);
                        if (q <= 0f) continue;
                        float ang = PxStick.Tau * i / Spokes + 0.26f;
                        float c = (float)Math.Cos(ang), s = (float)Math.Sin(ang);
                        float r1 = 0.56f + 0.44f * PxStick.EaseT(PxStick.Ease.Out, q);
                        int steps = 22;
                        for (int k = 0; k <= steps; k++)
                        {
                            float rr = PxMath.Lerp(0.56f, r1, k / (float)steps);
                            bool head = k == steps && q < 1f;
                            uint col = head ? _s.Hot[0] : (q >= 1f ? _s.Hot[4] : _s.Hot[2]);
                            p.Dot(CX + c * rr * _s.Rx, CY + s * rr * _s.Ry, col, (head ? 1f : 0.72f) * live);
                        }
                        if (q < 1f) p.Glow(CX + c * r1 * _s.Rx, CY + s * r1 * _s.Ry, 3.5f, _warm, 0.45f * live);
                        else p.Dot(CX + c * _s.Rx, CY + s * _s.Ry, _hotCol, 0.85f * live);
                    }
                }

                // —— 第三笔：缺口两侧两支亮笔头对向绕外环合拢（合拢即阵成）——
                float orq = PxMath.Seg(t, _tOuter0, _tOuter1);
                if (orq > 0f)
                {
                    float rx = _s.RingRx, ry = _s.RingRy;
                    float full = PxStick.Tau - 2f * GapRad;
                    float sweep = PxStick.EaseT(PxStick.Ease.InOut, orq) * full * 0.5f;
                    float aL = GapAngle + GapRad;
                    float aR = GapAngle - GapRad;
                    DrawRingArm(p, rx, ry, aL, aL + sweep, _s.Hot[3], _hotCol, live, 1f);
                    DrawRingArm(p, rx, ry, aR, aR - sweep, _s.Hot[3], _hotCol, live, -1f);

                    // 合拢顿点：对面一点白闪 + 一圈小冲击环
                    float slam = PxStick.Hit(t, _tSlam, 0.033f, 0.16f);
                    if (slam > 0.02f)
                    {
                        float ma = GapAngle + (float)Math.PI;
                        float mx = CX + (float)Math.Cos(ma) * rx, my = CY + (float)Math.Sin(ma) * ry;
                        p.Dot(mx, my, _s.Hot[0], Math.Min(1f, slam));
                        p.Glow(mx, my, 6f + 6f * slam, _hotCol, 0.55f * slam);
                        float k = 1f - slam;
                        PxStick.Ring(p, CX, CY, rx * (1f + 0.09f * k), ry * (1f + 0.09f * k), 1.8f, _hotCol,
                            0.65f * slam, 0f, 0f, 0);
                    }
                }

                // —— 阵成后的常驻外环：呼吸明灭 + 两道反向追逐亮弧 ——
                if (orq >= 1f)
                {
                    float breath = 0.5f + 0.5f * (float)Math.Sin(PxStick.Tau * _s.BreathRate * t);
                    float scale = 1f + 0.025f * (breath - 0.5f);
                    float rx = _s.RingRx * scale, ry = _s.RingRy * scale;
                    PxStick.Ring(p, CX, CY, rx, ry, 1.6f, _s.Hot[3], (0.55f + 0.25f * breath) * live, 0f, 0f, 0);
                    PxStick.Ring(p, CX, CY, rx - 7f, ry - 5f, 1f, _ember, 0.40f * live, 0.22f, 0f, 0);

                    float chase = PxStick.Tau * _s.ChaseSpeed * (t - _tOuter1) + GapAngle + 0.3f;
                    ArcSeg(p, rx, ry, chase, 0.44f, _hotCol, 0.95f * live, 1.4f);
                    ArcSeg(p, rx - 7f, ry - 5f, -chase * 1.3f, 0.30f, _warm, 0.70f * live, 1f);
                }

                // —— 刻度 16 处：依次点亮，点亮后随呼吸明灭 ——
                if (t > _tTick0)
                {
                    float breath = 0.5f + 0.5f * (float)Math.Sin(PxStick.Tau * _s.BreathRate * t);
                    for (int j = 0; j < TickCount; j++)
                    {
                        float tj = _tTick0 + 0.016f * D * j;
                        float tq = PxMath.Seg(t, tj, tj + 0.05f * D);
                        if (tq <= 0f) continue;
                        float a = PxStick.Tau * j / TickCount + 0.2f;
                        if (AngleDist(a, GapAngle) < GapRad + 0.06f) continue;
                        float rx = (_s.RingRx + 6f) * (1f + 0.02f * (breath - 0.5f));
                        float ry = (_s.RingRy + 5f) * (1f + 0.02f * (breath - 0.5f));
                        float x = CX + (float)Math.Cos(a) * rx, y = CY + (float)Math.Sin(a) * ry;
                        float len = ((j % 2 == 0) ? 3.4f : 2.2f) * tq;
                        p.Line(x, y, x + (float)Math.Cos(a) * len, y + (float)Math.Sin(a) * len, _warm,
                            (0.70f + 0.25f * breath) * live);
                        if (tq < 1f) p.Dot(x, y, _s.Hot[0], live);
                    }
                }

                // —— 收域：外环向心一缩、向心流光收束 ——
                float cq = CollapseQ();
                if (cq > 0f)
                {
                    float shrink = 1f - 0.55f * cq;
                    PxStick.Ring(p, CX, CY, _s.RingRx * shrink, _s.RingRy * shrink, 2.0f, _s.Hot[2],
                        0.80f * (1f - cq * 0.7f), 0.08f, 0f, 0);
                    const int N = 12;
                    for (int i = 0; i < N; i++)
                    {
                        float ang = PxStick.Tau * i / N + 0.3f;
                        float rr = 1f - 0.80f * cq;
                        p.Dot(CX + (float)Math.Cos(ang) * rr * _s.Rx, CY + (float)Math.Sin(ang) * rr * _s.Ry,
                            _s.Hot[1], 0.75f * (1f - cq * 0.5f));
                        float rr2 = rr + 0.12f * (1f - cq);
                        p.Dot(CX + (float)Math.Cos(ang) * rr2 * _s.Rx, CY + (float)Math.Sin(ang) * rr2 * _s.Ry,
                            _s.Hot[3], 0.45f * (1f - cq));
                    }
                }
            }

            /// <summary>外环一段亮臂：尾端渐隐、笔头白亮 + 两段拖影（smear）。</summary>
            private void DrawRingArm(PxPainter p, float rx, float ry, float a0, float a1, uint trailCol, uint headCol,
                float live, float dir)
            {
                float span = a1 - a0;
                if (Math.Abs(span) < 0.01f) return;
                int n = Math.Max(2, (int)(Math.Abs(span) * rx * 0.85f));
                for (int i = 0; i <= n; i++)
                {
                    float uu = i / (float)n;
                    float ang = a0 + span * uu;
                    float k = 0.30f + 0.70f * Math.Min(1f, uu / 0.30f);
                    p.Dot(CX + (float)Math.Cos(ang) * rx, CY + (float)Math.Sin(ang) * ry, trailCol, k * live);
                }
                bool flying = Math.Abs(span) < PxStick.Tau - 2f * GapRad - 0.03f;
                if (flying)
                {
                    float hx = CX + (float)Math.Cos(a1) * rx, hy = CY + (float)Math.Sin(a1) * ry;
                    p.Dot(hx, hy, headCol, live);
                    p.Glow(hx, hy, 4.5f, _hotCol, 0.45f * live);
                    for (int k = 1; k <= 2; k++)
                    {
                        float aa = a1 - dir * 0.09f * k;
                        p.Dot(CX + (float)Math.Cos(aa) * rx, CY + (float)Math.Sin(aa) * ry, headCol,
                            (0.50f - 0.16f * k) * live);
                    }
                }
            }

            /// <summary>椭圆上的一段追逐亮弧（中心角 a、半宽 w、厚度 th）。</summary>
            private void ArcSeg(PxPainter p, float rx, float ry, float a, float w, uint col, float alpha, float th)
            {
                int n = Math.Max(6, (int)(w * 2f * rx * 0.8f));
                int layers = Math.Max(1, (int)Math.Ceiling(th));
                for (int i = 0; i <= n; i++)
                {
                    float uu = i / (float)n * 2f - 1f;
                    float ang = a + uu * w;
                    float taper = 1f - uu * uu;
                    for (int k = 0; k < layers; k++)
                    {
                        if (k > taper * th) break;
                        float q = k / Math.Max(1f, (float)layers);
                        p.Dot(CX + (float)Math.Cos(ang) * (rx - k), CY + (float)Math.Sin(ang) * (ry - k * 0.7f),
                            col, alpha * (1f - 0.5f * q));
                    }
                }
            }

        }
    }
}
