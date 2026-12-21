using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎龙降·龙口（tq_yanlongjiang_longkou）：⑦「一斩成龙」手绘组合版（素材源 = 用户认可的 slash8 样片）。
    /// 分镜严格跟样片 24fps：0.00–0.125s 静立蓄势→0.125–0.167s 剑劈火弧起势→0.167–1.917s 巨型火环成形、龙首龙身盘绕并拉长锁敌→
    /// 1.7917s（第 43 帧）命中起爆→巨幅白热放射星爆/火球团/烟团/余烬（15 帧爆焰收尾）→总时长 2.4167s。
    /// 定向契约保留：IPxAimEffect / PxStage.PlayAimed / PxTechniqueDirection 写回目标距离；画布原点 = 施法者脚下，
    /// 飞行帧绕锚点按 k=aimX/253 缩放使龙首末帧正落目标；命中帧爆焰贴目标中心；无目标/目标死亡飞满 MaxAimPx 末端炸开。
    /// 伤害由 TechniqueCaster 延迟到 HitTime 命中帧结算，与爆焰起爆同一拍。素材缺失时回退旧程序图元版（Legacy）。
    /// </summary>
    public sealed class PxTechYanlongjiangLongkou : IPxEffect, IPxAimEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float OriginX = 96f;
        public const float OriginY = 232f;
        public const float Duration = 3.2f;            // roster 定义：3.2s / 30fps / 96 帧
        public const int Fps = 30;
        public const float HitTime = 2.5f;             // 2.5s = 第 75 帧，命中爆焰起爆帧
        // 五段节拍（按定义 stages：蓄势 / 斩出 / 飞行 / 命中爆焰 / 余烬）
        public const float WindEnd = 0.30f;            // 蓄势 0–0.30s（0–8 帧）
        public const float CutEnd = 0.50f;             // 斩出 0.30–0.50s（9–14 帧）
        public const float EmberStart = 3.05f;         // 余烬 3.05–3.20s（92–95 帧）
        public const float MaxAimPx = 248f;            // 最大射程 7.75 格（1 格 = 32px）
        public const float DefaultAimPx = 176f;        // 离线预览默认目标距离 5.5 格

        // 手绘帧书 canonical 坐标（480×270，与 tools/pxfx_book/manifest.json 一致）
        private const float BookAx = 100f, BookAy = 232f;
        private const float AimRefPx = 253f;           // 样片目标落点 canonical x=353 距锚点 253
        private const float BlastCx = 353f, BlastCy = 177f;
        private const float BlastYOffset = 26f;        // 目标脚上约 26px 为爆心

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlongjiang_longkou", "炎龙降·龙口", CanvasW, CanvasH,
            (int)OriginX, (int)OriginY, Duration, Fps, "ground");

        /// <summary>离线渲染 GIF 时置真：叠加火柴人施法者/靶子剪影；实机恒 false。</summary>
        public static bool PreviewDummies;

        private float _t;
        private float _aimX = DefaultAimPx;
        private float _aimY;
        private bool _hasTarget;
        private PxTechYanlongjiangLongkouLegacy _legacy;
        private bool _legacyActive;

        private static PxFrameBook _flight, _blast;
        private static bool _booksChecked;
        private static void EnsureBooks()
        {
            if (_booksChecked) return;
            _flight = PxFrameBook.Get("longkou_flight");
            _blast = PxFrameBook.Get("longkou_blast");
            _booksChecked = true;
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
            if (_legacyActive) _legacy.Update(dt);
        }

        private void EnsureLegacy()
        {
            EnsureBooks();
            if (_legacy == null)
            {
                _legacy = new PxTechYanlongjiangLongkouLegacy();
                _legacy.SetAim(_aimX, _aimY, _hasTarget);
                _legacy.Update(_t);
            }
            _legacyActive = true;
        }

        public void DrawBack(PxPainter p)
        {
            EnsureBooks();
            if (!_flight.Ready || !_blast.Ready) { EnsureLegacy(); _legacy.DrawBack(p); return; }
            float t = _t;
            if (t <= 0.001f) return;
            float fade = PxArtBrush.FadeTail(t, Duration, 0.28f);
            uint cChar = PxColor.Hex("#2E160E");
            uint cDark = PxColor.Hex("#8E1B08");
            // 施法者脚下暖影
            p.Ellipse(0f, 2f, 22f, 5f, cChar, 0.32f * fade);
            p.Ellipse(0f, 2f, 12f, 3f, cDark, 0.26f * fade);
            // 命中后地面焦痕（留到结束）
            float age = t - HitTime;
            if (age > 0f)
            {
                float k = PxMath.Smooth(0f, 0.10f, age) * fade;
                float rx = 46f;
                float cx = _aimX;
                p.Ellipse(cx, 1.5f, rx, rx * 0.30f, cChar, 0.58f * k);
                p.Ellipse(cx, 1.0f, rx * 0.70f, rx * 0.20f, cDark, 0.46f * k);
                p.Ellipse(cx, 0.8f, rx * 0.40f, rx * 0.12f, PxColor.Hex("#D9360E"), 0.34f * k * (1f - 0.5f * PxMath.Seg(age, 0.2f, 1.0f)));
                for (int i = 0; i < 6; i++)
                {
                    float a = -0.9f + i * 0.36f + PxStick.HS(71, i) * 0.12f;
                    float c0 = (float)Math.Cos(a * 0.85f), s0 = (float)Math.Sin(a) * 0.30f;
                    p.Line(cx + c0 * rx * 0.22f, 1.2f + s0 * rx * 0.22f,
                        cx + c0 * rx * 0.86f, 1.2f + s0 * rx * 0.86f, PxColor.Hex("#2A0704"), 0.55f * k);
                }
            }
        }

        public void Draw(PxPainter p)
        {
            EnsureBooks();
            if (!_flight.Ready || !_blast.Ready) { EnsureLegacy(); _legacy.Draw(p); return; }
            float t = _t;
            if (t <= 0.001f) return;

            if (PreviewDummies)
            {
                PxBookPreview.Caster(p, t, WindEnd, CutEnd, HitTime, 0);
                PxBookPreview.Target(p, _aimX, -_aimY, t, HitTime, true);
            }

            float tail = 1f - PxMath.Smooth(Duration - 0.16f, Duration, t);
            float kAim = _aimX / AimRefPx;

            // ---------- 五段节拍：把 43 帧飞行帧书 + 15 帧爆焰帧书铺到 96 帧 / 3.2s 时间轴上 ----------
            // 蓄势 0–0.30s：用飞行帧 0–3（龙形收势盘起）慢放；斩出 0.30–0.50s：帧 4–8；
            // 飞行 0.50–2.50s：帧 9–42 铺满 60 个显示帧；命中爆焰 2.50–3.05s：爆焰帧 0–12；余烬 3.05–3.20s：13–14。
            if (t < EmberStart)
            {
                int fi;
                if (t < WindEnd) fi = (int)Math.Floor(t / WindEnd * 4f);
                else if (t < CutEnd) fi = 4 + (int)Math.Floor((t - WindEnd) / (CutEnd - WindEnd) * 5f);
                else fi = 9 + (int)Math.Floor(PxMath.Seg(t, CutEnd, HitTime) * 34f);
                if (fi < 0) fi = 0;
                if (fi > _flight.Count - 1) fi = _flight.Count - 1;
                // 成形阶段给较大基座，飞行中平滑过渡到按目标距离缩放的 kAim（龙首末帧正落目标）
                float kForm = 0.82f < kAim ? kAim : 0.82f;
                float blend = PxMath.Smooth(CutEnd, 1.30f, t);
                float k = PxMath.Lerp(kForm, kAim, blend);
                // 目标有高低差时，飞行阶段逐步把整条龙带向目标所在高度
                float dy = -_aimY * PxMath.Smooth(1.60f, HitTime, t);
                float flyAlpha = 1f - PxMath.Smooth(HitTime, HitTime + 0.10f, t);
                // 蓄势段淡入（起势不硬切）
                float windIn = 0.35f + 0.65f * PxMath.Smooth(0f, WindEnd, t);
                _flight.Blit(p, fi, BookAx, BookAy, OriginX, OriginY + dy, k, k, flyAlpha * windIn);
            }

            // ---------- 命中爆焰 + 余烬（贴目标中心） ----------
            if (t >= HitTime)
            {
                int bi;
                if (t < EmberStart) bi = (int)Math.Floor(PxMath.Seg(t, HitTime, EmberStart) * 13f);
                else bi = 13 + (int)Math.Floor(PxMath.Seg(t, EmberStart, Duration) * 2f);
                if (bi < 0) bi = 0;
                if (bi > _blast.Count - 1) bi = _blast.Count - 1;
                float cx = OriginX + _aimX;
                float cy = OriginY - _aimY - BlastYOffset;
                float a = tail;
                if (t >= EmberStart) a *= 1f - 0.35f * PxMath.Seg(t, EmberStart, Duration);
                _blast.Blit(p, bi, BlastCx, BlastCy, cx, cy, 1f, 1f, a);
            }
        }
    }
}