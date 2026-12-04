
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class WeatheringSystem : AbilitySystem
    {
        internal WeatheringSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 9f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 岁月压缩进几秒：手贴得越近，铁锈落得越快，盾碎得越彻底。
            float dist = Vector2.Distance(pCtx.Caster.current_position, pCtx.Center);
            float near = Mathf.Clamp01(1f - dist / (pCtx.Entry.Radius + 1f));

            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f + near * 2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * (0.06f + near * 0.09f));
            // 盾在他手底下碎成一捧土，碎屑把持盾的人推得踉跄
            if (near > 0.5f)
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius * 0.7f, 0.9f);

            // 借来的岁月要从自己身上还
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.1f + pCtx.Stage * 0.04f), 1.2f, 9f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1.4f);
        }
    }
}
