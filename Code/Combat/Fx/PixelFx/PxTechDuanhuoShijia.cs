using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 锻火·蚀甲（tq_duanhuo_shijia）：sprite_095「锻火」的变化技。
    /// 母题 Mark#3；残留的热意钻进甲片缝隙，让硬甲边缘发脆发软，重一击下去便容易磕出缺口。
    /// </summary>
    public sealed class PxTechDuanhuoShijia : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-duanhuo_shijia", "锻火·蚀甲", 204, 136, 102, 112, 1.9f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 3, 5545,
            204f, 136f, 102f, 112f, 1.9f,
            0.42f, 34f, 0.5f, 0f, 4,
            new uint[] { PxColor.Hex("#FADAC2"), PxColor.Hex("#F5B184"), PxColor.Hex("#E85A1A"), PxColor.Hex("#C14915"), PxColor.Hex("#89310F"), PxColor.Hex("#4E1C0A"), PxColor.Hex("#331308"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FADAC2"), PxColor.Hex("#F49D3D"), PxColor.Hex("#E85A1A"), PxColor.Hex("#CE4614") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
