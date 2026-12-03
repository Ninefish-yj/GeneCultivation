using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        // Projectile 本体的飞行表现由 SpawnProjectile 负责，这里只补命中落点的次级细节：
        // 白核 + 命中星形 → 反溅火花/碎屑 → 尘埃气浪，让"被打中的瞬间"有东西撞上的质感。
        private static void DetailProjectile(Actor pCaster, Vector2 pPos, Color pTint, CodexStageFx pFx, float pScale, float pTime)
        {
            if (pFx == null) return;

            // 1) 命中瞬间：白热核心 + 命中星形崩散
            CoreFlash(pPos, pTint, pScale * 0.7f, 0.22f * pTime);
            HitStarBurst(pPos, pTint, pScale, Rich(3, 2), 0.4f * pTime);

            // 2) 反溅：火花 + 碎屑，沿来向窄扇（1.05 弧度，约 60°）偏置；
            //    pCaster 为 null 或退化为零向量时门面自动回落全向。
            //    火花速度对齐单体打击落点（Slash 4.0），体现飞弹抵达时的动能，而非冲击波推土的慢散。
            Vector2 from = pCaster != null ? FxAnchors.Of(pCaster, pPos) : pPos;
            Vector2 delta = pPos - from;
            Vector2 dir = delta.sqrMagnitude > 1e-4f ? delta.normalized : Vector2.zero;
            DirectionalSparkBurst(pPos, pTint, pScale, Rich(6, 3), dir, 1.05f, 4.0f, 0.45f * pTime);
            DirectionalDebrisBurst(pPos, pTint, pScale, Rich(4, 2), dir, 1.05f, 0.55f * pTime);

            // 3) 气浪：尘埃上浮扩散；计数/寿命走共享预算助手对齐信封
            DustPuff(pPos, pTint, pScale, DetailDustCount(pFx, 2, 1), DetailDustLife(pFx, pTime));
        }
    }
}
