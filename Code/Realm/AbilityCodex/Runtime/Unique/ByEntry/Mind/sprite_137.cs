// ============================================================
// 文件: sprite_137.cs
// 职责: 137 怒火：先埋火种，再点燃引爆；理智尽失者露出破绽，点着的怒火也烧向自己。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>137 怒火：先埋火种，再点燃引爆；理智尽失者露出破绽，点着的怒火也烧向自己。</summary>
    internal sealed class S137System : AbilitySystem
    {
        internal S137System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 7f);
            bool lit = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!lit)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 先在目标心里埋下火种，尚不发作
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
                if (pCtx.Stage >= 2)
                    AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 火种闷烧，心神不宁
                return;
            }
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage * 1.5f); // 点着别人，自己也热血上涌
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f); // 理智尽失，防守全空
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f); // 火种爆开，烧穿理智
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 被怒火吞噬，难返人性
        }
    }
}
