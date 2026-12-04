using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class CollectiveWhisperSystem : AbilitySystem
    {
        internal CollectiveWhisperSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage * 0.8f, 1f);

            // 越是虚弱，越要借别人的本能撑住
            bool drained = pCtx.Caster.getHealthRatio() < 0.6f;

            AbilityKit.SelfStatus(pCtx.Caster, "rage", (3f + pCtx.Stage) * (drained ? 1.4f : 1f));
            // 众人的经验汇入脑中，能提前看出对手的架势
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f);
            // 借来的念头是从周围人身上抽的
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f + pCtx.Stage);

            if (drained)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);

            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 1f);
            // 潜意识里的阴暗面偶尔污染他
            if (UnityEngine.Random.value < 0.3f)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 0.9f);
        }
    }
}
