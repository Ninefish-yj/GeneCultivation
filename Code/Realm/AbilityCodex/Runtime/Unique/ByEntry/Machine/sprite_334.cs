
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class TechnokinesisSystem : AbilitySystem
    {
        internal TechnokinesisSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage * 0.4f, 0.85f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.3f);
            if (pCtx.Target != null)
                AbilityKit.Mark(pCtx, pCtx.Target);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            // 念力锁定：被标记的目标在下一跳被隔空拆解
            if (pCtx.Target != null && AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Target.current_position, 2.5f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.45f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Target.current_position, 2.5f, "slowness", 2f);
            }
            else
            {
                AbilityKit.AreaDamage(pCtx.Caster, anchor, radius * 0.75f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.025f);
            }
        }
    }
}
