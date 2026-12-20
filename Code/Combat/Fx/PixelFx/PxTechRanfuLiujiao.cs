using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燃肤·留焦（tq_ranfu_liujiao）：sprite_099「燃肤」的变化技。
    /// 母题 Mark#4；燎过的皮肉留下一层焦痕，火气虽退，那份发烫的虚弱却缠在身上迟迟不散。
    /// </summary>
    public sealed class PxTechRanfuLiujiao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-ranfu_liujiao", "燃肤·留焦", 204, 136, 102, 112, 2.1f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 4, 6066,
            204f, 136f, 102f, 112f, 2.1f,
            0.42f, 36f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FADDC5"), PxColor.Hex("#F5B88A"), PxColor.Hex("#E86A2A"), PxColor.Hex("#C15420"), PxColor.Hex("#893816"), PxColor.Hex("#4E1F0D"), PxColor.Hex("#331509"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FADDC5"), PxColor.Hex("#F4A545"), PxColor.Hex("#E86A2A"), PxColor.Hex("#CE4E1C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
