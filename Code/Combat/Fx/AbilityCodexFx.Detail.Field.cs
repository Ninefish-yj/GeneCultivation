using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        private static void DetailField(Vector2 pPos, Color pTint, CodexStageFx pFx, float pScale, float pTime)
        {
            if (pFx == null) return;

            // Field 是持续铺开的领域，不是一次性爆发，细节偏"贴地浮尘 + 中心柔辉"，不炸裂。
            // 1. 弥漫浮尘：柔点在原位缓慢上浮缓散（门面 DustPuff 为上浮扩散，并非径向外推；外推口径见上交项）；计数/寿命走共享预算助手对齐信封。
            DustPuff(pPos, pTint, pScale, DetailDustCount(pFx, 4, 2), DetailDustLife(pFx, pTime));

            // 2. 中心柔辉：柔光光晕一闪即散；领域外轮廓边界环已由 Impact 段 SpawnFieldRing 负责，此处不叠环。
            GlowHalo(pPos, pTint, pScale * 0.8f, 0.5f * pTime);
        }
    }
}
