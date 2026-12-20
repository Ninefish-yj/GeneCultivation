using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 尽燃·白热浪（tq_jinran_bailangre）：sprite_037「尽燃」的控制技。
    /// 母题 Roar#5；灼浪震地铺开，对面火气被冲得一泄，再硬的势头也软了三分。
    /// </summary>
    public sealed class PxTechJinranBailangre : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jinran_bailangre", "尽燃·白热浪", 228, 150, 114, 124, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Roar, 5, 5986,
            228f, 150f, 114f, 124f, 2.6f,
            0.42f, 60f, 0.75f, 0f, 10,
            new uint[] { PxColor.Hex("#FFE6D0"), PxColor.Hex("#FFBA89"), PxColor.Hex("#FF5000"), PxColor.Hex("#D04204"), PxColor.Hex("#922D05"), PxColor.Hex("#531904"), PxColor.Hex("#351204"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE6D0"), PxColor.Hex("#FF9830"), PxColor.Hex("#FF5000"), PxColor.Hex("#DA4107") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
