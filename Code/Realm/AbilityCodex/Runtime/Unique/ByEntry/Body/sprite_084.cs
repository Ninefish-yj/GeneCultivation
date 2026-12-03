
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>影缚：脚下影子无声蔓延缠住对方的影；拽住别人时自己的动作也被拖住。</summary>
    internal sealed class ShadowBindSystem : AbilitySystem
    {
        internal ShadowBindSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);

            // 影子上一次已经搭上了，这一次就能把它钉死（标记循环，非 Stage）
            bool bound = AbilityKit.ConsumeMark(pCtx, pCtx.Target);

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"),
                (bound ? 2.2f : 1.5f) + pCtx.Stage * 0.6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.9f, "slowness", 3f + pCtx.Stage);

            if (bound)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            else
                AbilityKit.Mark(pCtx, pCtx.Target);

            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2.5f);
        }
    }
}
