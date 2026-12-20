using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚界·封界（tq_fenjie_fengjie）：sprite_131「焚界」的控制技。
    /// 母题 Cage#0；火界收拢成牢笼般的四边火墙，封死窜逃的方向，困在界内的人只觉四面皆火。
    /// </summary>
    public sealed class PxTechFenjieFengjie : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenjie_fengjie", "焚界·封界", 252, 166, 126, 138, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 0, 2272,
            252f, 166f, 126f, 138f, 2.4f,
            0.4f, 56f, 0.5f, 0f, 4,
            new uint[] { PxColor.Hex("#FFE7D1"), PxColor.Hex("#FFBE8E"), PxColor.Hex("#FF5E0E"), PxColor.Hex("#D04C0D"), PxColor.Hex("#92330A"), PxColor.Hex("#531C07"), PxColor.Hex("#351306"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE7D1"), PxColor.Hex("#FF9F37"), PxColor.Hex("#FF5E0E"), PxColor.Hex("#DA480E") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
