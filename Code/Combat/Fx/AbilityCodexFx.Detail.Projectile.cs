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

            // 2) 反溅：火花 + 碎屑（工具径向散射，天然覆盖来向反方向）
            SparkBurst(pPos, pTint, pScale, Rich(6, 3), 3.5f, 0.45f * pTime);
            DebrisBurst(pPos, pTint, pScale, Rich(4, 2), 0.55f * pTime);

            // 3) 气浪：尘埃上浮扩散
            DustPuff(pPos, pTint, pScale, Rich(2, 1), 0.7f * pTime);
        }
    }
}
