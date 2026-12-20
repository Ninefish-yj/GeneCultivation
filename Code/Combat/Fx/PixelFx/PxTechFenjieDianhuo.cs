using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚界·点火（tq_fenjie_dianhuo）：sprite_131「焚界」的普攻起手。
    /// 母题 Beam#0；抬手一指，一线火意落进前方地界，所点之处先亮起一点烧起来的许可。
    /// </summary>
    public sealed class PxTechFenjieDianhuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenjie_dianhuo", "焚界·点火", 252, 166, 126, 138, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Beam, 0, 2236,
            252f, 166f, 126f, 138f, 1.6f,
            0.36f, 52f, 0.4f, 0f, 5,
            new uint[] { PxColor.Hex("#FFE9D4"), PxColor.Hex("#FFC494"), PxColor.Hex("#FF6E20"), PxColor.Hex("#D05619"), PxColor.Hex("#923912"), PxColor.Hex("#53200B"), PxColor.Hex("#351508"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE9D4"), PxColor.Hex("#FFA740"), PxColor.Hex("#FF6E20"), PxColor.Hex("#DA5017") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
