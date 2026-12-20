using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 旋焰·涡心火（tq_xuanyan_woxin）：sprite_028「旋焰」的特征技。
    /// 母题 Vortex#0；身周三丈的火被带成一个圈，涡心看着最静，落进其中也最烫。
    /// </summary>
    public sealed class PxTechXuanyanWoxin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xuanyan_woxin", "旋焰·涡心火", 228, 150, 114, 124, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Vortex, 0, 4734,
            228f, 150f, 114f, 124f, 2.8f,
            0.4f, 56f, 0.65f, 0f, 9,
            new uint[] { PxColor.Hex("#FFE0C2"), PxColor.Hex("#FFBE83"), PxColor.Hex("#FF7A18"), PxColor.Hex("#D05E14"), PxColor.Hex("#923E0E"), PxColor.Hex("#532309"), PxColor.Hex("#351707"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE0C2"), PxColor.Hex("#FFAD3C"), PxColor.Hex("#FF7A18"), PxColor.Hex("#DA5613") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
