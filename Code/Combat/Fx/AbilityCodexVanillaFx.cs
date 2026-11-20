// ============================================================
// 文件: AbilityCodexVanillaFx.cs
// 职责: 在原版条带可用时，为命中/爆发补一层像素动画；不可用则完全跳过。
// 说明: 与程序化原子并存——原子负责流派色，原版条带负责"打得响"的瞬时反馈。
// ============================================================
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static class AbilityCodexVanillaFx
    {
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
