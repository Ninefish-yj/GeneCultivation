// ============================================================
// 高阶位特权：飞行 + 环境免疫（v0.26.116 → v0.27.27 强化）
// 问题（v0.27.27 定位）：原版"飞行"由行为树节点（BehActorSetFlying）驱动——
//   普通单位资产 setFlying(true) 后没有行为树维持，单位仍被重力（updateFall）拉回地面，
//   只有晋升瞬间/年 tick 兜底 → "标记了飞行但实际贴地/飞着飞着掉地"。
// 做法（借鉴战斗之神 PerformerFallPatch 思路，纯表现不碰 AI）：
//   · Actor.updateFall Prefix：11 阶+ 存活单位跳过重力下落（御空不落地）
//   · position_height 维持：反射写悬浮高度 0.45f（原版飞鸟量级，1s 一拍）
//   · setFlying 低频保持（1s 一拍），维持原版"飞行单位"状态位
//   · 岩浆/火焰/溺水：原版这些伤害走 getHit 且 attacker 为 null，
//     在 GetHit_Prefix 里把 11 阶+ 的"无来源伤害"直接归零
//   · 年度兜底：重新置飞 + 清 drowning / burning 状态
// ============================================================

using System.Reflection;
using UnityEngine;
using HarmonyLib;
using UnityEngine;
using Code.Data;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine;
namespace Code.Realm
{
    public static class HighTierFlight
    {
        /// <summary>多少阶起获得飞行 + 环境免疫</summary>
        public const int FLIGHT_MIN_TIER = 11;

        /// <summary>御空悬浮高度（世界单位，原版飞鸟量级）。</summary>
        public const float HOVER_HEIGHT = 0.45f;

        /// <summary>战斗落地的飞行单位缓存（0.4s 一拍由 CombatBrain 写入）。</summary>
        internal static readonly Dictionary<Actor, bool> _combat = new Dictionary<Actor, bool>();
        private const int MaxCombatFlags = 256;

        /// <summary>记录单位是否处于战斗（CombatBrain 决策周期写入；战斗中落地、脱离后重新御空）。</summary>
        public static void SetCombatFlag(Actor a, bool inCombat)
        {
            try
            {
                if (a == null) return;
                if (inCombat) _combat[a] = true;
                else _combat.Remove(a);
                if (_combat.Count > MaxCombatFlags)
                {
                    var dead = new List<Actor>();
                    foreach (var k in _combat.Keys)
                        if (k == null || !k.isAlive()) dead.Add(k);
                    for (int i = 0; i < dead.Count; i++) _combat.Remove(dead[i]);
                }
            }
            catch { }
        }

        /// <summary>是否处于战斗（飞行单位战斗中落地打，脱离后重新御空）。</summary>
        public static bool InCombat(Actor a)
        {
            return a != null && _combat.ContainsKey(a);
        }

        /// <summary>清掉已死亡单位记录（防字典膨胀）。</summary>
        public static void PruneCombatFlags()
        {
            if (_combat.Count <= 0) return;
            var dead = new List<Actor>();
            foreach (var k in _combat.Keys)
                if (k == null || !k.isAlive()) dead.Add(k);
            for (int i = 0; i < dead.Count; i++) _combat.Remove(dead[i]);
        }

        // ============================================================
        //  v0.47.0 高阶位注册表
        //  问题：FlightFallPatch / ActorHoverPatch 是**每个单位每次调用**都会进的热路径，
        //        原实现每次都要 CultivationData.GetRealmTier（2 次字典查）+ InCombat（1 次字典查）。
        //        高倍速下原版一帧模拟很多次 tick，这个开销乘以「单位数 × tick 数」直接卡死主线程。
        //  做法：阶位变化时增量登记，热路径只做「计数为 0 早退」+「一次 HashSet 查」。
        // ============================================================
        private static readonly HashSet<Actor> _highTier = new HashSet<Actor>();

        /// <summary>当前已登记的高阶位单位数（热路径早退用，O(1)）</summary>
        public static int HighTierCount => _highTier.Count;

        /// <summary>单位是否已登记为 11 阶+（热路径用，O(1)）</summary>
        public static bool IsHighTier(Actor a) => a != null && _highTier.Contains(a);

        /// <summary>阶位变化时增量同步登记表（SetRealmTier / ForceRealmTier / 静默恢复时调用）</summary>
        public static void SyncActor(Actor a, int pTier)
        {
            if (a == null) return;
            try
            {
                if (pTier >= FLIGHT_MIN_TIER) _highTier.Add(a);
                else _highTier.Remove(a);
            }
            catch { }
        }

        /// <summary>单位死亡/离开世界时移除登记</summary>
        public static void Unregister(Actor a)
        {
            if (a == null) return;
            try { _highTier.Remove(a); _combat.Remove(a); } catch { }
        }

        /// <summary>全量重建登记表（世界加载/读档时调用，一次性 O(单位数)）</summary>
        public static void RebuildRegistry()
        {
            try
            {
                _highTier.Clear();
                if (World.world == null || World.world.units == null) return;
                var units = World.world.units.units_only_alive;
                if (units == null) return;
                for (int i = 0; i < units.Count; i++)
                {
                    Actor a = units[i];
                    if (a == null || !a.isAlive()) continue;
                    int tier = CultivationData.GetRealmTier(a);
                    if (tier >= FLIGHT_MIN_TIER) _highTier.Add(a);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[高阶飞行] 登记表重建异常: " + e.Message); }
        }

        /// <summary>反射取单位当前飞行悬浮高度（原版 position_height 运行时可能私有，走反射最稳）。</summary>
                public static float GetFlyHeight(Actor a)
        {
            // v0.47.36：position_height 是公开字段（BaseSimObject），无需反射
            return a != null ? a.position_height : 0f;
        }

        private static MethodInfo _setFlying;
        private static bool _setFlyingSearched;

        /// <summary>让单位保持飞行（取不到方法时静默跳过）</summary>
        public static void EnsureFlying(Actor pActor)
        {
            try
            {
                if (pActor == null || !pActor.isAlive()) return;
                // v0.28.6：不要"永远在飞"——着火/站在液体/在维度空间外无战斗时解除飞行，让单位能落地、入水去灭火
                bool shouldLand = false;
                try
                {
                    if (pActor.hasStatus("burning") || pActor.hasStatus("on_fire")) shouldLand = true;
                    if (World.world != null)
                    {
                        var t = World.world.GetTileSimple((int)pActor.current_position.x, (int)pActor.current_position.y);
                        if (t != null && t.Type != null && t.Type.liquid) shouldLand = true;
                    }
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                if (CultivationData.GetRealmTier(pActor) < FLIGHT_MIN_TIER) return;
                if (!_setFlyingSearched)
                {
                    _setFlyingSearched = true;
                    _setFlying = typeof(Actor).GetMethod("setFlying",
                        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                }
                if (_setFlying == null) return;
                _setFlying.Invoke(pActor, new object[] { !shouldLand });   // v0.28.6：需要落地时解除飞行
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[高阶飞行] 设置失败: " + e.Message);
            }
        }
        /// <summary>v0.47.39：是否真的在空中（飞行状态位 + 有高度）</summary>
        public static bool IsAirborne(Actor a)
        {
            return a != null && a.isAlive() && a.isFlying() && a.position_height > 0.10f;
        }

        /// <summary>v0.47.39：交战对手是否也在空中（双方都在空中 → 空中对决，不落地）</summary>
        public static bool OpponentAirborne(Actor a)
        {
            try
            {
                Actor foe = a.attack_target as Actor;
                return foe != null && IsAirborne(foe);
            }
            catch (System.Exception) { return false; }
        }
        /// <summary>v0.47.38：主动降落。战斗中不能靠原版重力慢慢掉（0.45 高掉下来要很久，且状态位仍是 flying）。</summary>
        public static void MaintainLanding(Actor a, float dt)
        {
            if (a == null) return;
            if (a.position_height > 0f)
            {
                a.position_height = Mathf.Max(0f, a.position_height - 3.5f * dt);
            }
            if (a.position_height <= 0.01f && a.isFlying())
            {
                SetFlying(a, false);
            }
        }

        /// <summary>直接写原版飞行状态位（用于降落/离场）；取不到方法时静默跳过。</summary>
        public static void SetFlying(Actor a, bool pVal)
        {
            if (a == null) return;
            if (!_setFlyingSearched)
            {
                _setFlyingSearched = true;
                _setFlying = typeof(Actor).GetMethod("setFlying",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            }
            if (_setFlying == null) return;
            try { _setFlying.Invoke(a, new object[] { pVal }); } catch (System.Exception) { }
        }
        /// <summary>v0.47.36：每帧维持悬浮高度。原版 updateFall 每帧扣重力，
        /// 只在 1 秒一次"补高度"会让单位落地又弹起（用户看到的就是飞行坏了）。</summary>
        public const float FLY_HEIGHT = 0.45f;

        public static void MaintainHeight(Actor a, float dt)
        {
            if (a == null || !a.isAlive()) return;
            if (a.position_height < FLY_HEIGHT)
            {
                float speed = Mathf.Max(2f, FLY_HEIGHT * 4f);
                a.position_height = Mathf.Min(FLY_HEIGHT, a.position_height + speed * dt);
            }
            // 已高于目标（被击飞/上升气流）：不强制下压，交给原版自身逻辑
        }
        /// <summary>清掉溺水/燃烧类状态（11 阶+）</summary>
        public static void ClearEnvironmentStatuses(Actor pActor)
        {
            try
            {
                if (pActor == null || !pActor.isAlive()) return;
                if (CultivationData.GetRealmTier(pActor) < FLIGHT_MIN_TIER) return;
                foreach (string statusId in new[] { "drowning", "burning", "on_fire", "burned", "lava" })
                {
                    try
                    {
                        if (pActor.hasStatus(statusId)) pActor.finishStatusEffect(statusId);
                    }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>是否应当免疫"无来源环境伤害"（溺水/岩浆/燃烧等）</summary>
        public static bool ImmuneToEnvironment(Actor pDefender)
        {
            try
            {
                return pDefender != null && pDefender.isAlive()
                    && CultivationData.GetRealmTier(pDefender) >= FLIGHT_MIN_TIER;
            }
            catch (System.Exception) { return false; }
        }
    }

    /// <summary>
    /// 飞行维持（v0.27.27 → v0.27.28 战斗落地）：
    /// 11 阶+ 存活单位每帧跳过原版重力（updateFall）→ 御空不落地；
    /// **战斗中（CombatBrain 记录）→ 放行重力落地战斗，脱离战斗后重新御空**；
    /// 低频（1s）反射维持 setFlying 状态位 + position_height 悬浮高度。
    /// 纯表现不碰 AI：不修改移动/寻路/攻击数据，原版行为树照旧。
    /// </summary>
    [HarmonyPatch(typeof(Actor), "updateFall")]
    public static class FlightFallPatch
    {
        private static float _lastMaintain = -999f;

        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        public static bool Prefix(Actor __instance)
        {
            try
            {
                // v0.47.0 热路径早退：没有高阶单位时（绝大多数存档/时间点）直接放行，不做任何字典查询
                if (HighTierFlight.HighTierCount == 0) return true;
                if (__instance == null || !__instance.isAlive()) return true; // 死亡正常下落
                if (!HighTierFlight.IsHighTier(__instance)) return true;      // 非 11 阶+（一次 HashSet 查）
                if (HighTierFlight.InCombat(__instance))
                {
                    // v0.47.39：双方都在空中 → 空中对决，保持高度
                    if (HighTierFlight.OpponentAirborne(__instance))
                    {
                        try { HighTierFlight.MaintainHeight(__instance, UnityEngine.Time.unscaledDeltaTime); }
                        catch (System.Exception) { }
                        return false;
                    }
                    // v0.47.38：战斗 → 主动降到地面并解除飞行（原版重力太慢，且状态位残留会让贴图继续悬空）
                    try { HighTierFlight.MaintainLanding(__instance, UnityEngine.Time.unscaledDeltaTime); }
                    catch (System.Exception) { }
                    return true;
                }
                float now = UnityEngine.Time.unscaledTime;
                // v0.47.36：高度每帧维持（原来 1 秒补一次 → 中间被重力拉回地面，看起来飞行失效）
                try { HighTierFlight.MaintainHeight(__instance, UnityEngine.Time.unscaledDeltaTime); }
                catch (System.Exception) { }
                // setFlying 状态位仍低频刷新，避免每帧反射
                if (now - _lastMaintain > 1f)
                {
                    _lastMaintain = now;
                    try { HighTierFlight.EnsureFlying(__instance); }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
                return false; // 跳过原版重力下落 → 御空悬浮
            }
            catch { return true; }
        }
    }
}

// ============================================================
// v0.30.6：直接复用原版悬浮机制（Actor.isHovering + updateHover）
// 反编译依据：
//   internal bool isHovering() => subspecies?.has_trait_hovering ?? false;
//   public void updateHover(float dt)  // 在 asset.hovering_min / hovering_max 之间来回浮沉，写 move_jump_offset.y
// 我们只需把 11 阶+ 单位判定为"悬浮"，浮沉动画、贴图高度全部交给引擎。
// ============================================================
namespace Code.Realm
{
    [HarmonyLib.HarmonyPatch(typeof(Actor), "isHovering")]
    internal static class ActorHoverPatch
    {
        private static void Postfix(Actor __instance, ref bool __result)
        {
            try
            {
                // v0.47.0 热路径早退：原版 AI/物理每次判定悬浮都会进这里，先做零成本计数判断
                if (HighTierFlight.HighTierCount == 0) return;
                if (__result || __instance == null || !__instance.isAlive()) return;
                if (!HighTierFlight.IsHighTier(__instance)) return;
                if (HighTierFlight.InCombat(__instance)) return;   // 战斗中落地
                // v0.30.8：不再伪造"悬浮"——悬浮只改贴图高度，会造成贴图与实体错位
                __result = false;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
