using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰河·滚轮（tq_yanhe_gunlun）：sprite_129「焰河」的特征技。
    /// 母题 Vortex#1；焰河在周身滚轮般流转，走遍四肢百骸，血在午后泛着暖金，伤口结痂总比旁人快。
    /// </summary>
    public sealed class PxTechYanheGunlun : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanhe_gunlun", "焰河·滚轮", 252, 166, 126, 138, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Vortex, 1, 1945,
            252f, 166f, 126f, 138f, 2.6f,
            0.38f, 54f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFE7C6"), PxColor.Hex("#FFCC8C"), PxColor.Hex("#FF9A2E"), PxColor.Hex("#D07322"), PxColor.Hex("#924B17"), PxColor.Hex("#532A0E"), PxColor.Hex("#351A0A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE7C6"), PxColor.Hex("#FFBD47"), PxColor.Hex("#FF9A2E"), PxColor.Hex("#DA661E") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
