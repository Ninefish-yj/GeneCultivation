using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰翅·掠跃（tq_yanchi_reyue）：sprite_114「焰翅」的特征技。
    /// 母题 Dash#4；赤羽连成焰翅张开，借一股热风把人托着掠出老远，翅尖火光一闪，落在十丈之外的位置。
    /// </summary>
    public sealed class PxTechYanchiReyue : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanchi_reyue", "焰翅·掠跃", 228, 150, 114, 124, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Dash, 4, 8052,
            228f, 150f, 114f, 124f, 2.2f,
            0.34f, 48f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFE1C4"), PxColor.Hex("#FFBF88"), PxColor.Hex("#FF7C24"), PxColor.Hex("#D05F1C"), PxColor.Hex("#923F13"), PxColor.Hex("#53230C"), PxColor.Hex("#351709"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE1C4"), PxColor.Hex("#FFAE42"), PxColor.Hex("#FF7C24"), PxColor.Hex("#DA5719") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
