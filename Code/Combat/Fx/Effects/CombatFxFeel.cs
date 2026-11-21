// ============================================================
// 战斗表现层·手感层（v0.59.0）
//
// 目标：让"打中"这件事有统一的瞬时反馈，而不是各招式各写一套。
//   · 白闪   —— 受击单位整只闪白（0.1s），提示"这一下打实了"
//   · 形变   —— 沿受击方向压扁 + 横向拉伸 + 后仰，0.12~0.22s 回弹
//   · 顿帧   —— 重击附带极短击停（沿用 CombatFxHitStop 的全局冷却）
//
// 实现方式与 CombatMovePose / CombatImpactPose 同源：纯表现层。
// 位移仍由那两个模块写 move_jump_offset；本层只写 current_scale /
// current_rotation，并且在 calculateVisibleActors 之前（Priority.Last）
// 盖章，保证不被原版当帧的更新覆盖。
// ============================================================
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

        /// <summary>
        /// 命中反馈入口（AbilityStatusPatch.getHit 调用）。
        /// 只演"有效命中"：伤害占比 &lt; 2% 的刮痧不闪不抖，避免群战刷屏。
        /// </summary>
        public static void OnHit(Actor pVictim, Actor pAttacker, float pDamage, float pMaxHealth)
        {
            if (pVictim == null || !pVictim.isAlive()) return;
            if (Code.Core.AnnualTickManager.IsHighSpeed) return;

            float pct = pDamage / Mathf.Max(1f, pMaxHealth);
            if (pct < 0.02f) return;
            bool heavy = pct >= 0.10f;

            HookLifecycle();

            // 白闪：同一个单位 0.09s 内只闪一次（多段伤害不频闪）
            float now = Time.unscaledTime;
            if (!_lastFlash.TryGetValue(pVictim, out float last) || now - last >= FlashCooldown)
            {
                _lastFlash[pVictim] = now;
                try { pVictim.startColorEffect(ActorColorEffect.White); }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[Feel] 白闪失败: " + e.Message); }
            }

            // 受击方向 → 后仰方向（背向攻击来向）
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

        /// <summary>绘制前盖章：把形变写到单位渲染姿态上。</summary>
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

        /// <summary>换世界/重载：把仍在形变中的单位还原。</summary>
        public static void ClearAll()
        {
            foreach (var kv in _states)
                if (kv.Key != null) Restore(kv.Key);
            _states.Clear();
            _lastFlash.Clear();
            _dead.Clear();
        }

        // ------------------------------------------------------ 内部 --

        private static void Apply(Actor pActor, State pState, float pK)
        {
            // 0 → 1 → 0 的冲击曲线：快速顶到峰值，再弹回
            float punch = Mathf.Sin(pK * Mathf.PI);
            float amp = pState.Heavy ? 1f : 0.6f;
            float squash = 1f - 0.15f * amp * punch;
            float stretch = 1f + 0.11f * amp * punch;
            float rot = pState.Lean * punch;
            // 前 18% 叠一点高频微颤，表现"吃招"的顿挫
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

    /// <summary>排在其它姿态补丁之后、真正绘制之前盖章（与御空/御剑类模组同一挂点）。</summary>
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
