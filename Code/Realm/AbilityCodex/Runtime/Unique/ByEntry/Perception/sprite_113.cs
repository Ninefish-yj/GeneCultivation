
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MirrorMemorySystem : AbilitySystem
    {
        internal MirrorMemorySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 复制来的记忆可以凝成一道影子替自己站在那里。
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, 1, pCtx.Center);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage * 0.5f, 1f);

            // 第一段：借目击者的眼睛看一遍，画面就记在他自己脑里。
            bool copied = hasTarget && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (hasTarget && !copied) AbilityKit.Mark(pCtx, pCtx.Target);

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            if (!copied) return;

            // 第二段：画面里的那个位置被复现出来，人一时分不清真假。
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f + pCtx.Stage * 0.3f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1f);
        }
    }
}
