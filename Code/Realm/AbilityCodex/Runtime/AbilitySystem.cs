using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 途径结算基类。超能是修炼途径：不主动出手，只在承用者命中、受击与常驻节拍上显化。
    /// 结算协议保留 OnRelease/OnCast 供将来的招式层复用，途径实现一律走被动钩子。
    /// </summary>
    internal class AbilitySystem
    {
        internal readonly string Id;
        internal readonly AbilityCodexEntry Entry;

        internal AbilitySystem(AbilityCodexEntry pEntry)
        {
            Entry = pEntry;
            Id = pEntry != null ? pEntry.Id : null;
        }

        internal virtual bool OnPrepare(AbilityCastContext pCtx)
        {
            return true;
        }

        internal virtual void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.ExecuteDefault(pCtx);
        }

        /// <summary>蓄力段开始钩子：条目进入待施放登记、蓄力演出起手时触发。默认空实现。</summary>
        internal virtual void OnChargeStart(AbilityCastContext pCtx) { }

        /// <summary>释放结算钩子：蓄力结束或同步施放时真正结算的入口。默认转调 OnCast，
        /// 既有子类覆写 OnCast 的路径保持不变。</summary>
        internal virtual void OnRelease(AbilityCastContext pCtx)
        {
            OnCast(pCtx);
        }

        /// <summary>中断/取消清理钩子：待施放被取消（死亡、目标脱战、外部 CancelCharge）时触发。默认空实现。</summary>
        internal virtual void OnCancel(AbilityCastContext pCtx) { }

        internal virtual void OnHit(AbilityCastContext pCtx, Actor pVictim) { }

        /// <summary>受击方反应：自己被命中时触发（格挡/反弹/免死/反扑）。
        /// 返回伤害倍率（0~1，1=不减免）；可在内部对 pAttacker 造成反弹/反击。
        /// 与 OnHit 正交：OnHit 是“我打中了谁”，OnStruck 是“谁打中了我”。</summary>
        internal virtual float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage) { return 1f; }

        internal virtual void OnTick(AbilityCastContext pCtx, float pDt) { }

        /// <summary>场域：有单位踏进来。一次性的入场反应放这里，不要塞进每跳结算。</summary>
        internal virtual void OnFieldEnter(AbilityCastContext pCtx, Actor pActor) { }

        /// <summary>场域：单位仍留在场内，按节拍持续承用。dt 是本跳步长。</summary>
        internal virtual void OnFieldStay(AbilityCastContext pCtx, Actor pActor, float pDt) { }

        /// <summary>场域：单位离开（走出去、死掉、或被推开）。收尾放这里。</summary>
        internal virtual void OnFieldExit(AbilityCastContext pCtx, Actor pActor) { }
        internal virtual void OnExpire(AbilityCastContext pCtx) { }

        /// <summary>被动触发冷却闸：未到点返回 false 且不推进计时；到点返回 true 并记下本次时刻。</summary>
        internal static bool PassiveReady(AbilityRuntimeState pState, float pCooldown)
        {
            if (pState == null) return true;
            float now = Time.realtimeSinceStartup;
            if (pCooldown > 0f && now - pState.LastPassiveAt < pCooldown) return false;
            pState.LastPassiveAt = now;
            return true;
        }

        /// <summary>被动自付代价：按条目代价类型折成气血扣减，留 1 点不自杀。</summary>
        internal static void PayPassiveCost(Actor pCaster, float pMaxHealthRatio)
        {
            if (pCaster == null || pCaster.getHealth() <= 1f || pMaxHealthRatio <= 0f) return;
            float maxHp = Mathf.Max(1f, pCaster.getMaxHealth());
            int cost = Mathf.RoundToInt(maxHp * Mathf.Clamp(pMaxHealthRatio, 0f, 0.5f));
            int floor = Mathf.Max(1, Mathf.RoundToInt(pCaster.getHealth()) - 1);
            cost = Mathf.Clamp(cost, 0, floor);
            if (cost > 0) pCaster.changeHealth(-cost);
        }

        // —— 九律失律 / 烬期 / 涸期接线（规则与阈值见 NineLawSeverRules，状态隔离见 NineLawSeverRegistry） ——

        /// <summary>失律斩断闸：斩断期内返回 false（本次不显化）；放行后调用方继续冷却 / 代价 / 结算。</summary>
        protected bool SeverMayManifest(AbilityCastContext pCtx)
        {
            return NineLawSeverRegistry.MayManifest(pCtx);
        }

        /// <summary>
        /// 气血代价闸：付得起返回 true；付不起则登记失律（斩断承用进入烬期 / 涸期）并返回 false。
        /// 非气血类代价（ratio ≤ 0）直接放行。
        /// </summary>
        protected bool SeverTryPay(AbilityCastContext pCtx, float pCostRatio)
        {
            NineLawSeverBranch branch = NineLawSeverRegistry.BranchOf(pCtx.Entry);
            if (NineLawSeverRegistry.CanPay(pCtx.Caster, branch, pCostRatio)) return true;
            NineLawSeverRegistry.RegisterBreak(pCtx.Caster, branch);
            return false;
        }

        /// <summary>一次成功显化记账：重度承用计数，达到阈值进入虚弱期。</summary>
        protected void SeverRecord(AbilityCastContext pCtx)
        {
            NineLawSeverRegistry.RecordManifestation(pCtx.Caster, NineLawSeverRegistry.BranchOf(pCtx.Entry));
        }

        /// <summary>虚弱期伤害系数（正常 1，虚弱期按规则衰减）。</summary>
        protected float SeverDamageMul(AbilityCastContext pCtx)
        {
            return NineLawSeverRegistry.DamageMul(pCtx.Caster, NineLawSeverRegistry.BranchOf(pCtx.Entry));
        }

        /// <summary>虚弱期时长系数（正常 1，虚弱期按规则衰减）。</summary>
        protected float SeverDurationMul(AbilityCastContext pCtx)
        {
            return NineLawSeverRegistry.DurationMul(pCtx.Caster, NineLawSeverRegistry.BranchOf(pCtx.Entry));
        }
    }
}
