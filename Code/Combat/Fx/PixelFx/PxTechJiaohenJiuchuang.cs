using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焦痕·旧创（tq_jiaohen_jiuchuang）：sprite_060「焦痕」的特征技。
    /// 母题 Mark#2；焦痕不灭也不长，锁标记般压在旧伤上，一暖就烫，新皮再生之前都消不掉。
    /// </summary>
    public sealed class PxTechJiaohenJiuchuang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jiaohen_jiuchuang", "焦痕·旧创", 180, 124, 90, 102, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 2, 8952,
            180f, 124f, 90f, 102f, 2.6f,
            0.42f, 50f, 0.55f, 0f, 5,
            new uint[] { PxColor.Hex("#ECE0CE"), PxColor.Hex("#D6BE9D"), PxColor.Hex("#9E7A56"), PxColor.Hex("#905E3D"), PxColor.Hex("#6C3E27"), PxColor.Hex("#3D2317"), PxColor.Hex("#2A170F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#ECE0CE"), PxColor.Hex("#CEAD5B"), PxColor.Hex("#9E7A56"), PxColor.Hex("#A95632") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
