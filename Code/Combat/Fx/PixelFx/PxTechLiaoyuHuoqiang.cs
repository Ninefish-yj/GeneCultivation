using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燎宇·火墙（tq_liaoyu_huoqiang）：sprite_128「燎宇」的控制技。
    /// 母题 Cage#4；沿檐收拢一道火墙把敌手逼在屋角，热浪压得人抬步艰难，墙一去，风也跟着散。
    /// </summary>
    public sealed class PxTechLiaoyuHuoqiang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-liaoyu_huoqiang", "燎宇·火墙", 252, 166, 126, 138, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 4, 1875,
            252f, 166f, 126f, 138f, 2.4f,
            0.42f, 52f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FCEAC8"), PxColor.Hex("#F9D290"), PxColor.Hex("#F0A838"), PxColor.Hex("#C67C29"), PxColor.Hex("#8C501B"), PxColor.Hex("#4F2D10"), PxColor.Hex("#341C0B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCEAC8"), PxColor.Hex("#F8C44C"), PxColor.Hex("#F0A838"), PxColor.Hex("#D26D23") },
            2, false);

        private float _t;

        public void Update(float dt) { _t += dt; _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p)
        {
            _fx.Draw(p);
            // 收尾贴地残火：母题尾段淡出后，末段补一层暗阶余烬，避免尾帧全空
            if (_t < Meta.Duration - 0.28f) return;
            p.Ellipse(0f, 1.6f, 10f, 2.2f, _fx.Pal[5], 1f);
            p.Ellipse(-3f, 1.2f, 4.5f, 1.4f, _fx.Pal[6], 1f);
            p.Ellipse(4f, 1.4f, 4f, 1.3f, _fx.Pal[6], 1f);
            p.Dot(-6f, -1.6f, _fx.Spark[2], 1f);
            p.Dot(6f, -2.2f, _fx.Spark[2], 1f);
        }
    }
}
