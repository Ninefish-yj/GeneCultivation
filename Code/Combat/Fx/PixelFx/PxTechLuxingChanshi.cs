using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉星·缠滞（tq_luxing_chanshi）：sprite_038「炉星」的控制技。
    /// 母题 Chain#2；火星钻入后缠在腕上，热力一抽一扯，叫人手脚迟滞抬不起步。
    /// </summary>
    public sealed class PxTechLuxingChanshi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luxing_chanshi", "炉星·缠滞", 252, 166, 126, 138, 2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 2, 6135,
            252f, 166f, 126f, 138f, 2f,
            0.4f, 50f, 0.55f, 0f, 5,
            new uint[] { PxColor.Hex("#FFEFD3"), PxColor.Hex("#FFDDA8"), PxColor.Hex("#FFC270"), PxColor.Hex("#D08E4E"), PxColor.Hex("#925B32"), PxColor.Hex("#53321D"), PxColor.Hex("#351F12"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEFD3"), PxColor.Hex("#FFD168"), PxColor.Hex("#FFC270"), PxColor.Hex("#DA7A3F") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
