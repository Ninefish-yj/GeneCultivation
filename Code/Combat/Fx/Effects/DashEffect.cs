using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        public static void DashStrike(Actor attacker, Vector2 targetPos)
        {
            try
            {
                if (attacker == null) return;
                Vector2 from = AnchorOf(attacker, attacker.current_position);
                if (!CanFull(targetPos) || !CanFull(from)) return;
                from.y += FxAnchors.BodyCenterOffset;
                targetPos.y += FxAnchors.BodyCenterOffset;
                Color c = ElementTraceFx.ColorFor(attacker, new Color(1f, 0.95f, 0.75f));
                CombatFx.Play(FxForm.Lunge, targetPos, c, Code.Data.CultivationData.GetRealmTier(attacker), ElementTraceFx.ElementId(attacker));
                try { CombatFx.ApplyTerrain(targetPos, Code.Data.CultivationData.GetRealmTier(attacker), ElementTraceFx.PrimaryElement(attacker), attacker, 1f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                MusicBox.playSound("event:/SFX/UNIQUE/SpawnWhoosh", targetPos.x, targetPos.y, false, false);
                try
                {
                    int dt = Code.Data.CultivationData.GetRealmTier(attacker);
                    if (dt >= 7) Code.Combat.DSTerrainDestruction.DestroyTerrain(targetPos, Mathf.Max(1.6f, (targetPos - from).magnitude * 0.6f), 0.25f,
                        Code.Combat.TerrainDestructionType.Generic, attacker, Code.Combat.DestructionShape.Line,
                        Mathf.Atan2((targetPos - from).y, (targetPos - from).x) * Mathf.Rad2Deg);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                ActorDash(attacker, targetPos - from, Mathf.Min(0.55f, (targetPos - from).magnitude * 0.35f));
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] DashStrike: " + e.Message);
            }
        }

        public static void Smear(Actor a, Vector2 from, Vector2 to, Color tint)
        {
            try
            {
                if (a == null || a.asset == null) return;
                Vector2 d = to - from;
                if (d.sqrMagnitude < 0.04f) return;
                float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg - 90f;
                Sprite s = UnitSprite(a);
                if (s == null) return;
                float ppu = s.pixelsPerUnit > 1f ? s.pixelsPerUnit : 100f;
                float scale = Mathf.Max(0.3f, (float)a.asset.actor_size / 13f);
                for (int i = 0; i < 3; i++)
                {
                    float k = 1f - i * 0.3f;
                    Vector2 p = Vector2.Lerp(from, to, k);
                    if (!CanFull(p)) continue;
                    var p2 = CombatFxCore.Spawn(s, p + new Vector2(0f, FxAnchors.BodyCenterOffset), 1f / ppu, 0.14f + 0.05f * i, FxLayer.Behind, 2);
                    if (p2 == null) continue;
                    p2.Rot = ang;
                    p2.Color(new Color(tint.r, tint.g, tint.b, 0.45f * k), new Color(tint.r, tint.g, tint.b, 0f));
                    p2.Sized(scale * (1f + 0.1f * i), scale * (0.85f));
                }
            }
            catch (Exception) { }
        }

        public static void Afterimage(Actor a, Vector2 pos, float alpha, float life, Color tint)
        {
            try
            {
                if (a == null || a.asset == null) return;
                if (!CanFull(pos)) return;
                Sprite s = UnitSprite(a);
                if (s == null) return;
                float ppu = s.pixelsPerUnit > 1f ? s.pixelsPerUnit : 100f;
                float px = 1f / ppu;
                float scale = Mathf.Max(0.3f, (float)a.asset.actor_size / 13f);
                pos.y += FxAnchors.BodyCenterOffset;
                var p = CombatFxCore.Spawn(s, pos, px, life, FxLayer.Behind, 3);
                if (p == null) return;
                p.Color(new Color(tint.r, tint.g, tint.b, alpha), new Color(tint.r, tint.g, tint.b, 0f));
                p.Sized(scale, scale);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] Afterimage: " + e.Message);
            }
        }

        public static void WeaponArc(Vector2 center, Vector2 dir, Color tint, float radius, float sweepDeg, int tier,
            float sweepTime = 0f)
        {
            try
            {
                if (!CanFull(center)) return;
                Sprite arc = CombatFxArt.AtomArc;
                if (arc == null) return;
                float designW = arc.rect.width * 100f / Mathf.Max(1f, arc.pixelsPerUnit);
                float px = designW > 1f ? 1f / designW : 0.1f;
                float baseAng = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                int n = tier >= 11 ? 7 : (tier >= 7 ? 6 : 5);
                for (int i = 0; i < n; i++)
                {
                    float t = n > 1 ? i / (n - 1f) : 0f;
                    float ang = (baseAng - sweepDeg * 0.5f + sweepDeg * t) * Mathf.Deg2Rad;
                    Vector2 radial = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                    Vector2 off = radial * radius * 0.55f;
                    float alpha = sweepTime > 0f ? 0.30f + 0.40f * t : 0.55f * (1f - t * 0.5f);
                    CombatFxParticle p = FxEase.SpawnThrow(arc, center + off, px, 0.10f + 0.12f * (1f - t),
                        FxLayer.Top, 40 + i, new Color(tint.r, tint.g, tint.b, alpha),
                        radius * 0.45f, radius * (0.65f + 0.25f * t),
                        radial * (2.6f + 2.2f * t), 0.25f, 2.8f, 0f);
                    if (p == null) continue;
                    p.Rot = ang * Mathf.Rad2Deg + 90f;
                    if (sweepTime > 0f) p.Delay = sweepTime * t;
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] WeaponArc: " + e.Message);
            }
        }
    }
}
