using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>归墟（第九律）：水的尽头不是干涸，是回归。承用者受致命一击时以寿数为引，
    /// 全场同时沉没，本人回到完整；此律不可连用。</summary>
    internal sealed class ReturnToTheDeepSystem : AbilitySystem
    {
        private const float TriggerCooldown = 120f;
        private const float FieldRadius = 5f;

        internal ReturnToTheDeepSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            // 斩断闸先于冷却闸：斩断期内该系被动全禁，免死同样不触发；不触碰免死冷却（照走、不暂停不重置）。
            if (!SeverMayManifest(pCtx)) return 1f;
            // 不可连用：冷却期内不再承认这次承用。
            float mul = AbilityStruckKit.NegateLethal(pCtx, pIncomingDamage, TriggerCooldown, 1f);
            if (mul <= 0f && pCtx != null && pCtx.Caster != null && pCtx.Caster.isAlive())
            {
                Vector2 center = pCtx.Caster.current_position;
                AbilityKit.AreaDamage(pCtx.Caster, center, FieldRadius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.4f);
                AbilityKit.AreaStatus(pCtx.Caster, center, FieldRadius,
                    "slowness", pCtx.Entry.StatusDuration);
            }
            return mul;
        }
    }
}