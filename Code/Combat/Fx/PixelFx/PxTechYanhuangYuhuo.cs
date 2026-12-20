using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎皇·御火（tq_yanhuang_yuhuo）：sprite_132「炎皇」的普攻起手。
    /// 母题 BuffAura#0；经脉火流逆转为一缕温顺皇气，近身火意低首绕开，自身血气也随之一振。
    /// </summary>
    public sealed class PxTechYanhuangYuhuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanhuang_yuhuo", "炎皇·御火", 252, 166, 126, 138, 1.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.BuffAura, 0, 2315,
            252f, 166f, 126f, 138f, 1.8f,
            0.36f, 50f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFF7E2"), PxColor.Hex("#FFEBBE"), PxColor.Hex("#FFE09A"), PxColor.Hex("#D0A16A"), PxColor.Hex("#926742"), PxColor.Hex("#533926"), PxColor.Hex("#352317"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF7E2"), PxColor.Hex("#FFE07D"), PxColor.Hex("#FFE09A"), PxColor.Hex("#DA8954") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
