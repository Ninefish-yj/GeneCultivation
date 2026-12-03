using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        private static void DetailSummon(Vector2 pPos, Color pTint, CodexStageFx pFx, float pScale, float pTime)
        {
            // Summon 是"从地里升起东西"：细节聚焦在破土而出的瞬间。
            // 1. 破土白核 + 光晕（各 1 颗）
            CoreFlash(pPos, pTint, pScale * 0.8f, 0.26f * pTime);
            GlowHalo(pPos, pTint, pScale * 1.1f, 0.45f * pTime);

            // 2. 破土碎屑 + 扬尘：碎屑以上抛方向(Vector2.up)为中线、±0.61rad 扇形抛物弹出、受重力下坠，尘埃缓慢上浮扩散（Rich 满量 5+3 / 低配 3+2）
            DirectionalDebrisBurst(pPos, pTint, pScale, Rich(5, 3), Vector2.up, 1.22f, 0.6f * pTime);
            DustPuff(pPos, pTint, pScale, DetailDustCount(pFx, 3, 2), DetailDustLife(pFx, pTime));

            // 3. 火星：以上抛方向(Vector2.up)为中线、±0.61rad 扇形迸溅的火花（Rich 满量 3 / 低配 2）
            DirectionalSparkBurst(pPos, pTint, pScale, Rich(3, 2), Vector2.up, 1.22f, 3.0f, 0.5f * pTime);
        }
    }
}
