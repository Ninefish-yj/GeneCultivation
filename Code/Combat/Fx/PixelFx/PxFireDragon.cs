using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火龙（2026-12 东方火龙样板特效，v3 像素精灵龙）：不再用火焰笔触堆身体，改为原创像素美术部件拼装的
    /// 横版火龙——大龙首（鹿角/长须/鬃毛/牙齿/金目/上翘鼻，见 PxFireDragonArt）+ 颈/躯干/尾节段沿 S 形样条
    /// 依次跟随并随切线旋转（鳞片、背鳍棘、腹鳞板）+ 前后四只带爪龙足 + 尾鬃，附龙口喷息、爆燃火团、余烬与灼痕。
    /// 320×176、原点 (140, 94)、时长 3.2s 循环、30fps；纯 PxPainter 逐像素，无 UnityEngine 依赖。
    /// 节奏：起势显形(0~10%)→龙行摆身(10~34%)→喷息爆燃(34~84%)→余烬消散(84~100%)。
    /// </summary>
    public sealed class PxFireDragon : IPxEffect
    {
        public const int FrameW = 320;
        public const int FrameH = 176;
        public const int FrameOx = 140;
        public const int FrameOy = 94;
        public const float Duration = 3.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("fire-dragon", "火龙",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private const float D = Duration;
        private const float Tau = (float)(Math.PI * 2.0);
        private const float GroundY = 50f;
        private const int PathN = 240;
        private const int CtrlN = 9;

        // 躯干样条控制点（局部坐标，龙首朝左）：粗颈→上扬→俯冲→探底→回挑→收尾的 S 形双弯
        private static readonly float[][] Ctrl =
        {
            new[] { 26f, 0f }, new[] { 44f, -14f }, new[] { 63f, -30f }, new[] { 84f, -29f },
            new[] { 100f, -11f }, new[] { 104f, 11f }, new[] { 117f, 26f }, new[] { 128f, 20f }, new[] { 134f, 5f }
        };

        // 段位分布：3 颈节 + 8 躯干节 + 3 尾节，百分比沿脊线弧长
        private static readonly float[] NeckAt = { 0.065f, 0.135f, 0.205f };
        private static readonly float[] BodyAt = { 0.275f, 0.350f, 0.425f, 0.500f, 0.575f, 0.650f, 0.720f, 0.785f };
        private static readonly string[][] BodyArt = { PxFireDragonArt.SegA, PxFireDragonArt.SegB, PxFireDragonArt.SegC, PxFireDragonArt.SegB, PxFireDragonArt.SegA, PxFireDragonArt.SegC, PxFireDragonArt.SegB, PxFireDragonArt.SegA };
        private static readonly float[] TailAt = { 0.845f, 0.895f, 0.940f };
        private static readonly string[][] TailArt = { PxFireDragonArt.SegT1, PxFireDragonArt.SegT2, PxFireDragonArt.SegT3 };

        private readonly uint[] _hot;
        private readonly uint _outline;
        private readonly uint _darkMix;
        private readonly uint _smoke;
        private readonly uint[] _emb;
        private readonly uint[] _spark;
        private readonly float[] _px = new float[PathN];
        private readonly float[] _py = new float[PathN];
        private readonly float[] _tx = new float[PathN];
        private readonly float[] _ty = new float[PathN];
        private readonly float[] _cum = new float[PathN];
        private readonly float _amp;
        private readonly int _seed;
        private float _t, _total;

        private float _u, _life, _breathK, _burstK, _expK;
        private float _hx, _hy, _hAng, _mx, _my, _ex, _ey, _bx, _by;

        public PxFireDragon(uint[] palette = null, float amplitude = 1f, int seed = 11)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"),
                PxColor.Hex("#f2561d"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"),
                PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
            };
            _hot = PxFireLib.HotFirst(PxColor.Fit(pal, 9));
            _outline = PxColor.Hex("#160607");
            _darkMix = PxColor.Hex("#3a0b0a");
            _smoke = PxColor.Mix(PxColor.Hex("#5b5566"), _hot[6], 0.3f);
            _emb = new[] { _hot[1], _hot[2], _hot[4], _hot[7] };
            _spark = new[] { _hot[0], _hot[1], _hot[3], _hot[6] };
            _amp = amplitude;
            _seed = seed;
            BuildPath(0f);
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        // ---- 工具 ----

        private static float Clamp01(float x) { return x < 0f ? 0f : x > 1f ? 1f : x; }
        private static float Smooth(float x) { x = Clamp01(x); return x * x * (3f - 2f * x); }
        private static float Lerp(float a, float b, float t) { return a + (b - a) * t; }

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

        private static float Catmull(float p0, float p1, float p2, float p3, float t)
        {
            float t2 = t * t, t3 = t2 * t;
            return 0.5f * ((2f * p1) + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
        }

        /// <summary>把当前时刻的姿态（龙首/口/喷息点/样条）都算出来，DrawBack 与 Draw 共用。</summary>
        private void Prepare()
        {
            _u = _t / D;
            float u = _u;
            _life = Smooth(u / 0.10f) * Smooth((1f - u) / 0.12f);
            _breathK = Window(u, 0.34f, 0.42f, 0.76f, 0.84f);
            _burstK = Window(u, 0.42f, 0.50f, 0.72f, 0.86f);
            _expK = _burstK;

            float bob = (float)Math.Sin(Tau * u * 2f) * 2.6f + (float)Math.Sin(Tau * u * 3f + 0.7f) * 1.0f;
            _hx = 2f - 5f * _breathK;
            _hy = -14f + bob * _amp - 3f * _breathK;
            _hAng = 0.05f + 0.05f * (float)Math.Sin(Tau * u * 2f) + 0.10f * _breathK;

            // 龙口位置（龙首精灵的嘴部局部点 (-32, +7) 随头部旋转）
            float ca = (float)Math.Cos(_hAng), sa = (float)Math.Sin(_hAng);
            _mx = _hx + (-32f) * ca - 7f * sa;
            _my = _hy + (-32f) * sa + 7f * ca;
            float len = 50f * _breathK;
            _ex = _mx - ca * (len + 16f);
            _ey = _my - sa * (len + 16f) + 2f;

            BuildPath(u);
        }

        private void BuildPath(float u)
        {
            float swim = u * 1.45f;
            for (int i = 0; i < PathN; i++)
            {
                float s = i / (float)(PathN - 1);
                float f = s * (CtrlN - 1);
                int seg = Math.Min(CtrlN - 2, (int)f);
                float lt = f - seg;
                float x0 = Ctrl[Math.Max(0, seg - 1)][0], y0 = Ctrl[Math.Max(0, seg - 1)][1];
                float x1 = Ctrl[seg][0], y1 = Ctrl[seg][1];
                float x2 = Ctrl[seg + 1][0], y2 = Ctrl[seg + 1][1];
                float x3 = Ctrl[Math.Min(CtrlN - 1, seg + 2)][0], y3 = Ctrl[Math.Min(CtrlN - 1, seg + 2)][1];
                float x = Catmull(x0, x1, x2, x3, lt);
                float y = Catmull(y0, y1, y2, y3, lt);
                float env = Smooth(s / 0.12f) * (0.20f + 0.80f * s);
                float wave = (float)Math.Sin(Tau * (s * 1.55f - swim)) * (2.2f + 6.0f * s) * env;
                y += wave * _amp;
                x += (float)Math.Cos(Tau * (s * 1.55f - swim)) * 2.0f * s * env * _amp;
                _px[i] = x; _py[i] = y;
            }
            _cum[0] = 0f;
            for (int i = 1; i < PathN; i++)
            {
                float dx = _px[i] - _px[i - 1], dy = _py[i] - _py[i - 1];
                _cum[i] = _cum[i - 1] + (float)Math.Sqrt(dx * dx + dy * dy);
            }
            _total = Math.Max(1f, _cum[PathN - 1]);
            for (int i = 0; i < PathN; i++)
            {
                int a = Math.Max(0, i - 2), b = Math.Min(PathN - 1, i + 2);
                float dx = _px[b] - _px[a], dy = _py[b] - _py[a];
                float l = (float)Math.Sqrt(dx * dx + dy * dy);
                if (l < 0.0001f) { dx = 1f; dy = 0f; l = 1f; }
                _tx[i] = dx / l; _ty[i] = dy / l;
            }
        }

        /// <summary>按弧长比例取脊线上一点及其切线方向（head→tail）。</summary>
        private void At(float frac, out float x, out float y, out float tx, out float ty)
        {
            float d = Clamp01(frac) * _total;
            int lo = 0, hi = PathN - 1;
            while (hi - lo > 1)
            {
                int mid = (lo + hi) >> 1;
                if (_cum[mid] <= d) lo = mid; else hi = mid;
            }
            float seg = _cum[hi] - _cum[lo];
            float k = seg < 1e-5f ? 0f : (d - _cum[lo]) / seg;
            x = Lerp(_px[lo], _px[hi], k); y = Lerp(_py[lo], _py[hi], k);
            float ax = Lerp(_tx[lo], _tx[hi], k), ay = Lerp(_ty[lo], _ty[hi], k);
            float l = (float)Math.Sqrt(ax * ax + ay * ay);
            if (l < 1e-4f) { ax = 1f; ay = 0f; l = 1f; }
            tx = ax / l; ty = ay / l;
        }

        /// <summary>
        /// 把一张字符点阵精灵按 angle 旋转后逐像素贴到局部坐标 (tx,ty)（pivot 是精灵上的旋转支点）。
        /// 采用逆向映射 + 最近邻采样：输出像素格始终落在整像素上，不会出现旋转空洞；颜色取自 26 色板。
        /// </summary>
        private void Blit(PxPainter p, string[] rows, float pivotX, float pivotY, float tx, float ty, float angle, float darkK = 0f)
        {
            int w = rows[0].Length, h = rows.Length;
            float ca = (float)Math.Cos(angle), sa = (float)Math.Sin(angle);
            float rad = 0f;
            for (int c = 0; c < 4; c++)
            {
                float cx = (c & 1) == 0 ? -pivotX : w - pivotX;
                float cy = (c & 2) == 0 ? -pivotY : h - pivotY;
                float dd = cx * cx + cy * cy;
                if (dd > rad) rad = dd;
            }
            rad = (float)Math.Sqrt(rad) + 1f;
            int x0 = (int)Math.Floor(tx - rad), x1 = (int)Math.Ceiling(tx + rad);
            int y0 = (int)Math.Floor(ty - rad), y1 = (int)Math.Ceiling(ty + rad);
            for (int y = y0; y <= y1; y++)
            {
                float dy = y + 0.5f - ty;
                for (int x = x0; x <= x1; x++)
                {
                    float dx = x + 0.5f - tx;
                    float rx = dx * ca + dy * sa;
                    float ry = -dx * sa + dy * ca;
                    int ix = (int)Math.Floor(rx + pivotX);
                    int iy = (int)Math.Floor(ry + pivotY);
                    if (ix < 0 || iy < 0 || ix >= w || iy >= h) continue;
                    char ch = rows[iy][ix];
                    if (ch == '.') continue;
                    uint c = PxFireDragonArt.Color(ch);
                    if (c == 0u) continue;
                    if (darkK > 0f) c = PxColor.Mix(c, _darkMix, darkK);
                    p.Px(x, y, c);
                }
            }
        }

        // ---- 背层：地面灼痕、体侧火光 ----

        public void DrawBack(PxPainter p)
        {
            Prepare();
            if (_life <= 0.02f) return;
            float u = _u, life = _life;

            float gk = life * (0.85f + 0.15f * (float)Math.Sin(Tau * u * 3f));
            for (int i = 0; i <= 10; i++)
            {
                At(0.06f + (i / 10f) * 0.86f, out float x, out float y, out float tx, out float ty);
                PxFireLib.FloorLight(p, x + 4f, GroundY, 21f, 6.5f, _hot[3], 0.30f * gk);
                PxFireLib.FloorLight(p, x + 3f, GroundY, 11f, 3.4f, _hot[1], 0.20f * gk);
            }
            if (_expK > 0.01f)
            {
                PxFireLib.FloorLight(p, _ex, GroundY + 2f, 30f, 8.5f, _hot[3], 0.55f * _expK * life);
                PxFireLib.FloorLight(p, _ex, GroundY + 2f, 16f, 4.5f, _hot[1], 0.35f * _expK * life);
            }
            // 体侧一圈淡淡的暖光晕（在精灵下面，不洗掉像素轮廓）
            for (int i = 8; i < PathN; i += 16)
            {
                p.Glow(_px[i], _py[i], 17f, _hot[3], 0.06f * life);
            }
            p.Glow(_hx + 6f, _hy - 4f, 34f, _hot[4], 0.08f * life);
            if (_breathK > 0.02f)
            {
                float ca = (float)Math.Cos(_hAng), sa = (float)Math.Sin(_hAng);
                for (int i = 0; i < 5; i++)
                {
                    float k = i / 4f;
                    p.Glow(_mx - ca * (8f + k * 38f), _my - sa * (8f + k * 38f) + 1f,
                        13f + 9f * k, _hot[4], 0.13f * _breathK * life);
                }
            }
        }

        // ---- 前层：整条精灵龙 + 须 + 喷息 + 爆燃 + 余烬 ----

        public void Draw(PxPainter p)
        {
            if (_life <= 0.02f) return;
            float u = _u, life = _life;
            PxFireLib.NoiseFn n = PxFireLib.LoopNoiseAt(_t, D);
            float fadeK = 1f - Smooth((u - 0.88f) / 0.12f) * 0.85f;   // 末尾余烬消散：整体略淡

            DrawFarLegs(p, u, life, fadeK);
            DrawTuft(p, u, life);
            DrawSegments(p, u, life, fadeK);
            DrawNearLegs(p, u, life, fadeK);
            DrawEmbers(p, u, life);
            DrawHead(p, n, u, life, fadeK);
            DrawBreath(p, n, u, life);
            DrawExplosion(p, n, u, life);
            DrawForeEmbers(p, u, life);
        }

        private void DrawTuft(PxPainter p, float u, float life)
        {
            At(1f, out float x, out float y, out float tx, out float ty);
            float ang = (float)Math.Atan2(ty, tx);
            float wave = (float)Math.Sin(Tau * (u * 1.6f - 1.35f));
            float k = life;
            Blit(p, PxFireDragonArt.Tuft, 6f, 17f, x - tx * 2f, y - ty * 2f, ang + wave * 0.16f);
        }

        private void DrawSegments(PxPainter p, float u, float life, float fadeK)
        {
            float pulse = (float)Math.Sin(Tau * u * 2f);
            // 从尾向头画，前节压住后节，保证鳞/背鳍层层叠压
            for (int i = TailAt.Length - 1; i >= 0; i--)
            {
                At(TailAt[i], out float x, out float y, out float tx, out float ty);
                string[] art = TailArt[i];
                float ang = (float)Math.Atan2(ty, tx);
                float k = 0.82f + 0.18f * life;
                BlitScaled(p, art, art[0].Length * 0.5f, art.Length * 0.5f, x, y, ang, k);
            }
            for (int i = BodyAt.Length - 1; i >= 0; i--)
            {
                At(BodyAt[i], out float x, out float y, out float tx, out float ty);
                string[] art = BodyArt[i];
                float ang = (float)Math.Atan2(ty, tx);
                float k = 0.92f + 0.08f * pulse * (i % 2 == 0 ? 1f : -1f);
                BlitScaled(p, art, art[0].Length * 0.5f, art.Length * 0.5f, x, y, ang, k);
            }
            for (int i = NeckAt.Length - 1; i >= 0; i--)
            {
                At(NeckAt[i], out float x, out float y, out float tx, out float ty);
                string[] art = PxFireDragonArt.SegN;
                float ang = (float)Math.Atan2(ty, tx);
                BlitScaled(p, art, art[0].Length * 0.5f, 17f, x, y, ang, 0.95f + 0.05f * pulse);
            }
        }

        /// <summary>带缩放（粗细呼吸/龙足放大）与压暗（远侧足）的精灵贴图：逆向映射按 k 缩放源偏移后最近邻采样。</summary>
        private void BlitScaled(PxPainter p, string[] rows, float pivotX, float pivotY, float tx, float ty, float angle, float k)
        {
            BlitMixed(p, rows, pivotX, pivotY, tx, ty, angle, k, false);
        }

        private void BlitMixed(PxPainter p, string[] rows, float pivotX, float pivotY, float tx, float ty, float angle, float k, bool far)
        {
            int w = rows[0].Length, h = rows.Length;
            float ca = (float)Math.Cos(angle), sa = (float)Math.Sin(angle);
            float rad = (float)Math.Sqrt(w * w + h * h) * 0.5f * Math.Max(1f, k) + 2f;
            int x0 = (int)Math.Floor(tx - rad), x1 = (int)Math.Ceiling(tx + rad);
            int y0 = (int)Math.Floor(ty - rad), y1 = (int)Math.Ceiling(ty + rad);
            for (int y = y0; y <= y1; y++)
            {
                float dy = y + 0.5f - ty;
                for (int x = x0; x <= x1; x++)
                {
                    float dx = x + 0.5f - tx;
                    float rx = (dx * ca + dy * sa) / k;
                    float ry = (-dx * sa + dy * ca) / k;
                    int ix = (int)Math.Floor(rx + pivotX);
                    int iy = (int)Math.Floor(ry + pivotY);
                    if (ix < 0 || iy < 0 || ix >= w || iy >= h) continue;
                    char ch = rows[iy][ix];
                    if (ch == '.') continue;
                    uint c = PxFireDragonArt.Color(ch);
                    if (c == 0u) continue;
                    if (far) c = PxColor.Mix(c, _darkMix, 0.42f);
                    p.Px(x, y, c);
                }
            }
        }

        private void DrawFarLegs(PxPainter p, float u, float life, float fadeK)
        {
            // 远侧一对足：先画、整体压暗，被躯干压住根部
            At(0.395f, out float fx, out float fy, out float ftx, out float fty);
            float swF = 0.20f * (float)Math.Sin(Tau * (u * 2f + 0.42f));
            BlitMixed(p, PxFireDragonArt.LegF, 24f, 4f, fx + ftx * 2f, fy + 3f, swF + 0.05f, 1.08f, true);
            At(0.660f, out float hx, out float hy, out float htx, out float hty);
            float swH = 0.18f * (float)Math.Sin(Tau * (u * 2f + 0.92f));
            BlitMixed(p, PxFireDragonArt.LegH, 25f, 4f, hx + htx * 2f, hy + 3f, swH + 0.05f, 1.06f, true);
        }

        private void DrawNearLegs(PxPainter p, float u, float life, float fadeK)
        {
            At(0.355f, out float fx, out float fy, out float ftx, out float fty);
            float swF = 0.20f * (float)Math.Sin(Tau * (u * 2f + 0.10f));
            BlitMixed(p, PxFireDragonArt.LegF, 24f, 4f, fx, fy + 3f, swF, 1.18f, false);
            At(0.610f, out float hx, out float hy, out float htx, out float hty);
            float swH = 0.18f * (float)Math.Sin(Tau * (u * 2f + 0.60f));
            BlitMixed(p, PxFireDragonArt.LegH, 25f, 4f, hx, hy + 3f, swH, 1.16f, false);
        }

        private void DrawHead(PxPainter p, PxFireLib.NoiseFn n, float u, float life, float fadeK)
        {
            // 少许淡入淡出：显形初期略小，末尾整体淡出由余烬接替
            Blit(p, PxFireDragonArt.Head, 45f, 35f, _hx, _hy, _hAng);

            // 口内火光：喷息时白热，平时暗红喉光
            float ca = (float)Math.Cos(_hAng), sa = (float)Math.Sin(_hAng);
            if (_breathK > 0.02f)
            {
                p.Glow(_mx, _my, 10f + 6f * _breathK, _hot[2], 0.55f * _breathK);
                p.Disc(_mx + 1f, _my - 0.5f, 3.2f + 1.6f * _breathK, _hot[0], 0.9f * _breathK);
            }
            // 两条长须：从鼻端向前飘出，一上一下，随游玩与喷息摆动
            float nx0 = _hx + (-33f) * ca - (-6f) * sa;
            float ny0 = _hy + (-33f) * sa + (-6f) * ca;
            float nnx = _hx + (-33f) * ca - (0f) * sa;
            float nny = _hy + (-33f) * sa + (0f) * ca;
            DrawWhisker(p, nx0, ny0 - 1f, -1f, u, _hAng, true);
            DrawWhisker(p, nnx, nny + 2f, 1f, u, _hAng, false);
        }

        /// <summary>长须：从鼻端飘向左侧的长弧线，带暗色描边和金→白亮芯，末端收细。</summary>
        private void DrawWhisker(PxPainter p, float x0, float y0, float dirY, float u, float hAng, bool upper)
        {
            const int N = 30;
            float len = upper ? 44f : 40f;
            float wave = (float)Math.Sin(Tau * (u * 1.7f + (upper ? 0f : 0.4f)));
            float ca = (float)Math.Cos(hAng), sa = (float)Math.Sin(hAng);
            float ax = x0, ay = y0;
            float px = 0f, py = 0f;
            for (int i = 0; i <= N; i++)
            {
                float t = i / (float)N;
                float lx = -t * len;
                float ly = dirY * (t * t * (upper ? 13f : 17f)) + (float)Math.Sin(t * 4.4f + wave * 2.4f) * 2.8f * t;
                float x = ax + lx * ca - ly * sa;
                float y = ay + lx * sa + ly * ca;
                if (i > 0)
                {
                    // 暗色描边垫底（下偏 1px）
                    p.Line(px, py + 1f, x, y + 1f, _outline);
                    uint c = t > 0.80f ? _hot[5] : (i % 4 == 0 ? _hot[0] : _hot[1]);
                    p.Line(px, py, x, y, c);
                }
                px = x; py = y;
            }
            p.Px(px, py, _hot[5]);
            p.Px(x0 - 1f, y0, _hot[0]);
        }

        // ---- 余烬 / 火星 ----

        private void DrawEmbers(PxPainter p, float u, float life)
        {
            for (int i = 0; i < 28; i++)
            {
                float s0 = 0.05f + 0.90f * Hash(i, 3);
                float ph = Hash(i, 7);
                float k = 1f - ((u * 1.15f + Hash(i, 13)) % 1f);
                if (k <= 0.03f) continue;
                At(s0, out float x, out float y, out float tx, out float ty);
                float age = 1f - k;
                float vx = 6f + 14f * Hash(i, 17);
                float vy = -10f - 18f * Hash(i, 23);
                float ex = x + 4f + vx * age * 1.2f + (float)Math.Sin(Tau * (u * 2f + ph)) * 2.2f;
                float ey = y - 8f + vy * age - 5f * age * age;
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

        // ---- 龙口喷息（保留火焰笔触做火流，龙本体为像素精灵） ----

        private void DrawBreath(PxPainter p, PxFireLib.NoiseFn n, float u, float life)
        {
            float bk = _breathK;
            if (bk <= 0.02f) return;
            float ca = (float)Math.Cos(_hAng), sa = (float)Math.Sin(_hAng);
            float ux = -ca, uy = -sa + 0.04f;
            float ul = (float)Math.Sqrt(ux * ux + uy * uy);
            ux /= ul; uy /= ul;
            float mx = _mx - ca * 2f, my = _my - sa * 2f;
            float pulse = 0.86f + 0.14f * (float)Math.Sin(Tau * u * 7f);
            float len = (50f + 8f * bk) * bk * pulse * life;
            if (len < 3f) return;

            PxFireLib.FlameBlade(p, mx, my, ux, uy, len * 1.04f, 11f * bk + 2f, -5f, n, _seed + 300, _hot, PxFireLib.BackLayers, 1.0f, 2.4f);
            PxFireLib.FlameBlade(p, mx, my, ux, uy, len, 8.8f * bk + 1.5f, -4f, n, _seed + 301, _hot, PxFireLib.BigLayers, 0.9f, 2.0f);
            PxFireLib.FlameBlade(p, mx - ux * 1f, my - uy * 1f, ux, uy, len * 0.80f, 5.0f * bk + 0.8f, 2.0f, n, _seed + 302, _hot, PxFireLib.BigLayers, 0.55f, 1.3f);
            PxFireLib.FlameBlade(p, mx - ux * 1f, my - uy * 1f, ux, uy, len * 0.64f, 2.4f * bk + 0.3f, 0f, n, _seed + 303, _hot, PxFireLib.Layers, 0.3f, 0.7f);

            float nx = -uy, ny = ux;
            for (int i = 0; i < 5; i++)
            {
                float t = 0.16f + i * 0.15f;
                float px = mx + ux * t * len;
                float py = my + uy * t * len;
                float side = (i % 2 == 0) ? -1f : 1f;
                float ang = side * (0.55f + 0.25f * (float)Math.Sin(Tau * (u * 2.4f + i * 0.31f)));
                float tl = (9f + 6f * (1f - t)) * bk * life;
                float bx = ux + nx * ang, by = uy + ny * ang;
                float bl = (float)Math.Sqrt(bx * bx + by * by);
                PxFireLib.FlameBlade(p, px, py, bx / bl, by / bl, tl, 3.0f, side * 2.5f, n, _seed + 306 + i, _hot, PxFireLib.Layers, 0.4f, 1.0f);
            }
            for (int i = 0; i < 4; i++)
            {
                float t = ((i / 4f) + u * 1.8f) % 1f;
                if (t > 0.9f) continue;
                float px = mx + ux * (4f + t * len * 0.85f) + nx * ((float)Math.Sin(Tau * (t * 2.5f - u * 3f) + i) * (1.0f + 2.5f * t));
                float py = my + uy * (4f + t * len * 0.85f) + ny * ((float)Math.Sin(Tau * (t * 2.5f - u * 3f) + i) * (1.0f + 2.5f * t));
                float size = (2.4f + 3.0f * t) * bk * life;
                if (size < 1f) continue;
                p.Solid(px, py, size, _hot[3]);
                p.Solid(px - 0.3f, py - 0.4f, size * 0.62f, _hot[1]);
                p.Solid(px - 0.5f, py - 0.6f, size * 0.30f, _hot[0]);
            }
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
