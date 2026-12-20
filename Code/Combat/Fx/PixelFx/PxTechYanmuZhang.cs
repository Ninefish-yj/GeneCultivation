using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烟幕·障眼（tq_yanmu_zhang）：sprite_079「烟幕」的特征技。
    /// 母题 Field#4；三层浓烟漫成厚幕，幕里伸手不见指尖，步子在雾里也一寸寸慢下来。
    /// </summary>
    public sealed class PxTechYanmuZhang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanmu_zhang", "烟幕·障眼", 180, 124, 90, 102, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 4, 3415,
            180f, 124f, 90f, 102f, 3f,
            0.4f, 51f, 0.6f, 0f, 10,
            new uint[] { PxColor.Hex("#E9E0D0"), PxColor.Hex("#D1BEA0"), PxColor.Hex("#927A5E"), PxColor.Hex("#885E42"), PxColor.Hex("#673E2A"), PxColor.Hex("#3B2319"), PxColor.Hex("#281710"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#E9E0D0"), PxColor.Hex("#C8AD5F"), PxColor.Hex("#927A5E"), PxColor.Hex("#A35636") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
