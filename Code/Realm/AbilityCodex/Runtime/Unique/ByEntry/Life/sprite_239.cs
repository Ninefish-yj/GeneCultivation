// ============================================================
// 文件: sprite_239.cs
// 职责: 239 孢子：孢子云落地生根，菌丝抽走养分；三段施法者自己也长满菌丝。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>239 孢子：孢子云落地生根，菌丝抽走养分；三段施法者自己也长满菌丝。</summary>
    internal sealed class S239System : AbilitySystem
    {
        internal S239System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.12f), 1.2f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage * 0.5f, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 3f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 7f); // 身体被菌丝寄生
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            if (pCtx.Stage >= 2) // 菌丝把榨来的养分送回本体
            {
                float missing = 1f - pCtx.Caster.getHealthRatio();
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.01f * (0.5f + missing));
            }
        }
    }
}
