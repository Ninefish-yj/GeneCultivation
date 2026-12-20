using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙鳞·鳞铺（tq_longlin_linpu）：sprite_118「龙鳞」的特征技。
    /// 母题 Shield#1；皮肉下赤鳞一层层铺到半身，硬过铁片，火打在鳞上只留白痕，鳞缝里仍透着一线红热。
    /// </summary>
    public sealed class PxTechLonglinLinpu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longlin_linpu", "龙鳞·鳞铺", 228, 150, 114, 124, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 1, 8553,
            228f, 150f, 114f, 124f, 3f,
            0.34f, 50f, 0.55f, 0f, 8,
            new uint[] { PxColor.Hex("#FFE3C8"), PxColor.Hex("#FFC491"), PxColor.Hex("#FF883A"), PxColor.Hex("#D0672A"), PxColor.Hex("#92441C"), PxColor.Hex("#532611"), PxColor.Hex("#35180B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE3C8"), PxColor.Hex("#FFB44D"), PxColor.Hex("#FF883A"), PxColor.Hex("#DA5D24") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
