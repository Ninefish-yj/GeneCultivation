// ============================================================
// 文件: sprite_255.cs
// 职责: 255 同生共死：先结命契再伤敌，伤敌之力回流自身；三段一死俱死。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>255 同生共死：先结命契再伤敌，伤敌之力回流自身；三段一死俱死。</summary>
    internal sealed class S255System : AbilitySystem
    {
        internal S255System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.Mark(pCtx, pCtx.Target); // 先与目标结下命契
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + pCtx.Stage * 0.05f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage);
            AbilityKit.SelfHeal(pCtx.Caster, damage * 0.35f); // 伤敌一分，回流半点
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 二段：命线牵得更紧
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 荣辱与共，命悬一线
        }
    }
}
