using System;
using System.Collections.Generic;
using Code.Data;
using UnityEngine;

namespace Code.Realm
{
    public static class DSDomainSystem
    {
        public const float PulseIntervalSeconds = 2.5f;
        public const int BaseRadiusTiles = 12;

        private const float ACTIVE_TIMEOUT = 6f;
        private const int MAX_ACTIVE = 64;

        internal static readonly Dictionary<Actor, float> s_active = new Dictionary<Actor, float>();
        private static readonly List<Actor> s_activeBuf = new List<Actor>();

        public static int LiveActiveCount => s_active.Count;
        public static int LiveFieldVisualCount => s_fieldVisual.Count;
        public static int LiveSuppressedCount => s_suppressed.Count;

        internal static readonly Dictionary<Actor, int> s_fieldVisual = new Dictionary<Actor, int>();
        internal static readonly Dictionary<Actor, bool> s_suppressed = new Dictionary<Actor, bool>();
        private static float s_nextPulse;
        internal static int s_suppressHitSoundDepth;
        internal static bool HitSoundSuppressed => s_suppressHitSoundDepth > 0;

        private static float PulseInterval => Code.Core.AnnualTickManager.IsHighSpeed ? 5f : 2.5f;

        private static readonly HashSet<long> s_seen = new HashSet<long>();
        private static Action<Actor> s_pulseCb;
        private static Actor s_pulseCaster;
        private static float s_pulseDamageMul = 1f;
        private static string s_pulseElement;
        private static float s_pulseDamageDone;
        private static float s_pulseDrain;

        public static void RegisterActive(Actor a)
        {
            if (a == null) return;
            float now = Time.unscaledTime;
            if (s_active.Count > MAX_ACTIVE) PurgeStale(now);
            s_active[a] = now;
        }

        public static void RegisterFieldVisual(Actor a)
        {
            if (a == null) return;
            s_fieldVisual.TryGetValue(a, out int count);
            s_fieldVisual[a] = count + 1;
        }

        public static void ReleaseFieldVisual(Actor a)
        {
            if (a == null) return;
            if (!s_fieldVisual.TryGetValue(a, out int count)) return;
            if (count <= 1) s_fieldVisual.Remove(a);
            else s_fieldVisual[a] = count - 1;
        }

        public static void TickAuras()
        {
            float now = Time.unscaledTime;
            if (now < s_nextPulse) return;
            s_nextPulse = now + PulseInterval;

            PurgeStale(now);
            if (s_active.Count == 0) return;

            s_activeBuf.Clear();
            foreach (var kv in s_active) s_activeBuf.Add(kv.Key);

            for (int i = 0; i < s_activeBuf.Count; i++)
            {
                Actor a = s_activeBuf[i];
                if (a == null || !a.isAlive()) continue;
                if (CultivationData.GetRealmTier(a) < 6) continue;
                if (!Code.Combat.Fx.CombatFxCore.OnScreen(a.current_position, 5f)) continue;
                Pulse(a);
            }
            s_activeBuf.Clear();
        }

        public static void ClearActive()
        {
            s_active.Clear();
            s_activeBuf.Clear();
            s_suppressed.Clear();
            s_fieldVisual.Clear();
            s_pulseDrain = 0f;
            s_nextPulse = 0f;
            DomainTerrainLaw.Clear();
        }

        private static void PurgeStale(float now)
        {
            s_activeBuf.Clear();
            foreach (var kv in s_active)
            {
                if (kv.Key == null || !kv.Key.isAlive() || now - kv.Value > ACTIVE_TIMEOUT)
                    s_activeBuf.Add(kv.Key);
            }
            for (int i = 0; i < s_activeBuf.Count; i++)
            {
                s_active.Remove(s_activeBuf[i]);
                s_suppressed.Remove(s_activeBuf[i]);
            }
            s_activeBuf.Clear();
            foreach (var kv in s_fieldVisual)
            {
                if (kv.Key == null || !kv.Key.isAlive()) s_activeBuf.Add(kv.Key);
            }
            for (int i = 0; i < s_activeBuf.Count; i++) s_fieldVisual.Remove(s_activeBuf[i]);
            s_activeBuf.Clear();
        }

        internal static void CopyActive(List<Actor> pBuf)
        {
            pBuf.Clear();
            foreach (var kv in s_active) pBuf.Add(kv.Key);
            foreach (var kv in s_fieldVisual) pBuf.Add(kv.Key);
        }

        internal static bool IsSuppressedCached(Actor pActor)
        {
            return pActor != null && s_suppressed.TryGetValue(pActor, out bool v) && v;
        }

        public static bool IsSuppressed(Actor caster)
        {
            if (caster == null || World.world == null) return false;

            int casterTier = CultivationData.GetRealmTier(caster);
            if (casterTier < 6) return true;

            int radius = GetRadiusTiles(caster);
            WorldTile center = World.world.GetTileSimple((int)caster.current_position.x, (int)caster.current_position.y);
            if (center == null) return false;

            int chunkScan = (radius + 15) / 16 + 1;
            var list = Code.Core.WorldQuery.SnapshotNearby(center, chunkScan, radius, false);
            if (list == null) return false;

            long casterId = caster.getID();
            s_seen.Clear();

            foreach (Actor u in list)
            {
                if (u == null || !u.isAlive()) continue;
                long uid = u.getID();
                if (uid == casterId) continue;
                if (!s_seen.Add(uid)) continue;

                try
                {
                    if (!(caster.kingdom?.isEnemy(u.kingdom) ?? true)) continue;
                }
                catch { continue; }

                int uTier = CultivationData.GetRealmTier(u);
                if (uTier >= casterTier)
                {
                    return true;
                }
            }
            return false;
        }

        public static int GetRadiusTiles(Actor caster)
        {
            if (caster == null) return BaseRadiusTiles;
            int tier = CultivationData.GetRealmTier(caster);
            int radius = BaseRadiusTiles;

            if (tier >= 9) radius += 5;
            if (tier >= 11) radius += 5;
            if (tier >= 12) radius += 5;
            if (tier >= 13) radius += 10;

            return radius;
        }

        public static void Pulse(Actor caster)
        {
            if (caster == null || !caster.isAlive() || World.world == null) return;
            int tier = CultivationData.GetRealmTier(caster);
            if (tier < 6) return;

            bool suppressed = IsSuppressed(caster);
            s_pulseDamageMul = suppressed ? 0.5f : 1f;
            s_suppressed[caster] = suppressed;

            s_pulseElement = Code.Combat.Fx.ElementTraceFx.PrimaryElement(caster);
            s_pulseDamageDone = 0f;
            s_pulseDrain = 0f;

            s_pulseCaster = caster;
            s_pulseCb = OnPulseEnemy;

            int radius = GetRadiusTiles(caster);
            WorldTile center = World.world.GetTileSimple((int)caster.current_position.x, (int)caster.current_position.y);
            if (center == null) return;

            int chunkScan = (radius + 15) / 16 + 1;
            s_seen.Clear();
            long casterId = caster.getID();

            var list = Code.Core.WorldQuery.SnapshotNearby(center, chunkScan, radius, false);
            if (list == null) return;

            foreach (Actor u in list)
            {
                if (u == null || !u.isAlive() || Code.Data.ActorDataAccessor.GetData(u) == null) continue;
                long uid = u.getID();
                if (uid == casterId) continue;
                if (!s_seen.Add(uid)) continue;

                try
                {
                    if (!(caster.kingdom?.isEnemy(u.kingdom) ?? true)) continue;
                }
                catch { continue; }

                s_pulseCb(u);
            }

            s_pulseCaster = null;
            s_pulseCb = null;

            ApplyDomainSelfEffect(caster, s_pulseElement);

            ApplyLawOnPulse(caster, s_pulseElement, tier);
        }

        private static bool SilentHit(Actor target, float damage, Actor caster)
        {
            s_suppressHitSoundDepth++;
            try
            {
                target.getHit(damage, false, AttackType.Other, caster, false, false, true);
                return true;
            }
            catch { return false; }
            finally
            {
                s_suppressHitSoundDepth--;
            }
        }

        private static void OnPulseEnemy(Actor u)
        {
            Actor caster = s_pulseCaster;
            if (caster == null || u == null) return;

            int tier = CultivationData.GetRealmTier(caster);
            float atk = 0f;
            try { var cs = Code.Data.ActorDataAccessor.GetStats(caster); if (cs != null) atk = cs["damage"]; } catch { }

            if (atk <= 0f) return;
            float damage = atk * 0.1f * s_pulseDamageMul;

            if (tier >= 9)
            {
                damage *= 1.5f;
            }
            if (tier >= 11)
            {
                if (UnityEngine.Random.value < 0.5f) SafeStatus(u, "weakened", 3f);
            }
            if (tier >= 12)
            {
                SafeStatus(u, "slowness", 3f);
                if (UnityEngine.Random.value < 0.35f) SafeStatus(u, "stunned", 1.2f);
            }
            if (tier >= 13)
            {
                damage *= 2f;
            }

            bool hitOk = SilentHit(u, damage, caster);
            if (hitOk) s_pulseDamageDone += damage;

            ApplyDomainEnemyEffect(caster, u, s_pulseElement, damage);
        }

        private static void ApplyDomainEnemyEffect(Actor caster, Actor target, string element, float damage)
        {
            if (target == null || !target.isAlive()) return;
            switch (element)
            {
                case "fire":
                    SafeStatus(target, "burning", 3f);
                    break;
                case "ice":
                    SafeStatus(target, "frozen", 2f);
                    break;
                case "thunder":
                    if (UnityEngine.Random.value < 0.3f) SafeStatus(target, "stunned", 1.5f);
                    break;
                case "water":
                    SafeStatus(target, "frozen", 1.5f);
                    break;
                case "wind":
                    SafeStatus(target, "slowness", 2f);
                    break;
                case "earth":
                    SafeStatus(target, "frozen", 1.5f);
                    break;
                case "wood":
                    break;
                case "metal":
                    SafeStatus(target, "weakened", 4f);
                    if (UnityEngine.Random.value < 0.25f)
                    {
                        SilentHit(target, damage * 0.5f, caster);
                    }
                    break;
                case "light":
                    SafeStatus(target, "weakened", 3f);
                    break;
                case "dark":
                    SafeStatus(target, "poisoned", 4f);
                    break;
                case "space":
                    if (UnityEngine.Random.value < 0.25f) SafeStatus(target, "stunned", 0.8f);
                    break;
                case "spirit":
                    break;
                case "blood":
                    DrainHealth(caster, target, 0.012f);
                    break;
                default:
                    break;
            }
        }

        private static void ApplyDomainSelfEffect(Actor caster, string element)
        {
            if (caster == null || !caster.isAlive()) return;
            switch (element)
            {
                case "water":
                    HealByPercent(caster, 0.01f);
                    HealByDamage(caster, 0.25f);
                    break;
                case "wind":
                    SafeStatus(caster, "rage", 2f);
                    break;
                case "earth":
                    SafeStatus(caster, "shield", 2f);
                    break;
                case "wood":
                    HealByPercent(caster, 0.02f);
                    break;
                case "light":
                    HealByPercent(caster, 0.015f);
                    break;
                case "spirit":
                    AddEnergy(caster, 2f);
                    break;
                case "blood":
                    HealByDamage(caster, 0.30f);
                    HealFlat(caster, s_pulseDrain);
                    break;
                case "dark":
                    HealByDamage(caster, 0.15f);
                    break;
                default:
                    break;
            }
        }


        private static void ApplyLawOnPulse(Actor caster, string element, int tier)
        {
            if (caster == null || string.IsNullOrEmpty(element)) return;

            if (element == "fire")
            {
                int phase = (int)(Time.unscaledTime / Mathf.Max(1f, PulseInterval) + caster.getID()) % 6;
                if (phase != 0) return;
                try { Code.Combat.Fx.CombatFx.ApplyTerrain(caster.current_position, tier, element, caster, 0.9f); }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[DomainLaw] terrain: " + e.Message); }
                return;
            }

            DomainTerrainLaw.OnPulse(caster, element, tier);
        }

        public static bool IsMoveLocked(Actor pActor)
        {
            if (pActor == null || !pActor.isAlive() || World.world == null) return false;
            if (s_active.Count == 0) return false;

            Vector2 pos = pActor.current_position;
            foreach (var kv in s_active)
            {
                Actor owner = kv.Key;
                if (owner == null || owner == pActor || !owner.isAlive()) continue;
                if (CultivationData.GetRealmTier(owner) < 8) continue;

                string el = Code.Combat.Fx.ElementTraceFx.PrimaryElement(owner);
                float chance;
                if (el == "metal") chance = 0.60f;
                else if (el == "spirit") chance = 0.45f;
                else if (el == "space") chance = 0.35f;
                else continue;

                bool hostile;
                try { hostile = owner.kingdom == null || pActor.kingdom == null || owner.kingdom.isEnemy(pActor.kingdom); }
                catch { hostile = true; }
                if (!hostile) continue;

                int radius = GetRadiusTiles(owner);
                if ((owner.current_position - pos).sqrMagnitude > radius * radius) continue;
                if (UnityEngine.Random.value < chance) return true;
            }
            return false;
        }


        private static void SafeStatus(Actor a, string id, float dur)
        {
            try { Code.Core.DSStatusManager.SafeAddStatusEffect(a, id, dur); } catch { }
        }

        private static void HealByPercent(Actor a, float pct)
        {
            try
            {
                var d = Code.Data.ActorDataAccessor.GetData(a);
                if (d == null) return;
                float max = a.getMaxHealth();
                if (max <= 0f) return;
                d.health = (int)Mathf.Min(max, a.getHealth() + max * pct);
            }
            catch { }
        }

        private static void HealByDamage(Actor a, float ratio)
        {
            float heal = s_pulseDamageDone * ratio;
            if (heal < 1f) return;
            try
            {
                var d = Code.Data.ActorDataAccessor.GetData(a);
                if (d == null) return;
                d.health = (int)Mathf.Min(a.getMaxHealth(), a.getHealth() + heal);
            }
            catch { }
        }

        private static void DrainHealth(Actor caster, Actor a, float pctMax)
        {
            if (a == null || !a.isAlive()) return;
            float max = a.getMaxHealth();
            if (max <= 0f) return;
            int amount = (int)Mathf.Max(1f, max * pctMax);
            int before = (int)a.getHealth();
            s_suppressHitSoundDepth++;
            try { a.getHit(amount, false, AttackType.Other, caster, false, false, true); }
            catch { return; }
            finally { s_suppressHitSoundDepth--; }
            int after = a.isAlive() ? (int)a.getHealth() : 0;
            int drained = Mathf.Max(0, before - after);
            if (drained > 0) s_pulseDrain += drained;
        }

        private static void HealFlat(Actor a, float amount)
        {
            if (amount < 1f) return;
            try
            {
                var d = Code.Data.ActorDataAccessor.GetData(a);
                if (d == null) return;
                d.health = (int)Mathf.Min(a.getMaxHealth(), a.getHealth() + amount);
            }
            catch { }
        }

        private static void AddEnergy(Actor a, float amount)
        {
            try { CultivationData.SetEnergy(a, CultivationData.GetEnergy(a) + amount); } catch { }
        }
    }
}
