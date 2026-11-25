// ============================================================
// 文件: Effects/DeathEffect.cs
// 归属: CombatFxDirector（战斗演出门面，partial）
// 职责: 死亡爆发。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        public static void DeathBurst(Actor victim)
        {
            if (victim == null) return;
            if (!Code.Core.PerfGovernor.FxAllowed) return;
            if (Code.Core.AnnualTickManager.IsHighSpeed) return;
            if (!(Code.Data.CultivationData.IsAscended(victim) || Code.Realm.AbilityCodex.AbilityCodexIdentity.Has(victim))) return;

            float now = Time.unscaledTime;
            if (now - _lastDeathBurstTime < 0.08f) return;   // 大规模死亡风暴时只保留少量收尾
            _lastDeathBurstTime = now;

            int tier = Code.Data.CultivationData.GetRealmTier(victim);
            int fxTier = Mathf.Clamp(tier, 1, 13);
            Vector2 pos;
            try { pos = AnchorOf(victim, victim.current_position); }
            catch { return; }
            if (!CombatFxCore.OnScreen(pos, 0.6f)) return;

            try { SpellBurst(victim, pos, fxTier); } catch (Exception e) { Code.Core.DSDebug.Verbose("[CombatFx] DeathBurst: " + e.Message); }
            if (fxTier >= 6)
            {
                try { Shockwave(pos, 2f + fxTier * 0.45f); } catch (Exception e) { Code.Core.DSDebug.Verbose("[CombatFx] DeathShockwave: " + e.Message); }
            }
            if (fxTier >= 10)
            {
                HitShake(2500f + fxTier * 220f, fxTier);
            }
        }

        /// <summary>
        /// 单位死亡时立即摘掉其全部贴身特效：跟随粒子（内核）+ 常驻光环 + 状态附着 + 领域法阵 + 循环帧书。
        /// 由死亡钩子同步调用，不依赖每帧 Prune/扫描的延迟兜底，避免长寿命图元残留尸体或原地。
        /// </summary>
        public static void ReleaseActorFx(Actor victim)
        {
            if (victim == null) return;
            try { CombatFxCore.ReleaseActorFx(victim); } catch (Exception e) { Code.Core.DSDebug.Verbose("[CombatFx] ReleaseActorFx core: " + e.Message); }
            try { CombatAuraFx.ClearForActor(victim); } catch (Exception e) { Code.Core.DSDebug.Verbose("[CombatFx] ReleaseActorFx aura: " + e.Message); }
            try { CombatStatusFx.ClearForActor(victim); } catch (Exception e) { Code.Core.DSDebug.Verbose("[CombatFx] ReleaseActorFx status: " + e.Message); }
            try { DomainAuraFx.ClearForActor(victim); } catch (Exception e) { Code.Core.DSDebug.Verbose("[CombatFx] ReleaseActorFx domain: " + e.Message); }
            try { ExternalFxPlayer.ClearForActor(victim); } catch (Exception e) { Code.Core.DSDebug.Verbose("[CombatFx] ReleaseActorFx looped: " + e.Message); }
        }
    }
}
