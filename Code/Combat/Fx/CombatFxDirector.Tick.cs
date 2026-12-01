
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {

        internal sealed class DashState
        {
            public float OriginX;
            public float Peak;
            public float Timer;
            public float Dur;
        }

        internal static readonly Dictionary<Actor, DashState> _dashes = new Dictionary<Actor, DashState>();
        private static readonly List<Actor> _dashDeadBuf = new List<Actor>(8);

        internal static void ActorDash(Actor a, Vector2 dir, float dist, float dur = 0.18f)
        {
            if (a == null || dir.sqrMagnitude < 0.0001f) return;
            if (_dashes.TryGetValue(a, out var cur))
            {
                a.move_jump_offset = new Vector2(cur.OriginX, a.move_jump_offset.y);
            }
            Vector2 norm = dir.normalized;
            _dashes[a] = new DashState
            {
                OriginX = a.move_jump_offset.x,
                Peak = norm.x * dist,
                Timer = dur,
                Dur = dur
            };
            a.move_jump_offset = new Vector2(_dashes[a].OriginX + _dashes[a].Peak, a.move_jump_offset.y);
        }

        private static void TickDashes(float dt)
        {
            if (_dashes.Count == 0) return;
            List<Actor> dead = _dashDeadBuf;
            dead.Clear();
            foreach (var kv in _dashes)
            {
                Actor a = kv.Key;
                DashState s = kv.Value;
                if (a == null || !a.isAlive())
                {
                    dead.Add(kv.Key);
                    continue;
                }
                s.Timer -= dt;
                float t = s.Dur > 0f ? Mathf.Clamp01(s.Timer / s.Dur) : 0f;
                a.move_jump_offset = new Vector2(s.OriginX + s.Peak * t, a.move_jump_offset.y);
                if (s.Timer <= 0f) dead.Add(kv.Key);
            }
            for (int i = 0; i < dead.Count; i++) _dashes.Remove(dead[i]);
            dead.Clear();
        }


        internal static void Tick()
        {
            if (_ascendVeilTimer > 0f)
            {
                _ascendVeilTimer -= Mathf.Min(Time.unscaledDeltaTime, 0.05f);
                if (_ascendVeilTimer <= 0f)
                {
                    CombatFxCinema.Undim(0.8f);
                }
            }
            long tSched = Code.Core.PerfMeter.Begin();
            try { TickScheduled(); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxScheduled, tSched); }
            long tDash = Code.Core.PerfMeter.Begin();
            try { TickDashes(Time.unscaledDeltaTime); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxDash, tDash); }
            long tSpot = Code.Core.PerfMeter.Begin();
            try { CombatSpotlight.Tick(); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxSpotlight, tSpot); }
            try { BreakthroughCameraFx.Tick(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] BreakthroughCameraFx: " + e.Message); }
            ScreenFxLayer.Tick();
            long tAura = Code.Core.PerfMeter.Begin();
            try { DomainAuraFx.Tick(); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxDomainAura, tAura); }
            long tField = Code.Core.PerfMeter.Begin();
            try { DomainFieldFx.Tick(); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxDomainAura, tField); }
            long tDom = Code.Core.PerfMeter.Begin();
            try { Code.Realm.DSDomainSystem.TickAuras(); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxDomainPulse, tDom); }
            Code.Integration.WorldfallBridge.DeferredTick();
            long tRead = Code.Core.PerfMeter.Begin();
            try { Code.Combat.AI.CombatRead.Tick(Time.unscaledDeltaTime); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxCombatRead, tRead); }

            try { ParticleFieldDirector.Tick(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] ParticleFieldDirector: " + e.Message); }
            try { ForceFieldDirector.Tick(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] ForceFieldDirector: " + e.Message); }
            try { TrailSystem.Tick(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] TrailSystem: " + e.Message); }
            try { DragonSerpentFx.Tick(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] DragonSerpentFx: " + e.Message); }
            try { UltimateDirector.Tick(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] UltimateDirector: " + e.Message); }
            try { Code.Combat.Moves.MoveScript.Tick(Time.unscaledDeltaTime); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] MoveScript: " + e.Message); }
            try { AmbientDirector.Tick(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] AmbientDirector: " + e.Message); }

            if (Time.unscaledTime - _lastHitCooldownPrune > 60f)
            {
                _lastHitCooldownPrune = Time.unscaledTime;
                if (_hitCooldown.Count > 0)
                {
                    var dead = new List<Actor>();
                    foreach (var kv in _hitCooldown)
                    {
                        if (kv.Key == null || !kv.Key.isAlive()) dead.Add(kv.Key);
                    }
                    for (int i = 0; i < dead.Count; i++)
                    {
                        _hitCooldown.Remove(dead[i]);
                    }
                }
            }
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
            BreakthroughCameraFx.Cancel();
            CombatFxHitStop.Clear();
            DomainAuraFx.Clear();
            DomainFieldFx.Clear();
            RealmAuraFx.Clear();
            ParticleFieldDirector.Clear();
            ForceFieldDirector.Clear();
            TrailSystem.Clear();
            Code.Combat.DSTerrainDestruction.ClearRuntimeCaches();
            DragonSerpentFx.Clear();
            CelestialAuraFx.Clear();
            CosmicDomainFx.Clear();
            DharmaFx.Clear();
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
            HolyJudgmentFx.Clear();
            UltimateDirector.Clear();
            AmbientDirector.Clear();
            Code.Realm.DSDomainSystem.ClearActive();
            Code.Realm.AbilityCodex.AbilityCostLedger.Clear();
            Code.Realm.AbilityCodex.AbilityShift.Clear();
            CombatFxCinema.Clear();
            ScreenFxLayer.Clear();
            CombatSpotlight.Clear();
            CombatNarrative.Clear();
            foreach (var kv in _dashes)
            {
                if (kv.Key != null)
                    kv.Key.move_jump_offset = new Vector2(kv.Value.OriginX, kv.Key.move_jump_offset.y);
            }
            _dashes.Clear();
            _hitCooldown.Clear();
            _ascendVeilTimer = 0f;
        }
    }
}
