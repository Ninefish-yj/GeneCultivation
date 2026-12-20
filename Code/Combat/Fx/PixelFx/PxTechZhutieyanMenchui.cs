using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 铸铁焰·闷锤（tq_zhutieyan_menchui）：sprite_098「铸铁焰」的普攻起手。
    /// 母题 Thrust#3；压到发黑的实心焰一掌闷击出去，落下去没有火光，只一声闷响把对方钉在原地。
    /// </summary>
    public sealed class PxTechZhutieyanMenchui : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhutieyan_menchui", "铸铁焰·闷锤", 204, 136, 102, 112, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Thrust, 3, 5872,
            204f, 136f, 102f, 112f, 1.8f,
            0.4f, 46f, 0.55f, 0f, 6,
            new uint[] { PxColor.Hex("#FFD4BF"), PxColor.Hex("#FFA57D"), PxColor.Hex("#FF3E0A"), PxColor.Hex("#D0370B"), PxColor.Hex("#922609"), PxColor.Hex("#531506"), PxColor.Hex("#350F06"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD4BF"), PxColor.Hex("#FF8F35"), PxColor.Hex("#FF3E0A"), PxColor.Hex("#DA380C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
