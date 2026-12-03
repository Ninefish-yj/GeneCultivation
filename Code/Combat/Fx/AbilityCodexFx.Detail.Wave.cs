using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        private static void DetailWave(Vector2 pPos, Color pTint, CodexStageFx pFx, float pScale, float pTime)
        {
            // Wave 是贴地径向冲击波：主形态 SpawnWave 已铺三圈错开延迟的扩散环，Impact 段另有
            // 落地环 + 余震环 + 落地尘；细节层只补波前推进的亮心/火星/浮尘，不再叠任何二次环。
            // 相位错峰对齐主形态三圈延迟节奏（DetailBurst/DetailBeam 同款嵌套 Schedule）。

            // 1. 波心一亮：从起波点一记白热核心。
            CombatFxDirector.Schedule(0f, delegate
            {
                try
                {
                    CoreFlash(pPos, pTint, pScale * 0.7f, 0.22f * pTime);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[CodexFx] wave detail " + e.Message); }
            });

            // 2. 波前火星：以上抛方向(Vector2.up)为中线、±0.61rad 扇形迸溅的小火花，给扩散边缘加灼热感。
            CombatFxDirector.Schedule(0.03f, delegate
            {
                try
                {
                    DirectionalSparkBurst(pPos, pTint, pScale, Rich(4, 2), Vector2.up, 1.22f, 3.5f, 0.5f * pTime);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[CodexFx] wave detail " + e.Message); }
            });

            // 3. 贴地浮尘：柔点缓慢上浮缓散（门面 DustPuff 为上浮扩散，并非径向外推；外推口径见上交项）。
            CombatFxDirector.Schedule(0.06f, delegate
            {
                try
                {
                    DustPuff(pPos, pTint, pScale, DetailDustCount(pFx, 4, 2), DetailDustLife(pFx, pTime));
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[CodexFx] wave detail " + e.Message); }
            });
        }
    }
}
