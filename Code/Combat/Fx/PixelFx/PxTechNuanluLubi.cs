using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 暖炉·炉壁（tq_nuanlu_lubi）：sprite_053「暖炉」的特征技。
    /// 母题 Shield#1；体温渡透之后冷铁像刚出炉的炉壁，鳞甲般的暖片叠在身外，暖得了手暖不了甲。
    /// </summary>
    public sealed class PxTechNuanluLubi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-nuanlu_lubi", "暖炉·炉壁", 180, 124, 90, 102, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 1, 8033,
            180f, 124f, 90f, 102f, 2.6f,
            0.38f, 44f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FCEACF"), PxColor.Hex("#F8D29F"), PxColor.Hex("#EEA85C"), PxColor.Hex("#C57C41"), PxColor.Hex("#8C502A"), PxColor.Hex("#4F2D18"), PxColor.Hex("#331C0F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCEACF"), PxColor.Hex("#F6C45E"), PxColor.Hex("#EEA85C"), PxColor.Hex("#D16D35") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
