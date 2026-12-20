using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎蟒·扑撞（tq_yanmang_puzhuang）：sprite_104「炎蟒」的普攻起手。
    /// 母题 Chain#5；身后风忽然一沉，粗如大腿的火蟒贴着地扑出，一头撞向对方，热浪先压得人喘不过气。
    /// </summary>
    public sealed class PxTechYanmangPuzhuang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanmang_puzhuang", "炎蟒·扑撞", 204, 136, 102, 112, 2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 5, 6704,
            204f, 136f, 102f, 112f, 2f,
            0.4f, 48f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFD7BF"), PxColor.Hex("#FFAA7E"), PxColor.Hex("#FF4A0C"), PxColor.Hex("#D03E0C"), PxColor.Hex("#922B0A"), PxColor.Hex("#531807"), PxColor.Hex("#351106"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD7BF"), PxColor.Hex("#FF9536"), PxColor.Hex("#FF4A0C"), PxColor.Hex("#DA3E0D") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
