using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 闷炭·热浪（tq_mentan_relang）：sprite_066「闷炭」的特征技。
    /// 母题 Beam#4；炉盖掀开一条缝，热浪裹着火星成洪流粗束扑出，憋了一时的热全在这一口。
    /// </summary>
    public sealed class PxTechMentanRelang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-mentan_relang", "闷炭·热浪", 180, 124, 90, 102, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Beam, 4, 1707,
            180f, 124f, 90f, 102f, 3f,
            0.42f, 58f, 0.7f, 0f, 10,
            new uint[] { PxColor.Hex("#FAE4C9"), PxColor.Hex("#F4C593"), PxColor.Hex("#E58A3E"), PxColor.Hex("#BF692D"), PxColor.Hex("#88441E"), PxColor.Hex("#4D2612"), PxColor.Hex("#32180C"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAE4C9"), PxColor.Hex("#F2B54F"), PxColor.Hex("#E58A3E"), PxColor.Hex("#CC5E26") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
