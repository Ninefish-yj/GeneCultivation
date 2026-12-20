using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火种·埋灰复燃（tq_huozhong_maihuifuran）：sprite_031「火种」的特征技。
    /// 母题 Field#0；火种埋进浮灰里伏着，一旦蹭到可燃之物，先把那层灰烧成新的火。
    /// </summary>
    public sealed class PxTechHuozhongMaihuifuran : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huozhong_maihuifuran", "火种·埋灰复燃", 228, 150, 114, 124, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 0, 5183,
            228f, 150f, 114f, 124f, 2.4f,
            0.34f, 48f, 0.55f, 0f, 7,
            new uint[] { PxColor.Hex("#FFE8C3"), PxColor.Hex("#FFCE86"), PxColor.Hex("#FFA020"), PxColor.Hex("#D07719"), PxColor.Hex("#924D12"), PxColor.Hex("#532B0B"), PxColor.Hex("#351B08"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFE8C3"), PxColor.Hex("#FFC040"), PxColor.Hex("#FFA020"), PxColor.Hex("#DA6917") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
