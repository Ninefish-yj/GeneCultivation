using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 不熄·Unquenched（px-tech-buxi）：六阶域技·Damage 域。
    /// 现象：盘面灰冷，一簇一簇地熄下去又从灰里冒回来，看着像灭了，其实一直在烧。
    /// 共用开域骨架见 <see cref="PxTechDomain"/> 内的 DomainField；本类只持 Meta、色板与火态参数。
    /// 画布 288×190、原点 (144,160)、4.0s、30fps；环带 18 字位小篆绕盘走 + 盘内两句箴言悬空游移（点阵见 PxSealGlyphs，真字形非造字）。
    /// </summary>
    public sealed class PxTechBuxi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-buxi", "不熄·Unquenched", 288, 190, 144, 160, 4.0f, 30, "ground");

        private readonly DomainField.DomainFx _fx;

        public PxTechBuxi(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
PxColor.Hex("#F2EAE0"),
PxColor.Hex("#D8CBAE"),
PxColor.Hex("#B0A088"),
PxColor.Hex("#8A6A50"),
PxColor.Hex("#C04818"),
PxColor.Hex("#6A2A10"),
PxColor.Hex("#221008")
            };
            _fx = DomainField.Build(new DomainField.Spec
            {
                Hot = PxColor.Fit(pal, 7),
                Spark = new[]
                {
PxColor.Hex("#EFE4D2"),
PxColor.Hex("#C9B79A"),
PxColor.Hex("#B4521E"),
PxColor.Hex("#7A2A10")
                },
                Duration = 4.0f,
                Rx = 80f, Ry = 22f,
                RingRx = 88f, RingRy = 27f,
                Mode = DomainField.InnerMode.AshFlicker,
                EmberDensity = 0.5f, EmberRise = 12f,
                FlameH = 6f, CoreHeat = 0.5f,
                Wind = 0f, ChaseSpeed = 0.7f,
                BreathRate = 0.3f, HeartRate = 0.0f,
                Seed = seed + 83,
                SealText = PxSealGlyphs.DomainTexts[7]
            });
        }

        public void Update(float dt) { _fx.Update(dt); }
        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }
        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
