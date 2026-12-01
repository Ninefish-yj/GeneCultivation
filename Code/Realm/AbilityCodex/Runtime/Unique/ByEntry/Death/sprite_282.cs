
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class WraithSystem : AbilitySystem
    {
        internal WraithSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            int count = 1 + (pCtx.Stage >= 2 ? 1 : 0);
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, count, pCtx.Center);
            // 怨灵只认生前所恨之人，标记后便紧咬不放
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            if (UnityEngine.Random.value < 0.5f)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
            else
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
        }
    }
}
