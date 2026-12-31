using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>回澜（第八律）：流尽之后，仍有一脉不肯断绝。承用者受致命一击时把这一击的大半卸进水里，
    /// 再从退潮里收回一部分自己；回澜只能一次。</summary>
    internal sealed class ReturningWaveSystem : AbilitySystem
    {
        private const float NegateCooldown = 45f;
        private const float RecoverRatio = 0.2f;

        internal ReturningWaveSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            // 斩断闸先于冷却闸：斩断期内该系被动全禁，免死同样不触发；不触碰免死冷却（照走、不暂停不重置）。
            if (!SeverMayManifest(pCtx)) return 1f;
            // 回澜只能一次：冷却期内不再触发。
            return AbilityStruckKit.NegateLethal(pCtx, pIncomingDamage, NegateCooldown, RecoverRatio);
        }
    }
}