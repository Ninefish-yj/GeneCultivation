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

            // 2. 尘土上抛：碎屑 + 尘埃（Rich 满量 5+3 / 低配 3+2）
            DebrisBurst(pPos, pTint, pScale, Rich(5, 3), 0.6f * pTime);
            DustPuff(pPos, pTint, pScale, Rich(3, 2), 0.9f * pTime);

            // 3. 火星：向上炸开的火花（Rich 满量 3 / 低配 2）
            SparkBurst(pPos, pTint, pScale, Rich(3, 2), 3.0f, 0.5f * pTime);
        }
    }
}
