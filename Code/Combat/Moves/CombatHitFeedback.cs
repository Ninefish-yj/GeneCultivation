using UnityEngine;
using Code.Combat.Fx;
using Code.Combat.Fx.PixelFx;
using Code.Data;
using Code.Realm.AbilityCodex;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 命中反馈统一入口（战斗手感升级 · 样板 C）。
    ///
    /// 由 <see cref="Code.Combat.AbilityStatusPatch"/> 在算出最终伤害后调用——覆盖**所有**进入原版
    /// <c>Actor.getHit</c> 的命中（普攻、技巧、领域、反击……），把原先只在技巧 AoE 路径上触发一次的
    /// 受击姿态扩成「分级 → 反馈层」的统一管线：
    ///   Fluster 轻颤 → 受击姿态；
    ///   Stagger 后仰 → 受击姿态 + 顿帧 + 轻震屏；
    ///   Launch 击飞  → 受击姿态 + 顿帧 + 震屏。
    /// 分级阈值沿用 <see cref="CombatImpactPose.OnHit"/>（自带 0.07s 同目标去抖，技巧 AoE 原路径的二次调用自动去重）。
    /// 顿帧/震屏门槛在 <see cref="CombatHitStop"/>。
    /// 受击闪光口径（D 版）：身体层走原版受击闪 <c>startColorEffect(ActorColorEffect.Red)</c>（提白 → 泛绯褪去，
    /// 沿用原版 asset.effect_damage / 受击冷却门槛）；特效层走 <see cref="PxHitFlash"/>（受击闪光，D 版参数：
    /// RED / 7 条冲击线 / 30px 辉光 / 0.36s / boost 1.55），同受害者 0.08s 节流，无频闪、无连续白闪。
    /// 只对「至少一方是修行者」的战斗生效，普通野兽/原版小兵互砍维持原版观感。
    /// </summary>
    public static class CombatHitFeedback
    {
        /// <summary>受击闪光特效层：画布 80×64，1 格 = 32px；0.7 倍缩放 ≈ 1.75 格宽（落在 1.5~2 格区间）。</summary>
        private const float HitFlashScale = 0.7f;

        /// <summary>受击闪光节流：同受害者 0.08s 窗口（与 CombatImpactPose 的 0.07s 去抖对齐，防 AoE 多段叠层）。</summary>
        private static readonly HitFlashThrottle FlashThrottle = new HitFlashThrottle(0.08f);

        /// <summary>命中结算后调用：传最终伤害与受害者的最大血量（已含所有乘区/地板钳制）。</summary>
        public static void OnLanded(Actor pVictim, Actor pAttacker, float pDamage, float pMaxHp)
        {
            if (pVictim == null || pAttacker == null || pDamage <= 0f || pMaxHp <= 0f) return;
            if (ReferenceEquals(pVictim, pAttacker) || !pVictim.isAlive()) return;
            if (!IsFeedbackBattle(pVictim, pAttacker)) return;

            ImpactLevel level = CombatImpactPose.OnHit(pVictim, pAttacker, pDamage, pMaxHp);
            if (level == ImpactLevel.None) return;

            PlayHitFlash(pVictim);
            try { CombatHitStop.Trigger(level, pVictim.current_position); }
            catch (System.Exception e) { Code.Core.Safe.Report("HitFeedback", e); }
        }

        /// <summary>
        /// 受击闪光双图层：身体层原版红闪 + 特效层 PxHitFlash。
        /// 原版 getHit(pFlash:true) 自身也会调一次红闪；此处按裁定补调一次，重复调用由
        /// startColorEffect 内部的受击冷却门槛（isUnderDamageCooldown）自行去重，不绕过、不禁用原版门槛。
        /// </summary>
        private static void PlayHitFlash(Actor pVictim)
        {
            // 身体层：原版受击闪（提白 → 泛绯褪去），不自己写提白/泛绯曲线。
            try { pVictim.startColorEffect(ActorColorEffect.Red); }
            catch (System.Exception e) { Code.Core.Safe.Report("HitFeedback", e); }

            // 特效层：PxHitFlash（受击闪光，D 版口径），同受害者节流后再 Play。
            try
            {
                float now = Time.realtimeSinceStartup;
                if (!FlashThrottle.TryAllow(pVictim, now)) return;
                Vector2 pos = pVictim.current_position;
                PxStage.Play("hit-flash", pos, HitFlashScale, 0f, 1f, 0f, 0f, PxRenderLayer.UnitGround);
            }
            catch (System.Exception e) { Code.Core.Safe.Report("HitFeedback", e); }
        }

        private static bool IsFeedbackBattle(Actor pVictim, Actor pAttacker)
        {
            try { return IsCultivator(pAttacker) || IsCultivator(pVictim); }
            catch (System.Exception) { return false; }
        }

        private static bool IsCultivator(Actor pActor)
        {
            return pActor != null && (CultivationData.IsAscended(pActor) || AbilityCodexIdentity.Has(pActor));
        }
    }
}
