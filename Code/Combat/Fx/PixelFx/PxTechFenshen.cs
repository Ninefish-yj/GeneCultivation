using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚身·Self Immolation（px-tech-fenshen）：纯特效层。
    /// 母题保留：周身火势一涨，猛然冲刺出去，沿途留下残影与焦黑脚印。
    /// 保留特效：贴地暗影与焦黑脚印、贴身火舌、横向速度线、炸裂白闪、放射火星碎屑、贴地余烬焦印。
    /// 单位本身姿态由 ActorPosture 姿态控制器直接驱动，本层不再自绘单位剪影。
    /// 128×104、原点 (44,88)、2.6s、30fps、贴地自身。
    /// </summary>
    public sealed class PxTechFenshen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenshen", "焚身·Self Immolation", 128, 104, 44, 88, 2.6f, 30, "ground");

        private const float Dur = 2.60f;
        private const float Swell = 0.28f;     // 周身火涨起
        private const float DashAt = 0.72f;    // 冲刺发力
        private const float StopAt = 1.20f;    // 末端定格
        private const float BurnEnd = 1.70f;   // 裹火暖亮结束
        private const float Gone = 2.30f;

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

            // 贴地火层：裹火段在中央下方铺一层暖亮扁光
            if (fireK > 0.03f)
            {
                p.Ellipse(bx, -1f, 13f, 3.2f, _hot[3], 0.22f * fireK);
                p.Ellipse(bx, -2f, 7f, 2.2f, _hot[2], 0.20f * fireK);
            }
        }

        // ======================= 前层：火舌、速度线、定格 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            float rise = PxMath.Smooth(Swell, Swell + 0.22f, t);
            float fall = 1f - PxMath.Smooth(BurnEnd, BurnEnd + 0.55f, t);
            float fireK = rise * fall;

            PxStick.Shake(t, StopAt, 0.26f, 2.0f, _seed + 21, out float shx, out float shy);
            float bx = BodyX() + shx;

            // 1) 贴体火层暖光 + 火舌
            DrawBodyFlames(p, t, bx, fireK);

            // 2) 冲刺段横向速度线（右向平行线束）
            DrawSpeedLines(p, t, bx);

            // 3) 末端定格白闪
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

            // 8) 余韵：原处余温暗红 + 零星余烬
            DrawAfterglow(p, t, bx);
        }

        /// <summary>轮廓火舌 + 轮廓暖亮：裹火段周身窜火，火头随风外撇。</summary>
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

        /// <summary>冲刺段右向平行速度线束，落后半个身位铺开。</summary>
        private void DrawSpeedLines(PxPainter p, float t, float bx)
        {
            if (t < DashAt - 0.05f || t > StopAt + 0.15f) return;
            float k = 1f - PxMath.Seg(t, StopAt, StopAt + 0.15f);
            PxStick.SpeedLines(p, bx - 4f, CY + 2f, 1f, 0f, 26f, 15f, 6, _seed + 61,
                _hot[3], 0.55f * k);
            PxStick.SpeedLines(p, bx - 8f, CY - 4f, 1f, 0f, 18f, 9f, 4, _seed + 63,
                _hot[4], 0.35f * k);
        }

        /// <summary>余韵：火熄后原处一点暗红余温，脚边零星余烬，收尾淡出。</summary>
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
