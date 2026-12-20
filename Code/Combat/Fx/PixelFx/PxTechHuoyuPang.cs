using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火雨·滂落（tq_huoyu_pang）：sprite_083「火雨」的特征技。
    /// 母题 Rain#4；火屑密得连成一场雨，铺头盖面往下压，三五丈内无处不沾着红点。
    /// </summary>
    public sealed class PxTechHuoyuPang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huoyu_pang", "火雨·滂落", 180, 124, 90, 102, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Rain, 4, 4001,
            180f, 124f, 90f, 102f, 3f,
            0.42f, 60f, 0.8f, 0f, 12,
            new uint[] { PxColor.Hex("#FCE7C8"), PxColor.Hex("#F9CC8F"), PxColor.Hex("#F09A36"), PxColor.Hex("#C67328"), PxColor.Hex("#8C4B1A"), PxColor.Hex("#4F2A10"), PxColor.Hex("#341A0B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCE7C8"), PxColor.Hex("#F8BD4B"), PxColor.Hex("#F09A36"), PxColor.Hex("#D26622") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
