// ============================================================
// 高阶位特权：飞行 + 环境免疫（v0.59.11 对齐玄门/启源/鬼谷重构）
// 11 阶+ 存活单位：御空不落地、直线飞越地形。
// 做法（纯表现不碰 AI 决策，只拦截移动/物理热路径）：
//   · Actor.updateFall Prefix：每帧维持 position_height 到 FLY_HEIGHT，跳过原版重力
//   · Actor.updateParallelChecks Prefix：双保险，进原方法前先维持高度（防原版二次落地吸附）
//   · ActorMove.goTo Prefix：飞行单位清空路径只加目标点 → 直线飞越山/水/建筑
//   · setFlying 状态位低频保持（1s），维持原版"飞行单位"判定
//   · 岩浆/火焰/溺水：getHit 里把 11 阶+ 的"无来源伤害"归零（ImmuneToEnvironment）
// v0.59.27 修"御空单位不走动"：
//   · b1_checkUnderForce Prefix：原版把 position_height != 0 当成"跳跃中"→ 每帧
//     skipBehaviour()，而御空高度是常驻的 → AI/路径永久停摆。只保留 under_forces 分支。
//   · 外力收尾：under_forces 的原版出口是"落地"，御空单位永远落不了地 → 超时主动复位。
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
            try { _forceSince.Remove(a); } catch { }
        }

        /// <summary>全量重建登记表（世界加载/读档时调用，一次性 O(单位数)）</summary>
        public static void RebuildRegistry()
        {
            try
            {
                _highTier.Clear();
                _forceSince.Clear();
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

        // ============================================================
        //  v0.59.27 外力收尾
        //  原版 under_forces 只有一个正常出口：stopForce()，而它的触发条件是
        //  "落地（updateVelocity 里 position_height <= 0）"。御空单位高度被钉在
        //  FLY_HEIGHT 永远落不了地 → under_forces 永久为真，后果是双杀：
        //    · b1_checkUnderForce 每帧 skipBehaviour() → AI/路径推进全停
        //    · u4_deadCheck 每帧 skipUpdates() → 连计时器、移动插值都停
        //  表现就是"被打一下就彻底僵住"。这里给外力设上限时长，到点主动收尾。
        // ============================================================
        private static readonly Dictionary<Actor, float> _forceSince = new Dictionary<Actor, float>();

        /// <summary>外力最长持续（真实秒）。原版靠落地结束，通常 &lt;0.5s；这里留一点余量。</summary>
        private const float MAX_FORCE_SECONDS = 0.45f;

        /// <summary>
        /// 外力超时收尾：清速度、退出 under_forces、把高度按回御空值。
        /// 只做 stopForce() 的"状态复位"部分，不走 c_action_landed 回调——
        /// 御空单位本来就不该触发落地地块动作（踩火/踩岩浆）。
        /// </summary>
        public static void ReleaseOverdueForce(Actor a)
        {
            if (a == null) return;
            if (!a.under_forces) { _forceSince.Remove(a); return; }
            float now = Time.unscaledTime;
            if (!_forceSince.TryGetValue(a, out float since))
            {
                _forceSince[a] = now;
                return;
            }
            if (now - since < MAX_FORCE_SECONDS) return;
            _forceSince.Remove(a);
            try
            {
                a.velocity = Vector3.zero;
                a.under_forces = false;
                a.position_height = FLY_HEIGHT;
                a.dirty_current_tile = true;
            }
            catch { }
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
                // v0.59.27：外力（击退/爆炸）落不了地就收不了尾，先兜住这个死循环
                try { HighTierFlight.ReleaseOverdueForce(__instance); } catch { }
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

    /// <summary>
    /// 行为解冻（v0.59.27）——"御空单位不走动"的根因就在这里。
    ///
    /// 原版 b1_checkUnderForce：
    ///   if (under_forces)                             skipBehaviour();
    ///   else if (asset.update_z &amp;&amp; position_height != 0f) skipBehaviour();
    /// 第二个分支是给"跳跃/被抛飞中"用的——离地 == 短暂失控，落地即恢复。
    /// 但 11 阶+ 的高度是常驻的 6.0，这个分支就变成**每帧无条件**冻结行为：
    ///   b2 目标检查 / b3 寻敌 / b4 任务校验 / b5 路径推进 / b6_0 决策 / b6 AI
    /// 全都带 !_beh_skip 前置条件，于是单位悬停后永久不决策、不推进路径——
    /// 看起来就是"飞起来就不动了"（它永远不会落地，所以永远等不到解锁）。
    ///
    /// 这里只跳过高度分支，under_forces 分支照旧（真被外力抛飞时仍按原版失控）。
    /// </summary>
    [HarmonyPatch(typeof(Actor), "b1_checkUnderForce")]
    public static class FlightBehaviourPatch
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        public static bool Prefix(Actor __instance)
        {
            try
            {
                if (HighTierFlight.HighTierCount == 0) return true;
                if (__instance == null || !__instance.isAlive()) return true;
                if (!HighTierFlight.IsHighTier(__instance)) return true;
                if (__instance.under_forces) __instance.skipBehaviour();   // 外力抛飞：维持原版失控
                return false;                                              // 高度不是"跳跃中"：不冻结行为
            }
            catch { return true; }
        }
    }

    /// <summary>
    /// <summary>
    /// 空中单位互相够得着（v0.59.40 重写，替代 v0.59.27 的"只折目标"）。
    ///
    /// 原版 Actor.tryToAttack 的高度相关判定（反编译口径）：
    ///   if (hasMeleeAttack() &amp;&amp; pTarget != null &amp;&amp; pTarget.position_height > 0f) return false;
    ///   ……
    ///   float dist = 2D 距离 + target.getHeight();        // getHeight = position_height + hitbox_bonus_height
    ///   new_point = Toolbox.getNewPoint(..., dist - target_size, true);
    ///
    /// v0.59.27 只把"目标"的高度折平，解决了地面近战打不到天上的问题；但两个 11 阶+ 单位对打
    /// 仍然打不着：攻击者自己也在 6 格高、hitbox 还被 setFlying 顶到 8，
    /// 算出的出手点比目标高出一整截 → 近战挥空 / 射程按 3D 算永远差一截。
    ///
    /// 现在的做法：在 tryToAttack 这一次调用内把双方高度一起折平，算完立刻还原。
    ///   · 攻击者是 11 阶+ 且在空中 → 折自己（"空中打空中"失败的关键就在这里）；
    ///   · 目标是 11 阶+ 且在空中、并且已经贴脸 → 折目标；
    ///   · 贴脸才折目标：远处仍按原版"够不着"，空中单位保留"你打不到我"的价值。
    /// 折叠只在同步调用内存在，帧渲染前已还原，玩家看不到高度跳变。
    /// 用 _depth 计数处理 tryToAttack 的重入（普攻回调 → 招式 → 连锁攻击）。
    /// </summary>
    [HarmonyPatch(typeof(Actor), "tryToAttack")]
    public static class FlightMeleeReachPatch
    {
        /// <summary>贴脸判定的宽容量（格）：寻路落点有小误差，卡死在边界会偶发"贴脸不出手"。</summary>
        private const float ReachSlack = 0.4f;

        private static int _depth;
        private static Actor _self;
        private static float _selfHeight, _selfHitbox;
        private static Actor _target;
        private static float _targetHeight, _targetHitbox;

        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        public static void Prefix(Actor __instance, BaseSimObject pTarget, bool pDoChecks)
        {
            _depth++;
            if (_depth > 6) Restore();               // 兜底：Finalizer 若因版本差异没绑上，别让深度无限涨
            if (_depth > 1) return;                  // 重入：外层折叠仍生效，内层不再动
            try
            {
                if (!pDoChecks || __instance == null || pTarget == null) return;
                if (HighTierFlight.HighTierCount == 0) return;

                // ① 攻击者自己在空中：折平自身高度与命中盒，避免"我在空中"被当成跳跃中/3D 距离不够
                if (HighTierFlight.IsHighTier(__instance) && __instance.position_height > 0f)
                {
                    _self = __instance;
                    _selfHeight = __instance.position_height;
                    _selfHitbox = __instance.hitbox_bonus_height;
                    __instance.position_height = 0f;
                    __instance.hitbox_bonus_height = GroundHeightOf(__instance);
                }

                // ② 目标在空中：只有贴脸才折（远处维持原版拦截）
                Actor target = pTarget as Actor;
                if (target == null || !target.isAlive() || target.position_height <= 0f) return;
                if (!HighTierFlight.IsHighTier(target)) return;

                float reach = __instance.getAttackRange() + target.stats["size"] + ReachSlack;
                if (Toolbox.SquaredDistVec2Float(__instance.current_position, target.current_position) >= reach * reach)
                    return;

                _target = target;
                _targetHeight = target.position_height;
                _targetHitbox = target.hitbox_bonus_height;
                target.position_height = 0f;
                target.hitbox_bonus_height = GroundHeightOf(target);
            }
            catch
            {
                Restore();                            // 折叠中途出错：先还原，别把高度留在 0
            }
        }

        /// <summary>无论原方法正常返回还是抛异常，都要还原——否则单位会永久掉到地上。</summary>
        [HarmonyFinalizer]
        public static System.Exception Finalizer(System.Exception __exception)
        {
            if (_depth > 0) _depth--;
            if (_depth == 0) Restore();
            return __exception;
        }

        private static float GroundHeightOf(Actor a)
        {
            return a.asset != null && a.asset.default_height > 0f ? a.asset.default_height : 2f;
        }

        private static void Restore()
        {
            try
            {
                if (_self != null)
                {
                    _self.position_height = _selfHeight;
                    _self.hitbox_bonus_height = _selfHitbox;
                }
            }
            catch { }
            try
            {
                if (_target != null)
                {
                    _target.position_height = _targetHeight;
                    _target.hitbox_bonus_height = _targetHitbox;
                }
            }
            catch { }
            _self = null;
            _target = null;
            _depth = 0;
        }
    }
}
