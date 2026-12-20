using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燃肤·渗油（tq_ranfu_shenyou）：sprite_099「燃肤」的特征技。
    /// 母题 Burst#2；皮肤表面渗出一层薄油样的热气，向外一蓬爆散，沾着的地方灭得掉，却总留着焦味。
    /// </summary>
    public sealed class PxTechRanfuShenyou : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-ranfu_shenyou", "燃肤·渗油", 204, 136, 102, 112, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 2, 6092,
            204f, 136f, 102f, 112f, 2.4f,
            0.42f, 40f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFE4CC"), PxColor.Hex("#FFC598"), PxColor.Hex("#FF8A4A"), PxColor.Hex("#D06935"), PxColor.Hex("#924422"), PxColor.Hex("#532614"), PxColor.Hex("#35180D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE4CC"), PxColor.Hex("#FFB555"), PxColor.Hex("#FF8A4A"), PxColor.Hex("#DA5E2C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
