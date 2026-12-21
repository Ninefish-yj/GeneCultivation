using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 初炎·快矢（tq_chuyan_kuaishi）：⑨「掌心初炎化成一道快直金焰送出，不烈却极纯，落点干净」。
    /// 按 tech_roster 定义实现（硬约束）：1.5s / 30fps / 45 帧，palette 金色系
    /// (#100402 #352215 #533722 #92643B #D09C5E #FFD888 #FFE6B2 #FFF3D8)，Projectile v1。
    /// 节拍：掌心聚一点金焰(0–5帧) → 第 5 帧推掌同帧射出细直金焰梭(5–22帧) → 第 22 帧命中：
    /// 只有一点金火核钉在目标身上 + 极小一圈金芒 + 几粒金火星，**不放大爆炸** → 火核留存一拍再暗(22–45帧)。
    /// 定向契约：IPxAimEffect / PxStage.PlayAimed / PxTechniqueDirection；无目标则飞到射程末端把火核钉住。
    /// 素材：自有金色板 gold_lance / gold_core（tools/pxfx_book/build_atlas_books.py），不借 slash8 橙红件。
    /// </summary>
    public sealed class PxTechChuyanKuaishi : IPxEffect, IPxAimEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float OriginX = 72f;
        public const float OriginY = 232f;
        public const float Duration = 1.5f;
        public const int Fps = 30;
        public const float LaunchTime = 5f / 30f;      // 0.1667s 推掌发射帧
        public const float HitTime = 22f / 30f;        // 0.7333s 金焰梭抵达帧（伤害在此结算）
        public const float MaxAimPx = 224f;
        public const float DefaultAimPx = 150f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chuyan_kuaishi", "初炎·快矢", CanvasW, CanvasH,
            (int)OriginX, (int)OriginY, Duration, Fps, "ground");

        /// <summary>离线渲染 GIF 时置真：叠加火柴人施法者/靶子剪影；实机恒 false。</summary>
        public static bool PreviewDummies;

        // gold_lance 150×36：左端中线为锚；gold_core 44×44：中心为锚
        private const float LanceAx = 0f, LanceAy = 18f;
        private const float CoreCx = 22f, CoreCy = 22f;
        private const float PalmX = 16f, PalmY = -34f;

        // 金色板 8 阶（与 roster palette 一一对应，禁止串色）
        private static readonly uint C_Ash = PxColor.Hex("#352215");
        private static readonly uint C_Brown = PxColor.Hex("#533722");
        private static readonly uint C_Bronze = PxColor.Hex("#92643B");
        private static readonly uint C_Gold = PxColor.Hex("#D09C5E");
        private static readonly uint C_Light = PxColor.Hex("#FFD888");
        private static readonly uint C_Pale = PxColor.Hex("#FFE6B2");
        private static readonly uint C_White = PxColor.Hex("#FFF3D8");

        private float _t;
        private float _aimX = DefaultAimPx;
        private float _aimY;
        private bool _hasTarget;
        private PxTechChuyanKuaishiLegacy _legacy;
        private bool _legacyActive;

        private static PxFrameBook _lance, _core;
        private static bool _checked;

        private static void EnsureBooks()
        {
            if (_checked) return;
            _lance = PxFrameBook.Get("gold_lance");
            _core = PxFrameBook.Get("gold_core");
            _checked = true;
        }

        public void SetAim(float pDistPx, float pDyPx, bool pHasTarget)
        {
            _aimX = PxMath.Clamp(pDistPx, 40f, MaxAimPx);
            _aimY = PxMath.Clamp(pDyPx, -48f, 48f);
            _hasTarget = pHasTarget;
            if (_legacy != null) _legacy.SetAim(pDistPx, pDyPx, pHasTarget);
        }

        public void Update(float dt)
        {
            EnsureBooks();
            _t += dt;
            if (_t > Duration + 0.05f) _t = Duration + 0.05f;
            if (_legacyActive) _legacy.Update(dt);
        }

        private void EnsureLegacy()
        {
            EnsureBooks();
            if (_legacy == null)
            {
                _legacy = new PxTechChuyanKuaishiLegacy();
                _legacy.SetAim(_aimX, _aimY, _hasTarget);
                _legacy.Update(_t);
            }
            _legacyActive = true;
        }

        /// <summary>掌心位置（推掌时略微前送 6px）。</summary>
        private float PalmNow { get { return OriginX + PalmX + 6f * PxMath.OutQuad(PxMath.Seg(0f, LaunchTime, _t)); } }

        private float HitX { get { return OriginX + _aimX; } }
        private float HitY { get { return OriginY - _aimY - 30f; } }

        public void DrawBack(PxPainter p)
        {
            EnsureBooks();
            if (!_lance.Ready || !_core.Ready) { EnsureLegacy(); _legacy.DrawBack(p); return; }
            // 「落点干净」：地上不留焦痕，只有命中后极淡的一点热感
            float age = _t - HitTime;
            if (age > 0f && age < 0.5f)
            {
                float k = (1f - PxMath.Seg(age, 0f, 0.5f)) * 0.16f;
                p.Ellipse(HitX, -1f, 10f, 1.6f, C_Brown, k);
            }
        }

        public void Draw(PxPainter p)
        {
            EnsureBooks();
            if (!_lance.Ready || !_core.Ready) { EnsureLegacy(); _legacy.Draw(p); return; }
            float t = _t;
            if (t <= 0.001f) return;

            if (PreviewDummies)
            {
                PxBookPreview.Caster(p, t, LaunchTime, LaunchTime, HitTime, 1);
                PxBookPreview.Target(p, _aimX, -_aimY, t, HitTime, false);
            }

            float px = PalmNow;
            float py = OriginY + PalmY;
            float hx = HitX;
            float hy = HitY;

            if (t < LaunchTime)
            {
                // 起手：掌心聚一点金焰（极小、极稳），三粒金火星向心收拢
                float u = PxMath.Seg(t, 0f, LaunchTime);
                float sc = PxMath.Lerp(0.10f, 0.34f, PxMath.OutQuad(u));
                _core.Blit(p, 0, CoreCx, CoreCy, px, py, sc, sc, 0.55f + 0.45f * u);
                for (int i = 0; i < 3; i++)
                {
                    float a = i * 2.094f + t * 6f;
                    float rr = 13f * (1f - 0.6f * u);
                    p.Dot(px + (float)Math.Cos(a) * rr, py + (float)Math.Sin(a) * rr * 0.7f, C_Light, 0.7f * u);
                }
                return;
            }

            if (t < HitTime)
            {
                // 发力：推掌同帧射出一道细直金焰梭（细长、笔直、高速，带极短速度线）
                float u = PxMath.Seg(t, LaunchTime, HitTime);
                float e = PxMath.OutCubic(u);
                float reach = (_aimX - (px - OriginX)) * e;
                if (reach < 26f) reach = 26f;
                float span = reach + 22f;
                float sx = span / 150f;
                float yOff = -(hy - py) * e;
                int li = u < 0.34f ? 0 : (u < 0.7f ? 1 : 2);
                // 极短残影：梭身后两拍淡金重影（高速感 + 让细梭在满屏画布上看得见），不铺开成烟
                for (int g = 2; g >= 1; g--)
                {
                    float ug = u - 0.055f * g;
                    if (ug <= 0f) continue;
                    float eg = PxMath.OutCubic(ug);
                    float reachG = (_aimX - (px - OriginX)) * eg;
                    if (reachG < 26f) reachG = 26f;
                    float sg = (reachG + 22f) / 150f;
                    _lance.Blit(p, li, LanceAx, LanceAy, px, py - (hy - py) * eg, sg, 0.62f, g == 1 ? 0.34f : 0.18f);
                }
                _lance.Blit(p, li, LanceAx, LanceAy, px, py + yOff, sx, 0.62f, 0.97f);
                // 极短速度线：只在梭尾拖一小段，不铺画面
                if (u > 0.18f)
                {
                    float tailLen = 26f * (1f - 0.5f * u);
                    p.Line(px - tailLen, py + yOff, px - 2f, py + yOff, _ => C_Gold, 0.22f);
                    p.Line(px - tailLen * 0.8f, py + yOff - 4f, px - 4f, py + yOff - 3f, _ => C_Bronze, 0.16f);
                }
                return;
            }

            // 命中：一点金火核钉在目标身上 + 极小一圈金芒 + 几粒金火星，随后留存一拍再暗下去
            float age2 = t - HitTime;
            float life = Duration - HitTime;
            float u2 = PxMath.Seg(age2, 0f, life);
            int ci = (int)Math.Floor(u2 * _core.Count);
            if (ci < 0) ci = 0;
            if (ci > _core.Count - 1) ci = _core.Count - 1;
            float fade = 1f - PxMath.Smooth(0.62f, 1f, u2) * 0.92f;
            float coreSc = PxMath.Lerp(0.72f, 1.0f, PxMath.OutQuad(PxMath.Seg(age2, 0f, 0.12f)));
            _core.Blit(p, ci, CoreCx, CoreCy, hx, hy, coreSc, coreSc, fade);

            // 极小一圈金芒（只一圈，不外扩成爆炸）
            if (age2 < 0.22f)
            {
                float k = 1f - PxMath.Seg(age2, 0f, 0.22f);
                p.Circle(hx, hy, 9f + 7f * PxMath.Seg(age2, 0f, 0.22f), C_Light, 0.30f * k);
                p.Circle(hx, hy, 4.5f, C_White, 0.55f * k);
            }
            // 几粒金火星：溅一点就停
            if (age2 < 0.42f)
            {
                float k = 1f - PxMath.Seg(age2, 0f, 0.42f);
                for (int i = 0; i < 4; i++)
                {
                    float a = 0.8f + i * 1.57f;
                    float rr = 5f + 11f * PxMath.OutQuad(PxMath.Seg(age2, 0f, 0.42f));
                    p.Dot(hx + (float)Math.Cos(a) * rr, hy + (float)Math.Sin(a) * rr * 0.75f, C_Pale, 0.8f * k);
                }
            }
            // 命中后一拍内把梭收掉（被火核吸住）
            if (age2 < 0.06f)
            {
                float k = 1f - age2 / 0.06f;
                _lance.Blit(p, 2, LanceAx, LanceAy, px, py, Math.Max(0.05f, (hx - px) / 150f), 0.62f, 0.7f * k);
            }
        }
    }
}
