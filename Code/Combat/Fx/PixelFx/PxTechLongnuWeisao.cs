using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙怒·尾扫（tq_longnu_weisao）：sprite_121「龙怒」的普攻起手。
    /// 母题 Slash#5；鳞片倒竖，侧身一记回旋扫出，鳞锋夹着热浪撩近身侧，像被龙尾狠狠抽了一记。
    /// </summary>
    public sealed class PxTechLongnuWeisao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longnu_weisao", "龙怒·尾扫", 228, 150, 114, 124, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Slash, 5, 8853,
            228f, 150f, 114f, 124f, 1.6f,
            0.34f, 50f, 0.55f, 0f, 5,
            new uint[] { PxColor.Hex("#FFE4D2"), PxColor.Hex("#FFB690"), PxColor.Hex("#FF4614"), PxColor.Hex("#D03C11"), PxColor.Hex("#92290D"), PxColor.Hex("#531708"), PxColor.Hex("#351007"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE4D2"), PxColor.Hex("#FF933A"), PxColor.Hex("#FF4614"), PxColor.Hex("#DA3C11") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
