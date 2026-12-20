using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烛泪·弹泪（tq_zhulei_danlei）：sprite_047「烛泪」的普攻起手。
    /// 母题 Projectile#4；体温逼成一滴滚烫蜡泪弹出，勾出一道弧，落在敌手衣角上。
    /// </summary>
    public sealed class PxTechZhuleiDanlei : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhulei_danlei", "烛泪·弹泪", 180, 124, 90, 102, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 4, 7176,
            180f, 124f, 90f, 102f, 1.5f,
            0.36f, 44f, 0.5f, 0f, 4,
            new uint[] { PxColor.Hex("#FAEDD2"), PxColor.Hex("#F5D8A5"), PxColor.Hex("#E8B86A"), PxColor.Hex("#C1874A"), PxColor.Hex("#89572F"), PxColor.Hex("#4E301B"), PxColor.Hex("#331E11"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAEDD2"), PxColor.Hex("#F4CC65"), PxColor.Hex("#E8B86A"), PxColor.Hex("#CE753C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
