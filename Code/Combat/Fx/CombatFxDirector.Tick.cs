// ============================================================
// 文件: CombatFxDirector.Tick.cs
// 职责: 门面运行时：突进偏移、每帧推进、延迟队列与换世界清理。
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        // ----------------------------------------------------- 真突进 --

        /// <summary>
        /// 真突进（v0.18.66，冲刺前冲偏移）：
        /// 攻击瞬间给攻击者 move_jump_offset.x 一个朝目标的前冲偏移，随后滑回。
        /// 只动视觉偏移字段（x 分量原版从不写，y 归跳跃悬浮），不碰 AI 移动/寻路，无同步风险。
        /// </summary>
        internal sealed class DashState
        {
            public float OriginX;   // 突进前 move_jump_offset.x
            public float Peak;      // 峰值偏移（含方向）
            public float Timer;     // 剩余时间
            public float Dur;       // 总时长
        }

        internal static readonly Dictionary<Actor, DashState> _dashes = new Dictionary<Actor, DashState>();
        private static readonly List<Actor> _dashDeadBuf = new List<Actor>(8);   // v0.47.32：复用，避免每帧 new

        internal static void ActorDash(Actor a, Vector2 dir, float dist, float dur = 0.18f)
        {
            if (a == null || dir.sqrMagnitude < 0.0001f) return;
            if (_dashes.TryGetValue(a, out var cur))
            {
                // 连续突进：先还原再重设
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
            // v0.59.39：复用 _dashDeadBuf（原来每帧 new List<Actor>，注释写着复用却没接上）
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

        // ---------------------------------------------------------- 驱动 --

        /// <summary>每帧驱动（FramePatch Postfix 调用）：登神暗幕定时恢复 + 突进滑回衰减 + 延迟调度。</summary>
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
            // v0.59.39：常驻帧书分帧预载（每帧最多 1 套），把开战第一发的读盘尖峰挪到进场
            long tWarm = Code.Core.PerfMeter.Begin();
            try { ExternalFxLibrary.TickWarmUp(); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxWarmUp, tWarm); }
            long tDash = Code.Core.PerfMeter.Begin();
            try { TickDashes(Time.unscaledDeltaTime); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxDash, tDash); }
            long tSpot = Code.Core.PerfMeter.Begin();
            try { CombatSpotlight.Tick(); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxSpotlight, tSpot); }   // v0.21.39 决斗聚焦：焦点标记跟随 + 窗口结束恢复
            // v1.0.4：突破镜头单程推近（无回拉）。独立于聚光：聚光只压暗场，本模块动机位。
            try { BreakthroughCameraFx.Tick(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] BreakthroughCameraFx: " + e.Message); }
            ScreenFxLayer.Tick();   // v0.57.0 屏幕层：白闪/集中线按真实时间衰减
            long tAura = Code.Core.PerfMeter.Begin();
            try { DomainAuraFx.Tick(); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxDomainAura, tAura); }      // v0.39.38 高阶单位脚下持续场域纹路
            long tField = Code.Core.PerfMeter.Begin();
            try { DomainFieldFx.Tick(); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxDomainAura, tField); }       // 六阶逻辑领域常驻视觉（边界环/核心/脉冲/微粒）
            long tDom = Code.Core.PerfMeter.Begin();
            try { Code.Realm.DSDomainSystem.TickAuras(); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxDomainPulse, tDom); }   // v0.39.42：领域脉冲每秒一次（原接在年度结算里）
            Code.Integration.WorldfallBridge.DeferredTick();   // v0.40.1：Worldfall 兼容检测延后到进场后
            long tRead = Code.Core.PerfMeter.Begin();
            try { Code.Combat.AI.CombatRead.Tick(Time.unscaledDeltaTime); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxCombatRead, tRead); } // v0.21.40 读招反击：窗口后段回敬轻击

            // 新特效系统骨架：持续粒子场 / 大招时间轴 / 环境氛围
            try { ParticleFieldDirector.Tick(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] ParticleFieldDirector: " + e.Message); }
            try { ForceFieldDirector.Tick(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] ForceFieldDirector: " + e.Message); }
            try { TrailSystem.Tick(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] TrailSystem: " + e.Message); }
            try { DragonSerpentFx.Tick(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] DragonSerpentFx: " + e.Message); }
            try { UltimateDirector.Tick(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] UltimateDirector: " + e.Message); }
            // v0.59.20：招式节拍表（起手→主击→余波按时间推进，境界决定节奏快慢）
            try { Code.Combat.Moves.MoveScript.Tick(Time.unscaledDeltaTime); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] MoveScript: " + e.Message); }
            try { AmbientDirector.Tick(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] AmbientDirector: " + e.Message); }

            // v0.45.30：定期清理_hitCooldown里的死单位条目，防内存泄漏（每60秒一次）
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

        /// <summary>延迟调度到期执行（时间一到就移出队列再执行，异常隔离）。</summary>
        private static void TickScheduled()
        {
            if (_scheduled.Count == 0) return;
            float now = Time.unscaledTime;
            // v0.59.39：复用到期缓冲（原来有到期任务时每次 new List<Action>）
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

        /// <summary>世界销毁/存档切换：清空全部演出状态。</summary>
        public static void ClearAll()
        {
            _scheduled.Clear();       // v0.21.41 单招编排：清空延迟调度队列
            Code.Combat.Moves.MoveScript.ClearAll();   // v0.59.20：清空招式节拍表
            _scheduledAt.Clear();
            _dueBuf.Clear();          // v0.59.39：到期缓冲一并清，避免持有已销毁世界的闭包
            CombatFxCore.Clear();
            BreakthroughCameraFx.Cancel();   // v1.0.4：换档/世界销毁，镜头演出不再写机位
            CombatFxHitStop.Clear();
            DomainAuraFx.Clear();     // v0.39.38 换档/世界销毁：清空场域跟踪名单
            DomainFieldFx.Clear();    // 六阶领域视觉跟踪名单一并清空
            ParticleFieldDirector.Clear();   // 持续粒子场注册表
            ForceFieldDirector.Clear();      // Fx 物理场注册表
            TrailSystem.Clear();             // 刀光拖尾注册表
            DragonSerpentFx.Clear();          // 程序化样条光龙注册表
            UltimateDirector.Clear();         // 大招时间轴注册表
            AmbientDirector.Clear();          // 环境氛围状态
            Code.Realm.DSDomainSystem.ClearActive();   // v0.39.42：清空领域活跃名单
            Code.Realm.AbilityCodex.AbilityCostLedger.Clear();   // v0.59.38：清空代价账本（《万物有价》欠账不跨世界）
            Code.Realm.AbilityCodex.AbilityShift.Clear();        // v0.59.41：清空瞬移冷却表（旧世界的单位引用不该留到新图）
            CombatFxCinema.Clear();
            ScreenFxLayer.Clear();    // v0.57.0：屏幕层白闪/集中线随世界销毁
            CombatSpotlight.Clear();  // v0.21.39 决斗聚焦：清空焦点标记与暗场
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
