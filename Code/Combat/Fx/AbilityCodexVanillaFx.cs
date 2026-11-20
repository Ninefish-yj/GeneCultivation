// ============================================================
// 文件: AbilityCodexVanillaFx.cs
// 职责: 在原版条带可用时，为命中/爆发补一层像素动画；不可用则完全跳过。
// 说明: 与程序化原子并存——原子负责流派色，原版条带负责"打得响"的瞬时反馈。
// ============================================================
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static class AbilityCodexVanillaFx
    {
        private static readonly ConditionalWeakTable<Actor, Dictionary<string, CombatFxParticle>> StatusParticles =
            new ConditionalWeakTable<Actor, Dictionary<string, CombatFxParticle>>();

        internal static void Spawn(Vector2 pPos, AbilityCodexEntry pEntry, Color pTint,
            float pSize, float pTime)
        {
            if (pEntry == null) return;
            if (pEntry.Pattern != AbilityFxPattern.Burst
                && pEntry.Pattern != AbilityFxPattern.Projectile
                && pEntry.Pattern != AbilityFxPattern.Slash) return;
            uint h = AbilityCodexAtoms.StableHash(pEntry.Id);
            VanillaFxKind kind = Pick(pEntry, pTint, h);
            if (kind == VanillaFxKind.None) return;
            uint mod = kind == VanillaFxKind.FireBurst || kind == VanillaFxKind.Blood ? 2u : 3u;
            if (h % mod != 0u) return;
            Sprite[] frames = VanillaFxStrips.Get(kind);
            if (frames == null || frames.Length == 0) return;

            float life = Life(kind) * pTime;
            float px = kind == VanillaFxKind.Sparkle ? 0.120f
                : kind == VanillaFxKind.FireBurst || kind == VanillaFxKind.PlasmaBurst ? 0.045f
                : 0.030f;
            CombatFxParticle p = CombatFxCore.Spawn(frames, pPos, px, life, FxLayer.Top, 28);
            if (p == null) return;
            p.Fps = 0f;          // 整段生命均匀摊帧，条带只播一次
            p.Snap = true;       // 像素图对齐 texel，避免放大后发糊
            float k = Mathf.Clamp(pSize / 6f, 0.75f, 1.35f);
            p.Sized(Size0(kind) * k, Size1(kind) * k);
            p.Color(new Color(1f, 1f, 1f, 0.95f), new Color(1f, 1f, 1f, 0f));
            p.Spin = kind == VanillaFxKind.SlashSword || kind == VanillaFxKind.SlashClaw ? -22f : 0f;
        }

        /// <summary>
        /// 状态附着优先使用原版状态条带（燃烧/冻结/中毒）；任一缺失返回 false，由调用方回退程序化图元。
        /// </summary>
        internal static bool TrySpawnStatus(Actor pTarget, string pStatusId, float pDuration)
        {
            if (pTarget == null || !pTarget.isAlive() || pDuration <= 0f) return false;
            VanillaFxKind kind;
            float alpha;
            switch (pStatusId)
            {
                case "burning": kind = VanillaFxKind.Burn; alpha = 0.85f; break;
                case "frozen": kind = VanillaFxKind.Frost; alpha = 0.85f; break;
                case "poisoned": kind = VanillaFxKind.Poison; alpha = 0.70f; break;
                default: return false;
            }
            Sprite[] frames = VanillaFxStrips.Get(kind);
            if (frames == null || frames.Length == 0) return false;

            Dictionary<string, CombatFxParticle> active = StatusParticles.GetOrCreateValue(pTarget);
            if (active.TryGetValue(pStatusId, out CombatFxParticle existing)
                && existing != null && existing.Alive && existing.Age < existing.Life)
            {
                existing.Life = Mathf.Max(existing.Life, existing.Age + pDuration);
                return true;
            }

            float scale = AbilityFx.UnitScale(pTarget);
            Vector2 offset = new Vector2(0f, 0.17f * scale);
            CombatFxParticle p = CombatFxCore.Spawn(frames,
                pTarget.current_position + offset, 0.035f, pDuration, FxLayer.Top, 25);
            if (p == null) return false;
            p.FollowActor = pTarget;
            p.FollowOffset = offset;
            p.Loop = true;
            p.Fps = 12f;
            p.Snap = true;
            p.Sized(0.85f * scale, 0.85f * scale * 0.9f);
            p.Color(new Color(1f, 1f, 1f, alpha),
                    new Color(1f, 1f, 1f, alpha * 0.6f));
            active[pStatusId] = p;
            return true;
        }

        private static VanillaFxKind Pick(AbilityCodexEntry pEntry, Color pTint, uint pHash)
        {
            if (pEntry.Pattern == AbilityFxPattern.Slash)
                return pEntry.Series == AbilitySeries.Beast ? VanillaFxKind.SlashClaw : VanillaFxKind.SlashSword;

            switch (pEntry.Series)
            {
                case AbilitySeries.Death:
                    return (pHash & 1u) == 0u ? VanillaFxKind.Blood : VanillaFxKind.Smoke;
                case AbilitySeries.Beast:
                    return VanillaFxKind.SlashClaw;
                case AbilitySeries.Body:
                    return (pHash & 1u) == 0u ? VanillaFxKind.SlashSword : VanillaFxKind.ShieldHit;
                case AbilitySeries.Element:
                    return pTint.r > pTint.g * 1.15f && pTint.r >= pTint.b
                        ? VanillaFxKind.FireBurst
                        : VanillaFxKind.Spark;
                case AbilitySeries.Machine:
                    return (pHash & 1u) == 0u ? VanillaFxKind.Spark : VanillaFxKind.PlasmaBurst;
                case AbilitySeries.Space:
                    return (pHash & 1u) == 0u ? VanillaFxKind.PlasmaTrail : VanillaFxKind.PlasmaBurst;
                case AbilitySeries.Time:
                    return VanillaFxKind.Sparkle;
                case AbilitySeries.Fate:
                    return VanillaFxKind.Sparkle;
                case AbilitySeries.Life:
                    return (pHash & 1u) == 0u ? VanillaFxKind.LifeSeed : VanillaFxKind.Sparkle;
                case AbilitySeries.Concept:
                    return VanillaFxKind.PlasmaBurst;
                case AbilitySeries.Perception:
                case AbilitySeries.Mind:
                    return VanillaFxKind.Spark;
                default:
                    return VanillaFxKind.None;
            }
        }

        private static float Life(VanillaFxKind pKind)
        {
            switch (pKind)
            {
                case VanillaFxKind.FireBurst: return 0.40f;
                case VanillaFxKind.Smoke: return 0.50f;
                case VanillaFxKind.Blood: return 0.32f;
                case VanillaFxKind.PlasmaBurst: return 0.38f;
                case VanillaFxKind.PlasmaTrail: return 0.30f;
                case VanillaFxKind.Sparkle: return 0.34f;
                case VanillaFxKind.LifeSeed: return 0.34f;
                case VanillaFxKind.SlashSword:
                case VanillaFxKind.SlashClaw: return 0.22f;
                default: return 0.28f;
            }
        }

        private static float Size0(VanillaFxKind pKind)
        {
            switch (pKind)
            {
                case VanillaFxKind.FireBurst: return 0.90f;
                case VanillaFxKind.Smoke: return 1.10f;
                case VanillaFxKind.PlasmaBurst: return 0.90f;
                case VanillaFxKind.PlasmaTrail: return 0.70f;
                case VanillaFxKind.Sparkle: return 0.80f;
                case VanillaFxKind.LifeSeed: return 0.70f;
                case VanillaFxKind.SlashSword:
                case VanillaFxKind.SlashClaw: return 0.75f;
                default: return 0.65f;
            }
        }

        private static float Size1(VanillaFxKind pKind)
        {
            switch (pKind)
            {
                case VanillaFxKind.FireBurst: return 1.45f;
                case VanillaFxKind.Smoke: return 1.60f;
                case VanillaFxKind.PlasmaBurst: return 1.45f;
                case VanillaFxKind.PlasmaTrail: return 1.10f;
                case VanillaFxKind.Sparkle: return 1.30f;
                case VanillaFxKind.LifeSeed: return 1.00f;
                case VanillaFxKind.SlashSword:
                case VanillaFxKind.SlashClaw: return 1.05f;
                default: return 0.95f;
            }
        }
    }
}
