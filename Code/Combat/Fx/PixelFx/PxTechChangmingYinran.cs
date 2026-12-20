using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 长明·引燃（tq_changming_yinran）：sprite_011「长明」的普攻起手。
    /// 母题 Projectile#0；引一星灯火落到墙角，干物挨着亮起来，一小片暖光在屋里慢慢铺开，风过也不熄。
    /// </summary>
    public sealed class PxTechChangmingYinran : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-changming_yinran", "长明·引燃", 180, 124, 90, 102, 1.7f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 0, 2460,
            180f, 124f, 90f, 102f, 1.7f,
            0.38f, 38f, 0.45f, 0f, 5,
            new uint[] { PxColor.Hex("#FFF3D8"), PxColor.Hex("#FFE6B3"), PxColor.Hex("#FFD98A"), PxColor.Hex("#D09D5F"), PxColor.Hex("#92643C"), PxColor.Hex("#533822"), PxColor.Hex("#352215"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF3D8"), PxColor.Hex("#FFDC75"), PxColor.Hex("#FFD98A"), PxColor.Hex("#DA864C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
