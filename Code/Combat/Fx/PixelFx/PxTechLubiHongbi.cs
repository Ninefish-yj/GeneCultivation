using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉壁·红壁（tq_lubi_hongbi）：sprite_039「炉壁」的特征技。
    /// 母题 Wall#1；身前立起一层烧红的壁，打上来的力被烫掉大半，穿不过这道界。
    /// </summary>
    public sealed class PxTechLubiHongbi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-lubi_hongbi", "炉壁·红壁", 252, 166, 126, 138, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wall, 1, 6223,
            252f, 166f, 126f, 138f, 3f,
            0.42f, 56f, 0.5f, 0f, 8,
            new uint[] { PxColor.Hex("#FFECD0"), PxColor.Hex("#FFD7A0"), PxColor.Hex("#FFB45E"), PxColor.Hex("#D08442"), PxColor.Hex("#92552A"), PxColor.Hex("#532F19"), PxColor.Hex("#351E10"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFECD0"), PxColor.Hex("#FFCA5F"), PxColor.Hex("#FFB45E"), PxColor.Hex("#DA7336") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
