using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SplitPersonalitySystem : AbilitySystem
    {
        internal SplitPersonalitySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.6f, 8f);
            // 濒死时分裂得更急，多冒出一个「自己」
            bool desperate = pCtx.Caster.getHealthRatio() < 0.5f;
            int count = pCtx.Stage + (desperate ? 1 : 0);

            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry,
                count, pCtx.Center, "ghost");

            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage * 1.2f);
            // 两个意识共享记忆，互相掩护对方的破绽
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f + pCtx.Stage * 0.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f + pCtx.Stage);

            if (desperate)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);

            if (pCtx.Stage >= 2)
                AbilityKit.SpawnField(pCtx, radius * 0.8f, 2f + pCtx.Stage * 0.5f, 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f);
            // 两个自己轮流出手
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1f);
        }
    }
}
