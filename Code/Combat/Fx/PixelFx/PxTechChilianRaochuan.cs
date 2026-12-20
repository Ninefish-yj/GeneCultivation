using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 赤练·绕缠（tq_chilian_raochuan）：sprite_103「赤练」的特征技。
    /// 母题 Chain#2；赤练蹿出去后在人身上绕了两圈，一圈扣住肩臂一圈缠到腰侧，烫得皮肉不敢随便挣。
    /// </summary>
    public sealed class PxTechChilianRaochuan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chilian_raochuan", "赤练·绕缠", 204, 136, 102, 112, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 2, 6601,
            204f, 136f, 102f, 112f, 2.8f,
            0.42f, 48f, 0.55f, 0f, 8,
            new uint[] { PxColor.Hex("#FFDCC3"), PxColor.Hex("#FFB686"), PxColor.Hex("#FF6620"), PxColor.Hex("#D05119"), PxColor.Hex("#923612"), PxColor.Hex("#531E0B"), PxColor.Hex("#351408"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDCC3"), PxColor.Hex("#FFA340"), PxColor.Hex("#FF6620"), PxColor.Hex("#DA4C17") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
