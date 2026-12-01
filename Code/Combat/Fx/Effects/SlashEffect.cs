using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        public static void SpeedLines(Vector2 center, Vector2 dir, int n, float life, Color c)
        {
            try
            {
                if (n <= 0) return;
                if (!CanFull(center)) return;
                Vector2 d = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.right;
                Vector2 side = new Vector2(-d.y, d.x);
                float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg - 90f;
                int count = Mathf.Min(n, 10);
                for (int i = 0; i < count; i++)
                {
                    float off = ((i / (float)count) - 0.5f) * 0.5f;
                    Vector2 p0 = center + side * off - d * UnityEngine.Random.Range(0f, 0.45f);
                    var ln = CombatFxCore.Spawn(CombatFxArt.White, p0, 1f, life * UnityEngine.Random.Range(0.7f, 1.1f), FxLayer.Over, 4);
                    if (ln == null) continue;
                    ln.Color(c, new Color(c.r, c.g, c.b, 0f));
                    ln.Sized(0.55f + UnityEngine.Random.Range(0f, 0.3f), 0.1f);
                    ln.YRatio = 0.16f;
                    ln.Rot = ang;
                    ln.Moving(-d * (6f + UnityEngine.Random.Range(0f, 3f)), 0f, 2.5f, 0f);
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] SpeedLines: " + e.Message);
            }
        }

        public static void SlashArc(Actor attacker, Vector2 targetPos, float pScale = 1f)
        {
            try
            {
                if (attacker == null) return;
                Vector2 from = AnchorOf(attacker, attacker.current_position);
                if (!CanFull(targetPos) || !CanFull(from)) return;
                SlashArcCore(from, targetPos, attacker, 0.075f, true, null, -1, pScale);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] SlashArc: " + e.Message);
            }
        }

        public static void SlashArcAt(Vector2 from, Vector2 to, Actor owner, Color tint, int tier, bool terrain = false)
        {
            try
            {
                if (!CanFull(to) || !CanFull(from)) return;
                SlashArcCore(from, to, owner, 0.075f, terrain, tint, tier);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] SlashArcAt: " + e.Message);
            }
        }

        private static void SlashArcCore(Vector2 from, Vector2 targetPos, Actor attacker, float sweepTime,
            bool terrain, Color? tintOverride = null, int tierOverride = -1, float pScale = 1f)
        {
            Vector2 dir = targetPos - from;
            float dist = dir.magnitude;
            if (dist < 0.5f) dist = 1f;
            dir /= dist;
            Vector2 mid = (from + targetPos) * 0.5f;
            mid.y += FxAnchors.BodyCenterOffset;
            float baseAng = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            MusicBox.playSound("event:/SFX/UNIQUE/SpawnWhoosh", mid.x, mid.y, false, false);

            int st = tierOverride >= 0 ? tierOverride : 0;
            if (tierOverride < 0)
            {
                try { st = Code.Data.CultivationData.GetRealmTier(attacker); }
                catch (System.Exception) { }
            }

            try
            {
                Color tint = tintOverride ?? Code.Combat.Fx.ElementTraceFx.Primary(attacker);
                float radius = (Mathf.Clamp(dist * 0.55f, 0.55f, 1.7f) + 0.2f) * pScale;
                float sweep = 88f + st * 6f;
                WeaponArc(mid, dir, tint, radius, sweep, st, sweepTime);

                {
                    var slash = CombatFxArt.Flipbook(FxFlipKind.SlashArc);
                    if (slash.Ready)
                    {
                        Sprite f0 = slash.Frames[0];
                        float designW = f0.rect.width * 100f / Mathf.Max(1f, f0.pixelsPerUnit);
                        float px = designW > 1f ? 1f / designW : 0.1f;
                        float slashLife = slash.Frames.Length / Mathf.Max(0.01f, slash.Fps);
                        Vector2 start = from + dir * Mathf.Min(dist * 0.25f, 1.2f);
                        float flySpd = Mathf.Clamp(dist * 2.2f, 3f, 14f);
                        var blade = FxEase.SpawnThrow(slash.Frames, start, px, slashLife, FxLayer.Top, 35, tint,
                            radius * 0.55f, radius * 0.68f, dir * flySpd, 0.15f, 2.6f, 0f);
                        if (blade != null)
                        {
                            blade.Fps = slash.Fps;
                            blade.Loop = slash.Loop;
                            blade.Rot = baseAng;
                        }
                    }
                }

                Vector2 sparkPos = targetPos + new Vector2(0f, FxAnchors.BodyCenterOffset);
                {
                    var sparkBook = CombatFxArt.Flipbook(FxFlipKind.BlastBurst);
                    CombatFxParticle spark = sparkBook.Ready
                        ? CombatFxCore.Spawn(sparkBook.Frames, sparkPos, 1f / 21f, 0.20f, FxLayer.Top, 72)
                        : CombatFxCore.Spawn(CombatFxArt.Burst, sparkPos, 1f / 21f, 0.20f, FxLayer.Top, 72);
                    if (spark != null)
                    {
                        spark.Fps = 0f;
                        spark.Sized(0.04f, 0.22f + Mathf.Min(0.14f, st * 0.012f));
                        spark.Punch();
                        spark.Color(tint, new Color(tint.r, tint.g, tint.b, 0f));
                        spark.Moving(dir * 1.4f, 0.45f, 3.2f, 0f);
                    }
                }
            }
            catch (System.Exception e2) { Code.Core.DSDebug.Verbose("[CombatFx] SlashArc art: " + e2.Message); }

            if (!terrain) return;
            try
            {
                if (st >= 5) Code.Combat.DSTerrainDestruction.DestroyTerrain(mid, 2.2f + st * 0.12f, 0.22f,
                    Code.Combat.TerrainDestructionType.Generic, attacker, Code.Combat.DestructionShape.Arc, baseAng);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
