using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚风卷·Blazing Gust（px-tech-fenfeng）：Ranged·范围击退削弱。
    /// 现象：一道横向灼热气流横扫过去——最前缘是一条连续不断、向右上微倾的亮锋面；
    /// 锋后跟着一片连成线的暖暗雾体，带内 2–3 道左下卷向右上的连续弧形卷臂，
    /// 臂缘挂短风丝；烬屑先从地面卷起再向右抛、慢半拍。前缘最亮最密，后缘渐淡成薄雾。
    /// 整片风体贴着锋面一起前进，不是原地闪烁；不画竖直火柱、漏斗锥或对称漩涡盘。
    /// 造型全部自绘：雾带/卷臂/风丝由连续 1px 线 + 半透暖色块构成，烬屑走 <see cref="PxEmberBrush"/>。
    /// 128×84、原点 (64,42)、时长 3.0s 循环、30fps、贴地。
    /// </summary>
    public sealed class PxTechFenfeng : IPxEffect
    {
        public const int FrameW = 128;
        public const int FrameH = 84;
        public const int FrameOx = 64;
        public const int FrameOy = 42;
        public const float Duration = 3.0f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-fenfeng", "焚风卷·Blazing Gust",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float Period = 1.0f;   // 每 1s 一道横扫，3s 循环内三道
        private const float R = 52f;         // 横扫半宽
        private const float CY = -2f;
        private const float Band = 26f;      // 风团纵深

        private struct Filament
        {
            public int Arm;
            public float Behind, Len, Bend, Seed;
        }

        private struct Grit
        {
            public float X0, Y0, Vx, Vy, B0, Life;
        }

        private readonly uint[] _c;
        private readonly uint _mistA, _mistB;
        private readonly uint[] _spark;
        private readonly List<Filament> _fil = new List<Filament>();
        private readonly List<Grit> _grits = new List<Grit>();
        private float _t;

        public PxTechFenfeng(uint[] palette = null, int seed = 7)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.White, PxColor.Hex("#FFE4C4"), PxColor.Hex("#FFB05A"),
                PxColor.Hex("#FF7A2A"), PxColor.Hex("#D0561F"), PxColor.Hex("#8F2B10"),
                PxColor.Hex("#2A1208")
            }, 7);
            _mistA = PxColor.Hex("#6E2A12");
            _mistB = PxColor.Hex("#3A1A10");
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };

            var r = new PxMath.Rng(seed * 13 + 3);
            // 卷臂风丝：位置/长度/弯曲错开，不等距排布
            for (int i = 0; i < 14; i++)
            {
                _fil.Add(new Filament
                {
                    Arm = i % 3,
                    Behind = r.Range(0.15f, 0.9f),
                    Len = r.Range(3f, 7f),
                    Bend = r.Range(-1.5f, 1.5f),
                    Seed = r.Int(0, 90000)
                });
            }
            for (int i = 0; i < 12; i++)
            {
                var rr = new PxMath.Rng(seed * 31 + i * 7);
                _grits.Add(new Grit
                {
                    X0 = rr.Range(-R, -10f),
                    Y0 = rr.Range(2f, 6f),
                    Vx = rr.Range(16f, 32f),
                    Vy = -rr.Range(8f, 22f),
                    B0 = rr.Next() * Period,
                    Life = rr.Range(0.45f, 0.75f)
                });
            }
        }

        public void Update(float dt)
        {
            _t += dt;
        }

        /// <summary>本道风的锋面 x；u 为周期内相位。</summary>
        private static float FrontX(float u)
        {
            return -R + 2f * R * PxMath.OutQuad(u);
        }

        /// <summary>整道风的存活包络：前 0.55s 扫出，后段散掉。</summary>
        private static float GustEnv(float u)
        {
            if (u < 0f || u > 1f) return 0f;
            return u < 0.55f ? PxMath.Smooth(0f, 0.08f, u) : 1f - PxMath.Smooth(0.55f, 1f, u);
        }

        public void DrawBack(PxPainter p)
        {
            float ph = PxMath.Wrap(_t, Period);
            float u = ph / Period;
            float env = GustEnv(u);

            // 常驻极薄残雾：两道风之间那一帧仍有东西，不拉长风体硬填
            DrawAmbient(p);

            if (env <= 0f) return;
            float front = FrontX(u);

            MistBody(p, front, env, false);
            DrawArms(p, front, env, false);
            DrawFilaments(p, front, env, false);
        }

        public void Draw(PxPainter p)
        {
            float ph = PxMath.Wrap(_t, Period);
            float u = ph / Period;
            float env = GustEnv(u);

            // 常驻悬停余烬（后层）
            DrawAmbient(p);

            if (env <= 0f) return;
            float front = FrontX(u);

            DrawArms(p, front, env, true);
            DrawFilaments(p, front, env, true);
            MistBody(p, front, env, true);

            DrawFront(p, front, env);

            // 烬屑：先从地面卷起，再向右抛，速度慢于锋面，后段渐暗
            foreach (var g in _grits)
            {
                float age = PxMath.Wrap(_t - g.B0, Period);
                if (age > g.Life) continue;
                float k = 1f - age / g.Life;
                float x, y;
                PxEmberBrush.Fly(g.X0, g.Y0, g.Vx, g.Vy, age, 14f, -6f, out x, out y);
                PxEmberBrush.Spark(p, x, y, g.Vx, g.Vy + 6f * age, k, _spark);
            }
        }

        /// <summary>
        /// 雾体：锋后连续的水平细带 + 半透暖色块，沿卷臂排布；
        /// 同一行逐像素相邻连成线，后缘渐淡。整片随锋面前进。
        /// </summary>
        private void MistBody(PxPainter p, float front, float env, bool frontHalf)
        {
            // 五条水平连续雾带，越靠后（左）越淡
            float[] rows = { -7f, -3.5f, 0f, 3.5f, 7f };
            for (int i = 0; i < rows.Length; i++)
            {
                float y = CY + rows[i];
                if ((y < CY) != frontHalf) continue;
                float rear = front - Band;
                // 后缘 alpha 低、前缘 alpha 高，沿整条线连续铺
                float aRear = 0.14f * env;
                float aFront = 0.26f * env;
                // 分两段给前后不同亮度，避免整条一样闷
                p.Line(rear, y, front - Band * 0.5f, y, _mistB, aRear);
                p.Line(front - Band * 0.5f, y, front, y, _mistA, aFront * 0.85f);
            }
        }

        /// <summary>卷臂锚点 y：后段偏低、前段抬高，带轻微弧度抖动。</summary>
        private float ArmY(int j, float behind, float x)
        {
            float baseY = CY + Off(j) + 4f - 9f * behind;
            float curl = (float)Math.Sin(behind * 3.14f + j * 2.1f) * 1.5f;
            float jit = (PxMath.Noise(x * 0.18f + j * 7f, 51) - 0.5f) * 1.2f;
            return baseY + curl + jit;
        }

        private static float Off(int j)
        {
            return j == 0 ? -6f : j == 1 ? 1f : 8f;
        }

        /// <summary>
        /// 卷臂：3 道左下卷向右上的连续弧线，线宽 1–2px；
        /// 沿弧线逐像素相接，读成被风撕开的火条，不绕中心打转。
        /// </summary>
        private void DrawArms(PxPainter p, float front, float env, bool frontHalf)
        {
            for (int j = 0; j < 3; j++)
            {
                for (int xi = 0; xi <= Band; xi++)
                {
                    float x = front - Band + xi;
                    float behind = xi / Band;
                    float y = ArmY(j, behind, x);
                    if ((y < CY) != frontHalf) continue;
                    float a = env * (0.72f - 0.38f * behind);
                    uint core = j == 1 ? _c[1] : _c[2];
                    // 逐格直接落像素，臂身横向连续不断点；两侧压橙红
                    p.Blend(x, y, core, a);
                    p.Blend(x, y - 1f, _c[3], a * 0.7f);
                    p.Blend(x, y + 1f, _c[3], a * 0.55f);
                }
            }
        }

        /// <summary>臂缘风丝：连续 1px 短线，长 3–7px，随风向后拖并微弯，不等距。</summary>
        private void DrawFilaments(PxPainter p, float front, float env, bool frontHalf)
        {
            foreach (var f in _fil)
            {
                float x = front - Band * f.Behind;
                float y = ArmY(f.Arm, f.Behind, x);
                if ((y < CY) != frontHalf) continue;
                float k = env * (0.6f - 0.3f * f.Behind);
                if (k <= 0.05f) continue;
                float x0 = x - f.Len;
                float y0 = y + 1.2f + f.Bend * 0.4f;
                // 连续折线：根端略高、向尾端回摆
                p.Line(x0, y0, x, y, _c[2], 0.55f * k);
                p.Line(x0, y0, x0 + f.Len * 0.5f, (y0 + y) * 0.5f, _c[3], 0.35f * k);
            }
        }

        /// <summary>
        /// 常驻残雾：地面高度 1–2px 的断续暗薄雾 + 2–3 颗悬停余烬；
        /// 两道风之间不散成纯黑，也不抢风体的观感。
        /// </summary>
        private void DrawAmbient(PxPainter p)
        {
            // 断续暗薄雾两行，按噪声留缺口，连成贴地薄烟
            for (int i = 0; i < 2; i++)
            {
                float y = CY + 2.5f + i * 2.2f;
                for (int x = (int)-R; x <= (int)R; x++)
                {
                    if (PxMath.Rand(x, i, 917) < 0.28f) continue;
                    p.Blend(x, y, _mistB, 0.16f);
                }
            }
            // 三颗悬停余烬，缓慢明灭
            float[] ex = { -22f, 0f, 20f };
            float[] ey = { 3f, 4.5f, 2f };
            for (int i = 0; i < 3; i++)
            {
                float k = 0.32f + 0.24f * PxMath.Noise(_t * 2.3f + i * 1.7f, 73 + i);
                PxEmberBrush.Ember(p, ex[i], ey[i], k, 0.8f, _spark, 0f);
            }
        }

        /// <summary>锋面：一条连续不断、向右上微倾 18° 的斜立亮带，中线暖白、两侧橙红。</summary>
        private void DrawFront(PxPainter p, float front, float env)
        {
            const float Tilt = 0.325f; // tan(18°)
            const float Half = 2.4f;    // 竖向半高，整带 5px
            float xTop = front - (-Half) * Tilt;
            float yTop = CY - Half;
            float xBot = front - Half * Tilt;
            float yBot = CY + Half;

            // 两侧压橙红
            p.Line(xTop - 1.2f, yTop, xBot - 1.2f, yBot, _c[3], 0.65f * env);
            p.Line(xTop + 1.2f, yTop, xBot + 1.2f, yBot, _c[3], 0.55f * env);
            // 中线暖白→亮橙，逐像素相接不断点
            p.Line(xTop, yTop, xBot, yBot, _c[1], 0.95f * env);
            p.Line(xTop - 0.6f, yTop, xBot - 0.6f, yBot, _c[2], 0.7f * env);

            p.Glow(front, CY, 9f, _c[2], 0.28f * env);
            PxFireLib.FloorLight(p, front - Band * 0.5f, 1f, Band * 0.7f, 5f, _c[3], 0.16f * env);
        }
    }
}
