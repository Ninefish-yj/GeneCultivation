using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 原火·Prairie Flame（px-tech-yuanhuo）：六阶域技·Damage 域。
    /// 现象：一圈火从脚下推成整盘，火墙沿边立起，火头一浪接一浪往外压，整片同时烧。
    /// 共用开域骨架见 <see cref="PxTechDomain"/> 内的 DomainField；本类只持 Meta、色板与火态参数。
    /// 画布 288×190、原点 (144,160)、4.0s、30fps；环带 18 字位小篆绕盘走 + 盘内两句箴言悬空游移（点阵见 PxSealGlyphs，真字形非造字）。
    /// </summary>
    public sealed class PxTechYuanhuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yuanhuo", "原火·Prairie Flame", 288, 190, 144, 160, 4.0f, 30, "ground");

        private readonly DomainField.DomainFx _fx;

        public PxTechYuanhuo(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
PxColor.Hex("#FFF6D0"),
PxColor.Hex("#FFDE96"),
PxColor.Hex("#FFAE4E"),
PxColor.Hex("#FF7A22"),
PxColor.Hex("#C93C0C"),
PxColor.Hex("#8A2808"),
PxColor.Hex("#341007")
            };
            _fx = DomainField.Build(new DomainField.Spec
            {
                Hot = PxColor.Fit(pal, 7),
                Spark = new[]
                {
PxColor.Hex("#FFF8C8"),
PxColor.Hex("#FFDC7E"),
PxColor.Hex("#FFA040"),
PxColor.Hex("#E2560F")
                },
                Duration = 4.0f,
                Rx = 90f, Ry = 25f,
                RingRx = 98f, RingRy = 30f,
                Mode = DomainField.InnerMode.OutWave,
                EmberDensity = 1.0f, EmberRise = 26f,
                FlameH = 13f, CoreHeat = 0.9f,
                Wind = 0f, ChaseSpeed = 1.0f,
                BreathRate = 0.4f, HeartRate = 0.0f,
                Seed = seed + 53,
                SealText = PxSealGlyphs.DomainTexts[4], SealLag = 0.12f
            });
        }

        public void Update(float dt) { _fx.Update(dt); }
        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }
        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
