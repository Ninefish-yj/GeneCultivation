using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火蛇·蹿咬（tq_huoshe_cuanyao）：sprite_102「火蛇」的普攻起手。
    /// 母题 Chain#1；臂膀上的火蛇纹路一蹿而出，张口朝对方面前咬一口，咬过便缩回皮里，不肯多留。
    /// </summary>
    public sealed class PxTechHuosheCuanyao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huoshe_cuanyao", "火蛇·蹿咬", 204, 136, 102, 112, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 1, 6401,
            204f, 136f, 102f, 112f, 1.6f,
            0.36f, 38f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FFDDC2"), PxColor.Hex("#FFB884"), PxColor.Hex("#FF6A1A"), PxColor.Hex("#D05415"), PxColor.Hex("#92380F"), PxColor.Hex("#531F0A"), PxColor.Hex("#351508"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDDC2"), PxColor.Hex("#FFA53D"), PxColor.Hex("#FF6A1A"), PxColor.Hex("#DA4E14") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
