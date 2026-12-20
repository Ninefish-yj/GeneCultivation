using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 劫焰·缠时（tq_jieyan_chanshi）：sprite_124「劫焰」的控制技。
    /// 母题 Chain#2；焰蛇般缠上敌手，收束间把对方的动作往快里催，闪转腾挪都被这火赶着走。
    /// </summary>
    public sealed class PxTechJieyanChanshi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jieyan_chanshi", "劫焰·缠时", 252, 166, 126, 138, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 2, 1352,
            252f, 166f, 126f, 138f, 2.6f,
            0.42f, 54f, 0.55f, 0f, 7,
            new uint[] { PxColor.Hex("#F9E7D4"), PxColor.Hex("#EEBD94"), PxColor.Hex("#CC5A20"), PxColor.Hex("#AE4919"), PxColor.Hex("#7E3112"), PxColor.Hex("#471C0B"), PxColor.Hex("#2F1308"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F9E7D4"), PxColor.Hex("#E69D40"), PxColor.Hex("#CC5A20"), PxColor.Hex("#C04617") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
