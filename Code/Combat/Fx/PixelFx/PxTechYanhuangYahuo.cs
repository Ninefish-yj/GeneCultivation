using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎皇·压火（tq_yanhuang_yahuo）：sprite_132「炎皇」的控制技。
    /// 母题 Mark#0；皇意压到敌手身上，对方火意先矮一头，攻势绵软压弱，难再抬起焰头。
    /// </summary>
    public sealed class PxTechYanhuangYahuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanhuang_yahuo", "炎皇·压火", 252, 166, 126, 138, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 0, 2440,
            252f, 166f, 126f, 138f, 2.2f,
            0.4f, 50f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FFF5DD"), PxColor.Hex("#FFE5AF"), PxColor.Hex("#FFD070"), PxColor.Hex("#D0974E"), PxColor.Hex("#926032"), PxColor.Hex("#53361D"), PxColor.Hex("#352112"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF5DD"), PxColor.Hex("#FFD868"), PxColor.Hex("#FFD070"), PxColor.Hex("#DA813F") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
