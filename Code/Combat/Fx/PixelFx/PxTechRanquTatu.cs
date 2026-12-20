using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燃躯·踏土（tq_ranqu_tatu）：sprite_101「燃躯」的特征技。
    /// 母题 Field#1；燃着的躯壳一步步踩过去，身后留下两道焦黑脚印，脚边一小片土被烤成卷曲的灰。
    /// </summary>
    public sealed class PxTechRanquTatu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-ranqu_tatu", "燃躯·踏土", 204, 136, 102, 112, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 1, 6333,
            204f, 136f, 102f, 112f, 3f,
            0.44f, 56f, 0.6f, 0f, 10,
            new uint[] { PxColor.Hex("#FFD9C2"), PxColor.Hex("#FFAE83"), PxColor.Hex("#FF5418"), PxColor.Hex("#D04514"), PxColor.Hex("#922F0E"), PxColor.Hex("#531A09"), PxColor.Hex("#351207"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD9C2"), PxColor.Hex("#FF9A3C"), PxColor.Hex("#FF5418"), PxColor.Hex("#DA4313") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
