// ============================================================
// 文件: CombatFxDirector.Part1.cs
// 职责: CombatFxDirector 机械拆分第 1 部分（v0.48.0）
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        // ----------------------------------------------------- 登神升华 --

        /// <summary>
        /// 登神升华演出：慢动作 + 瞬间冻结 + 暗幕 + 金色冲击环（Cine 层，冻结中继续发光）。
        /// 世界「屏息」一瞬，然后恢复。
        /// </summary>
        // ============================================================
        // 境界突破演出（v0.28.34，按《晋升演出复刻方案》四档实现）
        // 红线：不弹横幅、不用贴图直接"啪"出现（全部走 FxEase 的淡入淡出）
        // ============================================================
        /// <summary>v0.30.5：突破演出按阶位给出**有含义**的表现（不再是一套放大缩小）：
        /// 1-2 初醒：小火花 + 一次轻微闪光
        /// 3-4 成式：双环 + 上升粒子
        /// 5-6 驭场：地面纹章 + 冲击环
        /// 7-8 固形：碎裂 + 网点（形体定型）
        /// 9-10 破界：三环 + 集中线 + 中等爆炸
        /// 11 登神：光柱 + 双环 + 大爆炸
        /// 12 真神：+ 碎片风暴 + 雷击
        /// 13 超神：全套 + 压暗 + 震屏 + 天灾</summary>
        public static void BreakthroughCeremony(Actor actor, int newTier)
        {
            try
            {
                if (actor == null || newTier < 1) return;
                // v0.47.13：高倍速下跳过突破仪式（纯观感；突破链本身已由队列限流）
                if (Code.Core.AnnualTickManager.IsHighSpeed) return;
                int t = Mathf.Clamp(newTier, 1, 13);
                Vector2 pos = AnchorOf(actor, actor.current_position) + new Vector2(0f, FxAnchors.BodyCenterOffset);
                Color c = TierColor(t);
                EnsureArt();

                // v0.35.5: 突破只看"六边形印记"——去掉满屏白条(Focus)、火花喷溅、碎片风暴
                // 层级：① 原版小爆炸（很小，只做"有反应"的底）② 六边形印记（主体）③ 一圈冲击环（贴地）
                // v0.36.1: no vanilla explosion at all for ascension/deep awakening

                // 主体：六边形印记（一次性，0.85~1.5 格，随阶位略大）
                try { CombatFx.HexSeal(pos, c, t, 1f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                // 贴地冲击环：只留一圈，半径克制
                try
                {
                    FxEase.Ring(CombatFxArt.Shocks[1], pos, 0.08f, 0.75f, FxLayer.Ground, 8, c,
                                0.30f, 1.1f + t * 0.06f);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                // 13 阶保留"超神"仪式感（压暗 + 轻震），不再叠加天灾/碎片
                if (t >= 13)
                {
                    try { CombatFxCinema.Dim(0.35f, Color.white, 0.25f); CombatFxCinema.Undim(0.45f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    try { World.world.startShake(0.18f, 0.05f, 0.3f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] BreakthroughCeremony: " + e.Message);
            }
        }



        public static void AscensionCeremony(Actor actor)
        {
            try
            {
                EnsureArt();
                if (actor == null) return;
                Vector2 pos = AnchorOf(actor, actor.current_position);
                if (!CanFull(pos)) return;
                // v0.18.91：登神演出从身体中心展开（脚底+0.17），神形从身体上方 0.3 浮现而非头顶 0.8
                pos.y += FxAnchors.BodyCenterOffset;
                Color gold = new Color(1f, 0.85f, 0.3f);
                // 时间：慢动作 0.25×1.2s + 冻结 0.35s（冲击帧）
                CombatFxCinema.SlowMo(0.25f, 1.2f);
                CombatFxCinema.Freeze(0.35f);
                CombatFxCinema.Dim(0.5f, new Color(0.02f, 0.02f, 0.06f), 0.5f);
                _ascendVeilTimer = 1.1f;
                // v0.25.99 登神法阵（程序化十二芒星+符文环+火焰纹，脚底金色展开）
                var arr = CombatFxCore.Spawn(CombatFxGlyphs.Get("art_glyph_wararray"), pos, 1f / 128f, 1.15f, FxLayer.Cine, 12);
                if (arr != null)
                {
                    arr.Sized(1.4f, 1.4f);
                    arr.Spin = 0.6f;
                    arr.Color(gold, new Color(1f, 0.9f, 0.55f, 0f));
                }
                // 金色冲击环 ×2（Cine 层：冻结中仍扩张发光）
                CombatFxCore.Spawn(CombatFxArt.Shocks[2], pos, 0.12f, 0.9f, FxLayer.Cine, 10)
                    .Color(gold, new Color(gold.r, gold.g, gold.b, 0f))
                    .Sized(0.2f, 0.5f);
                CombatFxCore.Spawn(CombatFxArt.Rings[2], pos, 0.12f, 1.1f, FxLayer.Cine, 5)
                    .Color(new Color(1f, 0.95f, 0.7f), new Color(1f, 0.8f, 0.3f, 0f))
                    .Sized(0.25f, 0.62f);
                // 金色星雨（px=0.1×帧宽17→1.7×size，目标 0.6→0.2）
                for (int i = 0; i < 10; i++)
                {
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float spd = UnityEngine.Random.Range(3f, 8f);
                    CombatFxCore.Spawn(CombatFxArt.HitStars[UnityEngine.Random.Range(0, CombatFxArt.HitStars.Length)],
                        pos, 0.1f, UnityEngine.Random.Range(0.5f, 0.9f), FxLayer.Cine, 20)
                        .Color(gold, new Color(gold.r, gold.g, gold.b, 0f)).Sized(0.035f, 0.012f)
                        .Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * spd, UnityEngine.Random.Range(2f, 5f), 0.5f, 0f);
                }
                CombatFxSound.Play(CombatFxSound.Inspiration, pos);
                CombatFxSound.Play(CombatFxSound.ExplosionMeteorite, pos);
                // 神形显现（v0.19.19 程序化自生成）：登神单位上方浮现金色半透明神祇虚影动画
                // （替代 v0.18.66-0.19.18 的原版 unit_anim boss 待机动画素材，零素材依赖）
                var deity = AbilityFx.PickDivineVision();
                if (deity != null)
                {
                    // v0.18.91：神形按帧宽归一化到 1.5 世界单位宽（原 3.4 宽×6.5 高遮屏），
                    // 从身体上方 0.3 浮起缓慢上升，金色半透明
                    float fw = deity[0] != null ? deity[0].rect.width : 128f;
                    if (fw <= 0f) fw = 128f;
                    float size = 1.5f / (0.012f * fw);
                    CombatFxCore.Spawn(deity, pos + new Vector2(0f, 0.3f), 0.012f, 1.6f, FxLayer.Cine, 15)
                        .Color(new Color(1f, 0.9f, 0.5f, 0.85f), new Color(1f, 0.8f, 0.35f, 0f))
                        .Sized(size, size * 0.4f)
                        .Moving(new Vector2(0f, 1.1f), 0f, 0f, 0f);
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] AscensionCeremony: " + e.Message);
            }
        }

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
            var dead = new List<Actor>();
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
            foreach (var k in dead) _dashes.Remove(k);
            _dashDeadBuf.Clear();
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
            long tDash = Code.Core.PerfMeter.Begin();
            try { TickDashes(Time.unscaledDeltaTime); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxDash, tDash); }
            long tSpot = Code.Core.PerfMeter.Begin();
            try { CombatSpotlight.Tick(); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxSpotlight, tSpot); }   // v0.21.39 决斗聚焦：焦点标记跟随 + 窗口结束恢复
            long tAura = Code.Core.PerfMeter.Begin();
            try { DomainAuraFx.Tick(); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxDomainAura, tAura); }      // v0.39.38 高阶单位脚下持续场域纹路
            long tDom = Code.Core.PerfMeter.Begin();
            try { Code.Realm.DSDomainSystem.TickAuras(); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxDomainPulse, tDom); }   // v0.39.42：领域脉冲每秒一次（原接在年度结算里）
            Code.Integration.WorldfallBridge.DeferredTick();   // v0.40.1：Worldfall 兼容检测延后到进场后
            long tRead = Code.Core.PerfMeter.Begin();
            try { Code.Combat.AI.CombatRead.Tick(Time.unscaledDeltaTime); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxCombatRead, tRead); } // v0.21.40 读招反击：窗口后段回敬轻击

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
            List<Action> due = null;
            for (int i = _scheduled.Count - 1; i >= 0; i--)
            {
                if (_scheduledAt[i] <= now)
                {
                    if (due == null) due = new List<Action>();
                    due.Add(_scheduled[i]);
                    _scheduled.RemoveAt(i);
                    _scheduledAt.RemoveAt(i);
                }
            }
            if (due == null) return;
            for (int i = 0; i < due.Count; i++)
            {
                try { due[i](); }
                catch (Exception e) { Code.Core.DSDebug.Verbose("[ScheduledFx] " + e.Message); }
            }
        }

        /// <summary>世界销毁/存档切换：清空全部演出状态。</summary>
        public static void ClearAll()
        {
            _scheduled.Clear();       // v0.21.41 单招编排：清空延迟调度队列
            _scheduledAt.Clear();
            CombatFxCore.Clear();
            CombatFxHitStop.Clear();
            DomainAuraFx.Clear();     // v0.39.38 换档/世界销毁：清空场域跟踪名单
            Code.Realm.DSDomainSystem.ClearActive();   // v0.39.42：清空领域活跃名单
            CombatFxCinema.Clear();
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
