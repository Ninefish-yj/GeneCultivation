using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        private static void DetailBurst(Vector2 pPos, Color pTint, CodexStageFx pFx, float pScale, float pTime)
        {
            // 外层 SpawnDetail 已延迟到 ImpactDelay，这里用相对错峰表达"核心→火花→碎屑尘埃"的递进。

            // 1. 即时：白热核心 + 光晕，命中瞬间一记"亮心"
            CombatFxDirector.Schedule(0f, delegate
            {
                try
                {
                    CoreFlash(pPos, pTint, pScale * 0.9f, 0.28f * pTime);
                    GlowHalo(pPos, pTint, pScale * 1.2f, 0.4f * pTime);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[CodexFx] burst detail " + e.Message); }
            });

            // 2. 紧随：火花 + 命中星形，径向崩散
            CombatFxDirector.Schedule(0.035f, delegate
            {
                try
                {
                    SparkBurst(pPos, pTint, pScale, Rich(7, 4), 4.5f, 0.5f * pTime);
                    HitStarBurst(pPos, pTint, pScale, Rich(3, 2), 0.45f * pTime);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[CodexFx] burst detail " + e.Message); }
            });

            // 3. 稍慢：碎屑 + 尘埃，铺一层气浪收尾
            CombatFxDirector.Schedule(0.075f, delegate
            {
                try
                {
                    DebrisBurst(pPos, pTint, pScale, Rich(5, 3), 0.6f * pTime);
                    DustPuff(pPos, pTint, pScale, DetailDustCount(pFx, 3, 2), DetailDustLife(pFx, pTime));
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[CodexFx] burst detail " + e.Message); }
            });
        }
    }
}
