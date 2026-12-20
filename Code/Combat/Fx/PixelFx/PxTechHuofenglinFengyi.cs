using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火凤临·凤翼（tq_huofenglin_fengyi）：sprite_116「火凤临」的特征技。
    /// 母题 Summon#3；一对完整焰翅自身后展开，凤翼张起托着人浮在半空，热浪压地，翼下所过之处只剩焦红。
    /// </summary>
    public sealed class PxTechHuofenglinFengyi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huofenglin_fengyi", "火凤临·凤翼", 228, 150, 114, 124, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Summon, 3, 8323,
            228f, 150f, 114f, 124f, 3f,
            0.38f, 50f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFE7D2"), PxColor.Hex("#FFBC8F"), PxColor.Hex("#FF5810"), PxColor.Hex("#D0480F"), PxColor.Hex("#92300B"), PxColor.Hex("#531B07"), PxColor.Hex("#351206"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE7D2"), PxColor.Hex("#FF9C38"), PxColor.Hex("#FF5810"), PxColor.Hex("#DA450F") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
