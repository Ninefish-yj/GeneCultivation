using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰翅·翅掠（tq_yanchi_chilve）：sprite_114「焰翅」的普攻起手。
    /// 母题 Slash#2；两扇焰翅尖往前一掠，划出一道下劈火弧，热锋扫过身前，借热风一带，人已滑出数步。
    /// </summary>
    public sealed class PxTechYanchiChilve : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanchi_chilve", "焰翅·翅掠", 228, 150, 114, 124, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Slash, 2, 7955,
            228f, 150f, 114f, 124f, 1.6f,
            0.36f, 50f, 0.55f, -10f, 5,
            new uint[] { PxColor.Hex("#FFDEC2"), PxColor.Hex("#FFB983"), PxColor.Hex("#FF6E18"), PxColor.Hex("#D05614"), PxColor.Hex("#92390E"), PxColor.Hex("#532009"), PxColor.Hex("#351507"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDEC2"), PxColor.Hex("#FFA73C"), PxColor.Hex("#FF6E18"), PxColor.Hex("#DA5013") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
