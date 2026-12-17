using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 留温·Lingering Heat（px-tech-liuwen）：六阶域技·Damage 域。
    /// 现象：脚下铺开一圈焦土，边沿火舌贴地起步，环上篆字绕着盘走，那一片被人一直站在火边烘着，退不出去。
    /// 共用开域骨架见 <see cref="PxTechDomain"/> 内的 DomainField；本类只持 Meta、色板与火态参数。
    /// 画布 288×190、原点 (144,160)、3.8s、30fps；环带 18 字位小篆绕盘走 + 盘内两句箴言悬空游移（点阵见 PxSealGlyphs，真字形非造字）。
    /// </summary>
    public sealed class PxTechLiuwen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-liuwen", "留温·Lingering Heat", 288, 190, 144, 160, 3.8f, 30, "ground");

        private readonly DomainField.DomainFx _fx;

        public PxTechLiuwen(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
PxColor.Hex("#FFFFFF"),
PxColor.Hex("#FFE8C0"),
PxColor.Hex("#FFB05A"),
PxColor.Hex("#FF7A2A"),
PxColor.Hex("#C83E12"),
PxColor.Hex("#8F2B10"),
PxColor.Hex("#3A1008")
            };
            _fx = DomainField.Build(new DomainField.Spec
            {
                Hot = PxColor.Fit(pal, 7),
                Spark = new[]
                {
PxColor.Hex("#FFF3A6"),
PxColor.Hex("#FFE26B"),
PxColor.Hex("#FF8A2A"),
PxColor.Hex("#F2561D")
                },
                Duration = 3.8f,
                Rx = 76f, Ry = 21f,
                RingRx = 84f, RingRy = 26f,
                Mode = DomainField.InnerMode.RimLick,
                EmberDensity = 0.5f, EmberRise = 16f,
                FlameH = 7f, CoreHeat = 0.65f,
                Wind = 0f, ChaseSpeed = 0.9f,
                BreathRate = 0.35f, HeartRate = 0.0f,
                Seed = seed + 11,
                SealText = PxSealGlyphs.DomainTexts[0]
            });
        }

        public void Update(float dt) { _fx.Update(dt); }
        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }
        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
