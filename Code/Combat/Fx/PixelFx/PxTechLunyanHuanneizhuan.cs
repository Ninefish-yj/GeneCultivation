using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 轮焰·环内转（tq_lunyan_huanneizhuan）：sprite_036「轮焰」的特征技。
    /// 母题 Vortex#2；轮在圈里转，圈跟着轮收，轨道上的火一层层压向同一个方向。
    /// </summary>
    public sealed class PxTechLunyanHuanneizhuan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-lunyan_huanneizhuan", "轮焰·环内转", 228, 150, 114, 124, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Vortex, 2, 5820,
            228f, 150f, 114f, 124f, 2.8f,
            0.4f, 59.487f, 0.65f, 0f, 10,
            new uint[] { PxColor.Hex("#FFE7D1"), PxColor.Hex("#FFBE8C"), PxColor.Hex("#FF5C08"), PxColor.Hex("#D04A09"), PxColor.Hex("#923208"), PxColor.Hex("#531C06"), PxColor.Hex("#351305"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE7D1"), PxColor.Hex("#FF9E34"), PxColor.Hex("#FF5C08"), PxColor.Hex("#DA470B") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
