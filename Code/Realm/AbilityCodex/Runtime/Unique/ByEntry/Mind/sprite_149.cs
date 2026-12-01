using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ReverseWillSystem : AbilitySystem
    {
        internal ReverseWillSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            // 正在贴身挥刀的人，恶意掉头的距离最短、反噬最狠
            float dist = pCtx.Target != null
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Center) : 99f;
            bool inSwing = dist <= 2.6f;
            float backlash = inSwing ? 1.9f : 1f;

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + pCtx.Stage * 0.04f) * backlash);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned",
                (1.2f + pCtx.Stage * 0.4f) * backlash);
            // 自己那一刀的力道把自己推开
            if (inSwing)
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 2.2f);

            // 逆转别人的意志，自己的思维打结
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 0.9f);
        }
    }
}
