
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AssemblySystem : AbilitySystem
    {
        internal AssemblySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 拼装：就地组装一座自动炮台，持续对标记目标开火
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage * 0.5f, 0.8f);
            if (pCtx.Target != null)
                AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f + pCtx.Stage * 0.4f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5f);
            if (pCtx.Target != null && AbilityKit.ConsumeMark(pCtx, pCtx.Target))
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Target.current_position, 2.2f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
            else
                AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.045f);
        }
    }
}
