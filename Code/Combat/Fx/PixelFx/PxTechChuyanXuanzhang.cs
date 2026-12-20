using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 初炎·旋障（tq_chuyan_xuanzhang）：sprite_127「初炎」的护体技。
    /// 母题 Shield#3；初炎旋成环障护住周身，金黄光片缓缓转动，挡得住小火，焰一离心便也散了。
    /// </summary>
    public sealed class PxTechChuyanXuanzhang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chuyan_xuanzhang", "初炎·旋障", 252, 166, 126, 138, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 3, 1806,
            252f, 166f, 126f, 138f, 2.4f,
            0.38f, 48f, 0.55f, 0f, 6,
            new uint[] { PxColor.Hex("#FFF4DA"), PxColor.Hex("#FFE8B5"), PxColor.Hex("#FFDC90"), PxColor.Hex("#D09F63"), PxColor.Hex("#92653E"), PxColor.Hex("#533824"), PxColor.Hex("#352216"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF4DA"), PxColor.Hex("#FFDE78"), PxColor.Hex("#FFDC90"), PxColor.Hex("#DA874F") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
