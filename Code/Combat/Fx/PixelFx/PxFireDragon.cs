using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火龙（2026-12 东方火龙样板特效，v2 重做造型）：一条由赤红/橙金烈焰凝成的横版中国龙。
    /// 龙头占画面左 1/3 且明显大于躯干（长吻上颌+张开的下颌、上下尖牙、分叉鹿角、凸眉骨与金目、
    /// 脑后长鬃与颊须、两条向前飘的长须、鼻息）；蛇形躯干走 S 形双弯，有粗细变化、连续背鳍棘刺、
    /// 腹面横向腹鳞板、随透视变小的鳞片、前后两只带爪尖的龙爪，尾端收细带尾焰尾鳍。
    /// 龙口向左喷出炽白火息、前方炸开火团，沿路余烬火星、地面灼痕光晕。
    /// 320×176、原点 (156, 88)（龙首为原点）、时长 3.2s 循环、30fps；只用 PxPainter / PxFireLib，不依赖 Unity。
    /// 节奏：起势显形(0~10%)→龙行摆身(10~34%)→喷息爆燃(34~84%)→余烬消散(84~100%)。
    /// </summary>
    public sealed partial class PxFireDragon : IPxEffect
    {
        public const int FrameW = 320;
        public const int FrameH = 176;
        public const int FrameOx = 156;
        public const int FrameOy = 88;
        public const float Duration = 3.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("fire-dragon", "火龙",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private const float D = Duration;
        private const float Tau = (float)(Math.PI * 2.0);
        private const float GroundY = 62f;
        private const int SpineN = 96;
        private const int CtrlN = 9;

        // 躯干控制点（局部坐标，龙首中心为原点，龙口朝左）：粗颈→上扬→俯冲→探底→回挑→收尾的 S 形双弯
        private static readonly float[][] Ctrl =
        {
            new[] { 16f, 5f }, new[] { 33f, -10f }, new[] { 52f, -28f }, new[] { 73f, -30f },
            new[] { 89f, -12f }, new[] { 95f, 9f }, new[] { 109f, 24f }, new[] { 123f, 19f }, new[] { 130f, 3f }
        };

        private static readonly float[] JawFrac = { 0f, 0.32f, 0.64f, 1f };
        private static readonly float[] JawRad = { 9.5f, 8.0f, 6.2f, 4.0f };

        private readonly uint[] _hot;
        private readonly uint _outline;
        private readonly uint _cavity;
        private readonly uint _smoke;
        private readonly uint[] _emb;
        private readonly uint[] _spark;
        private readonly float[] _px = new float[SpineN];
        private readonly float[] _py = new float[SpineN];
        private readonly float[] _pr = new float[SpineN];
        private readonly float[] _tx = new float[SpineN];
        private readonly float[] _ty = new float[SpineN];
        private readonly float[] _nx = new float[SpineN];
        private readonly float[] _ny = new float[SpineN];
        private readonly int _seed;
        private readonly float _amp;
        private float _t;

        private float _u, _life, _hx, _hy, _jawAng, _breathK, _burstK, _expK, _ex, _ey;
        private float _mx, _my;

        public PxFireDragon(uint[] palette = null, float amplitude = 1f, int seed = 11)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"),
                PxColor.Hex("#f2561d"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"),
                PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
            };
            _hot = PxFireLib.HotFirst(PxColor.Fit(pal, 9));
            _outline = PxColor.Hex("#1c0809");
            _cavity = PxColor.Hex("#3a0d0c");
            _smoke = PxColor.Mix(PxColor.Hex("#5b5566"), _hot[6], 0.3f);
            _emb = new[] { _hot[1], _hot[2], _hot[4], _hot[7] };
            _spark = new[] { _hot[0], _hot[1], _hot[3], _hot[6] };
            _amp = amplitude;
            _seed = seed;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
            Prepare();
        }

        // ---- 工具 ----

        private static float Clamp01(float x) { return x < 0f ? 0f : x > 1f ? 1f : x; }

        private static float Smooth(float x) { x = Clamp01(x); return x * x * (3f - 2f * x); }

        private static float Window(float u, float a, float b, float c, float d)
        {
            if (u <= a || u >= d) return 0f;
            if (u < b) return Smooth((u - a) / (b - a));
            if (u > c) return Smooth((d - u) / (d - c));
            return 1f;
        }

        private static float Hash(int i, int salt)
        {
            float x = (float)Math.Sin(i * 12.9898f + salt * 78.233f + 0.37f) * 43758.5453f;
            return x - (float)Math.Floor(x);
        }

        private static float Lerp(float a, float b, float t) { return a + (b - a) * t; }

        /// <summary>三点二次贝塞尔采样（给龙爪画弯曲爪尖用）。</summary>
        private static void Bez(float x0, float y0, float x1, float y1, float x2, float y2, float t, out float x, out float y)
        {
            float m = 1f - t;
            x = m * m * x0 + 2f * m * t * x1 + t * t * x2;
            y = m * m * y0 + 2f * m * t * y1 + t * t * y2;
        }

        private void SpineAt(float s, out float x, out float y, out float r,
            out float tx, out float ty, out float nx, out float ny)
        {
            float f = Clamp01(s) * (SpineN - 1);
            int i = (int)f;
            if (i >= SpineN - 1) i = SpineN - 2;
            if (i < 0) i = 0;
            float k = f - i;
            x = Lerp(_px[i], _px[i + 1], k); y = Lerp(_py[i], _py[i + 1], k); r = Lerp(_pr[i], _pr[i + 1], k);
            tx = Lerp(_tx[i], _tx[i + 1], k); ty = Lerp(_ty[i], _ty[i + 1], k);
            nx = Lerp(_nx[i], _nx[i + 1], k); ny = Lerp(_ny[i], _ny[i + 1], k);
        }

        private static float Catmull(float p0, float p1, float p2, float p3, float t)
        {
            float t2 = t * t, t3 = t2 * t;
            return 0.5f * ((2f * p1) + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
        }

        // ---- 每帧姿态准备 ----

        private void Prepare()
        {
            _u = _t / D;
            float u = _u;
            float appear = Smooth(u / 0.10f);
            float vanish = Smooth((1f - u) / 0.12f);
            _life = appear * vanish;

            _breathK = Window(u, 0.34f, 0.42f, 0.76f, 0.84f);
            _burstK = Window(u, 0.42f, 0.50f, 0.72f, 0.86f);
            _expK = _burstK;

            // 龙首：悬停微微起伏，喷息时昂首前探
            float bob = (float)Math.Sin(Tau * u * 2f) * 2.6f + (float)Math.Sin(Tau * u * 3f + 0.7f) * 1.0f;
            _hx = -4f - 7f * _breathK + (float)Math.Sin(Tau * u * 1.5f) * 1.5f;
            _hy = -4f + bob * _amp - 4f * _breathK;

            // 下颌张开角（弧度，向下为正）：常态已微张，喷息时大张
            float snarl = 2.2f + 1.6f * (float)Math.Sin(Tau * u * 4f);
            _jawAng = (20f + snarl + 16f * _breathK) * (float)Math.PI / 180f;

            _mx = _hx - 36f;
            _my = _hy + 4f + 22f * (float)Math.Sin(_jawAng) * 0.9f;
            _ex = _hx - 98f;
            _ey = _hy + 16f;

            // 躯干：Catmull-Rom 过控制点，叠加沿脊线行进的游波
            for (int i = 0; i < SpineN; i++)
            {
                float s = i / (float)(SpineN - 1);
                float f = s * (CtrlN - 1);
                int seg = Math.Min(CtrlN - 2, (int)f);
                float lt = f - seg;
                float x0 = Ctrl[Math.Max(0, seg - 1)][0], y0 = Ctrl[Math.Max(0, seg - 1)][1];
                float x1 = Ctrl[seg][0], y1 = Ctrl[seg][1];
                float x2 = Ctrl[seg + 1][0], y2 = Ctrl[seg + 1][1];
                float x3 = Ctrl[Math.Min(CtrlN - 1, seg + 2)][0], y3 = Ctrl[Math.Min(CtrlN - 1, seg + 2)][1];
                float x = Catmull(x0, x1, x2, x3, lt);
                float y = Catmull(y0, y1, y2, y3, lt);
                float env = Smooth(s / 0.10f) * (0.25f + 0.75f * s);
                float wave = (float)Math.Sin(Tau * (s * 1.55f - u * 1.35f)) * (2.5f + 6.5f * s) * env;
                y += wave * _amp;
                x += (float)Math.Cos(Tau * (s * 1.55f - u * 1.35f)) * 2.2f * s * env * _amp;
                _px[i] = x; _py[i] = y;
            }
            // 切线 / 法线（朝上为背侧）/ 粗细
            for (int i = 0; i < SpineN; i++)
            {
                int a = Math.Max(0, i - 1), b = Math.Min(SpineN - 1, i + 1);
                float dx = _px[b] - _px[a], dy = _py[b] - _py[a];
                float l = (float)Math.Sqrt(dx * dx + dy * dy);
                if (l < 0.0001f) { dx = 1f; dy = 0f; l = 1f; }
                dx /= l; dy /= l;
                float nx = -dy, ny = dx;
                if (ny > 0f) { nx = -nx; ny = -ny; }
                _tx[i] = dx; _ty[i] = dy; _nx[i] = nx; _ny[i] = ny;
                float s = i / (float)(SpineN - 1);
                float r = 3.2f + 8.8f * (float)Math.Pow(1f - s, 0.72f);
                r += 1.8f * (float)Math.Exp(-((s - 0.13f) / 0.10f) * ((s - 0.13f) / 0.10f));
                r += 1.0f * (float)Math.Exp(-((s - 0.58f) / 0.09f) * ((s - 0.58f) / 0.09f));
                if (s > 0.82f) r = Math.Max(1.6f, r * Lerp(1f, 0.55f, (s - 0.82f) / 0.18f));
                _pr[i] = r;
            }
        }

        // ---- 背层：灼痕光晕 + 体侧火光 ----

        public void DrawBack(PxPainter p)
        {
            if (_life <= 0.02f) return;
            float u = _u, life = _life;

            float gk = life * (0.85f + 0.15f * (float)Math.Sin(Tau * u * 3f));
            for (int i = 0; i <= 10; i++)
            {
                float s = 0.06f + (i / 10f) * 0.86f;
                SpineAt(s, out float x, out float y, out float r, out float tx, out float ty, out float nx, out float ny);
                PxFireLib.FloorLight(p, x + 6f, GroundY, 21f + 5f * r / 10f, 6.5f, _hot[3], 0.30f * gk);
                PxFireLib.FloorLight(p, x + 4f, GroundY, 11f, 3.4f, _hot[1], 0.20f * gk);
            }
            if (_expK > 0.01f)
            {
                PxFireLib.FloorLight(p, _ex, GroundY + 2f, 30f, 8.5f, _hot[3], 0.55f * _expK * life);
                PxFireLib.FloorLight(p, _ex, GroundY + 2f, 16f, 4.5f, _hot[1], 0.35f * _expK * life);
            }

            for (int i = 4; i < SpineN; i += 5)
            {
                p.Glow(_px[i], _py[i], _pr[i] * 2.4f + 4f, _hot[3], 0.07f * life);
            }
            p.Glow(_hx + 4f, _hy - 2f, 42f, _hot[4], 0.09f * life);
            p.Glow(_hx + 24f, _hy - 14f, 30f, _hot[3], 0.08f * life);
            if (_breathK > 0.02f)
            {
                for (int i = 0; i < 5; i++)
                {
                    float k = i / 4f;
                    p.Glow(_mx - 8f - k * 40f, _my + 1f + (float)Math.Sin(Tau * (u * 4f + k)) * 1.5f,
                        13f + 9f * k, _hot[4], 0.13f * _breathK * life);
                }
            }
        }

        // ---- 前层 ----

        public void Draw(PxPainter p)
        {
            if (_life <= 0.02f) return;
            float u = _u, life = _life;
            PxFireLib.NoiseFn n = PxFireLib.LoopNoiseAt(_t, D);

            DrawMane(p, n, u, life);
            DrawTail(p, n, u, life);
            DrawFarClaw(p, n, u, life);
            DrawBody(p, n, u, life);
            DrawDorsalFin(p, n, u, life);
            DrawBellyPlates(p, u, life);
            DrawScales(p, u, life);
            DrawLegs(p, n, u, life);
            DrawEmbers(p, u, life);
            DrawHead(p, n, u, life);
            DrawBreath(p, n, u, life);
            DrawExplosion(p, n, u, life);
            DrawForeEmbers(p, u, life);
        }

        // ---- 脑后长鬃（火焰状鬃毛，向右后方翻卷） ----

        private void DrawMane(PxPainter p, PxFireLib.NoiseFn n, float u, float life)
        {
            float hx = _hx, hy = _hy;
            float[][] locks =
            {
                new[] { -15f, 0.62f, -0.80f, 34f, 4.6f, -5f, 0f },
                new[] { -11f, 0.86f, -0.62f, 38f, 5.2f, -4f, 1f },
                new[] { -5f, 0.98f, -0.28f, 42f, 5.6f, 3f, 2f },
                new[] { 1f, 1.00f, 0.04f, 40f, 5.4f, -3f, 3f },
                new[] { 6f, 0.92f, 0.38f, 36f, 5.0f, 4f, 4f },
                new[] { 10f, 0.72f, 0.68f, 30f, 4.4f, 5f, 5f },
                new[] { 12f, 0.50f, 0.86f, 24f, 3.8f, 3f, 6f }
            };
            for (int i = 0; i < locks.Length; i++)
            {
                float[] L = locks[i];
                float wob = (float)Math.Sin(Tau * (u * 2.3f + i * 0.21f));
                float originX = hx + 15f + (i > 3 ? 3f : 0f);
                float originY = hy + L[0];
                float len = (L[3] + 4f * wob) * (0.5f + 0.5f * life);
                PxFireLib.FlameBlade(p, originX, originY, L[1], L[2], len, L[4] * (0.7f + 0.3f * life), L[5], n, _seed + 200 + (int)L[6], _hot, PxFireLib.BigLayers, 0.6f, 1.5f);
            }
        }

        // ---- 龙尾：细尾 + 尾焰尾鳍 ----

        private void DrawTail(PxPainter p, PxFireLib.NoiseFn n, float u, float life)
        {
            SpineAt(1f, out float tx, out float ty, out float tr, out float dx, out float dy, out float nx, out float ny);
            float wave = (float)Math.Sin(Tau * (u * 1.45f - 1.45f));
            float ang = (float)Math.Atan2(dy, dx);
            float[] fan = { -0.55f, -0.25f, 0.05f, 0.35f };
            float[] flen = { 15f, 22f, 24f, 14f };
            for (int i = 0; i < fan.Length; i++)
            {
                float a = ang + fan[i] + wave * 0.12f;
                float ux = (float)Math.Cos(a), uy = (float)Math.Sin(a);
                float len = (flen[i] + 2.5f * (float)Math.Sin(Tau * (u * 2.4f + i * 0.3f))) * life;
                PxFireLib.FlameBlade(p, tx - 1f, ty, ux, uy, len + 2f, 4.4f, (i < 2 ? -2.5f : 2.5f), n, _seed + 230 + i, _hot, PxFireLib.BackLayers, 0.7f, 1.3f);
                PxFireLib.FlameBlade(p, tx - 1f, ty, ux, uy, len, 3.2f, (i < 2 ? -2f : 2f), n, _seed + 240 + i, _hot, PxFireLib.Layers, 0.5f, 1.1f);
            }
        }

        // ---- 远侧后爪（先画，被躯干压住一部分，颜色偏暗） ----

        private void DrawFarClaw(PxPainter p, PxFireLib.NoiseFn n, float u, float life)
        {
            SpineAt(0.66f, out float x, out float y, out float r, out float tx, out float ty, out float nx, out float ny);
            DrawLimb(p, x, y + r * 0.55f, 1f, 0.88f, u, life, true, n);
        }

        // ---- 两只近侧龙爪 ----

        private void DrawLegs(PxPainter p, PxFireLib.NoiseFn n, float u, float life)
        {
            SpineAt(0.16f, out float fx, out float fy, out float fr, out float ftx, out float fty, out float fnx, out float fny);
            DrawLimb(p, fx, fy + fr * 0.55f, -1f, 1.08f, u, life, false, n);
            SpineAt(0.52f, out float hx, out float hy, out float hr, out float htx, out float hty, out float hnx, out float hny);
            DrawLimb(p, hx, hy + hr * 0.55f, 1f, 1.0f, u, life, false, n);
        }

        /// <summary>
        /// 画一只龙爪。dir=-1 前爪（肘腕向左前探），dir=+1 后爪（向右后下方蹬）；far=true 远侧爪用暗色少一层高光。
        /// 结构：上臂→肘（带肘后火焰毛）→前臂→腕掌→四枚弯曲爪尖。
        /// </summary>
        private void DrawLimb(PxPainter p, float ax, float ay, float dir, float k, float u, float life, bool far, PxFireLib.NoiseFn n)
        {
            float sway = (float)Math.Sin(Tau * (u * 1.8f + (dir < 0 ? 0.1f : 0.55f))) * 2.2f;
            float kk = k * life;
            if (kk < 0.05f) return;

            float ex = ax + dir * 9f * k, ey = ay + 13f * k;
            float wx = ex - dir * 4f * k + sway * 0.6f, wy = ey + 11f * k;
            float palmx = wx - dir * 3f * k + sway, palmy = wy + 4f * k;

            ThickLine(p, ax, ay, ex, ey, 5.4f * kk, far ? _hot[7] : _hot[6], far ? _hot[6] : _hot[4], 2.4f);
            ThickLine(p, ex, ey, wx, wy, 4.0f * kk, far ? _hot[7] : _hot[6], far ? _hot[6] : _hot[4], 2.4f);
            ThickLine(p, wx, wy, palmx, palmy, 3.8f * kk, far ? _hot[7] : _hot[6], far ? _hot[6] : _hot[4], 2.2f);
            p.Solid(palmx, palmy, 3.6f * kk, _outline);
            p.Solid(palmx, palmy, 2.6f * kk, far ? _hot[6] : _hot[4]);
            p.Solid(palmx - 0.4f, palmy - 0.5f, 1.5f * kk, far ? _hot[4] : _hot[2]);

            if (!far && life > 0.3f)
            {
                PxFireLib.FlameTongue(p, ex + dir * 2f, ey - 2f * k, 10f * kk, 2.6f * kk, dir * 3.5f, n, _seed + 260 + (dir < 0 ? 1 : 2), _hot, PxFireLib.Layers, 0.35f, 0.9f);
            }

            float[] baseAng = dir < 0
                ? new[] { -0.30f, 0.05f, 0.50f, 1.05f }
                : new[] { 0.15f, 0.65f, 1.10f, 1.55f };
            float clawLen = 11f * k;
            for (int i = 0; i < 4; i++)
            {
                float a = baseAng[i] + sway * 0.04f * (i - 1.5f);
                float ux = (float)Math.Cos(a), uy = (float)Math.Sin(a);
                float px0 = palmx + ux * 1.5f, py0 = palmy + uy * 1.5f;
                float c1x = px0 + ux * clawLen * 0.55f + uy * clawLen * 0.30f;
                float c1y = py0 + uy * clawLen * 0.55f - ux * clawLen * 0.30f;
                float px2 = px0 + ux * clawLen - uy * clawLen * 0.10f;
                float py2 = py0 + uy * clawLen + ux * clawLen * 0.16f;
                for (int s = 0; s <= 7; s++)
                {
                    float t = s / 7f;
                    Bez(px0, py0, c1x, c1y, px2, py2, t, out float qx, out float qy);
                    p.Solid(qx, qy, (2.6f - 1.9f * t) * k * (0.5f + 0.5f * life), _outline);
                }
                for (int s = 0; s <= 8; s++)
                {
                    float t = s / 8f;
                    Bez(px0, py0, c1x, c1y, px2, py2, t, out float qx, out float qy);
                    uint c = t > 0.80f ? _hot[0] : t > 0.50f ? _hot[1] : far ? _hot[5] : _hot[2];
                    if (far && t > 0.8f) c = _hot[1];
                    p.Solid(qx, qy, (1.9f - 1.5f * t) * k * (0.5f + 0.5f * life), c);
                }
                p.Px(px2, py2, _hot[0]);
            }
        }

        private void ThickLine(PxPainter p, float x0, float y0, float x1, float y1, float w, uint body, uint hi, float rim)
        {
            if (w < 0.4f) return;
            float dx = x1 - x0, dy = y1 - y0;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            int steps = Math.Max(2, (int)Math.Ceiling(len * 1.3f));
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                p.Solid(x0 + dx * t, y0 + dy * t, w * 0.5f + rim, _outline);
            }
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float x = x0 + dx * t, y = y0 + dy * t;
                p.Solid(x, y, w * 0.5f, body);
                p.Solid(x - w * 0.10f, y - w * 0.22f, w * 0.30f, hi);
            }
        }

        // ---- 躯干：暗色剪影轮廓 + 内部亮部层次 ----

        private void DrawBody(PxPainter p, PxFireLib.NoiseFn n, float u, float life)
        {
            float kf = 0.55f + 0.45f * life;
            for (int i = 0; i < SpineN; i++)
            {
                p.Solid(_px[i], _py[i], _pr[i] * kf + 2.4f, _outline);
            }
            for (int i = 0; i < SpineN; i++)
            {
                float s = i / (float)(SpineN - 1);
                float flick = 0.93f + 0.07f * (float)Math.Sin(Tau * (s * 6.5f - u * 4.5f) + i * 0.5f);
                p.Solid(_px[i], _py[i], _pr[i] * kf * flick, _hot[7]);
            }
            for (int i = 0; i < SpineN; i++)
            {
                float r = _pr[i] * kf;
                p.Solid(_px[i] + _nx[i] * 0.9f, _py[i] + _ny[i] * 0.9f, Math.Max(0.8f, r - 2.0f), _hot[5]);
            }
            for (int i = 0; i < SpineN; i++)
            {
                float r = _pr[i] * kf;
                float s = i / (float)(SpineN - 1);
                if (s > 0.90f) continue;
                p.Solid(_px[i] + _nx[i] * r * 0.52f, _py[i] + _ny[i] * r * 0.52f, Math.Max(0.5f, r * 0.40f), _hot[3]);
            }
            for (int i = 2; i < SpineN - 4; i++)
            {
                float r = _pr[i] * kf;
                p.Solid(_px[i] + _nx[i] * (r - 0.9f), _py[i] + _ny[i] * (r - 0.9f), Math.Max(0.5f, r * 0.16f), _hot[1]);
            }
        }

        // ---- 连续背鳍 / 棘刺 ----

        private void DrawDorsalFin(PxPainter p, PxFireLib.NoiseFn n, float u, float life)
        {
            float step = 0.026f;
            for (float s = 0.03f; s < 0.965f; s += step)
            {
                int idx = (int)(s * (SpineN - 1));
                float r = _pr[idx];
                SpineAt(s, out float x, out float y, out float rr, out float tx, out float ty, out float nx, out float ny);
                float flick = (float)Math.Sin(Tau * (s * 7f - u * 3.5f) + 0.6f);
                float h = (6.5f + 7.5f * (1f - s)) * (0.85f + 0.15f * flick) * life;
                if (h < 1.5f) continue;
                float bw = Math.Min(5.2f, Math.Max(1.6f, r * 0.52f));
                float bx = x + nx * (r * 0.72f), by = y + ny * (r * 0.72f);
                float sweep = 4.2f + 3.2f * (1f - s) + 1.2f * flick;
                float tipx = bx + nx * h - tx * sweep;
                float tipy = by + ny * h - ty * sweep;
                float ax = bx - tx * bw - nx * 1.5f, ay = by - ty * bw - ny * 1.5f;
                float cx = bx + tx * bw - nx * 1.5f, cy = by + ty * bw - ny * 1.5f;
                p.Poly(new[] { new[] { ax, ay }, new[] { tipx, tipy }, new[] { cx, cy } }, _outline);
                p.Solid(ax, ay, 2.2f, _outline);
                p.Solid(cx, cy, 2.2f, _outline);
                p.Solid(tipx, tipy, 2.0f, _outline);
                float mx = bx + nx * h * 0.30f - tx * sweep * 0.20f, my = by + ny * h * 0.30f - ty * sweep * 0.20f;
                p.Poly(new[]
                {
                    new[] { ax + nx * 1.2f, ay + ny * 1.2f }, new[] { tipx - nx * 1.2f + tx * 0.8f, tipy - ny * 1.2f + ty * 0.8f },
                    new[] { cx - nx * 1.2f, cy - ny * 1.2f }
                }, _hot[4]);
                p.Solid(mx, my, Math.Max(0.8f, bw * 0.5f), _hot[3]);
                p.Solid(bx + nx * h * 0.55f - tx * sweep * 0.42f, by + ny * h * 0.55f - ty * sweep * 0.42f, Math.Max(0.5f, bw * 0.26f), _hot[1]);
                p.Solid(tipx - nx * 1.5f, tipy - ny * 1.5f, 0.9f, _hot[0]);
            }
        }

        // ---- 腹面横向腹鳞板（比火焰点更硬的结构线） ----

        private void DrawBellyPlates(PxPainter p, float u, float life)
        {
            float step = 0.021f;
            for (float s = 0.045f; s < 0.90f; s += step)
            {
                SpineAt(s, out float x, out float y, out float r, out float tx, out float ty, out float nx, out float ny);
                float dx = -nx, dy = -ny;
                float rIn = r * 0.28f, rOut = r * 1.00f;
                float sx0 = x + dx * rIn, sy0 = y + dy * rIn;
                float sx1 = x + dx * rOut, sy1 = y + dy * rOut;
                p.Line(sx0, sy0, sx1, sy1, _outline);
                p.Line(sx0 + tx * 1.1f, sy0 + ty * 1.1f, sx1 + tx * 1.1f, sy1 + ty * 1.1f, _hot[2]);
                p.Line(sx1 - dx * 1.6f + tx * 1.1f, sy1 - dy * 1.6f + ty * 1.1f, sx1 + tx * 1.1f, sy1 + ty * 1.1f, _hot[0]);
            }
            for (int i = 2; i < SpineN - 6; i++)
            {
                float s = i / (float)(SpineN - 1);
                float r = _pr[i];
                if (s > 0.88f) break;
                p.Solid(_px[i] - _nx[i] * (r - 1.0f), _py[i] - _ny[i] * (r - 1.0f), Math.Max(0.45f, r * 0.15f), _hot[1]);
            }
        }

        // ---- 鳞片：随透视由大变小，成排的钩弧 ----

        private void DrawScales(PxPainter p, float u, float life)
        {
            for (float s = 0.06f; s < 0.93f; s += 0.030f)
            {
                SpineAt(s, out float x, out float y, out float r, out float tx, out float ty, out float nx, out float ny);
                float size = Math.Min(4.2f, Math.Max(1.2f, r * 0.40f));
                for (int row = 0; row < 2; row++)
                {
                    float offN = row == 0 ? r * 0.36f : -r * 0.08f;
                    float cx = x + nx * offN, cy = y + ny * offN;
                    for (int k = 0; k <= 5; k++)
                    {
                        float a = (k / 5f - 0.5f) * 2f;
                        float bx = cx + tx * size * a - nx * size * 0.55f * (1f - a * a);
                        float by = cy + ty * size * a - ny * size * 0.55f * (1f - a * a);
                        uint c = (row == 0 && k == 2) ? _hot[2] : _hot[6];
                        p.Px(bx, by, c);
                        if (k == 2) p.Px(bx - tx * 0.9f, by - ty * 0.9f, _hot[3]);
                    }
                }
            }
        }

        // ---- 余烬 / 火星 ----

        private void DrawEmbers(PxPainter p, float u, float life)
        {
            for (int i = 0; i < 30; i++)
            {
                float s0 = 0.04f + 0.92f * Hash(i, 3);
                float ph = Hash(i, 7);
                float k = 1f - ((u * 1.15f + Hash(i, 13)) % 1f);
                if (k <= 0.03f) continue;
                SpineAt(s0, out float x, out float y, out float r, out float tx, out float ty, out float nx, out float ny);
                float age = 1f - k;
                float vx = 6f + 14f * Hash(i, 17);
                float vy = -10f - 18f * Hash(i, 23);
                float ex = x + 4f + vx * age * 1.2f + (float)Math.Sin(Tau * (u * 2f + ph)) * 2.2f;
                float ey = y - r * 0.5f + vy * age - 5f * age * age;
                float size = 1.0f + 1.2f * Hash(i, 29) * k;
                PxFireLib.Ember(p, ex, ey, k * life, size, _emb, Tau * (u * 3f + ph));
            }
        }

        private void DrawForeEmbers(PxPainter p, float u, float life)
        {
            if (_expK <= 0.02f) return;
            float burst = Clamp01((u - 0.42f) / 0.44f);
            for (int i = 0; i < 16; i++)
            {
                float ang = Hash(i, 41) * Tau;
                float sp = 14f + 28f * Hash(i, 47);
                float age = burst * (0.5f + 0.5f * Hash(i, 53));
                float ex = _ex + (float)Math.Cos(ang) * sp * age * 1.05f;
                float ey = _ey + (float)Math.Sin(ang) * sp * age * 0.75f + 12f * age * age;
                float k = (1f - age) * _expK * life;
                if (k <= 0.04f) continue;
                PxFireLib.Spark(p, ex, ey, (float)Math.Cos(ang) * 4f, (float)Math.Sin(ang) * 3f - 2f, k, _spark);
            }
        }

        // ---- 龙口喷息 ----

        private void DrawBreath(PxPainter p, PxFireLib.NoiseFn n, float u, float life)
        {
            float bk = _breathK;
            if (bk <= 0.02f) return;
            float mx = _mx - 4f, my = _my;
            float pulse = 0.86f + 0.14f * (float)Math.Sin(Tau * u * 7f);
            float len = (56f + 8f * bk) * bk * pulse * life;
            if (len < 3f) return;

            PxFireLib.FlameBlade(p, mx, my, -1f, 0.03f, len * 1.04f, 11.5f * bk + 2f, -5.5f, n, _seed + 300, _hot, PxFireLib.BackLayers, 1.0f, 2.4f);
            PxFireLib.FlameBlade(p, mx, my, -1f, 0.02f, len, 9.2f * bk + 1.5f, -4.2f, n, _seed + 301, _hot, PxFireLib.BigLayers, 0.9f, 2.0f);
            PxFireLib.FlameBlade(p, mx - 1f, my, -1f, 0.02f, len * 0.80f, 5.4f * bk + 0.8f, 2.0f, n, _seed + 302, _hot, PxFireLib.BigLayers, 0.55f, 1.3f);
            PxFireLib.FlameBlade(p, mx - 1f, my, -1f, 0.02f, len * 0.64f, 2.6f * bk + 0.3f, 0f, n, _seed + 303, _hot, PxFireLib.Layers, 0.3f, 0.7f);

            for (int i = 0; i < 5; i++)
            {
                float t = 0.16f + i * 0.15f;
                float px = mx - t * len;
                float py = my + (float)Math.Sin(Tau * (u * 3f + i * 0.27f)) * (1.6f + 3.6f * t);
                float side = (i % 2 == 0) ? -1f : 1f;
                float ang = side * (0.55f + 0.25f * (float)Math.Sin(Tau * (u * 2.4f + i * 0.31f)));
                float tl = (9f + 6f * (1f - t)) * bk * life;
                PxFireLib.FlameBlade(p, px, py, -1f, ang, tl, 3.0f, side * 2.5f, n, _seed + 306 + i, _hot, PxFireLib.Layers, 0.4f, 1.0f);
            }
            for (int i = 0; i < 4; i++)
            {
                float t = ((i / 4f) + u * 1.8f) % 1f;
                if (t > 0.9f) continue;
                float px = mx - 4f - t * len * 0.85f;
                float py = my + 1f + (float)Math.Sin(Tau * (t * 2.5f - u * 3f) + i) * (1.0f + 2.5f * t);
                float size = (2.4f + 3.0f * t) * bk * life;
                if (size < 1f) continue;
                p.Solid(px, py, size, _hot[3]);
                p.Solid(px - 0.3f, py - 0.4f, size * 0.62f, _hot[1]);
                p.Solid(px - 0.5f, py - 0.6f, size * 0.30f, _hot[0]);
            }
            p.Solid(_mx + 2f, _my - 1f, (5.4f + 1.6f * (float)Math.Sin(Tau * u * 9f)) * bk * life, _hot[1]);
            p.Solid(_mx + 1f, _my - 1.2f, 3.4f * bk * life, _hot[0]);
        }

        // ---- 前方爆燃火团 ----

        private void DrawExplosion(PxPainter p, PxFireLib.NoiseFn n, float u, float life)
        {
            float ek = _expK;
            if (ek <= 0.02f) return;
            float bx = _ex, by = _ey;
            float grow = Clamp01((u - 0.42f) / 0.30f);
            float cool = Clamp01((u - 0.52f) / 0.34f);

            float flash = (1f - grow) * ek;
            if (flash > 0.03f)
            {
                p.Disc(bx, by, 6f + 6f * grow, _hot[2], 0.70f * flash * life);
                p.Disc(bx, by, 3.5f + 3f * grow, _hot[0], 0.85f * flash * life);
            }
            for (int i = 0; i < 14; i++)
            {
                float ang = i / 14f * Tau + 0.35f + Hash(i, 61) * 0.4f;
                float sp = 0.45f + 0.55f * Hash(i, 67);
                float rr = (5f + 14f * grow * sp) * (0.9f + 0.1f * ek);
                float x = bx + (float)Math.Cos(ang) * rr * 1.12f;
                float y = by + (float)Math.Sin(ang) * rr * 0.82f - 2f * grow;
                float kk = Clamp01(0.92f - cool * (0.78f + 0.26f * sp) + Hash(i, 71) * 0.18f);
                float size = (6.0f + 5.0f * sp) * (0.55f + 0.45f * ek) * (1f - 0.35f * cool) * life;
                if (size < 1.2f || kk <= 0.16f) continue;
                PxFireLib.FirePuff(p, x, y, kk, size, grow, _hot, 0.22f, (float)Math.Cos(ang) * 0.5f, -1f);
            }
            if (cool > 0.15f)
            {
                for (int i = 0; i < 4; i++)
                {
                    float t = (cool * 0.9f + i * 0.22f) % 1f;
                    float x = bx + (i - 1.5f) * 5f + (float)Math.Sin(Tau * (u * 2f + i * 0.3f)) * 3f;
                    float y = by - 7f - t * 18f;
                    PxFireLib.SmokePuff(p, x, y, 1f - t, 5.5f + 3f * t, _smoke, false, 0.52f * ek * life);
                }
            }
            if (grow < 0.85f)
            {
                for (int i = 0; i < 7; i++)
                {
                    float ang = i / 7f * Tau + 0.2f;
                    float ux = (float)Math.Cos(ang), uy = (float)Math.Sin(ang) * 0.8f;
                    float len = (11f + 12f * grow) * ek * life;
                    PxFireLib.FlameBlade(p, bx + ux * 3f, by + uy * 3f, ux, uy, len, 3.6f, (i % 2 == 0 ? 2f : -2f), n, _seed + 320 + i, _hot, PxFireLib.Layers, 0.45f, 1.0f);
                }
            }
        }
    }
}