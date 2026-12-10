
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
            Code.Integration.WorldfallBridge.DeferredTick();
            long tRead = Code.Core.PerfMeter.Begin();
            try { Code.Combat.AI.CombatRead.Tick(Time.unscaledDeltaTime); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxCombatRead, tRead); }

            try { UltimateDirector.Tick(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] UltimateDirector: " + e.Message); }
            try { Code.Combat.Moves.MoveScript.Tick(Time.unscaledDeltaTime); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] MoveScript: " + e.Message); }
            try { DomainFieldVisual.Tick(Time.unscaledDeltaTime); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] DomainFieldVisual: " + e.Message); }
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
                catch (Exception e) { Code.Core.DSDebug.Verbose("[ScheduledFx] " + e.Message); }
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
            Code.Combat.DSTerrainDestruction.ClearRuntimeCaches();
            Code.Combat.Fx.Inscription.InscriptionRingFx.Clear();
            ElementDoomFx.Clear();
            BeastAvatarFx.Clear();
            BloodOceanFx.Clear();
            SpiritSenseFx.Clear();
            MindAbyssFx.Clear();
            SpaceTearFx.Clear();
            TimeFreezeFx.Clear();
            LifeBloomFx.Clear();
            DeathFerryFx.Clear();
            FateVerdictFx.Clear();
            MachineFloodFx.Clear();
            ConceptNullFx.Clear();
            UltimateDirector.Clear();
            DomainFieldVisual.Clear();
            Code.Realm.DSDomainSystem.ClearActive();
            Code.Realm.AbilityCodex.AbilityCostLedger.Clear();
            Code.Realm.AbilityCodex.AbilityShift.Clear();
            CombatFxCinema.Clear();
        }
    }
}
