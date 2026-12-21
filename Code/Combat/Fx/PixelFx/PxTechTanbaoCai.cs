using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炭爆·踩裂（tq_tanbao_cai）：⑤「下踏震地」手绘组合版（贴地火浪 / 爆焰 / 火球均取自 slash8 手绘图层）。
    /// 肢体驱动：提膝蓄势、脚底聚焰(0–0.125) → 0.1667s（第 4 帧）跺地 = 触发帧：脚底压扁炽焰闪爆 + 粗笔触地裂纹同帧炸开 →
    /// 0.1667–0.4167 贴地火浪沿地面压扁推向目标前沿 → 0.4167s（第 10 帧）命中帧目标脚下爆焰 + 裂纹烟尘同拍结算 →
    /// 余烟收尾到 1.25s。定向契约保留：IPxAimEffect / PxStage.PlayAimed / PxTechniqueDirection；无目标冲满 MaxAimPx 末端炸开。
    /// 素材缺失时回退旧程序图元版（Legacy）。
    /// </summary>
    public sealed class PxTechTanbaoCai : IPxEffect, IPxAimEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float OriginX = 72f;
        public const float OriginY = 232f;
        public const float Duration = 1.25f;
        public const int Fps = 24;
        public const float HitTime = 10f / 24f;        // 0.4167s = 第 10 帧
        public const float LaunchTime = 4f / 24f;      // 0.1667s = 第 4 帧跺地触发帧
        public const float MaxAimPx = 224f;
        public const float DefaultAimPx = 150f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tanbao_cai", "炭爆·踩裂", CanvasW, CanvasH,
            (int)OriginX, (int)OriginY, Duration, Fps, "ground");

        /// <summary>离线渲染 GIF 时置真：叠加火柴人施法者/靶子剪影；实机恒 false。</summary>
        public static bool PreviewDummies;

        private const float OrbCx = 47f, OrbCy = 45f;
        private const float WaveAx = 4f, WaveAy = 90f;       // fire_wave 250×105 左端貼地锚点
        private const float WaveW = 246f;
        private const float BlastCx = 113f, BlastCy = 157f;
        private const float BlastYOffset = 20f;              // 贴地爆心：目标脚上约 20px

        private float _t;
        private float _aimX = DefaultAimPx;
        private float _aimY;
        private bool _hasTarget;
        private PxTechTanbaoCaiLegacy _legacy;
        private bool _legacyActive;

        private static PxFrameBook _orb, _wave, _blast;
        private static bool _checked;
        private static void EnsureBooks()
        {
            if (_checked) return;
            _orb = PxFrameBook.Get("fire_orb");
            _wave = PxFrameBook.Get("fire_wave");
            _blast = PxFrameBook.Get("blast_core");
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
                _legacy = new PxTechTanbaoCaiLegacy();
                _legacy.SetAim(_aimX, _aimY, _hasTarget);
                _legacy.Update(_t);
            }
            _legacyActive = true;
        }

        public void DrawBack(PxPainter p)
        {
            EnsureBooks();
            if (!_orb.Ready || !_wave.Ready || !_blast.Ready) { EnsureLegacy(); _legacy.DrawBack(p); return; }
            float t = _t;
            if (t <= 0.001f) return;
            float fade = PxArtBrush.FadeTail(t, Duration, 0.20f);
            float cx = _aimX;
            // 目标落点地面焦痕 + 粗裂
            float age = t - HitTime;
            if (age > 0f)
            {
                float k = (1f - PxMath.Seg(age, 0.26f, Duration - HitTime)) * fade;
                if (k > 0.01f)
                {
                    p.Ellipse(cx, -0.5f, 34f * k + 6f, 4.6f, PxColor.Hex("#2E160E"), 0.62f * k);
                    p.Ellipse(cx, -1.2f, 22f * k, 3.0f, PxColor.Hex("#8E1B08"), 0.38f * k);
                    DrawCracks(p, cx, 0f, 1f, 0.62f * k, 7);
                }
            }
            // 脚下跺地裂痕（触发后留痕）
            float sage = t - LaunchTime;
            if (sage > 0f)
            {
                float sk = (1f - PxMath.Seg(sage, 0.30f, Duration - LaunchTime)) * fade;
                if (sk > 0.01f)
                {
                    p.Ellipse(0f, 0f, 20f, 3.2f, PxColor.Hex("#2A0704"), 0.58f * sk);
                    DrawCracks(p, 0f, 0.5f, 0.72f, 0.55f * sk, 6);
                }
            }
        }

        private static void DrawCracks(PxPainter p, float cx, float cy, float scale, float alpha, int count)
        {
            uint ink = PxColor.Hex("#2A0704");
            uint hot = PxColor.Hex("#FF8A2A");
            for (int i = 0; i < count; i++)
            {
                float a = 0.15f + i * (3.0f / count) + PxStick.HS(37, i) * 0.22f;
                float c0 = (float)Math.Cos(a), s0 = (float)Math.Sin(a) * 0.30f;
                float r0 = 6f * scale, r1 = (20f + 14f * PxStick.HS(41, i)) * scale;
                float x0 = cx + c0 * r0, y0 = cy + s0 * r0;
                float xm = cx + c0 * (r0 + r1) * 0.5f + s0 * 5f * scale, ym = cy + s0 * (r0 + r1) * 0.5f + 2f;
                float x1 = cx + c0 * r1, y1 = cy + s0 * r1;
                // 粗笔触地裂：3 道并排墨线 + 亮橙炽芯，避免细线感
                for (int w = -1; w <= 1; w++)
                {
                    p.Line(x0, y0 + w, xm, ym + w * 0.7f, ink, alpha);
                    p.Line(xm, ym + w * 0.7f, x1, y1 + w, ink, alpha);
                }
                p.Line(x0, y0 - 0.5f, xm, ym - 0.5f, hot, alpha * 0.65f);
                p.Line(xm, ym - 0.5f, x1, y1 - 0.5f, hot, alpha * 0.48f);
            }
        }

        public void Draw(PxPainter p)
        {
            EnsureBooks();
            if (!_orb.Ready || !_wave.Ready || !_blast.Ready) { EnsureLegacy(); _legacy.Draw(p); return; }
            float t = _t;
            if (t <= 0.001f) return;

            if (PreviewDummies)
            {
                PxBookPreview.Caster(p, t, 0.125f, LaunchTime, HitTime, 2);
                PxBookPreview.Target(p, _aimX, -_aimY, t, HitTime, true);
            }

            float hx = OriginX + _aimX;
            float hy = OriginY - _aimY - BlastYOffset;
            float footX = OriginX - 2f, footY = OriginY - 5f;
            float tail = 1f - PxMath.Smooth(Duration - 0.16f, Duration, t);

            if (t < LaunchTime)
            {
                // 抬脚蓄势：脚底火种由小聚大
                float u = PxMath.Seg(t, 0f, LaunchTime);
                float sc = PxMath.Lerp(0.14f, 0.42f, PxMath.OutQuad(u)) * (1f + 0.07f * (float)Math.Sin(t * 48f));
                _orb.Blit(p, 0, OrbCx, OrbCy, footX, footY, sc * 1.15f, sc * 0.72f, 0.92f);
                return;
            }

            // 触发帧：脚底压扁炽焰闪爆 + 粗笔触地裂（同帧炸开）
            float sage = t - LaunchTime;
            if (sage < 0.20f)
            {
                float k = 1f - sage / 0.20f;
                float sc = PxMath.Lerp(0.55f, 0.95f, PxMath.OutCubic(sage / 0.20f));
                _orb.Blit(p, 0, OrbCx, OrbCy, footX, footY, sc * 1.25f, sc * 0.62f, 0.95f * k);
                int si = (int)Math.Floor(sage / 0.20f * 3f);
                if (si > 2) si = 2;
                _blast.Blit(p, si, BlastCx, BlastCy, footX, OriginY - 16f, 0.46f, 0.32f, 0.92f * k);
                DrawCracks(p, footX, footY + 3f, 0.9f + 0.6f * PxMath.OutCubic(sage / 0.20f), 0.88f * k, 6);
            }

            if (t < HitTime)
            {
                // 贴地火浪：手绘龙焰带压扁成贴地冲击波，从脚底沿地面推向目标前沿
                float u = PxMath.Seg(t, LaunchTime, HitTime);
                float e = PxMath.OutCubic(u);
                float frontX = OriginX + (hx - 8f - OriginX) * e;
                float span = frontX - OriginX + 18f;
                float sx = span / WaveW;
                float sy = 0.62f * PxMath.Lerp(0.70f, 1f, PxMath.Smooth(0.10f, 0.45f, u));
                float yOff = -(hy - OriginY) * 0.35f * u;
                _wave.Blit(p, 0, WaveAx, WaveAy, OriginX - 2f, OriginY - 2f + yOff, sx, sy, 0.97f);
                float orbSc = PxMath.Lerp(0.30f, 0.44f, u);
                _orb.Blit(p, 0, OrbCx, OrbCy, frontX, OriginY - 14f + yOff, orbSc * 1.15f, orbSc * 0.78f, 0.92f);
                return;
            }

            // 命中帧：目标脚下爆焰（含冲击火舌烟团）+ 首拍亮芯
            float age = t - HitTime;
            float u2 = PxMath.Seg(age, 0f, Duration - HitTime);
            int bi = (int)Math.Floor(u2 * _blast.Count);
            if (bi < 0) bi = 0;
            if (bi > _blast.Count - 1) bi = _blast.Count - 1;
            _blast.Blit(p, bi, BlastCx, BlastCy, hx, hy, 0.86f, 0.86f, tail);
            if (age < 0.10f)
            {
                float k = 1f - age / 0.10f;
                float sc = PxMath.Lerp(1.10f, 0.55f, age / 0.10f);
                _orb.Blit(p, 0, OrbCx, OrbCy, hx, hy + 4f, sc * 1.2f, sc * 0.8f, 0.85f * k);
            }
        }
    }
}