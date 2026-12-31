using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 受击闪光（D 版口径，对照 verification/hit_feedback/build_v4.py 的 VARIANTS["D"]）：
    /// 落点白热爆发 → 7 条扎入漫画冲击线 → 胸口 30px 辉光指数冷却；整体 0.36s 一次性、ground 层。
    ///
    /// 相位压缩：离线预览全套阈值按 0.50s 排布，实机寿命 0.36s 内把同一套相位走完，
    /// 折算量 tt = t × (0.50 / 0.36)，避免 0.36s 内相位被截断。
    /// boost 1.55 同时放大两处：落点尖刺长度、冲击线根部宽度。
    /// 身体受击层不在此画：受击者本人走原版 <c>startColorEffect(ActorColorEffect.Red)</c>（见 CombatHitFeedback），
    /// 本移植只画特效层——落点热爆发、四周扎入的漫画冲击线、随时间衰减的周身辉光。
    /// 80×64、原点 (40,54)。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxHitFlash : IPxEffect
    {
        /// <summary>D 版默认参数（与离线预览 VARIANTS["D"] 对齐）。</summary>
        public const int DefaultLines = 7;
        public const float DefaultGlow = 30.0f;
        public const float DefaultDuration = 0.36f;
        public const float DefaultBoost = 1.55f;

        /// <summary>预览相位基线时长（build_v4 全套动作阈值按 0.50s 排），实机时长向它折算压缩。</summary>
        public const float PhaseReferenceDuration = 0.50f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "hit-flash", "受击闪光", 80, 64, 40, 54, DefaultDuration, 30, "ground");

        private readonly uint[] _c;
        private readonly int _lines;
        private readonly float _side;
        private readonly float _glow;
        private readonly float _boost;
        private readonly PxMath.Rng _r;
        private readonly float[] _la, _ld, _ll, _lt0;
        private float _t;

        public PxHitFlash(uint[] palette = null, int lines = DefaultLines, int side = 1, int seed = 17,
            float glow = DefaultGlow, float boost = DefaultBoost)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#14040a"), PxColor.Hex("#3a0a14"), PxColor.Hex("#6a101c"), PxColor.Hex("#a01824"),
                PxColor.Hex("#d42a30"), PxColor.Hex("#ff5a50"), PxColor.Hex("#ff9a8a")
            }, 7);
            _lines = lines;
            _side = side;
            _glow = glow;
            _boost = boost;
            _r = new PxMath.Rng(seed);
            _la = new float[lines]; _ld = new float[lines]; _ll = new float[lines]; _lt0 = new float[lines];
            for (int i = 0; i < lines; i++)
            {
                _la[i] = -(float)Math.PI - 0.3f + ((i + _r.Range(0.25f, 0.75f)) / lines) * ((float)Math.PI + 0.6f);
                _ld[i] = _r.Range(15f, 19f);
                _ll[i] = _r.Range(6f, 9f);
                _lt0[i] = _r.Range(0f, 0.04f);
            }
        }

        public void Update(float dt) { _t += dt; }

        public void Draw(PxPainter p)
        {
            // 相位压缩：预览按 0.50s 排的阈值，折算进 0.36s 实机寿命内走完（口径同 build_v4 的 tt = t*(0.50/dur)）。
            float tt = _t * (PhaseReferenceDuration / DefaultDuration);

            // 身体锚点：无 actor 版本取胸口局部坐标；落点在胸口偏受力侧、略高
            float cx = 0f, cy = -16f;
            float hx = cx + _side * 12f, hy = cy - 5f;

            // 落点：一小团热爆发，先全白再拉出长短交错的尖刺（尖刺长度 ×boost）
            if (tt < 0.07f)
            {
                float big = tt < 0.035f ? 1f : 1.3f;
                float cold = tt < 0.035f ? 0f : 1f;
                for (int i = 0; i < 8; i++)
                {
                    float a = (i / 8f) * PxMath.TAU + 0.2f;
                    float L = (i % 2 != 0 ? 4f : 9f) * big * _boost;
                    p.Line(hx + (float)Math.Cos(a) * L * 0.45f * cold, hy + (float)Math.Sin(a) * L * 0.45f * cold,
                        hx + (float)Math.Cos(a) * L, hy + (float)Math.Sin(a) * L,
                        u => (u < 0.45f && cold == 0f) ? PxColor.White : u < 0.75f ? _c[6] : _c[4]);
                }
                if (cold == 0f)
                    foreach (var d in new[] { new[] { 0, 0 }, new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } })
                        p.Px(hx + d[0], hy + d[1], PxColor.White);
                p.Glow(hx, hy, 14f, _c[6], 0.5f * (1f - tt / 0.07f));
            }

            // 漫画冲击线：扎向身体后消失，根部在身侧、外端粗（线宽 ×boost），白芯红边
            for (int i = 0; i < _lines; i++)
            {
                float u = (tt - _lt0[i]) / 0.16f;
                if (u < 0f || u >= 1f) continue;
                float d0 = _ld[i] - 6f * PxMath.OutCubic(u);
                float L = _ll[i] * (1f - u);
                if (L < 1f) continue;
                float ca = (float)Math.Cos(_la[i]), sa = (float)Math.Sin(_la[i]) * 1.15f;
                float w = (2.8f - 1.6f * u) / 2f * _boost;
                float nx = -sa * w, ny = ca * w;
                float ex = cx + ca * (d0 + L), ey = cy + sa * (d0 + L);
                float px0 = cx + ca * d0, py0 = cy + sa * d0;
                PxCritterLib.Poly(p, new[]
                {
                    new[] { px0 - ca, py0 - sa },
                    new[] { ex + nx * 1.5f + ca, ey + ny * 1.5f + sa },
                    new[] { ex - nx * 1.5f + ca, ey - ny * 1.5f + sa }
                }, (x, y) => _c[3]);
                PxCritterLib.Poly(p, new[]
                {
                    new[] { px0, py0 },
                    new[] { ex + nx, ey + ny },
                    new[] { ex - nx, ey - ny }
                }, (x, y) => u < 0.5f ? PxColor.White : _c[6]);
            }

            // 周身辉光：开头白热，随后泛红，按指数冷却
            float k = (float)Math.Exp(-tt / 0.08f);
            if (k > 0.02f)
                p.Glow(cx, cy, _glow, tt < 0.058f ? PxColor.White : _c[5], 0.35f * k);
        }

        public void DrawBack(PxPainter p) { }
    }
}
