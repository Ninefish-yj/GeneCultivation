using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 尽燃·燃身火柱（tq_jinran_ranshenhuozhu）：sprite_037「尽燃」的特征技。
    /// 母题 Rain#2；身上能烧的一次点燃，火柱冲天而起，天地之间只剩一片热。
    /// </summary>
    public sealed class PxTechJinranRanshenhuozhu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jinran_ranshenhuozhu", "尽燃·燃身火柱", 228, 150, 114, 124, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Rain, 2, 5931,
            228f, 150f, 114f, 124f, 2.8f,
            0.4f, 62f, 0.5f, 0f, 9,
            new uint[] { PxColor.Hex("#FFE5D0"), PxColor.Hex("#FFB789"), PxColor.Hex("#FF4800"), PxColor.Hex("#D03D04"), PxColor.Hex("#922A05"), PxColor.Hex("#531804"), PxColor.Hex("#351104"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE5D0"), PxColor.Hex("#FF9430"), PxColor.Hex("#FF4800"), PxColor.Hex("#DA3D07") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
