using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火浣衣·扫襟（tq_huohuanyi_saojin）：sprite_094「火浣衣」的普攻起手。
    /// 母题 Slash#0；燃烧却不烧主人的衣袍随手一拂，襟角扫出一道火痕，近身者先被热气顶开。
    /// </summary>
    public sealed class PxTechHuohuanyiSaojin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huohuanyi_saojin", "火浣衣·扫襟", 204, 136, 102, 112, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Slash, 0, 5317,
            204f, 136f, 102f, 112f, 1.8f,
            0.36f, 48f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FCD7BF"), PxColor.Hex("#FAAA7E"), PxColor.Hex("#F24A0C"), PxColor.Hex("#C73E0C"), PxColor.Hex("#8D2B0A"), PxColor.Hex("#501807"), PxColor.Hex("#341106"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCD7BF"), PxColor.Hex("#F89536"), PxColor.Hex("#F24A0C"), PxColor.Hex("#D33E0D") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
