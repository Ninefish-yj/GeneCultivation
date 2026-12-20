using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燎薪·踩旺（tq_liaoxin_caiwang）：sprite_015「燎薪」的特征技。
    /// 母题 Field#0；火星路伏在地面，谁从上面过，谁就替这条路把火踩旺，火光顺着足迹一节节拔高。
    /// </summary>
    public sealed class PxTechLiaoxinCaiwang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-liaoxin_caiwang", "燎薪·踩旺", 180, 124, 90, 102, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 0, 3090,
            180f, 124f, 90f, 102f, 2.6f,
            0.34f, 52f, 0.65f, 0f, 8,
            new uint[] { PxColor.Hex("#FFE1C5"), PxColor.Hex("#FFC08A"), PxColor.Hex("#FF7E2A"), PxColor.Hex("#D06120"), PxColor.Hex("#924016"), PxColor.Hex("#53240D"), PxColor.Hex("#351709"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE1C5"), PxColor.Hex("#FFAF45"), PxColor.Hex("#FF7E2A"), PxColor.Hex("#DA581C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
