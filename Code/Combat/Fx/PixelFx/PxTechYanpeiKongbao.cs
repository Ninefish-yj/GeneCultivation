using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰胚·空爆（tq_yanpei_kongbao）：sprite_126「焰胚」的终结技。
    /// 母题 Burst#1；焰胚向外一鼓，半空爆出一小撮金黄星火，亮得干净，也就只够这一爆的光景。
    /// </summary>
    public sealed class PxTechYanpeiKongbao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanpei_kongbao", "焰胚·空爆", 252, 166, 126, 138, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 1, 1678,
            252f, 166f, 126f, 138f, 2.4f,
            0.46f, 46f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FFF8E5"), PxColor.Hex("#FFF0CD"), PxColor.Hex("#FFF0C8"), PxColor.Hex("#D0AC88"), PxColor.Hex("#926D55"), PxColor.Hex("#533D30"), PxColor.Hex("#35251C"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF8E5"), PxColor.Hex("#FFE894"), PxColor.Hex("#FFF0C8"), PxColor.Hex("#DA916B") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
