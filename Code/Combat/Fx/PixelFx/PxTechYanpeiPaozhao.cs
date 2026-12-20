using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰胚·泡罩（tq_yanpei_paozhao）：sprite_126「焰胚」的护体技。
    /// 母题 Shield#0；焰胚一暖，泡罩般的壳拢住自身，炉火呼吸般一起一伏，先护住这具尚未长开的身子。
    /// </summary>
    public sealed class PxTechYanpeiPaozhao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanpei_paozhao", "焰胚·泡罩", 252, 166, 126, 138, 2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 0, 1668,
            252f, 166f, 126f, 138f, 2f,
            0.36f, 46f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FFF6E2"), PxColor.Hex("#FFEDC6"), PxColor.Hex("#FFE8B8"), PxColor.Hex("#D0A77E"), PxColor.Hex("#926A4E"), PxColor.Hex("#533B2C"), PxColor.Hex("#35241A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF6E2"), PxColor.Hex("#FFE48C"), PxColor.Hex("#FFE8B8"), PxColor.Hex("#DA8D63") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
