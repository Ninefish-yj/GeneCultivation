using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灯花·结花（tq_denghua_jiehua）：sprite_052「灯花」的普攻起手。
    /// 母题 BuffAura#0；灯芯烧到尽头结出一朵灯花，余烬在掌心升腾，贴上来时耳清目亮片刻。
    /// </summary>
    public sealed class PxTechDenghuaJiehua : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-denghua_jiehua", "灯花·结花", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.BuffAura, 0, 7816,
            180f, 124f, 90f, 102f, 1.8f,
            0.36f, 46f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FCEDCC"), PxColor.Hex("#FAD898"), PxColor.Hex("#F2B84B"), PxColor.Hex("#C78736"), PxColor.Hex("#8D5723"), PxColor.Hex("#503014"), PxColor.Hex("#341E0D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCEDCC"), PxColor.Hex("#F8CC56"), PxColor.Hex("#F2B84B"), PxColor.Hex("#D3752C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
