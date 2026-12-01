
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class HarmonicSystem : AbilitySystem
    {
        internal HarmonicSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 谐震：对上频率后，已标记的结构直接碎成齑粉
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.0f, 1.4f, 7f);
            bool shatter = pCtx.Target != null && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (pCtx.Target != null)
                AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f);
            float dmg = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (shatter ? 0.4f : 0.16f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, dmg);
            if (shatter)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f);
        }
    }
}
