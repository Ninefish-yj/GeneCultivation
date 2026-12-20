using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉喉·闪现（tq_luhou_shanxian）：sprite_040「炉喉」的身法技。
    /// 母题 Dash#3；借热流一托，身形一闪换到另一侧，原地只留一缕白汽。
    /// </summary>
    public sealed class PxTechLuhouShanxian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luhou_shanxian", "炉喉·闪现", 252, 166, 126, 138, 1.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Dash, 3, 6428,
            252f, 166f, 126f, 138f, 1.4f,
            0.32f, 41f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FFE4C5"), PxColor.Hex("#FFC789"), PxColor.Hex("#FF8E28"), PxColor.Hex("#D06B1E"), PxColor.Hex("#924615"), PxColor.Hex("#53270D"), PxColor.Hex("#351909"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE4C5"), PxColor.Hex("#FFB744"), PxColor.Hex("#FF8E28"), PxColor.Hex("#DA601B") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
