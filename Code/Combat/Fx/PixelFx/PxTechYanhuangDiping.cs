using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎皇·帝屏（tq_yanhuang_diping）：sprite_132「炎皇」的护体技。
    /// 母题 Shield#5；皇气在身外收拢成双翼薄壳，替人挡住来袭的锋火，近身之火皆被御在壳外。
    /// </summary>
    public sealed class PxTechYanhuangDiping : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanhuang_diping", "炎皇·帝屏", 252, 166, 126, 138, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 5, 2433,
            252f, 166f, 126f, 138f, 2.4f,
            0.36f, 48f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFF9E8"), PxColor.Hex("#FFF0CD"), PxColor.Hex("#FFF0C8"), PxColor.Hex("#D0AC88"), PxColor.Hex("#926D55"), PxColor.Hex("#533D30"), PxColor.Hex("#35251C"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF9E8"), PxColor.Hex("#FFE894"), PxColor.Hex("#FFF0C8"), PxColor.Hex("#DA916B") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
