using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎狱降临·倒扣（tq_yanyu_daoguan）：sprite_024「炎狱降临」的普攻起手。
    /// 母题 Rain#2；炎牢自天倒扣下来，整片地界成了炉底，被围者在其中被压被灼，直到狱火熄灭才得脱身。
    /// </summary>
    public sealed class PxTechYanyuDaoguan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanyu_daoguan", "炎狱降临·倒扣", 204, 136, 102, 112, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Rain, 2, 4235,
            204f, 136f, 102f, 112f, 2.4f,
            0.42f, 54f, 0.6f, 0f, 9,
            new uint[] { PxColor.Hex("#FFCDBD"), PxColor.Hex("#FF9679"), PxColor.Hex("#FF1A00"), PxColor.Hex("#D01F04"), PxColor.Hex("#921805"), PxColor.Hex("#530E04"), PxColor.Hex("#350B04"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFCDBD"), PxColor.Hex("#FF7D30"), PxColor.Hex("#FF1A00"), PxColor.Hex("#DA2607") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
