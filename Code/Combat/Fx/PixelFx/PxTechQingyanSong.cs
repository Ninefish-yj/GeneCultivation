using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 轻烟·送烟（tq_qingyan_song）：sprite_078「轻烟」的普攻起手。
    /// 母题 Chain#1；掌心冒出一缕灰白烟，贴着地皮游过去，迎面便是一股呛人的酸。
    /// </summary>
    public sealed class PxTechQingyanSong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-qingyan_song", "轻烟·送烟", 180, 124, 90, 102, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 1, 3251,
            180f, 124f, 90f, 102f, 1.5f,
            0.34f, 44f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#EEE3D1"), PxColor.Hex("#DAC4A3"), PxColor.Hex("#A88866"), PxColor.Hex("#966747"), PxColor.Hex("#70442E"), PxColor.Hex("#3F261A"), PxColor.Hex("#2B1811"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#EEE3D1"), PxColor.Hex("#D4B463"), PxColor.Hex("#A88866"), PxColor.Hex("#AE5D3A") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
