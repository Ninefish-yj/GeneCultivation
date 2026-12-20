using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 赤练·甩鞭（tq_chilian_shuaibian）：sprite_103「赤练」的普攻起手。
    /// 母题 Chain#4；红纹从肩头甩出像一条活绳，半空里一抖，赤练似的鞭影扫向对方身前，烫出一道红痕。
    /// </summary>
    public sealed class PxTechChilianShuaibian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chilian_shuaibian", "赤练·甩鞭", 204, 136, 102, 112, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 4, 6512,
            204f, 136f, 102f, 112f, 1.8f,
            0.38f, 42f, 0.55f, 10f, 6,
            new uint[] { PxColor.Hex("#FFDAC0"), PxColor.Hex("#FFB180"), PxColor.Hex("#FF5A12"), PxColor.Hex("#D04910"), PxColor.Hex("#92310C"), PxColor.Hex("#531C08"), PxColor.Hex("#351307"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDAC0"), PxColor.Hex("#FF9D39"), PxColor.Hex("#FF5A12"), PxColor.Hex("#DA4610") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
