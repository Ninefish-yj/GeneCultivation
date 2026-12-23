using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰胚·缠胚（tq_yanpei_chanpei）：sprite_126「焰胚」的控制技。
    /// 母题 Chain#0；细火折线缠上敌手，牵绊间令其动作迟缓，焰胚尚小，拖得一时便拖不住第二时。
    /// </summary>
    public sealed class PxTechYanpeiChanpei : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanpei_chanpei", "焰胚·缠胚", 252, 166, 126, 138, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 0, 1659,
            252f, 166f, 126f, 138f, 2.2f,
            0.4f, 46f, 0.55f, 0f, 6,
            new uint[] { PxColor.Hex("#FDF2D8"), PxColor.Hex("#FBE3B2"), PxColor.Hex("#F5D088"), PxColor.Hex("#C9975E"), PxColor.Hex("#8E603B"), PxColor.Hex("#503622"), PxColor.Hex("#342115"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FDF2D8"), PxColor.Hex("#FAD874"), PxColor.Hex("#F5D088"), PxColor.Hex("#D4814B") },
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
