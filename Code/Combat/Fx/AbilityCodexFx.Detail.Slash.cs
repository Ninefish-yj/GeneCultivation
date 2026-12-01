using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        private static void DetailSlash(Actor pCaster, Vector2 pPos, Color pTint, CodexStageFx pFx, float pScale, float pTime)
        {
            // 1. 白核：刀锋切中的瞬间从内到外一亮，强调"砍实了"
            CoreFlash(pPos, pTint, pScale * 0.7f, 0.2f * pTime);

            // 2. 碎屑飞溅（重点）：噪声碎屑沿抛物线弹出、旋转、受重力下坠
            DebrisBurst(pPos, pTint, pScale, Rich(6, 3), 0.5f * pTime);

            // 3. 火花：随碎屑一起径向散射的火星，带重力与拖尾感
            SparkBurst(pPos, pTint, pScale, Rich(4, 2), 4.0f, 0.42f * pTime);

            // 4. 命中星形：五角星向外崩散，白→主色→透明，补一击反馈
            HitStarBurst(pPos, pTint, pScale, Rich(2, 1), 0.4f * pTime);
        }
    }
}
