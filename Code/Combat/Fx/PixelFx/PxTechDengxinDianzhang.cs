using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灯芯·点掌（tq_dengxin_dianzhang）：sprite_010「灯芯」的普攻起手。
    /// 母题 Projectile#1；掌心拢起一豆不晃的灯火，随手弹向身前，微光贴着衣角掠过，替人挡下一点寒意。
    /// </summary>
    public sealed class PxTechDengxinDianzhang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dengxin_dianzhang", "灯芯·点掌", 180, 124, 90, 102, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 1, 2375,
            180f, 124f, 90f, 102f, 1.6f,
            0.38f, 36f, 0.45f, 0f, 4,
            new uint[] { PxColor.Hex("#FFEFCC"), PxColor.Hex("#FFDD98"), PxColor.Hex("#FFC24A"), PxColor.Hex("#D08E35"), PxColor.Hex("#925B22"), PxColor.Hex("#533214"), PxColor.Hex("#351F0D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEFCC"), PxColor.Hex("#FFD155"), PxColor.Hex("#FFC24A"), PxColor.Hex("#DA7A2C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
