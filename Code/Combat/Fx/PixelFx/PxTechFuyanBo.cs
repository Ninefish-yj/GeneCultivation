using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 符焰·圆推（tq_fuyan_bo）：sprite_089「符焰」的特征技。
    /// 母题 Wave#1；符上画的圈多大，火便烧多大，一圈半圆热浪层层往外推，圈外的便碰不着。
    /// </summary>
    public sealed class PxTechFuyanBo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fuyan_bo", "符焰·圆推", 180, 124, 90, 102, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 1, 4736,
            180f, 124f, 90f, 102f, 2.8f,
            0.42f, 53f, 0.65f, 0f, 10,
            new uint[] { PxColor.Hex("#FCE5C5"), PxColor.Hex("#FAC88A"), PxColor.Hex("#F2902A"), PxColor.Hex("#C76D20"), PxColor.Hex("#8D4716"), PxColor.Hex("#50270D"), PxColor.Hex("#341909"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCE5C5"), PxColor.Hex("#F8B845"), PxColor.Hex("#F2902A"), PxColor.Hex("#D3611C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
