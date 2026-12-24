
using System.Collections.Generic;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AbilityField
    {
        internal readonly AbilityCastContext Ctx;
        internal readonly float Radius;
        internal readonly float TickEvery;

        /// <summary>锚点模式：跟随施法者或锁定展开快照点（#443）。</summary>
        internal readonly AbilityAnchorMode AnchorMode;

        /// <summary>定点模式下缓存的展开点；跟随模式下作为施法者失效时的兜底位置。</summary>
        internal readonly Vector2 AnchorPos;

        /// <summary>主元素快照，节拍可刷新（#443 批次2 由驻留节拍填充）。</summary>
        internal string Element;

        /// <summary>压制判定缓存：周边是否存在更高阶敌对，节拍刷新（#443 批次2）。</summary>
        internal bool SuppressCached;

        internal float Remaining;
        internal float SinceTick;

        // ---- 全 136 超能领域 · 运行时收域状态（见 DomainSustain / AbilitySystemManager；非领域场域不用）----
        /// <summary>域维持预算剩余（秒，不固定；由 DomainSustain 按境界/门槛/品质/灵力初始化并逐拍消耗）。</summary>
        internal float DomainSustainLeft;
        /// <summary>已连续无敌人时长（秒，用于脱战宽限判收域）。</summary>
        internal float DomainNoEnemySeconds;
        /// <summary>是否已初始化域维持状态。</summary>
        internal bool DomainInitialized;
        /// <summary>最近一次敌人采样结果（0.25s 节拍）。</summary>
        internal bool DomainHasNearbyEnemy;
        /// <summary>敌人采样倒计时（秒）。</summary>
        internal float DomainEnemyClock;

        // 场内占用：进、留、离三件事的分界靠这份表，而不是靠每跳扫一遍全场。
        private readonly Dictionary<long, Actor> _inside = new Dictionary<long, Actor>(16);
        private readonly HashSet<long> _seen = new HashSet<long>();
        private readonly List<Actor> _entered = new List<Actor>(8);
        private readonly List<Actor> _left = new List<Actor>(8);

        /// <summary>本跳新进入的单位（Sweep 后有效，下一个节拍前有效）。</summary>
        internal IReadOnlyList<Actor> Entered { get { return _entered; } }

        /// <summary>本跳离开的单位。</summary>
        internal IReadOnlyList<Actor> Left { get { return _left; } }

        /// <summary>在场单位数，供 UI 与判定读。</summary>
        internal int Occupancy { get { return _inside.Count; } }

        /// <summary>在场单位只读视图（id → 单位），节拍里做持续承用用。</summary>
        internal IReadOnlyDictionary<long, Actor> Inside { get { return _inside; } }

        /// <summary>场上是否还有活人；无人且已过最短存续，可提前收场。</summary>
        internal bool HasLivingOccupant()
        {
            foreach (KeyValuePair<long, Actor> kv in _inside)
            {
                if (kv.Value != null && kv.Value.isAlive()) return true;
            }
            return false;
        }

        internal AbilityField(AbilityCastContext pCtx, float pRadius, float pDuration, float pTickEvery)
        {
            Ctx = pCtx;
            Radius = pRadius;
            Remaining = pDuration;
            TickEvery = pTickEvery > 0.05f ? pTickEvery : 0.05f;
            AnchorMode = pCtx != null ? AbilityAnchor.ResolveMode(pCtx.Entry) : AbilityAnchorMode.FixedPoint;
            AnchorPos = pCtx != null ? pCtx.Center : Vector2.zero;
            Element = null;
            SuppressCached = false;
        }

        /// <summary>当前锚点：跟随类取施法者实时位置；定点类（或施法者已失效）回退展开快照。</summary>
        internal Vector2 CurrentAnchor()
        {
            if (AnchorMode == AbilityAnchorMode.FollowCaster
                && Ctx != null && Ctx.Caster != null && Ctx.Caster.isAlive())
            {
                return Ctx.Caster.current_position;
            }
            return AnchorPos;
        }

        /// <summary>
        /// 按本跳实测的周边单位刷新占用，产出进入/离开两份名单。
        /// 判定用当前位置到锚点的直线距离，半径即 <see cref="Radius"/>，与演出环径同一口径。
        /// </summary>
        internal void Sweep(IList<Actor> pNearby)
        {
            _entered.Clear();
            _left.Clear();
            _seen.Clear();
            if (pNearby == null) return;

            Vector2 anchor = CurrentAnchor();
            float r2 = Radius * Radius;
            for (int i = 0; i < pNearby.Count; i++)
            {
                Actor a = pNearby[i];
                if (a == null || !a.isAlive()) continue;
                long id = a.getID();
                Vector2 d = a.current_position - anchor;
                if (d.sqrMagnitude > r2) continue;
                _seen.Add(id);
                if (!_inside.ContainsKey(id))
                {
                    _inside[id] = a;
                    _entered.Add(a);
                }
            }

            foreach (KeyValuePair<long, Actor> kv in _inside)
            {
                if (_seen.Contains(kv.Key)) continue;
                _left.Add(kv.Value);
            }
            for (int i = 0; i < _left.Count; i++)
            {
                Actor a = _left[i];
                if (a != null) _inside.Remove(a.getID());
            }
        }
    }
}
