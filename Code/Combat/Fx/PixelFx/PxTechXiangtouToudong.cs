using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 香头·透洞（tq_xiangtou_toudong）：sprite_055「香头」的特征技。
    /// 母题 Mark#2；香头暗烫的痕迹锁住衣料，由一点往里烧透，等对方察觉，已经晚了半寸。
    /// </summary>
    public sealed class PxTechXiangtouToudong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xiangtou_toudong", "香头·透洞", 180, 124, 90, 102, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 2, 8336,
            180f, 124f, 90f, 102f, 2.6f,
            0.42f, 50f, 0.55f, 0f, 5,
            new uint[] { PxColor.Hex("#FBE7CE"), PxColor.Hex("#F7CC9E"), PxColor.Hex("#EC9A58"), PxColor.Hex("#C3733E"), PxColor.Hex("#8B4B28"), PxColor.Hex("#4E2A17"), PxColor.Hex("#331A0F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FBE7CE"), PxColor.Hex("#F6BD5C"), PxColor.Hex("#EC9A58"), PxColor.Hex("#D06633") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
