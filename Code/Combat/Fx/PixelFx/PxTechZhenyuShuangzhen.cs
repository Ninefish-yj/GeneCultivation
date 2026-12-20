using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 振羽·双振（tq_zhenyu_shuangzhen）：sprite_112「振羽」的特征技。
    /// 母题 Wave#1；短羽连着振了两振，三重波浪把身周三尺内的寒气推散，热光贴着肩背护住一圈，人还未带起。
    /// </summary>
    public sealed class PxTechZhenyuShuangzhen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhenyu_shuangzhen", "振羽·双振", 228, 150, 114, 124, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 1, 7717,
            228f, 150f, 114f, 124f, 2.6f,
            0.34f, 52f, 0.7f, 0f, 7,
            new uint[] { PxColor.Hex("#FFEED0"), PxColor.Hex("#FFDBA0"), PxColor.Hex("#FFBE5E"), PxColor.Hex("#D08B42"), PxColor.Hex("#92592A"), PxColor.Hex("#533219"), PxColor.Hex("#351F10"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEED0"), PxColor.Hex("#FFCF5F"), PxColor.Hex("#FFBE5E"), PxColor.Hex("#DA7836") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
