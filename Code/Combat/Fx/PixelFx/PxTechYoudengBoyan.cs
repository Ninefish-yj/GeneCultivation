using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 油灯·拨焰（tq_youdeng_boyan）：sprite_072「油灯」的普攻起手。
    /// 母题 Beam#0；灯芯被拨得一跳，挑出一撮短焰撩向对面，焰头一晃便收了回去。
    /// </summary>
    public sealed class PxTechYoudengBoyan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-youdeng_boyan", "油灯·拨焰", 180, 124, 90, 102, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Beam, 0, 2503,
            180f, 124f, 90f, 102f, 1.5f,
            0.34f, 44f, 0.35f, 0f, 4,
            new uint[] { PxColor.Hex("#FCECCE"), PxColor.Hex("#FAD79E"), PxColor.Hex("#F2B458"), PxColor.Hex("#C7843E"), PxColor.Hex("#8D5528"), PxColor.Hex("#502F17"), PxColor.Hex("#341E0F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCECCE"), PxColor.Hex("#F8CA5C"), PxColor.Hex("#F2B458"), PxColor.Hex("#D37333") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
