using System.Collections.Generic;
using UnityEngine;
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
        // 本状态已经写进 move_jump_offset 的增量（增量式写入：不覆盖别人的偏移，收尾时按这个值拿回来）。
        public float AppliedX;
        public float AppliedY;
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

        private static float BodyScale(Actor a)
        {
            if (a == null || a.asset == null) return 1f;
            return Mathf.Max(0.3f, (float)a.asset.actor_size / 13f);
        }


        /// <summary>
        /// 受击姿态入口：按「伤害/最大血比例 + 阶位差」定级（轻颤/后仰/击飞）并做位移姿态。
        /// 返回本次实际生效的等级（None = 没放姿态/被 0.07s 去抖挡住），供 <see cref="CombatHitFeedback"/> 续接顿帧/震屏。
        /// </summary>
        public static ImpactLevel OnHit(Actor victim, Actor attacker, float damage, float maxHp)
        {
            if (victim == null || !victim.isAlive()) return ImpactLevel.None;
            int atk = attacker != null ? Code.Data.CultivationData.GetRealmTier(attacker) : 0;
            int def = Code.Data.CultivationData.GetRealmTier(victim);
            float hpPct = damage / Mathf.Max(1f, maxHp);
            int diff = atk - def;

            ImpactLevel level;
            if (hpPct >= 0.25f || diff >= 3) level = ImpactLevel.Launch;
            else if (hpPct >= 0.06f || diff >= 1) level = ImpactLevel.Stagger;
            else if (hpPct >= 0.012f) level = ImpactLevel.Fluster;
            else return ImpactLevel.None;

            if (level == ImpactLevel.Launch && diff < 3)
            {
                if (def >= atk + 2) level = ImpactLevel.Stagger;
                else if (def >= atk + 1 && UnityEngine.Random.value < 0.5f) level = ImpactLevel.Stagger;
            }

            float now = Time.unscaledTime;
            if (_lastHitAt.TryGetValue(victim, out float lastHit) && now - lastHit < HitDebounce) return ImpactLevel.None;
            _lastHitAt[victim] = now;

            // 受击方向：从攻击者指向受害者，即往远离攻击者的一侧飞。
            Vector2 away = attacker != null && victim != null
                ? (victim.current_position - attacker.current_position)
                : new Vector2(1f, 0f);
            if (away.sqrMagnitude < 0.0001f) away = new Vector2(1f, 0f);
            away.Normalize();

            if (level >= ImpactLevel.Stagger && IsAirborne(victim) && _impacts.TryGetValue(victim, out var cur) && cur.Level == ImpactLevel.Launch)
            {
                if (cur.AirChain < 2)
                {
                    ApplyAirChain(victim, away, cur.AirChain + 1);
                    return ImpactLevel.Launch;
                }
            }
            Apply(victim, away, level);
            return level;
        }

        private static void ApplyAirChain(Actor a, Vector2 awayDir, int chain)
        {
            if (_impacts.ContainsKey(a)) Restore(a);
            float scale = BodyScale(a);
            ImpactState s = new ImpactState();
            s.Level = ImpactLevel.Launch;
            s.PeakX = awayDir.x * (0.35f + 0.12f * chain) * scale;
            s.PeakY = 0.58f * scale;
            s.Dur = 0.5f + 0.08f * chain;
            s.HangFrac = 0.32f;
            s.Bounce = true;
            s.AirChain = chain;
            s.Timer = s.Dur;
            s.AppliedX = s.PeakX;
            s.AppliedY = s.PeakY;
            _impacts[a] = s;
            Code.Core.Safe.Run("CombatImpactPose", () => { a.move_jump_offset = new Vector2(a.move_jump_offset.x + s.AppliedX, a.move_jump_offset.y + s.AppliedY); });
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
            if (_impacts.ContainsKey(a)) Restore(a);
            float scale = BodyScale(a);
            ImpactState s = new ImpactState();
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
            if (_impacts.TryGetValue(a, out var old) && old != null)
            {
                Code.Core.Safe.Run("CombatImpactPose", () => { a.move_jump_offset = new Vector2(a.move_jump_offset.x - old.AppliedX, a.move_jump_offset.y - old.AppliedY); });
            }
            _impacts.Remove(a);
        }

        public static float AirOffsetY(Actor a)
        {
            if (a == null) return 0f;
            if (_impacts.TryGetValue(a, out var s)) return s.AppliedY;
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
                float x = s.PeakX * k;
                float y = s.PeakY * k;
                if (s.Bounce && t >= 1f - 0.12f && h <= 0f)
                {
                    float bounce = (t - (1f - 0.12f)) / 0.12f;
                    y -= 0.05f * (1f - bounce);
                    x += s.PeakX * 0.2f * (1f - bounce);
                }
                // 增量写：只把「这次要写的量 - 上次写过的量」补进偏移，别的系统写的偏移原样保留。
                float dx = x - s.AppliedX;
                float dy = y - s.AppliedY;
                if (dx != 0f || dy != 0f)
                {
                    Code.Core.Safe.Run("CombatImpactPose", () => { a.move_jump_offset = new Vector2(a.move_jump_offset.x + dx, a.move_jump_offset.y + dy); });
                    s.AppliedX = x;
                    s.AppliedY = y;
                }
                if (s.Timer <= 0f)
                {
                    Code.Core.Safe.Run("CombatImpactPose", () => { a.move_jump_offset = new Vector2(a.move_jump_offset.x - s.AppliedX, a.move_jump_offset.y - s.AppliedY); });
                    dead.Add(kv.Key);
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
            {
                if (kv.Key == null || kv.Value == null) continue;
                try
                {
                    kv.Key.move_jump_offset = new Vector2(kv.Key.move_jump_offset.x - kv.Value.AppliedX, kv.Key.move_jump_offset.y - kv.Value.AppliedY);
                }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("CombatImpactPose", __safeEx); }
            }
            _impacts.Clear();
            _lastHitAt.Clear();
        }
    }
}