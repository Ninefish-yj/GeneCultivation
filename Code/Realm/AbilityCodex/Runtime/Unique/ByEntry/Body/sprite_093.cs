using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>血影分身：咬破指尖一甩，几道血影落地随本体围攻；血不够就分不出几道。</summary>
    internal sealed class BloodPhantomSystem : AbilitySystem
    {
        internal BloodPhantomSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float hpRatio = pCtx.Caster.getHealthRatio();

            // 真正召唤：血影会落地、会打人、会自行消散
            int count = Mathf.Clamp(pCtx.Stage, 1, 3);
            if (hpRatio < 0.4f) count = 1;   // 血不够，只能分出一道（血量分支，非 Stage）

            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry,
                count, pCtx.Center, "ghost");

            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3.5f + pCtx.Stage * 0.8f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage * 0.8f, 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.8f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);

            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.03f + pCtx.Stage * 0.01f));

            // 被打散的血影会流回本体
            if (pCtx.Caster.getHealthRatio() < 0.5f)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.005f);
        }
    }
}
