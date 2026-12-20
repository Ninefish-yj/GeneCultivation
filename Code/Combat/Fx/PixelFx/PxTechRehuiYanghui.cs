using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 热灰·扬灰（tq_rehui_yanghui）：sprite_062「热灰」的普攻起手。
    /// 母题 Wave#0；扬一把尚有余温的热灰罩向对方，灰浪兜头扑下，那人咳着往后退了半步。
    /// </summary>
    public sealed class PxTechRehuiYanghui : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-rehui_yanghui", "热灰·扬灰", 180, 124, 90, 102, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 0, 1174,
            180f, 124f, 90f, 102f, 1.6f,
            0.34f, 50f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#F1E4D0"), PxColor.Hex("#E2C6A2"), PxColor.Hex("#B98B62"), PxColor.Hex("#A26945"), PxColor.Hex("#76452C"), PxColor.Hex("#432619"), PxColor.Hex("#2D1910"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F1E4D0"), PxColor.Hex("#DCB661"), PxColor.Hex("#B98B62"), PxColor.Hex("#B65E38") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
