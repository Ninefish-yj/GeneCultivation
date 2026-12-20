using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 淬火·迷雾（tq_cuihuo_maimu）：sprite_096「淬火」的变化技。
    /// 母题 Wall#2；蒸腾的汽雾漫开一小片，落在雾里的人脚步发迟，火星贴着地面不肯轻易散。
    /// </summary>
    public sealed class PxTechCuihuoMaimu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-cuihuo_maimu", "淬火·迷雾", 204, 136, 102, 112, 2.3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wall, 2, 5736,
            204f, 136f, 102f, 112f, 2.3f,
            0.44f, 42f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FAD6C0"), PxColor.Hex("#F5A97F"), PxColor.Hex("#E84610"), PxColor.Hex("#C13C0F"), PxColor.Hex("#89290B"), PxColor.Hex("#4E1707"), PxColor.Hex("#331006"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAD6C0"), PxColor.Hex("#F49338"), PxColor.Hex("#E84610"), PxColor.Hex("#CE3C0F") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
