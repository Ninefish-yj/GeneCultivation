using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉心·旋环（tq_luxin_xuanhuan）：sprite_042「炉心」的护体技。
    /// 母题 Shield#3；炉心旋出一圈环屏障，把四下袭来的热与钝力卸在环外。
    /// </summary>
    public sealed class PxTechLuxinXuanhuan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luxin_xuanhuan", "炉心·旋环", 252, 166, 126, 138, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 3, 6680,
            252f, 166f, 126f, 138f, 2.8f,
            0.36f, 52f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFEECA"), PxColor.Hex("#FFDC94"), PxColor.Hex("#FFC040"), PxColor.Hex("#D08C2E"), PxColor.Hex("#925A1E"), PxColor.Hex("#533212"), PxColor.Hex("#351F0C"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEECA"), PxColor.Hex("#FFD050"), PxColor.Hex("#FFC040"), PxColor.Hex("#DA7927") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
