using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炭红·摆圈（tq_tanhong_ba）：sprite_085「炭红」的普攻起手。
    /// 母题 Field#1；一捧炭红围着人摆成一圈，块块暗红火沉，圈里每一脚都踩在烫意上。
    /// </summary>
    public sealed class PxTechTanhongBa : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tanhong_ba", "炭红·摆圈", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 1, 4136,
            180f, 124f, 90f, 102f, 1.8f,
            0.36f, 50f, 0.55f, 0f, 8,
            new uint[] { PxColor.Hex("#F9DDC4"), PxColor.Hex("#F3B887"), PxColor.Hex("#E26A22"), PxColor.Hex("#BD541B"), PxColor.Hex("#873812"), PxColor.Hex("#4C1F0B"), PxColor.Hex("#321508"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F9DDC4"), PxColor.Hex("#F0A541"), PxColor.Hex("#E26A22"), PxColor.Hex("#CB4E18") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
