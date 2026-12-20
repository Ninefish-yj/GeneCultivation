using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 铸铁焰·钉身（tq_zhutieyan_dingshen）：sprite_098「铸铁焰」的变化技。
    /// 母题 Cage#3；沉焰余势锁在对方腿脚，像铁钉钉住一般，挣扎之间动弹不得，身板先被压得发僵。
    /// </summary>
    public sealed class PxTechZhutieyanDingshen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhutieyan_dingshen", "铸铁焰·钉身", 204, 136, 102, 112, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 3, 5945,
            204f, 136f, 102f, 112f, 2.6f,
            0.46f, 44f, 0.55f, 0f, 6,
            new uint[] { PxColor.Hex("#FAD2BE"), PxColor.Hex("#F5A07B"), PxColor.Hex("#E83206"), PxColor.Hex("#C12F08"), PxColor.Hex("#892107"), PxColor.Hex("#4E1305"), PxColor.Hex("#330E05"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAD2BE"), PxColor.Hex("#F48933"), PxColor.Hex("#E83206"), PxColor.Hex("#CE320A") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
