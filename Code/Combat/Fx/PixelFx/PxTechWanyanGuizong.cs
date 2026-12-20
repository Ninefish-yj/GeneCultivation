using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 万炎·归宗（tq_wanyan_guizong）：sprite_133「万炎」的终结技。
    /// 母题 Rain#1；万点星火自天际齐落归位，白光铺天盖地压下，落过的地界只剩一片灼白。
    /// </summary>
    public sealed class PxTechWanyanGuizong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-wanyan_guizong", "万炎·归宗", 252, 166, 126, 138, 3.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Rain, 1, 2656,
            252f, 166f, 126f, 138f, 3.2f,
            0.42f, 62f, 0.9f, 0f, 14,
            new uint[] { PxColor.Hex("#FFF9E9"), PxColor.Hex("#FFF0D0"), PxColor.Hex("#FFF0D0"), PxColor.Hex("#D0AC8D"), PxColor.Hex("#926D58"), PxColor.Hex("#533D32"), PxColor.Hex("#35251D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF9E9"), PxColor.Hex("#FFE898"), PxColor.Hex("#FFF0D0"), PxColor.Hex("#DA916F") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
