using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class BatEchoSystem : AbilitySystem
    {
        internal BatEchoSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            float dist = pCtx.Target != null && pCtx.Target.isAlive()
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position)
                : 99f;

            // 声场铺开，黑暗中靠回声"看见"里面的一切动静
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 1f);
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f);

            if (dist > 4f)
            {
                // 远处的目标在回声里只是一团轮廓，敌人的动作也跟着迟疑
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage * 0.5f);
            }
            else
            {
                // 贴太近回声全糊在一起，他自己反而听不明白
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f + pCtx.Stage * 0.4f);
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius * 0.7f, 0.7f);
            }
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1f);
        }
    }
}
