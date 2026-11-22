// ============================================================
// 高阶位特权：飞行 + 环境免疫（v0.59.11 对齐玄门/启源/鬼谷重构）
// 11 阶+ 存活单位：御空不落地、直线飞越地形。
// 做法（纯表现不碰 AI 决策，只拦截移动/物理热路径）：
//   · Actor.updateFall Prefix：每帧维持 position_height 到 FLY_HEIGHT，跳过原版重力
//   · Actor.updateParallelChecks Prefix：双保险，进原方法前先维持高度（防原版二次落地吸附）
//   · ActorMove.goTo Prefix：飞行单位清空路径只加目标点 → 直线飞越山/水/建筑
//   · setFlying 状态位低频保持（1s），维持原版"飞行单位"判定
//   · 岩浆/火焰/溺水：getHit 里把 11 阶+ 的"无来源伤害"归零（ImmuneToEnvironment）
// v0.59.11 删除"战斗中落地"逻辑（原 v0.27.28）：
//   旧逻辑在镜头外不刷新战斗标志 → 永久落地；0.4s 翻转 → 起降抽搐；特效位置错乱。
//   三个参考模组（玄门/启源/鬼谷）均为"一直飞"，原版能正常处理飞行单位间的战斗。
// 高度对齐玄门 6.0：原 0.45 是原版飞鸟量级，视觉上几乎贴地，看不出在飞。
// 高度插值用 World.world.elapsed：击停冻结时 elapsed=0 → 高度冻结，与演出同步
//   （原 unscaledDeltaTime 会导致击停时单位继续飘，和 CombatMoveDirector 不同步）。
// ============================================================

using System.Collections.Generic;
using ai;
using Code.Data;
using HarmonyLib;
using UnityEngine;

namespace Code.Realm
{
    public static class HighTierFlight
    {
        /// <summary>多少阶起获得飞行 + 环境免疫</summary>
        public const int FLIGHT_MIN_TIER = 11;

        /// <summary>御空悬浮高度（世界单位）。对齐玄门道界 6.0——原 0.45 是原版飞鸟量级，几乎贴地。</summary>
        public const float FLY_HEIGHT = 6.0f;

        /// <summary>高度插值速度（格/秒），对齐鬼谷 HeightLerpSpeed=20。</summary>
        private const float HEIGHT_LERP_SPEED = 20f;

        // ============================================================
        //  v0.47.0 高阶位注册表
        //  热路径早退：没有高阶单位时（绝大多数存档/时间点）直接放行，不做任何字典查询。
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
            try { _highTier.Remove(a); } catch { }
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
                    if (CultivationData.GetRealmTier(a) >= FLIGHT_MIN_TIER) _highTier.Add(a);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[高阶飞行] 登记表重建异常: " + e.Message); }
        }

        /// <summary>取单位当前飞行高度（position_height 是 BaseSimObject 公开字段）。</summary>
        public static float GetFlyHeight(Actor a) => a != null ? a.position_height : 0f;

        /// <summary>每帧维持悬浮高度到 FLY_HEIGHT（双向 lerp，击停时 dt=0 则冻结，与演出同步）。</summary>
        public static void MaintainHeight(Actor a, float dt)
        {
            if (a == null || !a.isAlive()) return;
            float delta = FLY_HEIGHT - a.position_height;
            if (Mathf.Abs(delta) > 0.01f)
            {
                float step = Mathf.Min(Mathf.Abs(delta), dt * HEIGHT_LERP_SPEED) * Mathf.Sign(delta);
                a.position_height += step;
            }
            else a.position_height = FLY_HEIGHT;
        }

        /// <summary>低频（1s）维持 setFlying 状态位。setFlying 是 public（ZergEvolution 已直接调用），无需反射。</summary>
        public static void EnsureFlying(Actor a)
        {
            if (a == null || !a.isAlive()) return;
            try { a.setFlying(true); } catch { }
        }

        /// <summary>是否真的在空中（飞行状态位 + 有高度）——供战斗/特效判定用。</summary>
        public static bool IsAirborne(Actor a)
        {
            return a != null && a.isAlive() && a.isFlying() && a.position_height > 0.10f;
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
    /// 飞行维持：11 阶+ 存活单位每帧跳过原版重力（updateFall）→ 御空不落地。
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
                // 热路径早退：没有高阶单位时直接放行，不做任何字典查询
                if (HighTierFlight.HighTierCount == 0) return true;
                if (__instance == null || !__instance.isAlive()) return true; // 死亡正常下落
                if (!HighTierFlight.IsHighTier(__instance)) return true;      // 非 11 阶+（一次 HashSet 查）

                // 用世界模拟时间：击停冻结时 elapsed=0 → 高度不动，与 CombatMoveDirector 演出同步
                float dt = World.world != null ? (float)World.world.elapsed : 0f;
                try { HighTierFlight.MaintainHeight(__instance, dt); } catch { }

                // setFlying 状态位低频刷新，避免每帧调用
                float now = Time.unscaledTime;
                if (now - _lastMaintain > 1f)
                {
                    _lastMaintain = now;
                    try { HighTierFlight.EnsureFlying(__instance); } catch { }
                }
                return false; // 跳过原版重力下落 → 御空悬浮
            }
            catch { return true; }
        }
    }

    /// <summary>
    /// 双保险：updateParallelChecks 是原版每帧并行检查（含 updateFall 调用 + 落地吸附等）。
    /// 在原方法执行前先把高度维持好，防止原方法在 updateFall 之外直接改写 position_height 把单位拉回地面。
    /// 对齐玄门/启源对 updateParallelChecks 的 Transpiler 跳过——这里用 Prefix 更稳健（不依赖 IL 结构）。
    /// </summary>
    [HarmonyPatch(typeof(Actor), "updateParallelChecks")]
    public static class FlightParallelCheckPatch
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        public static void Prefix(Actor __instance)
        {
            try
            {
                if (HighTierFlight.HighTierCount == 0) return;
                if (__instance == null || !__instance.isAlive()) return;
                if (!HighTierFlight.IsHighTier(__instance)) return;
                float dt = World.world != null ? (float)World.world.elapsed : 0f;
                HighTierFlight.MaintainHeight(__instance, dt);
            }
            catch { }
        }
    }

    /// <summary>
    /// 路径直飞：11 阶+ 单位 goTo 时清空原版 A* 路径、只加目标点 → 直线飞越山/水/建筑/其他单位。
    /// 对齐玄门 FlightSystem.goTo 直飞；带 try-catch，失败时放行原版寻路（最坏退化为原行为，不崩）。
    /// </summary>
    [HarmonyPatch(typeof(ActorMove), "goTo")]
    public static class FlightGoToPatch
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        public static bool Prefix(Actor pActor, WorldTile pTileTarget, ref ExecuteEvent __result)
        {
            try
            {
                if (pActor == null || pTileTarget == null) return true;
                if (HighTierFlight.HighTierCount == 0) return true;
                if (!pActor.isAlive() || !HighTierFlight.IsHighTier(pActor)) return true;

                pActor.clearOldPath();
                if (pActor.current_path == null) return true;
                pActor.current_path.Add(pTileTarget);
                __result = ExecuteEvent.True;
                return false;
            }
            catch { return true; }
        }
    }

    /// <summary>
    /// v0.30.6：不再伪造"悬浮"——悬浮只改贴图高度（move_jump_offset），会造成贴图与实体错位。
    /// 飞行高度由 position_height 驱动，渲染与实体一致。
    /// </summary>
    [HarmonyPatch(typeof(Actor), "isHovering")]
    internal static class ActorHoverPatch
    {
        private static void Postfix(Actor __instance, ref bool __result)
        {
            try
            {
                if (HighTierFlight.HighTierCount == 0) return;
                if (__result || __instance == null || !__instance.isAlive()) return;
                if (!HighTierFlight.IsHighTier(__instance)) return;
                __result = false;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
