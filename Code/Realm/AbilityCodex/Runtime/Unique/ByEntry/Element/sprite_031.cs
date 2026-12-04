
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AbsoluteZeroSystem : AbilitySystem
    {
        internal AbsoluteZeroSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 9f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 温度逼近绝对零度，一切分子近乎停止：动作慢到定格。
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.6f + pCtx.Stage * 0.3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slow", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.07f);

            // 极寒也顺着他自己的经脉往回冻：每放一次都僵一分
            AbilityKit.SelfStatus(pCtx.Caster, "slow", 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "frozen", 2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1.5f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "frozen", 1.1f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }
}
