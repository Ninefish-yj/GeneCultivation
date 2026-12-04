
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FirestormSystem : AbilitySystem
    {
        internal FirestormSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 9f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 高温干风贴地扑出：风过之处水分被抽干，万物焦枯，伤口迟迟不愈。
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 4f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.11f);

            // 热浪贴地推开一排人
            if (pCtx.Stage >= 2)
            {
                int shoved = AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.4f);
                if (shoved > 0)
                    AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            }
            // 自身水分同步流失，嘴唇干裂、连日渴水
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "burning", 1.4f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }
}
