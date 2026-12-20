using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火浣衣·裹身（tq_huohuanyi_guoshen）：sprite_094「火浣衣」的特征技。
    /// 母题 Shield#4；火浣衣层层裹住身架，袍里的人像浸在温水里，外来的拳脚都被袍面一层灼力挡住。
    /// </summary>
    public sealed class PxTechHuohuanyiGuoshen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huohuanyi_guoshen", "火浣衣·裹身", 204, 136, 102, 112, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 4, 5391,
            204f, 136f, 102f, 112f, 2.8f,
            0.4f, 49f, 0.55f, 0f, 8,
            new uint[] { PxColor.Hex("#FCDAC2"), PxColor.Hex("#FAB184"), PxColor.Hex("#F25A1A"), PxColor.Hex("#C74915"), PxColor.Hex("#8D310F"), PxColor.Hex("#501C0A"), PxColor.Hex("#341308"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCDAC2"), PxColor.Hex("#F89D3D"), PxColor.Hex("#F25A1A"), PxColor.Hex("#D34614") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
