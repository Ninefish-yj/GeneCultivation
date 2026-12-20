using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚圈·圈闭焚尽（tq_fenquan_quanbifenjin）：sprite_035「焚圈」的终结技。
    /// 母题 Corona#2；火圈缓缓合拢到极处，浮环一亮，圈内余波才真正落下。
    /// </summary>
    public sealed class PxTechFenquanQuanbifenjin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenquan_quanbifenjin", "焚圈·圈闭焚尽", 228, 150, 114, 124, 3.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Corona, 2, 5736,
            228f, 150f, 114f, 124f, 3.2f,
            0.44f, 50.877f, 0.8f, 0f, 11,
            new uint[] { PxColor.Hex("#FFE3C5"), PxColor.Hex("#FFC489"), PxColor.Hex("#FF8828"), PxColor.Hex("#D0671E"), PxColor.Hex("#924415"), PxColor.Hex("#53260D"), PxColor.Hex("#351809"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE3C5"), PxColor.Hex("#FFB444"), PxColor.Hex("#FF8828"), PxColor.Hex("#DA5D1B") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
