using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 劫炎临世·细束（tq_jieyanlinshi_xishu）：sprite_125「劫炎临世」的普攻起手。
    /// 母题 Beam#0；所有光先收成一道细束沉向目标，安静得出奇，束过之处连烟气都来不及冒起。
    /// </summary>
    public sealed class PxTechJieyanlinshiXishu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jieyanlinshi_xishu", "劫炎临世·细束", 252, 166, 126, 138, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Beam, 0, 1405,
            252f, 166f, 126f, 138f, 1.6f,
            0.36f, 48f, 0.35f, 0f, 5,
            new uint[] { PxColor.Hex("#FFE5D2"), PxColor.Hex("#FFB98F"), PxColor.Hex("#FF4E10"), PxColor.Hex("#D0410F"), PxColor.Hex("#922C0B"), PxColor.Hex("#531907"), PxColor.Hex("#351106"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE5D2"), PxColor.Hex("#FF9738"), PxColor.Hex("#FF4E10"), PxColor.Hex("#DA400F") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
