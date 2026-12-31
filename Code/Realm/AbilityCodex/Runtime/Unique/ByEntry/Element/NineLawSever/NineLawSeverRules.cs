using System;

namespace Code.Realm.AbilityCodex
{
    /// <summary>九律归属的本源系：火对应烬期，水对应涸期。</summary>
    public enum NineLawSeverBranch
    {
        /// <summary>火之九律（sprite_001..009）：失律斩断后进入烬期。</summary>
        Fire = 0,
        /// <summary>水之九律（sprite_137..145）：失律斩断后进入涸期。</summary>
        Water = 1,
        /// <summary>雷之九律（sprite_291..299）：失律斩断后进入雷竭期（阈值同火/水，按本源系隔离）。</summary>
        Thunder = 2,
    }

    /// <summary>
    /// 九律「失律 / 烬期 / 涸期」纯逻辑规则（不依赖 UnityEngine / Actor，可直接单测）。
    /// 口径见《火本源论篇章》§二「付不起就断」、§七「失律、烬与反噬」与《水本源论篇章》§二、§七：
    /// <list type="bullet">
    ///   <item><b>失律</b>：气血类代价付不起时，本次不显化，斩断承用；斩断期内该系九律被动全部不触发。</item>
    ///   <item><b>烬期 / 涸期</b>：重度承用（短窗口内多次显化）后的虚弱期；期间显化变钝（伤害与状态时长按衰减系数打折），
    ///   但仍可显化；斩断期结束后若仍留在虚弱期内，按虚弱口径结算。</item>
    /// </list>
    /// 全部阈值集中在本文件，数值为实现口径，已在两份《九律途径被动表》§二注明。
    /// </summary>
    public static class NineLawSeverRules
    {
        // —— 失律（付不起就断）常量表 ——

        /// <summary>付不起判定的安全余量：扣完代价后气血比例再低于此余量即视为付不起（避免把承用者扣到濒死）。</summary>
        public const float PaySafetyReserveRatio = 0.05f;

        /// <summary>失律斩断持续时长（秒）：期间该系九律被动完全不显化。</summary>
        public const float BreakDurationSeconds = 6f;

        // —— 烬期 / 涸期（重度承用虚弱）常量表 ——

        /// <summary>重度承用统计窗口（秒）：窗口内显化次数达到 <see cref="HeavyUseCount"/> 即进入虚弱期。</summary>
        public const float HeavyUseWindowSeconds = 4f;

        /// <summary>窗口内显化次数阈值：达到该次数即视为重度承用。</summary>
        public const int HeavyUseCount = 3;

        /// <summary>虚弱期持续时长（秒）。</summary>
        public const float WeakDurationSeconds = 8f;

        /// <summary>虚弱期伤害衰减系数（1 = 不衰减）。</summary>
        public const float WeakDamageMul = 0.6f;

        /// <summary>虚弱期状态 / 显化时长衰减系数（1 = 不衰减）。</summary>
        public const float WeakDurationMul = 0.6f;

        /// <summary>
        /// 纯状态：按「单位 × 本源系」隔离。运行时注册表以 Actor 身份落键，
        /// 时钟由接线方传入（纯规则不读 <c>Time.realtimeSinceStartup</c>）。
        /// 持久化口径：失律 / 烬期 / 涸期都是短期运行时状态，挂在 <c>ConditionalWeakTable</c>
        /// 随单位回收，世界重建时一并清空，**不进存档**；重进世界后按全新状态重建即可。
        /// </summary>
        public sealed class State
        {
            /// <summary>失律斩断截止时刻（秒，单调时钟）；达到或早于该时刻即不再斩断。</summary>
            public double BreakUntil;

            /// <summary>烬期 / 涸期截止时刻（秒，单调时钟）。</summary>
            public double WeakUntil;

            /// <summary>重度承用统计窗口内已记账的显化次数。</summary>
            public int ManifestCount;

            /// <summary>重度承用统计窗口起始时刻（秒）。</summary>
            public double WindowStart;

            /// <summary>最近一次失律斩断发生时刻（秒，单调时钟）；0 = 从未失律。</summary>
            public double LastBreakAt;

            /// <summary>斩断事件待消费标记：true 表示自上次消费后又发生了一次失律斩断，供演出层一次性订阅。</summary>
            public bool BreakEventPending;
        }

        /// <summary>
        /// 九律状态只读快照（纯 DTO，无 Actor / UnityEngine 依赖）：供 <c>AbilityKit</c> / 各九律系统 /
        /// 演出层 / 单位详情面板统一读取。断供 = 处于失律斩断期（<see cref="IsDisrupted"/>）；
        /// 烬期 / 涸期是斩断之外的重度承用虚弱期，只衰减伤害与时长，不禁止显化。
        /// </summary>
        public sealed class NineLawSeverState
        {
            /// <summary>所属本源系（火 = 烬期，水 = 涸期）。</summary>
            public NineLawSeverBranch Branch;

            /// <summary>是否失律斩断期（断供中：被动不触发、不造成伤害 / 状态 / 铺场）。</summary>
            public bool IsDisrupted;

            /// <summary>是否烬期 / 涸期虚弱期（变钝，不禁止显化）。</summary>
            public bool IsWeak;

            /// <summary>是否供能中（= 未处于失律斩断期）。虚弱期仍供能，只是变钝。</summary>
            public bool IsSupplied;

            /// <summary>当前伤害衰减系数（正常 1，虚弱期 <see cref="WeakDamageMul"/>）。</summary>
            public float DamageMul;

            /// <summary>当前状态 / 显化时长衰减系数（正常 1，虚弱期 <see cref="WeakDurationMul"/>）。</summary>
            public float DurationMul;

            /// <summary>失律斩断截止时刻（秒）；0 = 从未斩断。</summary>
            public double BreakUntil;

            /// <summary>烬期 / 涸期截止时刻（秒）；0 = 不在虚弱期。</summary>
            public double WeakUntil;

            /// <summary>是否有待消费的斩断事件（失律发生瞬间的一次性挂点，供演出层读取）。</summary>
            public bool HasPendingBreakEvent;

            /// <summary>最近一次失律斩断发生时刻（秒）；无待消费事件时为 0。</summary>
            public double BreakAt;
        }

        /// <summary>气血代价是否付得起：代价为非气血类（ratio ≤ 0）直接放行；否则当前气血比例必须高于「代价比例 + 安全余量」。</summary>
        public static bool CanPayCost(float pHealthRatio, float pCostRatio)
        {
            if (pCostRatio <= 0f) return true;
            return pHealthRatio > pCostRatio + PaySafetyReserveRatio;
        }

        /// <summary>当前是否处于失律斩断期（完全不显化）。</summary>
        public static bool IsDisabled(State pState, double pNow)
        {
            return pState != null && pNow < pState.BreakUntil;
        }

        /// <summary>当前是否处于虚弱期（变钝，不禁止显化）。</summary>
        public static bool IsWeak(State pState, double pNow)
        {
            return pState != null && pNow < pState.WeakUntil;
        }

        /// <summary>虚弱期伤害系数：正常 1，虚弱期取 <see cref="WeakDamageMul"/>。</summary>
        public static float DamageMul(State pState, double pNow)
        {
            return IsWeak(pState, pNow) ? WeakDamageMul : 1f;
        }

        /// <summary>虚弱期时长系数：正常 1，虚弱期取 <see cref="WeakDurationMul"/>。</summary>
        public static float DurationMul(State pState, double pNow)
        {
            return IsWeak(pState, pNow) ? WeakDurationMul : 1f;
        }

        /// <summary>显化前闸：斩断期内拒绝显化；纯判定，不修改状态。</summary>
        public static bool MayManifest(State pState, double pNow)
        {
            return !IsDisabled(pState, pNow);
        }

        /// <summary>
        /// 被动演出闸：斩断期内返回 true（停播该系命中 / 受击像素演出）；虚弱期照播，不受影响。
        /// 纯判定，不修改状态；与显化闸 <see cref="MayManifest"/> 同口径——只禁斩断期、不禁虚弱期。
        /// </summary>
        public static bool SuppressPassiveFx(State pState, double pNow)
        {
            return IsDisabled(pState, pNow);
        }

        /// <summary>付不起时登记失律：进入斩断期，并连带进入一段虚弱期；清空重度承用计数；挂上一次性斩断事件。</summary>
        public static void RegisterBreak(State pState, double pNow)
        {
            if (pState == null) return;
            pState.BreakUntil = Math.Max(pState.BreakUntil, pNow + BreakDurationSeconds);
            pState.WeakUntil = Math.Max(pState.WeakUntil, pNow + WeakDurationSeconds);
            pState.ManifestCount = 0;
            pState.WindowStart = pNow;
            pState.LastBreakAt = pNow;
            pState.BreakEventPending = true;
        }

        /// <summary>
        /// 一次性消费斩断事件：有待消费的失律斩断时返回 true 并清掉标记，<paramref name="pBreakAt"/> 带回发生时刻；
        /// 无事件返回 false。供演出层订阅「断供 / 失律发生瞬间」挂点，纯规则不触碰 Actor / 特效。
        /// </summary>
        public static bool ConsumeBreakEvent(State pState, out double pBreakAt)
        {
            pBreakAt = 0d;
            if (pState == null || !pState.BreakEventPending) return false;
            pState.BreakEventPending = false;
            pBreakAt = pState.LastBreakAt;
            return true;
        }

        /// <summary>读只读快照：把当前状态折算成可被系统 / 演出层 / 面板消费的 DTO；纯判定，不改状态。</summary>
        public static NineLawSeverState Snapshot(State pState, NineLawSeverBranch pBranch, double pNow)
        {
            var snap = new NineLawSeverState
            {
                Branch = pBranch,
                IsDisrupted = IsDisabled(pState, pNow),
                IsWeak = IsWeak(pState, pNow),
                DamageMul = DamageMul(pState, pNow),
                DurationMul = DurationMul(pState, pNow),
                BreakUntil = pState == null ? 0d : pState.BreakUntil,
                WeakUntil = pState == null ? 0d : pState.WeakUntil,
                HasPendingBreakEvent = pState != null && pState.BreakEventPending,
                BreakAt = pState != null && pState.BreakEventPending ? pState.LastBreakAt : 0d,
            };
            snap.IsSupplied = !snap.IsDisrupted;
            return snap;
        }

        /// <summary>一次成功显化后记账：刷新重度承用计数，窗口内达到阈值即进入虚弱期并复位计数。</summary>
        public static void RecordManifestation(State pState, double pNow)
        {
            if (pState == null) return;
            if (pNow - pState.WindowStart > HeavyUseWindowSeconds)
            {
                pState.WindowStart = pNow;
                pState.ManifestCount = 0;
            }
            pState.ManifestCount++;
            if (pState.ManifestCount >= HeavyUseCount)
            {
                pState.WeakUntil = Math.Max(pState.WeakUntil, pNow + WeakDurationSeconds);
                pState.ManifestCount = 0;
                pState.WindowStart = pNow;
            }
        }
    }
}
