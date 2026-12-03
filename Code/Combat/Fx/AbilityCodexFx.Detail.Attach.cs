using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        private static void DetailAttach(Actor pCaster, Vector2 pPos, Color pTint, CodexStageFx pFx, float pScale, float pTime)
        {
            if (pFx == null) return;

            // Attach 是贴身持续附着（与 Buff/Field 同属非蓄力持续形态），细节偏持续/低亮：
            // 主形态已由 FollowActor 主图 + 两圈周期 Shocks 承担"在挂着"的证据，这里只补
            // 一枚中心柔辉 + 缓慢上浮微粒；不堆一次性命中反馈。

            // 贴上一瞬：中心柔辉低亮标记，口径对齐 Buff/Field 开口
            GlowHalo(pPos, pTint, pScale * 0.9f, 0.5f * pTime);

            // 浮尘：柔点缓慢上浮，如附着微粒持续弥散；计数/寿命走共享预算助手对齐信封。
            DustPuff(pPos, pTint, pScale, DetailDustCount(pFx, 3, 2), DetailDustLife(pFx, pTime));
        }
    }
}
