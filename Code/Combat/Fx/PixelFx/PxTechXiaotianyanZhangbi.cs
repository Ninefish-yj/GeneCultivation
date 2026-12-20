using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 啸天炎·障壁（tq_xiaotianyan_zhangbi）：sprite_109「啸天炎」的变化技。
    /// 母题 Cage#4；火墙自两侧收拢成壁，把人困在当中，热浪上下封死，耳中轰鸣不绝，一时挣不出这圈火。
    /// </summary>
    public sealed class PxTechXiaotianyanZhangbi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xiaotianyan_zhangbi", "啸天炎·障壁", 204, 136, 102, 112, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 4, 7438,
            204f, 136f, 102f, 112f, 2.6f,
            0.42f, 58f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FFD2BE"), PxColor.Hex("#FFA07B"), PxColor.Hex("#FF3206"), PxColor.Hex("#D02F08"), PxColor.Hex("#922107"), PxColor.Hex("#531305"), PxColor.Hex("#350E05"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD2BE"), PxColor.Hex("#FF8933"), PxColor.Hex("#FF3206"), PxColor.Hex("#DA320A") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
