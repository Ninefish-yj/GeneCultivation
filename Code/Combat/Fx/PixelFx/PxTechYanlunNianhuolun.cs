using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰轮·碾火轮（tq_yanlun_nianhuolun）：sprite_034「焰轮」的特征技。
    /// 母题 Beam#0；火凝成一轮大轮推着往前碾，轮辐卷着火焰，碰到的先烫一圈再抛出。
    /// </summary>
    public sealed class PxTechYanlunNianhuolun : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlun_nianhuolun", "焰轮·碾火轮", 228, 150, 114, 124, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Beam, 0, 5563,
            228f, 150f, 114f, 124f, 2.4f,
            0.4f, 54f, 0.4f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE0C0"), PxColor.Hex("#FFBE7F"), PxColor.Hex("#FF780F"), PxColor.Hex("#D05D0E"), PxColor.Hex("#923D0B"), PxColor.Hex("#532207"), PxColor.Hex("#351606"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE0C0"), PxColor.Hex("#FFAC38"), PxColor.Hex("#FF780F"), PxColor.Hex("#DA550E") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
