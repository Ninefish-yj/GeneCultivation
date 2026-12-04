
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class StormPrisonSystem : AbilitySystem
    {
        internal StormPrisonSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.05f), 1.2f, 9f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 在指定区域布下雷网：入内者被反复电击，网眼随时间收紧。
            AbilityKit.SpawnField(pCtx, radius, 4.5f + pCtx.Stage, 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            // 网眼越收越紧，人越挣越慢
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slow", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.08f);

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
            // 雷网连着他的神经，网内每次放电都刺得他剧痛
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.05f), 1.2f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "stunned", 0.9f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1.2f);
        }
    }
}
