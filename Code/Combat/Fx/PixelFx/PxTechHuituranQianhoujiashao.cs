using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 回燃·前后夹烧（tq_huituran_qianhoujiashao）：sprite_033「回燃」的终结技。
    /// 母题 Wave#1；前波未退后波已至，前后火浪夹着碾过，留在中间的无处可避。
    /// </summary>
    public sealed class PxTechHuituranQianhoujiashao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huituran_qianhoujiashao", "回燃·前后夹烧", 228, 150, 114, 124, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 1, 5523,
            228f, 150f, 114f, 124f, 3f,
            0.42f, 58f, 0.7f, 0f, 10,
            new uint[] { PxColor.Hex("#FFEACA"), PxColor.Hex("#FFD294"), PxColor.Hex("#FFA840"), PxColor.Hex("#D07C2E"), PxColor.Hex("#92501E"), PxColor.Hex("#532D12"), PxColor.Hex("#351C0C"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEACA"), PxColor.Hex("#FFC450"), PxColor.Hex("#FFA840"), PxColor.Hex("#DA6D27") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
