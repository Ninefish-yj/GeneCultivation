
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AbilityField
    {
        internal readonly AbilityCastContext Ctx;
        internal readonly float Radius;
        internal readonly float TickEvery;
        internal readonly bool DomainVisual;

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

        internal AbilityField(AbilityCastContext pCtx, float pRadius, float pDuration, float pTickEvery, bool pDomainVisual = false)
        {
            Ctx = pCtx;
            Radius = pRadius;
            Remaining = pDuration;
            TickEvery = pTickEvery > 0.05f ? pTickEvery : 0.05f;
            DomainVisual = pDomainVisual;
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
    }
}
