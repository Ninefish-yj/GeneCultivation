using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        private static void DetailSlash(Actor pCaster, Vector2 pPos, Color pTint, CodexStageFx pFx, float pScale, float pTime)
        {
            // 刃向宽扇：以施法者→落点的方向为中线做宽幅扇形散射；pCaster 为 null 或位移近零（零向量）时门面自动回落全向。
            Vector2 from = pCaster != null ? FxAnchors.Of(pCaster, pPos) : pPos;
            Vector2 delta = pPos - from;
            Vector2 dir = delta.sqrMagnitude > 1e-4f ? delta.normalized : Vector2.zero;
            const float slashCone = 1.75f;

            // 1. 白核：刀锋切中的瞬间从内到外一亮，强调"砍实了"
            CoreFlash(pPos, pTint, pScale * 0.7f, 0.2f * pTime);

            // 2. 碎屑飞溅（重点）：噪声碎屑沿刃向宽扇的抛物线弹出、旋转、受重力下坠
            DirectionalDebrisBurst(pPos, pTint, pScale, Rich(5, 3), dir, slashCone, 0.5f * pTime);

            // 3. 火花：随碎屑一起沿刃向宽扇散射的火星，带重力与拖尾感
            DirectionalSparkBurst(pPos, pTint, pScale, Rich(4, 2), dir, slashCone, 4.0f, 0.42f * pTime);

            // 4. 命中星形：五角星向外崩散，白→主色→透明，补一击反馈
            HitStarBurst(pPos, pTint, pScale, Rich(2, 1), 0.4f * pTime);
        }
    }
}
