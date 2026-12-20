using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 雏羽·暖罩（tq_chuyu_nuanzhao）：sprite_111「雏羽」的护体技。
    /// 母题 Shield#0；暖白绒光在身外拢成一层薄罩，把寒风隔在外面，光不刺眼，只够暖一暖自己的后背。
    /// </summary>
    public sealed class PxTechChuyuNuanzhao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chuyu_nuanzhao", "雏羽·暖罩", 228, 150, 114, 124, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Shield, 0, 7722,
            228f, 150f, 114f, 124f, 2.8f,
            0.34f, 48f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFF3D7"), PxColor.Hex("#FFE5B0"), PxColor.Hex("#FFD684"), PxColor.Hex("#D09B5B"), PxColor.Hex("#92633A"), PxColor.Hex("#533721"), PxColor.Hex("#352214"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF3D7"), PxColor.Hex("#FFDB72"), PxColor.Hex("#FFD684"), PxColor.Hex("#DA8449") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
