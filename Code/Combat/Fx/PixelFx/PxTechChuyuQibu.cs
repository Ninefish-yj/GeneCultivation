using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 雏羽·轻步（tq_chuyu_qibu）：sprite_111「雏羽」的身法技。
    /// 母题 Dash#0；借绒光一垫，人斜着挪出一小步，身形轻得像绒羽落地，近身的寒气与火星都落了个空。
    /// </summary>
    public sealed class PxTechChuyuQibu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chuyu_qibu", "雏羽·轻步", 228, 150, 114, 124, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Dash, 0, 7628,
            228f, 150f, 114f, 124f, 1.6f,
            0.32f, 42f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FFF1D3"), PxColor.Hex("#FFE2A7"), PxColor.Hex("#FFCE6E"), PxColor.Hex("#D0964D"), PxColor.Hex("#926031"), PxColor.Hex("#53351C"), PxColor.Hex("#352112"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF1D3"), PxColor.Hex("#FFD767"), PxColor.Hex("#FFCE6E"), PxColor.Hex("#DA803E") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
