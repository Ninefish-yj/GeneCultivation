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
            if (!(Code.Data.CultivationData.IsAscended(victim) || Code.Realm.Prototype.PrototypeRegistry.HasPrototype(victim))) return;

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
    }
}
