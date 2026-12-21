using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炭爆·踩裂（tq_tanbao_cai）：⑤「后退半步一脚踩向闷到极处的炭块，热气轰然炸开，近者先被震」。
    /// 按 tech_roster 定义实现（硬约束）：1.6s / 30fps / 48 帧，palette 暗炭系
    /// (#100402 #321308 #4B1C0A #853310 #BA4C17 #DE5E1C #F1B384 #F8DBC2)，Burst v0，radius 2.1。
    /// 节拍：后退半步蓄势(0–4帧) → 第 5 帧跺脚：脚底闷炭先裂、缝里透暗红，同帧**原地**热气轰然炸开
    /// （球形热浪环外扩 + 崩飞的烧红碎炭带拖尾 + 扬尘），落地/命中在跺脚帧结算(5/30) → 收尾：
    /// 碎炭落地、暗红余烬明灭、烟尘沉降到 1.6s。**全程没有远距离飞行体**（Burst 不是投射）。
    /// 素材：自有暗炭板 coal_block / heat_wave / coal_dust（tools/pxfx_book/build_atlas_books.py）。
    /// </summary>
    public sealed class PxTechTanbaoCai : IPxEffect, IPxAimEffect
    {
        public const int CanvasW = 480;
        public const int CanvasH = 270;
        public const float OriginX = 72f;
        public const float OriginY = 232f;
        public const float Duration = 1.6f;
        public const int Fps = 30;
        public const float HitTime = 5f / 30f;         // 0.1667s 跺脚踩碎炭块 = 热气炸开帧（伤害结算）
        public const float LaunchTime = 5f / 30f;      // 与命中同帧：Burst 无飞行段
        public const float MaxAimPx = 224f;
        public const float DefaultAimPx = 150f;

        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tanbao_cai", "炭爆·踩裂", CanvasW, CanvasH,
            (int)OriginX, (int)OriginY, Duration, Fps, "ground");

        /// <summary>离线渲染 GIF 时置真：叠加火柴人施法者/靶子剪影；实机恒 false。</summary>
        public static bool PreviewDummies;

        // coal_block 58×46（底边中心为锚）；heat_wave 210×124（中心为锚）；coal_dust 150×80（底边中心）
        private const float CoalAx = 29f, CoalAy = 42f;
        private const float WaveCx = 105f, WaveCy = 77f;
        private const float DustAx = 75f, DustAy = 66f;

        // 暗炭板 8 阶
        private static readonly uint C_Char = PxColor.Hex("#100402");
        private static readonly uint C_Coal = PxColor.Hex("#321308");
        private static readonly uint C_Dark = PxColor.Hex("#4B1C0A");
        private static readonly uint C_Rust = PxColor.Hex("#853310");
        private static readonly uint C_Ember = PxColor.Hex("#BA4C17");
        private static readonly uint C_Hot = PxColor.Hex("#DE5E1C");
        private static readonly uint C_DustA = PxColor.Hex("#F1B384");
        private static readonly uint C_DustB = PxColor.Hex("#F8DBC2");

        private const int ShardCount = 7;
        private readonly float[] _shardAng = new float[ShardCount];
        private readonly float[] _shardDist = new float[ShardCount];
        private readonly float[] _shardSize = new float[ShardCount];

        private float _t;
        private float _aimX = DefaultAimPx;
        private float _aimY;
        private bool _hasTarget;
        private bool _seeded;
        private PxTechTanbaoCaiLegacy _legacy;
        private bool _legacyActive;

        private static PxFrameBook _coal, _wave, _dust;
        private static bool _checked;

        private static void EnsureBooks()
        {
            if (_checked) return;
            _coal = PxFrameBook.Get("coal_block");
            _wave = PxFrameBook.Get("heat_wave");
            _dust = PxFrameBook.Get("coal_dust");
            _checked = true;
        }

        private void Seed()
        {
            if (_seeded) return;
            _seeded = true;
            // 碎炭飞散：确定性伪随机（同一特效实例每帧一致，离线渲染可复现）
            uint s = 0x9E3779B9u;
            for (int i = 0; i < ShardCount; i++)
            {
                s = s * 1664525u + 1013904223u;
                float r1 = (s >> 8) / 16777216f;
                s = s * 1664525u + 1013904223u;
                float r2 = (s >> 8) / 16777216f;
                s = s * 1664525u + 1013904223u;
                float r3 = (s >> 8) / 16777216f;
                _shardAng[i] = -0.15f - (i / (float)ShardCount) * 1.9f + (r1 - 0.5f) * 0.35f;
                _shardDist[i] = 26f + 74f * r2;
                _shardSize[i] = 2.2f + 2.6f * r3;
            }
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
            Seed();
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
            if (!_coal.Ready || !_wave.Ready || !_dust.Ready) { EnsureLegacy(); _legacy.DrawBack(p); return; }
            float age = _t - HitTime;
            if (age <= 0f) return;
            // 地面震裂：落点一圈被压出来的暗色裂痕（越往外越淡）
            float k = 1f - PxMath.Seg(age, 0.1f, Duration - HitTime);
            if (k > 0.01f)
            {
                float rr = 20f + 46f * PxMath.OutQuad(PxMath.Seg(age, 0f, 0.55f));
                p.Ellipse(OriginX, -1f, rr, 3.4f, C_Char, 0.42f * k);
                p.Ellipse(OriginX, -1.5f, rr * 0.66f, 2.2f, C_Rust, 0.30f * k);
            }
        }

        public void Draw(PxPainter p)
        {
            EnsureBooks();
            if (!_coal.Ready || !_wave.Ready || !_dust.Ready) { EnsureLegacy(); _legacy.Draw(p); return; }
            Seed();
            float t = _t;
            if (t <= 0.001f) return;

            if (PreviewDummies)
            {
                PxBookPreview.Caster(p, t, HitTime, HitTime, HitTime, 2);
                PxBookPreview.Target(p, _aimX, -_aimY, t, HitTime, true);
            }

            float ox = OriginX;
            float oy = OriginY;

            if (t < HitTime)
            {
                // 起手：后退半步蓄势（重心后坐），脚边那块闷炭整块暗着、只余一线暗红
                float u = PxMath.Seg(t, 0f, HitTime);
                float pulse = 0.72f + 0.28f * (float)Math.Sin(t * 30f);
                _coal.Blit(p, 0, CoalAx, CoalAy, ox + 2f, oy, 1f, 1f, pulse);
                if (u > 0.55f)
                {
                    // 炭块表面先亮起裂缝（闷到极处要炸的前兆）
                    _coal.Blit(p, 1, CoalAx, CoalAy, ox + 2f, oy, 1f, 1f, (u - 0.55f) / 0.45f * 0.85f);
                }
                return;
            }

            float age = t - HitTime;
            float life = Duration - HitTime;

            // 1) 脚底闷炭碎裂（0–0.12s：碎裂 3 帧）
            if (age < 0.14f)
            {
                int si = 3 + (int)Math.Floor(PxMath.Seg(age, 0f, 0.14f) * 3f);
                if (si > 5) si = 5;
                _coal.Blit(p, si, CoalAx, CoalAy, ox + 2f, oy, 1f, 1f, 1f - PxMath.Seg(age, 0.10f, 0.14f) * 0.5f);
            }

            // 2) 原地热气轰然炸开：球形热浪以脚底为中心向外扩散（无飞行体）
            float wu = PxMath.Seg(age, 0f, 0.62f);
            if (wu < 1f)
            {
                int wi = (int)Math.Floor(wu * _wave.Count);
                if (wi > _wave.Count - 1) wi = _wave.Count - 1;
                float sc = 0.85f + 0.35f * wu;
                _wave.Blit(p, wi, WaveCx, WaveCy, ox, oy - 6f, sc, sc * 0.92f, 1f);
            }
            // 冲击抵达落点：环锋扫到目标处时，目标脚下再爆一小圈（近者先被震，远者后到）
            float arrive = Math.Min(0.26f, 0.10f + _aimX / 900f);
            float au = PxMath.Seg(age, arrive, arrive + 0.42f);
            if (au > 0f && au < 1f)
            {
                int wi2 = (int)Math.Floor(au * _wave.Count);
                if (wi2 > _wave.Count - 1) wi2 = _wave.Count - 1;
                float sc2 = 0.42f + 0.22f * au;
                _wave.Blit(p, wi2, WaveCx, WaveCy, OriginX + _aimX, OriginY - _aimY - 4f, sc2, sc2 * 0.9f, 0.85f);
            }

            // 3) 崩飞的烧红碎炭（带拖尾，暗红小块），落点在 0.55s 前后
            float fly = PxMath.Seg(age, 0f, 0.55f);
            for (int i = 0; i < ShardCount; i++)
            {
                float e = PxMath.OutCubic(fly);
                float a = _shardAng[i];
                float d = _shardDist[i] * e;
                float x = ox + (float)Math.Cos(a) * d;
                float y = oy - 6f + (float)Math.Sin(a) * d * 0.62f - 26f * (float)Math.Sin(Math.PI * fly) * (0.4f + 0.6f * _shardSize[i] / 4f);
                float s = _shardSize[i] * (1f - 0.35f * fly);
                float al = 1f - PxMath.Seg(age, 0.42f, 0.72f);
                if (al <= 0.01f) continue;
                // 拖尾
                if (fly > 0.05f && fly < 0.85f)
                {
                    float dPrev = d * 0.78f;
                    float xp = ox + (float)Math.Cos(a) * dPrev;
                    float yp = oy - 6f + (float)Math.Sin(a) * dPrev * 0.62f - 26f * (float)Math.Sin(Math.PI * fly * 0.78f) * 0.6f;
                    p.Line(xp, yp, x, y, _ => C_Ember, 0.35f * al);
                }
                p.Rect(x - s * 0.5f, y - s * 0.5f, s, s * 0.85f, C_Coal, al);
                p.Rect(x - s * 0.25f, y - s * 0.5f, s * 0.5f, 1f, C_Rust, al * 0.9f);
                if (fly < 0.5f) p.Dot(x, y, C_Hot, 0.55f * al);
            }

            // 4) 扬尘：脚底一圈 + 落点一圈，沉降到 1.2s
            float du = PxMath.Seg(age, 0f, 1.05f);
            if (du < 1f)
            {
                int di = (int)Math.Floor(du * _dust.Count);
                if (di > _dust.Count - 1) di = _dust.Count - 1;
                _dust.Blit(p, di, DustAx, DustAy, ox, oy, 0.95f, 0.8f, 0.85f);
                _dust.Blit(p, di, DustAx, DustAy, OriginX + _aimX, OriginY - _aimY, 0.8f, 0.7f, 0.6f);
            }

            // 5) 余烬明灭 + 烟尘沉降收尾
            float eu = PxMath.Seg(age, 0.35f, life);
            if (eu > 0f && eu < 1f)
            {
                float k = 1f - eu;
                for (int i = 0; i < 6; i++)
                {
                    float a = i * 1.047f + 0.4f;
                    float rr = 8f + 30f * (i / 5f);
                    float tw = 0.55f + 0.45f * (float)Math.Sin(age * 11f + i * 1.7f);
                    p.Dot(ox + (float)Math.Cos(a) * rr, oy - 2f + (float)Math.Sin(a) * rr * 0.32f,
                        i % 2 == 0 ? C_Ember : C_Hot, 0.5f * k * tw);
                }
                p.Ellipse(ox, oy - 3f, 14f + 10f * eu, 3.2f, C_Dark, 0.30f * k);
                p.Ellipse(OriginX + _aimX, OriginY - _aimY - 3f, 10f + 8f * eu, 2.6f, C_Dark, 0.24f * k);
            }
        }
    }
}
