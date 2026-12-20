using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 劫灰·裂网（tq_jiehui_liewang）：sprite_123「劫灰」的终结技。
    /// 母题 Burst#4；劫灰满地裂开网纹，喷口一齐翻起，一场终局模样铺展开来，灰散之后只余残土。
    /// </summary>
    public sealed class PxTechJiehuiLiewang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jiehui_liewang", "劫灰·裂网", 252, 166, 126, 138, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Burst, 4, 1261,
            252f, 166f, 126f, 138f, 3f,
            0.48f, 60f, 0.65f, 0f, 10,
            new uint[] { PxColor.Hex("#F9EDDB"), PxColor.Hex("#EDCDAB"), PxColor.Hex("#C98A62"), PxColor.Hex("#AC6945"), PxColor.Hex("#7D442C"), PxColor.Hex("#472619"), PxColor.Hex("#2F1810"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#F9EDDB"), PxColor.Hex("#E4B561"), PxColor.Hex("#C98A62"), PxColor.Hex("#BE5E38") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
