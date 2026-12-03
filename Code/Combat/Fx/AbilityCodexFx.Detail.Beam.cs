using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        private static void DetailBeam(Actor pCaster, Vector2 pPos, Color pTint, CodexStageFx pFx, float pScale, float pTime)
        {
            if (pFx == null) return;

            // 外层 SpawnDetail 已延迟到 ImpactDelay，这里用相对错峰表达"贯穿亮心→能量外泄→碎屑飞溅"。
            // 焦痕残留（HandScorch 路径划痕）归 Impact 段 SpawnScorchLine，本细节层只做落点瞬态碎屑，不叠残留痕迹。

            // 来向偏置：以施法者→落点的方向为中线做窄扇散射；pCaster 为 null 或位移近零（零向量）时门面自动回落全向。
            Vector2 from = pCaster != null ? FxAnchors.Of(pCaster, pPos) : pPos;
            Vector2 delta = pPos - from;
            Vector2 dir = delta.sqrMagnitude > 1e-4f ? delta.normalized : Vector2.zero;
            const float beamCone = 1.05f;

            // 1. 贯穿瞬间：白核 + 命中星形，命中一刻的"亮心"
            CombatFxDirector.Schedule(0f, delegate
            {
                try
                {
                    CoreFlash(pPos, pTint, pScale * 0.8f, 0.24f * pTime);
                    HitStarBurst(pPos, pTint, pScale, Rich(3, 2), 0.45f * pTime);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[CodexFx] beam detail " + e.Message); }
            });

            // 2. 能量外泄：高速火花（满量 6 / 低配 3），沿来向窄扇迸溅，给命中一刻一记冲击感
            CombatFxDirector.Schedule(0.03f, delegate
            {
                try
                {
                    DirectionalSparkBurst(pPos, pTint, pScale, Rich(6, 3), dir, beamCone, 5.0f, 0.5f * pTime);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[CodexFx] beam detail " + e.Message); }
            });

            // 3. 落点碎屑：少量碎屑飞溅（满量 3 / 低配 2），瞬态抛物线弹片，不留贴地残留
            CombatFxDirector.Schedule(0.06f, delegate
            {
                try
                {
                    DirectionalDebrisBurst(pPos, pTint, pScale, Rich(3, 2), dir, beamCone, 0.5f * pTime);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[CodexFx] beam detail " + e.Message); }
            });
        }
    }
}
