using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using Code.Combat.Moves;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 命中 / 落地统一挤压拉伸（squash & stretch）包络。
    /// 命中与落地两类包络共用同一状态登记、逐帧推进、还原复位与生命周期清理通道，
    /// 各自只在入口参数与 Apply 形变曲线处分化。
    /// </summary>
    public static class CombatFxFeel
    {
        private enum EnvelopeKind
        {
            Hit,
            Land
        }

        private sealed class State
        {
            public float StartAt;
            public float Dur;
            public EnvelopeKind Kind;

            // 命中专用：受击倾侧角（度）、重伤档与振幅系数（1 = 基准）
            public float Lean;
            public bool Heavy;
            public float Amp = 1f;

            // 落地专用：y 压扁幅度 / x 拉伸幅度
            public float LandSquash;
            public float LandStretch;
        }

        private static readonly Dictionary<Actor, State> _states = new Dictionary<Actor, State>(32);
        private static readonly Dictionary<Actor, float> _lastFlash = new Dictionary<Actor, float>(32);
        private static readonly List<Actor> _dead = new List<Actor>(8);
        private static bool _lifecycleHooked;

        private const float FlashCooldown = 0.09f;

        // 命中包络参数（既有数值保持不变，视觉零回归）
        private const float HitDurHeavy = 0.22f;
        private const float HitDurLight = 0.13f;
        private const float HitSquashAmp = 0.15f;
        private const float HitStretchAmp = 0.11f;
        private const float HitLeanHeavy = 16f;
        private const float HitLeanLight = 8f;

        // 落地包络参数：时长明显短于命中包络（命中 0.13 / 0.22s），按强度在区间内插值
        private const float LandDurMin = 0.06f;
        private const float LandDurMax = 0.12f;
        private const float LandSquashMin = 0.10f;
        private const float LandSquashMax = 0.22f;
        private const float LandStretchMin = 0.04f;
        private const float LandStretchMax = 0.08f;

        public static void OnHit(Actor pVictim, Actor pAttacker, float pDamage, float pMaxHealth)
        {
            if (!IsApplicable(pVictim)) return;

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
            float lean = (dir.x >= 0f ? 1f : -1f) * (heavy ? HitLeanHeavy : HitLeanLight);

            _states[pVictim] = new State
            {
                StartAt = now,
                Dur = heavy ? HitDurHeavy : HitDurLight,
                Kind = EnvelopeKind.Hit,
                Lean = lean,
                Heavy = heavy,
                Amp = heavy ? 1f : 0.6f
            };

            if (heavy)
                CombatFxHitStop.Request(pVictim.current_position, 0.06f);
        }

        /// <summary>
        /// 姿态层（弹飞 / 击退 / 慌乱）触发的命中包络：不挂白闪与顿帧（伤害帧 OnHit 已负责），
        /// 只按冲击等级给挤压拉伸与倾侧。供 CombatImpactPose 在 Force / 连段起手时转发，
        /// 保证姿态与包络同帧落地，不依赖伤害帧 Reaction 是否命中守卫。
        /// 振幅分级：Launch = 重伤档基准；Stagger = 0.8；Fluster = 0.45。
        /// </summary>
        public static void OnImpact(Actor pVictim, Vector2 pAwayDir, ImpactLevel pLevel)
        {
            if (!IsApplicable(pVictim)) return;

            HookLifecycle();

            bool heavy;
            float amp;
            switch (pLevel)
            {
                case ImpactLevel.Launch: heavy = true; amp = 1f; break;
                case ImpactLevel.Stagger: heavy = false; amp = 0.8f; break;
                default: heavy = false; amp = 0.45f; break;
            }

            Vector2 dir = pAwayDir;
            if (dir.sqrMagnitude < 0.0001f) dir = new Vector2(1f, 0f);
            dir.Normalize();
            float lean = (dir.x >= 0f ? 1f : -1f) * (heavy ? HitLeanHeavy : HitLeanLight);

            float now = Time.unscaledTime;
            _states[pVictim] = new State
            {
                StartAt = now,
                Dur = heavy ? HitDurHeavy : HitDurLight,
                Kind = EnvelopeKind.Hit,
                Lean = lean,
                Heavy = heavy,
                Amp = amp
            };
        }

        /// <summary>
        /// 落地（受击浮空 / 击退终结）包络：接触瞬间纵向压扁、横向轻微拉伸，随后回弹复位。
        /// intensity ∈ [0,1]，按冲击等级映射；强度越高压得越扁、回弹越久。
        /// </summary>
        public static void OnLand(Actor actor, float intensity)
        {
            if (!IsApplicable(actor)) return;

            HookLifecycle();

            intensity = Mathf.Clamp01(intensity);
            float now = Time.unscaledTime;
            _states[actor] = new State
            {
                StartAt = now,
                Dur = Mathf.Lerp(LandDurMin, LandDurMax, intensity),
                Kind = EnvelopeKind.Land,
                LandSquash = Mathf.Lerp(LandSquashMin, LandSquashMax, intensity),
                LandStretch = Mathf.Lerp(LandStretchMin, LandStretchMax, intensity)
            };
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

        private static bool IsApplicable(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return false;
            if (Code.Core.AnnualTickManager.IsHighSpeed) return false;
            return true;
        }

        private static void Apply(Actor pActor, State pState, float pK)
        {
            switch (pState.Kind)
            {
                case EnvelopeKind.Hit:
                    ApplyHit(pActor, pState, pK);
                    break;
                default:
                    ApplyLand(pActor, pState, pK);
                    break;
            }
        }

        private static void ApplyHit(Actor pActor, State pState, float pK)
        {
            float punch = Mathf.Sin(pK * Mathf.PI);
            float amp = pState.Amp > 0f ? pState.Amp : (pState.Heavy ? 1f : 0.6f);
            float squash = 1f - HitSquashAmp * amp * punch;
            float stretch = 1f + HitStretchAmp * amp * punch;
            float rot = pState.Lean * punch;
            if (pK < 0.18f)
                rot += Mathf.Sign(pState.Lean) * Mathf.Sin(pK * 90f) * 2.4f * amp;

            float scale = ReadBaseScale(pActor);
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

        private static void ApplyLand(Actor pActor, State pState, float pK)
        {
            // 接触瞬间变形最大，随后缓出回弹复位
            float punch = Mathf.Pow(1f - pK, 1.6f);
            float squash = 1f - pState.LandSquash * punch;
            float stretch = 1f + pState.LandStretch * punch;

            float scale = ReadBaseScale(pActor);
            try { pActor.current_scale = new Vector3(scale * stretch, scale * squash, 1f); }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[Feel] 写缩放失败: " + e.Message); }
            // 落地包络不带倾侧，逐帧把旋转 z 复位，避免残留上一段命中包络的 lean
            try
            {
                Vector3 r = pActor.current_rotation;
                r.z = 0f;
                pActor.current_rotation = r;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[Feel] 写旋转失败: " + e.Message); }
        }

        private static float ReadBaseScale(Actor pActor)
        {
            float scale = 1f;
            try { scale = pActor.actor_scale; } catch { }
            return scale;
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
