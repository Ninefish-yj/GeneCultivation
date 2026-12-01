
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class CriticalSystem : AbilitySystem
    {
        internal CriticalSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 临界：输出在阈值附近随机跳变，低血时靠闪避硬撑
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage * 1.3f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            bool overload = Random.value < 0.5f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (overload ? 0.3f : 0.15f));
            if (pCtx.Caster.getHealthRatio() < 0.5f)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
        }
    }
}
