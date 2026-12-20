using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 织焰·走线（tq_zhiyan_zhi）：sprite_092「织焰」的普攻起手。
    /// 母题 BuffAura#3；袖口红线跟着心跳自己生长，一丝丝织进衣料，纹路一圈圈慢慢连成幅面。
    /// </summary>
    public sealed class PxTechZhiyanZhi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhiyan_zhi", "织焰·走线", 204, 136, 102, 112, 2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.BuffAura, 3, 5061,
            204f, 136f, 102f, 112f, 2f,
            0.36f, 48f, 0.5f, 0f, 7,
            new uint[] { PxColor.Hex("#FCDDC3"), PxColor.Hex("#F8B886"), PxColor.Hex("#EE6A20"), PxColor.Hex("#C55419"), PxColor.Hex("#8C3812"), PxColor.Hex("#4F1F0B"), PxColor.Hex("#331508"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCDDC3"), PxColor.Hex("#F6A540"), PxColor.Hex("#EE6A20"), PxColor.Hex("#D14E17") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
