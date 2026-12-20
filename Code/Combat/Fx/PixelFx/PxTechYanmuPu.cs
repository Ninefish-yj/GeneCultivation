using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烟幕·铺幕（tq_yanmu_pu）：sprite_079「烟幕」的普攻起手。
    /// 母题 Wall#2；浓烟压出来铺开成一片幕，三步之内人影模糊，谁都辨不清对面是谁。
    /// </summary>
    public sealed class PxTechYanmuPu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanmu_pu", "烟幕·铺幕", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wall, 2, 3435,
            180f, 124f, 90f, 102f, 1.8f,
            0.36f, 52f, 0.6f, 0f, 9,
            new uint[] { PxColor.Hex("#E9E0D0"), PxColor.Hex("#D1BEA0"), PxColor.Hex("#927A5E"), PxColor.Hex("#885E42"), PxColor.Hex("#673E2A"), PxColor.Hex("#3B2319"), PxColor.Hex("#281710"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#E9E0D0"), PxColor.Hex("#C8AD5F"), PxColor.Hex("#927A5E"), PxColor.Hex("#A35636") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
