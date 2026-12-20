using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 狱火·慑神（tq_yuhuo_zhenshe）：sprite_020「狱火」的变化技。
    /// 母题 Mark#2；狱气翻涌逼到近前，对手心神一慑，动作滞在当场，一时竟忘了抬手招架，只来得及退半步。
    /// </summary>
    public sealed class PxTechYuhuoZhenshe : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yuhuo_zhenshe", "狱火·慑神", 204, 136, 102, 112, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 2, 3704,
            204f, 136f, 102f, 112f, 2.2f,
            0.4f, 36f, 0.4f, 0f, 5,
            new uint[] { PxColor.Hex("#FFDACF"), PxColor.Hex("#FFB19F"), PxColor.Hex("#FF5B59"), PxColor.Hex("#D04A40"), PxColor.Hex("#923229"), PxColor.Hex("#531C18"), PxColor.Hex("#35130F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDACF"), PxColor.Hex("#FF9E5C"), PxColor.Hex("#FF5B59"), PxColor.Hex("#DA4634") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
