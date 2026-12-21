using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 初炎·快矢（tq_chuyan_kuaishi）：⑨「推掌焰束」手绘组合版（掌心火梭/焰束/爆焰均取自 slash8 手绘图层）。
    /// 肢体驱动：蓄焰回掌(0–0.125) → 0.1667s（第 4 帧）推掌发力 = 发射帧，龙身焰梭同帧从掌心射出 →
    /// 焰梭沿推掌方向拉长并锁定目标(0.1667–0.4167) → 0.4167s（第 10 帧）命中爆焰同拍炸开 → 烟团余烬收尾到 1.25s。
    /// 定向契约保留：IPxAimEffect / PxStage.PlayAimed / PxTechniqueDirection；无目标飞满 MaxAimPx 末端炸开；
    /// 伤害延迟到 HitTime 结算。素材缺失时回退旧程序图元版（Legacy）。
    /// </summary>
    public sealed class PxTechChuyanKuaishi : IPxEffect, IPxAimEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float OriginX = 72f;
        public const float OriginY = 232f;
        public const float Duration = 1.25f;
        public const int Fps = 24;
        public const float HitTime = 10f / 24f;        // 0.4167s = 第 10 帧
        public const float LaunchTime = 4f / 24f;      // 0.1667s = 第 4 帧推掌发射帧
        public const float MaxAimPx = 224f;
        public const float DefaultAimPx = 150f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chuyan_kuaishi", "初炎·快矢", CanvasW, CanvasH,
            (int)OriginX, (int)OriginY, Duration, Fps, "ground");

        /// <summary>离线渲染 GIF 时置真：叠加火柴人施法者/靶子剪影；实机恒 false。</summary>
        public static bool PreviewDummies;

        // 手绘组件源坐标（与 tools/pxfx_book/manifest.json / build_fx_books.py 裁切一致）
        private const float OrbCx = 47f, OrbCy = 45f;           // fire_orb 95×90 中心
        private const float SpearAx = 4f, SpearAy = 68f;        // dragon_spear 255×130 尾端锚点，头部朝 +x
        private const float SpearW = 251f, SpearH = 130f;
        private const float BlastCx = 113f, BlastCy = 157f;     // blast_core 240×250 内部爆心
        private const float PalmX = 16f, PalmY = -34f;          // 掌心相对脚下
        private const float BlastYOffset = 26f;

        private float _t;
        private float _aimX = DefaultAimPx;
        private float _aimY;
        private bool _hasTarget;
        private PxTechChuyanKuaishiLegacy _legacy;
        private bool _legacyActive;

        private static PxFrameBook _orb, _spear, _blast;
        private static bool _checked;
        private static void EnsureBooks()
        {
            if (_checked) return;
            _orb = PxFrameBook.Get("fire_orb");
            _spear = PxFrameBook.Get("dragon_spear");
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
                _legacy = new PxTechChuyanKuaishiLegacy();
                _legacy.SetAim(_aimX, _aimY, _hasTarget);
                _legacy.Update(_t);
            }
            _legacyActive = true;
        }

        private float PalmShift { get { return 8f * PxMath.OutQuad(PxMath.Seg(0.10f, LaunchTime, _t)); } }

        public void DrawBack(PxPainter p)
        {
            EnsureBooks();
            if (!_orb.Ready || !_spear.Ready || !_blast.Ready) { EnsureLegacy(); _legacy.DrawBack(p); return; }
            float t = _t;
            if (t <= 0.001f) return;
            float fade = PxArtBrush.FadeTail(t, Duration, 0.20f);
            // 命中后地面焦痕
            float age = t - HitTime;
            if (age > 0f)
            {
                float k = (1f - PxMath.Seg(age, 0.24f, Duration - HitTime)) * fade;
                if (k > 0.01f)
                {
                    p.Ellipse(_aimX, -1f, 24f * k + 4f, 3.4f, PxColor.Hex("#2E160E"), 0.58f * k);
                    p.Ellipse(_aimX, -1.5f, 15f * k, 2.2f, PxColor.Hex("#8E1B08"), 0.36f * k);
                }
            }
        }

        public void Draw(PxPainter p)
        {
            EnsureBooks();
            if (!_orb.Ready || !_spear.Ready || !_blast.Ready) { EnsureLegacy(); _legacy.Draw(p); return; }
            float t = _t;
            if (t <= 0.001f) return;

            if (PreviewDummies)
            {
                PxBookPreview.Caster(p, t, 0.125f, LaunchTime, HitTime, 1);
                PxBookPreview.Target(p, _aimX, -_aimY, t, HitTime, true);
            }

            float px = OriginX + PalmX + PalmShift;
            float py = OriginY + PalmY;
            float hx = OriginX + _aimX;
            float hy = OriginY - _aimY - BlastYOffset;
            float tail = 1f - PxMath.Smooth(Duration - 0.16f, Duration, t);

            if (t < LaunchTime)
            {
                // 蓄焰回掌：掌心火球由小聚大、微脉动
                float u = PxMath.Seg(t, 0f, LaunchTime);
                float sc = PxMath.Lerp(0.16f, 0.52f, PxMath.OutQuad(u)) * (1f + 0.06f * (float)Math.Sin(t * 46f));
                _orb.Blit(p, 0, OrbCx, OrbCy, px, py, sc, sc, 0.92f);
                // 收拢中的手绘火星（极少量暖点）
                uint hot = PxColor.Hex("#FFE27A");
                for (int i = 0; i < 5; i++)
                {
                    float a = i * 1.257f + t * 9f;
                    float rr = 16f * (1f - 0.55f * u);
                    p.Ellipse(px + (float)Math.Cos(a) * rr, py + (float)Math.Sin(a) * rr * 0.7f, 1.1f, 1.1f, hot, 0.75f * u);
                }
                return;
            }

            if (t < HitTime)
            {
                // 推掌焰束：龙身手绘焰梭从掌心沿出手方向拉长，前端火球作焰头（出掌帧即发射帧）
                float u = PxMath.Seg(t, LaunchTime, HitTime);
                float e = PxMath.OutCubic(u);
                float reach = (_aimX - (px - OriginX)) * e;
                if (reach < 48f) reach = 48f;    // 出掌那一拍即从掌心窜出清晰火梭，不是一根细线
                float frontX = px + reach;
                float span = reach + 14f;
                float sx = span / SpearW;
                float sy = 0.58f * PxMath.Lerp(0.66f, 1f, PxMath.Smooth(0.15f, 0.55f, u));
                float yOff = -(hy - py) * 0.55f * u;
                _spear.Blit(p, 0, SpearAx, SpearAy, px, py + yOff, sx, sy, 0.98f);
                float orbSc = PxMath.Lerp(0.34f, 0.46f, u);
                _orb.Blit(p, 0, OrbCx, OrbCy, frontX, py + yOff - 2f, orbSc, orbSc, 0.95f);
                // 拖尾残影：两道半透明先出帧（同一素材错位，速度感）
                if (u > 0.12f)
                {
                    _spear.Blit(p, 0, SpearAx, SpearAy, px - 10f, py + yOff + 2f, sx * 0.82f, sy * 0.86f, 0.22f);
                }
                return;
            }

            // 命中帧：先爆焰（贴目标中心，含冲击/火舌/烟团），首拍叠亮火球闪白
            float age = t - HitTime;
            float u2 = PxMath.Seg(age, 0f, Duration - HitTime);
            int bi = (int)Math.Floor(u2 * _blast.Count);
            if (bi < 0) bi = 0;
            if (bi > _blast.Count - 1) bi = _blast.Count - 1;
            _blast.Blit(p, bi, BlastCx, BlastCy, hx, hy, 0.74f, 0.74f, tail);
            if (age < 0.10f)
            {
                float k = 1f - age / 0.10f;
                float sc = PxMath.Lerp(1.05f, 0.55f, age / 0.10f);
                _orb.Blit(p, 0, OrbCx, OrbCy, hx, hy, sc, sc, 0.85f * k);
            }
        }
    }
}