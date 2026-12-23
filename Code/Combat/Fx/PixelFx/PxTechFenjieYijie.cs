using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚界·移界（tq_fenjie_yijie）：sprite_131「焚界」的身法技。
    /// 母题 Dash#3；借火界掩身，一步在火幕之间换了位置，焰光一闪，人已落在另一头。
    /// </summary>
    public sealed class PxTechFenjieYijie : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenjie_yijie", "焚界·移界", 252, 166, 126, 138, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Dash, 3, 2280,
            252f, 166f, 126f, 138f, 1.6f,
            0.32f, 41f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FFEED9"), PxColor.Hex("#FFD3A3"), PxColor.Hex("#FF9A4C"), PxColor.Hex("#D07336"), PxColor.Hex("#924B23"), PxColor.Hex("#532A15"), PxColor.Hex("#351A0E"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEED9"), PxColor.Hex("#FFBD56"), PxColor.Hex("#FF9A4C"), PxColor.Hex("#DA662D") },
            1, false);

        private float _t;

        public void Update(float dt) { _t += dt; _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p)
        {
            _fx.Draw(p);
            // 贴地暗床：全程压一层暖暗过渡，补足稀疏身法段的中位密度
            p.Ellipse(0f, 1.6f, 14f, 3.0f, _fx.Pal[5], 1f);
            p.Ellipse(0f, 1.3f, 7.5f, 1.7f, _fx.Pal[6], 1f);
        }
    }
}
