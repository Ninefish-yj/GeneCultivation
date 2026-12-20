using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 雏羽·沾羽（tq_chuyu_zhanyu）：sprite_111「雏羽」的普攻起手。
    /// 母题 Projectile#0；肩胛绒光抖出一片暖白细羽，轻飘飘划到身前，落过的地方只留一丝微温，风绕着它慢慢走。
    /// </summary>
    public sealed class PxTechChuyuZhanyu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chuyu_zhanyu", "雏羽·沾羽", 228, 150, 114, 124, 1.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 0, 7592,
            228f, 150f, 114f, 124f, 1.4f,
            0.34f, 40f, 0.5f, 0f, 4,
            new uint[] { PxColor.Hex("#FFF2D5"), PxColor.Hex("#FFE3AC"), PxColor.Hex("#FFD27A"), PxColor.Hex("#D09855"), PxColor.Hex("#926136"), PxColor.Hex("#53361F"), PxColor.Hex("#352113"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF2D5"), PxColor.Hex("#FFD96D"), PxColor.Hex("#FFD27A"), PxColor.Hex("#DA8244") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
