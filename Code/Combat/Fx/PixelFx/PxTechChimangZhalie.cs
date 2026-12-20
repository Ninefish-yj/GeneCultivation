using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炽蟒·炸裂（tq_chimang_zhalie）：sprite_105「炽蟒」的特征技。
    /// 母题 Vortex#0；炽蟒浑身转白，走过之处空气接连炸裂，一道火龙卷贴着地面翻卷而过，沿路寸草不留。
    /// </summary>
    public sealed class PxTechChimangZhalie : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chimang_zhalie", "炽蟒·炸裂", 204, 136, 102, 112, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Vortex, 0, 6872,
            204f, 136f, 102f, 112f, 3f,
            0.44f, 53.333f, 0.6f, 0f, 10,
            new uint[] { PxColor.Hex("#FFD6C0"), PxColor.Hex("#FFA97F"), PxColor.Hex("#FF4610"), PxColor.Hex("#D03C0F"), PxColor.Hex("#92290B"), PxColor.Hex("#531707"), PxColor.Hex("#351006"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD6C0"), PxColor.Hex("#FF9338"), PxColor.Hex("#FF4610"), PxColor.Hex("#DA3C0F") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
