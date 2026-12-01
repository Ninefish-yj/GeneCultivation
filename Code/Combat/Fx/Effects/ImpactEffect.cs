using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        public static void HitImpact(Actor victim, float damage)
        {
            if (!Code.Core.PerfGovernor.FxAllowed) return;
            try
            {
                if (Code.Core.AnnualTickManager.IsHighSpeed) return;
                if (victim == null || !victim.isAlive()) return;
                Vector2 pos = AnchorOf(victim, victim.current_position);
                if (!CanFull(pos)) return;
                if (damage < 20f) return;
                if (_hitCooldown.TryGetValue(victim, out float last))
                {
                    if (Time.unscaledTime - last < 0.12f) return;
                }
                _hitCooldown[victim] = Time.unscaledTime;
                float scale = Mathf.Min(1f, damage / 3000f);
                pos.y += FxAnchors.BodyCenterOffset + Code.Combat.Moves.CombatImpactPose.AirOffsetY(victim);
                try
                {
                    FxEase.SpawnEased(CombatFxArt.White, pos, 0f, 0.1f, FxLayer.Top, 70,
                        new Color(1f, 1f, 1f, 0.5f), 0.22f, 0.55f, 0f);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                Actor hitBy = victim.attack_target as Actor;
                Color neutral = new Color(0.85f, 0.90f, 1f);
                Color c = hitBy != null
                    ? ElementTraceFx.ColorFor(hitBy, ElementTraceFx.ColorFor(victim, neutral))
                    : ElementTraceFx.ColorFor(victim, neutral);
                FxComposition.HitImpact(pos, c, Code.Data.CultivationData.GetRealmTier(victim), damage);
                try
                {
                    Actor atk = hitBy;
                    if (atk != null && atk != victim)
                    {
                        try { ElementTraceFx.OnHit(atk, pos, Code.Data.CultivationData.GetRealmTier(atk)); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    }
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                try
                {
                    Actor terrainBy = hitBy ?? victim;
                    CombatFx.ApplyTerrain(pos, Code.Data.CultivationData.GetRealmTier(terrainBy),
                        ElementTraceFx.PrimaryElement(terrainBy), hitBy, 0.8f);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                try
                {
                    int vTier = Code.Data.CultivationData.GetRealmTier(victim);
                    int atkTier = hitBy != null ? Code.Data.CultivationData.GetRealmTier(hitBy) : vTier;
                    if (atkTier >= 11)
                    {
                        Vector2 atkPos = hitBy != null ? hitBy.current_position : pos;
                        ImpactFrame(hitBy, atkPos, atkTier);
                        CombatFx.Shockwave(pos, c, atkTier, 1.8f);
                    }
                    Code.Realm.DSDomainSystem.RegisterActive(victim);
                    Code.Realm.DSDomainSystem.RegisterActive(hitBy);
                    DomainAuraFx.Track(victim);
                    DomainAuraFx.Track(hitBy);
                    string vEl = ElementTraceFx.PrimaryElement(hitBy);
                    Color hitC = c;
                    if (!string.IsNullOrEmpty(vEl))
                    {
                        hitC = ElementTraceFx.ColorFor(hitBy, c);
                        var eb = FxEase.SpawnEased(ElementFxArt.Burst(vEl), pos, 0f, 0.26f, FxLayer.Top, 96, hitC,
                            damage >= 1200f ? 0.9f : 0.6f, damage >= 1200f ? 1.8f : 1.2f);
                        if (eb != null) eb.Spin = UnityEngine.Random.Range(-40f, 40f);
                    }
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                if (damage >= 800f)
                {
                    for (int i = 0; i < 3 + (int)(scale * 3f); i++)
                    {
                        float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                        float spd = UnityEngine.Random.Range(2f, 5f);
                        CombatFxCore.Spawn(CombatFxArt.Debris[UnityEngine.Random.Range(0, CombatFxArt.Debris.Length)],
                            pos, 0.09f, UnityEngine.Random.Range(0.25f, 0.5f), FxLayer.Top, 46)
                            .Color(new Color(0.75f, 0.7f, 0.55f)).Sized(0.1f, 0.056f)
                            .Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * spd, UnityEngine.Random.Range(2f, 5f), 1f, 6f);
                    }
                    CombatFxHitStop.Request(pos, Mathf.Min(0.22f, 0.05f + damage / 40000f));
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] HitImpact: " + e.Message);
            }
        }

        public static void HitShake(float damage, int tier)
        {
            if (!Code.Core.PerfGovernor.FxAllowed) return;
            if (Code.Core.AnnualTickManager.IsHighSpeed) return;
            if (damage < 10f && tier < 6) return;

            float now = Time.unscaledTime;
            if (now - _lastHitShakeTime < 0.12f) return;
            _lastHitShakeTime = now;

            float p = Mathf.Clamp01(damage / 1200f);
            float amp = 0.008f + 0.022f * p + (tier >= 10 ? 0.008f : 0f);
            float dur = 0.05f + 0.06f * p;
            try
            {
                FxShakeGate.Request(Mathf.Min(dur, 0.12f), Mathf.Min(amp, 0.045f), 0.3f);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] HitShake: " + e.Message);
            }
        }

        public static void ImpactFrame(Actor a, Vector2 pos, int tier)
        {
            try
            {
                if (!CanFull(pos)) return;
                int t = Mathf.Clamp(tier, 1, 13);
                var flash = CombatFxCore.Spawn(CombatFxArt.White, pos, 0.5f, 0.06f, FxLayer.Top, 99);
                if (flash != null)
                    flash.Color(new Color(1f, 1f, 1f, 0.55f), new Color(1f, 1f, 1f, 0f))
                        .Sized(5f + t * 0.35f, 9f + t * 0.5f);
                Sprite s = UnitSprite(a);
                float scale = 1f;
                if (s != null && a != null && a.asset != null)
                {
                    float ppu = s.pixelsPerUnit > 1f ? s.pixelsPerUnit : 100f;
                    scale = Mathf.Max(0.3f, (float)a.asset.actor_size / 13f);
                    var sil = CombatFxCore.Spawn(s, pos + new Vector2(0f, FxAnchors.BodyCenterOffset), 1f / ppu, 0.08f, FxLayer.Top, 98);
                    if (sil != null)
                    {
                        sil.Color(Color.white, new Color(1f, 1f, 1f, 0f));
                        sil.Sized(scale * 1.15f, scale * 0.95f);
                    }
                }
                if (tier >= 11 && CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 0)
                {
                    var halo = CombatFxCore.Spawn(CombatFxArt.Rings[0], pos + new Vector2(0f, FxAnchors.BodyCenterOffset), 0.12f, 0.12f, FxLayer.Top, 97);
                    if (halo != null)
                    {
                        float brightness = tier >= 13 ? 1.0f : (tier >= 12 ? 0.85f : 0.7f);
                        halo.Color(new Color(1f, 0.95f * brightness, 0.6f * brightness, 0.8f), new Color(1f, 0.85f * brightness, 0.3f * brightness, 0f));
                        halo.Sized(scale * 2.0f, scale * 2.0f);
                    }
                }
                // tier≥12 贴地符文环已下线：改为低位瞬时冲击环（Over 层）+ 碎屑，短促扩散、非常驻底盘；上方 Rings[0] 为 Top 层顶光 halo，保留
                if (tier >= 12 && CombatFxArt.Shocks != null && CombatFxArt.Shocks.Length > 0)
                {
                    float brightness = tier >= 13 ? 1.0f : 0.8f;
                    float sizeMult = tier >= 13 ? 1.3f : 1.0f;
                    int shockIdx = Mathf.Min(tier >= 13 ? 1 : 0, CombatFxArt.Shocks.Length - 1);
                    var shock = CombatFxCore.Spawn(CombatFxArt.Shocks[shockIdx], pos, 0.1f, 0.2f, FxLayer.Over, 95);
                    if (shock != null)
                    {
                        shock.Color(new Color(1f, 0.9f * brightness, 0.5f * brightness, 0.5f), new Color(1f, 0.8f * brightness, 0.2f * brightness, 0f));
                        shock.Sized(scale * 1.2f * sizeMult, scale * 1.8f * sizeMult);
                    }
                    if (CombatFxArt.Debris != null && CombatFxArt.Debris.Length > 0)
                    {
                        int debrisN = tier >= 13 ? 3 : 2;
                        for (int i = 0; i < debrisN; i++)
                        {
                            float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                            var db = CombatFxCore.Spawn(CombatFxArt.Debris[UnityEngine.Random.Range(0, CombatFxArt.Debris.Length)],
                                pos, 0.09f, UnityEngine.Random.Range(0.25f, 0.4f), FxLayer.Top, 46);
                            if (db != null)
                                db.Color(new Color(0.75f, 0.7f, 0.55f))
                                  .Sized(0.1f, 0.05f)
                                  .Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * UnityEngine.Random.Range(2f, 4f),
                                      UnityEngine.Random.Range(2f, 4f), 1f, 6f);
                        }
                    }
                }
                if (tier >= 13)
                {
                    var glow = CombatFxCore.Spawn(CombatFxArt.White, pos + new Vector2(0f, FxAnchors.BodyCenterOffset), 0.3f, 0.1f, FxLayer.Top, 96);
                    if (glow != null)
                    {
                        glow.Color(new Color(1f, 0.95f, 0.7f, 0.6f), new Color(1f, 0.9f, 0.4f, 0f));
                        glow.Sized(scale * 2.5f, scale * 2.5f);
                    }
                }
            }
            catch (Exception) { }
        }
    }
}
