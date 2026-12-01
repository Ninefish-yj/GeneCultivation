using System;
using UnityEngine;
using Code.Combat.Fx;
using Code.Core;
using Code.Realm.AbilityCodex;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 条目层多段连招链（#397）：条目释放结算完成后，按条目 Pattern/EffectKind/Tier
    /// 派生演出资格，向施法者既有 MoveScript 轨道尾部追加 Fx-only 后续 cue。
    /// 本层只做演出节奏链：禁止二次伤害 / 二次 OnCast / 二次扣费 / 二次状态或 LinkState 结算；
    /// cue 闭包仅调 Fx 门面。机制钩子由主线程收口挂在 ReleaseCast 末尾，本文件不改动 manager。
    /// </summary>
    internal static class CodexComboChain
    {
        /// <summary>
        /// 释放结算完成后调用。命中资格则把后续演出段 Append 到既有轨道尾部（不 Play 重置）；
        /// 高倍速、施法者死亡、条目缺失时直接不追加。
        /// </summary>
        internal static void OnReleased(AbilityCastContext pCtx, int pTier)
        {
            if (pCtx == null) return;
            AbilityCodexEntry entry = pCtx.Entry;
            if (entry == null) return;
            Actor by = pCtx.Caster;
            if (by == null || !by.isAlive()) return;
            if (AnnualTickManager.IsHighSpeed) return;

            int tier = pTier > 0 ? pTier : entry.Tier;
            if (!WantsCombo(entry, tier)) return;

            MoveWeight weight = tier >= 6 ? MoveWeight.Heavy : MoveWeight.Light;
            int segments = SegmentCount(tier);
            float pScale = weight == MoveWeight.Heavy ? 1.25f : 1.0f;
            float gap = MoveScript.BeatGap(weight);
            Color tint = AbilityCodexArt.Tint(entry);

            Actor target = pCtx.Target;
            Vector2 center = pCtx.Center;
            Vector2 anchor = FxAnchors.Of(by, by.current_position);
            Vector2 dir = center - anchor;
            if (dir.sqrMagnitude < 0.0001f) dir = new Vector2(1f, 0f);
            dir.Normalize();

            MoveCue[] cues = new MoveCue[segments];
            for (int i = 0; i < segments; i++)
            {
                // 段间间隔按 RhythmExtra 既有口径递减（×0.85）。
                float delay = gap * (float)Math.Pow(0.85, i);
                int segment = i;
                cues[i] = new MoveCue(delay, MoveTempo.Follow,
                    () => PlaySegment(by, target, center, dir, tint, tier, pScale, entry.Pattern, segment));
            }

            // 与普攻 director 轨道共用 MoveScript：追加到轨道尾部，不重置既有 cue。
            MoveScript.Append(by, tier, cues);
        }

        /// <summary>
        /// 纯资格判定：Pattern ∈ {Slash, Projectile, Wave, Chain} 且
        /// EffectKind ∈ {Damage, Debuff, Dot, Control}，Tier ≥ 3。
        /// Move/Mobility 位移、Buff/Field/Attach/Heal/Shield/Summon、自面 Utility、Tier ≤ 2 一律不挂。
        /// </summary>
        internal static bool WantsCombo(AbilityCodexEntry pEntry, int pTier)
        {
            if (pEntry == null || pTier < 3) return false;
            if (!IsComboPattern(pEntry.Pattern)) return false;
            return IsComboKind(pEntry.EffectKind);
        }

        private static bool IsComboPattern(AbilityFxPattern pPattern)
        {
            switch (pPattern)
            {
                case AbilityFxPattern.Slash:
                case AbilityFxPattern.Projectile:
                case AbilityFxPattern.Wave:
                case AbilityFxPattern.Chain:
                    return true;
                default:
                    return false;
            }
        }

        private static bool IsComboKind(AbilityEffectKind pKind)
        {
            switch (pKind)
            {
                case AbilityEffectKind.Damage:
                case AbilityEffectKind.Debuff:
                case AbilityEffectKind.Dot:
                case AbilityEffectKind.Control:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>段数随 Tier：3–5 阶 1 段；6–9 阶 2 段；≥10 阶 3 段。</summary>
        private static int SegmentCount(int pTier)
        {
            if (pTier >= 10) return 3;
            if (pTier >= 6) return 2;
            return 1;
        }

        /// <summary>
        /// 单段演出：闭包首行做存活 / 点位校验，失效直接 return 不播；
        /// 只调 Fx 门面，不触碰伤害、扣费、状态结算或机制 handler。
        /// </summary>
        private static void PlaySegment(Actor pBy, Actor pTarget, Vector2 pCenter, Vector2 pDir,
            Color pTint, int pTier, float pScale, AbilityFxPattern pPattern, int pSegment)
        {
            try
            {
                if (pBy == null || !pBy.isAlive()) return;
                // 自面条目不在资格集合内；Target 为空表示打空地，跳过目标存活校验。
                if (pTarget != null && !pTarget.isAlive()) return;

                Vector2 at = FxAnchors.Of(pBy, pCenter);
                if (!CombatFxDirector.CanFull(at)) return;

                switch (pPattern)
                {
                    case AbilityFxPattern.Slash:
                        PlaySlash(pBy, at, pDir, pTint, pTier, pScale);
                        break;
                    case AbilityFxPattern.Projectile:
                        PlayProjectile(pBy, at, pDir, pTint, pTier, pScale);
                        break;
                    case AbilityFxPattern.Wave:
                        PlayWave(at, pTint, pTier, pScale);
                        break;
                    case AbilityFxPattern.Chain:
                        PlayChain(pBy, at, pDir, pTint, pTier, pScale, pSegment);
                        break;
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[CodexComboChain] segment: " + e.Message);
            }
        }

        private static void PlaySlash(Actor pBy, Vector2 pAt, Vector2 pDir, Color pTint, int pTier, float pScale)
        {
            CombatFxDirector.WeaponArc(pAt + pDir * 0.22f, pDir, pTint, 1.0f * pScale, 110f, pTier);
            CombatFxDirector.SlashArc(pBy, pAt, pScale);
            CombatFxDirector.Afterimage(pBy, pAt, 0.28f, 0.28f, pTint);
        }

        private static void PlayProjectile(Actor pBy, Vector2 pAt, Vector2 pDir, Color pTint, int pTier, float pScale)
        {
            Vector2 mid = (FxAnchors.Of(pBy, pBy.current_position) + pAt) * 0.5f;
            CombatFxDirector.SpeedLines(mid, pDir, pTier >= 6 ? 8 : 4, 0.3f, pTint);
            CombatFxDirector.Afterimage(pBy, pAt, 0.28f, 0.28f, pTint);
        }

        private static void PlayWave(Vector2 pAt, Color pTint, int pTier, float pScale)
        {
            // 扩散冲击波；半径只随段位分量（Tier + 轻重缩放），不叠 SkillPower/Radius。
            CombatFxDirector.Shockwave(pAt, (2.5f + pTier * 0.5f) * pScale);
        }

        private static void PlayChain(Actor pBy, Vector2 pAt, Vector2 pDir, Color pTint, int pTier, float pScale, int pSegment)
        {
            Vector2 side = new Vector2(-pDir.y, pDir.x);
            float sideSign = pSegment % 2 == 0 ? 1f : -1f;
            Vector2 sideAt = pAt + side * sideSign * (0.30f + 0.12f * pSegment);

            // 电弧重段：雷模板走既有闪电门面；非雷模板回落侧偏 WeaponArc。
            if (!AttackTemplateManager.TryThunderStrike(pBy, pAt, sideAt, pTier))
                CombatFxDirector.WeaponArc(sideAt, pDir, pTint, 0.9f * pScale, 100f, pTier);

            CombatFxDirector.SpeedLines(sideAt, pDir, pTier >= 6 ? 6 : 3, 0.28f, pTint);
            CombatFxDirector.Afterimage(pBy, sideAt, 0.26f, 0.26f, pTint);
        }
    }
}
