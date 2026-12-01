
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>通背：劲力从后背反常发出，角度刁钻到对手完全料不到；代价是脊背剧痛。</summary>
    internal sealed class BackChannelSystem : AbilitySystem
    {
        internal BackChannelSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);

            // 出招角度是反的：对手读不出来，时不时被结结实实砸中
            bool blindSide = UnityEngine.Random.value < 0.35f;

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + pCtx.Stage * 0.06f) * (blindSide ? 1.7f : 1f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned",
                1.2f + (blindSide ? 0.8f : 0f));
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2.5f + pCtx.Stage * 0.5f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, blindSide ? 2.2f : 1.2f);

            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }
    }
}
