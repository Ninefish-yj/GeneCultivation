// ============================================================
// 文件: sprite_176.cs
// 职责: 176 投影：替身吸引攻击，三段本体也因分神而虚。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>176 投影：替身吸引攻击，三段本体也因分神而虚。</summary>
    internal sealed class ProjectionSystem : AbilitySystem
    {
        internal ProjectionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            if (pCtx.Stage >= 2) AbilityKit.SpawnField(pCtx, radius, 2.5f, 1f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }
    }
}
