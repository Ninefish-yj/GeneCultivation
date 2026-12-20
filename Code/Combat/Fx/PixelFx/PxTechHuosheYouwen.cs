using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火蛇·游纹（tq_huoshe_youwen）：sprite_102「火蛇」的特征技。
    /// 母题 Chain#0；小臂上那道红纹缓缓游动，贴着地面窜出几线火痕，遇敌便绕着对方脚踝打转撕咬。
    /// </summary>
    public sealed class PxTechHuosheYouwen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huoshe_youwen", "火蛇·游纹", 204, 136, 102, 112, 2.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 0, 6427,
            204f, 136f, 102f, 112f, 2.5f,
            0.42f, 42f, 0.55f, 0f, 7,
            new uint[] { PxColor.Hex("#FFE0C5"), PxColor.Hex("#FFBE8A"), PxColor.Hex("#FF7A2A"), PxColor.Hex("#D05E20"), PxColor.Hex("#923E16"), PxColor.Hex("#53230D"), PxColor.Hex("#351709"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE0C5"), PxColor.Hex("#FFAD45"), PxColor.Hex("#FF7A2A"), PxColor.Hex("#DA561C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
