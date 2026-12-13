using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>余烬不熄（第八律）：烧尽之后，仍有一部分不肯结束。
    /// 承用者受致命一击时折灰，一次性免死并收回一部分自己；折灰只能折一次。</summary>
    internal sealed class UndyingEmberSystem : AbilitySystem
    {
        private const float NegateCooldown = 45f;
        private const float RecoverRatio = 0.25f;

        internal UndyingEmberSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            // 折灰只能一次：冷却期内不再触发。
            return AbilityStruckKit.NegateLethal(pCtx, pIncomingDamage, NegateCooldown, RecoverRatio);
        }
    }
}
