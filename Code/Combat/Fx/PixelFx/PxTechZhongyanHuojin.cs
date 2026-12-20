using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 终炎·火尽（tq_zhongyan_huojin）：sprite_134「终炎」的终结技。
    /// 母题 Corona#3；余白在天顶凝成一刹白闪，所有火焰同时安静下来，一闪之后，火路已走到尽头。
    /// </summary>
    public sealed class PxTechZhongyanHuojin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhongyan_huojin", "终炎·火尽", 252, 166, 126, 138, 3.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Corona, 3, 2744,
            252f, 166f, 126f, 138f, 3.2f,
            0.44f, 57.018f, 1f, 0f, 14,
            new uint[] { PxColor.Hex("#FFFAEB"), PxColor.Hex("#FFF2D5"), PxColor.Hex("#FFF6E0"), PxColor.Hex("#D0B098"), PxColor.Hex("#92705E"), PxColor.Hex("#533E35"), PxColor.Hex("#35251F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFFAEB"), PxColor.Hex("#FFEBA0"), PxColor.Hex("#FFF6E0"), PxColor.Hex("#DA9477") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
