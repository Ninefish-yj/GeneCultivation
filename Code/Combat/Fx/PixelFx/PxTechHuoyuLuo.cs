using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火雨·落雨（tq_huoyu_luo）：sprite_083「火雨」的普攻起手。
    /// 母题 Rain#0；大片火星扬上天空再纷纷落下，红点子砸在檐上噼啪作响，躲开一处也躲不开满空。
    /// </summary>
    public sealed class PxTechHuoyuLuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huoyu_luo", "火雨·落雨", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Rain, 0, 3945,
            180f, 124f, 90f, 102f, 1.8f,
            0.36f, 56f, 0.7f, 0f, 10,
            new uint[] { PxColor.Hex("#FCE7C8"), PxColor.Hex("#F9CC8F"), PxColor.Hex("#F09A36"), PxColor.Hex("#C67328"), PxColor.Hex("#8C4B1A"), PxColor.Hex("#4F2A10"), PxColor.Hex("#341A0B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCE7C8"), PxColor.Hex("#F8BD4B"), PxColor.Hex("#F09A36"), PxColor.Hex("#D26622") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
