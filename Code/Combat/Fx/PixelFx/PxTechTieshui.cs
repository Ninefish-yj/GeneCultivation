using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 铁水·Molten Iron（px-tech-tieshui）：熔骨律·三阶，Ranged·Damage/Projectile，投射物。
    /// 现象：一团白热熔滴被甩出去，落地摊成一小片发亮液面，边沿慢慢变暗。
    /// 四拍：起手（掌心熔滴压成一团分层圆点）→ 主体（白芯+橙壳+外晕的熔滴沿短弧甩出，
    ///      带滞后尾迹与几颗甩落小滴）→ 命中（一圈 8–12 颗向外溅射的小珠，液面在地面摊开）
    ///      → 余韵（液面内横向流动亮带，边沿一圈冷却固化变暗，末段整体变暗、亮带收缩）。
    /// 不画箭矢/弹道标志；造型全自绘，只用 PxBrushSlag / PxEmberBrush 与 PxPainter 通用手法。
    /// 180×88、原点 (24,72)、1.4s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechTieshui : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tieshui", "铁水·Molten Iron", 180, 88, 24, 72, 1.4f, 30, "ground");

        private const float Launch = 0.12f;
        private const float FlyEnd = 0.60f;
        private const float SplatEnd = 0.78f;
        private const float Gone = 1.40f;

        private const float X0 = 4f;
        private const float X1 = 130f;
        private const float PeakH = 30f;

        private struct Trail
        {
            public float Lag, Off, Size, Seed;
        }

        private struct Bead
        {
            public float Vx, Vy, B0, Seed;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _char, _ember;
        private readonly Trail[] _trail;
        private readonly Bead[] _beads;
        private float _t;

        public PxTechTieshui(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFF0C8"), PxColor.Hex("#FFC66A"),
                PxColor.Hex("#FF8E2A"), PxColor.Hex("#D24A0E"), PxColor.Hex("#8A2A08"),
                PxColor.Hex("#2B0C05")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFFBD6"), PxColor.Hex("#FFDE8E"),
                PxColor.Hex("#FF9E3C"), PxColor.Hex("#C9480E")
            };
            _soot = PxColor.Hex("#3A1E12");
            _char = PxColor.Hex("#2B0C05");
            _ember = PxColor.Hex("#8A2A08");

            var r = new PxMath.Rng(seed * 17 + 3);

            // 飞行尾迹：头后拖的几颗小滴，滞后越久越冷
            _trail = new Trail[4];
            for (int i = 0; i < _trail.Length; i++)
            {
                _trail[i] = new Trail
                {
                    Lag = 0.018f + 0.016f * i,
                    Off = r.Range(-1.4f, 1.4f),
                    Size = 1.8f - 0.15f * i,
                    Seed = r.Int(0, 9000)
                };
            }

            // 落地溅射小珠：十颗，侧向上抛，落地后散尽
            _beads = new Bead[10];
            for (int i = 0; i < _beads.Length; i++)
            {
                float a = -0.15f + (i / 9f) * (float)Math.PI; // 上半圈散开
                float sp = r.Range(30f, 66f);
                _beads[i] = new Bead
                {
                    Vx = (float)Math.Cos(a) * sp,
                    Vy = -(float)Math.Sin(a) * sp * 0.85f,
                    B0 = FlyEnd + 0.015f * (i % 2),
                    Seed = r.Int(0, 9000)
                };
            }
        }

        /// <summary>熔滴头部位置：短弧抛体。</summary>
        private static void HeadAt(float t, out float x, out float y)
        {
            if (t <= Launch) { x = X0; y = -4f; return; }
            float u = PxMath.Clamp((t - Launch) / (FlyEnd - Launch));
            float e = PxMath.OutQuad(u) * 0.55f + u * 0.45f;
            x = X0 + (X1 - X0) * e;
            y = -4f - 4f * PeakH * (e - e * e);
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>背层：飞行影随、落地摊开的宽液面。</summary>
        public void DrawBack(PxPainter p)
        {
            if (_t > Launch && _t < FlyEnd)
            {
                HeadAt(_t, out float x, out float y);
                float k = PxMath.Clamp(1f - (-y) / (PeakH + 6f));
                p.Ellipse(x, 1f, 4.5f, 1.5f, _soot, 0.32f * k);
            }

            if (_t >= FlyEnd)
            {
                float age = _t - FlyEnd;
                float grow = PxMath.OutQuad(PxMath.Clamp(age / 0.22f));
                float rx = 14f + 7f * grow;   // 宽 28–42px
                float ry = 3.4f + 3.0f * grow;
                float heat = PxMath.Clamp(1f - age / 1.35f);
                float bandK = PxMath.Clamp(1f - age / 1.00f);
                // 贴地暗橙渍：压在液面下，收尾仍托住一片焦痕
                p.Ellipse(X1, 1f, rx * 1.12f, ry * 1.45f, _hot[5], 0.34f * heat);
                PxBrushSlag.Pool(p, X1, 0.5f, rx, ry, 913, _hot, heat, bandK);
            }
        }

        /// <summary>前层：分层熔滴、尾迹、溅射小珠与液面亮带。</summary>
        public void Draw(PxPainter p)
        {
            float x, y;
            HeadAt(_t, out x, out y);

            // —— 起手：掌心熔滴压成分层圆点 ——
            if (_t <= Launch + 0.04f)
            {
                float u = PxMath.Clamp(_t / Launch);
                float k = 0.35f + 0.65f * u;
                p.Glow(X0, y, 5.5f, _hot[2], 0.34f * k);
                p.Circle(X0, y, 3.2f, _hot[3], 0.9f * k);
                p.Circle(X0, y, 2.0f, _hot[2], 0.9f * k);
                p.Dot(X0, y, _hot[0], 0.97f * k);
            }

            // —— 主体：分层白热熔滴 + 滞后尾迹 + 甩落小滴 ——
            if (_t > Launch && _t < FlyEnd)
            {
                float u = PxMath.Clamp((_t - Launch) / (FlyEnd - Launch));
                float k = 1f - 0.15f * u;

                // 6–10px 滞后熔丝
                float px, py;
                HeadAt(_t - 0.05f, out px, out py);
                p.Line(px, py, x, y, _hot[3], 0.5f * k);
                p.Line(px + (x - px) * 0.5f, py + (y - py) * 0.5f, x, y, _hot[2], 0.7f * k);

                // 尾迹小滴
                for (int i = 0; i < _trail.Length; i++)
                {
                    float tt = _t - _trail[i].Lag;
                    if (tt <= Launch) continue;
                    float tx, ty;
                    HeadAt(tt, out tx, out ty);
                    float life = 1f - (float)i / _trail.Length * 0.85f;
                    PxEmberBrush.Ember(p, tx + _trail[i].Off * 0.5f, ty + _trail[i].Off,
                        life * k, _trail[i].Size, _spark, 0f);
                }

                // 白芯 + 橙壳 + 外晕
                p.Glow(x, y, 5.5f, _hot[2], 0.40f * k);
                p.Circle(x, y, 3.2f, _hot[3], 0.90f * k);
                p.Circle(x, y, 2.0f, _hot[2], 0.90f * k);
                p.Dot(x, y, _hot[0], 0.97f);
                p.Dot(x + 0.7f, y + 0.5f, _hot[1], 0.75f * k);
            }

            // —— 命中：一圈溅射小珠向外散开 ——
            if (_t >= FlyEnd - 0.02f && _t < SplatEnd + 0.10f)
            {
                float age = _t - FlyEnd;
                for (int i = 0; i < _beads.Length; i++)
                {
                    Bead b = _beads[i];
                    float a = age - (b.B0 - FlyEnd);
                    if (a < 0f) continue;
                    float lx, ly;
                    PxEmberBrush.Fly(X1, 0.5f, b.Vx, b.Vy, a, 0f, 24f, out lx, out ly);
                    float bk = PxMath.Clamp(1f - a / 0.42f);
                    PxEmberBrush.Ember(p, lx, ly, bk, 1.6f, _spark, 0f);
                }
                if (age < 0.12f)
                {
                    float k = PxMath.Clamp(1f - age / 0.12f);
                    p.Dot(X1, 0.5f, _hot[0], k);
                    p.Glow(X1, 0.5f, 6f, _hot[1], 0.35f * k);
                }
            }

            // —— 余韵：液面几点白热慢慢退掉 ——
            if (_t > FlyEnd + 0.2f)
            {
                float age = _t - FlyEnd;
                float k = PxMath.Clamp(1f - (age - 0.2f) / 0.5f);
                p.Dot(X1 - 4f, 0.5f, _ember, 0.5f * k);
                p.Dot(X1 + 5f, 0.5f, _hot[5], 0.4f * k);
            }
        }
    }
}
