using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>涅槃（第九律）：火的尽头不是熄灭，是重来。承用者受致命一击时以寿数为薪，
    /// 全场同时被灼，本人回到完整；此律不可连用。</summary>
    internal sealed class NirvanaSystem : AbilitySystem
    {
        private const float TriggerCooldown = 120f;
        private const float FieldRadius = 5f;

        internal NirvanaSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            // 斩断闸先于冷却闸：斩断期内该系被动全禁，免死同样不触发；不触碰免死冷却（照走、不暂停不重置）。
            if (!SeverMayManifest(pCtx)) return 1f;
            // 付不起就断：冷却期内不再承认这次承用。
            float mul = AbilityStruckKit.NegateLethal(pCtx, pIncomingDamage, TriggerCooldown, 1f);
            if (mul <= 0f && pCtx != null && pCtx.Caster != null && pCtx.Caster.isAlive())
            {
                Vector2 center = pCtx.Caster.current_position;
                AbilityKit.AreaDamage(pCtx.Caster, center, FieldRadius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.4f);
                AbilityKit.AreaStatus(pCtx.Caster, center, FieldRadius,
                    "burning", pCtx.Entry.StatusDuration);
            }
            return mul;
        }
    }
}
