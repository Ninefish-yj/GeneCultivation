using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 劫焰·矢焰（tq_jieyan_shiyan）：sprite_124「劫焰」的普攻起手。
    /// 母题 Projectile#1；一缕劫焰平直射出，火色发白不暖，擦过衣料不留焦痕，只把那一段时光往前赶了寸许。
    /// </summary>
    public sealed class PxTechJieyanShiyan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jieyan_shiyan", "劫焰·矢焰", 252, 166, 126, 138, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 1, 1303,
            252f, 166f, 126f, 138f, 1.5f,
            0.36f, 48f, 0.4f, 0f, 5,
            new uint[] { PxColor.Hex("#FCEAD7"), PxColor.Hex("#F7C79D"), PxColor.Hex("#E8763A"), PxColor.Hex("#C15B2A"), PxColor.Hex("#893C1C"), PxColor.Hex("#4E2211"), PxColor.Hex("#33160B"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FCEAD7"), PxColor.Hex("#F4AB4D"), PxColor.Hex("#E8763A"), PxColor.Hex("#CE5424") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
