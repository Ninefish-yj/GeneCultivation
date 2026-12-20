using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉壁·鳞甲（tq_lubi_linjia）：sprite_039「炉壁」的护体技。
    /// 母题 Shield#1；壁上的火鳞一片片叠到身外，替人挡住先来的热锋与钝击。
    /// </summary>
    public sealed class PxTechLubiLinjia : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-lubi_linjia", "炉壁·鳞甲", 252, 166, 126, 138, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 1, 6240,
            252f, 166f, 126f, 138f, 2.6f,
            0.36f, 52f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFF3DE"), PxColor.Hex("#FFE6BF"), PxColor.Hex("#FFD8A8"), PxColor.Hex("#D09C73"), PxColor.Hex("#926448"), PxColor.Hex("#533729"), PxColor.Hex("#352219"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF3DE"), PxColor.Hex("#FFDC84"), PxColor.Hex("#FFD8A8"), PxColor.Hex("#DA855B") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
