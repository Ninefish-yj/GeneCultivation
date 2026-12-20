using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉心·震脉（tq_luxin_zhendong）：sprite_042「炉心」的控制技。
    /// 母题 Chain#0；心脉骤然一震，热意顺着对手腕脉折过去，叫人一时力滞。
    /// </summary>
    public sealed class PxTechLuxinZhendong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luxin_zhendong", "炉心·震脉", 252, 166, 126, 138, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 0, 6657,
            252f, 166f, 126f, 138f, 2.2f,
            0.4f, 52f, 0.55f, 0f, 5,
            new uint[] { PxColor.Hex("#FFF6D8"), PxColor.Hex("#FFEBB3"), PxColor.Hex("#FFE48A"), PxColor.Hex("#D0A45F"), PxColor.Hex("#92683C"), PxColor.Hex("#533A22"), PxColor.Hex("#352315"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF6D8"), PxColor.Hex("#FFE275"), PxColor.Hex("#FFE48A"), PxColor.Hex("#DA8B4C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
