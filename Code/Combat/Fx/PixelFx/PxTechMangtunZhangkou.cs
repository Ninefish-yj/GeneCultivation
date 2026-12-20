using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 蟒吞·张口（tq_mangtun_zhangkou）：sprite_106「蟒吞」的普攻起手。
    /// 母题 Chain#5；白亮巨影张口一合，黑压压的腹影罩向人多的地界，被口风卷到的人先觉一阵闷热。
    /// </summary>
    public sealed class PxTechMangtunZhangkou : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-mangtun_zhangkou", "蟒吞·张口", 204, 136, 102, 112, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 5, 6953,
            204f, 136f, 102f, 112f, 2.2f,
            0.42f, 60f, 0.65f, 0f, 10,
            new uint[] { PxColor.Hex("#FFD0BD"), PxColor.Hex("#FF9C79"), PxColor.Hex("#FF2800"), PxColor.Hex("#D02804"), PxColor.Hex("#921D05"), PxColor.Hex("#531104"), PxColor.Hex("#350D04"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD0BD"), PxColor.Hex("#FF8430"), PxColor.Hex("#FF2800"), PxColor.Hex("#DA2D07") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
