using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        private static void DetailBeam(Actor pCaster, Vector2 pPos, Color pTint, CodexStageFx pFx, float pScale, float pTime)
        {
            if (pFx == null) return;

            // 外层 SpawnDetail 已延迟到 ImpactDelay，这里用相对错峰表达"贯穿亮心→能量外泄→焦痕碎屑"。

            // 1. 贯穿瞬间：白核 + 光晕（各 1 颗），命中一刻的"亮心"
            CombatFxDirector.Schedule(0f, delegate
            {
                try
                {
                    CoreFlash(pPos, pTint, pScale * 0.8f, 0.24f * pTime);
                    GlowHalo(pPos, pTint, pScale * 1.0f, 0.4f * pTime);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[CodexFx] beam detail " + e.Message); }
            });

            // 2. 能量外泄：高速火花（满量 6 / 低配 3），沿贯穿方向的冲击感
            CombatFxDirector.Schedule(0.03f, delegate
            {
                try
                {
                    SparkBurst(pPos, pTint, pScale, Rich(6, 3), 5.0f, 0.5f * pTime);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[CodexFx] beam detail " + e.Message); }
            });

            // 3. 焦痕碎屑：落点少量碎屑飞溅（满量 3 / 低配 2）
            CombatFxDirector.Schedule(0.06f, delegate
            {
                try
                {
                    DebrisBurst(pPos, pTint, pScale, Rich(3, 2), 0.5f * pTime);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[CodexFx] beam detail " + e.Message); }
            });
        }
    }
}
