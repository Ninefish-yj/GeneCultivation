using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎牢·合围（tq_yanlao_hewei）：sprite_022「炎牢」的特征技。
    /// 母题 Cage#2；四堵火墙四面合围立起，牢里的人被灼，牢外的人被逼开，被困者再难从墙隙间脱身。
    /// </summary>
    public sealed class PxTechYanlaoHewei : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlao_hewei", "炎牢·合围", 204, 136, 102, 112, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 2, 3969,
            204f, 136f, 102f, 112f, 2.8f,
            0.38f, 50f, 0.55f, 0f, 8,
            new uint[] { PxColor.Hex("#FFE0C0"), PxColor.Hex("#FFBE7F"), PxColor.Hex("#FF7A10"), PxColor.Hex("#D05E0F"), PxColor.Hex("#923E0B"), PxColor.Hex("#532307"), PxColor.Hex("#351706"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE0C0"), PxColor.Hex("#FFAD38"), PxColor.Hex("#FF7A10"), PxColor.Hex("#DA560F") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
