// ============================================================
// 战斗表现层·帧驱动（v0.18.47）
// 拦截原版世界模拟入口 MapBox.checkMainSimulationUpdate：
//   Prefix  —— 击停/冻结/慢动作空帧时返回 false，跳过世界模拟
//   Postfix —— 每帧驱动演出链（HitStop 倒计时、Cinema 计时、
//              粒子更新、导演定时器），并懒清理已销毁世界
// 拦截世界模拟以驱动演出链（击停/冻结/慢动作）。
// ============================================================
using System;
using HarmonyLib;
using UnityEngine;

namespace Code.Combat.Fx
{
    [HarmonyPatch(typeof(MapBox), "checkMainSimulationUpdate")]
    public static class CombatFxFramePatch
    {
        /// <summary>本帧世界模拟是否被跳过（演出仍在继续）。</summary>
        internal static bool Skipped;

        /// <summary>上次演出驱动时刻（真实时间）。倍速=每帧多次调用本方法，用它把 dt 收敛为真实帧间隔。</summary>
        private static float _lastTickReal = -1f;
        private static int _frameCounter = 0;   // v0.45.6：帧计数器，非核心系统每3帧跑一次

        private static bool Prefix()
        {
            try
            {
                // v0.47.3：高倍速下不允许整帧跳模拟。
                // 原来 HitStop/Cinema 会让 Prefix 返回 false 直接跳掉一帧的 ticks，
                // 倍速越高丢的模拟进度越多（10000x 下一次 0.16s 击停 = 丢掉十几帧 × 每帧 N 个 tick）。
                if (Code.Core.AnnualTickManager.IsHighSpeed)
                {
                    Skipped = false;
                    return true;
                }
                // v0.28.0：不再"世界冻结"，改成**交替跳帧**的慢速余韵（跳一半 = 半速），保留电影化独占
                Skipped = CombatFxHitStop.Active || CombatFxCinema.SkipFrame();   // v0.28.6：恢复整帧冻结（交替跳帧会让动画与伤害错位）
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
                // v0.21.12 倍速闪退根因修复：原版倍速 = 每帧多次调用 checkMainSimulationUpdate，
                // 若每次都用 Time.deltaTime，演出链（冷却/姿态/粒子）会被 N 倍加速、招式与地形
                // 破坏在模拟时间轴上成倍密集。改为按"距上次驱动"的真实间隔收敛——每真实帧只
                // 驱动一次，演出跟随真实时间，倍速下不再叠加。
                if (Code.Core.Safe.PanicMode) { Code.Core.BootTrace.Beat("frame-panic"); return; }   // v0.47.51：熔断后不再跑演出/战斗
                // v0.47.56：心跳带上世界状态——区分"欢迎界面暂停期"与"开始模拟后"（关欢迎界面即解除暂停）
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
                // 模拟时间步：击停/冻结/暂停时为 0（普通粒子冻结；Cine 粒子用 Cinema.Dt 继续）
                float dt = Skipped || World.world == null || World.world.isPaused()
                    ? 0f
                    : Mathf.Min(elapsed, 0.05f) * CombatFxCinema.Rate;
                // v0.41.0：拆开 try/catch，单个子系统抛异常（如 Collection was modified）不再中断整帧
                // v0.45.3 高倍速极致优化：>50倍速时完全跳过每帧演出/战斗系统，只保留核心结算，
                // 用户开高倍速是为了看世界演化，不是看战斗演出，演出全跳才能10000倍速不卡
                bool highSpeed = Code.Core.AnnualTickManager.IsHighSpeed;

                // v0.47.0：高倍速下粒子改为每 4 帧更新一次（时间步 ×4），省掉 3/4 的 Transform/颜色写入；
                // 高倍速下画面本就是快进的，观感无差别。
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

                // v1.0.5：星辰绕身必须逐帧驱动——放进下面"每 3 帧一次"的光环块会让公转一顿一顿
                if (!highSpeed)
                {
                    try { CelestialAuraFx.Tick(dt); }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    // v1.0.6：领域星云（深空盘/星云带/天体/流星）同样逐帧，星云带旋转与流星靠它推进
                    try { CosmicDomainFx.Tick(dt); }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    // v1.0.7：成道法相（一次性演出，飘带摆动与生长靠逐帧推进）
                    try { DharmaFx.Tick(dt); }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }

                // v0.46.0：特效分级降级计时器
                try { FxGovernor.Tick(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                // v0.59.27：姿态层改为每帧驱动（原在下面"非核心系统每 3 帧一次"的块里）。
                //   那个块给的是单帧 elapsed，等于时间轴只跑 1/3 速度——0.46s 的击飞被拉成 ~1.4s；
                //   而且 move_jump_offset 每 3 帧才写一次，动作是 3 帧一跳；更糟的是
                //   CombatMovePose.Apply 会先把偏移置到峰值、等下一次 Tick 才纠正，
                //   起手最多 3 帧停在峰值（正是 v0.59.21 要消掉的"闪一下"）。
                //   两个字典只装"当前正在做动作/挨打"的单位，常态个位数，每帧跑可忽略。
                if (!highSpeed)
                {
                    try { Code.Combat.Moves.CombatMovePose.Tick(dt); } catch (System.Exception e) { Code.Core.Safe.Report("MovePose", e); }      // v0.21.5 招式动作姿态
                    try { Code.Combat.Moves.CombatImpactPose.Tick(dt); } catch (System.Exception e) { Code.Core.Safe.Report("ImpactPose", e); }    // v0.21.11 受击反应姿态
                }

                // v0.45.6：非核心系统每3帧跑一次，人口多了也不卡
                _frameCounter++;
                if (!highSpeed && _frameCounter % 3 == 0)
                {
                    long dirT0 = Code.Core.PerfMeter.Begin();
                    try
                    {
                        try { CombatFxDirector.Tick(); }
                        catch (System.Exception e) { Code.Core.Safe.Report("CombatFx.tick", e); }
                        // v0.28.93：碰撞分离 / 交手节奏 / 常驻法阵自愈，都挂在这里驱动（此前调用链缺失）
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
                            try { Code.Combat.Fx.CombatAuraFx.EnsureForAllHighTier(UnityEngine.Time.realtimeSinceStartup); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                            try { Code.Combat.Fx.CombatAuraFx.Prune(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                            // v0.59.27：清掉死亡单位遗落在地上的能量刃（虚体武器不该留实体贴图）
                            try { Code.Combat.VirtualWeaponSystem.SweepDroppedBlades(UnityEngine.Time.realtimeSinceStartup); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                            try { Code.Combat.Fx.CombatAuraFx.Tick(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }   // 常驻膜呼吸 + 几何拖尾
                            try { Code.Combat.Fx.RealmAuraFx.Tick(dt); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }         // v0.45.0：境界常驻描边光环
                        }
                        finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxAura, auraT0); }

                        try { Code.Realm.Prototype.SummonEngine.Tick(dt); } catch (System.Exception e) { Code.Core.Safe.Report("SummonEngine", e); }   // v0.18.99 召唤物生命周期（与演出同节奏）
                        // v0.56.0：图鉴超能改为"普攻攒怒、满怒施放"（RageSystem），不再定时扫描自动施法
                        try { Code.Combat.Moves.CombatMoveDirector.Tick(dt); } catch (System.Exception e) { Code.Core.Safe.Report("MoveDirector", e); }  // v0.21.0 招式冷却
                        long brainT0 = Code.Core.PerfMeter.Begin();
                        try { Code.Combat.AI.CombatBrain.Tick(dt); }    // v0.21.0 战斗AI决策（节流）
                        catch (System.Exception e) { Code.Core.Safe.Report("CombatBrain", e); }
                        finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.BrainAI, brainT0); }
                    }
                    finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxDirector, dirT0); }
                }
                // 世界已销毁/存档切换：懒清理演出（新世界由业务重新触发演出）
                if (World.world == null && CombatFxCore.Live > 0)
                {
                    CombatFxDirector.ClearAll();
                    Code.Realm.Prototype.SummonEngine.ClearAll();
                    Code.Combat.Moves.CombatMoveDirector.ClearAll();
                    Code.Combat.Moves.CombatMovePose.ClearAll();   // v0.21.5
                    Code.Combat.Moves.CombatImpactPose.ClearAll(); // v0.21.11
                }
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("CombatFx.frame", e);
            }
        }
    }
}
