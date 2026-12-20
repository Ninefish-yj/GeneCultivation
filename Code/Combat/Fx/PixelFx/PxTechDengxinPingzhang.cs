using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灯芯·掌灯（tq_dengxin_pingzhang）：sprite_010「灯芯」的特征技。
    /// 母题 Shield#0；把体温拢成一盏稳灯悬在身侧，灯焰只向内守，慢慢烘开周遭的湿与冷。
    /// </summary>
    public sealed class PxTechDengxinPingzhang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dengxin_pingzhang", "灯芯·掌灯", 180, 124, 90, 102, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 0, 2396,
            180f, 124f, 90f, 102f, 2.4f,
            0.36f, 40f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFF3D8"), PxColor.Hex("#FFE6B3"), PxColor.Hex("#FFD98A"), PxColor.Hex("#D09D5F"), PxColor.Hex("#92643C"), PxColor.Hex("#533822"), PxColor.Hex("#352215"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF3D8"), PxColor.Hex("#FFDC75"), PxColor.Hex("#FFD98A"), PxColor.Hex("#DA864C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
