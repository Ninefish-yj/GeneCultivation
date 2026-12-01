
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class PseudoResurrectionSystem : AbilitySystem
    {
        internal PseudoResurrectionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            // 让刚死不久者短暂还魂，替自己再战片刻
            int count = 1;
            if (pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.4f)
                count = 2;
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, count, pCtx.Center);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.08f + pCtx.Stage * 0.02f));
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            // 逆天还魂的代价：自己的寿元被扣去一截
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
