using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰胚·聚烬（tq_yanpei_jujin）：sprite_126「焰胚」的特征技。
    /// 母题 Heal#0；焰胚散出暖光聚拢周身，受伤之处像烧出一点新肉，气色比旁人更暖，伤口收得也快。
    /// </summary>
    public sealed class PxTechYanpeiJujin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanpei_jujin", "焰胚·聚烬", 252, 166, 126, 138, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Heal, 0, 1632,
            252f, 166f, 126f, 138f, 2.2f,
            0.38f, 46f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FFF5DD"), PxColor.Hex("#FFE9BC"), PxColor.Hex("#FFE0A0"), PxColor.Hex("#D0A16E"), PxColor.Hex("#926745"), PxColor.Hex("#533927"), PxColor.Hex("#352318"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF5DD"), PxColor.Hex("#FFE080"), PxColor.Hex("#FFE0A0"), PxColor.Hex("#DA8957") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
