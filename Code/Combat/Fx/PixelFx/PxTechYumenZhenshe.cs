using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 狱门·震骇（tq_yumen_zhenshe）：sprite_023「狱门」的变化技。
    /// 母题 Burst#4；门洞一开，震动伴着狱气横扫过来，对手心神被震得一滞，动作僵在原地，半晌缓不过劲。
    /// </summary>
    public sealed class PxTechYumenZhenshe : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yumen_zhenshe", "狱门·震骇", 204, 136, 102, 112, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 4, 4153,
            204f, 136f, 102f, 112f, 2.6f,
            0.44f, 48f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFD7C3"), PxColor.Hex("#FFAA86"), PxColor.Hex("#FF4A20"), PxColor.Hex("#D03E19"), PxColor.Hex("#922B12"), PxColor.Hex("#53180B"), PxColor.Hex("#351108"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD7C3"), PxColor.Hex("#FF9540"), PxColor.Hex("#FF4A20"), PxColor.Hex("#DA3E17") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
