using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚身·Self Immolation（px-tech-fenshen）：涅槃律·四阶，Boon·Buff/Buff，自身增益。
    /// 现象：全身火一涨，皮肤被烧得发亮，动作明显变快，走过的地面留浅焦印。
    /// 四拍：起手（周身火一涨，热浪裹起）→ 主体（贴体火层裹住全身范围，皮下烧出暖亮，动作拖出
    ///      横向残影，身后地面留下浅焦印）→ 定帧（火最旺、暖亮最足）→ 余韵（火头收熄，暖亮冷却，
    ///      焦印在地面慢慢转暗冷却）。
    /// 不画人体/头/躯干轮廓（本体已在场，只画贴体火层与地面焦印）；不画火焰护盾轮廓、不画字形。
    /// 造型全自绘，只用 PxFlameBrush / PxEmberBrush / PxCharBrush 与 PxPainter 通用手法。
    /// 128×104、原点 (44,88)、2.6s、30fps、贴地自身。
    /// </summary>
    public sealed class PxTechFenshen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenshen", "焚身·Self Immolation", 128, 104, 44, 88, 2.6f, 30, "ground");

        private const float Swell = 0.28f;    // 周身火涨起
        private const float BurnEnd = 1.70f;  // 裹火暖亮
        private const float Gone = 2.60f;

        private const float CX = 0f;
        private const float CY = -22f;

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

            var r = new PxMath.Rng(seed * 17 + 3);

            // 贴体火舌：沿贴体范围左右两侧 + 顶部分布，高低倾角外撇错开
            _flames = new Tongue[7];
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

            // 身后浅焦印：三枚错开排在地面左侧，晚起、余韵里转暗
            _prints = new Print[3];
            for (int i = 0; i < _prints.Length; i++)
            {
                _prints[i] = new Print
                {
                    X = -22f + 11f * i,
                    B0 = 0.30f + 0.12f * i,
                    Seed = r.Int(0, 9000)
                };
            }
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>背层：贴体躯干剪影（无五官、不成脸）、身下暗影与身后浅焦印。</summary>
        public void DrawBack(PxPainter p)
        {
            // 贴体躯干：暗暖竖柱，被外层火舌包住；不画头脸、不勾对称轮廓线
            float rise = PxMath.Smooth(Swell, Swell + 0.22f, _t);
            float fall = 1f - PxMath.Smooth(BurnEnd, BurnEnd + 0.55f, _t);
            float bodyK = rise * fall;
            if (bodyK > 0.03f)
            {
                uint bodyCol = PxColor.Mix(_char, _hot[5], 0.5f);
                p.Ellipse(CX, -20f, 9.5f, 18f, bodyCol, 0.85f * bodyK);
                p.Ellipse(CX, -33f, 6.5f, 6f, bodyCol, 0.85f * bodyK);
            }

            p.Ellipse(CX, 1f, 10f, 1.6f, _soot, 0.30f);

            // 浅焦印：贴地小炭斑，余温随冷却退掉
            for (int i = 0; i < _prints.Length; i++)
            {
                Print pr = _prints[i];
                float age = _t - pr.B0;
                if (age < 0f) continue;
                float heat = PxMath.Clamp(1f - Math.Max(0f, age - 0.4f) / 0.9f);
                PxCharBrush.Patch(p, pr.X, 0.5f, 5.5f, 1.6f, pr.Seed, _soot, _char, _ember, heat * 0.6f);
            }
        }

        /// <summary>前层：贴体火层、皮下暖亮、动作残影与火星。</summary>
        public void Draw(PxPainter p)
        {
            // 火势包络：涨起 → 裹住 → 收熄
            float rise = PxMath.Smooth(Swell, Swell + 0.22f, _t);
            float fall = 1f - PxMath.Smooth(BurnEnd, BurnEnd + 0.55f, _t);
            float fireK = rise * fall;

            // —— 皮下暖亮：贴体范围一层柔暖光柱，不勾边、不成人形 ——
            if (fireK > 0.03f)
            {
                p.Ellipse(CX, CY, 9f, 20f, _hot[3], 0.30f * fireK);
                p.Ellipse(CX, CY - 3f, 5f, 12f, _hot[2], 0.34f * fireK);
                p.Glow(CX, CY, 13f, _hot[3], 0.22f * fireK);
            }

            // —— 贴体火舌：根部贴地面，向上窜，倾角外撇 ——
            if (fireK > 0.03f)
            {
                for (int i = 0; i < _flames.Length; i++)
                {
                    Tongue f = _flames[i];
                    float a = _t - f.Delay;
                    if (a < 0f) continue;
                    float h = f.H * fireK * (0.85f + 0.15f * PxMath.Noise(a * 6f, f.Seed));
                    if (h < 1.5f) continue;
                    PxFlameBrush.Tongue(p, f.X, f.Y, h, f.W, f.Lean, (int)f.Seed, _t, _hot, 1f);
                }

                // 火头溅起的火星：先窜再散
                for (int i = 0; i < 4; i++)
                {
                    float b0 = 0.10f + 0.14f * i;
                    float ea = _t - b0;
                    if (ea < 0f) continue;
                    float lx, ly;
                    float vx = PxMath.Rand(101, i, 3) * 14f - 7f;
                    float vy = -30f - 12f * PxMath.Rand(101, i, 7);
                    PxEmberBrush.Fly(CX + (i - 1.5f) * 3.4f, -34f, vx, vy, ea, 3f, 12f, out lx, out ly);
                    PxEmberBrush.Ember(p, lx, ly, PxMath.Clamp(1f - ea / 0.5f) * fireK, 1.1f, _spark, 2f);
                }
            }

            // —— 动作残影：身侧两道横向拖线，读成出腿/出手变快，只在裹火段出现 ——
            if (fireK > 0.2f)
            {
                float streakK = fireK * 0.4f;
                float jitter = 1.2f * (PxMath.Noise(_t * 11f, 55) - 0.5f);
                p.Line(CX - 13f, CY - 4f + jitter, CX - 6f, CY - 4f, _hot[3], streakK);
                p.Line(CX + 6f, CY - 2f - jitter, CX + 13f, CY - 2f, _hot[3], streakK);
                p.Line(CX - 11f, CY + 3f - jitter, CX - 5f, CY + 3f, _hot[4], streakK * 0.8f);
            }

            // 收尾：火熄后身上剩一点暗红余温，焦印已留在地面
            if (_t > BurnEnd)
            {
                float k = PxMath.Clamp(1f - (_t - BurnEnd) / (Gone - BurnEnd));
                p.Dot(CX - 3f, CY, _ember, 0.45f * k);
                p.Dot(CX + 3f, CY + 2f, _hot[5], 0.35f * k);
            }
        }
    }
}
