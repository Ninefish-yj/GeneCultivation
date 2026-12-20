using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燎宇·雨瓦（tq_liaoyu_yuwa）：sprite_128「燎宇」的终结技。
    /// 母题 Rain#0；火雨疏疏洒落屋瓦之间，半面天被照红，焰只知向上，忘了脚下的路也还长。
    /// </summary>
    public sealed class PxTechLiaoyuYuwa : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-liaoyu_yuwa", "燎宇·雨瓦", 252, 166, 126, 138, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Rain, 0, 1952,
            252f, 166f, 126f, 138f, 2.6f,
            0.44f, 52f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFEECE"), PxColor.Hex("#FFDB9C"), PxColor.Hex("#FFBE54"), PxColor.Hex("#D08B3C"), PxColor.Hex("#925926"), PxColor.Hex("#533216"), PxColor.Hex("#351F0E"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEECE"), PxColor.Hex("#FFCF5A"), PxColor.Hex("#FFBE54"), PxColor.Hex("#DA7831") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
