using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燎薪·火路（tq_liaoxin_huolu）：sprite_015「燎薪」的普攻起手。
    /// 母题 Wave#2；地上先铺一道薄薄的火星路，跑过的人一脚踩上去，自己把整条线踏成了火。
    /// </summary>
    public sealed class PxTechLiaoxinHuolu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-liaoxin_huolu", "燎薪·火路", 180, 124, 90, 102, 1.9f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 2, 3021,
            180f, 124f, 90f, 102f, 1.9f,
            0.38f, 46f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FFDEC2"), PxColor.Hex("#FFB984"), PxColor.Hex("#FF6E1A"), PxColor.Hex("#D05615"), PxColor.Hex("#92390F"), PxColor.Hex("#53200A"), PxColor.Hex("#351508"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDEC2"), PxColor.Hex("#FFA73D"), PxColor.Hex("#FF6E1A"), PxColor.Hex("#DA5014") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
