using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 归位·Return to Place（px-tech-guiwei）：六阶域技·Heal 域。
    /// 现象：一圈金白的火从脚下摊开成盘，盘面亮而不烫，立于其中的人被一层薄壳护住。
    /// 共用开域骨架见 <see cref="PxTechDomain"/> 内的 DomainField；本类只持 Meta、色板与火态参数。
    /// 画布 288×190、原点 (144,160)、3.8s、30fps；环带 18 字位小篆绕盘走 + 盘内两句箴言悬空游移（点阵见 PxSealGlyphs，真字形非造字）。
    /// </summary>
    public sealed class PxTechGuiwei : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-guiwei", "归位·Return to Place", 288, 190, 144, 160, 3.8f, 30, "ground");

        private readonly DomainField.DomainFx _fx;

        public PxTechGuiwei(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
PxColor.Hex("#FFFFFF"),
PxColor.Hex("#FFF4D0"),
PxColor.Hex("#FFD98A"),
PxColor.Hex("#FFB04A"),
PxColor.Hex("#F07418"),
PxColor.Hex("#A83A0C"),
PxColor.Hex("#320C05")
            };
            _fx = DomainField.Build(new DomainField.Spec
            {
                Hot = PxColor.Fit(pal, 7),
                Spark = new[]
                {
PxColor.Hex("#FFFFFF"),
PxColor.Hex("#FFE9A8"),
PxColor.Hex("#FFB868"),
PxColor.Hex("#D0641A")
                },
                Duration = 3.8f,
                Rx = 78f, Ry = 21f,
                RingRx = 86f, RingRy = 26f,
                Mode = DomainField.InnerMode.Shell,
                EmberDensity = 0.0f, EmberRise = 0f,
                FlameH = 0f, CoreHeat = 0.8f,
                Wind = 0f, ChaseSpeed = 0.8f,
                BreathRate = 0.35f, HeartRate = 0.0f,
                Seed = seed + 97,
                SealText = PxSealGlyphs.DomainTexts[8]
            });
        }

        public void Update(float dt) { _fx.Update(dt); }
        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }
        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
