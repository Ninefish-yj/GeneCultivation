
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>寸劲：全身之力压于一点透甲而入，劲力回冲时自己的经络先麻。</summary>
    internal sealed class FocusedStrikeSystem : AbilitySystem
    {
        internal FocusedStrikeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.45f, 1.2f, 3f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float distance = pCtx.Target != null
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position)
                : 4f;

            // 不贴身，劲力就散了大半（距离分支，非 Stage）
            if (distance > 3f) damage *= 0.55f;
            if (marked) damage *= 1.8f;   // 上一拳在甲上留的印子，这一拳顺着裂缝打进去

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * (0.34f + pCtx.Stage * 0.08f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.3f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.02f);

            if (marked)
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius * 1.5f, 1.4f);
            else
                AbilityKit.Mark(pCtx, pCtx.Target);

            if (distance <= 2f)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f + pCtx.Stage * 0.4f);
        }
    }
}
