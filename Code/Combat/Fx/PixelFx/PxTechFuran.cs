using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 复燃·Rekindle（px-tech-furan）：纯特效形状层。
    /// 两拍明灭的火记焦斑（重拍透白热、轻拍暗一档）、指尖轻触闪光与火星、命中白闪、
    /// 第二下火星迸射、冷却后飘起的余烬；单位本身姿态由 ActorPosture 姿态控制器驱动，
    /// 本层不再绘制自绘单位剪影。
    /// 112×84、原点 (56,72)、4.2s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechFuran : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-furan", "复燃·Rekindle",
            112, 84, 56, 72, 4.2f, 30, "ground");

        private const float Dur = 4.2f;
        private const float Tap1At = 0.55f;
        private const float Tap2At = 1.55f;
        private const float MarkGone = 3.55f;
        private const float HoldPeriod = 1.25f;
        private const float MarkX = 18f, MarkY = -24f;
        private const int Seed = 917;

        // [拍点, 强度, 是否重拍(lub)]：lub 整记亮一下，dub 轻一点
        private static readonly float[][] Beats =
        {
            new[] { 0.0f, 1f, 1f }, new[] { 0.30f, 0.5f, 0f }
        };

        private readonly uint[] _c;
        private readonly uint[] _spark;
        private readonly uint _white;
        private readonly int _seed;
        private readonly List<float[]> _rim = new List<float[]>();
        private float _t;

        public PxTechFuran(uint[] palette = null, int seed = 7)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#160503"), PxColor.Hex("#381007"), PxColor.Hex("#6E1B0B"),
                PxColor.Hex("#A82E0E"), PxColor.Hex("#E85A1A"), PxColor.Hex("#FF8A3A"),
                PxColor.Hex("#FFC88A"), PxColor.Hex("#FFF3D8")
            }, 8);
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };
            _white = PxColor.White;
            _seed = seed * 41 + 13;

            // 火记焦边：不规则焦黑点，右下方留缺口不挂满，读成塌掉的一边
            var r = new PxMath.Rng(_seed);
            int n = 14;
            for (int i = 0; i < n; i++)
            {
                float a = i / (float)n * PxMath.TAU + r.Range(-0.16f, 0.16f);
                _rim.Add(new[]
                {
                    a, 8.5f * r.Range(0.92f, 1.12f), 6.5f * r.Range(0.92f, 1.12f), r.Range(0f, PxMath.TAU)
                });
            }
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>两拍包络：up 重拍、light 轻拍、h 当前最强重拍（快涨慢落）。</summary>
        private void MarkBeat(out float up, out float light, out float h)
        {
            up = light = h = 0f;
            float hold = _t - Tap2At;
            if (hold < 0f || hold > MarkGone - Tap2At) return;
            foreach (var b in Beats)
            {
                float age = PxMath.Wrap(hold - b[0], HoldPeriod);
                if (age < 0f) continue;
                float env = age < 0.055f ? PxMath.Smooth(0f, 0.055f, age)
                    : 1f - PxMath.Smooth(0.055f, 0.24f, age);
                env = Math.Max(0f, env) * b[1];
                if (b[2] > 0.5f) { up += env; h = Math.Max(h, env); }
                else light += env;
            }
            up = PxMath.Clamp(up);
            light = PxMath.Clamp(light);
            h = PxMath.Clamp(h);
        }

        // ======================= 背层：影子、火记余光 =======================

        public void DrawBack(PxPainter p)
        {
            // 脚下影子
            p.Ellipse(0f, 1.2f, 9f, 2.0f, _c[0], 0.30f);

            MarkBeat(out float up, out float light, out float h);
            if (_t >= Tap2At && _t < MarkGone)
            {
                float g = 0.10f + 0.22f * h + 0.08f * light;
                p.Glow(MarkX, MarkY, 11f + 3f * h, _c[3], g);
            }
        }

        // ======================= 前层：火记 + 余韵 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;

            PxStick.Shake(t, Tap2At, 0.28f, 2.4f, _seed + 21, out float shx, out float shy);

            // 1) 第一下轻触：触点一小簇闪光 + 两颗火星，不做冲击定格
            float tap1 = PxStick.Hit(t, Tap1At, 0.033f, 0.18f);
            if (tap1 > 0.02f)
            {
                p.Glow(MarkX - 2f, MarkY - 2f, 5f, _c[3], 0.45f * tap1);
                p.Dot(MarkX - 2f, MarkY - 2f, _c[6], tap1);
            }
            PxStick.Sparks(p, MarkX - 2f, MarkY - 2f, t, Tap1At, 0.35f, 6,
                -2.9f, -0.4f, 20f, 60f, 240f, _seed + 11, _spark, 1f, 1.3f, -1f);

            // 2) 火记团：第二下弹出后悬停，两拍明灭
            MarkBeat(out float up, out float light, out float h);
            if (t >= Tap2At && t < MarkGone)
                DrawMark(p, h, light, shx, shy);

            // 3) 第二下命中定格白闪
            PxStick.Impact(p, MarkX + shx, MarkY + shy, t, Tap2At, 14f, 0.95f,
                _white, _c[2], _c[1], _seed + 31, 9, 0.22f);

            // 4) 第二下火星迸射
            PxStick.Sparks(p, MarkX, MarkY, t, Tap2At, 0.70f, 20,
                -3.05f, -0.30f, 30f, 90f, 260f, _seed + 41, _spark, 1f, 1.4f, -1f);

            // 5) 余韵：火记冷却后飘起的余烬
            DrawRisingEmbers(p, t);
        }

        /// <summary>悬停火记：不规则焦记斑 + 明灭焦边 + 重拍透白热的心核。</summary>
        private void DrawMark(PxPainter p, float h, float light, float shx, float shy)
        {
            float heat = 0.20f + 0.55f * h + 0.16f * light;
            float mx = MarkX + shx, my = MarkY + shy;

            PxCharBrush.Patch(p, mx, my, 8f, 6.5f, Seed, _c[0], _c[1], _c[3], heat);

            // 焦边焦黑点：右下缺口段不挂
            foreach (var e in _rim)
            {
                if (e[0] > 0.2f && e[0] < 1.9f) continue;
                float x = mx + (float)Math.Cos(e[0]) * e[1];
                float y = my + (float)Math.Sin(e[0]) * e[2];
                float blink = 0.55f + 0.45f * (float)Math.Sin(_t * 5f + e[3]);
                uint col = h > 0.55f ? _c[4] : blink > 0.7f ? _c[3] : _c[2];
                p.Dot(x, y, col, 0.55f + 0.45f * h);
            }

            // 记心：暗红余烬明灭，重拍中心透一点白热
            p.Dot(mx, my, h > 0.5f ? _c[4] : _c[3], 0.85f);
            if (h > 0.55f)
            {
                p.Px(mx, my, _c[6]);
                p.Glow(mx, my, 4f, _c[4], 0.30f * h);
            }
        }

        /// <summary>余韵：火记冷却后缓缓上飘散掉的余烬，收尾淡出。</summary>
        private void DrawRisingEmbers(PxPainter p, float t)
        {
            if (t < MarkGone - 0.15f) return;
            float fadeEnd = 1f - PxMath.Seg(t, Dur - 0.30f, Dur);
            if (fadeEnd <= 0.01f) return;
            const int N = 12;
            for (int i = 0; i < N; i++)
            {
                float life = 0.80f + 0.60f * PxStick.H(_seed, i, 21);
                float delay = 0.70f * PxStick.H(_seed, i, 22);
                float a = t - MarkGone - delay;
                if (a <= 0f) continue;
                float cyc = (a % life) / life;
                float k = (1f - cyc) * fadeEnd;
                if (k <= 0.03f) continue;
                float x = MarkX + (PxStick.HS(_seed, i, 23) * 10f) * (0.4f + 0.6f * cyc)
                        + 4f * (float)Math.Sin(cyc * 6f + i);
                float y = MarkY - (18f + 26f * PxStick.H(_seed, i, 24)) * cyc;
                PxEmberBrush.Ember(p, x, y, k, 1.0f + 0.6f * k, _spark, 0.6f);
            }
        }
    }
}
