using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火龙（2026-12 新增的东方火龙样板特效）：一条由赤红/橙金烈焰凝成的横版火龙，龙首带角、须、鬃毛火舌，
    /// 蛇形龙身由逐节火焰鳞片推进，龙口向左喷出炽白火息、前方炸开火团，沿路飘散余烬、地面留灼痕光晕。
    /// 256×144、原点 (112, 70)、时长 3.2s 循环、30fps；纯程序化绘制，只用 PxPainter / PxFireLib，不依赖 Unity。
    /// 节奏：起势显形(0~10%)→龙行摆身(10~34%)→喷息爆燃(34~84%)→余烬消散(84~100%)。
    /// </summary>
    public sealed class PxFireDragon : IPxEffect
    {
        public const int FrameW = 256;
        public const int FrameH = 144;
        public const int FrameOx = 112;
        public const int FrameOy = 70;
        public const float Duration = 3.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("fire-dragon", "火龙",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private const float D = Duration;
        private const float Tau = (float)(Math.PI * 2.0);
        private const float HeadX = -10f;
        private const float BodyX0 = -2f;
        private const float BodyLen = 116f;
        private const float GroundY = 38f;
        private const int SpineN = 46;

        private readonly uint[] _hot;
        private readonly uint[] _emb;
        private readonly uint[] _spark;
        private readonly uint _smoke;
        private readonly int _seed;
        private readonly float _amp;
        private float _t;

        // 每帧由 Prepare 从 _t 计算出的姿态缓存（DrawBack 与 Draw 共用）
        private float _u, _life, _headY;
        private readonly float[] _sx = new float[SpineN];
        private readonly float[] _sy = new float[SpineN];
        private readonly float[] _sr = new float[SpineN];

        public PxFireDragon(uint[] palette = null, float amplitude = 1f, int seed = 11)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"),
                PxColor.Hex("#f2561d"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"),
                PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
            };
            _hot = PxFireLib.HotFirst(PxColor.Fit(pal, 9));
            _emb = new[] { _hot[1], _hot[2], _hot[4], _hot[7] };
            _spark = new[] { _hot[0], _hot[1], _hot[3], _hot[6] };
            _smoke = PxColor.Mix(PxColor.Hex("#5b5566"), _hot[6], 0.3f);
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

        /// <summary>梯形窗：a→b 淡入，c→d 淡出。</summary>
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

        /// <summary>非整数阶的分形噪声，给火舌做抖动。</summary>
        private static float Fbm(float x, float seed)
        {
            float a = (float)Math.Sin(x * 1.37f + seed * 3.1f) * 0.55f;
            a += (float)Math.Sin(x * 2.91f - seed * 1.7f + 1.3f) * 0.3f;
            a += (float)Math.Sin(x * 5.53f + seed * 0.9f + 2.1f) * 0.15f;
            return a;
        }

        private static float SpineNoise(float rate, float seed, float off)
        {
            return Fbm(off * rate + seed * 0.61f, seed);
        }

        /// <summary>从 _t 推出整条龙的脊线姿态与可见度。</summary>
        private void Prepare()
        {
            _u = _t / D;
            float appear = Smooth(_u / 0.10f);
            float vanish = Smooth((1f - _u) / 0.12f);
            _life = appear * vanish;

            float bob = (float)Math.Sin(Tau * _u * 2f) * 2.4f + (float)Math.Sin(Tau * _u * 3f + 0.7f) * 1.0f;
            _headY = -12f + bob * _amp;

            for (int i = 0; i < SpineN; i++)
            {
                float s = i / (float)(SpineN - 1);
                float x = BodyX0 + BodyLen * s;
                float env = Smooth(s / 0.12f) * Smooth((1f - s * 0.92f) / 0.2f);
                float phase = Tau * (s * 1.30f - _u * 1.65f);
                float w = (float)Math.Sin(phase);
                w += 0.25f * (float)Math.Sin(Tau * (s * 2.6f - _u * 2.1f) + 1.1f);
                float amp = (2.6f + 12.5f * (float)Math.Pow(s, 0.85f)) * env * _amp;
                float y = _headY + w * amp;
                float r;
                if (s < 0.14f) r = 8.6f + 2.2f * (s / 0.14f);
                else r = 1.5f + 9.3f * (float)Math.Pow((1f - s) / 0.86f, 0.72f);
                r *= 0.90f + 0.10f * (float)Math.Sin(Tau * (s * 8.5f - _u * 5f) + 0.3f);
                _sx[i] = x; _sy[i] = y; _sr[i] = r;
            }
        }

        private void SpineAt(float s, out float x, out float y, out float r)
        {
            float f = Clamp01(s) * (SpineN - 1);
            int i = (int)f;
            if (i >= SpineN - 1) { x = _sx[SpineN - 1]; y = _sy[SpineN - 1]; r = _sr[SpineN - 1]; return; }
            float k = f - i;
            x = _sx[i] + (_sx[i + 1] - _sx[i]) * k;
            y = _sy[i] + (_sy[i + 1] - _sy[i]) * k;
            r = _sr[i] + (_sr[i + 1] - _sr[i]) * k;
        }

        // ---- 背层：地面灼痕光晕 + 体侧火光 ----

        public void DrawBack(PxPainter p)
        {
            if (_life <= 0.02f) return;
            float u = _u, life = _life;
            PxFireLib.NoiseFn n = PxFireLib.LoopNoiseAt(_t, D);

            // 地面灼痕光晕：沿龙身路径铺一串暗红→橙的光斑
            float gk = life * (0.55f + 0.45f * (float)Math.Sin(Tau * u * 3f) * 0.2f);
            for (int i = 0; i <= 9; i++)
            {
                float s = i / 9f;
                SpineAt(0.05f + s * 0.9f, out float x, out float y, out float r);
                PxFireLib.FloorLight(p, x + 6f, GroundY, 20f + 6f * r / 10f, 6.5f, _hot[3], 0.30f * gk);
                PxFireLib.FloorLight(p, x + 4f, GroundY, 11f, 3.6f, _hot[1], 0.22f * gk);
            }

            // 爆燃点地面光
            float bk = Window(u, 0.34f, 0.42f, 0.76f, 0.84f);
            float ek = Window(u, 0.42f, 0.50f, 0.72f, 0.86f);
            float bx = HeadX - 12f - 24f - bk * 12f - 12f;
            if (ek > 0.01f)
            {
                PxFireLib.FloorLight(p, bx - 14f, GroundY + 4f, 26f, 8f, _hot[3], 0.55f * ek * life);
                PxFireLib.FloorLight(p, bx - 14f, GroundY + 4f, 14f, 4.5f, _hot[1], 0.35f * ek * life);
            }

            // 体侧暖光：让龙身像一团活火而非剪影
            for (int i = 4; i < SpineN; i += 4)
            {
                p.Glow(_sx[i], _sy[i], _sr[i] * 2.3f + 3f, _hot[3], 0.07f * life);
            }
            // 龙首与鬃毛火光
            p.Glow(HeadX, _headY - 2f, 24f, _hot[4], 0.10f * life);
            // 喷息通道的暖雾
            if (bk > 0.02f)
            {
                float mx = HeadX - 14f, my = _headY + 3f;
                for (int i = 0; i < 5; i++)
                {
                    float k = i / 4f;
                    p.Glow(mx - 8f - k * 34f, my + 1f + (float)Math.Sin(Tau * (u * 4f + k)) * 1.5f,
                        12f + 8f * k, _hot[4], 0.14f * bk * life);
                }
            }
        }

        // ---- 前层：龙身、龙首、喷息与爆燃、余烬 ----

        public void Draw(PxPainter p)
        {
            if (_life <= 0.02f) return;
            float u = _u, life = _life;
            PxFireLib.NoiseFn n = PxFireLib.LoopNoiseAt(_t, D);

            DrawTail(p, n, u, life);
            DrawBody(p, n, u, life);
            DrawDorsalMane(p, n, u, life);
            DrawEmbers(p, u, life);
            DrawHead(p, n, u, life);
            DrawBreath(p, n, u, life);
            DrawExplosion(p, n, u, life);
            DrawForeEmbers(p, u, life);
        }

        /// <summary>龙尾：三股向后上方甩出的火流。</summary>
        private void DrawTail(PxPainter p, PxFireLib.NoiseFn n, float u, float life)
        {
            SpineAt(1f, out float tx, out float ty, out float tr);
            float wave = (float)Math.Sin(Tau * (u * 1.65f - 1.30f));
            float len = (13f + 3f * wave) * life;
            PxFireLib.FlameBlade(p, tx, ty, 1f, -0.20f + 0.18f * wave, len, 4.2f, -7f, n, _seed + 71, _hot, PxFireLib.BigLayers, 0.5f, 1.3f);
            PxFireLib.FlameBlade(p, tx - 4f, ty - 1f, 0.94f, -0.42f, len * 0.72f, 3.2f, -5f, n, _seed + 72, _hot, PxFireLib.Layers, 0.4f, 1.1f);
            PxFireLib.FlameBlade(p, tx - 3f, ty + 2f, 0.96f, 0.10f, len * 0.62f, 3.0f, 4f, n, _seed + 73, _hot, PxFireLib.Layers, 0.4f, 1.1f);
            p.Solid(tx, ty, tr + 1.2f, _hot[2]);
            p.Solid(tx, ty, tr * 0.55f, _hot[0]);
        }

        /// <summary>蛇形龙身：从尾到头叠三层火体，再逐节画火焰鳞片与腹甲亮纹。</summary>
        private void DrawBody(PxPainter p, PxFireLib.NoiseFn n, float u, float life)
        {
            for (int i = SpineN - 1; i >= 0; i--)
            {
                float s = i / (float)(SpineN - 1);
                float x = _sx[i], y = _sy[i];
                float r = _sr[i] * (0.55f + 0.45f * life);
                float flick = 0.86f + 0.14f * (float)Math.Sin(Tau * (s * 5.3f - u * 4.2f) + i * 0.7f);
                float R = r * flick;
                p.Solid(x, y, R, _hot[8]);
                p.Solid(x - 0.4f, y - 0.5f, R * 0.84f, _hot[5]);
                p.Solid(x - 0.8f, y - 0.9f, R * 0.60f, _hot[3]);
                p.Solid(x - 1.0f, y - 1.2f, R * 0.34f, _hot[1]);
                if (s < 0.55f) p.Solid(x - 1.1f, y - 1.4f, R * 0.14f, _hot[0]);
            }

            // 火焰鳞片：沿脊背上下交错的亮色人字纹，像鳞片一节节向后掀
            for (int i = 3; i < SpineN - 4; i += 2)
            {
                float s = i / (float)(SpineN - 1);
                float x = _sx[i], y = _sy[i], r = _sr[i];
                float dx = _sx[i + 1] - _sx[i - 1];
                float dy = _sy[i + 1] - _sy[i - 1];
                float dl = (float)Math.Sqrt(dx * dx + dy * dy);
                if (dl < 0.001f) continue;
                dx /= dl; dy /= dl;
                float nx = -dy, ny = dx;
                float top = r * 0.78f;
                float side = r * 0.62f;
                uint bright = (i % 4 == 1) ? _hot[0] : _hot[1];
                uint rim = _hot[3];
                // 上侧鳞：从背顶向前下方划一个钩
                float ax = x + nx * top, ay = y + ny * top;
                float bx2 = x - dx * 3.6f + nx * (top * 0.42f), by2 = y - dy * 3.6f + ny * (top * 0.42f);
                float cx2 = x - dx * 5.2f + nx * (top * 0.92f), cy2 = y - dy * 5.2f + ny * (top * 0.92f);
                p.Line(ax, ay, bx2, by2, bright);
                p.Line(bx2, by2, cx2, cy2, rim);
                // 下侧鳞：腹面稍暗的镜像钩
                float ax2 = x - nx * (r * 0.55f), ay2 = y - ny * (r * 0.55f);
                float bx3 = x - dx * 3.0f - nx * side * 0.28f, by3 = y - dy * 3.0f - ny * side * 0.28f;
                float cx3 = x - dx * 4.4f - nx * side * 0.66f, cy3 = y - dy * 4.4f - ny * side * 0.66f;
                p.Line(ax2, ay2, bx3, by3, _hot[2]);
                p.Line(bx3, by3, cx3, cy3, _hot[4]);
                // 脊背中线的一粒金点
                if (i % 4 == 3) p.Px(x + nx * (top + 0.6f), y + ny * (top + 0.6f), _hot[0]);
            }

            // 腹下拖曳的火苗：每隔几节往下舔一小口
            for (int i = 6; i < SpineN - 6; i += 6)
            {
                float s = i / (float)(SpineN - 1);
                float x = _sx[i], y = _sy[i], r = _sr[i];
                float h = (5.5f + 4.0f * (float)Math.Sin(Tau * (s * 3.1f - u * 3f) + i)) * life;
                PxFireLib.FlameTongue(p, x, y + r * 0.75f, h, 2.4f, -3f, n, _seed + 30 + i, _hot, PxFireLib.Layers, 0.4f, 0.9f);
            }
        }

        /// <summary>背脊鬃焰：一列向后上方斜倒的火舌，随游走逐根呼吸。</summary>
        private void DrawDorsalMane(PxPainter p, PxFireLib.NoiseFn n, float u, float life)
        {
            for (int j = 0; j < 16; j++)
            {
                float s = 0.05f + j * 0.052f;
                SpineAt(s, out float x, out float y, out float r);
                float wob = (float)Math.Sin(Tau * (u * 2.2f + j * 0.23f));
                float h = (7f + 9f * (1f - s * 0.55f) + 3f * wob) * life;
                float sxTip = 4f + 3f * (float)Math.Sin(Tau * (u * 1.5f + j * 0.17f));
                PxFireLib.FlameTongue(p, x, y - r * 0.72f, h, 2.8f + 0.8f * (1f - s), sxTip, n, _seed + 10 + j, _hot, PxFireLib.BigLayers, 0.45f, 1.0f);
            }
            // 近尾几节更狂的尾焰
            for (int j = 0; j < 4; j++)
            {
                SpineAt(0.80f + j * 0.05f, out float x, out float y, out float r);
                float h = (10f + 4f * (float)Math.Sin(Tau * (u * 2.6f + j * 0.3f))) * life;
                PxFireLib.FlameBlade(p, x, y - r * 0.5f, 0.72f, -0.70f, h, 3.0f, -3f, n, _seed + 44 + j, _hot, PxFireLib.Layers, 0.4f, 1.0f);
            }
        }

        /// <summary>沿路飘散的火星余烬：从龙身各节甩出，向上后方飘升、冷却、闪灭。</summary>
        private void DrawEmbers(PxPainter p, float u, float life)
        {
            for (int i = 0; i < 26; i++)
            {
                float s0 = 0.04f + 0.92f * Hash(i, 3);
                float lifeK = Hash(i, 7);
                float k = 1f - ((u * 1.15f + Hash(i, 13)) % 1f);
                if (k <= 0.03f) continue;
                SpineAt(s0, out float x, out float y, out float r);
                float age = 1f - k;
                float vx = 6f + 14f * Hash(i, 17);
                float vy = -10f - 16f * Hash(i, 23);
                float ex = x + 4f + vx * age * 1.2f + (float)Math.Sin(Tau * (u * 2f + lifeK)) * 2.2f;
                float ey = y - r * 0.5f + vy * age - 5f * age * age;
                float size = 1.0f + 1.2f * Hash(i, 29) * k;
                PxFireLib.Ember(p, ex, ey, k * life, size, _emb, Tau * (u * 3f + lifeK));
            }
        }

        /// <summary>喷息前端与爆燃后二次迸出的亮火星。</summary>
        private void DrawForeEmbers(PxPainter p, float u, float life)
        {
            float ek = Window(u, 0.42f, 0.50f, 0.72f, 0.88f);
            if (ek <= 0.02f) return;
            float bx = HeadX - 12f - 24f - Window(u, 0.34f, 0.42f, 0.76f, 0.84f) * 12f - 12f;
            float by = _headY + 4f;
            float burst = (u - 0.42f) / 0.44f;
            for (int i = 0; i < 14; i++)
            {
                float ang = Hash(i, 41) * Tau;
                float sp = 13f + 24f * Hash(i, 47);
                float age = Clamp01(burst) * (0.5f + 0.5f * Hash(i, 53));
                float ex = bx + (float)Math.Cos(ang) * sp * age * 1.1f;
                float ey = by + (float)Math.Sin(ang) * sp * age * 0.75f + 12f * age * age;
                float k = (1f - age) * ek * life;
                if (k <= 0.04f) continue;
                PxFireLib.Spark(p, ex, ey, (float)Math.Cos(ang) * 4f, (float)Math.Sin(ang) * 3f - 2f, k, _spark);
            }
        }

        // ---- 龙首 ----

        private void DrawHead(PxPainter p, PxFireLib.NoiseFn n, float u, float life)
        {
            float hx = HeadX, hy = _headY;
            float flick = 0.90f + 0.10f * (float)Math.Sin(Tau * u * 6f);

            // 颈部接续：几颗自大到小的火球把龙身拉进龙头
            for (int i = 0; i < 4; i++)
            {
                float t = i / 3f;
                float cx = hx + 4f + t * 7f, cy = hy + 1f + t * 1f;
                float rr = (8.5f - t * 1.0f) * (0.6f + 0.4f * life);
                p.Solid(cx, cy, rr, _hot[8]);
                p.Solid(cx - 0.4f, cy - 0.5f, rr * 0.82f, _hot[5]);
                p.Solid(cx - 0.8f, cy - 0.9f, rr * 0.56f, _hot[3]);
                p.Solid(cx - 1.0f, cy - 1.2f, rr * 0.3f, _hot[1]);
            }

            // 后脑鬃毛：向右后方翻卷的一排大火舌（先画，被龙头压住根）
            float[] maneY = { -8f, -5f, -1.5f, 2f, 5.5f };
            for (int j = 0; j < maneY.Length; j++)
            {
                float wob = (float)Math.Sin(Tau * (u * 2.4f + j * 0.19f));
                float h = (13f + 6f * (float)Math.Abs(Math.Sin(j * 1.1f + 0.4f)) + 3f * wob) * life;
                PxFireLib.FlameTongue(p, hx + 7f, hy + maneY[j], h, 4.2f, 5.5f + 2.5f * wob, n, _seed + 80 + j, _hot, PxFireLib.BigLayers, 0.55f, 1.3f);
            }

            // 一对龙角（分叉鹿角形，橙金骨架 + 亮边）
            DrawAntler(p, hx + 1.5f, hy - 7f, hx + 8f, hy - 15f, hx + 17f, hy - 21f, hx + 6f, hy - 23f, true);
            DrawAntler(p, hx + 6.5f, hy - 5f, hx + 14f, hy - 12f, hx + 23f, hy - 16f, hx + 16f, hy - 20f, false);

            // 头骨主体
            float k = 0.85f + 0.15f * life;
            p.Ellipse(hx, hy, 13.5f, 9.2f * k, _hot[8]);
            p.Ellipse(hx - 0.6f, hy - 0.6f, 11.8f, 7.6f * k, _hot[5]);
            p.Ellipse(hx - 1.0f, hy - 1.1f, 8.8f, 5.2f * k, _hot[3]);
            p.Ellipse(hx - 1.2f, hy - 1.6f, 5.2f, 2.6f * k, _hot[1]);
            // 额顶金纹
            p.Line(hx - 3f, hy - 6f, hx + 4f, hy - 7.5f, _hot[1]);
            p.Px(hx - 3f, hy - 6f, _hot[0]);

            // 吻部（向左伸出的上颌）
            p.Solid(hx - 12f, hy + 1.0f, 6.4f, _hot[8]);
            p.Solid(hx - 13f, hy + 0.4f, 5.2f, _hot[5]);
            p.Solid(hx - 14f, hy - 0.2f, 3.6f, _hot[3]);
            p.Solid(hx - 14.5f, hy - 1.0f, 1.9f, _hot[1]);
            // 鼻尖上翘的一撮火
            PxFireLib.FlameTongue(p, hx - 12.5f, hy - 3.2f, 6.5f * life, 1.7f, 3.2f, n, _seed + 95, _hot, PxFireLib.Layers, 0.35f, 0.8f);
            // 鼻孔
            p.Px(hx - 17f, hy - 0.6f, _hot[8]);
            p.Px(hx - 16.4f, hy - 1.0f, _hot[7]);

            // 下颌与牙
            p.Solid(hx - 9.5f, hy + 4.0f, 4.6f, _hot[8]);
            p.Solid(hx - 10.5f, hy + 4.0f, 3.4f, _hot[5]);
            p.Solid(hx - 12.5f, hy + 3.6f, 2.2f, _hot[3]);
            p.Line(hx - 16.5f, hy + 4.2f, hx - 5f, hy + 6.2f, _hot[6]);
            p.Px(hx - 15f, hy + 3.6f, _hot[0]);
            p.Px(hx - 12f, hy + 3.9f, _hot[0]);
            p.Px(hx - 9f, hy + 4.4f, _hot[0]);
            p.Px(hx - 6.5f, hy + 4.9f, _hot[1]);
            // 口腔内的一点炽光
            p.Line(hx - 15.5f, hy + 2.2f, hx - 8f, hy + 2.8f, _hot[3]);

            // 龙目：金色瞳 + 白芯 + 赤眉
            p.Px(hx - 6f, hy - 3.4f, _hot[0]);
            p.Px(hx - 5f, hy - 3.4f, _hot[1]);
            p.Px(hx - 5f, hy - 2.6f, _hot[0]);
            p.Px(hx - 4f, hy - 3.0f, _hot[3]);
            p.Line(hx - 7.5f, hy - 4.6f, hx - 3.0f, hy - 4.1f, _hot[2]);
            p.Glow(hx - 5.2f, hy - 3.0f, 6f, _hot[1], 0.40f * life);

            // 龙须：两根自主伸向左侧的长须，一上一下，正弦游动
            for (int k2 = 0; k2 <= 22; k2++)
            {
                float t = k2 / 22f;
                float wx = hx - 17f - t * 22f;
                float wy1 = hy - 1.5f - t * 9f + (float)Math.Sin(t * 5.2f - Tau * u * 2.0f) * 2.8f * t;
                float wy2 = hy + 3.0f + t * 11f + (float)Math.Sin(t * 4.6f + Tau * u * 1.8f + 0.8f) * 3.0f * t;
                uint c1 = t > 0.72f ? _hot[5] : (k2 % 3 == 0 ? _hot[0] : _hot[1]);
                uint c2 = t > 0.72f ? _hot[5] : (k2 % 3 == 1 ? _hot[1] : _hot[2]);
                p.Px(wx, wy1, c1);
                p.Px(wx, wy2, c2);
                if (t > 0.25f && k2 % 2 == 0) p.Px(wx, wy1 + 1f, _hot[4]);
            }
        }

        /// <summary>一根分叉龙角：从根到主尖再到支尖，暖橙描一条、亮金压一条高光。</summary>
        private void DrawAntler(PxPainter p, float x0, float y0, float x1, float y1, float x2, float y2, float bx, float by, bool bright)
        {
            uint main = bright ? _hot[2] : _hot[3];
            uint hi = bright ? _hot[1] : _hot[2];
            uint low = _hot[6];
            DrawBone(p, x0, y0, x1, y1, 2.6f, low, main, hi);
            DrawBone(p, x1, y1, x2, y2, 1.9f, low, main, hi);
            DrawBone(p, x1, y1, bx, by, 1.5f, low, main, hi);
            p.Px(x2, y2, _hot[0]);
            p.Px(bx, by, _hot[0]);
        }

        /// <summary>粗骨线：先铺暗边、再主色、最后在偏上侧压一道高光。</summary>
        private static void DrawBone(PxPainter p, float x0, float y0, float x1, float y1, float w, uint low, uint main, uint hi)
        {
            float dx = x1 - x0, dy = y1 - y0;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            int steps = Math.Max(2, (int)Math.Ceiling(len * 1.4f));
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float x = x0 + dx * t, y = y0 + dy * t;
                p.Solid(x, y, w * 0.5f, low);
            }
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float x = x0 + dx * t, y = y0 + dy * t;
                p.Solid(x, y - 0.35f, w * 0.34f, main);
                if (i % 2 == 0) p.Px(x, y - w * 0.28f, hi);
            }
        }

        // ---- 龙口喷息 ----

        private void DrawBreath(PxPainter p, PxFireLib.NoiseFn n, float u, float life)
        {
            float bk = Window(u, 0.34f, 0.42f, 0.76f, 0.84f);
            if (bk <= 0.02f) return;
            float mx = HeadX - 16f, my = _headY + 3.2f;
            float pulse = 0.86f + 0.14f * (float)Math.Sin(Tau * u * 7f);
            float len = (48f + 8f * bk) * bk * pulse * life;
            if (len < 3f) return;

            // 外焰：暗红卷边兜底，让喷息贴着火龙本体色阶
            PxFireLib.FlameBlade(p, mx, my, -1f, 0.05f, len * 1.04f, 10.5f * bk + 2f, -4.5f, n, _seed + 100, _hot, PxFireLib.BackLayers, 1.0f, 2.2f);
            // 主焰：橙红翻卷的宽锥
            PxFireLib.FlameBlade(p, mx, my, -1f, 0.04f, len, 8.2f * bk + 1.5f, -3.5f, n, _seed + 101, _hot, PxFireLib.BigLayers, 0.85f, 1.8f);
            // 中焰：金黄的粗芯
            PxFireLib.FlameBlade(p, mx - 1f, my, -1f, 0.04f, len * 0.80f, 4.8f * bk + 0.8f, 1.8f, n, _seed + 102, _hot, PxFireLib.BigLayers, 0.55f, 1.2f);
            // 白热核心
            PxFireLib.FlameBlade(p, mx - 1f, my + 0.2f, -1f, 0.04f, len * 0.62f, 2.3f * bk + 0.3f, 0f, n, _seed + 103, _hot, PxFireLib.Layers, 0.3f, 0.6f);

            // 喷流两侧被卷起的小火舌，打破光锥的对称感
            for (int i = 0; i < 5; i++)
            {
                float t = 0.16f + i * 0.15f;
                float px = mx - t * len;
                float py = my + (float)Math.Sin(Tau * (u * 3f + i * 0.27f)) * (1.5f + 3.5f * t);
                float side = (i % 2 == 0) ? -1f : 1f;
                float ang = side * (0.55f + 0.25f * (float)Math.Sin(Tau * (u * 2.4f + i * 0.31f)));
                float tl = (8f + 6f * (1f - t)) * bk * life;
                PxFireLib.FlameBlade(p, px, py, -1f, ang, tl, 3.0f, side * 2.5f, n, _seed + 106 + i, _hot, PxFireLib.Layers, 0.4f, 1.0f);
            }

            // 喷流中段几颗前推的亮斑，表现“一阵阵涌”
            for (int i = 0; i < 4; i++)
            {
                float t = ((i / 4f) + u * 1.8f) % 1f;
                if (t > 0.9f) continue;
                float px = mx - 4f - t * len * 0.85f;
                float py = my + 1f + (float)Math.Sin(Tau * (t * 2.5f - u * 3f) + i) * (1.0f + 2.5f * t);
                float size = (2.2f + 2.8f * t) * bk * life;
                if (size < 1f) continue;
                p.Solid(px, py, size, _hot[3]);
                p.Solid(px - 0.3f, py - 0.4f, size * 0.62f, _hot[1]);
                p.Solid(px - 0.5f, py - 0.6f, size * 0.28f, _hot[0]);
            }

            // 口中的白炽闪光
            p.Solid(mx + 1f, my, (3.6f + 1.2f * (float)Math.Sin(Tau * u * 9f)) * bk * life, _hot[1]);
            p.Solid(mx + 0.5f, my - 0.2f, 2.2f * bk * life, _hot[0]);
        }

        // ---- 前方爆燃火团 ----

        private void DrawExplosion(PxPainter p, PxFireLib.NoiseFn n, float u, float life)
        {
            float ek = Window(u, 0.42f, 0.50f, 0.72f, 0.86f);
            if (ek <= 0.02f) return;
            float bk = Window(u, 0.34f, 0.42f, 0.76f, 0.84f);
            float bx = HeadX - 12f - 24f - bk * 12f - 12f;
            float by = _headY + 4f;
            float grow = Clamp01((u - 0.42f) / 0.30f);
            float cool = Clamp01((u - 0.52f) / 0.34f);

            // 中心白核（前半段最亮）
            float flash = (1f - grow) * ek;
            if (flash > 0.03f)
            {
                p.Disc(bx, by, 5f + 5f * grow, _hot[2], 0.70f * flash * life);
                p.Disc(bx, by, 3f + 2.5f * grow, _hot[0], 0.85f * flash * life);
            }

            // 向四周翻卷的火团（越往外越年轻越白，中心越老越红）
            for (int i = 0; i < 12; i++)
            {
                float ang = i / 12f * Tau + 0.35f + Hash(i, 61) * 0.4f;
                float sp = 0.45f + 0.55f * Hash(i, 67);
                float rr = (5f + 12f * grow * sp) * (0.9f + 0.1f * ek);
                float x = bx + (float)Math.Cos(ang) * rr * 1.15f;
                float y = by + (float)Math.Sin(ang) * rr * 0.82f - 2f * grow;
                float kk = Clamp01(0.92f - cool * (0.78f + 0.26f * sp) + Hash(i, 71) * 0.18f);
                float size = (5.5f + 4.5f * sp) * (0.55f + 0.45f * ek) * (1f - 0.35f * cool) * life;
                if (size < 1.2f || kk <= 0.16f) continue;
                PxFireLib.FirePuff(p, x, y, kk, size, grow, _hot, 0.22f, (float)Math.Cos(ang) * 0.5f, -1f);
            }

            // 火团上方被掀起的烟
            if (cool > 0.15f)
            {
                for (int i = 0; i < 4; i++)
                {
                    float t = (cool * 0.9f + i * 0.22f) % 1f;
                    float x = bx + (i - 1.5f) * 5f + (float)Math.Sin(Tau * (u * 2f + i * 0.3f)) * 3f;
                    float y = by - 6f - t * 16f;
                    PxFireLib.SmokePuff(p, x, y, 1f - t, 5f + 3f * t, _smoke, false, 0.52f * ek * life);
                }
            }

            // 爆心向外炸出的火舌
            if (grow < 0.85f)
            {
                for (int i = 0; i < 7; i++)
                {
                    float ang = i / 7f * Tau + 0.2f;
                    float ux = (float)Math.Cos(ang), uy = (float)Math.Sin(ang) * 0.8f;
                    float len = (10f + 12f * grow) * ek * life;
                    PxFireLib.FlameBlade(p, bx + ux * 3f, by + uy * 3f, ux, uy, len, 3.4f, (i % 2 == 0 ? 2f : -2f), n, _seed + 120 + i, _hot, PxFireLib.Layers, 0.45f, 1.0f);
                }
            }
        }
    }
}