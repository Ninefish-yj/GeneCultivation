using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎龙降·坠影（tq_yanlongjiang_zhuiying）：sprite_122「炎龙降」的普攻起手。
    /// 母题 Projectile#5；一道赤红长影自高处垂落，快直砸向目标，龙身未至，先把地上影子烫得缩了一圈。
    /// </summary>
    public sealed class PxTechYanlongjiangZhuiying : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlongjiang_zhuiying", "炎龙降·坠影", 228, 150, 114, 124, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 5, 1078,
            228f, 150f, 114f, 124f, 1.6f,
            0.36f, 50f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FFE2D2"), PxColor.Hex("#FFB08F"), PxColor.Hex("#FF3410"), PxColor.Hex("#D0300F"), PxColor.Hex("#92220B"), PxColor.Hex("#531307"), PxColor.Hex("#350E06"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE2D2"), PxColor.Hex("#FF8A38"), PxColor.Hex("#FF3410"), PxColor.Hex("#DA330F") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
