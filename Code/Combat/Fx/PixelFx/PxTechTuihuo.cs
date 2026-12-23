using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 退火·Ash Retreat（px-tech-tuihuo）：纯特效形状层。
    /// 剥落旋出的灰蓬碎屑、两道向右上扫出的旋风弧、原地冒烟余烬（贴地焦面 + 明灭暗红火芯 + 上浮烟）；
    /// 单位本身姿态由 ActorPosture 姿态控制器驱动，本层不再绘制自绘单位剪影。
    /// 112×92、原点 (56,80)、1.6s 单发、30fps、贴地。
    /// </summary>
    public sealed class PxTechTuihuo : IPxEffect
    {
        public const int FrameW = 112;
        public const int FrameH = 92;
        public const int FrameOx = 56;
        public const int FrameOy = 80;
        public const float Duration = 1.6f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-tuihuo", "退火·Ash Retreat",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float CollapseEnd = 0.16f;
        private const float FoldEnd = 0.42f;
        private const float DisperseEnd = 0.90f;
        private const float CY = -17f;

        private readonly uint[] _ash;
        private readonly uint[] _cols;
        private readonly int _seed;
        private float _t;

        public PxTechTuihuo() : this(null, 21) { }

        public PxTechTuihuo(uint[] palette = null, int seed = 21)
        {
            _ash = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#1A120E"), PxColor.Hex("#3E2E24"), PxColor.Hex("#6B5244"),
                PxColor.Hex("#96725A"), PxColor.Hex("#C29872")
            }, 5);
            // 烬屑拖尾色阶：亮头 → 中间 → 冷却 → 暗尾
            _cols = new[]
            {
                PxColor.Hex("#FF8A3A"), PxColor.Hex("#C83E12"),
                PxColor.Hex("#6B5244"), PxColor.Hex("#3E2E24")
            };
            _seed = seed * 37 + 19;
        }

        public void Update(float dt) { _t += dt; }

        private static uint AshColor(uint[] ash, float shade, bool warm)
        {
            if (warm) return PxColor.Mix(ash[2], PxColor.Hex("#4A160C"), 0.5f);
            return shade > 0.6f ? ash[4] : shade > 0.3f ? ash[3] : ash[2];
        }

        public void DrawBack(PxPainter p)
        {
            // 原地余烬摊的一缕暗红余光，散掉后还留着
            if (_t > CollapseEnd)
            {
                float k = 1f - PxMath.Smooth(DisperseEnd, Duration, _t);
                p.Glow(0f, -1f, 10f, _cols[1], 0.16f * k);
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 0) 起手灰蓬（0–0.16s）：塌灰聚在站位，第 0 帧起就有像素
            if (t <= CollapseEnd + 0.02f)
            {
                for (int i = 0; i < 10; i++)
                {
                    float ang = PxStick.H(_seed, i, 71) * PxStick.Tau;
                    float rad = 2f + 4.5f * PxStick.H(_seed, i, 72);
                    float x = (float)Math.Cos(ang) * rad;
                    float y = CY + 2f + (float)Math.Sin(ang) * rad * 0.55f;
                    p.Dot(x, y, i % 3 == 0 ? _cols[1] : (i % 3 == 1 ? _ash[3] : _ash[2]), 1f);
                    if (i < 4) p.Dot(x + 0.8f, y + 0.6f, _ash[4], 1f);
                }
                p.Dot(0f, CY + 1f, _ash[3], 1f);
            }

            // 1) 剥落的灰蓬：错峰脱开，被右侧气流卷起旋出，边飘边冷
            DrawMotes(p, t);

            // 2) 旋风弧：两道从站位两侧向右上扫出的风弧，卷起灰屑
            DrawWindArcs(p, t);

            // 3) 原地一摊冒烟余烬：贴地焦面 + 明灭暗红火芯 + 上浮烟
            if (t > CollapseEnd)
            {
                float settle = 1f - PxMath.Smooth(DisperseEnd, Duration, t);
                PxCharBrush.Patch(p, 0f, -0.5f, 8f, 1.6f, 313, _ash[0], _ash[1], _cols[1],
                    0.20f + 0.20f * settle);
                for (int i = 0; i < 3; i++)
                {
                    float bx = -3.5f + 3.5f * i;
                    float blink = 0.5f + 0.5f * (float)Math.Sin(t * 5f + i * 2.1f);
                    PxEmberBrush.Ember(p, bx, -0.6f, blink * settle, 0.9f, _cols, 0f);
                }
                // 烟：三粒渐淡的灰点往上飘，不做烟柱
                for (int i = 0; i < 3; i++)
                {
                    float age = PxMath.Wrap(t * 0.8f + i * 0.33f, 1f);
                    float sx = (i - 1f) * 1.6f + (float)Math.Sin(age * 4f) * 1.2f;
                    float sy = -1.5f - age * 8f;
                    p.Blend(sx, sy, _ash[2], 0.30f * (1f - age) * settle);
                }
            }
        }

        /// <summary>灰屑：出生在站位附近，螺旋向右上旋出，寿命内由暖转冷灰。</summary>
        private void DrawMotes(PxPainter p, float t)
        {
            const int N = 30;
            for (int i = 0; i < N; i++)
            {
                float B0 = 0.10f + (i / (float)(N - 1)) * 0.55f;
                float age = t - B0;
                if (age <= 0f) continue;
                float life = 0.70f + 0.50f * PxStick.H(_seed, i, 3);
                if (age > life) continue;
                float k = 1f - age / life;

                // 出生点：站位一带
                float x0 = PxStick.HS(_seed, i, 4) * 8f;
                float y0 = CY + PxStick.HS(_seed, i, 5) * 12f;
                float vx = PxStick.H(_seed, i, 6) * 16f - 2f;
                float vy = -PxStick.H(_seed, i, 7) * 14f;

                // 右侧气流卷起：水平加速 + 螺旋上下摆动 + 轻沉
                float wind = 22f * age;
                float sway = (float)Math.Sin(age * 7f + i * 1.3f) * 3f * age;
                float x = x0 + vx * age + wind + sway;
                float y = y0 + vy * age + 10f * age * age - sway * 0.5f;
                if (x > 42f) x = 42f;

                bool warm = PxStick.H(_seed, i, 8) < 0.25f;
                uint c = AshColor(_ash, PxStick.H(_seed, i, 9), warm && k > 0.4f);
                float size = 0.8f + 0.8f * PxStick.H(_seed, i, 10);
                p.Blend(x, y, c, 0.85f * k);
                if (warm && k > 0.4f) p.Dot(x, y, _cols[1], 0.5f * k);
                p.Dot(x, y, c, 0.5f * k);
                if (size > 1.2f) p.Dot(x - 0.8f, y + 0.6f, _ash[1], 0.5f * k);
            }
        }

        /// <summary>旋风弧：两道错相位的弧线，从身侧向右上扫出，随散灰一起淡出。</summary>
        private void DrawWindArcs(PxPainter p, float t)
        {
            if (t < FoldEnd - 0.05f) return;
            float fade = 1f - PxMath.Smooth(t, DisperseEnd - 0.10f, DisperseEnd + 0.10f);
            if (fade <= 0.02f) return;
            float prog = PxMath.Seg(t, FoldEnd, DisperseEnd);
            for (int i = 0; i < 2; i++)
            {
                float rr = 14f + 16f * prog + i * 5f;
                float a0 = -1.2f + i * 0.5f;
                float a1 = 0.7f + i * 0.3f;
                PxStick.Arc(p, 2f, -14f, rr, a0, a1, _ash[3], 0.40f * fade, 0.7f, 1f);
            }
        }
    }
}
