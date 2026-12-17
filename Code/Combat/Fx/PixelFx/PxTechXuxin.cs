using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 续薪·Sustain the Hearth（px-tech-xuxin）：六阶域技·Damage 域。
    /// 现象：脚下焦土盘铺开，盘面火苗一簇簇往上抬，外圈火被往里续，站在里面的火势越来越旺。
    /// 共用开域骨架见 <see cref="PxTechDomain"/> 内的 DomainField；本类只持 Meta、色板与火态参数。
    /// 画布 288×190、原点 (144,160)、4.0s、30fps；环带 18 字位小篆绕盘走 + 盘内两句箴言悬空游移（点阵见 PxSealGlyphs，真字形非造字）。
    /// </summary>
    public sealed class PxTechXuxin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xuxin", "续薪·Sustain the Hearth", 288, 190, 144, 160, 4.0f, 30, "ground");

        private readonly DomainField.DomainFx _fx;

        public PxTechXuxin(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
PxColor.Hex("#FFF8E2"),
PxColor.Hex("#FFE7A8"),
PxColor.Hex("#FFC258"),
PxColor.Hex("#FF9128"),
PxColor.Hex("#D05711"),
PxColor.Hex("#7E300B"),
PxColor.Hex("#33110A")
            };
            _fx = DomainField.Build(new DomainField.Spec
            {
                Hot = PxColor.Fit(pal, 7),
                Spark = new[]
                {
PxColor.Hex("#FFFBCC"),
PxColor.Hex("#FFE07A"),
PxColor.Hex("#FFA032"),
PxColor.Hex("#E8601A")
                },
                Duration = 4.0f,
                Rx = 84f, Ry = 23f,
                RingRx = 92f, RingRy = 28f,
                Mode = DomainField.InnerMode.InwardFeed,
                EmberDensity = 0.7f, EmberRise = 20f,
                FlameH = 10f, CoreHeat = 0.8f,
                Wind = 0f, ChaseSpeed = 0.9f,
                BreathRate = 0.4f, HeartRate = 0.0f,
                Seed = seed + 23,
                SealText = PxSealGlyphs.DomainTexts[1]
            });
        }

        public void Update(float dt) { _fx.Update(dt); }
        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }
        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
