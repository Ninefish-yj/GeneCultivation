using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炽蟒·掀翻（tq_chimang_xianfan）：sprite_105「炽蟒」的变化技。
    /// 母题 Field#3；热浪在脚边翻成一片涡，近旁的人被掀得脚步散乱，直勾勾站住也被热气逼得连退数步。
    /// </summary>
    public sealed class PxTechChimangXianfan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chimang_xianfan", "炽蟒·掀翻", 204, 136, 102, 112, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 3, 6858,
            204f, 136f, 102f, 112f, 2.6f,
            0.46f, 52f, 0.65f, 0f, 9,
            new uint[] { PxColor.Hex("#FAD1BE"), PxColor.Hex("#F59F7A"), PxColor.Hex("#E82E04"), PxColor.Hex("#C12C07"), PxColor.Hex("#892006"), PxColor.Hex("#4E1205"), PxColor.Hex("#330D05"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAD1BE"), PxColor.Hex("#F48732"), PxColor.Hex("#E82E04"), PxColor.Hex("#CE3009") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
