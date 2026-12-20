using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎牢·火幕（tq_yanlao_humu）：sprite_022「炎牢」的普攻起手。
    /// 母题 Burst#3；火墙自地面拔起，一面火幕横在身前，把人与外面的声音一起隔断，视野只剩一片红。
    /// </summary>
    public sealed class PxTechYanlaoHumu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlao_humu", "炎牢·火幕", 204, 136, 102, 112, 1.9f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 3, 3929,
            204f, 136f, 102f, 112f, 1.9f,
            0.4f, 42f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFDDBD"), PxColor.Hex("#FFB879"), PxColor.Hex("#FF6A00"), PxColor.Hex("#D05404"), PxColor.Hex("#923805"), PxColor.Hex("#531F04"), PxColor.Hex("#351504"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDDBD"), PxColor.Hex("#FFA530"), PxColor.Hex("#FF6A00"), PxColor.Hex("#DA4E07") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
