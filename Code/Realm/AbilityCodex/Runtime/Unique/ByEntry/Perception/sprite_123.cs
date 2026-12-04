
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MindMirrorSystem : AbilitySystem
    {
        internal MindMirrorSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 那幅画面被投出去，在一片区域里不断重放。
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage * 0.5f, 1f);

            // 第一段：先把自己看见的那一格"存"下来。
            bool mirrored = hasTarget && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (hasTarget && !mirrored) AbilityKit.Mark(pCtx, pCtx.Target);

            // 心神越弱的人越分不清"这不是我的记忆"。
            float hold = hasTarget && pCtx.Target.getHealthRatio() < 0.5f ? 1.4f : 1f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f * hold);

            if (!mirrored) return;

            // 第二段：画面重放到第二遍，恐慌就成了真的破口。
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1.2f);
        }
    }
}
