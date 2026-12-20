using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燃点·惊灼（tq_randian_jingzhuo）：sprite_032「燃点」的控制技。
    /// 母题 Roar#0；灼浪骤然扑面一冲，对面一怔，动作被惊得顿在原地半瞬。
    /// </summary>
    public sealed class PxTechRandianJingzhuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-randian_jingzhuo", "燃点·惊灼", 228, 150, 114, 124, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Roar, 0, 5274,
            228f, 150f, 114f, 124f, 1.8f,
            0.34f, 48f, 0.7f, 0f, 7,
            new uint[] { PxColor.Hex("#FFE7C3"), PxColor.Hex("#FFCC86"), PxColor.Hex("#FF9A20"), PxColor.Hex("#D07319"), PxColor.Hex("#924B12"), PxColor.Hex("#532A0B"), PxColor.Hex("#351A08"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE7C3"), PxColor.Hex("#FFBD40"), PxColor.Hex("#FF9A20"), PxColor.Hex("#DA6617") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
