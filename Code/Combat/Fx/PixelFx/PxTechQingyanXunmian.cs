using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 轻烟·熏面（tq_qingyan_xunmian）：sprite_078「轻烟」的特征技。
    /// 母题 Mark#4；轻烟缠到眼前不散，呛得人红了眼眶，退上两步，这缕烟也就随风散了。
    /// </summary>
    public sealed class PxTechQingyanXunmian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-qingyan_xunmian", "轻烟·熏面", 180, 124, 90, 102, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 4, 3349,
            180f, 124f, 90f, 102f, 2.4f,
            0.38f, 42f, 0.45f, 0f, 5,
            new uint[] { PxColor.Hex("#EEE3D1"), PxColor.Hex("#DAC4A3"), PxColor.Hex("#A88866"), PxColor.Hex("#966747"), PxColor.Hex("#70442E"), PxColor.Hex("#3F261A"), PxColor.Hex("#2B1811"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#EEE3D1"), PxColor.Hex("#D4B463"), PxColor.Hex("#A88866"), PxColor.Hex("#AE5D3A") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
