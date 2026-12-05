using System;
using HarmonyLib;
using UnityEngine;

namespace Code.Combat.Fx
{
    [HarmonyPatch(typeof(MapBox), "checkMainSimulationUpdate")]
    public static class CombatFxFramePatch
    {
        internal static bool Skipped;

        // 特效收敛：持续氛围光环（天光/宇宙/法相/战斗/境界）不再常驻渲染，
        // 把视觉资源集中给“技能 + 突破演出”。改为 true 可恢复旧的光环氛围。
        internal static bool EnableAmbientAuras = false;

        private static float _lastTickReal = -1f;
        private static int _frameCounter = 0;

        private static bool Prefix()
        {
            try
            {
                if (Code.Core.AnnualTickManager.IsHighSpeed)
                {
                    Skipped = false;
                    return true;
                }
                Skipped = CombatFxHitStop.Active || CombatFxCinema.SkipFrame();
                return !Skipped;
            }
            catch
            {
                Skipped = false;
                return true;
            }
        }

        private static void Postfix()
        {
            try
            {
                if (Code.Core.Safe.PanicMode) { Code.Core.BootTrace.Beat("frame-panic"); return; }
                try
                {
                    string ws = "paused=" + (World.world != null && World.world.isPaused() ? 1 : 0);
                    if (World.world != null && World.world.units != null)
                        ws += " units=" + World.world.units.units_only_alive.Count;
                    Code.Core.BootTrace.Beat("frame " + ws);
                }
                catch (System.Exception) { Code.Core.BootTrace.Beat("frame"); }
                float nowReal = Time.unscaledTime;
                float elapsed = _lastTickReal < 0f ? 0f : Mathf.Max(0f, nowReal - _lastTickReal);
                _lastTickReal = nowReal;

                try { CombatFxHitStop.Tick(); } catch (System.Exception e) { Code.Core.Safe.Report("FxHitStop", e); }
                try { CombatFxCinema.Tick(); } catch (System.Exception e) { Code.Core.Safe.Report("FxCinema", e); }
                float dt = Skipped || World.world == null || World.world.isPaused()
                    ? 0f
                    : Mathf.Min(elapsed, 0.05f) * CombatFxCinema.Rate;
                bool highSpeed = Code.Core.AnnualTickManager.IsHighSpeed;

                int fxStride = highSpeed ? 4 : 1;
                if (fxStride == 1 || (Time.frameCount % fxStride) == 0)
                {
                    float step = Mathf.Min(dt * fxStride, 0.2f);
                    long fxT0 = Code.Core.PerfMeter.Begin();
                    try { CombatFxCore.Update(step, CombatFxCinema.Dt * fxStride); }
                    catch (System.Exception e) { Code.Core.Safe.Report("CombatFx.core", e); }
                    try { Code.Realm.AbilityCodex.AbilitySystemManager.Tick(step); }
                    catch (System.Exception e) { Code.Core.Safe.Report("AbilitySystem", e); }
                    finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxCore, fxT0); }
                }

                if (!highSpeed)
                {
                    if (EnableAmbientAuras)
                    {
                        try { CelestialAuraFx.Tick(dt); }
                        catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                        try { CosmicDomainFx.Tick(dt); }
                        catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                        try { DharmaFx.Tick(dt); }
                        catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    }
                    try { ElementDoomFx.Tick(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    try { BeastAvatarFx.Tick(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    try { BloodOceanFx.Tick(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    try { SpiritSenseFx.Tick(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    try { MindAbyssFx.Tick(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    try { SpaceTearFx.Tick(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    try { Code.Combat.Fx.Inscription.InscriptionRingFx.Tick(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    try { TimeFreezeFx.Tick(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    try { LifeBloomFx.Tick(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    try { DeathFerryFx.Tick(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    try { FateVerdictFx.Tick(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    try { MachineFloodFx.Tick(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    try { ConceptNullFx.Tick(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    try { HolyJudgmentFx.Tick(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }

                try { FxGovernor.Tick(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                if (!highSpeed)
                {
                    try { Code.Combat.Moves.CombatMovePose.Tick(dt); } catch (System.Exception e) { Code.Core.Safe.Report("MovePose", e); }
                    try { Code.Combat.Moves.CombatImpactPose.Tick(dt); } catch (System.Exception e) { Code.Core.Safe.Report("ImpactPose", e); }
                }

                _frameCounter++;
                if (!highSpeed && _frameCounter % 3 == 0)
                {
                    long dirT0 = Code.Core.PerfMeter.Begin();
                    try
                    {
                        try { CombatFxDirector.Tick(); }
                        catch (System.Exception e) { Code.Core.Safe.Report("CombatFx.tick", e); }
                        long balT0 = Code.Core.PerfMeter.Begin();
                        try
                        {
                            try { Code.Combat.CombatBalance.StepSkirmish(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                            try { Code.Combat.CombatBalance.StepSeparation(UnityEngine.Time.realtimeSinceStartup); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                        }
                        finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.Balance, balT0); }

                        long auraT0 = Code.Core.PerfMeter.Begin();
                        try
                        {
                            if (EnableAmbientAuras)
                            {
                                try { Code.Combat.Fx.CombatAuraFx.EnsureForAllHighTier(UnityEngine.Time.realtimeSinceStartup); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                                try { Code.Combat.Fx.CombatAuraFx.Tick(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                                try { Code.Combat.Fx.RealmAuraFx.Tick(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                            }
                            try { Code.Combat.Fx.CombatAuraFx.Prune(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                            try { Code.Combat.VirtualWeaponSystem.SweepDroppedBlades(UnityEngine.Time.realtimeSinceStartup); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                        }
                        finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxAura, auraT0); }

                        try { Code.Realm.Prototype.SummonEngine.Tick(dt); } catch (System.Exception e) { Code.Core.Safe.Report("SummonEngine", e); }
                        try { Code.Combat.Moves.CombatMoveDirector.Tick(dt); } catch (System.Exception e) { Code.Core.Safe.Report("MoveDirector", e); }
                        long brainT0 = Code.Core.PerfMeter.Begin();
                        try { Code.Combat.AI.CombatBrain.Tick(dt); }
                        catch (System.Exception e) { Code.Core.Safe.Report("CombatBrain", e); }
                        finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.BrainAI, brainT0); }
                    }
                    finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxDirector, dirT0); }
                }
                if (World.world == null && CombatFxCore.Live > 0)
                {
                    CombatFxDirector.ClearAll();
                    Code.Realm.Prototype.SummonEngine.ClearAll();
                    Code.Combat.Moves.CombatMoveDirector.ClearAll();
                    Code.Combat.Moves.CombatMovePose.ClearAll();
                    Code.Combat.Moves.CombatImpactPose.ClearAll();
                }
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("CombatFx.frame", e);
            }
        }
    }
}
