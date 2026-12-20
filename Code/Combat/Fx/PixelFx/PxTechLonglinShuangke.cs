using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙鳞·双壳（tq_longlin_shuangke）：sprite_118「龙鳞」的护体技。
    /// 母题 Shield#4；赤鳞在身外叠成双层硬壳，前后两面护住皮肉，火与锋芒落在壳上弹开，鳞未尽覆，也还不是龙。
    /// </summary>
    public sealed class PxTechLonglinShuangke : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longlin_shuangke", "龙鳞·双壳", 228, 150, 114, 124, 3.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 4, 8610,
            228f, 150f, 114f, 124f, 3.2f,
            0.34f, 52f, 0.55f, 0f, 8,
            new uint[] { PxColor.Hex("#FFE1C6"), PxColor.Hex("#FFC08C"), PxColor.Hex("#FF7E2E"), PxColor.Hex("#D06122"), PxColor.Hex("#924017"), PxColor.Hex("#53240E"), PxColor.Hex("#35170A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE1C6"), PxColor.Hex("#FFAF47"), PxColor.Hex("#FF7E2E"), PxColor.Hex("#DA581E") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
