using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class BearMightSystem : AbilitySystem
    {
        internal BearMightSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * (0.16f + pCtx.Stage * 0.05f));
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.4f + pCtx.Stage * 0.2f);

            // 全力砸向没受伤的敌人是震慑，砸向残躯只是推倒
            float targetHp = pCtx.Target != null && pCtx.Target.isAlive() ? pCtx.Target.getHealthRatio() : 0f;
            if (targetHp > 0.8f)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.2f);
            else
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f + pCtx.Stage * 0.5f);

            // 蛮力的代价：手变得粗笨，连自己的动作都拖沓
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage * 0.5f);
        }
    }
}
