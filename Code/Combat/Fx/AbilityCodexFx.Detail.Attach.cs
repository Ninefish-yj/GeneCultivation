using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        private static void DetailAttach(Actor pCaster, Vector2 pPos, Color pTint, CodexStageFx pFx, float pScale, float pTime)
        {
            if (pFx == null) return;

            // 贴上瞬间：命中星形 + 白热小核，强调"打实了"
            HitStarBurst(pPos, pTint, pScale, Rich(3, 2), 0.35f * pTime);
            CoreFlash(pPos, pTint, pScale * 0.5f, 0.18f * pTime);

            // 迸溅：火花径向散射
            SparkBurst(pPos, pTint, pScale, Rich(4, 2), 3.0f, 0.4f * pTime);

            // 少量尘埃：气浪铺底
            DustPuff(pPos, pTint, pScale, Rich(2, 1), 0.6f * pTime);
        }
    }
}
