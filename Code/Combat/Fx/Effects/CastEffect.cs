using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        public static void SpellBurst(Actor actor, Vector2 pos, int tier, float pScale = 1f)
        {
            if (pScale <= 0f) pScale = 1f;
            if (_suppressSpellBurst > 0) return;
            if (!Code.Core.PerfGovernor.FxAllowed) return;
            try
            {
                if (actor != null) Code.Core.DSDebug.Verbose($"[FX] SpellBurst {actor.getName()} pos=({pos.x:F1},{pos.y:F1}) tier={tier}");
                if (!CanFull(pos)) return;
                pos.y += FxAnchors.BodyCenterOffset;
                Color c = ElementTraceFx.ColorFor(actor, TierColor(tier));
                try { if (tier >= 12) ShardStormFx.Play(pos, c, tier); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                try
                {
                    if (tier >= 11) CombatFx.Shockwave(pos, c, tier, 2.2f);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                FxEase.SpawnThrow(CombatFxArt.Burst, pos, 0.08f, 0.30f, FxLayer.Over, 30, c,
                    0.20f * pScale, 0.30f * pScale, Vector2.zero, 1.8f, 1.6f, 0f);
                if (CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 1)
                {
                    var gnd = FxEase.SpawnThrow(CombatFxArt.Rings[1],
                        new Vector2(pos.x, pos.y - FxAnchors.BodyCenterOffset), 0.30f, 0.42f,
                        FxLayer.Ground, 9, new Color(c.r, c.g, c.b, 0.30f),
                        0.22f * pScale, (1.1f + tier * 0.05f) * pScale, Vector2.zero, 0f, 0f, 0f);
                    if (gnd != null) gnd.YRatio = 0.38f;
                }
                int stars = 2 + Mathf.Min(1, tier / 6);
                for (int i = 0; i < stars; i++)
                {
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float spd = UnityEngine.Random.Range(4f, 9f);
                    CombatFxCore.Spawn(CombatFxArt.HitStars[UnityEngine.Random.Range(0, CombatFxArt.HitStars.Length)],
                        pos, 0.1f, 0.4f, FxLayer.Top, 40)
                        .Color(c).Sized(0.058f, 0.024f)
                        .Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * spd, 0f, 2f, 0f);
                }
                int sparks = 3 + Mathf.Min(6, tier / 2);
                for (int i = 0; i < sparks; i++)
                {
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float spd = UnityEngine.Random.Range(2f, 7f + tier);
                    float life = UnityEngine.Random.Range(0.2f, 0.5f);
                    CombatFxCore.Spawn(CombatFxArt.Sparks[UnityEngine.Random.Range(0, CombatFxArt.Sparks.Length)],
                        pos, 0.1f, life, FxLayer.Top, 45)
                        .Color(c, new Color(c.r, c.g, c.b, 0f))
                        .Sized(0.02f, 0.01f)
                        .Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * spd, UnityEngine.Random.Range(1f, 3f), 1.5f, 0f);
                }
                MusicBox.playSound(tier >= 6 ? "event:/SFX/POWERS/Powerup" : "event:/SFX/UNIQUE/SpawnWhoosh", pos.x, pos.y, false, false);
                if (tier >= 8)
                {
                    CombatFxHitStop.Request(pos, Mathf.Min(0.16f, 0.06f + 0.01f * tier));
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] SpellBurst: " + e.Message);
            }
        }

        public static void Shockwave(Vector2 pos, float radius)
        {
            try
            {
                if (!CanFull(pos)) return;
                float cap = Mathf.Min(radius, 60f);
            float capW = Mathf.Min(4f, 1.4f + cap * 0.2f);
                int ringIdx = cap >= 25f ? 2 : (cap >= 12f ? 1 : 0);
                CombatFxCore.Spawn(CombatFxArt.Rings[ringIdx], pos, 0.1f, 0.55f, FxLayer.Ground, 10)
                    .Color(new Color(0.85f, 0.75f, 0.5f, 0f), new Color(0.6f, 0.5f, 0.3f, 0f))
                    .Sized(capW * 0.1f, capW * 0.16f);
                int shkIdx = cap >= 25f ? 2 : (cap >= 12f ? 1 : 0);
                CombatFxCore.Spawn(CombatFxArt.Shocks[shkIdx], pos, 0.1f, 0.4f, FxLayer.Top, 30)
                    .Color(new Color(1f, 0.95f, 0.6f), new Color(1f, 0.75f, 0.3f, 0f))
                    .Sized(capW * 0.1f, capW * 0.15f);
                for (int i = 0; i < 6 + (int)(cap * 0.4f); i++)
                {
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float spd = UnityEngine.Random.Range(1.5f, 4f);
                    CombatFxCore.Spawn(CombatFxArt.Debris[UnityEngine.Random.Range(0, CombatFxArt.Debris.Length)],
                        pos, 0.09f, UnityEngine.Random.Range(0.3f, 0.7f), FxLayer.Top, 40)
                        .Color(new Color(0.7f, 0.6f, 0.45f)).Sized(0.06f, 0.03f)
                        .Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * spd, UnityEngine.Random.Range(3f, 7f), 0.8f, 8f);
                }
                CombatFxCore.Spawn(CombatFxArt.Dust[3], pos, 0.1f, 0.7f, FxLayer.Behind, 5)
                    .Color(new Color(0.8f, 0.75f, 0.65f, 0f), new Color(0.6f, 0.55f, 0.45f, 0f))
                    .Sized(capW * 0.1f, capW * 0.2f);
                MusicBox.playSound(radius >= 20f ? "event:/SFX/EXPLOSIONS/ExplosionSmall" : "event:/SFX/DESTRUCTION/DropSimpleImpact", pos.x, pos.y, false, false);
                if (radius >= 20f) CombatFxHitStop.Request(pos, 0.12f);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] Shockwave: " + e.Message);
            }
        }
    }
}
