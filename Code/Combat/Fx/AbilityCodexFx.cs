// ============================================================
// 文件: AbilityCodexFx.cs
// 职责: 图鉴超能的独立演出。一段=原有配方；二/三段按演出规格升级规模、配色与叠加层。
// ============================================================

using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class AbilityCodexFx
    {
        /// <summary>按图鉴条目播放一次超能演出（一段）。</summary>
        public static void Play(Actor pCaster, Vector2 pPos, AbilityCodexEntry pEntry, Actor pTarget = null)
        {
            Play(pCaster, pPos, pEntry, pTarget, 1);
        }

        /// <summary>按当前段位播放；一段与旧行为逐字段一致。</summary>
        public static void Play(Actor pCaster, Vector2 pPos, AbilityCodexEntry pEntry, Actor pTarget, int pStage)
        {
            if (pEntry == null) return;
            try
            {
                Sprite art = AbilityCodexArt.Resolve(pEntry.Art);
                Sprite sub = AbilityCodexArt.Resolve(pEntry.SecondaryArt);
                Color tint = AbilityCodexArt.Tint(pEntry);
                float size = Mathf.Clamp(pEntry.Radius, 1.2f, 7f);
                float time = 1f;

                CodexStageFx fx = Code.Core.GeneCultivationConfig.EnableStageFx
                    ? AbilityCodexFxSpecs.Of(pEntry.Id, pStage)
                    : null;
                if (fx != null)
                {
                    tint = fx.Tint;
                    size = Mathf.Clamp(size * fx.Scale, 1.2f, 14f);
                    time = fx.TimeMult > 0f ? fx.TimeMult : 1f;
                    Sprite stageArt = AbilityCodexArt.TryResolve(fx.Art);
                    if (stageArt != null) art = stageArt;
                    Sprite stageSub = AbilityCodexArt.TryResolve(fx.SubArt);
                    if (stageSub != null) sub = stageSub;
                }

                switch (pEntry.Pattern)
                {
                    case AbilityFxPattern.Projectile:
                        PlayProjectile(pCaster, pPos, art, tint, size, pEntry, time);
                        break;
                    case AbilityFxPattern.Beam:
                    case AbilityFxPattern.Chain:
                        SpawnBurst(pPos, art, tint, size, pEntry, time);
                        break;
                    case AbilityFxPattern.Field:
                        PlayField(pPos, art, sub, tint, size, pEntry, time);
                        break;
                    case AbilityFxPattern.Summon:
                        PlayField(pPos, art, sub, tint, size, pEntry, time);
                        SpawnBurst(pPos, sub, tint, size * 0.7f, pEntry, time);
                        break;
                    case AbilityFxPattern.Attach:
                        PlayAttach(pTarget != null ? pTarget : pCaster, art, tint, pEntry, time);
                        break;
                    case AbilityFxPattern.Buff:
                        PlayBuff(pCaster, art, sub, tint, size, pEntry, time);
                        break;
                    case AbilityFxPattern.Slash:
                        SpawnBurst(pPos, art, tint, size * 0.7f, pEntry, time);
                        break;
                    case AbilityFxPattern.Wave:
                        SpawnWave(pPos, art, tint, size, pEntry, time);
                        break;
                    default:
                        SpawnBurst(pPos, art, tint, size, pEntry, time);
                        SpawnBurst(pPos, sub, tint, size * 0.55f, pEntry, time);
                        break;
                }

                if (fx != null) SpawnUpgradeLayers(pPos, size, tint, time, fx);

                // v0.51 第二层点缀：主图元保留流派识别，原子按流派池轮换。
                Vector2 accentAt = pEntry.Pattern == AbilityFxPattern.Attach && pTarget != null
                    ? pTarget.current_position
                    : pPos;
                SpawnAccent(accentAt, pEntry, pEntry.Art, tint, size, time);
                AbilityCodexVanillaFx.Spawn(accentAt, pEntry, tint, size, time);
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[AbilityCodexFx] " + e.Message);
            }
        }

        private const float Px = 1f / 128f;

        private static void SpawnBurst(Vector2 pPos, Sprite pArt, Color pTint, float pSize,
            AbilityCodexEntry pEntry, float pTime)
        {
            CombatFxParticle p = CombatFxCore.Spawn(pArt, pPos, Px, 0.45f * pTime, FxLayer.Top, 30);
            if (p != null)
            {
                p.Sized(pSize * 0.18f, pSize * 0.55f)
                    .Color(new Color(pTint.r, pTint.g, pTint.b, 0.95f), new Color(pTint.r, pTint.g, pTint.b, 0f));
                p.Spin = (pEntry.Id.GetHashCode() & 1) == 0 ? 90f : -90f;
            }
            CombatFxParticle ring = CombatFxCore.Spawn(CombatFxArt.Rings[0], pPos, 0.09f, 0.38f * pTime, FxLayer.Ground, 20);
            if (ring != null)
            {
                ring.Color(new Color(pTint.r, pTint.g, pTint.b, 0.75f), new Color(pTint.r, pTint.g, pTint.b, 0f))
                    .Sized(pSize * 0.12f, pSize * 0.55f);
            }
        }

        private static void SpawnAccent(Vector2 pPos, AbilityCodexEntry pEntry, string pBaseKey,
            Color pTint, float pSize, float pTime)
        {
            Sprite accent = AbilityCodexAtoms.ResolveAccent(pEntry, pBaseKey);
            if (accent == null) return;
            uint h = AbilityCodexAtoms.StableHash(pEntry.Id);
            float ox = ((h & 7u) / 7f - 0.5f) * 0.22f * pSize;
            float oy = (((h >> 3) & 7u) / 7f - 0.5f) * 0.22f * pSize;
            CombatFxParticle p = CombatFxCore.Spawn(accent, pPos + new Vector2(ox, oy), Px,
                0.30f * pTime, FxLayer.Top, 24);
            if (p == null) return;
            p.Sized(pSize * 0.08f, pSize * 0.22f)
                .Color(new Color(pTint.r, pTint.g, pTint.b, 0.80f),
                    new Color(pTint.r, pTint.g, pTint.b, 0f));
            p.Spin = (h & 1u) == 0 ? 120f : -120f;
        }

        private static void PlayProjectile(Actor pCaster, Vector2 pPos, Sprite pArt, Color pTint,
            float pSize, AbilityCodexEntry pEntry, float pTime)
        {
            Vector2 from = pCaster != null ? pCaster.current_position + new Vector2(0f, 0.25f) : pPos;
            Vector2 dir = (pPos - from).normalized;
            CombatFxParticle p = CombatFxCore.Spawn(pArt, from, Px, 0.42f * pTime, FxLayer.Top, 32);
            if (p != null)
            {
                p.Moving(dir * 9f, 0f, 1.2f * pTime, 0f)
                    .Sized(pSize * 0.16f, pSize * 0.3f)
                    .Color(new Color(pTint.r, pTint.g, pTint.b, 0.95f), new Color(pTint.r, pTint.g, pTint.b, 0f));
                p.FaceVel = true;
                p.Rot = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            }
            SpawnBurst(pPos, pArt, pTint, pSize, pEntry, pTime);
        }

        private static void PlayField(Vector2 pPos, Sprite pArt, Sprite pSub, Color pTint,
            float pSize, AbilityCodexEntry pEntry, float pTime)
        {
            CombatFxParticle p = CombatFxCore.Spawn(pArt, pPos, Px, Mathf.Max(0.6f, pEntry.Duration) * pTime, FxLayer.Ground, 18);
            if (p != null)
            {
                p.Sized(pSize * 0.28f, pSize * 0.34f)
                    .Color(new Color(pTint.r, pTint.g, pTint.b, 0.8f), new Color(pTint.r, pTint.g, pTint.b, 0f));
                p.Spin = 12f;
            }
            if (pSub != null)
            {
                CombatFxParticle s = CombatFxCore.Spawn(pSub, pPos + new Vector2(0f, 0.1f), Px, 0.5f * pTime, FxLayer.Top, 24);
                if (s != null)
                {
                    s.Sized(pSize * 0.1f, pSize * 0.28f)
                        .Color(new Color(pTint.r, pTint.g, pTint.b, 0.7f), new Color(pTint.r, pTint.g, pTint.b, 0f));
                }
            }
        }

        private static void PlayAttach(Actor pTarget, Sprite pArt, Color pTint,
            AbilityCodexEntry pEntry, float pTime)
        {
            if (pTarget == null) return;
            CombatFxParticle p = CombatFxCore.Spawn(pArt, pTarget.current_position + new Vector2(0f, 0.3f), Px,
                Mathf.Max(0.6f, pEntry.Duration) * pTime, FxLayer.Over, 26);
            if (p == null) return;
            p.FollowActor = pTarget;
            p.FollowOffset = new Vector2(0f, 0.3f);
            p.Sized(0.35f, 0.35f)
                .Color(new Color(pTint.r, pTint.g, pTint.b, 0.8f), new Color(pTint.r, pTint.g, pTint.b, 0.1f));
            p.Spin = 25f;
        }

        private static void PlayBuff(Actor pCaster, Sprite pArt, Sprite pSub, Color pTint,
            float pSize, AbilityCodexEntry pEntry, float pTime)
        {
            if (pCaster == null) return;
            Vector2 at = pCaster.current_position + new Vector2(0f, 0.2f);
            CombatFxParticle p = CombatFxCore.Spawn(pArt, at, Px, 0.5f * pTime, FxLayer.Over, 27);
            if (p != null)
            {
                p.Sized(pSize * 0.2f, pSize * 0.45f)
                    .Color(new Color(pTint.r, pTint.g, pTint.b, 0.85f), new Color(pTint.r, pTint.g, pTint.b, 0f));
                p.Spin = 40f;
            }
            SpawnRisingSparks(pCaster, pSub, pTint, pSize, pTime);
        }

        private static void SpawnWave(Vector2 pPos, Sprite pArt, Color pTint, float pSize,
            AbilityCodexEntry pEntry, float pTime)
        {
            CombatFxParticle ring = CombatFxCore.Spawn(CombatFxArt.Shocks[1], pPos, 0.05f, 0.45f * pTime, FxLayer.Ground, 22);
            if (ring != null)
            {
                ring.Sized(pSize * 0.15f, pSize)
                    .Color(new Color(pTint.r, pTint.g, pTint.b, 0.8f), new Color(pTint.r, pTint.g, pTint.b, 0f));
            }
            SpawnBurst(pPos, pArt, pTint, pSize * 0.8f, pEntry, pTime);
        }

        private static void SpawnRisingSparks(Actor pActor, Sprite pArt, Color pTint,
            float pSize, float pTime)
        {
            if (pActor == null || pArt == null) return;
            for (int i = 0; i < 5; i++)
            {
                Vector2 at = pActor.current_position + new Vector2((i - 2) * 0.18f, 0.1f);
                CombatFxParticle p = CombatFxCore.Spawn(pArt, at, Px, 0.6f * pTime, FxLayer.Top, 28);
                if (p == null) continue;
                p.Moving(new Vector2((i - 2) * 0.3f, 0.6f), 0f, 0f, 0f)
                    .Sized(0.15f, 0.02f)
                    .Color(new Color(pTint.r, pTint.g, pTint.b, 0.9f), new Color(pTint.r, pTint.g, pTint.b, 0f));
            }
        }

        /// <summary>二/三段叠加层：最多两个，按规格表的 upgrade_add 依次绘制。</summary>
        private static void SpawnUpgradeLayers(Vector2 pPos, float pSize, Color pTint,
            float pTime, CodexStageFx pFx)
        {
            int count = Mathf.Min(2, pFx.AddArt.Length);
            for (int i = 0; i < count; i++)
            {
                Sprite sprite = AddArtSprite(pFx.AddArt[i]);
                if (sprite == null) continue;
                CombatFxParticle p = CombatFxCore.Spawn(sprite, pPos, Px, 0.5f * pTime, FxLayer.Ground, 34 + i * 2);
                if (p == null) continue;
                p.Sized(pSize * (0.22f + 0.08f * i), pSize * (0.9f + 0.15f * i))
                    .Color(new Color(pTint.r, pTint.g, pTint.b, 0.75f), new Color(pTint.r, pTint.g, pTint.b, 0f));
                p.Spin = (i & 1) == 0 ? 18f : -18f;
            }
        }

        private static Sprite AddArtSprite(string pKey)
        {
            switch (pKey)
            {
                case "RuneRing": return RingAt(1);
                case "DivineCircle": return RingAt(2) ?? RingAt(0);
                case "Burst": return CombatFxArt.Shocks != null && CombatFxArt.Shocks.Length > 1 ? CombatFxArt.Shocks[1] : null;
                default: return AbilityCodexArt.TryResolve(pKey);
            }
        }

        private static Sprite RingAt(int pIndex)
        {
            return CombatFxArt.Rings != null && CombatFxArt.Rings.Length > pIndex ? CombatFxArt.Rings[pIndex] : null;
        }
    }
}
