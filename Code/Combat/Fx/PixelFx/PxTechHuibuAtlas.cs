using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灰步·图集版（px-tech-huibu_atlas）：B2「腿脚」原型的跨类样板。
    /// 与程序版 <see cref="PxTechHuibu"/> 同一条 roster 定义，只是把素材换成**共享手绘火元素图集**，
    /// 用来验收"手绘组合能不能撑起量产"；验收通过后再把 tq_huibu 的映射切到本 id、程序版退役。
    ///
    /// roster 定义（硬约束）：1.6s / 30fps / 48 帧，Mobility；原型=腿脚（<see cref="PxArchetype.LegFoot"/>）。
    /// 四段 stages（照定义覆盖默认轨）：
    ///   起手「周身光线向中线聚拢」→ 主体「白闪后挤成一点，解离爆开」
    ///   → 收束「余烬/火星散射，贴地灰环推开」→ 余韵「暖灰烟痕拖散，残烬落地」。
    /// 色板（8 阶，只允许板内色）：#241A12 #6B3A18 #B5652A #E89A3C #F5C06A #FBE7C4 #FFE26B #FFFFFF。
    /// 素材：全部来自 PxFireAtlas（索引帧 + 本条色板上色），不为单条新画素材。
    /// </summary>
    public sealed class PxTechHuibuAtlas : IPxEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float OriginX = 72f;
        public const float OriginY = 232f;
        public const float Duration = 1.6f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huibu_atlas", "灰步·图集版", CanvasW, CanvasH,
            (int)OriginX, (int)OriginY, Duration, Fps, "ground");

        public static readonly PxArchetype Archetype = PxArchetype.LegFoot;

        /// <summary>本条 8 阶色板（roster palette 原序；暗→亮，索引帧按此上色）。</summary>
        private static readonly uint[] Pal =
        {
            PxColor.Hex("#241A12"), PxColor.Hex("#6B3A18"), PxColor.Hex("#B5652A"),
            PxColor.Hex("#E89A3C"), PxColor.Hex("#F5C06A"), PxColor.Hex("#FBE7C4"),
            PxColor.Hex("#FFE26B"), PxColor.Hex("#FFFFFF"),
        };

        // 四段边界（1.6s × 30fps = 48 帧；起手短、主体吃白闪与爆开、收束留灰环、余韵只余烟烬）
        private const float GatherEnd = 0.30f;   // 起手 0–0.30s（f0–f9）：周身光线向中线聚拢
        private const float VanishEnd = 0.80f;   // 主体 0.30–0.80s（f9–f24）：白闪→挤成一点→解离爆开
        private const float ScatterEnd = 1.30f;  // 收束 0.80–1.30s（f24–f39）：余烬火星散射，贴地灰环推开
        private const float BlastTime = 0.46f;   // 解离爆开那一刻（≈f14）：白闪与收缩之后，烟和火星炸开
        private const float FlashEnd = 0.38f;    // 白闪窗口 0.30–0.38s（f9–f11，1–2 帧极亮）

        private float _t;

        public void Update(float dt)
        {
            _t += dt;
            if (_t > Duration + 0.05f) _t = Duration + 0.05f;
        }

        /// <summary>聚拢/爆开的中心：腿脚原型脚下偏上的低位（脚底起势）。</summary>
        private static float CX { get { return OriginX + 26f; } }
        private static float CY { get { return OriginY - 26f; } }

        public void DrawBack(PxPainter p)
        {
            // 贴地层：爆开之后地上留一块贴地灼痕，随余韵一起灭；收束段再压一道贴地灰环影。
            if (_t < BlastTime) return;
            float u = PxMath.Seg(_t, BlastTime, Duration);
            PxFireAtlas.Blit(p, PxFireAtlas.ScorchPatch, u * 0.5f, CX, OriginY + 1f,
                             0.50f, 0.26f, 0.45f * (1f - 0.50f * u), Pal);
            // 收束推开的灰环在地面的淡影（贴地椭圆，不进入前层烟焰）
            if (_t >= VanishEnd && _t < ScatterEnd)
            {
                float ru = PxMath.Seg(_t, VanishEnd, ScatterEnd);
                p.Ellipse(CX, OriginY + 1f, 26f + 60f * ru, 5f, Pal[1], 0.30f * (1f - ru));
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t <= 0.001f) return;
            DrawGather(p, t);
            DrawVanish(p, t);
            DrawScatter(p, t);
            DrawTrail(p, t);
        }

        /// <summary>起手（f0–f9）：周身光线向中线聚拢——四周向内收的短线/小火星，不是往外炸。</summary>
        private void DrawGather(PxPainter p, float t)
        {
            if (t >= GatherEnd) return;
            float u = PxMath.Seg(t, 0f, GatherEnd);
            float k = PxMath.OutQuad(u);

            const int N = 14;
            for (int i = 0; i < N; i++)
            {
                float seedA = _Frac(i * 0.6180339f + 0.11f);
                float seedR = _Frac(i * 0.381966f + 0.37f);
                float seedS = _Frac(i * 0.7548776f + 0.71f);
                float ang = seedA * PxMath.TAU;
                float r0 = 58f + 34f * seedR;

                // 收拢的一簇小火舌：外圈起、朝中线收，越靠内越亮（用图集火舌，实机看得见）
                float r = r0 * (1f - 0.50f * k);
                float x = CX + (float)Math.Cos(ang) * r;
                float y = CY + (float)Math.Sin(ang) * r * 0.72f;
                float sc = 0.16f + 0.12f * seedS;
                PxFireAtlas.Blit(p, PxFireAtlas.FlameTongue, seedS, x, y,
                                 sc, sc * 1.25f, (0.45f + 0.55f * k) * (0.55f + 0.45f * seedS), Pal);
            }

            // 中线处一颗逐渐凝实的白热核（起手段只点亮，不放大）
            PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, u * 0.4f, CX, CY,
                             0.34f + 0.30f * k, 0.34f + 0.30f * k, 0.60f + 0.40f * k, Pal);
            if (k > 0.6f) p.Dot(CX, CY, Pal[7], 0.8f * (k - 0.6f) / 0.4f);
        }

        /// <summary>主体（f9–f24）：白闪后挤成一点，解离爆开——先极亮白闪，再收缩成一点，然后炸开成烟和火星。</summary>
        private void DrawVanish(PxPainter p, float t)
        {
            if (t < GatherEnd || t >= VanishEnd) return;

            // ① 白闪（f9–f11）：WhiteCore 放大、高 alpha，板内最亮的白/暖白
            if (t < FlashEnd)
            {
                float fu = PxMath.Seg(t, GatherEnd, FlashEnd);
                float sc = 0.85f + 1.10f * fu;
                PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, fu, CX, CY,
                                 sc, sc, 0.95f, Pal);
                return;
            }

            // ② 挤成一点（f11–f14）：白热核沿 BlastTime 收缩到一颗小点，亮度压暗
            if (t < BlastTime)
            {
                float sq = PxMath.Seg(t, FlashEnd, BlastTime);
                float sc = 1.40f * (1f - sq) + 0.14f * sq;
                PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, sq, CX, CY,
                                 sc, sc, 0.90f - 0.40f * sq, Pal);
                return;
            }

            // ③ 解离爆开（f14–f24）：烟团向四周撑开，火星沿径向炸出
            float bu = PxMath.Seg(t, BlastTime, VanishEnd);
            PxFireAtlas.Blit(p, PxFireAtlas.SmokePuff, bu, CX, CY + 4f,
                             0.50f + 0.55f * bu, 0.38f + 0.34f * bu, 0.34f * (1f - 0.50f * bu), Pal);

            const int N = 12;
            for (int i = 0; i < N; i++)
            {
                float seedA = _Frac(i * 0.6180339f + 0.23f);
                float seedD = _Frac(i * 0.381966f + 0.59f);
                float seedS = _Frac(i * 0.7548776f + 0.91f);
                float ang = seedA * PxMath.TAU;
                float dist = (26f + 74f * seedD) * PxMath.OutCubic(bu);
                float x = CX + (float)Math.Cos(ang) * dist;
                float y = CY + (float)Math.Sin(ang) * dist * 0.72f + 10f * bu * bu;
                float s = (4.0f + 6.0f * seedS) * (1f - 0.25f * bu);
                uint c = bu < 0.4f ? Pal[6] : (bu < 0.75f ? Pal[4] : Pal[2]);
                p.Rect(x - s * 0.5f, y - s * 0.5f, s, s * 0.82f, c, 1f - 0.60f * bu);
            }
        }

        /// <summary>收束（f24–f39）：余烬/火星散射，贴地灰环推开——ShockRing 压扁贴地外推，火星向外散。</summary>
        private void DrawScatter(PxPainter p, float t)
        {
            if (t < VanishEnd || t >= ScatterEnd) return;
            float u = PxMath.Seg(t, VanishEnd, ScatterEnd);

            // 贴地灰环：压扁椭圆向外推开（scaleY 压薄，读成贴地环而不是竖圈）
            float ringU = PxMath.OutCubic(u);
            PxFireAtlas.Blit(p, PxFireAtlas.ShockRing, ringU, CX, OriginY - 2f,
                             0.34f + 0.36f * ringU, 0.30f + 0.06f * ringU,
                             0.52f * (1f - 0.55f * u), Pal);

            // 余烬/火星继续向外散射，随后变暗
            const int N = 14;
            for (int i = 0; i < N; i++)
            {
                float seedA = _Frac(i * 0.7548776f + 0.19f);
                float seedD = _Frac(i * 0.4142136f + 0.47f);
                float born = 0.05f + 0.55f * seedA;
                float life = 0.45f + 0.30f * seedD;
                float age = u - born;
                if (age < 0f || age > life) continue;
                float k = age / life;
                float ang = seedA * PxMath.TAU;
                float dist = (30f + 80f * seedD) * PxMath.OutCubic(k);
                float x = CX + (float)Math.Cos(ang) * dist;
                float y = OriginY - 14f + (float)Math.Sin(ang) * dist * 0.55f + 12f * k * k;
                uint c = k < 0.4f ? Pal[3] : (k < 0.75f ? Pal[2] : Pal[1]);
                p.Rect(x - 1.6f, y - 1.6f, 3.2f, 2.6f, c, 0.9f * (1f - k));
            }
        }

        /// <summary>余韵（f39–f47）：只剩暖灰烟痕拖散，残烬落地变暗。</summary>
        private void DrawTrail(PxPainter p, float t)
        {
            if (t < ScatterEnd) return;
            float u = PxMath.Seg(t, ScatterEnd, Duration);

            // 暖灰烟痕：几蓬烟向侧后方拖散、逐蓬变淡
            const int S = 4;
            for (int i = 0; i < S; i++)
            {
                float seedS = _Frac(i * 0.6180339f + 0.31f);
                float seedD = _Frac(i * 0.4142136f + 0.73f);
                float x = CX - 14f * i + 22f * seedS;
                float y = OriginY - 6f - 8f * seedD;
                float sc = 0.40f + 0.22f * seedS;
                PxFireAtlas.Blit(p, PxFireAtlas.SmokePuff, seedS * 0.8f + u * 0.3f, x, y,
                                 sc, sc * 0.72f, 0.30f * (1f - u) * (0.6f + 0.4f * seedD), Pal);
            }

            // 残烬落地：沉到地面附近，颜色一路压到最暗的两阶
            const int N = 8;
            for (int i = 0; i < N; i++)
            {
                float seedA = _Frac(i * 0.6180339f + 0.53f);
                float seedD = _Frac(i * 0.381966f + 0.29f);
                float x = CX + (seedA - 0.5f) * 120f;
                float land = 12f + 10f * seedD;
                float y = OriginY - 2f - land * (1f - PxMath.OutQuad(u));
                uint c = u < 0.5f ? Pal[2] : Pal[1];
                p.Dot(x, y, c, 0.55f * (1f - u));
            }
        }

        private static float _Frac(float v)
        {
            return v - (float)Math.Floor(v);
        }
    }
}
