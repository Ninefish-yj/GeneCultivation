using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 振羽·风扇（tq_zhenyu_fengshan）：sprite_112「振羽」的普攻起手。
    /// 母题 Wave#3；肩后短羽一振，热风像扇子一样往前扇开，近身的寒气与火星被一并拨到两边，风到他背后自己分开。
    /// </summary>
    public sealed class PxTechZhenyuFengshan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhenyu_fengshan", "振羽·风扇", 228, 150, 114, 124, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 3, 7749,
            228f, 150f, 114f, 124f, 1.5f,
            0.36f, 48f, 0.7f, 0f, 6,
            new uint[] { PxColor.Hex("#FFECCC"), PxColor.Hex("#FFD798"), PxColor.Hex("#FFB44A"), PxColor.Hex("#D08435"), PxColor.Hex("#925522"), PxColor.Hex("#532F14"), PxColor.Hex("#351E0D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFECCC"), PxColor.Hex("#FFCA55"), PxColor.Hex("#FFB44A"), PxColor.Hex("#DA732C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
