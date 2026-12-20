using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 销骨熔流·脆甲（tq_xiaogu_cuijia）：sprite_019「销骨熔流」的变化技。
    /// 母题 Mark#1；贯出的热流把对方一身甲骨烘得发脆，护甲再难硬挡，举手投足间护具已露出松动的破绽。
    /// </summary>
    public sealed class PxTechXiaoguCuijia : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xiaogu_cuijia", "销骨熔流·脆甲", 204, 136, 102, 112, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 1, 3611,
            204f, 136f, 102f, 112f, 2.2f,
            0.4f, 36f, 0.4f, 0f, 4,
            new uint[] { PxColor.Hex("#FFD8C3"), PxColor.Hex("#FFAC86"), PxColor.Hex("#FF4E20"), PxColor.Hex("#D04119"), PxColor.Hex("#922C12"), PxColor.Hex("#53190B"), PxColor.Hex("#351108"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD8C3"), PxColor.Hex("#FF9740"), PxColor.Hex("#FF4E20"), PxColor.Hex("#DA4017") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
