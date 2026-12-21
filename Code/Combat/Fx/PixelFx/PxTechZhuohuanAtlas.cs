using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灼环·图集版（px-tech-zhuohuan_atlas）：Field「领域光环」原型的跨类样板持续型特效。
    /// 与程序版 <see cref="PxTechZhuohuan"/> 同一条 roster 定义，只是把素材换成**共享手绘火元素图集**，
    /// 用来验收"手绘组合能不能撑起量产领域光环"；验收通过后再把 tq_zhuohuan 的映射切到本 id、程序版退役。
    ///
    /// roster 定义（硬约束）：3.9s / 30fps / 117 帧，Field；四段 stages
    ///   1 起手：脚下一点白闪，炭火暗下
    ///   2 主体：火环沿地面前锋奔涌向外扩张成环（2–3 道先后推进，非一整圈原地放大）
    ///   3 收束：环锋扫过留下贴地灼痕，环体压暗
    ///   4 余韵：环散成几点暖烬，贴地灭掉
    /// 色板（9 阶，只允许板内色，按原序暗→亮）：#2A140C #5C2A12 #9A4A1E #D97A33 #F2A95C
    ///   #FBE0B8 #FFE26B #FFF4E6 #FFFFFF。图集索引帧只编码 0..7 阶，BlitIndexed 会把序号夹到
    ///   数组前 8 阶上；第 9 阶最亮 #FFFFFF 只在本类自己的像素原语（白闪点）里使用。
    /// 素材：全部来自 PxFireAtlas（索引帧 + 本条色板上色），不为单条新画素材。
    /// </summary>
    public sealed class PxTechZhuohuanAtlas : IPxEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float OriginX = 72f;
        public const float OriginY = 232f;
        public const float Duration = 3.9f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhuohuan_atlas", "灼环·图集版", CanvasW, CanvasH,
            (int)OriginX, (int)OriginY, Duration, Fps, "ground");

        public static readonly PxArchetype Archetype = PxArchetype.DomainAura;

        /// <summary>本条 9 阶色板（roster palette 原序；索引帧按此上色）。</summary>
        private static readonly uint[] Pal =
        {
            PxColor.Hex("#2A140C"), PxColor.Hex("#5C2A12"), PxColor.Hex("#9A4A1E"),
            PxColor.Hex("#D97A33"), PxColor.Hex("#F2A95C"), PxColor.Hex("#FBE0B8"),
            PxColor.Hex("#FFE26B"), PxColor.Hex("#FFF4E6"), PxColor.Hex("#FFFFFF"),
        };

        // 四段边界（3.9s × 30fps = 117 帧；照定义覆盖默认轨：主体段最长，环要真的奔涌）
        private const float WindEnd = 0.50f;    // 起手 0–0.50s（f0–f14）
        private const float MainEnd = 2.20f;   // 主体 0.50–2.20s（f15–f65）
        private const float SettleEnd = 3.10f; // 收束 2.20–3.10s（f66–f92）
        // 余韵 3.10–3.90s（f93–f116）

        /// <summary>环心：原点前下方 30px 处，贴地。</summary>
        private static float RingX { get { return OriginX + 30f; } }
        private static float RingY { get { return OriginY - 1f; } }

        // 火环"奔涌"：主体段里每 RingInterval 秒起一道新环，环彼此重叠形成持续的火场，
        // 每道环推进 RingLife，最终半径逐道加宽（RingBaseRadius → RingMaxRadius）。
        private const int RingCount = 6;
        private const float RingInterval = 0.34f;
        private const float RingLife = 1.05f;
        private const float RingBaseRadius = 64f;
        private const float RingStepRadius = 11f;
        private const float RingMaxRadius = 118f;

        private float _t;

        public void Update(float dt)
        {
            _t += dt;
            if (_t > Duration + 0.05f) _t = Duration + 0.05f;
        }

        /// <summary>背层：贴地灼痕——环锋扫过之处先留痕，随余韵一起淡掉。</summary>
        public void DrawBack(PxPainter p)
        {
            if (_t < WindEnd) return;

            // 环锋当前到达半径：主体段向外推进，收束后停在最大半径，余韵压暗淡出。
            float surge = PxMath.OutCubic(PxMath.Seg(_t, WindEnd, SettleEnd));
            float reached = 10f + RingMaxRadius * surge;
            float after = PxMath.Seg(_t, SettleEnd, Duration);
            float baseAlpha = 0.55f * (1f - 0.75f * after);

            // 沿椭圆摊 9 块灼痕：每块在环锋扫到它所在半径之后才显形。
            const int N = 7;
            for (int i = 0; i < N; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.13f);
                float sr = 22f + 88f * sa;
                float born = PxMath.Seg(reached, sr, sr + 14f);
                if (born <= 0f) continue;
                float ang = (float)Math.PI * (0.18f + 0.64f * i / (N - 1));
                float x = RingX + (float)Math.Cos(ang) * sr;
                float y = RingY - (float)Math.Sin(ang) * sr * 0.34f;
                PxFireAtlas.Blit(p, PxFireAtlas.ScorchPatch, sa * 0.7f, x, y + 5f,
                                 0.42f, 0.22f, 0.50f * baseAlpha * born, Pal);
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t <= 0.001f) return;
            DrawFlash(p, t);
            DrawRingSurge(p, t);
            DrawSettle(p, t);
            DrawEmbers(p, t);
        }

        /// <summary>起手：脚下一小点白闪（WhiteCore 小尺寸、短），随后立刻暗下去；不许满屏。</summary>
        private void DrawFlash(PxPainter p, float t)
        {
            if (t >= WindEnd + 0.05f) return;   // 与第一道环起点重叠 0.05s，避免中间夹空帧
            float u = PxMath.Seg(t, 0f, WindEnd + 0.05f);
            // 先聚一点，到中段闪出白热核，末段压暗成炭火暗斑。
            float k = PxMath.OutQuad(u);
            float coreSc = 0.26f + 0.22f * k;
            float coreA = 0.85f * (u < 0.55f ? u / 0.55f : 1f - 0.6f * (u - 0.55f) / 0.45f);
            PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, u * 0.6f, RingX, RingY - 4f,
                             coreSc, coreSc, coreA, Pal);
            // 最亮一瞬用第 9 阶纯白点一下（图集索引帧用不到该阶，只在原语里用）。
            if (u > 0.35f && u < 0.65f)
            {
                p.Dot(RingX, RingY - 4f, Pal[8], 0.8f * (1f - Math.Abs(u - 0.5f) / 0.15f));
            }
            // 起手末尾：炭火暗下，脚下留一小片暗褐色贴地斑。
            if (u > 0.7f)
            {
                float a = 0.7f * (u - 0.7f) / 0.3f;
                p.Ellipse(RingX, RingY, 16f, 4.6f, Pal[1], a);
            }
        }

        /// <summary>主体：2–3 道火环先后从环心向外推进，环锋亮、环体暗，贴地压扁，读作奔涌扩张。</summary>
        private void DrawRingSurge(PxPainter p, float t)
        {
            if (t < WindEnd || t >= SettleEnd) return;

            for (int i = 0; i < RingCount; i++)
            {
                float rad = RingBaseRadius + RingStepRadius * i;
                if (rad > RingMaxRadius) rad = RingMaxRadius;
                DrawRing(p, t, RingInterval * i, rad, RingLife, i % 2 == 0 ? 0.92f : 0.74f, i % 2 == 0 ? 6 : 5);
            }

            // 环锋上窜的火舌：沿最外圈环锋分布，确定性伪随机，只在主体段明灭。
            float mainU = PxMath.Seg(t, WindEnd, MainEnd);
            const int T = 5;
            for (int i = 0; i < T; i++)
            {
                float sa = _Frac(i * 0.7548776f + 0.31f);
                float sd = _Frac(i * 0.4142136f + 0.57f);
                float born = 0.10f + 0.55f * sa;
                float life = 0.30f + 0.25f * sd;
                float age = mainU - born;
                if (age < 0f || age > life) continue;
                float k = age / life;
                float ang = (float)Math.PI * (0.20f + 0.60f * sa);
                float r = RingBaseRadius + 34f * sd;
                float x = RingX + (float)Math.Cos(ang) * r;
                float y = RingY - (float)Math.Sin(ang) * r * 0.34f;
                float tongueSc = 0.22f + 0.16f * sd;
                PxFireAtlas.Blit(p, PxFireAtlas.FlameTongue, k, x, y,
                                 tongueSc, tongueSc * 1.35f, 0.80f * (1f - 0.5f * k), Pal);
            }
        }

        /// <summary>单道推进环：延迟后从中心向外扩，前锋亮色、锋后压暗；贴地 sy 压扁。</summary>
        private void DrawRing(PxPainter p, float t, float pDelay, float pRadius,
                              float pLife, float pAlpha, int pTier)
        {
            float age = t - WindEnd - pDelay;
            if (age < 0f || age > pLife) return;
            float q = age / pLife;
            float e = PxMath.OutCubic(q);
            float rx = 10f + pRadius * e;
            // 图集 ShockRing 280×90，锚=椭圆心；scaleX 按半宽 140 折算，scaleY 压到 0.34 贴地。
            float sx = rx / 140f;
            float sy = sx * 0.46f;
            // 环锋（刚扩出来的一截）亮，锋后随推进压暗；整体随收尾衰减。
            // 环锋亮、锋后压暗，但整道环在寿命内都保持可读（不能像闪光一样一闪就没，
            // 领域光环是"持续的火场"）
            float front = q < 0.42f ? 1f : 1f - 0.30f * (q - 0.42f) / 0.58f;
            float alpha = pAlpha * front * (0.34f + 0.66f * (1f - q));
            PxFireAtlas.Blit(p, PxFireAtlas.ShockRing, q, RingX, RingY, sx, sy, alpha, Pal);
        }

        /// <summary>收束：环体外沿留下贴地灼痕（背层已画），环体整体压暗、残环变薄变淡。</summary>
        private void DrawSettle(PxPainter p, float t)
        {
            if (t < MainEnd || t >= SettleEnd) return;
            float u = PxMath.Seg(t, MainEnd, SettleEnd);
            // 残环压暗：半径停在最大圈，整体透明度与亮度随 u 衰减。
            float rx = 18f + RingMaxRadius * (1f - 0.12f * u);
            float sx = rx / 140f;
            float sy = sx * 0.46f;
            float alpha = 0.32f * (1f - u);
            PxFireAtlas.Blit(p, PxFireAtlas.ShockRing, 0.85f, RingX, RingY, sx, sy, alpha, Pal);

            // 环体上零星暗红火点，随收束熄灭。
            const int D = 6;
            for (int i = 0; i < D; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.43f);
                float sb = _Frac(i * 0.381966f + 0.81f);
                float ang = (float)Math.PI * (0.22f + 0.56f * sa);
                float r = 26f + 72f * sb;
                float x = RingX + (float)Math.Cos(ang) * r;
                float y = RingY - (float)Math.Sin(ang) * r * 0.34f;
                p.Dot(x, y, Pal[2], 0.55f * (1f - u));
            }
        }

        /// <summary>余韵：环只剩几点暖烬贴地明灭并灭掉，不许再有大面积亮色。</summary>
        private void DrawEmbers(PxPainter p, float t)
        {
            if (t < SettleEnd) return;
            float u = PxMath.Seg(t, SettleEnd, Duration);
            const int E = 6;
            for (int i = 0; i < E; i++)
            {
                float sa = _Frac(i * 0.6180339f + 0.53f);
                float sd = _Frac(i * 0.4142136f + 0.17f);
                float r = 12f + 42f * sa;
                float ang = (float)Math.PI * (0.25f + 0.50f * sd);
                float x = RingX + (float)Math.Cos(ang) * r;
                float y = RingY - (float)Math.Sin(ang) * r * 0.30f;
                // 明灭：随时间与种子抖动，末段整体熄灭。
                float flick = 0.55f + 0.45f * (float)Math.Sin(_t * (6f + 4f * sd) + i * 1.7f);
                float a = (1f - u) * (0.50f + 0.50f * sd) * flick;
                float s = 0.45f + 0.30f * sd;
                PxFireAtlas.Blit(p, PxFireAtlas.EmberGrain, sa * 0.9f + u * 0.3f, x, y,
                                 s, s, a, Pal);
            }
        }

        /// <summary>确定性伪随机：只取小数部分，全程不使用 Random / Unity API。</summary>
        private static float _Frac(float v)
        {
            return v - (float)Math.Floor(v);
        }
    }
}
