
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>灵敏：腰身一拧从夹缝里滑出去，人群被他搅得站位全乱。</summary>
    internal sealed class AgilitySystem : AbilitySystem
    {
        internal AgilitySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.5f, 6f);

            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3.5f + pCtx.Stage * 0.7f);

            // 从人缝里穿过去：把周围人的位置打乱（真实换位）
            int scrambled = AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius);
            if (scrambled > 0)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.5f + pCtx.Stage * 0.3f);
            }
            else
            {
                // 无人可穿：只能凭反应硬拼
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f + pCtx.Stage * 0.4f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.7f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            }

            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
