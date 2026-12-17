using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔窟·Molten Hollow（px-tech-rongku）：六阶域技·Damage 域。
    /// 现象：骨白的焦土盘铺开，盘面裂隙里渗出发亮的熔线，站在上面血像被一点点熔走。
    /// 共用开域骨架见 <see cref="PxTechDomain"/> 内的 DomainField；本类只持 Meta、色板与火态参数。
    /// 画布 288×190、原点 (144,160)、3.8s、30fps；环带 18 字位小篆绕盘走 + 盘内两句箴言悬空游移（点阵见 PxSealGlyphs，真字形非造字）。
    /// </summary>
    public sealed class PxTechRongku : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-rongku", "熔窟·Molten Hollow", 288, 190, 144, 160, 3.8f, 30, "ground");

        private readonly DomainField.DomainFx _fx;

        public PxTechRongku(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
PxColor.Hex("#FFFFFF"),
PxColor.Hex("#FFF0C8"),
PxColor.Hex("#FFC66A"),
PxColor.Hex("#FF8E2A"),
PxColor.Hex("#D24A0E"),
PxColor.Hex("#8A2A08"),
PxColor.Hex("#2B0C05")
            };
            _fx = DomainField.Build(new DomainField.Spec
            {
                Hot = PxColor.Fit(pal, 7),
                Spark = new[]
                {
PxColor.Hex("#FFFBD6"),
PxColor.Hex("#FFDE8E"),
PxColor.Hex("#FF9E3C"),
PxColor.Hex("#C9480E")
                },
                Duration = 3.8f,
                Rx = 74f, Ry = 20f,
                RingRx = 82f, RingRy = 25f,
                Mode = DomainField.InnerMode.MoltenCrack,
                EmberDensity = 0.3f, EmberRise = 0f,
                FlameH = 0f, CoreHeat = 0.55f,
                Wind = 0f, ChaseSpeed = 0.8f,
                BreathRate = 0.35f, HeartRate = 0.0f,
                Seed = seed + 41,
                SealText = PxSealGlyphs.DomainTexts[3]
            });
        }

        public void Update(float dt) { _fx.Update(dt); }
        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }
        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
