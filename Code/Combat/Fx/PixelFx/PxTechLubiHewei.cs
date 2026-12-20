using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉壁·合围（tq_lubi_hewei）：sprite_039「炉壁」的终结技。
    /// 母题 Wall#4；四面炉壁同时合围，红热的壁压向中央，壁下无处可绕。
    /// </summary>
    public sealed class PxTechLubiHewei : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-lubi_hewei", "炉壁·合围", 252, 166, 126, 138, 3.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wall, 4, 6293,
            252f, 166f, 126f, 138f, 3.2f,
            0.46f, 60f, 0.8f, 0f, 8,
            new uint[] { PxColor.Hex("#FFEACB"), PxColor.Hex("#FFD297"), PxColor.Hex("#FFA848"), PxColor.Hex("#D07C34"), PxColor.Hex("#925022"), PxColor.Hex("#532D14"), PxColor.Hex("#351C0D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEACB"), PxColor.Hex("#FFC454"), PxColor.Hex("#FFA848"), PxColor.Hex("#DA6D2B") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
