
using UnityEngine;
using Code.Combat.Fx;
using Code.Data;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 受击反应（OnStruck）共享工具：把"反弹伤害 / 致命豁免 / 受击特效"封装为只依赖
    /// 已在仓库内编译验证过的安全 API（getHit、AbilityKit、FxInteractionHooks、CombatFxCore）。
    /// 反弹会再次触发 getHit，由 AbilitySystemManager._struckDepth 防止乒乓死循环。
    /// </summary>
    internal static class AbilityStruckKit
    {
        private const float FxThrottle = 0.25f;

        /// <summary>受击时反弹部分伤害给攻击者，并按 reduceMul 减免自身受到的伤害。
        /// 返回最终伤害倍率（0~1，1=不减免）；reflectRatio 为反弹比例（0~1）。</summary>
        internal static float Reflect(AbilityCastContext pCtx, Actor pAttacker, float pIncoming,
            float pReduceMul, float pReflectRatio)
        {
            float mul = Mathf.Clamp01(pReduceMul);
            if (pCtx == null || pCtx.Caster == null || pAttacker == null || !pAttacker.isAlive())
                return mul;
            if (pIncoming <= 0f) return mul;

            float reflect = pIncoming * Mathf.Clamp(pReflectRatio, 0f, 1f);
            if (reflect > 1f)
            {
                try { pAttacker.getHit(reflect, false, AttackType.Other, pCtx.Caster, false, false, true); }
                catch (System.Exception) { }
            }
            PlayStruckFx(pCtx);
            return mul;
        }

        /// <summary>致命伤豁免：若 incoming 将致死，则返回 0（完全抵挡）并回复少量气血，带冷却。
        /// 非致命或冷却中返回 1（不减免）。用于"猫九命 / 替死符 / 天命护体"等免死设定。</summary>
        internal static float NegateLethal(AbilityCastContext pCtx, float pIncoming,
            float pCooldown, float pHealRatio)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return 1f;
            if (pIncoming <= 0f) return 1f;
            if (pIncoming < pCtx.Caster.getHealth()) return 1f; // 非致命，不触发

            if (pCtx.State != null)
            {
                float now = Time.realtimeSinceStartup;
                if (now - pCtx.State.LastNegateAt < pCooldown) return 1f;
                pCtx.State.LastNegateAt = now;
            }
            if (pHealRatio > 0f)
            {
                float maxHp = pCtx.Caster.getMaxHealth();
                AbilityKit.SelfHeal(pCtx.Caster, maxHp * Mathf.Clamp(pHealRatio, 0f, 1f));
            }
            PlayStruckFx(pCtx);
            return 0f;
        }

        private static void PlayStruckFx(AbilityCastContext pCtx)
        {
            if (pCtx == null || pCtx.Caster == null || pCtx.State == null) return;
            try
            {
                float now = Time.realtimeSinceStartup;
                if (now - pCtx.State.LastFxAt < FxThrottle) return; // 每单位每能力节流，避免大战特效刷屏
                pCtx.State.LastFxAt = now;
                if (!CombatFxCore.OnScreen(pCtx.Center, 0.1f)) return;
                int tier = CultivationData.GetRealmTier(pCtx.Caster);
                float size = 1f + Mathf.Min(0.8f, tier * 0.05f);
                FxInteractionHooks.Spawn(FxInteractionKind.Reflect, pCtx.Center,
                    pCtx.Target, pCtx.Caster, Color.white, size);
            }
            catch (System.Exception) { }
        }
    }
}
