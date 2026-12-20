using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 蟒吞·腹笼（tq_mangtun_fulong）：sprite_106「蟒吞」的特征技。
    /// 母题 Cage#4；整片地界被吞进腹里，四周火墙收拢成笼，热在里头闷着不散，被困的人只觉得呼吸发烫。
    /// </summary>
    public sealed class PxTechMangtunFulong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-mangtun_fulong", "蟒吞·腹笼", 204, 136, 102, 112, 3.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 4, 7015,
            204f, 136f, 102f, 112f, 3.2f,
            0.46f, 62f, 0.6f, 0f, 12,
            new uint[] { PxColor.Hex("#FFD3BE"), PxColor.Hex("#FFA27B"), PxColor.Hex("#FF3606"), PxColor.Hex("#D03108"), PxColor.Hex("#922307"), PxColor.Hex("#531405"), PxColor.Hex("#350E05"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD3BE"), PxColor.Hex("#FF8B33"), PxColor.Hex("#FF3606"), PxColor.Hex("#DA340A") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
