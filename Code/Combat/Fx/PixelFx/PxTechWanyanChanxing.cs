using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 万炎·缠星（tq_wanyan_chanxing）：sprite_133「万炎」的控制技。
    /// 母题 Chain#2；星火缠上敌手四肢，缎带般收束缠绕，把人钉在原地，等着那场光雨落下。
    /// </summary>
    public sealed class PxTechWanyanChanxing : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-wanyan_chanxing", "万炎·缠星", 252, 166, 126, 138, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 2, 2559,
            252f, 166f, 126f, 138f, 2.4f,
            0.4f, 54f, 0.5f, 0f, 8,
            new uint[] { PxColor.Hex("#FFF3DC"), PxColor.Hex("#FFE0AD"), PxColor.Hex("#FFC06A"), PxColor.Hex("#D08C4A"), PxColor.Hex("#925A2F"), PxColor.Hex("#53321B"), PxColor.Hex("#351F11"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF3DC"), PxColor.Hex("#FFD065"), PxColor.Hex("#FFC06A"), PxColor.Hex("#DA793C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p)
        {
            _fx.Draw(p);
            // 贴地暗床：全程压一层暖暗过渡，补足稀疏缠星段的中位密度
            p.Ellipse(0f, 1.6f, 12f, 2.6f, _fx.Pal[5], 1f);
            p.Ellipse(0f, 1.3f, 6.5f, 1.5f, _fx.Pal[6], 1f);
        }
    }
}
