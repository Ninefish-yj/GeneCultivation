using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 豆焰·弹皮（tq_douyan_tanpi）：sprite_025「豆焰」的普攻起手。
    /// 母题 Projectile#0；一星豆大的焰粘在指腹弹出，只烫一点皮，它不挑地方，沾什么烧什么，落上就不立刻灭。
    /// </summary>
    public sealed class PxTechDouyanTanpi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-douyan_tanpi", "豆焰·弹皮", 228, 150, 114, 124, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 0, 4288,
            228f, 150f, 114f, 124f, 1.5f,
            0.36f, 34f, 0.45f, 0f, 4,
            new uint[] { PxColor.Hex("#FFEDCC"), PxColor.Hex("#FFD899"), PxColor.Hex("#FFB84D"), PxColor.Hex("#D08737"), PxColor.Hex("#925724"), PxColor.Hex("#533015"), PxColor.Hex("#351E0E"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEDCC"), PxColor.Hex("#FFCC56"), PxColor.Hex("#FFB84D"), PxColor.Hex("#DA752E") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p)
        {
            _fx.Draw(p);
            // 贴地暗过渡：全程一小圈暖灰焦迹，微增中位密度（不改主弹道画法）
            p.Ellipse(0f, 0.6f, _fx.Radius * 0.28f, _fx.Radius * 0.16f, _fx.Pal[5], 0.7f);
        }
    }
}
