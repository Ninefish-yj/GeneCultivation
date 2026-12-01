using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        /// <summary>
        /// 条目层「出手残像」普及（#393）：Slash/Projectile/Wave 斩击·远射·波前类在出手位置
        /// 挂一抹短寿命单位残像；原地 Burst/Field/Buff/Attach/Chain/Beam/Summon 不挂。
        /// 位移类（EffectKind.Move 或 Mobility 技巧）的路径涂抹与落点残像归 AbilityShift 漏斗，
        /// 本处跳过，避免同一招出手/落点双份残像堆叠。
        /// 密度/寿命随条目 Tier(1–9) 分级：低档位单条低亮，高段位双条错位。
        /// 节流走 PerfGovernor.FxAllowed；图元走 CombatFxCore.Spawn 对象池，受 EffectiveMaxLive /
        /// BrightnessBudget=220 预算约束（Spawn 门面内部）；高倍速降密度、缩寿命。
        /// pStage/pPlan 本期不参与残像结算，仅保留段位/变体差异化扩展位。
        /// </summary>
        internal static void EntryTrail(Actor pCaster, Vector2 pPos, AbilityCodexEntry pEntry,
            Actor pTarget, int pStage, CodexVariantPlan pPlan)
        {
            if (pCaster == null || pEntry == null) return;
            if (!Code.Core.PerfGovernor.FxAllowed) return;

            AbilityFxPattern pattern = pEntry.Pattern;
            if (pattern != AbilityFxPattern.Slash
                && pattern != AbilityFxPattern.Projectile
                && pattern != AbilityFxPattern.Wave) return;

            // 位移路径由 AbilityShift 落点段统一挂涂抹/残像，此处不重复出手残影。
            if (IsShiftTrailKind(pEntry)) return;

            bool highSpeed = Code.Core.AnnualTickManager.IsHighSpeed;
            // 高倍速降密度：仅按概率保留一条残像。
            if (highSpeed && UnityEngine.Random.value > 0.35f) return;

            int tier = Mathf.Clamp(pEntry.Tier, 1, 9);
            Vector2 at = FxAnchors.Of(pCaster, pPos);
            Color tint = pEntry.Rgb != 0u ? RgbColor(pEntry.Rgb) : AbilityCodexArt.Tint(pEntry);

            float life = TrailLife(tier, highSpeed);
            float alpha = TrailAlpha(tier);
            int ghosts = highSpeed ? 1 : (tier >= 7 ? 2 : 1);

            CombatFxDirector.Afterimage(pCaster, at, alpha, life, tint);
            if (ghosts > 1)
            {
                // 第二条错位残像：略朝目标反方向后撤，更淡更短，避免与主残像完全重合。
                Vector2 away = Vector2.zero;
                if (pTarget != null && pTarget.isAlive())
                {
                    away = pTarget.current_position - at;
                    if (away.sqrMagnitude > 0.001f) away = away.normalized * -0.12f;
                }
                CombatFxDirector.Afterimage(pCaster, at + away, alpha * 0.6f, life * 0.7f, tint);
            }
        }

        /// <summary>
        /// 位移路径选型：EffectKind.Move 条目，或开放了 Mobility（身法位移）技巧槽的条目。
        /// 与 AbilityShift 漏斗的挂载口径一致；其余唯一机制主动调用的闪现/换位不在此列。
        /// </summary>
        private static bool IsShiftTrailKind(AbilityCodexEntry pEntry)
        {
            if (pEntry.EffectKind == AbilityEffectKind.Move) return true;
            return AbilityCodexTechniques.SlotAt(pEntry.Id, TechniqueId.Mobility) != null;
        }

        private static float TrailLife(int pTier, bool pHighSpeed)
        {
            float life;
            if (pTier >= 8) life = 0.38f;
            else if (pTier >= 6) life = 0.32f;
            else if (pTier >= 3) life = 0.26f;
            else life = 0.20f;
            return pHighSpeed ? life * 0.6f : life;
        }

        private static float TrailAlpha(int pTier)
        {
            if (pTier >= 8) return 0.42f;
            if (pTier >= 6) return 0.36f;
            if (pTier >= 3) return 0.30f;
            return 0.22f;
        }
    }
}
