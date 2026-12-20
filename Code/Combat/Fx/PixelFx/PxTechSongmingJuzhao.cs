using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 松明·举照（tq_songming_juzhao）：sprite_050「松明」的普攻起手。
    /// 母题 Projectile#1；把体温喂给一截松脂举在手里，一点火光直送向前方，照得见近处三步的路。
    /// </summary>
    public sealed class PxTechSongmingJuzhao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-songming_juzhao", "松明·举照", 180, 124, 90, 102, 1.5f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Projectile, 1, 7604,
            180f, 124f, 90f, 102f, 1.5f,
            0.36f, 48f, 0.4f, 0f, 5,
            new uint[] { PxColor.Hex("#FAE8CB"), PxColor.Hex("#F5CF96"), PxColor.Hex("#E7A145"), PxColor.Hex("#C07832"), PxColor.Hex("#894E20"), PxColor.Hex("#4D2B13"), PxColor.Hex("#331B0D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAE8CB"), PxColor.Hex("#F3C052"), PxColor.Hex("#E7A145"), PxColor.Hex("#CE6A2A") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
