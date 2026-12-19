using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚身·Self Immolation（px-tech-fenshen）：WorldBox 单位逐帧动作重做。
    /// 母题保留：周身火势一涨，猛然冲刺出去，沿途留下残影与焦黑脚印。
    /// 关键姿态链：垂臂站立（预备）→ 低弓身后摆、双腿蹬地（拉弓蓄势）→ 蹲低压紧（squash）
    /// → 猛然向右冲刺（发力 Snap：前倾弓步、双臂前后抡出，3 道错位残影 + 横向速度线）
    /// → 末端弓步定格（hold 3 帧 + 白闪冲击帧 + 轻震屏）→ 前脚掌稳、身形回直（缓冲回弹）
    /// → 站立火头收熄、余温暗红，焦印留在地面（余韵淡出）。
    /// 128×104、原点 (44,88)、2.6s、30fps、贴地自身。
    /// </summary>
    public sealed class PxTechFenshen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenshen", "焚身·Self Immolation", 128, 104, 44, 88, 2.6f, 30, "ground");

        private const float Dur = 2.60f;
        private const float Swell = 0.28f;     // 周身火涨起
        private const float DashAt = 0.72f;    // 冲刺发力
        private const float StopAt = 1.20f;    // 末端弓步定格
        private const float BurnEnd = 1.70f;   // 裹火暖亮结束
        private const float Gone = 2.30f;

        private const float CX = 0f;
        private const float CY = -20f;

        private struct Tongue
        {
            public float X, Y, H, W, Lean, Delay;
            public int Seed;
        }

        private struct Print
        {
            public float X, B0;
            public int Seed;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _char, _ember;
        private readonly Tongue[] _flames;
        private readonly Print[] _prints;
        private readonly int _seed;
        private float _t;

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f,  0f, -15f,  4f, -22f, -8f,  22f,  8f, -8f, 10f,  8f, -10f, 1.00f, // 垂臂站立
            0.120f,  0f, -12f, 14f, -50f,-20f,  50f, 20f, -28f, 38f, 28f, -38f, 0.94f, // 低弓后摆
            0.240f,  0f, -9f, 10f, -40f,-30f,  40f, 30f, -34f, 44f, 34f, -44f, 0.90f, // 蹲低蓄势
            0.330f, 22f, -14f, 22f, -70f,-10f,  70f, 10f, -26f, 20f, 28f, -28f, 1.10f, // 冲刺发力
            0.380f, 30f, -14f, 24f, -75f, -8f,  75f,  8f, -30f, 22f, 30f, -28f, 1.06f, // 冲刺中
            0.460f, 34f, -13f, 14f, -55f,-16f,  55f, 16f, -26f, 34f, 26f, -34f, 1.02f, // 末端弓步
            0.600f, 34f, -14f, 10f, -45f,-14f,  45f, 14f, -24f, 32f, 24f, -32f, 1.00f, // hold
            0.760f, 32f, -15f,  4f, -24f,-10f,  24f, 10f, -8f, 10f,  8f, -10f, 1.00f, // 回直缓冲
            0.880f, 32f, -15f,  2f, -22f, -8f,  22f,  8f, -8f, 10f,  8f, -10f, 0.98f, // 站立余韵
            1.000f, 32f, -15f,  2f, -22f, -8f,  22f,  8f, -8f, 10f,  8f, -10f, 0.96f,
        };

        // 体温（0 灰 → 1 白热）：火涨渐热 → 冲刺到顶 → 收熄冷却
        private static readonly float[] HeatKeys =
        {
            0.000f, 0.10f, 0.120f, 0.25f, 0.240f, 0.50f, 0.330f, 0.85f,
            0.380f, 0.95f, 0.460f, 0.90f, 0.600f, 0.65f, 0.760f, 0.30f,
            0.880f, 0.10f, 1.000f, 0.03f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.40f, 0.120f, 0.75f, 0.300f, 1.00f, 0.600f, 0.95f,
            0.820f, 0.50f, 0.930f, 0.18f, 1.000f, 0.00f
        };

        public PxTechFenshen(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFF4D0"), PxColor.Hex("#FFD98A"),
                PxColor.Hex("#FFB04A"), PxColor.Hex("#F07418"), PxColor.Hex("#A83A0C"),
                PxColor.Hex("#320C05")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFE9A8"),
                PxColor.Hex("#FFB868"), PxColor.Hex("#D0641A")
            };
            _soot = PxColor.Hex("#3A1E12");
            _char = PxColor.Hex("#320C05");
            _ember = PxColor.Hex("#A83A0C");
            _seed = seed;

            var r = new PxMath.Rng(seed * 17 + 3);

            // 贴体火舌：左右两侧 + 顶部分布，高低倾角外撇错开
            _flames = new Tongue[5];
            for (int i = 0; i < _flames.Length; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                float band = i / 2;
                _flames[i] = new Tongue
                {
                    X = side * (7f + 3f * band) + r.Range(-1f, 1f),
                    Y = -12f - 8f * band,
                    H = 10f + 8f * r.Next(),
                    W = 1.8f + 0.9f * r.Next(),
                    Lean = side * r.Range(0.3f, 1.1f),
                    Delay = 0.03f * band,
                    Seed = r.Int(0, 9000)
                };
            }

            // 沿途浅焦印：五枚错开排在冲刺路径上，晚起、余韵里转暗
            _prints = new Print[5];
            for (int i = 0; i < _prints.Length; i++)
            {
                _prints[i] = new Print
                {
                    X = 4f + 6.5f * i,
                    B0 = 0.30f + 0.12f * i,
                    Seed = r.Int(0, 9000)
                };
            }
        }

        public void Update(float dt) { _t += dt; }

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

        /// <summary>当前冲刺位移（局部 x）：蓄力不动 → 冲刺右移 → 末端定住。</summary>
        private float BodyX()
        {
            return 34f * PxMath.Seg(_t, DashAt - 0.05f, StopAt);
        }

        // ======================= 背层：暗影、焦印、贴地火层 =======================

        public void DrawBack(PxPainter p)
        {
            float rise = PxMath.Smooth(Swell, Swell + 0.22f, _t);
            float fall = 1f - PxMath.Smooth(BurnEnd, BurnEnd + 0.55f, _t);
            float fireK = rise * fall;
            float bx = BodyX();

            // 起止两处贴地暗影
            p.Ellipse(0f, 1f, 10f, 1.6f, _soot, 0.30f);
            p.Ellipse(bx, 1f, 10f, 1.6f, _soot, 0.30f);

            // 沿途焦黑脚印：晚起、余温随冷却退掉转暗
            for (int i = 0; i < _prints.Length; i++)
            {
                Print pr = _prints[i];
                float age = _t - pr.B0;
                if (age < 0f) continue;
                float heat = PxMath.Clamp(1f - Math.Max(0f, age - 0.4f) / 0.9f);
                PxCharBrush.Patch(p, pr.X, 0.5f, 5.5f, 1.6f, pr.Seed, _soot, _char, _ember, heat * 0.6f);
            }

            // 贴地火层：裹火段在身下铺一层暖亮扁光
            if (fireK > 0.03f)
            {
                p.Ellipse(bx, -1f, 13f, 3.2f, _hot[3], 0.22f * fireK);
                p.Ellipse(bx, -2f, 7f, 2.2f, _hot[2], 0.20f * fireK);
            }
        }

        // ======================= 前层：火舌、残影、骨架、定格 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);
            float rise = PxMath.Smooth(Swell, Swell + 0.22f, t);
            float fall = 1f - PxMath.Smooth(BurnEnd, BurnEnd + 0.55f, t);
            float fireK = rise * fall;

            PxStick.Shake(t, StopAt, 0.26f, 2.0f, _seed + 21, out float shx, out float shy);
            float bx = BodyX() + shx;

            // 1) 贴体火层暖光 + 火舌
            DrawBodyFlames(p, t, bx, fireK);

            // 2) 冲刺段横向速度线（右向平行线束）
            DrawSpeedLines(p, t, bx);

            // 3) 姿态残影（smear）：冲刺发力段 2~3 个左拖错位骨架淡影
            float sm = PxMath.Seg(u, 0.300f, 0.330f) * (1f - PxMath.Seg(u, 0.400f, 0.500f));
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.070f, 3, 0.50f, uu => DrawFigureLayer(p, uu, 0.85f * sm, heat * 0.85f + 0.12f, shx, shy));

            // 4) 主体骨架
            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // 5) 末端弓步定格白闪
            PxStick.Impact(p, 34f + shx, CY - 2f + shy, t, StopAt, 22f, 0.90f,
                PxColor.White, _hot[2], _hot[1], _seed + 31, 9, 0.20f);

            // 6) 火星：起步窜起 + 末端向前溅出
            PxStick.Sparks(p, bx, CY, t, DashAt, 0.55f, 16, -2.8f, -0.2f, 20f, 46f, 300f,
                _seed + 41, _spark, 1f, 1.4f, -1f);
            PxStick.Sparks(p, 34f + shx, CY, t, StopAt, 0.60f, 18, -0.4f, 1.2f, 24f, 52f, 300f,
                _seed + 43, _spark, 1f, 1.4f, -1f);

            // 7) 炭渣碎片：定格时向外甩出
            PxStick.Shards(p, 34f + shx, -10f, t - StopAt, 9, -0.3f, 1.4f, 20f, 46f, 320f,
                _seed + 51, 2.2f, _hot[5], _hot[6], 1f, 1f, -1f, 0.62f);

            // 8) 余韵：身上余温暗红 + 零星余烬
            DrawAfterglow(p, t, bx);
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
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 13f * pose.Scale, _hot[2], 0.20f * alpha);
        }

        /// <summary>贴体火舌 + 皮下暖亮：裹火段周身窜火，火头随风外撇。</summary>
        private void DrawBodyFlames(PxPainter p, float t, float bx, float fireK)
        {
            if (fireK <= 0.03f) return;

            // 皮下暖亮光柱
            p.Ellipse(bx, CY, 9f, 18f, _hot[3], 0.28f * fireK);
            p.Ellipse(bx, CY - 3f, 5f, 11f, _hot[2], 0.30f * fireK);
            p.Glow(bx, CY, 13f, _hot[3], 0.20f * fireK);

            // 贴体火舌
            for (int i = 0; i < _flames.Length; i++)
            {
                Tongue f = _flames[i];
                float a = t - f.Delay;
                if (a < 0f) continue;
                float h = f.H * fireK * (0.85f + 0.15f * PxMath.Noise(a * 6f, f.Seed));
                if (h < 1.5f) continue;
                PxFlameBrush.Tongue(p, bx + f.X, f.Y, h, f.W, f.Lean, (int)f.Seed, t, _hot, 1f);
            }
        }

        /// <summary>冲刺段右向平行速度线束，落后身体半个身位铺开。</summary>
        private void DrawSpeedLines(PxPainter p, float t, float bx)
        {
            if (t < DashAt - 0.05f || t > StopAt + 0.15f) return;
            float k = 1f - PxMath.Seg(t, StopAt, StopAt + 0.15f);
            PxStick.SpeedLines(p, bx - 4f, CY + 2f, 1f, 0f, 26f, 15f, 6, _seed + 61,
                _hot[3], 0.55f * k);
            PxStick.SpeedLines(p, bx - 8f, CY - 4f, 1f, 0f, 18f, 9f, 4, _seed + 63,
                _hot[4], 0.35f * k);
        }

        /// <summary>余韵：火熄后身上一点暗红余温，脚边零星余烬，收尾淡出。</summary>
        private void DrawAfterglow(PxPainter p, float t, float bx)
        {
            if (t <= BurnEnd) return;
            float k = Math.Max(0.06f, 1f - PxMath.Seg(BurnEnd, Gone, t));
            p.Dot(bx - 3f, CY, _ember, 0.40f * k);
            p.Dot(bx + 3f, CY + 2f, _hot[5], 0.30f * k);
            if (k > 0.1f)
            {
                for (int i = 0; i < 3; i++)
                    PxEmberBrush.Ember(p, bx + (i - 1) * 4f, -2f - i, 0.40f * k, 0.9f, _spark, 2f);
            }
        }
    }
}
