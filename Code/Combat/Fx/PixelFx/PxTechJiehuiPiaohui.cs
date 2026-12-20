using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 劫灰·飘灰（tq_jiehui_piaohui）：sprite_123「劫灰」的普攻起手。
    /// 母题 Rain#3；灰白劫灰簌簌自天飘落，落在哪里便让哪里先老一步，草木触灰便微微发枯。
    /// </summary>
    public sealed class PxTechJiehuiPiaohui : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jiehui_piaohui", "劫灰·飘灰", 252, 166, 126, 138, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Rain, 3, 1196,
            252f, 166f, 126f, 138f, 1.8f,
            0.34f, 50f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#F9EEDE"), PxColor.Hex("#EDD1B1"), PxColor.Hex("#C99474"), PxColor.Hex("#AC6F51"), PxColor.Hex("#7D4833"), PxColor.Hex("#47281D"), PxColor.Hex("#2F1A12"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F9EEDE"), PxColor.Hex("#E4BA6A"), PxColor.Hex("#C99474"), PxColor.Hex("#BE6341") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
