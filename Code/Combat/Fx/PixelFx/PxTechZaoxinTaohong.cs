using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灶心·掏红（tq_zaoxin_taohong）：sprite_069「灶心」的普攻起手。
    /// 母题 Burst#0；从灶膛最中心夹出那块红，隔着手帕一按拍出去，一块不大的热，逼得人退一步。
    /// </summary>
    public sealed class PxTechZaoxinTaohong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zaoxin_taohong", "灶心·掏红", 180, 124, 90, 102, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 0, 2049,
            180f, 124f, 90f, 102f, 1.6f,
            0.34f, 48f, 0.55f, 0f, 6,
            new uint[] { PxColor.Hex("#F8E5CA"), PxColor.Hex("#F1C794"), PxColor.Hex("#DE8F42"), PxColor.Hex("#BA6C30"), PxColor.Hex("#85461F"), PxColor.Hex("#4B2712"), PxColor.Hex("#32190C"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F8E5CA"), PxColor.Hex("#EEB851"), PxColor.Hex("#DE8F42"), PxColor.Hex("#C96028") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
