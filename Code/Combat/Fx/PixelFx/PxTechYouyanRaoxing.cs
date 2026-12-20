using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 游焰·绕行（tq_youyan_raoxing）：sprite_026「游焰」的普攻起手。
    /// 母题 Projectile#1；一点火绕着一圈人打转，看似漫无目的，谁动它就跟谁，专往衣角、伤口与干裂的皮上贴。
    /// </summary>
    public sealed class PxTechYouyanRaoxing : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-youyan_raoxing", "游焰·绕行", 228, 150, 114, 124, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 1, 4463,
            228f, 150f, 114f, 124f, 1.6f,
            0.38f, 36f, 0.4f, 0f, 5,
            new uint[] { PxColor.Hex("#FFE9C8"), PxColor.Hex("#FFD091"), PxColor.Hex("#FFA43A"), PxColor.Hex("#D07A2A"), PxColor.Hex("#924F1C"), PxColor.Hex("#532C11"), PxColor.Hex("#351C0B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE9C8"), PxColor.Hex("#FFC24D"), PxColor.Hex("#FFA43A"), PxColor.Hex("#DA6B24") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
