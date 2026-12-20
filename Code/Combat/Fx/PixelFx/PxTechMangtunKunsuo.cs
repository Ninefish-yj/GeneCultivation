using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 蟒吞·困锁（tq_mangtun_kunsuo）：sprite_106「蟒吞」的变化技。
    /// 母题 Cage#0；腹内闷热层层压下，被困者手脚被锁在原地，越想往外闯，四周的热墙收得越紧。
    /// </summary>
    public sealed class PxTechMangtunKunsuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-mangtun_kunsuo", "蟒吞·困锁", 204, 136, 102, 112, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 0, 7016,
            204f, 136f, 102f, 112f, 2.8f,
            0.48f, 56f, 0.55f, 0f, 8,
            new uint[] { PxColor.Hex("#FACEBD"), PxColor.Hex("#F59979"), PxColor.Hex("#E82000"), PxColor.Hex("#C12304"), PxColor.Hex("#891A05"), PxColor.Hex("#4E0F04"), PxColor.Hex("#330C04"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FACEBD"), PxColor.Hex("#F48030"), PxColor.Hex("#E82000"), PxColor.Hex("#CE2907") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
