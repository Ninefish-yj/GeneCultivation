using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焦风·Scorch Wind（px-tech-jiaofeng）：六阶域技·Damage 域。
    /// 现象：一片地皮被抽干压实，火贴地矮伏全被吹向一侧，尘与烬屑横着抽走，进去的人脚下发涩。
    /// 共用开域骨架见 <see cref="PxTechDomain"/> 内的 DomainField；本类只持 Meta、色板与火态参数。
    /// 画布 288×190、原点 (144,160)、3.8s、30fps；环带 18 字位小篆绕盘走 + 盘内两句箴言悬空游移（点阵见 PxSealGlyphs，真字形非造字）。
    /// </summary>
    public sealed class PxTechJiaofeng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jiaofeng", "焦风·Scorch Wind", 288, 190, 144, 160, 3.8f, 30, "ground");

        private readonly DomainField.DomainFx _fx;

        public PxTechJiaofeng(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
PxColor.Hex("#FFFFFF"),
PxColor.Hex("#FFEBC8"),
PxColor.Hex("#FFC078"),
PxColor.Hex("#FF8A38"),
PxColor.Hex("#C24E16"),
PxColor.Hex("#7A2C0E"),
PxColor.Hex("#2E1209")
            };
            _fx = DomainField.Build(new DomainField.Spec
            {
                Hot = PxColor.Fit(pal, 7),
                Spark = new[]
                {
PxColor.Hex("#FFF6D2"),
PxColor.Hex("#FFD68A"),
PxColor.Hex("#FF9A42"),
PxColor.Hex("#D45A18")
                },
                Duration = 3.8f,
                Rx = 88f, Ry = 22f,
                RingRx = 96f, RingRy = 27f,
                Mode = DomainField.InnerMode.WindSweep,
                EmberDensity = 0.6f, EmberRise = 10f,
                FlameH = 6f, CoreHeat = 0.6f,
                Wind = 1.5f, ChaseSpeed = 1.1f,
                BreathRate = 0.45f, HeartRate = 0.0f,
                Seed = seed + 37,
                SealText = PxSealGlyphs.DomainTexts[2]
            });
        }

        public void Update(float dt) { _fx.Update(dt); }
        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }
        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
