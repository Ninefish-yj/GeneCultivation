using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 香头·暗按（tq_xiangtou_anyan）：sprite_055「香头」的普攻起手。
    /// 母题 Mark#3；一截燃着的香头按进衣里不见明火，烙印般贴在皮肉上，无声地先烫出一个红点。
    /// </summary>
    public sealed class PxTechXiangtouAnyan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xiangtou_anyan", "香头·暗按", 180, 124, 90, 102, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Mark, 3, 8217,
            180f, 124f, 90f, 102f, 1.8f,
            0.4f, 44f, 0.5f, 0f, 4,
            new uint[] { PxColor.Hex("#F8E4CC"), PxColor.Hex("#F1C698"), PxColor.Hex("#DE8B4B"), PxColor.Hex("#BA6936"), PxColor.Hex("#854523"), PxColor.Hex("#4B2614"), PxColor.Hex("#32190D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F8E4CC"), PxColor.Hex("#EEB656"), PxColor.Hex("#DE8B4B"), PxColor.Hex("#C95E2C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
