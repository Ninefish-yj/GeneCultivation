using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎皇·皇气（tq_yanhuang_huangqi）：sprite_132「炎皇」的特征技。
    /// 母题 BuffAura#1；皇气加身，冠形光环拢住周身，远近火焰俯首低伏，敌火入体便被皇气化去大半。
    /// </summary>
    public sealed class PxTechYanhuangHuangqi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanhuang_huangqi", "炎皇·皇气", 252, 166, 126, 138, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.BuffAura, 1, 2339,
            252f, 166f, 126f, 138f, 2.6f,
            0.38f, 54f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FFF8E4"), PxColor.Hex("#FFEDC2"), PxColor.Hex("#FFE8A8"), PxColor.Hex("#D0A773"), PxColor.Hex("#926A48"), PxColor.Hex("#533B29"), PxColor.Hex("#352419"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF8E4"), PxColor.Hex("#FFE484"), PxColor.Hex("#FFE8A8"), PxColor.Hex("#DA8D5B") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
