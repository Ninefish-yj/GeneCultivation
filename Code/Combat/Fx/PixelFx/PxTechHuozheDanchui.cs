using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火折·短吹（tq_huozhe_danchui）：sprite_054「火折」的特征技。
    /// 母题 Beam#1；对着火折吹一口气，短火舌成锥形喷出一线，压近身前的敌手，风一吹便压不住。
    /// </summary>
    public sealed class PxTechHuozheDanchui : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huozhe_danchui", "火折·短吹", 180, 124, 90, 102, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Beam, 1, 8185,
            180f, 124f, 90f, 102f, 2.4f,
            0.38f, 54f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FEEBCE"), PxColor.Hex("#FCD59E"), PxColor.Hex("#F8B058"), PxColor.Hex("#CB823E"), PxColor.Hex("#905428"), PxColor.Hex("#512F17"), PxColor.Hex("#351D0F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FEEBCE"), PxColor.Hex("#FCC85C"), PxColor.Hex("#F8B058"), PxColor.Hex("#D67133") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
