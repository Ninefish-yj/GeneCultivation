
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SoulDrainSystem : AbilitySystem
    {
        internal SoulDrainSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            // 濒死者魂魄松动，摄魄能一次抽出更多
            bool dying = pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.5f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * (dying ? 0.34f : 0.16f) + damage * pCtx.Stage * 0.03f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (dying ? 0.09f : 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            if (dying)
                AbilityKit.Mark(pCtx, pCtx.Target);
            else
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
        }
    }
}
