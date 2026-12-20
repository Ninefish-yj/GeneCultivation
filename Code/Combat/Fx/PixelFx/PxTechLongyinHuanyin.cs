using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙吟·环吟（tq_longyin_huanyin）：sprite_120「龙吟」的特征技。
    /// 母题 Wave#1；龙吟贴着周身荡开一圈环形声浪，远近之人都按住胸口，像被无形之手按住了血气。
    /// </summary>
    public sealed class PxTechLongyinHuanyin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longyin_huanyin", "龙吟·环吟", 228, 150, 114, 124, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 1, 8823,
            228f, 150f, 114f, 124f, 2.6f,
            0.38f, 56f, 0.7f, 0f, 8,
            new uint[] { PxColor.Hex("#FFD7BF"), PxColor.Hex("#FFAA7D"), PxColor.Hex("#FF4A0A"), PxColor.Hex("#D03E0B"), PxColor.Hex("#922B09"), PxColor.Hex("#531806"), PxColor.Hex("#351106"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFD7BF"), PxColor.Hex("#FF9535"), PxColor.Hex("#FF4A0A"), PxColor.Hex("#DA3E0C") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
