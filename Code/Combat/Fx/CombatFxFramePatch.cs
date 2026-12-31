using System;
using HarmonyLib;
using UnityEngine;

namespace Code.Combat.Fx
{
    [HarmonyPatch(typeof(MapBox), nameof(MapBox.checkMainSimulationUpdate))]
    public static class CombatFxFramePatch
    {
        internal static bool Skipped;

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
                Skipped = CombatFxCinema.SkipFrame();
                return !Skipped;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("CombatFx", __safeEx); Skipped = false; return true; }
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
                    ws += " px=" + PxStage.LiveCount + " pk=" + PxStage.PeakCount
                        + " ev=" + PxStage.EvictCount + " dr=" + PxStage.DropCount;
                    Code.Core.BootTrace.Beat("frame " + ws);
                }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("CombatFx", __safeEx); Code.Core.BootTrace.Beat("frame"); }
                float nowReal = Time.unscaledTime;
                float elapsed = _lastTickReal < 0f ? 0f : Mathf.Max(0f, nowReal - _lastTickReal);
                _lastTickReal = nowReal;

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
                    try { Code.Combat.Fx.PxStage.Tick(step); }
                    catch (System.Exception e) { Code.Core.Safe.Report("PxStage", e); }
                    // 整屏演出能力层（长轨迹 / 浪弧 / 地形改写批处理）：与像素舞台同一帧拍推进，不另起轮询。
                    Code.Combat.Fx.BigFx.BigFxStage.Tick(step);
                    Code.Combat.TerrainRewrite.TerrainRewriteRuntime.Tick(step);
                    try { Code.Combat.Fx.PxPassiveFx.Tick(step); }
                    catch (System.Exception e) { Code.Core.Safe.Report("PxPassive", e); }
                    try { Code.Combat.Moves.UltimateDirector.Tick(step); }
                    catch (System.Exception e) { Code.Core.Safe.Report("UltimateDirector", e); }
                    finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxCore, fxT0); }
                }

                if (!highSpeed)
                {
                    try { Code.Combat.Moves.ActorMotion.Tick(dt); } catch (System.Exception e) { Code.Core.Safe.Report("ActorMotion", e); }
                    try { Code.Combat.Moves.ActorPosture.Tick(dt); } catch (System.Exception e) { Code.Core.Safe.Report("ActorPosture", e); }
                    try { Code.Combat.Moves.ActionShow.Tick(dt); } catch (System.Exception e) { Code.Core.Safe.Report("ActionShow", e); }
                    try { Code.Combat.Moves.CombatImpactPose.Tick(dt); } catch (System.Exception e) { Code.Core.Safe.Report("ImpactPose", e); }
                    try { Code.Combat.Moves.TechniqueDemo.Tick(dt); } catch (System.Exception e) { Code.Core.Safe.Report("TechniqueDemo", e); }
                }

                // 决斗台运行态（战斗手感升级 · 样板 A）：锁敌/收圈/裁决。只做两个单位的轻量检查，不跟高倍速门禁走。
                try { Code.Combat.Duel.DuelArenaService.Tick(); }
                catch (System.Exception e) { Code.Core.Safe.Report("DuelArena", e); }
                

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
                            Code.Core.Safe.Run("CombatFx", () => { Code.Combat.CombatBalance.StepSkirmish(dt); });
                            Code.Core.Safe.Run("CombatFx", () => { Code.Combat.CombatBalance.StepSeparation(UnityEngine.Time.realtimeSinceStartup); });
                        }
                        finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.Balance, balT0); }

                        long auraT0 = Code.Core.PerfMeter.Begin();
                        try
                        {
                            Code.Core.Safe.Run("CombatFx", () => { Code.Combat.VirtualWeaponSystem.SweepDroppedBlades(UnityEngine.Time.realtimeSinceStartup); });
                        }
                        finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxAura, auraT0); }

                        try { Code.Realm.Prototype.SummonEngine.Tick(dt); } catch (System.Exception e) { Code.Core.Safe.Report("SummonEngine", e); }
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
                    Code.Combat.Moves.CombatImpactPose.ClearAll();
                }
                if (World.world == null)
                {
                    Code.Combat.Moves.ActorMotion.ClearAll();
                    Code.Combat.Moves.ActorPosture.CancelAll();
                    Code.Combat.Moves.ActionShow.CancelAll();
                    Code.Combat.Moves.TechniqueDemo.ClearAll();
                    Code.Combat.Duel.DuelArenaService.ClearAll();
                    Code.Combat.Fx.CombatHitStop.Clear();
                    Code.Combat.Moves.UltimateDirector.Clear();
                }
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("CombatFx.frame", e);
            }
        }
    }
}
