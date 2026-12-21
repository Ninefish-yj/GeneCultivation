using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 真实单位（Actor）的姿态宿主适配：把 <see cref="IPostureHost"/> 落到原版渲染字段上。
    /// 只写渲染字段（move_jump_offset / target_angle / current_rotation / current_scale / show_shadow），
    /// 不碰 current_position、寻路、碰撞、血量与任何结算。
    /// </summary>
    internal sealed class ActorPostureHost : IPostureHost
    {
        public Actor Actor;
        private bool _bound;
        private bool _shadowWas;

        /// <summary>绑定到单位；首次绑定时缓存 show_shadow 原值（同一单位复用时沿用，不把姿态态当成原值）。</summary>
        public void Attach(Actor pActor)
        {
            if (!ReferenceEquals(Actor, pActor)) { Actor = pActor; _bound = false; }
            if (!_bound && pActor != null)
            {
                try { _shadowWas = pActor.show_shadow; } catch (Exception) { _shadowWas = true; }
                _bound = true;
            }
        }

        public void Detach()
        {
            Actor = null;
            _bound = false;
        }

        public long Sid
        {
            get
            {
                if (!_bound || Actor == null || Actor.data == null) return 0L;
                try { return Actor.data.id; } catch (Exception) { return 0L; }
            }
        }

        public bool Alive
        {
            get
            {
                if (!_bound || Actor == null || Actor.data == null) return false;
                try { return Actor.isAlive(); } catch (Exception) { return false; }
            }
        }

        public float Scale
        {
            get
            {
                if (Actor == null) return 1f;
                try
                {
                    float s = Actor.actor_scale;
                    return s > 0.01f ? s : 1f;
                }
                catch (Exception) { return 1f; }
            }
        }

        public bool ShadowWas { get { return _shadowWas; } }

        public void AddJump(float pDx, float pDy)
        {
            Actor.move_jump_offset = new Vector2(Actor.move_jump_offset.x + pDx, Actor.move_jump_offset.y + pDy);
        }

        public void SetRotationZ(float pDeg)
        {
            float flip = Actor.flip_angle;
            Actor.target_angle = new Vector3(0f, flip, pDeg);
            Actor.current_rotation = Actor.target_angle;
        }

        public void SetScaleXY(float pSx, float pSy)
        {
            float s = Scale;
            Actor.current_scale = new Vector3(s * pSx, s * pSy, 1f);
        }

        public void SetShadow(bool pShow)
        {
            Actor.show_shadow = pShow;
        }

        public void RestoreAll(bool pShadowWas)
        {
            float s = Scale;
            Actor.target_angle = new Vector3(0f, Actor.flip_angle, 0f);
            Actor.current_rotation = Actor.target_angle;
            Actor.current_scale = new Vector3(s, s, 1f);
            Actor.show_shadow = pShadowWas;
            Actor.dirty_current_tile = true;
        }
    }

    /// <summary>
    /// 真实单位姿态控制器门面：技术施放/演武时按招式 id 起一条姿态轨（见 <see cref="PostureTracks"/>），
    /// 每帧由 CombatFxFramePatch 调 <see cref="Tick"/> 推进；渲染前由 <see cref="ActorPosturePatch"/>
    /// 在 ActorManager.calculateVisibleActors 前缀里调 <see cref="StampBeforeRender"/> 再盖一次章
    /// （原版 updateRotations 每帧会把 target_angle.z 往 0 拉，必须在渲染读取前写回）。
    /// 结束/取消/死亡/世界重置都会 Restore；对象池换人（data.id 变了）只丢槽不复位，绝不碰新单位。
    /// </summary>
    public static class ActorPosture
    {
        private const int HostCap = 128;
        internal static readonly PostureRuntime Runtime = new PostureRuntime();
        private static readonly Dictionary<Actor, ActorPostureHost> _hosts = new Dictionary<Actor, ActorPostureHost>(32);
        private static readonly List<Actor> _stale = new List<Actor>(8);

        public static int Count { get { return Runtime.Count; } }

        /// <summary>按技巧 id（tq_*）起姿态轨。</summary>
        public static bool Play(Actor pActor, string pTechniqueId, Vector2 pDir)
        {
            PostureTrack track;
            if (!PostureTracks.TryGet(pTechniqueId, out track)
                && !PostureTracks.TryGetExtra(pTechniqueId, out track)) return false;
            return Play(pActor, track, pDir);
        }

        /// <summary>
        /// 按技巧 id 起姿态轨；专属轨/额外轨都没命中时，退到按招式类型（Melee/Ranged/Hex/Field/Boon/Summon/Mobility）
        /// 的通用兜底姿态，保证任何技巧施放时施法者本体都有蓄势—发力—收势动作（不再"人不动、特效自己出"）。
        /// </summary>
        public static bool PlayKind(Actor pActor, string pTechniqueId, string pKind, Vector2 pDir)
        {
            if (Play(pActor, pTechniqueId, pDir)) return true;
            PostureTrack auto;
            if (!PostureTracks.TryGetAuto(pKind, out auto)) return false;
            return Play(pActor, auto, pDir);
        }

        /// <summary>按姿态轨起姿态（同单位上一条未收完会先复位再起新的）。</summary>
        public static bool Play(Actor pActor, PostureTrack pTrack, Vector2 pDir)
        {
            if (pActor == null || pTrack == null) return false;
            bool alive;
            try { alive = pActor.isAlive(); } catch (Exception) { alive = false; }
            if (!alive) return false;
            if (_hosts.Count >= HostCap && !_hosts.ContainsKey(pActor)) PruneHosts(true);

            ActorPostureHost host;
            if (!_hosts.TryGetValue(pActor, out host) || host == null)
            {
                host = new ActorPostureHost();
                _hosts[pActor] = host;
            }
            host.Attach(pActor);
            return Runtime.Play(host, pTrack, pDir.x, pDir.y) != null;
        }

        public static bool IsPlaying(Actor pActor)
        {
            if (pActor == null) return false;
            ActorPostureHost host;
            return _hosts.TryGetValue(pActor, out host) && host != null && Runtime.IsPlaying(host);
        }

        /// <summary>取消某单位的姿态轨并复位（池化换人时不碰新单位）。</summary>
        public static void Cancel(Actor pActor)
        {
            if (pActor == null) return;
            ActorPostureHost host;
            if (!_hosts.TryGetValue(pActor, out host) || host == null) return;
            Code.Core.Safe.Run("ActorPosture", () => { Runtime.Cancel(host); });
            _hosts.Remove(pActor);
        }

        /// <summary>清场（世界重置等）：全部复位后清空，宿主表一并释放。</summary>
        public static void CancelAll()
        {
            try { Runtime.CancelAll(); } catch (Exception e) { Code.Core.Safe.Report("ActorPosture", e); }
            foreach (KeyValuePair<Actor, ActorPostureHost> kv in _hosts)
            {
                if (kv.Value != null) kv.Value.Detach();
            }
            _hosts.Clear();
            _stale.Clear();
        }

        /// <summary>帧推进：由 CombatFxFramePatch 慢速档每帧调用。</summary>
        public static void Tick(float pDt)
        {
            if (Runtime.Count == 0) return;
            Code.Core.Safe.Run("ActorPosture", () => { Runtime.Tick(pDt); });
            PruneHosts(false);
        }

        /// <summary>渲染前盖章：不推进时间，只把当前时刻姿态重写到原版渲染字段（calculateVisibleActors 前缀）。</summary>
        public static void StampBeforeRender()
        {
            if (Runtime.Count == 0) return;
            Code.Core.Safe.Run("ActorPosture", () => { Runtime.ApplyNow(); });
        }

        private static void PruneHosts(bool pForce)
        {
            bool any = false;
            foreach (KeyValuePair<Actor, ActorPostureHost> kv in _hosts)
            {
                if (kv.Key == null || kv.Value == null || !Runtime.IsPlaying(kv.Value)) { any = true; break; }
            }
            if (!any) return;
            _stale.Clear();
            foreach (KeyValuePair<Actor, ActorPostureHost> kv in _hosts)
            {
                if (kv.Key == null || kv.Value == null || !Runtime.IsPlaying(kv.Value)) _stale.Add(kv.Key);
            }
            for (int i = 0; i < _stale.Count; i++)
            {
                ActorPostureHost h;
                if (_stale[i] != null && _hosts.TryGetValue(_stale[i], out h) && h != null) h.Detach();
                _hosts.Remove(_stale[i]);
            }
            _stale.Clear();
        }
    }

    /// <summary>
    /// 渲染前写回钩子：原版 calculateVisibleActors 里并行段逐单位读 current_scale / updateRotation() / updatePos()，
    /// 在此之前把姿态再盖一次，保证本帧读到的是姿态值而不是被 updateRotations 拉回 0 的旧值。
    /// </summary>
    [HarmonyPatch(typeof(ActorManager), nameof(ActorManager.calculateVisibleActors))]
    public static class ActorPosturePatch
    {
        [HarmonyPrefix]
        private static void BeforeCalculateVisibleActors()
        {
            try
            {
                if (World.world == null) return;
                ActorPosture.StampBeforeRender();
            }
            catch (Exception e) { Code.Core.Safe.Report("ActorPosture", e); }
        }
    }
}