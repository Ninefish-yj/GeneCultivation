using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烟煤·呛人（tq_yanmei_qiangren）：sprite_059「烟煤」的特征技。
    /// 母题 Wall#2；黑烟摊成一道烟幕呛得人退、咳、眼淌泪，烟散了也就完了，成不了气候。
    /// </summary>
    public sealed class PxTechYanmeiQiangren : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanmei_qiangren", "烟煤·呛人", 180, 124, 90, 102, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wall, 2, 8831,
            180f, 124f, 90f, 102f, 2.4f,
            0.38f, 54f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#EEE4D1"), PxColor.Hex("#DCC5A3"), PxColor.Hex("#AC8A66"), PxColor.Hex("#996947"), PxColor.Hex("#71442E"), PxColor.Hex("#40261A"), PxColor.Hex("#2C1811"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#EEE4D1"), PxColor.Hex("#D6B563"), PxColor.Hex("#AC8A66"), PxColor.Hex("#B05E3A") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
