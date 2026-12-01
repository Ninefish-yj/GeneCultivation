using System.Collections.Generic;
using UnityEngine;
using Code.Combat.Fx;
using Code.Combat.Moves;

namespace Code.Combat.Moves
{
    public enum ImpactLevel
    {
        None = 0,
        Fluster,
        Stagger,
        Launch
    }

    internal sealed class ImpactState
    {
        public float OriginX;
        public float OriginY;
        public float PeakX;
        public float PeakY;
        public float Timer;
        public float Dur;
        public ImpactLevel Level;
        public bool Bounce;
        public int AirChain;
        public float HangFrac;
        public float Wait;
        public float Rise;
    }

    public static class CombatImpactPose
    {
        internal static readonly Dictionary<Actor, ImpactState> _impacts = new Dictionary<Actor, ImpactState>();
        private static readonly List<Actor> _deadBuffer = new List<Actor>();
        internal static readonly Dictionary<Actor, float> _lastHitAt = new Dictionary<Actor, float>();
        private const float HitDebounce = 0.07f;


        public static void OnHit(Actor victim, Actor attacker, float damage, float maxHp)
        {
            if (victim == null || !victim.isAlive()) return;
            int atk = attacker != null ? Code.Data.CultivationData.GetRealmTier(attacker) : 0;
            int def = Code.Data.CultivationData.GetRealmTier(victim);
            float hpPct = damage / Mathf.Max(1f, maxHp);
            int diff = atk - def;

            ImpactLevel level;
            if (hpPct >= 0.25f || diff >= 3) level = ImpactLevel.Launch;
            else if (hpPct >= 0.06f || diff >= 1) level = ImpactLevel.Stagger;
            else if (hpPct >= 0.012f) level = ImpactLevel.Fluster;
            else return;

            if (level == ImpactLevel.Launch && diff < 3)
            {
                if (def >= atk + 2) level = ImpactLevel.Stagger;
                else if (def >= atk + 1 && UnityEngine.Random.value < 0.5f) level = ImpactLevel.Stagger;
            }

            float now = Time.unscaledTime;
            if (_lastHitAt.TryGetValue(victim, out float lastHit) && now - lastHit < HitDebounce) return;
            _lastHitAt[victim] = now;

            Vector2 dir = attacker != null && victim != null
                ? (victim.current_position - attacker.current_position)
                : new Vector2(1f, 0f);
            if (dir.sqrMagnitude < 0.0001f) dir = new Vector2(1f, 0f);
            dir.Normalize();

            if (level >= ImpactLevel.Stagger && IsAirborne(victim) && _impacts.TryGetValue(victim, out var cur) && cur.Level == ImpactLevel.Launch)
            {
                if (cur.AirChain < 2)
                {
                    ApplyAirChain(victim, dir, cur.AirChain + 1);
                    return;
                }
            }
            Apply(victim, -dir, level);
        }

        private static void ApplyAirChain(Actor a, Vector2 hitDir, int chain)
        {
            if (CombatMovePose.IsActive(a)) CombatMovePose.Release(a);
            if (_impacts.ContainsKey(a)) Restore(a);
            float scale = AbilityFx.UnitScale(a);
            ImpactState s = new ImpactState();
            s.OriginX = a.move_jump_offset.x;
            s.OriginY = a.move_jump_offset.y;
            s.Level = ImpactLevel.Launch;
            s.PeakX = hitDir.x * (0.35f + 0.12f * chain) * scale;
            s.PeakY = 0.58f * scale;
            s.Dur = 0.5f + 0.08f * chain;
            s.HangFrac = 0.32f;
            s.Bounce = true;
            s.AirChain = chain;
            s.Timer = s.Dur;
            _impacts[a] = s;
            a.move_jump_offset = new Vector2(s.OriginX + s.PeakX, s.OriginY + s.PeakY);
            NotifyFeelImpact(a, hitDir, ImpactLevel.Launch);
        }

        public static void Force(Actor victim, Vector2 awayDir, ImpactLevel level)
        {
            if (victim == null || !victim.isAlive()) return;
            Vector2 d = awayDir;
            if (d.sqrMagnitude < 0.0001f) d = new Vector2(1f, 0f);
            Apply(victim, d.normalized, level);
        }


        private static void Apply(Actor a, Vector2 away, ImpactLevel level)
        {
            if (CombatMovePose.IsActive(a)) CombatMovePose.Release(a);

            if (_impacts.ContainsKey(a)) Restore(a);
            float scale = AbilityFx.UnitScale(a);
            ImpactState s = new ImpactState();
            s.OriginX = a.move_jump_offset.x;
            s.OriginY = a.move_jump_offset.y;
            s.Level = level;
            switch (level)
            {
                case ImpactLevel.Fluster:
                    s.PeakX = away.x * 0.06f * scale;
                    s.PeakY = 0.03f * scale;
                    s.Dur = 0.12f; s.Bounce = false;
                    break;
                case ImpactLevel.Stagger:
                    s.PeakX = away.x * 0.22f * scale;
                    s.PeakY = 0.05f * scale;
                    s.Dur = 0.2f; s.Bounce = true;
                    break;
                default:
                    s.PeakX = away.x * 0.55f * scale;
                    s.PeakY = 0.42f * scale;
                    s.Dur = 0.46f; s.Bounce = true;
                    s.HangFrac = 0.22f;
                    break;
            }
            s.Timer = s.Dur;
            s.Wait = DelayFor(level);
            if (level == ImpactLevel.Stagger) s.Rise = 0.28f;
            _impacts[a] = s;
            NotifyFeelImpact(a, away, level);
        }

        private static float DelayFor(ImpactLevel level)
        {
            switch (level)
            {
                case ImpactLevel.Fluster: return 0.040f;
                case ImpactLevel.Stagger: return 0.050f;
                case ImpactLevel.Launch: return 0.060f;
                default: return 0f;
            }
        }

        private static void Restore(Actor a)
        {
            if (_impacts.TryGetValue(a, out var old))
                a.move_jump_offset = new Vector2(old.OriginX, old.OriginY);
            _impacts.Remove(a);
        }

        // 姿态起手同帧转发命中包络：Force / 连段不一定经过伤害帧 Reaction，
        // 这里按冲击等级兜底，保证弹飞、击退、慌乱都有对应的挤压拉伸。
        private static void NotifyFeelImpact(Actor a, Vector2 away, ImpactLevel level)
        {
            if (a == null || !a.isAlive()) return;
            try { CombatFxFeel.OnImpact(a, away, level); }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[Impact] 命中包络转发失败: " + e.Message); }
        }

        private static float LandIntensity(ImpactLevel level)
        {
            switch (level)
            {
                case ImpactLevel.Launch: return 1f;
                case ImpactLevel.Stagger: return 0.7f;
                default: return 0.4f; // Fluster
            }
        }

        private static void TriggerLand(Actor a, ImpactLevel level)
        {
            if (a == null || !a.isAlive()) return;
            try { CombatFxFeel.OnLand(a, LandIntensity(level)); }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[Impact] 落地包络失败: " + e.Message); }
        }

        public static float AirOffsetY(Actor a)
        {
            if (a == null) return 0f;
            if (_impacts.TryGetValue(a, out var s))
            {
                return a.move_jump_offset.y - s.OriginY;
            }
            return 0f;
        }

        public static bool IsAirborne(Actor a)
        {
            if (a == null) return false;
            return _impacts.TryGetValue(a, out var s) && s.Level == ImpactLevel.Launch && s.Timer > 0f && s.Timer / s.Dur < 1f - s.HangFrac * 0.5f;
        }

        public static void Tick(float dt)
        {
            if (_impacts.Count == 0) return;
            List<Actor> dead = _deadBuffer;
            dead.Clear();
            foreach (var kv in _impacts)
            {
                Actor a = kv.Key;
                ImpactState s = kv.Value;
                if (a == null || !a.isAlive())
                {
                    dead.Add(kv.Key);
                    continue;
                }
                if (s.Wait > 0f)
                {
                    s.Wait -= Time.unscaledDeltaTime;
                    if (s.Wait > 0f) continue;
                }
                s.Timer -= dt;
                float t = s.Dur > 0f ? Mathf.Clamp01(s.Timer / s.Dur) : 0f;
                float k;
                float h = s.Level == ImpactLevel.Launch ? s.HangFrac : 0f;
                if (h <= 0f && s.Rise > 0f && t > 1f - s.Rise)
                {
                    float u = Mathf.Clamp01((1f - t) / s.Rise);
                    k = 1f - Mathf.Pow(1f - u, 2.2f);
                }
                else if (t < 1f - 2f * h)
                {
                    float u = t / Mathf.Max(0.001f, 1f - 2f * h);
                    k = 1f - Mathf.Pow(1f - u, 2.0f);
                }
                else if (t < 1f - h)
                {
                    float u = (t - (1f - 2f * h)) / Mathf.Max(0.001f, h);
                    k = 1f - 0.06f * Mathf.Sin(u * Mathf.PI);
                }
                else
                {
                    float u = (t - (1f - h)) / Mathf.Max(0.001f, h);
                    k = 1f - u * u;
                }
                float x = s.OriginX + s.PeakX * k;
                float y = s.OriginY + s.PeakY * k;
                if (s.Bounce && t >= 1f - 0.12f && h <= 0f)
                {
                    float bounce = (t - (1f - 0.12f)) / 0.12f;
                    y -= 0.05f * (1f - bounce);
                    x += s.PeakX * 0.2f * (1f - bounce);
                }
                a.move_jump_offset = new Vector2(x, y);
                if (s.Timer <= 0f)
                {
                    a.move_jump_offset = new Vector2(s.OriginX, s.OriginY);
                    dead.Add(kv.Key);
                    TriggerLand(a, s.Level);
                }
            }
            foreach (var k in dead)
            {
                _impacts.Remove(k);
                _lastHitAt.Remove(k);
            }
        }

        public static void ClearAll()
        {
            foreach (var kv in _impacts)
                if (kv.Key != null)
                    kv.Key.move_jump_offset = new Vector2(kv.Value.OriginX, kv.Value.OriginY);
            _impacts.Clear();
            _lastHitAt.Clear();
        }
    }
}
