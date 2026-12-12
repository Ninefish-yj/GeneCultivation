using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>余烬不熄（第八律）：受致命一击时折灰，一次性免死并收回一部分自己。</summary>
    internal sealed class UndyingEmberSystem : AbilitySystem
    {
        private const float NegateCooldown = 45f;
        private const float RecoverRatio = 0.25f;

        internal UndyingEmberSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            AbilityKit.SelfStatus(pCtx.Caster, "shield", Mathf.Clamp(pCtx.Entry.Duration, 4f, 20f));
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            // 折灰只能一次：冷却期内不再触发。
            return AbilityStruckKit.NegateLethal(pCtx, pIncomingDamage, NegateCooldown, RecoverRatio);
        }
    }
}
