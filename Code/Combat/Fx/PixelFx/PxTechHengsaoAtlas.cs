using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔骨横扫·图集版（px-tech-hengsao_atlas）：B1「武器斩击」原型的跨类样板。
    /// 与程序版 <see cref="PxTechHengsao"/> 同一条 roster 定义，只是把素材换成**共享手绘火元素图集**，
    /// 用来验收"手绘组合能不能撑起量产"；验收通过后再把 tq_hengsao 的映射切到本 id、程序版退役。
    ///
    /// roster 定义（硬约束）：1.5s / 30fps / 45 帧，Melee；四段 stages
    ///   起手「热量聚到抬起的刃上」→ 主体「宽弧横扫扫过，弧面占主帧，沿途崩出暖褐/熔橙碎块」
    ///   → 收束「弧刃压暗，碎屑沿弧溅落，仅少量薄烟尾迹」→ 余韵「余烬从切口升起，沿地散掉」。
    /// 色板（7 阶，只允许板内色）：#2B0E06 #6E1F0C #B03A12 #E85A1E #FF8A3C #FFC490 #FFF0DC。
    /// 素材：全部来自 PxFireAtlas（索引帧 + 本条色板上色），不为单条新画素材。
    /// </summary>
    public sealed class PxTechHengsaoAtlas : IPxEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float OriginX = 72f;
        public const float OriginY = 232f;
        public const float Duration = 1.5f;
        public const int Fps = 30;
        /// <summary>弧面扫到正前方的时刻（伤害结算点）。</summary>
        public const float HitTime = 0.55f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-hengsao_atlas", "熔骨横扫·图集版", CanvasW, CanvasH,
            (int)OriginX, (int)OriginY, Duration, Fps, "ground");

        public static readonly PxArchetype Archetype = PxArchetype.WeaponSlash;

        /// <summary>本条 7 阶色板（roster palette 原序；索引帧按此上色）。</summary>
        private static readonly uint[] Pal =
        {
            PxColor.Hex("#2B0E06"), PxColor.Hex("#6E1F0C"), PxColor.Hex("#B03A12"),
            PxColor.Hex("#E85A1E"), PxColor.Hex("#FF8A3C"), PxColor.Hex("#FFC490"),
            PxColor.Hex("#FFF0DC"),
        };

        // 四段边界（照定义覆盖默认轨：起手短、主体吃满弧面、收束留碎屑、余韵只剩余烬）
        private const float WindEnd = 0.27f;    // 起手 0–0.27s（f0–f8）
        private const float MainEnd = 0.825f;   // 主体 0.27–0.825s（f8–f24）
        private const float SettleEnd = 1.20f;  // 收束 0.825–1.20s（f25–f35）
        private const float MainPeak = 0.46f;   // 弧面最盛（占主帧）

        private float _t;

        public void Update(float dt)
        {
            _t += dt;
            if (_t > Duration + 0.05f) _t = Duration + 0.05f;
        }

        private static float HandX { get { return OriginX + 14f; } }
        private static float HandY { get { return OriginY - 40f; } }

        public void DrawBack(PxPainter p)
        {
            // 收束之后地上留一块贴地灼痕（随余韵一起灭）
            if (_t < MainEnd) return;
            float u = PxMath.Seg(_t, MainEnd, Duration);
            PxFireAtlas.Blit(p, PxFireAtlas.ScorchPatch, u, OriginX + 96f, OriginY + 1f,
                             0.95f, 0.62f, 0.85f * (1f - 0.55f * u), Pal);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t <= 0.001f) return;
            DrawWindup(p, t);
            DrawSweep(p, t);
            DrawSettle(p, t);
            DrawAfterglow(p, t);
        }

        /// <summary>起手：抬起的刃上聚热量（白热核先在刃口亮一点，火舌包住刃）。</summary>
        private void DrawWindup(PxPainter p, float t)
        {
            if (t >= WindEnd) return;
            float u = PxMath.Seg(t, 0f, WindEnd);
            float k = PxMath.OutQuad(u);
            float coreSc = 0.34f + 0.34f * k;
            PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, u * 0.5f, HandX, HandY,
                             coreSc, coreSc, 0.55f + 0.45f * k, Pal);
            PxFireAtlas.Blit(p, PxFireAtlas.FlameTongue, u * 0.45f, HandX - 2f, HandY + 6f,
                             0.36f + 0.30f * k, 0.42f + 0.42f * k, 0.85f * k, Pal);
        }

        /// <summary>主体：宽弧横扫，弧面占主帧；弧锋沿途崩出暖褐/熔橙碎块。</summary>
        private void DrawSweep(PxPainter p, float t)
        {
            if (t < WindEnd || t >= SettleEnd) return;
            float u = PxMath.Seg(t, WindEnd, MainEnd);
            float fade = t > MainEnd ? 1f - 0.45f * PxMath.Seg(t, MainEnd, SettleEnd) : 1f;
            float grow = 0.72f + 0.42f * PxMath.OutCubic(PxMath.Seg(t, WindEnd, MainPeak));
            if (t > MainPeak) grow = 1.14f + 0.06f * PxMath.Seg(t, MainPeak, MainEnd);
            float arcU = t < MainEnd ? u * 0.72f : 0.72f + 0.28f * PxMath.Seg(t, MainEnd, SettleEnd);
            // 横向压扁成"横扫月牙"：图元是竖着的月牙，scaleY 0.58 才读成横斩而不是竖劈
            float sy = 0.58f * grow;
            float sx = 1.18f * grow;
            PxFireAtlas.Blit(p, PxFireAtlas.ArcBand, arcU, HandX + 6f, OriginY - 4f,
                             sx, sy, 0.95f * fade, Pal);
            // 扫过的拖影（弧面滞后一薄层，补上"扫"的运动感）
            if (t < MainEnd)
            {
                float arcU2 = Math.Max(0f, arcU - 0.13f);
                PxFireAtlas.Blit(p, PxFireAtlas.ArcBand, arcU2, HandX + 2f, OriginY - 2f,
                                 sx * 0.96f, sy * 0.92f, 0.34f * fade, Pal);
            }

            // 沿弧崩出的碎块：确定性伪随机（角度/距离/尺寸），只在主体段出现
            for (int i = 0; i < 9; i++)
            {
                float seedA = _Frac(i * 0.6180339f + 0.11f);
                float seedD = _Frac(i * 0.381966f + 0.37f);
                float seedS = _Frac(i * 0.7548776f + 0.71f);
                float born = 0.06f + 0.62f * seedA;
                float life = 0.34f + 0.30f * seedD;
                float age = u - born;
                if (age < 0f || age > life) continue;
                float k = age / life;
                float ang = -0.10f - 1.05f * seedA;
                float dist = (34f + 128f * seedD) * (0.35f + 0.65f * PxMath.OutCubic(k));
                float x = HandX + (float)Math.Cos(ang) * dist;
                float y = OriginY - 26f + (float)Math.Sin(ang) * dist * 0.55f + 46f * k * k;
                float s = (3.2f + 5.6f * seedS) * (1f - 0.35f * k);
                int tier = k < 0.35f ? 5 : (k < 0.7f ? 4 : 3);
                p.Rect(x - s * 0.5f, y - s * 0.5f, s, s * 0.82f, Pal[tier], 1f - k * 0.7f);
                if (k < 0.5f) p.Dot(x, y - s * 0.4f, Pal[5], 0.7f * (1f - 2f * k));
            }
        }

        /// <summary>收束：弧刃压暗，碎屑沿弧溅落，只留少量薄烟尾迹。</summary>
        private void DrawSettle(PxPainter p, float t)
        {
            if (t < MainEnd || t >= SettleEnd) return;
            float u = PxMath.Seg(t, MainEnd, SettleEnd);
            PxFireAtlas.Blit(p, PxFireAtlas.SmokePuff, u, HandX + 40f, OriginY - 2f,
                             0.55f + 0.28f * u, 0.36f + 0.18f * u, 0.30f * (1f - u), Pal);
            for (int i = 0; i < 5; i++)
            {
                float sa = _Frac(i * 0.7548776f + 0.29f);
                float k = PxMath.Seg(u, 0.05f + 0.4f * sa, 1f);
                if (k <= 0f) continue;
                float x = HandX + 26f + 120f * sa;
                float y = OriginY - 20f + 40f * k * k;
                p.Rect(x, y, 2f, 2f, Pal[2], 0.9f * (1f - k));
            }
        }

        /// <summary>余韵：余烬从切口升起，沿地散掉。</summary>
        private void DrawAfterglow(PxPainter p, float t)
        {
            if (t < SettleEnd) return;
            float u = PxMath.Seg(t, SettleEnd, Duration);
            for (int i = 0; i < 6; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.53f);
                float sd = _Frac(i * 0.4142136f + 0.17f);
                float rise = PxMath.OutQuad(u) * (10f + 16f * sd);
                float x = HandX + 20f + 132f * sa;
                float y = OriginY - 2f - rise;
                float a = (1f - u) * (0.55f + 0.45f * sd);
                float s = 0.5f + 0.4f * sd;
                PxFireAtlas.Blit(p, PxFireAtlas.EmberGrain, sa * 0.9f + u * 0.3f, x, y, s, s, a, Pal);
            }
        }

        private static float _Frac(float v)
        {
            return v - (float)Math.Floor(v);
        }
    }
}
