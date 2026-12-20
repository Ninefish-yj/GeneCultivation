using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰啸·顿啸（tq_yanshao_dunxiao）：sprite_107「焰啸」的普攻起手。
    /// 母题 Roar#0；喉间先压出一声短促的热啸，热浪贴着地皮往前推，挨到的人先捂耳，腰也跟着弯下去一截。
    /// </summary>
    public sealed class PxTechYanshaoDunxiao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanshao_dunxiao", "焰啸·顿啸", 204, 136, 102, 112, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Roar, 0, 7108,
            204f, 136f, 102f, 112f, 1.6f,
            0.36f, 52f, 0.7f, 0f, 6,
            new uint[] { PxColor.Hex("#FFDEC3"), PxColor.Hex("#FFB986"), PxColor.Hex("#FF6E20"), PxColor.Hex("#D05619"), PxColor.Hex("#923912"), PxColor.Hex("#53200B"), PxColor.Hex("#351508"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDEC3"), PxColor.Hex("#FFA740"), PxColor.Hex("#FF6E20"), PxColor.Hex("#DA5017") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
