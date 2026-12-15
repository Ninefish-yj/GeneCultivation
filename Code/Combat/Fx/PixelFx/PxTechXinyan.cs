using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 心焰·Heart Flame（px-tech-xinyan）：Melee·Damage 短促爆发·二阶。
    /// 现象：拳面掠过处空气烧出一小段白痕，痕迹自己往回卷一下才散。
    /// 四拍：起手 0–0.08s 拳位一点红热微光 / 主体 0.08–0.42s 一道短促横掠白痕扫出，红边托芯
    ///      / 回卷 0.42–0.60s 痕迹远端往上勾、往回卷一下 / 余韵 0.60–0.9s 白痕冷却成暗红细痕，散两粒烬屑。
    /// 造型全自绘：白痕是 2px 痕体（上缘近白、下缘橙）加沿途热点，回卷是末端拉长的短弧勾回；不画心形、不做对称双弧。
    /// 0.9s 单发、30fps；152×80、原点在起手侧 (28,48)。
    /// </summary>
    public sealed class PxTechXinyan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-xinyan", "心焰·Heart Flame",
            152, 80, 28, 48, 0.9f, 30, "ground");

        private const float Dash = 0.08f;
        private const float StrikeEnd = 0.42f;
        private const float CurlEnd = 0.60f;
        private const float Gone = 0.90f;

        // 白痕起讫：拳位 A → 掠到 B
        private const float Ax = 0f, Ay = -4f;
        private const float Bx = 46f, By = -8f;

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly float[][] _embers;
        private float _t;

        public PxTechXinyan(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFE6E0"), PxColor.Hex("#FFB0A0"), PxColor.Hex("#FF6A5A"),
                PxColor.Hex("#E8301E"), PxColor.Hex("#A81A12"), PxColor.Hex("#6A0F0A"),
                PxColor.Hex("#2A0605")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFD8CE"), PxColor.Hex("#FF9A86"),
                PxColor.Hex("#F05030"), PxColor.Hex("#B02414")
            };

            var r = new PxMath.Rng(seed * 17 + 9);
            _embers = new float[2][];
            for (int i = 0; i < _embers.Length; i++)
                _embers[i] = new[]
                {
                    r.Range(12f, 34f), r.Range(0.45f, 0.6f),
                    r.Range(-8f, 8f), r.Range(-14f, -4f)
                };
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            // 拳位下方一小片贴地暗影，读成"拳从这边起"，不铺炭床
            p.Ellipse(Ax + 3f, 1f, 5f, 1.4f, _hot[6], 0.30f);
        }

        public void Draw(PxPainter p)
        {
            // 起手：拳位一点红热微光
            if (_t <= Dash)
            {
                float u = PxMath.Smooth(0f, Dash, _t);
                p.Glow(Ax, Ay, 4.5f, _hot[3], 0.35f * u);
                p.Dot(Ax, Ay, _hot[0], 0.9f * u);
                p.Dot(Ax - 1.2f, Ay + 1f, _hot[2], 0.6f * u);
                p.Dot(Ax + 1.2f, Ay - 1f, _hot[2], 0.6f * u);
            }

            // 主体：白痕扫出——2px 痕体，上缘近白、下缘橙，两端收尖
            float grow = PxMath.OutQuad(PxMath.Seg(_t, Dash, 0.16f));
            float cool = 1f - PxMath.Smooth(StrikeEnd, CurlEnd, _t);
            float streakK = grow * cool;
            if (streakK > 0.02f)
            {
                float ex = Ax + (Bx - Ax) * grow;
                p.GlowLine(Ax, Ay, ex, By, 2.0f, _hot[2], 0.18f * streakK);
                p.Line(Ax, Ay + 1f, ex, By + 1f, _hot[4], 0.50f * streakK);
                p.Line(Ax, Ay - 1f, ex, By - 1f, _hot[3], 0.55f * streakK);
                p.Line(Ax, Ay, ex, By, _hot[0], 1f * streakK);
                p.Line(Ax, Ay + 1f, ex, By + 1f, _hot[2], 0.95f * streakK);
                // 两端收尖：起讫点各压一颗暗点
                p.Dot(Ax, Ay, _hot[3], 0.60f * streakK);
                p.Dot(ex, By, _hot[3], 0.60f * streakK);

                // 痕上沿途四颗白热点，错位抖动，读成"空气被烧穿的点"
                for (int i = 1; i <= 4; i++)
                {
                    float u = i / 5f * grow;
                    float jx = (PxMath.Rand(91, i, 3) - 0.5f) * 1.6f;
                    float jy = (PxMath.Rand(91, i, 5) - 0.5f) * 1.6f;
                    p.Px(Ax + (Bx - Ax) * u + jx, Ay + (By - Ay) * u + jy, _hot[0]);
                }

                // 痕上散落的橙红小烬点
                for (int i = 0; i < 3; i++)
                {
                    float u = PxMath.Rand(92, i, 7) * grow;
                    p.Dot(Ax + (Bx - Ax) * u, Ay + (By - Ay) * u + 1f, _hot[1], 0.70f * streakK);
                }

                // 痕上飘的细热浪，三两点
                for (int i = 0; i < 4; i++)
                {
                    float wx = Ax + (Bx - Ax) * (i / 3f) * grow;
                    PxBrushBlood.HeatWisp(p, wx, Ay - 2f, streakK * 0.7f, 600 + i, _t, _spark, 0f);
                }
            }

            // 回卷：痕迹远端往上勾、往起始侧回卷一下；弧段拉长两成，前端带橙红余辉多留两三帧
            float curlK = PxMath.Bump(_t, StrikeEnd, CurlEnd);
            if (curlK > 0.02f)
            {
                float cx0 = Bx, cy0 = By;
                float cx1 = Bx - 8.4f, cy1 = By - 5.4f;
                float cx2 = Bx - 14.4f, cy2 = By - 1.8f;
                p.Line(cx0, cy0, cx1, cy1, _hot[3], 0.60f * curlK);
                p.Line(cx1, cy1, cx2, cy2, _hot[2], 0.55f * curlK);
                p.Px(cx2, cy2, _hot[1]);

                // 前端余辉：芯白边橙，回卷峰值后再留两三帧
                float hold = 1f - PxMath.Smooth(CurlEnd, CurlEnd + 0.10f, _t);
                if (hold > 0.02f)
                {
                    p.Glow(cx2, cy2, 2.2f, _hot[2], 0.25f * hold);
                    p.Dot(cx2 + 1f, cy2, _hot[2], 0.60f * hold);
                    p.Dot(cx2, cy2, _hot[1], 0.80f * hold);
                }
            }

            // 余韵：残痕凉成一条暗红细线，再散两粒烬屑；不拖长时长
            if (_t > StrikeEnd)
            {
                float tk = 1f - PxMath.Smooth(CurlEnd + 0.05f, Gone, _t);
                p.Line(Ax, Ay, Bx, By, _hot[5], 0.70f * tk);
                p.Line(Ax, Ay + 1f, Bx, By + 1f, _hot[4], 0.50f * tk);
                for (int i = 0; i < 5; i++)
                {
                    float u = (i + 1) / 6f;
                    p.Dot(Ax + (Bx - Ax) * u, Ay + (By - Ay) * u, _hot[3], 0.55f * tk);
                }
            }
            for (int i = 0; i < _embers.Length; i++)
            {
                var e = _embers[i];
                float age = _t - e[1];
                if (age < 0f) continue;
                float k = PxMath.Clamp(1f - age / 0.5f);
                float lx, ly;
                PxEmberBrush.Fly(e[0], By, e[2], e[3], age, 1f, 12f, out lx, out ly);
                PxEmberBrush.Ember(p, lx, ly, k, 0.9f, _spark, 1f);
            }
        }
    }
}
