using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        private static void DetailChain(Actor pCaster, Vector2 pPos, Color pTint, CodexStageFx pFx, float pScale, float pTime)
        {
            // 电流连锁：细节聚焦在"末端电流迸溅"。
            // 通用工具内部已自带 0.03~0.06s 随机微延迟，迸溅节奏与主表现对齐。

            // 1. 迸溅瞬间：白热核心 + 命中星形（"打实了"的亮心）
            CoreFlash(pPos, pTint, pScale * 0.6f, 0.2f * pTime);
            HitStarBurst(pPos, pTint, pScale, Rich(3, 2), 0.38f * pTime);

            // 2. 电流跳闪：高速火花，拖出电流感
            SparkBurst(pPos, pTint, pScale, Rich(6, 3), 5.5f, 0.45f * pTime);

            // 3. 少量碎屑：受重力下坠的抛物线弹片
            DebrisBurst(pPos, pTint, pScale, Rich(2, 1), 0.5f * pTime);
        }
    }
}
