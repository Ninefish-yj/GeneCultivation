using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔裂痕（magma-crack，领域场）：贴地自中心向外分叉 5–8 条锯齿熔裂痕，裂芯亮黄橙→橙红、裂缘暗岩；
    /// 0.05–0.5s 裂纹交错生长，0.5–1.0s 裂芯脉动发亮，1.0–1.6s 由亮橙冷却成暗红并淡出；裂线外不填色。
    /// 128×72、原点 (64,44)、时长 1.6s 一次性、地面背景；领域半径 54px；无方向。
    /// </summary>
    public sealed class PxMagmaCrack : IPxEffect, IPxDomainFieldEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "magma-crack", "熔裂痕", 128, 72, 64, 44, 1.6f, 30, "ground");

        public float DiskRadiusPx => 54f;

        // 色阶：暗岩红 → 暗红 → 红 → 橙红 → 橙 → 金橙 → 亮黄白（下标 0 暗、7 白热）
        private static readonly uint[] DefaultPalette =
        {
            PxColor.Hex("#2a080a"), PxColor.Hex("#5c0e12"), PxColor.Hex("#8a1418"),
            PxColor.Hex("#c02818"), PxColor.Hex("#ff7a2a"), PxColor.Hex("#ffa04a"),
            PxColor.Hex("#ffe0a0"), PxColor.Hex("#fff3d8")
        };

        private static readonly uint Rock = PxColor.Hex("#1a1014");

        private readonly uint[] _c;
        private readonly List<PxCrack> _cracks;
        private float _t;

        public PxMagmaCrack() : this(null, 21) { }

        public PxMagmaCrack(uint[] palette = null, int seed = 21)
        {
            _c = PxColor.Fit(palette ?? DefaultPalette, 8);
            var r = new PxMath.Rng(seed);
            _cracks = PxImpactsLib.MakeCracks(r, 7, 14f, 52f, 0.30f, 12f, 0.5f, 1f, 4f);
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t >= Meta.Duration) _t = Meta.Duration;
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float grow = PxMath.Seg(_t, 0.05f, 0.12f);
            float outFade = 1f - PxMath.Seg(_t, 1.0f, 1.6f);
            // 存续段：低频呼吸脉动，不做高频闪烁
            float pulse = 0.82f + 0.18f * (float)Math.Sin(PxMath.TAU * 1.6f * _t);
            float cool = 1f - PxMath.Seg(_t, 1.0f, 1.5f);
            float k = grow * outFade;

            PxImpactsLib.DrawCracks(
                p, _cracks,
                c => c.Len * PxMath.OutCubic(PxMath.Seg(_t, 0.05f + c.T0, 0.50f + c.T0)),
                d => PxMath.Clamp(1f - d / 28f) * pulse * cool,
                new[] { _c[6], _c[5], _c[4], _c[3] },
                _c[1], Rock, k);

            // 裂心一小团贴地暖光，随冷却收掉
            if (k > 0.01f)
                p.Glow(0f, 0f, 10f, _c[4], 0.18f * k * cool);
        }
    }
}
