using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 豆焰·沾痕（tq_douyan_zhahen）：sprite_025「豆焰」的特征技。
    /// 母题 Mark#3；豆焰贴住衣角与干裂的皮留下焦痕，痕里小火不熄，慢慢洇开，挨着的干物都被它引着。
    /// </summary>
    public sealed class PxTechDouyanZhahen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-douyan_zhahen", "豆焰·沾痕", 228, 150, 114, 124, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 3, 4376,
            228f, 150f, 114f, 124f, 2.2f,
            0.4f, 34f, 0.4f, 0f, 4,
            new uint[] { PxColor.Hex("#FFF0CF"), PxColor.Hex("#FFDFA0"), PxColor.Hex("#FFC85D"), PxColor.Hex("#D09241"), PxColor.Hex("#925D2A"), PxColor.Hex("#533418"), PxColor.Hex("#352010"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF0CF"), PxColor.Hex("#FFD45E"), PxColor.Hex("#FFC85D"), PxColor.Hex("#DA7D36") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
