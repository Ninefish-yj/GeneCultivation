using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DolphinSongSystem : AbilitySystem
    {
        internal DolphinSongSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 一道极细的声波：不是炸开一片，而是沿直线穿过去
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.32f, 0.8f, 2.6f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            Vector2 from = pCtx.Caster != null ? pCtx.Caster.current_position : pCtx.Center;
            Vector2 dir = pCtx.Center - from;
            float len = dir.magnitude;
            if (len < 0.6f) { dir = new Vector2(1f, 0f); len = 1f; }
            else dir /= len;
            // 打到目标还不算完，余波继续往它身后贯穿
            float reach = Mathf.Clamp(len + 2.5f, 3f, 9f);
            int steps = 4 + pCtx.Stage;

            for (int i = 0; i < steps; i++)
            {
                float t = (i + 1f) / steps;
                Vector2 at = from + dir * (reach * t);
                float falloff = 1f - 0.12f * i;
                AbilityKit.AreaDamage(pCtx.Caster, at, radius,
                    damage * (0.075f + pCtx.Stage * 0.012f) * falloff);
            }

            // 声波停在目标体内，把脆弱的结构震散
            float targetHp = pCtx.Target != null && pCtx.Target.isAlive() ? pCtx.Target.getHealthRatio() : 1f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 1.2f, "stunned", 1.5f + pCtx.Stage * 0.4f);
            if (targetHp < 0.6f)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 1.2f, damage * 0.1f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 1.2f, "weakened", 2f + pCtx.Stage * 0.5f);
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 1.2f, "slowness", 2f + pCtx.Stage);
            }

            // 震荡同样在他自己的颅里回响
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2.5f + pCtx.Stage * 0.5f);
        }
    }
}
