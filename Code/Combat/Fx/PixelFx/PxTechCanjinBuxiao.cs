using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 残烬·余印（tq_canjin_buxiao）：sprite_012「残烬」的特征技。
    /// 母题 Mark#3；余烬按进皮肉成一枚暗红烙印，痕里残温不散，此后每一次牵动，都顺着旧伤再灼一遍。
    /// </summary>
    public sealed class PxTechCanjinBuxiao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-canjin_buxiao", "残烬·余印", 180, 124, 90, 102, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 3, 2675,
            180f, 124f, 90f, 102f, 2.2f,
            0.4f, 34f, 0.4f, 0f, 4,
            new uint[] { PxColor.Hex("#F4DDCA"), PxColor.Hex("#E8B895"), PxColor.Hex("#C86A44"), PxColor.Hex("#AB5431"), PxColor.Hex("#7C3820"), PxColor.Hex("#471F13"), PxColor.Hex("#2F150D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F4DDCA"), PxColor.Hex("#E4A552"), PxColor.Hex("#C86A44"), PxColor.Hex("#BE4E29") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
