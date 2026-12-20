using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 万炎·归雨（tq_wanyan_guiyu）：sprite_133「万炎」的特征技。
    /// 母题 Rain#4；散入虚空的星火自四方同时归来，落成一场无声光雨，光过之处万物都被洗得发白。
    /// </summary>
    public sealed class PxTechWanyanGuiyu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-wanyan_guiyu", "万炎·归雨", 252, 166, 126, 138, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Rain, 4, 2554,
            252f, 166f, 126f, 138f, 2.8f,
            0.38f, 60f, 0.7f, 0f, 12,
            new uint[] { PxColor.Hex("#FFF6E2"), PxColor.Hex("#FFE8BE"), PxColor.Hex("#FFD89A"), PxColor.Hex("#D09C6A"), PxColor.Hex("#926442"), PxColor.Hex("#533726"), PxColor.Hex("#352217"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF6E2"), PxColor.Hex("#FFDC7D"), PxColor.Hex("#FFD89A"), PxColor.Hex("#DA8554") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
