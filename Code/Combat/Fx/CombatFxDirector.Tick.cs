
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {

        internal static void Tick()
        {
            long tSched = Code.Core.PerfMeter.Begin();
            try { TickScheduled(); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxScheduled, tSched); }
            long tRead = Code.Core.PerfMeter.Begin();
            try { Code.Combat.AI.CombatRead.Tick(Time.unscaledDeltaTime); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxCombatRead, tRead); }

            Code.Core.Safe.Run("CombatFxDirector", () => { Code.Combat.Moves.MoveScript.Tick(Time.unscaledDeltaTime); });
        }

        private static void TickScheduled()
        {
            if (_scheduled.Count == 0) return;
            float now = Time.unscaledTime;
            _dueBuf.Clear();
            for (int i = _scheduled.Count - 1; i >= 0; i--)
            {
                if (_scheduledAt[i] <= now)
                {
                    _dueBuf.Add(_scheduled[i]);
                    _scheduled.RemoveAt(i);
                    _scheduledAt.RemoveAt(i);
                }
            }
            if (_dueBuf.Count == 0) return;
            for (int i = 0; i < _dueBuf.Count; i++)
            {
                try { _dueBuf[i](); }
                catch (Exception e) { Code.Core.Safe.Report("CombatFxDirector", e); }
            }
            _dueBuf.Clear();
        }

        public static void ClearAll()
        {
            _scheduled.Clear();
            Code.Combat.Moves.MoveScript.ClearAll();
            _scheduledAt.Clear();
            _dueBuf.Clear();
            CombatFxCore.Clear();
            // 整屏演出能力层：换场/清场时摘掉长轨迹与浪弧瓦片、丢弃地形改写待还原本表（只丢运行态、不回写地形）。
            Code.Combat.Fx.BigFx.BigFxStage.Clear();
            Code.Combat.Fx.BigFx.BigFxCastHook.Reset();
            Code.Combat.TerrainRewrite.TerrainRewriteRuntime.Clear();
            Code.Combat.DSTerrainDestruction.ClearRuntimeCaches();
            Code.Realm.AbilityCodex.AbilityCostLedger.Clear();
            Code.Realm.AbilityCodex.AbilityShift.Clear();
            CombatFxCinema.Clear();
        }
    }
}
