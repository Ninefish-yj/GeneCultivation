// ============================================================
// 文件: sprite_001.cs
// 职责: 001 余烬复燃：起手爆燃，余烬成场；三段自身也成火种。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>001 余烬复燃：起手爆燃，余烬成场；三段自身也成火种。</summary>
    internal sealed class EmberKindleSystem : AbilitySystem
    {
        internal EmberKindleSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.4f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f);
            AbilityKit.SpawnField(pCtx, Mathf.Max(1.8f, pCtx.Entry.Radius * 0.8f), 3f + pCtx.Stage * 0.5f, 0.9f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "burning", 5f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Max(1.5f, pCtx.Entry.Radius * 0.7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.04f + pCtx.Stage * 0.02f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 1.2f);
        }
    }
}
