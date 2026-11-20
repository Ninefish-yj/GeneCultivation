// ============================================================
// 文件: AbilityCodexFx.cs
// 职责: 图鉴超能演出。v0.53.0 起完全由 特效规格.json 驱动：
//       五相位时序（起手/蓄力/释放/命中/余韵）、粒子尺寸/透明度/寿命/自转/数量、
//       震屏档位、命中停顿、地形/残留/氛围全部按段位取表，不再用形态常量近似。
// 说明: 慢动作(slowmo)与镜头推拉(lens) WorldBox 无对应 API，未接入。
// ============================================================

using Code.Data;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class AbilityCodexFx
    {
        private const float Px = 1f / 128f;

        /// <summary>按图鉴条目播放一次超能演出（一段）。</summary>
        public static void Play(Actor pCaster, Vector2 pPos, AbilityCodexEntry pEntry, Actor pTarget = null)
        {
            Play(pCaster, pPos, pEntry, pTarget, 1);
        }

        /// <summary>按当前段位播放；所有参数取自规格表。</summary>
        public static void Play(Actor pCaster, Vector2 pPos, AbilityCodexEntry pEntry, Actor pTarget, int pStage)
        {
            if (pEntry == null) return;
            try
            {
                CodexStageFx fx = AbilityCodexFxSpecs.Of(pEntry.Id, pStage);
                if (fx == null) return;

                Sprite art = AbilityCodexArt.TryResolve(fx.Art) ?? AbilityCodexArt.Resolve(pEntry.Art);
                Sprite sub = string.IsNullOrEmpty(fx.SubArt) ? null : AbilityCodexArt.TryResolve(fx.SubArt);
                if (sub == null && !string.IsNullOrEmpty(pEntry.SecondaryArt))
                    sub = AbilityCodexArt.TryResolve(pEntry.SecondaryArt);

                Color tint = fx.Tint;
                float scale = fx.Scale > 0f ? fx.Scale : 1f;
                float time = fx.TimeMult > 0f ? fx.TimeMult : 1f;
                float s0 = Mathf.Max(0.04f, fx.Size0 * scale);
                float s1 = Mathf.Max(0.08f, fx.Size1 * scale);
                float life = Mathf.Max(0.12f, fx.Life * time);
                float lead = fx.LeadTime;
                float alpha0 = Mathf.Clamp01(fx.Alpha0);
                float alpha1 = Mathf.Clamp01(fx.Alpha1);
                float spin = fx.Spin;
                int count = Mathf.Clamp(fx.Count, 1, 6);

                switch (pEntry.Pattern)
                {
                    case AbilityFxPattern.Projectile:
                        SpawnProjectile(pCaster, pPos, art, tint, s0, s1, life, lead, alpha0, alpha1, spin, fx, time);
                        break;
                    case AbilityFxPattern.Field:
                        SpawnField(pPos, art, sub, tint, s0, s1, life, lead, alpha0, alpha1, spin);
                        break;
                    case AbilityFxPattern.Summon:
                        SpawnField(pPos, art, sub, tint, s0, s1, life, lead, alpha0, alpha1, spin);
                        SpawnBurst(pPos, sub ?? art, tint, s0 * 0.7f, s1 * 0.7f, life, lead, alpha0, alpha1, spin, count);
                        break;
                    case AbilityFxPattern.Attach:
                        SpawnAttach(pTarget != null ? pTarget : pCaster, art, tint, s1, lead, life, alpha0, alpha1, spin);
                        break;
                    case AbilityFxPattern.Buff:
                        SpawnBuff(pCaster, art, tint, s0, s1, lead, life, alpha0, alpha1, spin);
                        break;
                    case AbilityFxPattern.Wave:
                        SpawnWave(pPos, art, tint, s0, s1, lead, life, alpha0, alpha1, spin);
                        break;
                    default:
                        SpawnBurst(pPos, art, tint, s0, s1, life, lead, alpha0, alpha1, spin, count);
                        if (sub != null)
                            SpawnBurst(pPos, sub, tint, s0 * 0.8f, s1 * 0.65f, life * 0.9f,
                                lead + fx.Release * time * 0.3f, alpha0 * 0.85f, alpha1, -spin, 1);
                        break;
                }

                SpawnImpact(pCaster, pPos, tint, fx, scale, time);
                SpawnAmbient(pPos, tint, fx, scale, time);
                SpawnExtras(pPos, tint, fx, s1, time);

                // 第二层点缀：主图元保留流派识别，原子按流派池轮换。
                Vector2 accentAt = pEntry.Pattern == AbilityFxPattern.Attach && pTarget != null
                    ? pTarget.current_position
                    : pPos;
                SpawnAccent(accentAt, pEntry, pEntry.Art, tint, s1 * 2f, time);
                AbilityCodexVanillaFx.Spawn(accentAt, pEntry, tint, s1 * 2f, time);
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[AbilityCodexFx] " + e.Message);
            }
        }

        private static Color A(Color pTint, float pAlpha)
        {
            return new Color(pTint.r, pTint.g, pTint.b, pAlpha);
        }

        /// <summary>中心爆发：按规格数量散布，带起手延迟。</summary>
        private static void SpawnBurst(Vector2 pPos, Sprite pArt, Color pTint, float pS0, float pS1,
            float pLife, float pDelay, float pA0, float pA1, float pSpin, int pCount)
        {
            if (pArt == null) return;
            for (int i = 0; i < pCount; i++)
            {
                float ang = (i / (float)pCount) * Mathf.PI * 2f;
                Vector2 off = pCount > 1 ? new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (pS1 * 0.35f) : Vector2.zero;
                CombatFxParticle p = CombatFxCore.Spawn(pArt, pPos + off, Px, pLife, FxLayer.Top, 30 + i);
                if (p == null) continue;
                p.Delay = pDelay + i * 0.02f;
                p.Sized(pS0 * (1f + 0.06f * i), pS1);
                p.Color(A(pTint, pA0), A(pTint, pA1));
                p.Spin = (i & 1) == 0 ? pSpin : -pSpin;
            }
        }

        private static void SpawnProjectile(Actor pCaster, Vector2 pPos, Sprite pArt, Color pTint,
            float pS0, float pS1, float pLife, float pDelay, float pA0, float pA1, float pSpin,
            CodexStageFx pFx, float pTime)
        {
            if (pArt == null) return;
            Vector2 from = pCaster != null ? pCaster.current_position + new Vector2(0f, 0.25f) : pPos;
            Vector2 delta = pPos - from;
            Vector2 dir = delta.sqrMagnitude > 0.0001f ? delta.normalized : Vector2.right;
            float flight = Mathf.Max(0.12f, pFx.Release * pTime);
            float speed = Mathf.Clamp(delta.magnitude / flight, 2f, 18f);

            CombatFxParticle p = CombatFxCore.Spawn(pArt, from, Px, pLife, FxLayer.Top, 32);
            if (p != null)
            {
                p.Delay = pDelay;
                p.Moving(dir * speed, 0f, flight, 0f)
                    .Sized(pS0, pS1)
                    .Color(A(pTint, pA0), A(pTint, pA1));
                p.FaceVel = true;
                p.Rot = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                p.Spin = pSpin;
            }
            SpawnBurst(pPos, pArt, pTint, pS0 * 0.9f, pS1, pLife * 0.8f, pDelay + flight, pA0, pA1, pSpin, 1);
        }

        private static void SpawnField(Vector2 pPos, Sprite pArt, Sprite pSub, Color pTint,
            float pS0, float pS1, float pLife, float pDelay, float pA0, float pA1, float pSpin)
        {
            if (pArt != null)
            {
                CombatFxParticle p = CombatFxCore.Spawn(pArt, pPos, Px, pLife, FxLayer.Ground, 18);
                if (p != null)
                {
                    p.Delay = pDelay;
                    p.Sized(pS0, pS1);
                    p.Color(A(pTint, pA0), A(pTint, pA1));
                    p.Spin = pSpin;
                }
            }
            if (pSub != null)
            {
                CombatFxParticle s = CombatFxCore.Spawn(pSub, pPos + new Vector2(0f, 0.1f), Px, pLife * 0.8f, FxLayer.Top, 24);
                if (s != null)
                {
                    s.Delay = pDelay + pLife * 0.1f;
                    s.Sized(pS0 * 0.6f, pS1 * 0.7f);
                    s.Color(A(pTint, pA0 * 0.8f), A(pTint, pA1));
                    s.Spin = -pSpin;
                }
            }
        }

        private static void SpawnAttach(Actor pTarget, Sprite pArt, Color pTint, float pS1,
            float pDelay, float pLife, float pA0, float pA1, float pSpin)
        {
            if (pTarget == null || pArt == null) return;
            CombatFxParticle p = CombatFxCore.Spawn(pArt, pTarget.current_position + new Vector2(0f, 0.3f), Px,
                pLife, FxLayer.Over, 26);
            if (p == null) return;
            p.Delay = pDelay;
            p.FollowActor = pTarget;
            p.FollowOffset = new Vector2(0f, 0.3f);
            p.Sized(pS1 * 0.35f, pS1 * 0.55f);
            p.Color(A(pTint, pA0), A(pTint, pA1));
            p.Spin = pSpin;
        }

        private static void SpawnBuff(Actor pCaster, Sprite pArt, Color pTint, float pS0, float pS1,
            float pDelay, float pLife, float pA0, float pA1, float pSpin)
        {
            if (pCaster == null || pArt == null) return;
            Vector2 at = pCaster.current_position + new Vector2(0f, 0.2f);
            CombatFxParticle p = CombatFxCore.Spawn(pArt, at, Px, pLife, FxLayer.Over, 27);
            if (p != null)
            {
                p.Delay = pDelay;
                p.FollowActor = pCaster;
                p.FollowOffset = new Vector2(0f, 0.2f);
                p.Sized(pS0, pS1);
                p.Color(A(pTint, pA0), A(pTint, pA1));
                p.Spin = pSpin;
            }
        }

        private static void SpawnWave(Vector2 pPos, Sprite pArt, Color pTint, float pS0, float pS1,
            float pDelay, float pLife, float pA0, float pA1, float pSpin)
        {
            Sprite ring = CombatFxArt.Shocks != null && CombatFxArt.Shocks.Length > 1
                ? CombatFxArt.Shocks[1] : pArt;
            if (ring != null)
            {
                CombatFxParticle p = CombatFxCore.Spawn(ring, pPos, Px, pLife, FxLayer.Ground, 22);
                if (p != null)
                {
                    p.Delay = pDelay;
                    p.Sized(pS0 * 0.8f, pS1 * 1.1f);
                    p.Color(A(pTint, Mathf.Min(1f, pA0 + 0.05f)), A(pTint, pA1));
                    p.Spin = 0f;
                }
            }
            SpawnBurst(pPos, pArt, pTint, pS0 * 0.8f, pS1 * 0.85f, pLife, pDelay, pA0, pA1, pSpin, 1);
        }

        /// <summary>命中帧：扩散环 + 震屏 + 地形。</summary>
        private static void SpawnImpact(Actor pCaster, Vector2 pPos, Color pTint, CodexStageFx pFx,
            float pScale, float pTime)
        {
            float delay = pFx.ImpactDelay;
            float ringLife = Mathf.Max(0.22f, (pFx.Impact + pFx.Settle * 0.6f) * pTime);
            float r0 = Mathf.Max(0.04f, pFx.Ring0 * pScale);
            float r1 = Mathf.Max(0.08f, pFx.Ring1 * pScale);
            int shake = pFx.Shake;
            int terrain = pFx.Terrain;
            int residue = pFx.Residue;
            float settle = pFx.Settle * pTime;
            float impact = pFx.Impact * pTime;
            float hitStop = pFx.HitStop;

            CombatFxDirector.Schedule(delay, delegate
            {
                try
                {
                    Sprite ring = CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 0
                        ? CombatFxArt.Rings[Mathf.Clamp(r1 > 1.2f ? 2 : (r1 > 0.6f ? 1 : 0), 0, CombatFxArt.Rings.Length - 1)]
                        : null;
                    CombatFxParticle p = CombatFxCore.Spawn(ring, pPos, Px, ringLife, FxLayer.Ground, 20);
                    if (p != null)
                    {
                        p.Sized(r0, r1);
                        p.Color(new Color(pTint.r, pTint.g, pTint.b, 0.75f), new Color(pTint.r, pTint.g, pTint.b, 0f));
                        p.Spin = 20f;
                    }
                    ApplyShake(shake);
                    if (hitStop > 0f) CombatFxHitStop.Request(pPos, hitStop);
                    ApplyTerrain(pCaster, pPos, terrain);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[AbilityCodexFx] impact " + e.Message); }
            });

            if (residue > 0)
            {
                CombatFxDirector.Schedule(delay + impact * 0.5f, delegate
                {
                    try { SpawnResidue(pPos, pTint, residue, pScale, settle); }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[AbilityCodexFx] residue " + e.Message); }
                });
            }
        }

        private static void ApplyShake(int pLevel)
        {
            if (pLevel <= 0 || World.world == null) return;
            float dur, intensity;
            switch (pLevel)
            {
                case 1: dur = 0.16f; intensity = 0.10f; break;
                case 2: dur = 0.22f; intensity = 0.22f; break;
                default: dur = 0.30f; intensity = 0.45f; break;
            }
            World.world.startShake(dur, 0.04f, intensity);
        }

        private static void ApplyTerrain(Actor pCaster, Vector2 pPos, int pTerrain)
        {
            if (pTerrain <= 0) return;
            int realmTier = 1;
            try { if (pCaster != null) realmTier = CultivationData.GetRealmTier(pCaster); }
            catch (System.Exception) { }
            if (realmTier <= 0) realmTier = 1;
            string element = pTerrain == 4 ? "fire" : null;
            CombatFx.ApplyTerrain(pPos, realmTier, element, pCaster, 0.5f);
        }

        /// <summary>地面残留：焦痕/裂纹/符文光/灰烬等，低透明长存。</summary>
        private static void SpawnResidue(Vector2 pPos, Color pTint, int pKind, float pScale, float pSettle)
        {
            Sprite sprite = ResidueSprite(pKind);
            if (sprite == null) return;
            float life = Mathf.Max(2.5f, pSettle + 2.4f);
            CombatFxParticle p = CombatFxCore.Spawn(sprite, pPos, Px, life, FxLayer.Ground, 6);
            if (p == null) return;
            p.Sized(0.28f * pScale, 0.55f * pScale);
            p.Color(new Color(pTint.r, pTint.g, pTint.b, 0.42f), new Color(pTint.r, pTint.g, pTint.b, 0.02f));
            p.Spin = 0f;
        }

        private static Sprite ResidueSprite(int pKind)
        {
            switch (pKind)
            {
                case 1: return Pick(CombatFxArt.Debris, 0);
                case 2: return Pick(CombatFxArt.Rings, 2);
                case 3: return Pick(CombatFxArt.Dust, 0);
                case 4: return Pick(CombatFxArt.Sparks, 0);
                case 5: return Pick(CombatFxArt.Dust, 1);
                case 6: return Pick(CombatFxArt.Dust, 2);
                default: return null;
            }
        }

        /// <summary>空气氛围：施法当下在四周缓慢飘散的微粒。</summary>
        private static void SpawnAmbient(Vector2 pPos, Color pTint, CodexStageFx pFx,
            float pScale, float pTime)
        {
            int kind = pFx.Ambient;
            if (kind <= 0) return;
            Sprite sprite = AmbientSprite(kind);
            if (sprite == null) return;
            for (int i = 0; i < 2; i++)
            {
                Vector2 at = pPos + new Vector2((i == 0 ? -1f : 1f) * (0.3f + pFx.Ring1 * pScale * 0.5f), 0.15f);
                CombatFxParticle p = CombatFxCore.Spawn(sprite, at, Px, 2.0f * pTime, FxLayer.Top, 12);
                if (p == null) continue;
                p.Delay = pFx.LeadTime + i * 0.08f;
                p.Moving(new Vector2(i == 0 ? -0.15f : 0.15f, 0.45f), 0f, 0f, 0f);
                p.Sized(0.16f, 0.04f);
                p.Color(A(pTint, 0.35f), A(pTint, 0f));
            }
        }

        private static Sprite AmbientSprite(int pKind)
        {
            switch (pKind)
            {
                case 1: return Pick(CombatFxArt.Rings, 2);
                case 2: return Pick(CombatFxArt.Sparks, 0);
                case 3: return Pick(CombatFxArt.Dust, 2);
                case 4: return Pick(CombatFxArt.Sparks, 2);
                case 5: return CombatFxArt.Glint ?? Pick(CombatFxArt.Rings, 1);
                default: return null;
            }
        }

        /// <summary>规格附加层：一段 aux / 二三段 upgrade_add。</summary>
        private static void SpawnExtras(Vector2 pPos, Color pTint, CodexStageFx pFx,
            float pS1, float pTime)
        {
            string[] extras = pFx.Extras;
            if (extras == null || extras.Length == 0) return;
            int n = Mathf.Min(3, extras.Length);
            for (int i = 0; i < n; i++)
            {
                Sprite sprite = AddArtSprite(extras[i]);
                if (sprite == null) continue;
                CombatFxParticle p = CombatFxCore.Spawn(sprite, pPos, Px, 0.55f * pTime, FxLayer.Ground, 34 + i * 2);
                if (p == null) continue;
                p.Delay = pFx.LeadTime + i * 0.05f;
                p.Sized(pS1 * (0.22f + 0.06f * i), pS1 * (0.9f + 0.15f * i));
                p.Color(A(pTint, 0.75f), A(pTint, 0f));
                p.Spin = (i & 1) == 0 ? 18f : -18f;
            }
        }

        private static Sprite Pick(Sprite[] pArray, int pIndex)
        {
            return pArray != null && pArray.Length > pIndex ? pArray[pIndex] : null;
        }

        private static Sprite AddArtSprite(string pKey)
        {
            if (string.IsNullOrEmpty(pKey)) return null;
            if (pKey.StartsWith("Rings["))
            {
                int idx;
                string inner = pKey.Substring(6, pKey.Length - 7);
                if (int.TryParse(inner, out idx)) return Pick(CombatFxArt.Rings, Mathf.Clamp(idx, 0, 2));
            }
            switch (pKey)
            {
                case "RuneRing": return Pick(CombatFxArt.Rings, 1);
                case "DivineCircle": return Pick(CombatFxArt.Rings, 2);
                case "Burst": return Pick(CombatFxArt.Shocks, 1);
                default: return AbilityCodexArt.TryResolve(pKey);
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
            p.Delay = 0.04f;
            p.Sized(pSize * 0.08f, pSize * 0.22f)
                .Color(A(pTint, 0.80f), A(pTint, 0f));
            p.Spin = (h & 1u) == 0 ? 120f : -120f;
        }
    }
}
