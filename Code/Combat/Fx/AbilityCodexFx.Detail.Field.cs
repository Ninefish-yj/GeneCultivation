using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        private static void DetailField(Vector2 pPos, Color pTint, CodexStageFx pFx, float pScale, float pTime)
        {
            if (pFx == null) return;

            // Field 是持续铺开的领域，不是一次性爆发，细节偏"铺地气浪 + 缓慢浮尘"，不炸裂。
            // 1. 铺开瞬间：尘埃向四周散开，表现"领域落地铺开"（满量 4 / 低配 2）
            DustPuff(pPos, pTint, pScale, Rich(4, 2), 1.0f * pTime);

            // 2. 边界微光：柔和光晕（1 颗）
            GlowHalo(pPos, pTint, pScale * 0.8f, 0.5f * pTime);

            // 3. 偶发火星：少量慢速火花（满量 3 / 低配 2）
            SparkBurst(pPos, pTint, pScale, Rich(3, 2), 1.8f, 0.6f * pTime);
        }
    }
}
