using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 天焚·Sky Burn（px-tech-tianfen）：六阶域技·Damage 域。
    /// 现象：天幕撕开一线，火从裂缝里垂落成几道火雨，落地炸开成小片火面
    /// 共用开域骨架见 <see cref="PxTechDomain"/> 内的 DomainField；本类只持 Meta、色板与火态参数。
    /// 画布 288×190、原点 (144,160)、3.8s、30fps；环带 18 字位小篆绕盘走 + 盘内两句箴言悬空游移（点阵见 PxSealGlyphs，真字形非造字）。
    /// </summary>
    public sealed class PxTechTianfen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tianfen", "天焚·Sky Burn", 288, 190, 144, 160, 3.8f, 30, "ground");

        private readonly DomainField.DomainFx _fx;

        public PxTechTianfen(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
PxColor.Hex("#FFFFFF"),
PxColor.Hex("#FFFBE0"),
PxColor.Hex("#FFE8A0"),
PxColor.Hex("#FFC070"),
PxColor.Hex("#FF8A38"),
PxColor.Hex("#C04010"),
PxColor.Hex("#3A0F06")
            };
            _fx = DomainField.Build(new DomainField.Spec
            {
                Hot = PxColor.Fit(pal, 7),
                Spark = new[]
                {
PxColor.Hex("#FFFFFF"),
PxColor.Hex("#FFECC0"),
PxColor.Hex("#FFC070"),
PxColor.Hex("#E06A18")
                },
                Duration = 3.8f,
                Rx = 82f, Ry = 23f,
                RingRx = 90f, RingRy = 28f,
                Mode = DomainField.InnerMode.SkyRain,
                EmberDensity = 0.75f, EmberRise = 24f,
                FlameH = 10f, CoreHeat = 0.85f,
                Wind = 0f, ChaseSpeed = 1.0f,
                BreathRate = 0.4f, HeartRate = 0.0f,
                Seed = seed + 71,
                SealText = PxSealGlyphs.DomainTexts[6]
            });
        }

        public void Update(float dt) { _fx.Update(dt); }
        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }
        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
