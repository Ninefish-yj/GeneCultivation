using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 狱门·开张（tq_yumen_kailang）：sprite_023「狱门」的普攻起手。
    /// 母题 Roar#5；火墙向两边分开，露出一道通红的口子，门开一瞬，热与震一同扑出，门后的人来不及退。
    /// </summary>
    public sealed class PxTechYumenKailang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yumen_kailang", "狱门·开张", 204, 136, 102, 112, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Roar, 5, 4109,
            204f, 136f, 102f, 112f, 2.2f,
            0.42f, 50f, 0.65f, 0f, 8,
            new uint[] { PxColor.Hex("#FFD0BD"), PxColor.Hex("#FF9D79"), PxColor.Hex("#FF2A00"), PxColor.Hex("#D02904"), PxColor.Hex("#921E05"), PxColor.Hex("#531104"), PxColor.Hex("#350D04"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD0BD"), PxColor.Hex("#FF8530"), PxColor.Hex("#FF2A00"), PxColor.Hex("#DA2E07") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
