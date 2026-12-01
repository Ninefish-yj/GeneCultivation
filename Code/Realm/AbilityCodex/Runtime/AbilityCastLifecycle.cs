
using System.Collections.Generic;
using Code.Core;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 条目层蓄力/持招生命周期：纯决策（是否蓄力、蓄力时长、重量缩放）+ 待施放登记册。
    /// 释放结算交回 AbilitySystemManager 静态桥接，避免反向依赖 Combat/Moves 层。
    /// </summary>
    internal static class AbilityCastLifecycle
    {
        // ---- B. 蓄力决策（纯函数，不触碰运行时状态）----

        /// <summary>是否走蓄力路径。返回 false 时同步释放，保持现行行为。</summary>
        internal static bool ShouldCharge(AbilityCodexEntry pEntry, int pTier, bool pHighSpeed)
        {
            if (pEntry == null) return false;
            if (pHighSpeed) return false;
            if (pTier <= 2) return false;

            AbilityEffectKind kind = pEntry.EffectKind;
            // 自面增益/治疗/护盾不蓄力
            if (kind == AbilityEffectKind.Heal
                || kind == AbilityEffectKind.Shield
                || kind == AbilityEffectKind.Buff)
                return false;
            // Utility 里只有 Buff/Field 是自身铺场，其余投掷/位移/标记仍按目标处理
            if (kind == AbilityEffectKind.Utility
                && (pEntry.Pattern == AbilityFxPattern.Buff || pEntry.Pattern == AbilityFxPattern.Field))
                return false;

            AbilityFxPattern pattern = pEntry.Pattern;
            if (pattern == AbilityFxPattern.Field
                || pattern == AbilityFxPattern.Attach
                || pattern == AbilityFxPattern.Buff)
                return false;

            return true;
        }

        /// <summary>蓄力基础时长（秒）。入 cue 后再由 MoveScript.Scale(Wind, tier) 折算，本函数不乘段位系数。</summary>
        internal static float ChargeSeconds(AbilityCodexEntry pEntry, int pTier)
        {
            if (pTier >= 10) return 0.28f;
            if (pTier >= 6) return 0.20f;
            return 0.12f;
        }

        /// <summary>重类招式蓄力光球缩放：只按 Pattern 分级，不叠 ScaleBoost/skillPower/Radius。</summary>
        internal static float ChargeScale(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return 1f;
            switch (pEntry.Pattern)
            {
                case AbilityFxPattern.Slash:
                case AbilityFxPattern.Projectile:
                case AbilityFxPattern.Wave:
                case AbilityFxPattern.Beam:
                case AbilityFxPattern.Chain:
                case AbilityFxPattern.Burst:
                case AbilityFxPattern.Summon:
                    return 1.2f;
                default:
                    return 1f;
            }
        }

        // ---- C. 待施放登记与编排 ----

        internal sealed class PendingCast
        {
            internal readonly AbilityCastContext Ctx;
            internal readonly CodexVariantPlan VariantPlan;
            internal readonly bool SelfCentered;
            internal readonly long CasterId;

            internal AbilitySystem System { get { return Ctx != null ? Ctx.System : null; } }
            internal AbilityRuntimeState State { get { return Ctx != null ? Ctx.State : null; } }
            internal AbilityCodexEntry Entry { get { return Ctx != null ? Ctx.Entry : null; } }
            internal Actor Target { get { return Ctx != null ? Ctx.Target : null; } }

            internal PendingCast(AbilityCastContext pCtx, CodexVariantPlan pVariantPlan, bool pSelfCentered)
            {
                Ctx = pCtx;
                VariantPlan = pVariantPlan;
                SelfCentered = pSelfCentered;
                CasterId = pCtx != null && pCtx.Caster != null ? pCtx.Caster.getID() : 0L;
            }
        }

        private static readonly Dictionary<Actor, PendingCast> _pending =
            new Dictionary<Actor, PendingCast>(16);

        /// <summary>每施法者至多一条待施放。</summary>
        internal static bool HasPending(Actor pCaster)
        {
            return pCaster != null && _pending.ContainsKey(pCaster);
        }

        internal static void Register(PendingCast pPending)
        {
            if (pPending == null || pPending.Ctx == null || pPending.Ctx.Caster == null) return;
            _pending[pPending.Ctx.Caster] = pPending;
        }

        internal static bool TryGet(Actor pCaster, out PendingCast pPending)
        {
            pPending = null;
            return pCaster != null && _pending.TryGetValue(pCaster, out pPending);
        }

        internal static void Drop(Actor pCaster)
        {
            if (pCaster != null) _pending.Remove(pCaster);
        }

        /// <summary>世界换绑时清空，与 Fields/State 重置同处。</summary>
        internal static void ClearAll()
        {
            _pending.Clear();
        }

        /// <summary>cue 回调入口：重新校验施法者存活、世界未暂停、非自面条目目标仍存活；
        /// 校验通过交回 manager 释放结算，失败摘登记并走 OnCancel。</summary>
        internal static void FireRelease(Actor pCaster)
        {
            if (!TryGet(pCaster, out PendingCast pending)) return;

            bool valid = pCaster != null && pCaster.isAlive()
                && World.world != null && !World.world.isPaused();
            if (valid && !pending.SelfCentered)
            {
                Actor target = pending.Target;
                valid = target != null && target.isAlive();
            }

            if (!valid)
            {
                Drop(pCaster);
                NotifyCancel(pending);
                return;
            }

            Drop(pCaster);
            AbilitySystemManager.CompleteRelease(pending);
        }

        /// <summary>外部取消入口：摘登记并回调 OnCancel 清理。</summary>
        internal static void CancelCharge(Actor pCaster)
        {
            if (!TryGet(pCaster, out PendingCast pending)) return;
            Drop(pCaster);
            NotifyCancel(pending);
        }

        private static void NotifyCancel(PendingCast pPending)
        {
            if (pPending == null) return;
            try
            {
                if (pPending.System != null) pPending.System.OnCancel(pPending.Ctx);
            }
            catch (System.Exception ex)
            {
                DSDebug.Verbose("[AbilitySystem] cancel " + (pPending.Entry != null ? pPending.Entry.Id : "?") + " " + ex.Message);
            }
        }
    }
}
