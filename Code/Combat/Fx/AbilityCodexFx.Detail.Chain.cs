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

            // 1. 迸溅瞬间：白热核心 + 命中星形（"打实了"的亮心）；白核尺寸对齐细节层家族下限 0.7
            CoreFlash(pPos, pTint, pScale * 0.7f, 0.2f * pTime);
            HitStarBurst(pPos, pTint, pScale, Rich(3, 2), 0.38f * pTime);

            // 2. 电流跳闪：高速火花，沿来向窄扇（1.05 弧度，约 60°）偏置，拖出电流感；
            //    pCaster 为 null 或退化为零向量时门面自动回落全向。
            Vector2 from = pCaster != null ? FxAnchors.Of(pCaster, pPos) : pPos;
            Vector2 delta = pPos - from;
            Vector2 dir = delta.sqrMagnitude > 1e-4f ? delta.normalized : Vector2.zero;
            DirectionalSparkBurst(pPos, pTint, pScale, Rich(6, 3), dir, 1.05f, 5.5f, 0.45f * pTime);

            // 末端不落地物理碎屑（链丝焦痕由主调度保留），仅白核 + 命中星 + 高速电流火花。
        }
    }
}
