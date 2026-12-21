using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔骨穿·图集版（px-tech-ronggu_atlas）：B2「拳掌指」原型的跨类样板。
    /// 与程序版 <see cref="PxTechRonggu"/> 同一条 roster 定义，只是把素材换成**共享手绘火元素图集**，
    /// 用来验收"拳掌指直刺类特效能不能靠图集组合撑起量产"；验收通过后再把 tq_ronggu 的映射切到本 id、程序版退役。
    ///
    /// roster 定义（硬约束，不许改）：0.75s / 30fps / 22 帧（0.75×30=22.5，取 22），Melee，原型=拳掌指。
    /// 四段 stages（照定义节拍落）：
    ///   1 起手「手边一束熔红 streak 聚起」
    ///   2 主体「直刺扎到一点，端点四星芒 + 穿刺环」
    ///   3 收束「穿点亮橙爆一下，火星逆溅」（往回溅，不顺着飞）
    ///   4 余韵「穿刺环冷却成暗红残圈」，alpha 收到很低，不留亮芯。
    /// 色板（7 阶，只允许板内色，暗→亮）：#2B0E06 #6E1F0C #B03A12 #E85A1E #FF8A3C #FFC490 #FFF0DC。
    /// 素材：全部来自 <see cref="PxFireAtlas"/>（索引帧 + 本条色板上色），不为单条新画素材。
    /// 坐标：画布 480×270，施法原点 (72,232) 在左下（脚底），向右为正 x、向上为负 y。
    /// </summary>
    public sealed class PxTechRongguAtlas : IPxEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float OriginX = 72f;
        public const float OriginY = 232f;
        public const float Duration = 0.75f;
        public const int Fps = 30;
        /// <summary>直刺扎到一点的时刻（命中/伤害结算点），≈ f9（0.30×30=9）。</summary>
        public const float HitTime = 0.30f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-ronggu_atlas", "熔骨穿·图集版", CanvasW, CanvasH,
            (int)OriginX, (int)OriginY, Duration, Fps, "ground");

        public static readonly PxArchetype Archetype = PxArchetype.PalmFinger;

        /// <summary>本条 7 阶色板（roster palette 原序；索引帧按此上色）。</summary>
        private static readonly uint[] Pal =
        {
            PxColor.Hex("#2B0E06"), PxColor.Hex("#6E1F0C"), PxColor.Hex("#B03A12"),
            PxColor.Hex("#E85A1E"), PxColor.Hex("#FF8A3C"), PxColor.Hex("#FFC490"),
            PxColor.Hex("#FFF0DC"),
        };

        // 四段边界（0.75s×30fps=22 帧；边界换算帧号写进注释）
        private const float WindEnd = 0.17f;    // 起手 0–0.17s（f0–f4）
        private const float MainEnd = 0.42f;    // 主体 0.17–0.42s（f5–f12）
        private const float SettleEnd = 0.58f;  // 收束 0.42–0.58s（f13–f17）
        // 余韵 0.58–0.75s（f18–f21），吃到 Duration 最后一帧

        private float _t;

        public void Update(float dt)
        {
            _t += dt;
            if (_t > Duration + 0.05f) _t = Duration + 0.05f;
        }

        // 出手点（拳掌指位置，脚底原点上方）与命中点（直刺扎到的那一点）
        private static float HandX { get { return OriginX + 14f; } }
        private static float HandY { get { return OriginY - 38f; } }
        private static float HitX { get { return HandX + 126f; } }
        private static float HitY { get { return HandY - 2f; } }

        public void DrawBack(PxPainter p)
        {
            // 命中之后地上留一块贴地灼痕（随余韵一起灭），背层不抢前层
            if (_t < HitTime) return;
            float u = PxMath.Seg(_t, MainEnd, Duration);
            // 定义里穿刺只在端点留"暗红残圈"，不在地面留焦痕——背层不画任何东西
            if (u < 0f) return;
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t <= 0.001f) return;
            DrawWindup(p, t);
            DrawThrust(p, t);
            DrawSettle(p, t);
            DrawAfterglow(p, t);
        }

        /// <summary>起手（定义第 1 句：手边一束熔红 streak 聚起）：拳端白热核先聚亮，短火束从手边往前方拢起。</summary>
        private void DrawWindup(PxPainter p, float t)
        {
            if (t >= WindEnd) return;
            float u = PxMath.Seg(t, 0f, WindEnd);
            float k = PxMath.OutQuad(u);

            // 手边聚起的熔红短束：长度随蓄力拉长，锚=左端中线，从出手点向右伸
            float len = 26f + 62f * k;
            PxFireAtlas.Blit(p, PxFireAtlas.StreakThrust, u * 0.5f, HandX, HandY,
                             len / 170f, 0.62f, 0.55f + 0.40f * k, Pal);
            // 拳端白热核：越聚越亮，作为主体直刺的芯
            float coreSc = 0.30f + 0.30f * k;
            PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, u * 0.5f, HandX + 2f, HandY,
                             coreSc, coreSc, 0.50f + 0.45f * k, Pal);
            // 手边一缕火舌兜住拳，只做蓄势、不往前伸
            PxFireAtlas.Blit(p, PxFireAtlas.FlameTongue, u * 0.45f, HandX - 2f, HandY + 6f,
                             0.30f + 0.22f * k, 0.34f + 0.30f * k, 0.70f * k, Pal);
        }

        /// <summary>
        /// 主体（定义第 2 句：直刺扎到一点，端点四星芒 + 穿刺环）：
        /// 一束熔红直刺火束向右扎到命中点、末端收成一点；命中点炸出四根短芒与一圈穿刺环。
        /// 注意：主体是"直刺贯穿"，不是爆炸/火球——火束占画面主帧，芒与环只在端点。
        /// </summary>
        private void DrawThrust(PxPainter p, float t)
        {
            if (t < WindEnd || t >= SettleEnd) return;

            // 刺尖推进：WindEnd→HitTime 贯到命中点，HitTime→MainEnd 保持扎住
            float q;
            if (t <= HitTime)
                q = PxMath.OutCubic(PxMath.Seg(t, WindEnd, HitTime));
            else
                q = 1f;
            // 临近收束时火束整体压暗一层
            float fade = t > MainEnd ? 1f - 0.45f * PxMath.Seg(t, MainEnd, SettleEnd) : 1f;

            float fullLen = HitX - HandX;
            float len = fullLen * q;
            float tipX = HandX + len;
            float tipY = HandY - 2f * q;

            // 主体主力图元：直刺火束，右端收尖（图元本身右端收窄），不画成球形
            PxFireAtlas.Blit(p, PxFireAtlas.StreakThrust, PxMath.Seg(t, WindEnd, HitTime) * 0.8f,
                             HandX, HandY, len / 170f, 0.72f, 0.95f * fade, Pal);
            // 火束芯线：越靠近刺尖越亮，把"扎到一点"的端点钉出来
            for (float s = 0f; s <= 1f; s += 0.08f)
            {
                float x = HandX + len * s;
                float y = HandY - 2f * q * s;
                uint c = s > 0.82f ? Pal[5] : (s > 0.5f ? Pal[4] : Pal[3]);
                p.Dot(x, y, c, 0.9f * fade);
            }

            // 命中点之后才出星芒与穿刺环；未扎到时不画
            if (q < 0.9f) return;
            float hitK = PxMath.Seg(t, HitTime - 0.02f, HitTime + 0.05f);
            float ringFade = t > MainEnd ? 1f - 0.5f * PxMath.Seg(t, MainEnd, SettleEnd) : 1f;

            // 端点亮核（扎到那一点的白热芯）
            float coreSc = 0.42f + 0.16f * hitK;
            PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, hitK * 0.6f, HitX, HitY,
                             coreSc, coreSc, 0.85f * hitK * ringFade, Pal);

            // 四星芒：上 / 下 / 左 / 右 四根短芒，外芒 Pal[4]、内芒 Pal[5]，不长不喧宾夺主
            DrawStarSpikes(p, HitX, HitY, hitK * ringFade);

            // 穿刺环：贴地冲击环缩在命中点，随命中展开一圈，收束段压暗
            float ringU = PxMath.Seg(t, HitTime, MainEnd);
            PxFireAtlas.Blit(p, PxFireAtlas.ShockRing, ringU, HitX, HitY + 2f,
                             0.20f + 0.12f * ringU, 0.26f + 0.08f * ringU,
                             0.85f * ringFade, Pal);
        }

        /// <summary>命中点四根短芒（上/下/左/右），两层叠色。</summary>
        private void DrawStarSpikes(PxPainter p, float cx, float cy, float alpha)
        {
            if (alpha <= 0.01f) return;
            // 四个方向：右、左、上、下
            float[] dx = { 1f, -1f, 0f, 0f };
            float[] dy = { 0f, 0f, -1f, 1f };
            for (int i = 0; i < 4; i++)
            {
                float lenOuter = 12f + 3f * _Frac(i * 0.6180339f + 0.17f);
                // 外芒（橙红）
                p.Line(cx, cy, cx + dx[i] * lenOuter, cy + dy[i] * lenOuter, Pal[4], alpha);
                // 内芒（亮橙肤），更短更亮
                p.Line(cx, cy, cx + dx[i] * lenOuter * 0.55f, cy + dy[i] * lenOuter * 0.55f, Pal[5], alpha);
            }
            // 端点一颗亮点
            p.Dot(cx, cy, Pal[6], alpha);
        }

        /// <summary>收束（定义第 3 句：穿点亮橙爆一下，火星逆溅）：命中点亮橙闪一下，火星往回（左手侧）逆溅。</summary>
        private void DrawSettle(PxPainter p, float t)
        {
            if (t < MainEnd || t >= SettleEnd) return;
            float u = PxMath.Seg(t, MainEnd, SettleEnd);

            // 穿点亮橙爆一下：白热核前段最亮，后段压暗（不延续成火球）
            float flash = PxMath.OutQuad(1f - u);
            PxFireAtlas.Blit(p, PxFireAtlas.WhiteCore, u * 0.5f, HitX, HitY,
                             0.40f + 0.18f * flash, 0.40f + 0.18f * flash,
                             0.80f * flash, Pal);

            // 逆溅火星：从命中点往出手方向（左，角度≈π）回溅，带上下散开；不是顺向飞出去
            for (int i = 0; i < 8; i++)
            {
                float seedA = _Frac(i * 0.6180339f + 0.11f);
                float seedD = _Frac(i * 0.381966f + 0.37f);
                float seedS = _Frac(i * 0.7548776f + 0.71f);
                float born = 0.04f + 0.50f * seedA;
                float life = 0.45f + 0.35f * seedD;
                float age = u - born;
                if (age < 0f || age > life) continue;
                float k = age / life;
                // 逆溅方向：朝左（cos 为负），上下用 seedS 散开
                float ang = (float)Math.PI + (seedS - 0.5f) * 1.5f;
                float dist = (18f + 42f * seedD) * PxMath.OutCubic(k);
                float x = HitX + (float)Math.Cos(ang) * dist;
                float y = HitY + (float)Math.Sin(ang) * dist * 0.7f + 6f * k * k;
                float s = 1.6f + 2.2f * seedS;
                int tier = k < 0.35f ? 5 : (k < 0.7f ? 4 : 3);
                p.Rect(x - s * 0.5f, y - s * 0.5f, s, s * 0.82f, Pal[tier], 0.9f * (1f - k * 0.6f));
                if (k < 0.4f) p.Dot(x, y - s * 0.4f, Pal[5], 0.7f * (1f - 2f * k));
            }

            // 穿刺环在收束段继续压暗，交给余韵接管
            PxFireAtlas.Blit(p, PxFireAtlas.ShockRing, 1f, HitX, HitY + 2f,
                             0.30f, 0.32f, 0.34f * (1f - u), Pal);
        }

        /// <summary>余韵（定义第 4 句：穿刺环冷却成暗红残圈）：只剩低透明度暗红残圈，不留亮芯、不聚火星。</summary>
        private void DrawAfterglow(PxPainter p, float t)
        {
            if (t < SettleEnd) return;
            float u = PxMath.Seg(t, SettleEnd, Duration);
            // 残圈：整体压暗到很低 alpha，用板内暗红阶；不画 WhiteCore / Pal[5] / Pal[6] 亮阶
            float ringA = 0.13f * (1f - u);
            PxFireAtlas.Blit(p, PxFireAtlas.ShockRing, 0.20f, HitX, HitY + 2f,
                             0.28f, 0.30f, ringA, Pal);
            // 圈缘几颗将熄的暗红烬点，随时间沉低、变暗
            for (int i = 0; i < 4; i++)
            {
                float seedA = _Frac(i * 0.6180339f + 0.53f);
                float seedD = _Frac(i * 0.4142136f + 0.17f);
                float ang = seedA * PxMath.TAU;
                float r = 22f + 6f * seedD;
                float x = HitX + (float)Math.Cos(ang) * r;
                float y = HitY + 2f + (float)Math.Sin(ang) * r * 0.5f + 5f * u;
                float a = 0.30f * (1f - u) * (0.5f + 0.5f * seedD);
                p.Dot(x, y, Pal[2], a);
            }
        }

        /// <summary>确定性伪随机：取 [0,1) 小数部分，全程不使用 System.Random。</summary>
        private static float _Frac(float v)
        {
            return v - (float)Math.Floor(v);
        }
    }
}
