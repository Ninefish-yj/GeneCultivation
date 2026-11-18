// ============================================================
// 文件: AbilityCodexFx.cs
// 职责: 图鉴超能的独立演出。每条超能用自己的图元/色调/形态，不再查标签方案。
// ============================================================

using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class AbilityCodexFx
    {
        /// <summary>按图鉴条目播放一次超能演出。</summary>
        public static void Play(Actor pCaster, Vector2 pPos, AbilityCodexEntry pEntry, Actor pTarget = null)
        {
            if (pEntry == null) return;
            try
            {
                Sprite art = AbilityCodexArt.Resolve(pEntry.Art);
                Sprite sub = AbilityCodexArt.Resolve(pEntry.SecondaryArt);
                Color tint = AbilityCodexArt.Tint(pEntry);
                float size = Mathf.Clamp(pEntry.Radius, 1.2f, 7f);

                switch (pEntry.Pattern)
                {
                    case AbilityFxPattern.Projectile:
                        PlayProjectile(pCaster, pPos, art, tint, size, pEntry);
                        break;
                    case AbilityFxPattern.Beam:
                        PlayBeam(pCaster, pPos, art, tint, size, pEntry);
                        break;
                    case AbilityFxPattern.Chain:
                        PlayChain(pCaster, pPos, art, tint, size, pEntry);
                        break;
                    case AbilityFxPattern.Field:
                        PlayField(pPos, art, sub, tint, size, pEntry);
                        break;
                    case AbilityFxPattern.Summon:
                        PlayField(pPos, art, sub, tint, size, pEntry);
                        SpawnBurst(pPos, sub, tint, size * 0.7f, pEntry);
                        break;
                    case AbilityFxPattern.Attach:
                        PlayAttach(pTarget != null ? pTarget : pCaster, art, tint, pEntry);
                        break;
                    case AbilityFxPattern.Buff:
                        PlayBuff(pCaster, art, sub, tint, size, pEntry);
                        break;
                    case AbilityFxPattern.Slash:
                        SpawnSlash(pCaster, pPos, art, tint, size, pEntry);
                        break;
                    case AbilityFxPattern.Wave:
                        SpawnWave(pPos, art, tint, size, pEntry);
                        break;
                    default:
                        SpawnBurst(pPos, art, tint, size, pEntry);
                        SpawnBurst(pPos, sub, tint, size * 0.55f, pEntry);
                        break;
                }
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[AbilityCodexFx] " + e.Message);
            }
        }

        private const float Px = 1f / 128f;

        private static void PlayBurst(Vector2 pPos, Sprite pArt, Color pTint, float pSize, AbilityCodexEntry pEntry)
        {
            CombatFxParticle p = CombatFxCore.Spawn(pArt, pPos, Px, 0.45f, FxLayer.Top, 30);
            if (p == null) return;
            p.Sized(pSize * 0.18f, pSize * 0.55f)
                .Color(new Color(pTint.r, pTint.g, pTint.b, 0.95f), new Color(pTint.r, pTint.g, pTint.b, 0f));
            p.Spin = (pEntry.Id.GetHashCode() & 1) == 0 ? 90f : -90f;
        }

        private static void SpawnBurst(Vector2 pPos, Sprite pArt, Color pTint, float pSize, AbilityCodexEntry pEntry)
        {
            PlayBurst(pPos, pArt, pTint, pSize, pEntry);
            CombatFxParticle ring = CombatFxCore.Spawn(CombatFxArt.Rings[0], pPos, 0.09f, 0.38f, FxLayer.Ground, 20);
            if (ring != null)
            {
                ring.Color(new Color(pTint.r, pTint.g, pTint.b, 0.75f), new Color(pTint.r, pTint.g, pTint.b, 0f))
                    .Sized(pSize * 0.12f, pSize * 0.55f);
            }
        }

        private static void PlayProjectile(Actor pCaster, Vector2 pPos, Sprite pArt, Color pTint, float pSize, AbilityCodexEntry pEntry)
        {
            Vector2 from = pCaster != null ? pCaster.current_position + new Vector2(0f, 0.25f) : pPos;
            Vector2 dir = (pPos - from).normalized;
            CombatFxParticle p = CombatFxCore.Spawn(pArt, from, Px, 0.42f, FxLayer.Top, 32);
            if (p != null)
            {
                p.Moving(dir * 9f, 0f, 1.2f, 0f)
                    .Sized(pSize * 0.16f, pSize * 0.3f)
                    .Color(new Color(pTint.r, pTint.g, pTint.b, 0.95f), new Color(pTint.r, pTint.g, pTint.b, 0f));
                p.FaceVel = true;
                p.Rot = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            }
            SpawnBurst(pPos, pArt, pTint, pSize, pEntry);
        }

        private static void PlayBeam(Actor pCaster, Vector2 pPos, Sprite pArt, Color pTint, float pSize, AbilityCodexEntry pEntry)
        {
            Vector2 from = pCaster != null ? pCaster.current_position + new Vector2(0f, 0.25f) : pPos;
            Vector2 d = pPos - from;
            float len = Mathf.Max(1f, d.magnitude);
            Vector2 mid = from + d * 0.5f;
            CombatFxParticle beam = CombatFxCore.Spawn(CombatFxArt.Blade, mid, Px, 0.28f, FxLayer.Top, 34);
            if (beam != null)
            {
                beam.Sized(0.18f, 0.12f)
                    .Color(new Color(pTint.r, pTint.g, pTint.b, 0.9f), new Color(pTint.r, pTint.g, pTint.b, 0f));
                beam.Rot = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
                beam.Size0 = len * 0.5f;
                beam.Size1 = len * 0.5f;
            }
            SpawnBurst(pPos, pArt, pTint, pSize, pEntry);
        }

        private static void PlayChain(Actor pCaster, Vector2 pPos, Sprite pArt, Color pTint, float pSize, AbilityCodexEntry pEntry)
        {
            Vector2 from = pCaster != null ? pCaster.current_position + new Vector2(0f, 0.25f) : pPos;
            for (int i = 0; i < 3; i++)
            {
                float t = (i + 1) / 4f;
                Vector2 at = Vector2.Lerp(from, pPos, t) + new Vector2(0f, (i - 1) * 0.18f);
                CombatFxParticle p = CombatFxCore.Spawn(CombatFxArt.Zap, at, 0.02f, 0.22f + i * 0.03f, FxLayer.Top, 31);
                if (p == null) continue;
                p.Sized(0.35f, 0.35f)
                    .Color(new Color(pTint.r, pTint.g, pTint.b, 0.9f), new Color(pTint.r, pTint.g, pTint.b, 0f));
                p.Rot = Mathf.Atan2(pPos.y - from.y, pPos.x - from.x) * Mathf.Rad2Deg;
            }
            SpawnBurst(pPos, pArt, pTint, pSize, pEntry);
            SpawnBurst(pPos, CombatFxArt.Zap, pTint, pSize * 0.5f, pEntry);
        }

        private static void PlayField(Vector2 pPos, Sprite pArt, Sprite pSub, Color pTint, float pSize, AbilityCodexEntry pEntry)
        {
            CombatFxParticle p = CombatFxCore.Spawn(pArt, pPos, Px, Mathf.Max(0.6f, pEntry.Duration), FxLayer.Ground, 18);
            if (p != null)
            {
                p.Sized(pSize * 0.28f, pSize * 0.34f)
                    .Color(new Color(pTint.r, pTint.g, pTint.b, 0.8f), new Color(pTint.r, pTint.g, pTint.b, 0f));
                p.Spin = 12f;
            }
            if (pSub != null)
            {
                CombatFxParticle s = CombatFxCore.Spawn(pSub, pPos + new Vector2(0f, 0.1f), Px, 0.5f, FxLayer.Top, 24);
                if (s != null)
                {
                    s.Sized(pSize * 0.1f, pSize * 0.28f)
                        .Color(new Color(pTint.r, pTint.g, pTint.b, 0.7f), new Color(pTint.r, pTint.g, pTint.b, 0f));
                }
            }
        }

        private static void PlayAttach(Actor pTarget, Sprite pArt, Color pTint, AbilityCodexEntry pEntry)
        {
            if (pTarget == null) return;
            CombatFxParticle p = CombatFxCore.Spawn(pArt, pTarget.current_position + new Vector2(0f, 0.3f), Px,
                Mathf.Max(0.6f, pEntry.Duration), FxLayer.Over, 26);
            if (p == null) return;
            p.FollowActor = pTarget;
            p.FollowOffset = new Vector2(0f, 0.3f);
            p.Sized(0.35f, 0.35f)
                .Color(new Color(pTint.r, pTint.g, pTint.b, 0.8f), new Color(pTint.r, pTint.g, pTint.b, 0.1f));
            p.Spin = 25f;
        }

        private static void PlayBuff(Actor pCaster, Sprite pArt, Sprite pSub, Color pTint, float pSize, AbilityCodexEntry pEntry)
        {
            if (pCaster == null) return;
            Vector2 at = pCaster.current_position + new Vector2(0f, 0.2f);
            CombatFxParticle p = CombatFxCore.Spawn(pArt, at, Px, 0.5f, FxLayer.Over, 27);
            if (p != null)
            {
                p.Sized(pSize * 0.2f, pSize * 0.45f)
                    .Color(new Color(pTint.r, pTint.g, pTint.b, 0.85f), new Color(pTint.r, pTint.g, pTint.b, 0f));
                p.Spin = 40f;
            }
            SpawnRisingSparks(pCaster, pSub, pTint, pSize);
        }

        private static void SpawnSlash(Actor pCaster, Vector2 pPos, Sprite pArt, Color pTint, float pSize, AbilityCodexEntry pEntry)
        {
            Vector2 from = pCaster != null ? pCaster.current_position : pPos;
            Vector2 d = pPos - from;
            CombatFxParticle p = CombatFxCore.Spawn(CombatFxArt.Slash, pPos, 0.02f, 0.28f, FxLayer.Top, 33);
            if (p != null)
            {
                p.Sized(pSize * 0.5f, pSize * 0.5f)
                    .Color(new Color(pTint.r, pTint.g, pTint.b, 0.95f), new Color(pTint.r, pTint.g, pTint.b, 0f));
                p.Rot = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            }
            SpawnBurst(pPos, pArt, pTint, pSize * 0.7f, pEntry);
        }

        private static void SpawnWave(Vector2 pPos, Sprite pArt, Color pTint, float pSize, AbilityCodexEntry pEntry)
        {
            CombatFxParticle ring = CombatFxCore.Spawn(CombatFxArt.Shocks[1], pPos, 0.05f, 0.45f, FxLayer.Ground, 22);
            if (ring != null)
            {
                ring.Sized(pSize * 0.15f, pSize)
                    .Color(new Color(pTint.r, pTint.g, pTint.b, 0.8f), new Color(pTint.r, pTint.g, pTint.b, 0f));
            }
            SpawnBurst(pPos, pArt, pTint, pSize * 0.8f, pEntry);
        }

        private static void SpawnRisingSparks(Actor pActor, Sprite pArt, Color pTint, float pSize)
        {
            if (pActor == null || pArt == null) return;
            for (int i = 0; i < 5; i++)
            {
                Vector2 at = pActor.current_position + new Vector2((i - 2) * 0.18f, 0.1f);
                CombatFxParticle p = CombatFxCore.Spawn(pArt, at, Px, 0.6f, FxLayer.Top, 28);
                if (p == null) continue;
                p.Moving(new Vector2((i - 2) * 0.3f, 0.6f), 0f, 0f, 0f)
                    .Sized(0.15f, 0.02f)
                    .Color(new Color(pTint.r, pTint.g, pTint.b, 0.9f), new Color(pTint.r, pTint.g, pTint.b, 0f));
            }
        }
    }
}
