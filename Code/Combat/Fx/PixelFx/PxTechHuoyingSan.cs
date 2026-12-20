using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火萤·撒群（tq_huoying_san）：sprite_082「火萤」的普攻起手。
    /// 母题 Wave#0；一哄撒出指头大的火萤，亮成一片往对面飘去，领头几只先撞进人前。
    /// </summary>
    public sealed class PxTechHuoyingSan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huoying_san", "火萤·撒群", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 0, 3784,
            180f, 124f, 90f, 102f, 1.8f,
            0.36f, 46f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FCECCC"), PxColor.Hex("#F8D698"), PxColor.Hex("#EFB24A"), PxColor.Hex("#C58335"), PxColor.Hex("#8C5422"), PxColor.Hex("#4F2F14"), PxColor.Hex("#341D0D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCECCC"), PxColor.Hex("#F7C955"), PxColor.Hex("#EFB24A"), PxColor.Hex("#D2722C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
