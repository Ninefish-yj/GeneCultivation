using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔河·陷涡（tq_ronghe_xuanwo）：sprite_018「熔河」的变化技。
    /// 母题 Vortex#3；河面旋出一个个缓涡，踩进去的人被热流裹住下盘，脚下越挣越沉，一时拔不出身来。
    /// </summary>
    public sealed class PxTechRongheXuanwo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-ronghe_xuanwo", "熔河·陷涡", 204, 136, 102, 112, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Vortex, 3, 3489,
            204f, 136f, 102f, 112f, 2.6f,
            0.42f, 46f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FFDBC5"), PxColor.Hex("#FFB389"), PxColor.Hex("#FF5E28"), PxColor.Hex("#D04C1E"), PxColor.Hex("#923315"), PxColor.Hex("#531C0D"), PxColor.Hex("#351309"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDBC5"), PxColor.Hex("#FF9F44"), PxColor.Hex("#FF5E28"), PxColor.Hex("#DA481B") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
