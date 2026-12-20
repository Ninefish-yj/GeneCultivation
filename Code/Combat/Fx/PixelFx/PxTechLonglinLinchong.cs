using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙鳞·鳞撞（tq_longlin_linchong）：sprite_118「龙鳞」的普攻起手。
    /// 母题 Thrust#0；臂上浮起细密赤鳞，人借着鳞臂向前一撞，硬邦邦顶开来势，鳞面擦过只留下一道发白的红痕。
    /// </summary>
    public sealed class PxTechLonglinLinchong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longlin_linchong", "龙鳞·鳞撞", 228, 150, 114, 124, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Thrust, 0, 8485,
            228f, 150f, 114f, 124f, 1.5f,
            0.36f, 46f, 0.5f, 0f, 4,
            new uint[] { PxColor.Hex("#FFE0C5"), PxColor.Hex("#FFBE8A"), PxColor.Hex("#FF7A2A"), PxColor.Hex("#D05E20"), PxColor.Hex("#923E16"), PxColor.Hex("#53230D"), PxColor.Hex("#351709"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE0C5"), PxColor.Hex("#FFAD45"), PxColor.Hex("#FF7A2A"), PxColor.Hex("#DA561C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
