using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 重生光翼（phoenix-wings，九律被动·三拍演出）：受击——一对火翼自背部展开，弧形翼骨伸出，
    /// 飞羽层层展开上扬，翼根火星上飘；末尾自翼尖向内收拢、褪成橙红余烬消散。
    /// 160×120、原点 (80,92)、时长 1.2s 一次性、地面背景。
    /// 纯特效层：无 actor 剪影，翼根按胸口/背固定锚点近似。
    /// </summary>
    public sealed class PxPhoenixWings : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("phoenix-wings", "重生光翼", 160, 120, 80, 92, 1.2f, 30, "ground");

        private const int FeathersPerSide = 8;
        private const float WingX = 56f;   // 展开半宽
        private const float WingY = 42f;   // 翼尖上扬高度（幅值）

        private static readonly uint[] DefaultPalette =
        {
            PxColor.Hex("#fff2cc"), PxColor.Hex("#ffe28a"), PxColor.Hex("#ffd28a"), PxColor.Hex("#ff9a4c"),
            PxColor.Hex("#ff5a2a"), PxColor.Hex("#c9281f"), PxColor.Hex("#8a1f17"), PxColor.Hex("#4a0f14")
        };

        private sealed class Ember
        {
            public float X, Y, Vx, Vy, Phase, Life;
        }

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly List<Ember> _embers = new List<Ember>();
        private float _t;

        public PxPhoenixWings() : this(null, 31) { }

        public PxPhoenixWings(uint[] palette = null, int seed = 31)
        {
            _c = PxColor.Fit(palette ?? DefaultPalette, 8);
            _r = new PxMath.Rng(seed);
            for (int i = 0; i < 5; i++)
            {
                _embers.Add(new Ember
                {
                    X = _r.Range(-6f, 6f),
                    Y = -4f,
                    Vx = _r.Range(-6f, 6f),
                    Vy = -_r.Range(18f, 34f),
                    Phase = _r.Range(0f, PxMath.TAU),
                    Life = _r.Range(0.5f, 0.8f)
                });
            }
        }

        // 翼骨弧线上的点：u 0 翼根 → 1 翼尖，先上挑再外展成弧（非 V 字直线）
        private static (float X, float Y) Bone(float side, float u)
        {
            float x = side * WingX * u;
            float y = -4f - WingY * (float)Math.Sin(u * Math.PI * 0.62f);
            return (x, y);

        }

        public void Update(float dt)
        {
            _t = Math.Min(Meta.Duration, _t + dt);
        }

        private void DrawWing(PxPainter p, float side)
        {
            // 0–0.3s 翼骨伸出；0.3–0.8s 飞羽展开；0.8–1.2s 自翼尖向内收拢褪烬
            float boneK = PxMath.Smooth(0f, 0.3f, _t);
            float featherK = PxMath.Smooth(0.3f, 0.6f, _t);
            float fold = PxMath.Smooth(0.8f, 1.2f, _t);
            float fade = 1f - fold;
            if (fade <= 0.01f) return;

            // 翼骨：暖色弧脉，从根到尖
            var prev = Bone(side, 0f);
            for (int i = 1; i <= 10; i++)
            {
                float u = i / 10f * boneK;
                var pt = Bone(side, u);
                p.Line(prev.X, prev.Y, pt.X, pt.Y, x => _c[4], fade * 0.9f);
                prev = pt;
            }

            // 飞羽：沿骨弧排布，根短尖长；外缘亮黄白 → 内层橙红 → 翼根暗红
            for (int i = 0; i < FeathersPerSide; i++)
            {
                float u = 0.16f + 0.84f * (i / (float)(FeathersPerSide - 1));
                var root = Bone(side, u);
                float len = PxMath.Lerp(14f, 38f, u) * featherK * (1f - 0.35f * fold);
                if (len < 1f) continue;
                // 羽毛指向：沿骨弧向外后方扇出，略微上扬
                float ang = side * (0.5f + 0.5f * u) - (float)Math.PI / 2f + 0.35f * (1f - u);
                float dx = (float)Math.Cos(ang) * len;
                float dy = (float)Math.Sin(ang) * len;
                float tx = root.X + dx, ty = root.Y + dy;
                // 收拢时翼尖往根方向缩
                tx = PxMath.Lerp(root.X, tx, 1f - 0.5f * fold);
                ty = PxMath.Lerp(root.Y, ty, 1f - 0.5f * fold);

                // 色阶：根暗红 → 中橙 → 尖亮黄白
                p.Line(root.X, root.Y, tx, ty, q =>
                    q < 0.3f ? _c[6] : q < 0.65f ? _c[4] : (q < 0.9f ? _c[2] : _c[0]),
                    fade * (0.75f + 0.25f * u));
                // 羽毛宽度：邻列 1px 羽枝
                float nx = -(float)Math.Sin(ang), ny = (float)Math.Cos(ang);
                p.Line(root.X + nx * 0.8f, root.Y + ny * 0.8f, tx + nx * 0.8f, ty + ny * 0.8f,
                    q => q < 0.5f ? _c[5] : _c[3], fade * 0.55f);
            }
        }

        public void DrawBack(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(0.8f, 1.2f, _t);
            if (fade <= 0.01f) return;
            // 翼后一团很淡的暖底光
            p.Disc(0f, -20f, 50f, _c[6], 0.10f * fade);
            DrawWing(p, -1f);
        }

        public void Draw(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(0.8f, 1.2f, _t);
            if (fade <= 0.01f) return;

            DrawWing(p, 1f);

            // 翼根火星上飘：0.3–0.9s
            float emK = PxMath.Smooth(0.3f, 0.45f, _t) * (1f - PxMath.Smooth(0.85f, 1.05f, _t));
            if (emK > 0.01f)
            {
                foreach (var e in _embers)
                {
                    float age = _t - 0.3f;
                    if (age < 0f) continue;
                    float x = e.X + e.Vx * age + (float)Math.Sin(age * 5f + e.Phase) * 1.5f;
                    float y = e.Y + e.Vy * age;
                    float k = 1f - PxMath.Smooth(0f, e.Life, age);
                    if (k <= 0.01f) continue;
                    p.Dot(x, y, k > 0.5f ? _c[2] : _c[4], k * emK);
                    p.Glow(x, y, 4f, _c[3], 0.25f * k * emK);
                }
            }

            // 翼根一团暖光，收拢时熄灭
            p.Glow(0f, -4f, 18f, _c[4], 0.22f * fade);
        }
    }
}
