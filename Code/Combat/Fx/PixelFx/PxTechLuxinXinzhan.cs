using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉心·心斩（tq_luxin_xinzhan）：sprite_042「炉心」的普攻起手。
    /// 母题 Slash#0；心口炉火一沉，贴身一掌斩出，出手稳而沉，带起一圈暖热。
    /// </summary>
    public sealed class PxTechLuxinXinzhan : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luxin_xinzhan", "炉心·心斩", 252, 166, 126, 138, 1.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Slash, 0, 6524,
            252f, 166f, 126f, 138f, 1.6f,
            0.36f, 48f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FFF3D2"), PxColor.Hex("#FFE6A5"), PxColor.Hex("#FFD86A"), PxColor.Hex("#D09C4A"), PxColor.Hex("#92642F"), PxColor.Hex("#53371B"), PxColor.Hex("#352211"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF3D2"), PxColor.Hex("#FFDC65"), PxColor.Hex("#FFD86A"), PxColor.Hex("#DA853C") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
