using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙怒·贯卷（tq_longnu_guanjuan）：sprite_121「龙怒」的终结技。
    /// 母题 Corona#1；怒意冲顶压出一圈炽冠，周身红浪层层卷过，扫得开一圈人，鳞落之后余怒也便散了。
    /// </summary>
    public sealed class PxTechLongnuGuanjuan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longnu_guanjuan", "龙怒·贯卷", 228, 150, 114, 124, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Corona, 1, 8968,
            228f, 150f, 114f, 124f, 3f,
            0.5f, 50.877f, 0.6f, 0f, 10,
            new uint[] { PxColor.Hex("#FFE5D2"), PxColor.Hex("#FFB88F"), PxColor.Hex("#FF4A10"), PxColor.Hex("#D03E0F"), PxColor.Hex("#922B0B"), PxColor.Hex("#531807"), PxColor.Hex("#351106"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE5D2"), PxColor.Hex("#FF9538"), PxColor.Hex("#FF4A10"), PxColor.Hex("#DA3E0F") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
