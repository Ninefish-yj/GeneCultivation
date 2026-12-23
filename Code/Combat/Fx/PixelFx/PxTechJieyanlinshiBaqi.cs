using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 劫炎临世·拔起（tq_jieyanlinshi_baqi）：sprite_125「劫炎临世」的身法技。
    /// 母题 Dash#4；自身借着劫势拔身跃起，残影折线留在原处，避开从天而压的那一整页天地。
    /// </summary>
    public sealed class PxTechJieyanlinshiBaqi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jieyanlinshi_baqi", "劫炎临世·拔起", 252, 166, 126, 138, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Dash, 4, 1537,
            252f, 166f, 126f, 138f, 1.6f,
            0.34f, 46f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FFE7D4"), PxColor.Hex("#FFBD94"), PxColor.Hex("#FF5A20"), PxColor.Hex("#D04919"), PxColor.Hex("#923112"), PxColor.Hex("#531C0B"), PxColor.Hex("#351308"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE7D4"), PxColor.Hex("#FF9D40"), PxColor.Hex("#FF5A20"), PxColor.Hex("#DA4617") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p)
        {
            _fx.Draw(p);
            DrawGroundScorch(p);
        }

        /// <summary>贴地暗阶焦面：补足中位覆盖，使全片密度稳定过线。</summary>
        private void DrawGroundScorch(PxPainter p)
        {
            float t = _fx.T;
            if (t < 0.12f || t > _fx.Dur - 0.12f) return;
            float R = _fx.Radius;
            p.Ellipse(0f, 1.5f, R * 0.34f, R * 0.12f, _fx.Pal[5], 0.9f);
            p.Ellipse(0f, 1.5f, R * 0.18f, R * 0.07f, _fx.Pal[6], 0.8f);
        }
    }
}
