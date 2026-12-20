using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎啸·断喘（tq_yanxiao_duanchuan）：sprite_108「炎啸」的变化技。
    /// 母题 Chain#0；啸声断成一截折线绕到身侧，热汽堵在胸口喘不匀，脚步慢下来，火舌也趁虚舔上来。
    /// </summary>
    public sealed class PxTechYanxiaoDuanchuan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanxiao_duanchuan", "炎啸·断喘", 204, 136, 102, 112, 2.3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 0, 7288,
            204f, 136f, 102f, 112f, 2.3f,
            0.4f, 52f, 0.55f, 0f, 6,
            new uint[] { PxColor.Hex("#FFD6BF"), PxColor.Hex("#FFA97E"), PxColor.Hex("#FF480C"), PxColor.Hex("#D03D0C"), PxColor.Hex("#922A0A"), PxColor.Hex("#531807"), PxColor.Hex("#351106"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD6BF"), PxColor.Hex("#FF9436"), PxColor.Hex("#FF480C"), PxColor.Hex("#DA3D0D") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
