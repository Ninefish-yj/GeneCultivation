using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎蟒·卷身（tq_yanmang_juanshen）：sprite_104「炎蟒」的特征技。
    /// 母题 Summon#2；火蟒整段盘上来，把人卷进一片热里，蟒身压着肩背，石头撞不碎它，人却挣不开这圈烫。
    /// </summary>
    public sealed class PxTechYanmangJuanshen : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanmang_juanshen", "炎蟒·卷身", 204, 136, 102, 112, 3f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Summon, 2, 6684,
            204f, 136f, 102f, 112f, 3f,
            0.44f, 54f, 0.6f, 0f, 9,
            new uint[] { PxColor.Hex("#FFDAC2"), PxColor.Hex("#FFB083"), PxColor.Hex("#FF5818"), PxColor.Hex("#D04814"), PxColor.Hex("#92300E"), PxColor.Hex("#531B09"), PxColor.Hex("#351207"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDAC2"), PxColor.Hex("#FF9C3C"), PxColor.Hex("#FF5818"), PxColor.Hex("#DA4513") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
