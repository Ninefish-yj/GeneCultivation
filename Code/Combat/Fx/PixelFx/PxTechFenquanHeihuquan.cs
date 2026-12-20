using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚圈·合围火圈（tq_fenquan_heihuquan）：sprite_035「焚圈」的特征技。
    /// 母题 Field#5；四面同时亮起一圈火，圈里的人这才发现脚下只剩一小块地。
    /// </summary>
    public sealed class PxTechFenquanHeihuquan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenquan_heihuquan", "焚圈·合围火圈", 228, 150, 114, 124, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 5, 5629,
            228f, 150f, 114f, 124f, 2.8f,
            0.38f, 60f, 0.6f, 0f, 10,
            new uint[] { PxColor.Hex("#FFDDBF"), PxColor.Hex("#FFB87D"), PxColor.Hex("#FF6A0A"), PxColor.Hex("#D0540B"), PxColor.Hex("#923809"), PxColor.Hex("#531F06"), PxColor.Hex("#351506"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDDBF"), PxColor.Hex("#FFA535"), PxColor.Hex("#FF6A0A"), PxColor.Hex("#DA4E0C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
