using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焦痕·摁痕（tq_jiaohen_anxia）：sprite_060「焦痕」的普攻起手。
    /// 母题 Mark#3；在木石或皮肉上摁下一道焦痕，焦烙般的印记贴着对方，从此那块地方一碰就疼。
    /// </summary>
    public sealed class PxTechJiaohenAnxia : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jiaohen_anxia", "焦痕·摁痕", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 3, 8939,
            180f, 124f, 90f, 102f, 1.8f,
            0.4f, 44f, 0.5f, 0f, 4,
            new uint[] { PxColor.Hex("#E8DDCC"), PxColor.Hex("#D0B898"), PxColor.Hex("#8E6A4A"), PxColor.Hex("#855435"), PxColor.Hex("#653822"), PxColor.Hex("#3A1F14"), PxColor.Hex("#28150D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#E8DDCC"), PxColor.Hex("#C6A555"), PxColor.Hex("#8E6A4A"), PxColor.Hex("#A14E2C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
