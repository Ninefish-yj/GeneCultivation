using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燎原焦土裂纹（scorch-crack，九律被动「三拍演出」火系 005 燎原落点母题）：
    /// 贴地自中心向外分叉 7–9 条锯齿焦黑裂纹，裂芯暗红余烬明灭、裂缘暗岩；
    /// 裂纹之间零星跳着将熄的余烬点；裂线外不填色块，不做圆盘/色块拼装。
    /// 224×128、原点 (112,92)、时长 1.8s 一次性、地面背景；领域圈半径 100px；无方向。
    /// </summary>
    public sealed class PxScorchCrack : IPxEffect, IPxDomainFieldEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "scorch-crack", "燎原焦土裂纹", 224, 128, 112, 92, 1.8f, 30, "ground");

        /// <summary>领域圈（边界环）在画布上的水平半径 px：100。</summary>
        public float DiskRadiusPx { get { return 100f; } }

        private static readonly uint Rock = PxColor.Hex("#17100c");
        private static readonly uint Lip = PxColor.Hex("#3a2418");
        // 裂芯热度档：暗红 → 橙红 → 暖橙 → 金橙（heat 1→0 逐级冷却）
        private static readonly uint[] Hot =
        {
            PxColor.Hex("#ffe0a0"), PxColor.Hex("#ff7a2a"), PxColor.Hex("#c93416"), PxColor.Hex("#7a1c10")
        };

        private readonly List<PxCrack> _cracks;
        private readonly List<Ember> _embers;
        private readonly float[] _emberSeed;
        private float _t;

        private sealed class Ember
        {
            public float X, Y, Phase, Size;
        }

        public PxScorchCrack() : this(21) { }

        public PxScorchCrack(int seed = 21)
        {
            var r = new PxMath.Rng(seed);
            _cracks = PxImpactsLib.MakeCracks(r, 8, 18f, 64f, 0.55f, 40f, 0.55f, 2f, 8f);
            _embers = new List<Ember>();
            _emberSeed = new float[6];
            for (int i = 0; i < 6; i++)
            {
                Ember e = new Ember
                {
                    X = r.Range(-40f, 40f),
                    Y = -r.Range(4f, 26f),
                    Phase = r.Range(0f, PxMath.TAU),
                    Size = r.Chance(0.4f) ? 2f : 1.4f
                };
                _embers.Add(e);
                _emberSeed[i] = r.Range(0f, 1f);
            }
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
            float outFade = 1f - PxMath.Seg(_t, 1.1f, 1.75f);
            float pulse = 0.82f + 0.18f * (float)Math.Sin(PxMath.TAU * 1.6f * _t);
            float cool = 1f - PxMath.Seg(_t, 1.0f, 1.65f);
            float k = grow * outFade;
            if (k <= 0.01f) return;

            PxImpactsLib.DrawCracks(
                p, _cracks,
                c => c.Len * PxMath.OutCubic(PxMath.Seg(_t, 0.05f + c.T0, 0.55f + c.T0)),
                d => PxMath.Clamp(1f - d / 34f) * pulse * cool,
                Hot, Rock, Lip, k);

            // 裂纹间将熄的余烬：低频明灭，随冷却收光
            foreach (var e in _embers)
            {
                float flick = 0.5f + 0.5f * (float)Math.Sin(_t * 5.2f + e.Phase);
                float a = k * cool * (0.35f + 0.65f * flick);
                if (a <= 0.03f) continue;
                p.Dot(e.X, e.Y, PxColor.Mix(Hot[2], Hot[1], flick), a);
                p.Glow(e.X, e.Y, 4f, Hot[2], 0.18f * a);
            }
        }
    }
}
