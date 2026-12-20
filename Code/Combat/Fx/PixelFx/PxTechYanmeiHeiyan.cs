using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烟煤·黑烟（tq_yanmei_heiyan）：sprite_059「烟煤」的普攻起手。
    /// 母题 Burst#1；往火里添半块没烧透的烟煤，黑烟在半空滚成一团，顺着风往人脸上扑过去。
    /// </summary>
    public sealed class PxTechYanmeiHeiyan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanmei_heiyan", "烟煤·黑烟", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 1, 8751,
            180f, 124f, 90f, 102f, 1.8f,
            0.36f, 46f, 0.7f, 0f, 7,
            new uint[] { PxColor.Hex("#EBE0CE"), PxColor.Hex("#D5BE9E"), PxColor.Hex("#9C7A58"), PxColor.Hex("#8E5E3E"), PxColor.Hex("#6B3E28"), PxColor.Hex("#3D2317"), PxColor.Hex("#2A170F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#EBE0CE"), PxColor.Hex("#CEAD5C"), PxColor.Hex("#9C7A58"), PxColor.Hex("#A85633") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
