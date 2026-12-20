using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 织焰·成幅（tq_zhiyan_cheng）：sprite_092「织焰」的特征技。
    /// 母题 Shield#2；焰丝织成一片韧幅，衣料上层层叠叠愈收愈紧，护住身上这一方温暖。
    /// </summary>
    public sealed class PxTechZhiyanCheng : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhiyan_cheng", "织焰·成幅", 204, 136, 102, 112, 3.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 2, 5098,
            204f, 136f, 102f, 112f, 3.2f,
            0.4f, 42f, 0.55f, 0f, 8,
            new uint[] { PxColor.Hex("#FCDDC3"), PxColor.Hex("#F8B886"), PxColor.Hex("#EE6A20"), PxColor.Hex("#C55419"), PxColor.Hex("#8C3812"), PxColor.Hex("#4F1F0B"), PxColor.Hex("#331508"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCDDC3"), PxColor.Hex("#F6A540"), PxColor.Hex("#EE6A20"), PxColor.Hex("#D14E17") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
