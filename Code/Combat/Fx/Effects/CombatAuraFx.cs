// ============================================================
// 超能外表特效（v0.27.15 重做）
// 需求：给小人做一套"浮光色"外表特效，和普通单位一眼区分——
// 头像光环没意义，要的是全身可见的"外表特效"：
// 给视野内的超能觉醒单位挂一套常驻外表：
//  ① 全身浮光膜：覆盖全身的超能形态光膜（帧动画脉动 + 缓转 = 流光感），
//     颜色 = 超能专属派生色 → 一眼区分派系；
//  ② 脚下光环：Ground 层反旋细环，站立场辨识；
//  ③ 头顶星芒：上飘小星点，浮光上涌感。
// 仍 FollowActor 绑定单位、死亡自动回收；每单位 3 粒子 × 128 上限 = 384 << MaxLive 1500，
// PerfGovernor 门禁（Minimal 档不挂）控流。纯表现层零素材。
// ============================================================
using System.Collections.Generic;
using UnityEngine;
using Code.Realm.AbilityCodex;

namespace Code.Combat.Fx
{
    public static class CombatAuraFx
    {
        private static readonly List<Actor> _pruneBuf = new List<Actor>(32);   // v0.47.34：Prune 每帧调用，复用缓冲
        internal static readonly Dictionary<Actor, bool> _attached = new Dictionary<Actor, bool>();
        // v0.28.35：记录生成时的状态（阶数+强度档+元素色），变了就重建——常驻特效要跟随单位真实信息
        internal static readonly Dictionary<Actor, string> _auraKey = new Dictionary<Actor, string>();
        internal static readonly Dictionary<Actor, List<CombatFxParticle>> _auraParts = new Dictionary<Actor, List<CombatFxParticle>>();
        private const int MaxAuras = 128;

        /// <summary>给超能单位挂外表特效（幂等：已挂跳过；无超能跳过；非活体跳过）。
        /// v0.27.29：def 可为 null（修炼流高阶单位）——无超能原型时只挂背后法阵（境界色），
        /// 超能原型单位挂全套（浮光膜/脚下环/头顶星芒/流派色法阵）。</summary>
        private static float _nextSweep;

        /// <summary>v0.28.93：自愈式补挂——每 1.5 秒扫一遍存活单位，11 阶+ 没有法阵的立刻补上。
        /// 之前只靠 CombatBrain 的路径触发，任何一次调用链断掉就"连登神都没有法阵"。</summary>
        public static void EnsureForAllHighTier(float pNow)
        {
            try
            {
                if (pNow < _nextSweep) return;
                _nextSweep = pNow + 1.5f;
                if (World.world == null || World.world.units == null) return;
                var alive = World.world.units.units_only_alive;
                if (alive == null) return;

                // v0.40.4：先复制到临时数组再遍历——原版 units_only_alive 在遍历时可能被修改（单位出生/死亡），
                // 直接 foreach 会抛 "Collection was modified" 异常
                var snapshot = new Actor[alive.Count];
                alive.CopyTo(snapshot, 0);

                int guard = 0;
                foreach (var a in snapshot)
                {
                    if (guard++ > 400) break;                 // 单次上限，避免大世界卡顿
                    if (a == null || !a.isAlive()) continue;
                    int tier = Code.Data.CultivationData.GetRealmTier(a);
                    if (tier < 11) continue;
                    if (_attached != null && _attached.ContainsKey(a)) continue;
                    // 先按单位绑定的图鉴能力挂元素光环，避免通用境界环抢先占位后无法升级
                    EnsureAura(a);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
        public static void EnsureAura(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;
            AbilityCodexEntry entry = AbilityCodexIdentity.Get(actor);
            // v0.26.111：常驻外表特效是最贵的表现层，帧率低（Minimal 档）时直接不挂
            if (!Code.Core.PerfGovernor.ShowUnitAura) return;
            // v0.28.35：已挂载但状态变了（升阶/降阶/元素变化/法阵强度改动）→ 回收旧粒子后重建
            if (_attached.ContainsKey(actor))
            {
                string want = AuraKey(actor, entry);
                string had;
                if (_auraKey.TryGetValue(actor, out had) && had == want) return;
                KillAura(actor);
            }
            if (_attached.Count >= MaxAuras) return;
            if (World.world == null || World.world.isPaused()) return;

            try
            {
                if (entry == null)
                {
                    // ---- 修炼流高阶（无超能原型）：背后法阵 + 脚下环 + 环绕光点（v0.36.1 补齐常驻环绕）----
                    try
                    {
                        float sc0 = AbilityFx.UnitScale(actor);
                        Color tint0 = RealmAuraColor(Code.Data.CultivationData.GetRealmTier(actor));
                        var ring0 = CombatFxCore.Spawn(CombatFxArt.Rings[1], actor.current_position,
                            0.05f, 9999f, FxLayer.Ground, 12);
                        if (ring0 != null)
                        {
                            ring0.Loop = true;
                            ring0.FollowActor = actor;
                            ring0.FollowOffset = new Vector2(0f, 0.08f * sc0);
                            // v0.59.31：死区跟随——站在原地转圈，走出一格才换位置（旧位置留残环）
                            ring0.Stepped(0.62f);
                            ring0.Sized(sc0 * 0.8f, sc0 * 0.8f);
                            ring0.Color(new Color(tint0.r, tint0.g, tint0.b, 0.26f),
                                        new Color(tint0.r, tint0.g, tint0.b, 0.06f));
                            ring0.Spin = -16f;
                            Track(actor, ring0);
                        }
                        SpawnMembrane(actor, sc0, tint0);
                        SpawnOrbiters(actor, actor.current_position, sc0, tint0);
                    }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    _attached[actor] = true;
                    _auraKey[actor] = AuraKey(actor, null);
                    return;
                }

                // v0.48.6：元素光环取单位自身小类（与命中爆/贴地域同视觉语言），色 = 超能专属派生色
                string auraEl = ElementTraceFx.PrimaryElement(actor);
                Sprite glyph = (auraEl != null ? ElementFxArt.Glyph(auraEl) : null)
                    ?? AbilityCodexArt.Resolve(entry.Art);
                if (glyph == null) return;
                float px = 1f / Mathf.Max(1f, glyph.rect.width);
                float scale = AbilityFx.UnitScale(actor);
                Color tint = AbilityCodexArt.Tint(entry);
                var pos = actor.current_position;

                // 1) v0.35.0：删除全身浮光膜（循环帧动画会一直闪，语义不明）

                // 2) 脚下光环（Ground 层反旋细环，站立场辨识）
                var ring = CombatFxCore.Spawn(glyph, pos, px, 9999f, FxLayer.Ground, 12);
                if (ring != null)
                {
                    ring.Loop = true;
                    ring.FollowActor = actor;
                    ring.FollowOffset = new Vector2(0f, 0.08f * scale);
                    // v0.59.31：死区跟随——光环踩在地上，走出一格才换位置，不像被胶水粘在脚底
                    ring.Stepped(0.62f);
                    ring.Sized(scale * 0.75f, scale * 0.75f);
                    ring.Color(new Color(tint.r, tint.g, tint.b, 0.30f),
                               new Color(tint.r, tint.g, tint.b, 0.08f));
                    ring.Spin = -20f;                       // 与膜反旋，双层动感
                    Track(actor, ring);
                }

                // v0.59.31：补回"膜"——不是 v0.35.0 删掉的那种循环帧动画（会一直闪），
                //   而是一枚贴在躯干后的软光斑，呼吸式明暗，迟滞跟随。
                SpawnMembrane(actor, scale, tint);

                // 3) v0.35.0：删除头顶星芒（同上，闪烁无意义）→ 改为"环绕光点"，见 SpawnOrbiters
                SpawnOrbiters(actor, pos, scale, tint);

                _attached[actor] = true;
                _auraKey[actor] = AuraKey(actor, entry);
            }
            catch (System.Exception dsEx)
            {
                Code.Core.DSDebug.Verbose("[CombatAuraFx] " + dsEx.Message);
            }
        }

        /// <summary>v0.28.35：常驻粒子的状态指纹（阶数 / 法阵强度 / 元素色 / 光环类型与原型 id）。
        /// v0.48.6：加入流派模式与原型 id——切换超能后立即重建，通用环也不能占住元素环的位置。</summary>
        private static string AuraKey(Actor a, AbilityCodexEntry entry)
        {
            try
            {
                int tier = Code.Data.CultivationData.GetRealmTier(a);
                int st = Mathf.RoundToInt(Code.Core.GeneCultivationConfig.MagicCircleStrength * 10f);
                Color el = Code.Combat.Fx.ElementTraceFx.Primary(a);
                string pid = entry != null && !string.IsNullOrEmpty(entry.Id) ? entry.Id : "-";
                return tier + "|" + st + "|"
                    + Mathf.RoundToInt(el.r * 9f) + Mathf.RoundToInt(el.g * 9f) + Mathf.RoundToInt(el.b * 9f)
                    + "|" + (entry != null ? "c:" + pid : "r");
            }
            catch (System.Exception) { return "x"; }
        }

        /// <summary>回收该单位的全部常驻粒子</summary>
        private static void KillAura(Actor a)
        {
            try
            {
                List<CombatFxParticle> list;
                if (_auraParts.TryGetValue(a, out list) && list != null)
                {
                    for (int i = 0; i < list.Count; i++) { try { if (list[i] != null) list[i].Kill(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); } }
                    list.Clear();
                }
                _auraParts.Remove(a);
                _attached.Remove(a);
                _auraKey.Remove(a);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>生成并登记常驻粒子（便于状态变化时回收）</summary>
        private static void Track(Actor a, CombatFxParticle p)
        {
            if (a == null || p == null) return;
            List<CombatFxParticle> list;
            if (!_auraParts.TryGetValue(a, out list)) { list = new List<CombatFxParticle>(); _auraParts[a] = list; }
            list.Add(p);
        }


        // ============================================================
        // v0.35.0：常驻"环绕光点"——替代原来会闪的浮光膜/星芒
        //   被动（常驻）用这一套：环绕 + 背后法阵 + 身体泛光，静默不闪
        //   主动（施法）/ 受击 / 突破 各自走 CombatFx.Play / OnHit / Ceremony，互不共用
        // ============================================================
        private sealed class Orbiter
        {
            public Actor A;
            public CombatFxParticle P;
            public float Angle;
            public float Speed;      // 弧度/秒
            public float Radius;
            public float Height;
            public float Bob;        // 上下浮动幅度
        }

        private static readonly List<Orbiter> _orbiters = new List<Orbiter>();

        // ============================================================
        // v0.59.31：常驻三层拆开——膜跟随 / 脚下环留地 / 星芒迟滞
        //   膜：软光斑贴躯干，呼吸明暗，近乎严格跟随（迟滞 0.03s，抵消急停硬切）
        //   环：死区跟随（CombatFxParticle.Stepped），踩在地上不粘脚
        //   星：迟滞跟随（CombatFxParticle.Lagged），环绕时被甩出拖影
        // ============================================================
        private sealed class Membrane
        {
            public Actor A;
            public CombatFxParticle P;
            public Color Tint;
            public float Scale;
            public float Phase;
        }

        private static readonly List<Membrane> _membranes = new List<Membrane>();

        /// <summary>全身浮光膜：躯干后一枚软光斑，呼吸式明暗。</summary>
        private static void SpawnMembrane(Actor actor, float scale, Color tint)
        {
            try
            {
                if (CombatFxArt.Dust == null || CombatFxArt.Dust.Length == 0) return;
                Sprite sp = CombatFxArt.Dust[CombatFxArt.Dust.Length - 1];
                if (sp == null) return;
                // 让 Sized 的单位就是世界格：Px = ppu/(100×帧宽)
                float px = sp.pixelsPerUnit / (100f * Mathf.Max(1f, sp.rect.width));
                var p = CombatFxCore.Spawn(sp, actor.current_position, px, 9999f, FxLayer.Behind, -12);
                if (p == null) return;
                p.FollowActor = actor;
                p.FollowOffset = new Vector2(0f, 0.26f * scale);
                p.Lagged(0.03f);
                float sz = scale * 1.15f;
                p.Sized(sz, sz);
                p.YRatio = 1.2f;                                  // 略竖，像罩着躯干而不是脚下一团
                p.Color(new Color(tint.r, tint.g, tint.b, 0.15f),
                        new Color(tint.r, tint.g, tint.b, 0.06f));
                _membranes.Add(new Membrane
                {
                    A = actor, P = p, Tint = tint, Scale = sz,
                    Phase = UnityEngine.Random.Range(0f, 6.28f)
                });
                Track(actor, p);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>膜呼吸（每帧）：尺寸 ±6%、透明度 0.10~0.16，周期约 3.1s——比动作慢，才像体表辉光。</summary>
        private static void TickMembranes()
        {
            if (_membranes.Count == 0) return;
            float now = UnityEngine.Time.unscaledTime;
            for (int i = _membranes.Count - 1; i >= 0; i--)
            {
                var m = _membranes[i];
                if (m == null || m.P == null || m.A == null || !m.A.isAlive() || !m.P.Alive)
                {
                    _membranes.RemoveAt(i);
                    continue;
                }
                float s = Mathf.Sin(now * 2f + m.Phase);
                float sz = m.Scale * (1f + 0.06f * s);
                m.P.Sized(sz, sz);
                m.P.Color(new Color(m.Tint.r, m.Tint.g, m.Tint.b, 0.13f + 0.03f * s),
                          new Color(m.Tint.r, m.Tint.g, m.Tint.b, 0.05f));
            }
        }

        /// <summary>v0.36.1: 修炼流常驻配色的阶位映射（7 阶以下不挂，已在上游判断）。</summary>
        private static Color RealmAuraColor(int pTier)
        {
            if (pTier >= 13) return new Color(1f, 0.85f, 0.30f);
            if (pTier >= 12) return new Color(0.70f, 0.90f, 1f);
            if (pTier >= 11) return new Color(1f, 0.86f, 0.45f);
            if (pTier >= 9) return new Color(0.62f, 0.80f, 1f);
            return new Color(0.75f, 0.85f, 1f);
        }

        private static void SpawnOrbiters(Actor actor, Vector2 pos, float scale, Color tint)
        {
            try
            {
                int count = 3;
                for (int i = 0; i < count; i++)
                {
                    Sprite sp = CombatFxArt.Sparks[i % CombatFxArt.Sparks.Length];
                    var p = CombatFxCore.Spawn(sp, pos, 0.05f, 9999f, FxLayer.Top, 24);
                    if (p == null) break;
                    p.Loop = true;
                    p.FollowActor = actor;
                    p.FollowOffset = Vector2.zero;
                    // v0.59.31：迟滞跟随——星点被甩在身后再追上来，读起来是绕体飞行而不是三颗钉子
                    p.Lagged(0.085f);
                    float sz = scale * (0.11f + 0.015f * i);
                    p.Sized(sz, sz);
                    p.Color(new Color(tint.r, tint.g, tint.b, 0.62f), new Color(tint.r, tint.g, tint.b, 0.10f));
                    var o = new Orbiter
                    {
                        A = actor,
                        P = p,
                        Angle = i * (Mathf.PI * 2f / count),
                        Speed = 1.15f + i * 0.28f,
                        Radius = scale * (0.52f + 0.05f * i),
                        Height = scale * (0.42f + 0.03f * i),
                        Bob = 0.06f
                    };
                    _orbiters.Add(o);
                    Track(actor, p);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>每帧推进环绕角度并写回 FollowOffset（粒子本身跟人，只改偏移 → 不会错位）。</summary>
        public static void TickOrbiters(float pDt)
        {
            TickMembranes();
            if (_orbiters.Count == 0) return;
            for (int i = _orbiters.Count - 1; i >= 0; i--)
            {
                var o = _orbiters[i];
                if (o == null || o.P == null || o.A == null || !o.A.isAlive() || !o.P.Alive)
                {
                    _orbiters.RemoveAt(i);
                    continue;
                }
                o.Angle += o.Speed * (pDt <= 0f ? UnityEngine.Time.unscaledDeltaTime : pDt);
                float bob = Mathf.Sin(o.Angle * 2f) * o.Bob;
                o.P.FollowOffset = new Vector2(Mathf.Cos(o.Angle) * o.Radius,
                                               o.Height + bob + Mathf.Sin(o.Angle) * o.Radius * 0.35f);
            }
        }

        /// <summary>清掉已死亡/已离开视野单位的记录（防字典膨胀；粒子本身由跟随机制自动回收）</summary>
        public static void Prune()
        {
            if (_attached.Count <= 0) return;
            _pruneBuf.Clear();   // v0.47.34：复用缓冲（此方法每帧调用）
            var dead = _pruneBuf;
            foreach (var k in _attached.Keys)
                if (k == null || !k.isAlive()) dead.Add(k);
            for (int i = 0; i < dead.Count; i++)
            {
                try { Code.Realm.Genome.GeneStatBonus.Forget(dead[i]); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }   // v0.35.3：清掉基因属性记录
                // v0.59.31：显式回收该单位的常驻粒子。跟随件本来会随单位死亡自回收，
                //   但死区跟随/脱体件（环、膜）在极端时序下可能残留 9999 秒。
                List<CombatFxParticle> parts;
                if (_auraParts.TryGetValue(dead[i], out parts) && parts != null)
                {
                    for (int j = 0; j < parts.Count; j++)
                    {
                        try { if (parts[j] != null) parts[j].Kill(); } catch (System.Exception) { }
                    }
                    parts.Clear();
                }
                _attached.Remove(dead[i]);
                // v0.45.1：之前只清了_attached，_auraParts和_auraKey残留死单位条目，16年累积内存泄漏
                _auraParts.Remove(dead[i]);
                _auraKey.Remove(dead[i]);
            }
        }
    }
}
