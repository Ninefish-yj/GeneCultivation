using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灶心·拍出（tq_zaoxin_paichu）：sprite_069「灶心」的特征技。
    /// 母题 Burst#3；掌心红炭拍出后双响爆开，热势一圈荡开，够逼开一人，也就只能逼开这一人。
    /// </summary>
    public sealed class PxTechZaoxinPaichu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zaoxin_paichu", "灶心·拍出", 180, 124, 90, 102, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 3, 2139,
            180f, 124f, 90f, 102f, 2.4f,
            0.4f, 48f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FBE8CD"), PxColor.Hex("#F7CE9B"), PxColor.Hex("#EC9E52"), PxColor.Hex("#C3763A"), PxColor.Hex("#8B4C26"), PxColor.Hex("#4E2B16"), PxColor.Hex("#331B0E"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FBE8CD"), PxColor.Hex("#F6BF59"), PxColor.Hex("#EC9E52"), PxColor.Hex("#D06830") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
