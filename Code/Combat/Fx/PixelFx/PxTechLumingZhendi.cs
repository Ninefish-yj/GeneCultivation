using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉鸣·震地（tq_luming_zhendi）：sprite_043「炉鸣」的终结技。
    /// 母题 Roar#5；一声震地咆哮滚过地面，闷响所及，人皆弯腰气力难提。
    /// </summary>
    public sealed class PxTechLumingZhendi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luming_zhendi", "炉鸣·震地", 252, 166, 126, 138, 3.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Roar, 5, 6864,
            252f, 166f, 126f, 138f, 3.2f,
            0.5f, 62f, 1f, 0f, 12,
            new uint[] { PxColor.Hex("#FFF2DA"), PxColor.Hex("#FFDCA7"), PxColor.Hex("#FFB458"), PxColor.Hex("#D0843E"), PxColor.Hex("#925528"), PxColor.Hex("#532F17"), PxColor.Hex("#351E0F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF2DA"), PxColor.Hex("#FFCA5C"), PxColor.Hex("#FFB458"), PxColor.Hex("#DA7333") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
