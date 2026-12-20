using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火种·弹灰（tq_huozhong_tanhui）：sprite_031「火种」的普攻起手。
    /// 母题 Projectile#0；指尖轻弹，灰里那点红跳出一颗，落在甲面上又亮了一次。
    /// </summary>
    public sealed class PxTechHuozhongTanhui : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huozhong_tanhui", "火种·弹灰", 228, 150, 114, 124, 1.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 0, 5071,
            228f, 150f, 114f, 124f, 1.4f,
            0.34f, 40f, 0.4f, 8f, 4,
            new uint[] { PxColor.Hex("#FFEBCA"), PxColor.Hex("#FFD594"), PxColor.Hex("#FFB040"), PxColor.Hex("#D0822E"), PxColor.Hex("#92541E"), PxColor.Hex("#532F12"), PxColor.Hex("#351D0C"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEBCA"), PxColor.Hex("#FFC850"), PxColor.Hex("#FFB040"), PxColor.Hex("#DA7127") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
