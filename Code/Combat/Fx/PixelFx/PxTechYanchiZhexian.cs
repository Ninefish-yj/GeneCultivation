using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰翅·折线（tq_yanchi_zhexian）：sprite_114「焰翅」的身法技。
    /// 母题 Dash#5；焰翅折成几道火线，人沿着折线连窜数段，身形在热风里忽左忽右，追兵的视线一时跟不上。
    /// </summary>
    public sealed class PxTechYanchiZhexian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanchi_zhexian", "焰翅·折线", 228, 150, 114, 124, 1.9f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Dash, 5, 8013,
            228f, 150f, 114f, 124f, 1.9f,
            0.32f, 46f, 0.55f, 0f, 6,
            new uint[] { PxColor.Hex("#FFDCC0"), PxColor.Hex("#FFB57F"), PxColor.Hex("#FF6410"), PxColor.Hex("#D0500F"), PxColor.Hex("#92350B"), PxColor.Hex("#531E07"), PxColor.Hex("#351406"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDCC0"), PxColor.Hex("#FFA238"), PxColor.Hex("#FF6410"), PxColor.Hex("#DA4B0F") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
