using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灶膛·火舌（tq_zhaotang_huoshe）：sprite_070「灶膛」的特征技。
    /// 母题 Field#5；灶膛火舌从膛口横卷而出，裂网喷口贴地蔓延，院墙之外，就只余烟了。
    /// </summary>
    public sealed class PxTechZhaotangHuoshe : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhaotang_huoshe", "灶膛·火舌", 180, 124, 90, 102, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 5, 2268,
            180f, 124f, 90f, 102f, 3f,
            0.38f, 48f, 0.65f, 0f, 10,
            new uint[] { PxColor.Hex("#FEE6CB"), PxColor.Hex("#FCCA96"), PxColor.Hex("#F89646"), PxColor.Hex("#CB7132"), PxColor.Hex("#904921"), PxColor.Hex("#512913"), PxColor.Hex("#351A0D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FEE6CB"), PxColor.Hex("#FCBB53"), PxColor.Hex("#F89646"), PxColor.Hex("#D6642A") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
