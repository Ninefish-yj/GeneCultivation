
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MagneticStormSystem : AbilitySystem
    {
        internal MagneticStormSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 磁暴：铺一片持续磁场，先把铁器般的敌人震开，再在每跳里卷乱站位
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 2.6f + pCtx.Stage * 0.5f, 0.7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f);
            int swept = AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 2.4f);
            if (swept > 0)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.8f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.6f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.035f);
            // 强磁失控：每一跳有概率把圈内目标卷到新位置
            if (Random.value < 0.45f)
                AbilityShift.ScrambleInRadius(pCtx.Caster, anchor, radius * 0.85f, 8);
        }
    }
}
