using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class CombatFxFeel
    {
        private sealed class State
        {
            public float StartAt;
            public float Dur;
            public float Lean;
            public bool Heavy;
        }

        private static readonly Dictionary<Actor, State> _states = new Dictionary<Actor, State>(32);
        private static readonly Dictionary<Actor, float> _lastFlash = new Dictionary<Actor, float>(32);
        private static readonly List<Actor> _dead = new List<Actor>(8);
        private static bool _lifecycleHooked;
        private const float FlashCooldown = 0.09f;

        public static void OnHit(Actor pVictim, Actor pAttacker, float pDamage, float pMaxHealth)
        {
            if (pVictim == null || !pVictim.isAlive()) return;
            if (Code.Core.AnnualTickManager.IsHighSpeed) return;

            float pct = pDamage / Mathf.Max(1f, pMaxHealth);
            if (pct < 0.02f) return;
            bool heavy = pct >= 0.10f;

            HookLifecycle();

            float now = Time.unscaledTime;
            if (!_lastFlash.TryGetValue(pVictim, out float last) || now - last >= FlashCooldown)
            {
                _lastFlash[pVictim] = now;
                try { pVictim.startColorEffect(ActorColorEffect.White); }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[Feel] 白闪失败: " + e.Message); }
            }

            Vector2 dir = pAttacker != null
                ? pVictim.current_position - pAttacker.current_position
                : new Vector2(1f, 0f);
            if (dir.sqrMagnitude < 0.0001f) dir = new Vector2(1f, 0f);
            float lean = (dir.x >= 0f ? 1f : -1f) * (heavy ? 16f : 8f);

            _states[pVictim] = new State
            {
                StartAt = now,
                Dur = heavy ? 0.22f : 0.13f,
                Lean = lean,
                Heavy = heavy
            };

            if (heavy)
                CombatFxHitStop.Request(pVictim.current_position, 0.06f);
        }

        public static void StampBeforeRender()
        {
            if (_states.Count == 0) return;
            float now = Time.unscaledTime;
            foreach (var kv in _states)
            {
                Actor actor = kv.Key;
                if (actor == null || !actor.isAlive())
                {
                    _dead.Add(kv.Key);
                    continue;
                }

                State s = kv.Value;
                float k = s.Dur > 0f ? (now - s.StartAt) / s.Dur : 1f;
                if (k >= 1f)
                {
                    Restore(actor);
                    _dead.Add(kv.Key);
                    continue;
                }

                Apply(actor, s, Mathf.Clamp01(k));
            }

            if (_dead.Count == 0) return;
            for (int i = 0; i < _dead.Count; i++)
            {
                _states.Remove(_dead[i]);
                _lastFlash.Remove(_dead[i]);
            }
            _dead.Clear();
        }

        public static void ClearAll()
        {
            foreach (var kv in _states)
                if (kv.Key != null) Restore(kv.Key);
            _states.Clear();
            _lastFlash.Clear();
            _dead.Clear();
        }


        private static void Apply(Actor pActor, State pState, float pK)
        {
            float punch = Mathf.Sin(pK * Mathf.PI);
            float amp = pState.Heavy ? 1f : 0.6f;
            float squash = 1f - 0.15f * amp * punch;
            float stretch = 1f + 0.11f * amp * punch;
            float rot = pState.Lean * punch;
            if (pK < 0.18f)
                rot += Mathf.Sign(pState.Lean) * Mathf.Sin(pK * 90f) * 2.4f * amp;

            float scale = 1f;
            try { scale = pActor.actor_scale; } catch { }
            try { pActor.current_scale = new Vector3(scale * stretch, scale * squash, 1f); }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[Feel] 写缩放失败: " + e.Message); }
            try
            {
                Vector3 r = pActor.current_rotation;
                r.z = rot;
                pActor.current_rotation = r;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[Feel] 写旋转失败: " + e.Message); }
        }

        private static void Restore(Actor pActor)
        {
            if (pActor == null) return;
            try
            {
                float scale = pActor.actor_scale;
                pActor.current_scale = new Vector3(scale, scale, 1f);
                Vector3 r = pActor.current_rotation;
                r.z = 0f;
                pActor.current_rotation = r;
            }
            catch { }
        }

        private static void HookLifecycle()
        {
            if (_lifecycleHooked) return;
            _lifecycleHooked = true;
            try { Code.Core.LifecycleRegistry.RegisterWorldLoaded("combat_fx_feel.clear", ClearAll); }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[Feel] 生命周期注册失败: " + e.Message); }
        }
    }

    [HarmonyPatch(typeof(ActorManager), "calculateVisibleActors")]
    public static class CombatFxFeelRenderPatch
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.Last)]
        public static void Prefix()
        {
            try { CombatFxFeel.StampBeforeRender(); }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[Feel] 盖章失败: " + e.Message); }
        }
    }
}
