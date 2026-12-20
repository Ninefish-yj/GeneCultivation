using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 天炽·重环（tq_tianchi_chonghuan）：sprite_117「天炽」的特征技。
    /// 母题 Corona#1；热意在背后凝成冠形日环，三重光环一圈圈铺开，方圆数丈亮得刺眼，热得发白，人不敢仰头。
    /// </summary>
    public sealed class PxTechTianchiChonghuan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tianchi_chonghuan", "天炽·重环", 228, 150, 114, 124, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Corona, 1, 8404,
            228f, 150f, 114f, 124f, 3f,
            0.38f, 50.877f, 0.6f, 0f, 9,
            new uint[] { PxColor.Hex("#FFE5D1"), PxColor.Hex("#FFB78D"), PxColor.Hex("#FF480C"), PxColor.Hex("#D03D0C"), PxColor.Hex("#922A0A"), PxColor.Hex("#531807"), PxColor.Hex("#351106"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE5D1"), PxColor.Hex("#FF9436"), PxColor.Hex("#FF480C"), PxColor.Hex("#DA3D0D") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
