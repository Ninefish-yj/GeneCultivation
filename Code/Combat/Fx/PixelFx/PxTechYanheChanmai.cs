using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰河·缠脉（tq_yanhe_chanmai）：sprite_129「焰河」的控制技。
    /// 母题 Chain#1；火蛇缎带般缠上敌手脉路，拖慢其进退腾挪，河水缠身，一时半刻竟挣不脱。
    /// </summary>
    public sealed class PxTechYanheChanmai : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanhe_chanmai", "焰河·缠脉", 252, 166, 126, 138, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 1, 1987,
            252f, 166f, 126f, 138f, 2.6f,
            0.42f, 52f, 0.55f, 0f, 7,
            new uint[] { PxColor.Hex("#FBE4C3"), PxColor.Hex("#F7C585"), PxColor.Hex("#EC8A1E"), PxColor.Hex("#C36918"), PxColor.Hex("#8B4411"), PxColor.Hex("#4E260A"), PxColor.Hex("#331808"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FBE4C3"), PxColor.Hex("#F6B53F"), PxColor.Hex("#EC8A1E"), PxColor.Hex("#D05E16") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
