using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 野火·Wildfire（px-tech-yehuo）：跺脚两边分头窜特效。
    /// 母题：一脚踏地砸落（冲击帧 + 白闪 + 贴地冲击波环 + 震屏），野火自脚下向左右两边分头窜出去：两道贴地火束沿地面外窜，
    /// 束头白热、束身错落火舌，左右两片之间留一道暗缝；窜到最远后火体参差塌下，暗红冷却斑浮现，
    /// 余烬旋升，收尾淡出。
    /// 现象保留：贴地冲击环、左右分窜火束与束头亮核、火床暗红床面、冲击帧、火星扇喷与棱角碎块、旋升余烬。
    /// 单位本身姿态由 ActorPosture 姿态控制器驱动，本特效只画上述纯特效形状。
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
        private readonly uint _soot, _charCol, _emberCol, _bed;
        private readonly Tongue[] _tongues;
        private readonly int _seed;
        private float _t;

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
            if (_t < SplitStart)
            {
                // 提膝蓄力（0–0.42s）：脚下暗红热斑先亮 + 火星旋聚向落点，第 0 帧起就有像素
                p.Ellipse(0f, 1f, 14f, 3.6f, _bed, 1f);
                p.Ellipse(0f, 0.6f, 8.5f, 2.3f, _emberCol, 1f);
                for (int i = 0; i < 10; i++)
                {
                    float ang = PxStick.H(_seed, i, 61) * PxStick.Tau + _t * 2.6f;
                    float ph = PxMath.Fract(_t * 1.2f + PxStick.H(_seed, i, 62));
                    float rr = 21f * (1f - 0.72f * ph) + 3f;
                    float px = (float)Math.Cos(ang) * rr, py = -1f + (float)Math.Sin(ang) * rr * 0.38f;
                    p.Dot(px, py, i % 2 == 0 ? _hot[2] : _hot[3], 1f);
                    p.Dot(px * 0.82f, py - 1f, _hot[4], 1f);
                }
                return;
            }
            float s = 0.30f + 0.70f * PxMath.Smooth(SplitStart, SplitEnd, _t);
            float cool = PxMath.Smooth(SplitEnd, Gone, _t);
            float bandK = 1f - PxMath.Smooth(Gone - 0.12f, Gone + 0.02f, _t);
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
            float t = _t;

            PxStick.Shake(t, HitAt, 0.26f, 2.4f, _seed + 21, out float shx, out float shy);

            // 1) 跺地贴地冲击波环：砸落后一胀一缩外扩
            DrawShockRing(p, t, shx, shy);

            // 2) 分窜火束：左右两道贴地火束外窜，束头白热
            DrawSplitStreams(p, t);

            // 3) 砸落白闪冲击定格（脚下）
            PxStick.Impact(p, shx, -3f + shy, t, HitAt, 17f, 0.92f, PxColor.White, _hot[2], _hot[1],
                _seed + 31, 10, 0.20f);

            // 4) 火星左右扇喷 + 棱角碎块
            PxStick.Sparks(p, shx, -3f + shy, t, HitAt, 0.50f, 16, 1.90f, 3.14f, 55f, 190f, 300f,
                _seed + 41, _spark, 1f, 1.3f, -1f);
            PxStick.Sparks(p, shx, -3f + shy, t, HitAt, 0.50f, 16, -0.15f, 1.24f, 55f, 190f, 300f,
                _seed + 42, _spark, 1f, 1.3f, -1f);
            PxStick.Shards(p, shx, -2f + shy, t - HitAt, 10, 1.60f, 4.60f, 40f, 110f, 340f, _seed + 51, 2.0f,
                _hot[4], _hot[6], 1f, 1f, -1f, 0.55f);

            // 5) 余韵：两片火体上旋余烬
            DrawRisingEmbers(p, t);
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
