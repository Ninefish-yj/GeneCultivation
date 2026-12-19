using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚天落·Skyburn Fall（px-tech-fentian）：WorldBox 单位逐帧动作重做。
    /// 动作母题：抬手指天召来一颗陨石自天幕砸落，落地大冲击。
    /// 关键姿态链：立身（预备）→ 右臂缓抬指天、双臂上举后仰蓄势 → 扎稳迎击（发力定格：双腿开立、
    /// 双臂压弯）→ 撞击白闪（Impact + 震屏 + 贴地冲击环 + 放射火星 + 碎石抛飞）→ 收臂回弹立身，
    /// 坑穴余火与余烬旋升消散（余韵）。
    /// 272×232、原点 (150,208)、5.0s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechFentian : IPxEffect
    {
        public const int FrameW = 272;
        public const int FrameH = 232;
        public const int FrameOx = 150;
        public const int FrameOy = 208;
        public const float Duration = 5f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-fentian", "焚天落·Skyburn Fall",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float Dur = 5f;
        private const float RaiseAt = 0.12f;   // 抬手起势
        private const float CrackAt = 0.35f;   // 天幕裂口绽开
        private const float DropAt = 0.70f;    // 陨石离天幕砸落
        private const float HitAt = 1.60f;     // 落地大冲击
        private const float GoneAt = 4.20f;    // 余韵收尾淡出

        private const float FromX = -34f, FromY = -138f;
        private const float ToX = -4f, ToY = -2f;

        private static readonly uint[] RockPalette =
        {
            PxColor.Hex("#120E0C"), PxColor.Hex("#2A1E18"), PxColor.Hex("#463026"), PxColor.Hex("#6A4A3A")
        };

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f,  0f, -16f,  0f, -16f,  0f,  16f,  0f, -12f,  0f, 12f,  0f, 1.00f, // 立身
            0.060f,  0f, -16f,  0f, -18f,  0f,  60f,  0f, -12f,  0f, 12f,  0f, 0.98f, // 右臂缓抬
            0.140f,  0f, -16f,  4f, -22f,  0f, 175f, -8f, -14f,  4f, 14f, -4f, 0.96f, // 右臂指天
            0.260f,  0f, -16f, 10f, -150f,-10f, 162f, -8f, -18f,  6f, 18f, -6f, 0.92f, // 双臂上举后仰
            0.300f,  0f, -16f, 12f, -130f,  0f,  40f, 20f, -24f,  8f, 24f, -8f, 1.04f, // 扎稳迎击
            0.360f,  0f, -16f,  8f, -120f,  6f,  32f, 24f, -26f, 10f, 26f,-10f, 1.02f, // 撞击定格
            0.500f,  0f, -16f,  3f, -40f,  0f,  30f, 10f, -16f,  5f, 16f, -5f, 0.98f, // 收臂回弹
            0.750f,  0f, -16f,  1f, -18f,  0f,  18f,  0f, -13f,  2f, 13f, -2f, 0.99f, // 垂臂
            1.000f,  0f, -16f,  0f, -16f,  0f,  16f,  0f, -12f,  0f, 12f,  0f, 1.00f,
        };

        // 体温（0 灰 → 1 白热）：蓄势渐热 → 撞击到顶 → 冷却回灰
        private static readonly float[] HeatKeys =
        {
            0.000f, 0.08f, 0.140f, 0.30f, 0.260f, 0.55f, 0.300f, 0.95f,
            0.360f, 0.85f, 0.500f, 0.25f, 1.000f, 0.05f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.85f, 0.360f, 0.95f, 0.800f, 0.60f, 0.950f, 0.25f, 1.000f, 0.07f
        };

        private readonly uint[] _hot;
        private readonly uint[] _rk;
        private readonly uint[] _spark;
        private readonly int _seed;
        private float _t;

        public PxTechFentian(uint[] palette = null, int seed = 9)
        {
            _hot = PxFireLib.HotFirst(PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#2A1208"), PxColor.Hex("#7A2E10"), PxColor.Hex("#D05A18"), PxColor.Hex("#FF8A2A"),
                PxColor.Hex("#FFB85C"), PxColor.Hex("#FFE0AC"), PxColor.Hex("#FFE26B"), PxColor.Hex("#FFF3D8"),
                PxColor.Hex("#FFFFFF")
            }, 9));
            _rk = RockPalette;
            _spark = new[] { _hot[0], _hot[2], _hot[3], _hot[5] };
            _seed = seed * 11 + 3;
        }

        public void Update(float dt) { _t += dt; }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        /// <summary>陨石轨迹：天幕现形 → 越接近落地越加速砸到落点。</summary>
        private void MeteorPos(float tt, out float x, out float y)
        {
            if (tt < DropAt) { x = FromX; y = FromY; return; }
            float u = PxMath.Clamp((tt - DropAt) / (HitAt - DropAt));
            float k = PxMath.InQuad(u) * 0.35f + u * 0.65f;
            x = FromX + (ToX - FromX) * k;
            y = FromY + (ToY - FromY) * k;
        }

        // ======================= 背层：天幕裂口、坑穴、背烟 =======================

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            DrawSkyCrack(p, t);
            DrawCrater(p, t);
            DrawBackDust(p, t);
        }

        /// <summary>天幕锯齿暗缝：陨石穿出前先裂开一道，随落石穿过闭合。</summary>
        private void DrawSkyCrack(PxPainter p, float t)
        {
            if (t > HitAt) return;
            float open = PxMath.Clamp(PxMath.Seg(t, CrackAt, DropAt + 0.05f));
            if (open <= 0.01f) return;
            const int N = 6;
            float px = -58f, py = -112f;
            for (int i = 1; i <= N; i++)
            {
                float u = i / (float)N;
                float x = -58f + 62f * u + PxStick.HS(_seed, i, 1) * 5f;
                float y = -112f - 16f * u + PxStick.HS(_seed, i, 2) * 5f;
                p.Line(px, py, x, y, _rk[0], 0.85f * open);
                px = x; py = y;
            }
            // 缝沿一点暗红透光
            p.Glow(FromX, FromY, 14f, _hot[3], 0.30f * open);
            p.Dot(FromX, FromY, _hot[1], 0.7f * open);
        }

        /// <summary>砸出的坑：坑穴积着冷却成焦的热岩，坑口一圈翻起的碎地。</summary>
        private void DrawCrater(PxPainter p, float t)
        {
            if (t < HitAt) return;
            float age = t - HitAt;
            float end = 1f - PxMath.Smooth(Dur - 0.85f, Dur - 0.15f, t);
            if (end <= 0f) return;
            PxCharBrush.Patch(p, 0f, -0.5f, 34f, 5.6f, _seed + 5, _rk[0], _rk[1], _hot[3],
                Math.Max(0f, 1f - age / 2.6f) * end);
            PxCharBrush.Cracks(p, 0f, 0f, 30f, 4.5f, _seed + 9, _hot[4], 6, 0.7f * end);
        }

        /// <summary>撞击后翻起的暖灰背尘：一团团贴地滚出，不发青。</summary>
        private void DrawBackDust(PxPainter p, float t)
        {
            if (t < HitAt) return;
            const int N = 9;
            for (int i = 0; i < N; i++)
            {
                float age = t - HitAt - 0.05f - 0.10f * PxStick.H(_seed, i, 31);
                if (age <= 0f || age > 1.7f) continue;
                float k = 1f - age / 1.7f;
                float ang = PxStick.H(_seed, i, 32) * PxStick.Tau;
                float r = 10f + 34f * PxMath.OutQuad(age / 1.2f);
                float x = (float)Math.Cos(ang) * r;
                float y = -2f - 6f * age * (0.4f + 0.6f * PxStick.H(_seed, i, 33));
                p.Blend(x, y, _rk[3], 0.22f * k);
                p.Blend(x + 1.2f, y - 1.6f, _rk[2], 0.16f * k);
            }
        }

        // ======================= 前层：WorldBox 单位 + 陨石 + 冲击定格 + 余韵 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            PxStick.Shake(t, HitAt, 0.32f, 2.8f, _seed + 21, out float shx, out float shy);

            // 1) 砸落途中的姿态错位残影（3 道淡影，拖在身后）
            float sm = PxMath.Seg(u, 0.230f, 0.300f) * (1f - PxMath.Seg(u, 0.360f, 0.440f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.075f, 3, 0.50f, uu => DrawFigureLayer(p, uu, 0.9f * sm, heat * 0.85f + 0.12f, shx, shy));

            // 2) 主体骨架
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // 3) 陨石本体 + 坠落拖尾 + 速度线（落地前）
            if (t < HitAt)
            {
                MeteorPos(t, out float mx, out float my);
                DrawMeteorTrail(p, t, mx, my);
                DrawMeteorBody(p, mx, my, 1f);
                if (t > DropAt)
                {
                    PxStick.SpeedLines(p, mx - 4f, my - 8f, 0f, 1f, 30f, 13f, 7,
                        _seed + 31, _hot[3], 0.55f * (1f - PxMath.Seg(t, HitAt - 0.12f, HitAt)));
                }
            }
            else
            {
                // 石核半埋在坑里，慢慢冷下来
                float cool = PxMath.Clamp((t - HitAt) / 2.8f);
                float end = 1f - PxMath.Smooth(Dur - 1.1f, Dur - 0.2f, t);
                if (end > 0f)
                {
                    DrawMeteorBody(p, 0f, -1f, end * (1f - 0.4f * cool));
                    p.Glow(0f, -2f, 20f, _hot[3], 0.34f * (1f - cool) * end);
                }
            }

            // 4) 落地大冲击定格（白闪锯齿爆 + 放射 + 贴地环）
            PxStick.Impact(p, shx, -4f + shy, t, HitAt, 34f, 0.55f, _hot[0], _hot[2], _hot[1],
                _seed + 41, 10, 0.24f);
            DrawShockRing(p, t, shx, shy);

            // 5) 径向火星 + 抛飞碎石 + 坑穴余火
            PxStick.Sparks(p, 0f, -4f, t, HitAt + 0.04f, 0.85f, 30,
                -2.75f, -0.15f, 55f, 190f, 300f, _seed + 51, _spark, 1f, 1.4f, -1f);
            PxStick.Shards(p, 0f, -2f, t - HitAt, 12, -2.6f, -0.5f, 42f, 115f, 340f,
                _seed + 61, 2.3f, _rk[2], _rk[0], 1f, 1f, -1f, 0.62f);
            DrawCraterFire(p, t);

            // 6) 余韵：旋升余烬
            DrawRisingEmbers(p, t);
        }

        /// <summary>画一层骨架（heat 定色：灰 → 暗红 → 橙 → 白热）。</summary>
        private void DrawFigureLayer(PxPainter p, float u, float alpha, float heat, float shx, float shy)
        {
            PxStick.Figure pose = PxStick.SamplePose(u, PoseKeys);
            pose.Hx += shx;
            pose.Hy += shy;
            uint body = HeatColor(_hot, heat);
            uint core = heat > 0.45f ? (heat > 0.82f ? _hot[0] : _hot[1]) : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
            if (heat > 0.50f)
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 11f * pose.Scale, _hot[2], 0.20f * alpha);
        }

        /// <summary>陨石本体：棱角石体，迎火面白热、暗面裂纹、深色描边。</summary>
        private void DrawMeteorBody(PxPainter p, float x, float y, float alpha)
        {
            if (alpha <= 0.01f) return;
            const float R = 6.5f;
            var pts = new float[5][];
            for (int i = 0; i < 5; i++)
            {
                float ang = PxStick.Tau * i / 5f + 0.3f;
                float rr = R * (0.82f + 0.30f * PxStick.H(_seed, i, 5));
                pts[i] = new[] { x + (float)Math.Cos(ang) * rr, y + (float)Math.Sin(ang) * rr };
            }
            p.Poly(pts, _rk[0], alpha);
            // 迎火（朝下）热面
            var hot = new[]
            {
                new[] { x - R * 0.5f, y - R * 0.2f },
                new[] { x + R * 0.5f, y - R * 0.2f },
                new[] { x + R * 0.3f, y + R * 0.7f },
                new[] { x - R * 0.3f, y + R * 0.7f }
            };
            p.Poly(hot, _hot[3], 0.95f * alpha);
            p.Dot(x - 1f, y + 1f, _hot[1], 0.9f * alpha);
            p.Glow(x, y, 18f, _hot[3], 0.34f * alpha);
        }

        /// <summary>坠落拖尾：错开几帧的断开火团 + 火星，不是直线尾焰。</summary>
        private void DrawMeteorTrail(PxPainter p, float t, float mx, float my)
        {
            if (t < DropAt) return;
            const int N = 5;
            for (int i = 0; i < N; i++)
            {
                float lag = 0.055f * (i + 1);
                float age = t - DropAt - lag;
                if (age <= 0f) continue;
                MeteorPos(t - lag, out float tx, out float ty);
                float k = 1f - lag / 0.34f;
                if (k <= 0.05f) continue;
                float jx = PxStick.HS(_seed, i, 41) * 3f;
                float jy = PxStick.HS(_seed, i, 42) * 3f;
                p.Glow(tx + jx, ty + jy, 4.5f * k, _hot[3], 0.30f * k);
                p.Dot(tx + jx, ty + jy, k > 0.6f ? _hot[1] : _hot[2], 0.8f * k);
            }
            // 沿途甩出的火星
            for (int i = 0; i < 6; i++)
            {
                float age = t - DropAt - 0.08f * i;
                if (age <= 0f) continue;
                MeteorPos(t - 0.08f * i, out float sx, out float sy);
                float jx = PxStick.HS(_seed, i, 43) * 6f;
                p.Dot(sx + jx, sy + 4f, _hot[2], 0.5f * (1f - 0.14f * i));
            }
        }

        /// <summary>爆发冲击波：贴地大环外扩 + 延迟残环 + 贴地放射线。</summary>
        private void DrawShockRing(PxPainter p, float t, float shx, float shy)
        {
            float age = t - HitAt;
            if (age < 0f) return;
            float q = PxMath.Seg(age, 0f, 0.55f);
            if (q >= 1f) return;
            float e = PxMath.OutCubic(q);
            float rx = 14f + 74f * e;
            float ry = rx * 0.26f;
            float a = (float)Math.Pow(1f - q, 1.25f);
            uint c1 = q < 0.35f ? _hot[0] : q < 0.65f ? _hot[1] : _hot[3];
            PxStick.Ring(p, shx, -4f + shy, rx, ry, 4.5f - 3.0f * q, c1, a, 0f, 0f, 0);

            float q2 = PxMath.Seg(age - 0.07f, 0f, 0.55f);
            if (q2 > 0f && q2 < 1f)
            {
                float e2 = PxMath.OutCubic(q2);
                float rx2 = 14f + 74f * e2;
                PxStick.Ring(p, shx, -4f + shy, rx2, rx2 * 0.28f, 2.2f - 1.0f * q2, _hot[3],
                    0.55f * (float)Math.Pow(1f - q2, 1.4f), 0.18f, 0.08f, 0);
            }
            if (q < 0.5f)
                PxStick.Rays(p, shx, -4f + shy, rx * 0.92f, rx * 1.22f + 12f, 12, 0f, PxStick.Tau,
                    _seed + 71, _hot[2], 0.8f * (1f - q * 2f), 0.28f, 0.35f);
        }

        /// <summary>坑穴余火：一圈低舌快舔 + 池心一簇高舌慢呼吸。</summary>
        private void DrawCraterFire(PxPainter p, float t)
        {
            float k = PxStick.Pulse(t, HitAt + 0.06f, 0.10f, 0.14f, 0.60f);
            if (k <= 0.02f) return;
            const int N = 10;
            for (int i = 0; i < N; i++)
            {
                float ang = PxStick.Tau * i / N + 0.21f;
                float rr = 16f + 6f * PxStick.H(_seed, i, 51);
                float x = (float)Math.Cos(ang) * rr;
                float y = -2f + (float)Math.Sin(ang) * rr * 0.26f;
                float h = (4f + 7f * PxStick.H(_seed, i, 52)) * k;
                PxFlameBrush.Tongue(p, x, y, h, 1.6f, 0.25f * (float)Math.Cos(ang) + 0.2f,
                    _seed + 300 + i, t, _hot, 0.35f);
            }
            PxFlameBrush.Tongue(p, 0f, -1f, 10f * k, 2.4f, 0f, _seed + 330, t, _hot, 0.6f);
        }

        /// <summary>余韵：从坑面旋升的余烬，收尾淡出。</summary>
        private void DrawRisingEmbers(PxPainter p, float t)
        {
            if (t < HitAt) return;
            float fadeEnd = 1f - PxMath.Seg(t, GoneAt + 0.25f, Dur);
            if (fadeEnd <= 0.01f) fadeEnd = 0.18f;
            const int N = 26;
            for (int i = 0; i < N; i++)
            {
                float life = 0.85f + 0.75f * PxStick.H(_seed, i, 61);
                float delay = 0.92f * PxStick.H(_seed, i, 62);
                float age = t - HitAt - delay;
                if (age <= 0f) continue;
                float cyc = (age % life) / life;
                float k = (1f - cyc) * fadeEnd;
                if (k <= 0.03f) continue;
                float ang = PxStick.H(_seed, i, 63) * PxStick.Tau;
                float r0 = 8f + 40f * PxStick.H(_seed, i, 64);
                float x = (float)Math.Cos(ang) * r0 * (0.55f + 0.45f * cyc) + 5f * (float)Math.Sin(cyc * 7f + i);
                float y = -10f - (24f + 50f * PxStick.H(_seed, i, 65)) * cyc;
                PxEmberBrush.Ember(p, x, y, k, 1.0f + 0.6f * PxStick.H(_seed, i, 66), _spark, 0.5f);
            }
        }
    }
}
