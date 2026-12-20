using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎牢·锁链（tq_yanlao_suolian）：sprite_022「炎牢」的变化技。
    /// 母题 Wall#1；火链自墙间探出缠住困者四肢，把人钉在牢心，灼意顺着链身一路燎上，挣动只会缠得更紧。
    /// </summary>
    public sealed class PxTechYanlaoSuolian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlao_suolian", "炎牢·锁链", 204, 136, 102, 112, 2.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wall, 1, 4009,
            204f, 136f, 102f, 112f, 2.5f,
            0.4f, 46f, 0.5f, 0f, 7,
            new uint[] { PxColor.Hex("#FFE4C3"), PxColor.Hex("#FFC586"), PxColor.Hex("#FF8A20"), PxColor.Hex("#D06919"), PxColor.Hex("#924412"), PxColor.Hex("#53260B"), PxColor.Hex("#351808"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE4C3"), PxColor.Hex("#FFB540"), PxColor.Hex("#FF8A20"), PxColor.Hex("#DA5E17") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
