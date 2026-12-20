using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火蛇·缠绊（tq_huoshe_chanban）：sprite_102「火蛇」的变化技。
    /// 母题 Chain#2；火蛇纹路贴地一缠，绊住对方腿脚，缠得不算紧，却烫得人不敢低头去挣开。
    /// </summary>
    public sealed class PxTechHuosheChanban : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huoshe_chanban", "火蛇·缠绊", 204, 136, 102, 112, 2.1f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 2, 6436,
            204f, 136f, 102f, 112f, 2.1f,
            0.44f, 36f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FADAC0"), PxColor.Hex("#F5B17F"), PxColor.Hex("#E85A10"), PxColor.Hex("#C1490F"), PxColor.Hex("#89310B"), PxColor.Hex("#4E1C07"), PxColor.Hex("#331306"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FADAC0"), PxColor.Hex("#F49D38"), PxColor.Hex("#E85A10"), PxColor.Hex("#CE460F") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
