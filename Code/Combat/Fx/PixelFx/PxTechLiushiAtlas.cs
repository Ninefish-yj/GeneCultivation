using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 流矢·图集版（px-tech-liushi_atlas）：投射召唤原型（ProjectileSummon）的跨类样板技能特效。
    /// 与 <see cref="PxTechHengsaoAtlas"/> 同一条量产路线：素材全部来自共享手绘火元素图集
    /// <see cref="PxFireAtlas"/>（索引帧 + 本条色板上色），不为单条新画素材；条目之间只差
    /// 阶段节拍、缩放、目标距离与色板重出。
    ///
    /// roster 定义（硬约束，不许改）：id tq_liushi，名 流矢，kind Ranged，原型=投射召唤；
    /// 1.2s / 30fps / 36 帧。四段 stages：
    ///   1 起手「手心一点白热核聚拢」→ 2 主体「白热头甩出，尾段火团冷却成烟」
    ///   → 3 收束「落点白芯爆一下 + 命中火星」→ 4 余韵「落点舔出小火舌，薄烟散尽」。
    /// 命中/落点 ≈ 0.60s。
    /// 色板（7 阶，只允许板内色，原序暗→亮）：
    ///   #3A1008 #8F2B10 #C83E12 #FF7A2A #FFB05A #FFE8C0 #FFFFFF。
    /// </summary>
    public sealed class PxTechLiushiAtlas : IPxEffect, IPxAimEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float OriginX = 72f;
        public const float OriginY = 232f;
        public const float Duration = 1.2f;
        public const int Fps = 30;
        /// <summary>命中/落点时刻（伤害结算点）：0.60s。</summary>
        public const float HitTime = 0.60f;
        /// <summary>目标水平距离夹取范围（画布像素），默认 150。</summary>
        public const float MinAimPx = 40f;
        public const float MaxAimPx = 224f;
        public const float DefaultAimPx = 150f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-liushi_atlas", "流矢·图集版", CanvasW, CanvasH,
            (int)OriginX, (int)OriginY, Duration, Fps, "ground");

        public static readonly PxArchetype Archetype = PxArchetype.ProjectileSummon;

        /// <summary>本条 7 阶色板（roster palette 原序；索引帧按此上色）。</summary>
        private static readonly uint[] Pal =
        {
            PxColor.Hex("#3A1008"), PxColor.Hex("#8F2B10"), PxColor.Hex("#C83E12"),
            PxColor.Hex("#FF7A2A"), PxColor.Hex("#FFB05A"), PxColor.Hex("#FFE8C0"),
            PxColor.Hex("#FFFFFF"),
        };

        // 四段边界（1.2s × 30fps = 36 帧；照 roster 建议边界落）
        private const float WindEnd = 0.20f;    // 起手 0–0.20s（f0–f5）
        private const float MainEnd = 0.60f;    // 主体 0.20–0.60s（f6–f17）
        private const float SettleEnd = 0.83f;  // 收束 0.60–0.83s（f18–f24）
        // 余韵 0.83–1.20s（f25–f35），末段吃到最后一帧

        private float _t;
        private float _aimX = DefaultAimPx;
        private float _aimY;

        /// <summary>落点水平位（原点 + aimX）；运行时由宿主写回真实目标距离。</summary>
        private float HitX { get { return OriginX + _aimX; } }
        /// <summary>落点高度（出手高度，随目标高低差微调）。</summary>
        private float HitY { get { return OriginY - 30f - _aimY; } }

        private static float HandX { get { return OriginX + 12f; } }
        private static float HandY { get { return OriginY - 34f; } }

        public void SetAim(float pDistPx, float pDyPx, bool pHasTarget)
        {
            _aimX = PxMath.Clamp(pDistPx, MinAimPx, MaxAimPx);
            _aimY = PxMath.Clamp(pDyPx, -48f, 48f);
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > Duration + 0.05f) _t = Duration + 0.05f;
        }

        public void DrawBack(PxPainter p)
        {
            // 落点贴地灼痕：命中之后才出现，随余韵一起变暗熄灭（只画背层地面痕）
            if (_t < MainEnd) return;
            float u = PxMath.Seg(_t, MainEnd, Duration);
            PxFireAtlas.Blit(p, PxFireAtlas.ScorchPatch, u, HitX, OriginY + 1f,
                             0.52f, 0.30f, 0.60f * (1f - 0.55f * u), Pal);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t <= 0.001f) return;
            DrawGather(p, t);   // 起手：手心一点白热核聚拢
            DrawThrow(p, t);    // 主体：白热头甩出并前进，尾段冷却成烟
            DrawHit(p, t);      // 收束：落点白芯爆一下 + 命中火星
            DrawLick(p, t);     // 余韵：落点舔出小火舌，薄烟散尽
        }

        /// <summary>
        /// 起手（f0–f5）：手心一点白热核聚拢。核很小，只在掌心亮一点，
        /// 不许直接满屏；帧内白热核由小渐亮，外围裹一层薄焰舌。
        /// </summary>
        private void DrawGather(PxPainter p, float t)
        {
            if (t >= WindEnd) return;
            float u = PxMath.Seg(t, 0f, WindEnd);
            float k = PxMath.OutQuad(u);
            // 白热核聚拢：尺寸 0.26 → 0.42，亮度 0.55 → 1
            float coreSc = 0.26f + 0.16f * k;
            PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, u * 0.5f, HandX, HandY,
                             coreSc, coreSc, 0.55f + 0.45f * k, Pal);
            // 掌心一小簇贴身小火舌（起手蓄势，不大）
            PxFireAtlas.Blit(p, PxFireAtlas.FlameTongue, u * 0.4f, HandX - 1f, HandY + 5f,
                             0.24f + 0.10f * k, 0.30f + 0.16f * k, 0.70f * k, Pal);
        }

        /// <summary>
        /// 主体（f6–f17）：白热头向右甩出并前进（火束/梭状，白热尖在前），
        /// 尾段火团冷却成烟——SmokePuff 跟在弹身后段，越飞越暗越淡。
        /// 头位沿出手方向推进到落点，带一段微拱轨迹；不是原地放大。
        /// </summary>
        private void DrawThrow(PxPainter p, float t)
        {
            if (t < WindEnd || t >= MainEnd) return;
            float u = PxMath.Seg(t, WindEnd, MainEnd);
            float k = PxMath.OutCubic(u);
            // 头位：从掌心沿直线推进到落点，中段微拱（向上凸一小段）
            float headX = PxMath.Lerp(HandX, HitX, k);
            float headY = PxMath.Lerp(HandY, HitY, u) - 5f * (float)Math.Sin(Math.PI * u);

            // 尾段烟团：跟在弹身后方，随推进冷却成烟、淡出（底中线锚点）
            float smokeA = 0.30f * (1f - u);
            PxFireAtlas.Blit(p, PxFireAtlas.SmokePuff, u * 0.6f, headX - 30f, headY + 7f,
                             0.42f + 0.10f * u, 0.30f + 0.06f * u, smokeA, Pal);

            // 直刺束（主体主力）：锚=左端中线，束身拖在白热头左后方，白热尖朝前
            PxFireAtlas.Blit(p, PxFireAtlas.StreakThrust, u * 0.7f, headX - 10f, headY,
                             0.36f, 1.00f, 0.92f * (1f - 0.15f * u), Pal);

            // 白热头：白热核在最前，芯里压一粒纯白点
            PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, u * 0.55f, headX, headY,
                             0.40f, 0.40f, 1f, Pal);
            p.Dot(headX, headY, Pal[6], 0.9f);

            // 沿途甩出的细小火星（确定性伪随机，只在主体段出现）
            for (int i = 0; i < 5; i++)
            {
                float seedA = _Frac(i * 0.6180339f + 0.13f);
                float seedD = _Frac(i * 0.381966f + 0.41f);
                float born = 0.05f + 0.55f * seedA;
                float life = 0.30f + 0.22f * seedD;
                float age = u - born;
                if (age < 0f || age > life) continue;
                float kk = age / life;
                float trail = (14f + 26f * seedD) * kk;
                float sx = headX - trail;
                float sy = headY + 4f - 8f * seedA * kk;
                float ss = 0.55f + 0.30f * seedD;
                PxFireAtlas.Blit(p, PxFireAtlas.EmberGrain, seedA * 0.9f + kk * 0.3f,
                                 sx, sy, ss, ss, 0.85f * (1f - 0.6f * kk), Pal);
            }
        }

        /// <summary>
        /// 收束（f18–f24）：落点白芯爆一下（WhiteCore 先胀后收）+ 命中火星四散。
        /// 量很小，只做小爆芯，不画大爆炸云/大环。
        /// </summary>
        private void DrawHit(PxPainter p, float t)
        {
            if (t < MainEnd || t >= SettleEnd) return;
            float v = PxMath.Seg(t, MainEnd, SettleEnd);

            // 白芯爆一下：起手瞬间胀开，随后快速收暗
            float coreSc = 0.34f + 0.42f * (1f - v);
            PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, v * 0.6f, HitX, HitY,
                             coreSc, coreSc, 1f - 0.35f * v, Pal);
            p.Dot(HitX, HitY, Pal[6], 0.95f * (1f - v));

            // 命中火星：少量 EmberGrain 自落点小范围放射，随即熄灭
            for (int i = 0; i < 6; i++)
            {
                float seedA = _Frac(i * 0.7548776f + 0.27f);
                float seedD = _Frac(i * 0.4142136f + 0.59f);
                float born = 0.04f + 0.22f * seedA;
                float life = 0.45f + 0.25f * seedD;
                float age = v - born;
                if (age < 0f || age > life) continue;
                float kk = age / life;
                float ang = -(float)Math.PI * 0.15f + (float)Math.PI * 1.3f * seedA; // 主要向外、略带上扬
                float dist = (10f + 22f * seedD) * PxMath.OutQuad(kk);
                float sx = HitX + (float)Math.Cos(ang) * dist;
                float sy = HitY + (float)Math.Sin(ang) * dist * 0.7f + 6f * kk * kk;
                float ss = 0.50f + 0.28f * seedD;
                int tier = kk < 0.4f ? 5 : (kk < 0.75f ? 4 : 2);
                PxFireAtlas.Blit(p, PxFireAtlas.EmberGrain, seedA * 0.8f,
                                 sx, sy, ss, ss, 0.9f * (1f - 0.7f * kk), Pal);
                p.Dot(sx, sy, Pal[tier], 0.6f * (1f - kk));
            }
        }

        /// <summary>
        /// 余韵（f25–f35）：落点舔出 1–2 簇小火舌（FlameTongue 小尺寸），
        /// 薄烟（SmokePuff）缓缓上升散尽；火舌与烟都随尾段进度淡出。
        /// </summary>
        private void DrawLick(PxPainter p, float t)
        {
            if (t < SettleEnd) return;
            float w = PxMath.Seg(t, SettleEnd, Duration);

            // 第一簇小火舌（主）：贴落点偏左，小尺寸，先立起再灭
            PxFireAtlas.Blit(p, PxFireAtlas.FlameTongue, w * 0.5f, HitX - 6f, OriginY - 2f,
                             0.40f, 0.52f * (1f - 0.25f * w), 0.92f * (1f - w), Pal);
            // 第二簇小火舌（偏右，更小更弱）
            PxFireAtlas.Blit(p, PxFireAtlas.FlameTongue, w * 0.5f + 0.15f, HitX + 13f, OriginY - 1f,
                             0.30f, 0.38f * (1f - 0.3f * w), 0.70f * (1f - w), Pal);

            // 薄烟散尽：烟团从落点升起、随 w 变薄变淡
            PxFireAtlas.Blit(p, PxFireAtlas.SmokePuff, w * 0.8f, HitX + 2f, OriginY - 4f - 10f * w,
                             0.38f + 0.12f * w, 0.28f + 0.08f * w, 0.22f * (1f - w), Pal);
        }

        private static float _Frac(float v)
        {
            return v - (float)Math.Floor(v);
        }
    }
}
