
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class GateOfReincarnationSystem : AbilitySystem
    {
        internal GateOfReincarnationSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
            // 轮回之门把目标拖过门去，位置交换；换不动则直接震开
            bool banished = false;
            try { banished = AbilityShift.Swap(pCtx.Caster, pCtx.Target, AbilityShift.TintOf(pCtx.Entry)); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S295] swap " + ex.Message); }
            if (banished)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.2f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            }
            else
            {
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.6f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            }
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
