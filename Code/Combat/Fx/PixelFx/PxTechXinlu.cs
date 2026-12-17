using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 心炉·Heart Furnace（px-tech-xinlu）：六阶域技·Damage 域。
    /// 现象：深红的火收在盘心，一胀一缩像在跳，火簇都往中间聚，中间那团最亮，边上只剩零星。
    /// 共用开域骨架见 <see cref="PxTechDomain"/> 内的 DomainField；本类只持 Meta、色板与火态参数。
    /// 画布 288×190、原点 (144,160)、4.0s、30fps；环带 18 字位小篆绕盘走 + 盘内两句箴言悬空游移（点阵见 PxSealGlyphs，真字形非造字）。
    /// </summary>
    public sealed class PxTechXinlu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xinlu", "心炉·Heart Furnace", 288, 190, 144, 160, 4.0f, 30, "ground");

        private readonly DomainField.DomainFx _fx;

        public PxTechXinlu(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
PxColor.Hex("#FFE6E0"),
PxColor.Hex("#FFB0A0"),
PxColor.Hex("#FF6A5A"),
PxColor.Hex("#E8301E"),
PxColor.Hex("#A81A12"),
PxColor.Hex("#6A0F0A"),
PxColor.Hex("#2A0605")
            };
            _fx = DomainField.Build(new DomainField.Spec
            {
                Hot = PxColor.Fit(pal, 7),
                Spark = new[]
                {
PxColor.Hex("#FFD8CE"),
PxColor.Hex("#FF9A86"),
PxColor.Hex("#F05030"),
PxColor.Hex("#B02414")
                },
                Duration = 4.0f,
                Rx = 68f, Ry = 19f,
                RingRx = 76f, RingRy = 24f,
                Mode = DomainField.InnerMode.Heartbeat,
                EmberDensity = 0.5f, EmberRise = 14f,
                FlameH = 11f, CoreHeat = 0.95f,
                Wind = 0f, ChaseSpeed = 0.85f,
                BreathRate = 0.5f, HeartRate = 1.1f,
                Seed = seed + 67,
                SealText = PxSealGlyphs.DomainTexts[5]
            });
        }

        public void Update(float dt) { _fx.Update(dt); }
        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }
        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
