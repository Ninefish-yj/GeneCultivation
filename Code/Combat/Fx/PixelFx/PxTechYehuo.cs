using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 野火·Wildfire（px-tech-yehuo）：WorldBox 单位逐帧动作重做。
    /// 动作母题：跺脚两边分头窜——WorldBox 单位提膝收臂蓄力，随即一脚踏地砸落（squash 冲击帧 + 白闪 +
    /// 贴地冲击波环 + 震屏），野火自脚下向左右两边分头窜出去：两道贴地火束沿地面外窜，
    /// 束头白热、束身错落火舌，左右两片之间留一道暗缝；窜到最远后火体参差塌下，暗红冷却斑浮现，
    /// 余烬旋升、细烟散出，收尾淡出。
    /// 关键姿态链：中立立身 → 提膝收臂蓄力 → 跺地砸落（stretch 反 squash + 错位残影 + 双脚扎稳）
    /// → 砸实定格（冲击帧 hold）→ 收腿回稳 → 贴地两片火体余温消散。
    /// 220×104、原点 (110,84)、2.6s、30fps、贴地。
    /// </summary>
    public sealed class PxTechYehuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yehuo", "野火·Wildfire", 220, 104, 110, 84, 2.6f, 30, "ground");

        private const float Dur = 2.60f;
        private const float WindupEnd = 0.26f;  // 提膝蓄力结束
        private const float HitAt = 0.42f;      // 跺地砸落 / 冲击定格
        private const float HoldEnd = 0.72f;    // 砸实定格结束
        private const float RecoverEnd = 1.30f; // 收腿回稳结束
        private const float Gone = 2.60f;

        private const float SplitStart = 0.42f; // 野火起窜
        private const float SplitEnd = 1.30f;   // 左右窜到最远
        private const float Rx = 52f;           // 火束最远端
        private const float Ry = 5.5f;          // 床面半高
        private const float Gap = 9f;           // 两片之间的暗缝半宽

        private struct Tongue
        {
            public int Patch;
            public float Ox, H, Delay, Lean;
            public int Seed;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _charCol, _emberCol, _bed, _smoke;
        private readonly Tongue[] _tongues;
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f,  0f, -16f,  0f, -20f,  0f,  20f,  0f, -14f,  4f, 14f, -4f, 1.00f, // 中立立身
            0.120f,  0f, -15f, -6f, -35f,-10f,  35f,-10f, -16f,  6f, 55f,-30f, 0.95f, // 提膝收臂蓄力
            0.280f,  0f, -10f,  8f, -45f,  0f,  45f,  0f, -28f,  8f, 28f, -8f, 0.86f, // 跺地砸落（squash）
            0.420f,  0f, -11f, 10f, -38f, -6f,  38f, -6f, -26f,  7f, 26f, -7f, 0.92f, // 砸实定格
            0.700f,  0f, -15f,  2f, -24f, -2f,  24f,  2f, -16f,  5f, 16f, -5f, 1.00f, // 收腿回稳
            1.000f,  0f, -16f,  0f, -20f,  0f,  20f,  0f, -14f,  4f, 14f, -4f, 1.00f,
        };

        // 体温（0 灰 → 1 白热）：蓄力渐热 → 砸落到顶 → 冷却回灰
        private static readonly float[] HeatKeys =
        {
            0.000f, 0.10f, 0.120f, 0.22f, 0.280f, 0.55f, 0.420f, 1.00f,
            0.700f, 0.70f, 1.000f, 0.18f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.45f, 0.120f, 0.70f, 0.420f, 1.00f, 0.700f, 0.90f,
            0.920f, 0.35f, 1.000f, 0.10f
        };

        public PxTechYehuo(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFF6D0"), PxColor.Hex("#FFDE96"), PxColor.Hex("#FFAE4E"),
                PxColor.Hex("#FF7A22"), PxColor.Hex("#C93C0C"), PxColor.Hex("#8A2808"),
                PxColor.Hex("#341007")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFF8C8"), PxColor.Hex("#FFDC7E"),
                PxColor.Hex("#FFA040"), PxColor.Hex("#E2560F")
            };
            _soot = PxColor.Hex("#3A2418");
            _charCol = PxColor.Hex("#170B06");
            _emberCol = PxColor.Hex("#B03A10");
            _bed = PxColor.Hex("#4A1809");
            _smoke = PxColor.Hex("#6B5A50");

            var r = new PxMath.Rng(seed * 23 + 7);

            // 左右两片，每片 6 条火舌；锚点在片内错开，靠外的晚起、偏矮
            _tongues = new Tongue[12];
            for (int i = 0; i < _tongues.Length; i++)
            {
                int patch = i < 6 ? -1 : 1;
                int k = i % 6;
                float u = (k + 0.5f) / 6f;
                _tongues[i] = new Tongue
                {
                    Patch = patch,
                    Ox = (u - 0.5f) * Rx * 1.5f + r.Range(-1.5f, 1.5f),
                    H = 5.5f + 7f * r.Next(),
                    Delay = SplitStart + 0.10f + 0.55f * Math.Abs(u - 0.5f) + r.Range(-0.05f, 0.08f),
                    Lean = (r.Next() - 0.5f) * 0.6f,
                    Seed = r.Int(0, 90000)
                };
            }

            _seed = seed * 13 + 7;
        }

        public void Update(float dt) { _t += dt; }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        /// <summary>某片中心横座标；s 为当前生长尺度。</summary>
        private static float PatchCenter(int patch, float s)
        {
            return patch * (Gap + Rx * 0.55f * s);
        }

        /// <summary>火束外窜进度 0→1。</summary>
        private float SplitProg()
        {
            return PxMath.Seg(_t, SplitStart, SplitEnd);
        }

        // ======================= 背层：左右两片暗红床面 =======================

        public void DrawBack(PxPainter p)
        {
            if (_t < SplitStart) return;
            float s = 0.30f + 0.70f * PxMath.Smooth(SplitStart, SplitEnd, _t);
            float cool = PxMath.Smooth(SplitEnd, Gone, _t);
            float bandK = 1f - PxMath.Smooth(Gone - 0.30f, Gone, _t);
            if (bandK <= 0.01f) return;

            for (int patch = -1; patch <= 1; patch += 2)
            {
                float cx = PatchCenter(patch, s);
                for (float y = -Ry; y <= Ry; y += 1.6f)
                {
                    for (float x = -Rx; x <= Rx; x += 2f)
                    {
                        float dx = x * patch;
                        if (Math.Abs(cx + dx) < Gap) continue; // 中间暗缝
                        float d = (dx / Rx) * (dx / Rx) + (y / Ry) * (y / Ry);
                        if (d > s * s) continue;
                        float h = PxMath.Noise((cx + x) * 0.23f + 3, (int)(y * 0.33f) + 11);
                        uint c = h < 0.45f ? _bed : h < 0.78f ? _soot : _charCol;
                        if (cool > 0.1f && h > 0.6f) c = _charCol;
                        p.Blend(cx + dx, y, c, 0.85f * bandK * (0.55f + 0.45f * (1f - cool)));
                        if (h > 0.88f) p.Px(cx + dx, y, _emberCol);
                    }
                }
            }
        }

        // ======================= 前层：跺地分窜 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            PxStick.Shake(t, HitAt, 0.26f, 2.4f, _seed + 21, out float shx, out float shy);

            // 1) 跺地贴地冲击波环：砸落后一胀一缩外扩
            DrawShockRing(p, t, shx, shy);

            // 2) 分窜火束：左右两道贴地火束外窜，束头白热
            DrawSplitStreams(p, t);

            // 3) 发力残影：砸落前后 2 个错位淡骨架
            float sm = PxMath.Seg(u, 0.180f, 0.260f) * (1f - PxMath.Seg(u, 0.360f, 0.520f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.070f, 2, 0.50f, uu => DrawFigureLayer(p, uu, 0.80f * sm * alpha, heat * 0.85f + 0.12f, shx, shy));

            // 4) 主体骨架
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // 5) 砸落白闪冲击定格（脚下）
            PxStick.Impact(p, shx, -3f + shy, t, HitAt, 17f, 0.92f, PxColor.White, _hot[2], _hot[1],
                _seed + 31, 10, 0.20f);

            // 6) 火星左右扇喷 + 棱角碎块
            PxStick.Sparks(p, shx, -3f + shy, t, HitAt, 0.50f, 16, 1.90f, 3.14f, 55f, 190f, 300f,
                _seed + 41, _spark, 1f, 1.3f, -1f);
            PxStick.Sparks(p, shx, -3f + shy, t, HitAt, 0.50f, 16, -0.15f, 1.24f, 55f, 190f, 300f,
                _seed + 42, _spark, 1f, 1.3f, -1f);
            PxStick.Shards(p, shx, -2f + shy, t - HitAt, 10, 1.60f, 4.60f, 40f, 110f, 340f, _seed + 51, 2.0f,
                _hot[4], _hot[6], 1f, 1f, -1f, 0.55f);

            // 7) 余韵：两片火体上旋余烬
            DrawRisingEmbers(p, t);
        }

        private void DrawFigureLayer(PxPainter p, float u, float alpha, float heat, float shx, float shy)
        {
            PxStick.Figure pose = PxStick.SamplePose(u, PoseKeys);
            pose.Hx += shx;
            pose.Hy += shy;
            uint body = HeatColor(_hot, heat);
            uint core = heat > 0.45f ? (heat > 0.82f ? _hot[0] : _hot[1]) : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
            if (heat > 0.50f)
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 12f * pose.Scale, _hot[2], 0.20f * alpha);
        }

        /// <summary>砸落贴地冲击环：椭圆环 OutCubic 外扩 + 一道延迟残环。</summary>
        private void DrawShockRing(PxPainter p, float t, float shx, float shy)
        {
            float age = t - HitAt;
            if (age < 0f) return;
            float q = PxMath.Seg(age, 0f, 0.48f);
            if (q >= 1f) return;
            float e = PxMath.OutCubic(q);
            float rx = 10f + 50f * e;
            float ry = rx * 0.26f;
            float a = (float)Math.Pow(1f - q, 1.25f);

            uint c1 = q < 0.35f ? _hot[0] : q < 0.65f ? _hot[1] : _hot[3];
            PxStick.Ring(p, shx, -2f + shy, rx, ry, 4.0f - 2.6f * q, c1, a, 0f, 0f, 0);

            float q2 = PxMath.Seg(age - 0.07f, 0f, 0.48f);
            if (q2 > 0f && q2 < 1f)
            {
                float e2 = PxMath.OutCubic(q2);
                float rx2 = 10f + 50f * e2;
                PxStick.Ring(p, shx, -2f + shy, rx2, rx2 * 0.26f, 2.0f - 1.0f * q2, _hot[3],
                    0.55f * (float)Math.Pow(1f - q2, 1.4f), 0.18f, 0.08f, 0);
            }
        }

        /// <summary>左右分窜火束：束头随进度外推，束身错落火舌；末段参差塌下。</summary>
        private void DrawSplitStreams(PxPainter p, float t)
        {
            if (t < SplitStart) return;
            float s = SplitProg();
            float cool = PxMath.Smooth(SplitEnd, Gone, t);
            float fireK = 1f - PxMath.Smooth(SplitEnd + 0.20f, Gone, t);
            if (fireK <= 0.01f) return;
            float head = Rx * PxMath.OutQuad(s);

            foreach (var tn in _tongues)
            {
                float age = t - tn.Delay;
                if (age < 0f) continue;
                float cx = PatchCenter(tn.Patch, s);
                // 片内锚点随生长尺度外扩
                float ax = cx + tn.Ox * s;
                float rise = PxMath.Clamp(age / 0.12f);
                // 末段参差冷却：每条按自身种子先后塌下
                float fall = PxMath.Clamp(1f - cool * (0.55f + 0.45f * PxMath.Rand(tn.Seed, 4, 9)));
                float h = tn.H * rise * fall;
                if (h < 1.6f)
                {
                    if (age > 0.4f) p.Dot(ax, -1f, _emberCol, 0.4f * fall * fireK);
                    continue;
                }
                // 束头附近的火舌更高更亮
                float nearHead = 1f - Math.Abs(ax - tn.Patch * head) / Rx;
                h *= 0.80f + 0.30f * nearHead;
                PxFlameBrush.Tongue(p, ax, -0.5f, h, 1.9f, tn.Patch * 0.35f + tn.Lean,
                    tn.Seed, t, _hot, 0.8f);
                if (tn.H > 9f)
                    PxFlameBrush.Tongue(p, ax + tn.Patch * 1.2f, -0.5f, h * 0.55f, 1.1f, -tn.Lean,
                        tn.Seed + 31, t, _hot, 0f);
            }

            // 两道束头亮核：随外窜进度贴地推进
            for (int patch = -1; patch <= 1; patch += 2)
            {
                float hx = patch * head;
                p.Glow(hx, -2f, 8f * (0.5f + 0.5f * s), _hot[2], 0.30f * fireK);
                p.Dot(hx, -1f, _hot[0], 0.85f * fireK);
            }
        }

        /// <summary>余韵：从两片火体上旋的余烬，收尾淡出。</summary>
        private void DrawRisingEmbers(PxPainter p, float t)
        {
            if (t < HitAt) return;
            float fadeEnd = 1f - PxMath.Smooth(Gone - 0.25f, Gone, t);
            if (fadeEnd <= 0.01f) return;
            const int N = 26;
            for (int i = 0; i < N; i++)
            {
                float life = 0.80f + 0.70f * PxStick.H(_seed, i, 21);
                float delay = 0.90f * PxStick.H(_seed, i, 22);
                float a = t - HitAt - delay;
                if (a <= 0f) continue;
                float cyc = (a % life) / life;
                float k = (1f - cyc) * fadeEnd;
                if (k <= 0.03f) continue;
                float side = PxStick.H(_seed, i, 23) < 0.5f ? -1f : 1f;
                float x = side * (6f + 46f * PxStick.H(_seed, i, 24)) + 4f * (float)Math.Sin(cyc * 7f + i);
                float y = -10f - Math.Min(52f, (16f + 36f * PxStick.H(_seed, i, 25)) * cyc);
                PxEmberBrush.Ember(p, x, y, k, 1.0f + 0.6f * PxStick.H(_seed, i, 26), _spark, side * 0.4f);
            }
        }
    }
}
