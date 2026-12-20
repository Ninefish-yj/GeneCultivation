using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燃符·追迹（tq_ranfu_zhui）：sprite_088「燃符」的普攻起手。
    /// 母题 Projectile#2；符尾点上寿火，纸没落地便追着人的后脚跟亮，一路贴着地面自己赶过去。
    /// </summary>
    public sealed class PxTechRanfuZhui : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-ranfu_zhui", "燃符·追迹", 180, 124, 90, 102, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 2, 4531,
            180f, 124f, 90f, 102f, 1.6f,
            0.36f, 46f, 0.45f, 0f, 5,
            new uint[] { PxColor.Hex("#FBE9C9"), PxColor.Hex("#F7D092"), PxColor.Hex("#ECA43C"), PxColor.Hex("#C37A2C"), PxColor.Hex("#8B4F1D"), PxColor.Hex("#4E2C11"), PxColor.Hex("#331C0C"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FBE9C9"), PxColor.Hex("#F6C24E"), PxColor.Hex("#ECA43C"), PxColor.Hex("#D06B25") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
