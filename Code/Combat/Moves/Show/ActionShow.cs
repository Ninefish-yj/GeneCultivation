using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Combat.Fx;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 动作演出层（Unity 侧门面）：把 <see cref="ActionClip"/> 的时间轴接到真实单位。
    ///   · 残影：只读复制单位「当前这一帧的渲染贴图」，经既有效果池（CombatFxCore）画成染色半透明剪影，
    ///     贴地放在身后；不新增任何贴图/帧资产，不改单位自己的贴图，不动渲染管线；
    ///   · 顿帧：命中时刻调 <see cref="Code.Combat.Fx.CombatHitStop.ActionFreeze"/>（复用既有快门与门槛）；
    ///   · 局部压暗：命中时刻调 <see cref="Code.Combat.Fx.CombatFxCinema.DimPulse"/>（径向暗角，压暗边缘、主体保持原亮，
    ///     不做任何整帧闪白/闪黑/反色/亮度跳变）；
    ///   · 姿态（前倾/挤压拉伸/前探）不在这里写：仍由 ActorPosture / PostureTracks 负责。
    /// 由 TechniqueCaster 在起姿态轨的同一处调用 <see cref="Play(Actor, string, Vector2)"/>，
    /// 由 CombatFxFramePatch 每帧调 <see cref="Tick"/>，世界清空时调 <see cref="CancelAll"/>。
    /// </summary>
    public static class ActionShow
    {
        private const int HostCap = 64;
        internal static readonly ActionShowRuntime Runtime = new ActionShowRuntime();
        private static readonly Dictionary<Actor, ActorActionShowHost> _hosts = new Dictionary<Actor, ActorActionShowHost>(32);
        private static readonly List<Actor> _stale = new List<Actor>(8);

        public static int Count { get { return Runtime.Count; } }

        /// <summary>按技巧 id 起演出时间轴；没登记演出单的技巧直接返回 false（只走姿态轨，行为不变）。</summary>
        public static bool Play(Actor pActor, string pTechniqueId, Vector2 pDir)
        {
            ActionClip clip;
            if (!ActionClips.TryGet(pTechniqueId, out clip)) return false;
            return Play(pActor, clip, pDir);
        }

        public static bool Play(Actor pActor, ActionClip pClip, Vector2 pDir)
        {
            if (pActor == null || pClip == null) return false;
            bool alive;
            try { alive = pActor.isAlive(); } catch (Exception) { alive = false; }
            if (!alive) return false;

            float dx = pDir.x, dy = pDir.y;
            float len = Mathf.Sqrt(dx * dx + dy * dy);
            if (len < 0.0001f) { dx = 1f; dy = 0f; }
            else { dx /= len; dy /= len; }

            if (_hosts.Count >= HostCap && !_hosts.ContainsKey(pActor)) PruneHosts(false);

            ActorActionShowHost host;
            if (!_hosts.TryGetValue(pActor, out host) || host == null)
            {
                host = new ActorActionShowHost();
                _hosts[pActor] = host;
            }
            host.Attach(pActor);
            try { return Runtime.Play(host, pClip, dx, dy) != null; }
            catch (Exception e) { Code.Core.Safe.Report("ActionShow", e); return false; }
        }

        public static bool IsPlaying(Actor pActor)
        {
            if (pActor == null) return false;
            ActorActionShowHost host;
            return _hosts.TryGetValue(pActor, out host) && host != null && Runtime.IsPlaying(host);
        }

        /// <summary>取消某单位的演出时间轴（池化换人时不碰新单位；残影/脉冲各自有界，无需还原）。</summary>
        public static void Cancel(Actor pActor)
        {
            if (pActor == null) return;
            ActorActionShowHost host;
            if (!_hosts.TryGetValue(pActor, out host) || host == null) return;
            Code.Core.Safe.Run("ActionShow", () => { Runtime.Cancel(host); });
            _hosts.Remove(pActor);
        }

        /// <summary>清场（世界重置等）：只清时间轴与宿主表，不碰任何世界的既有状态。</summary>
        public static void CancelAll()
        {
            try { Runtime.CancelAll(); } catch (Exception e) { Code.Core.Safe.Report("ActionShow", e); }
            _hosts.Clear();
            _stale.Clear();
        }

        /// <summary>帧推进：由 CombatFxFramePatch 慢速档每帧调用（dt 与 ActorPosture.Tick 同源）。</summary>
        public static void Tick(float pDt)
        {
            if (Runtime.Count == 0) return;
            Code.Core.Safe.Run("ActionShow", () => { Runtime.Tick(pDt); });
            if (_hosts.Count > 0) PruneHosts(false);
        }

        private static void PruneHosts(bool pForce)
        {
            bool any = false;
            foreach (KeyValuePair<Actor, ActorActionShowHost> kv in _hosts)
            {
                if (kv.Key == null || kv.Value == null || !Runtime.IsPlaying(kv.Value)) { any = true; break; }
            }
            if (!any) return;
            _stale.Clear();
            foreach (KeyValuePair<Actor, ActorActionShowHost> kv in _hosts)
            {
                if (kv.Key == null || kv.Value == null || !Runtime.IsPlaying(kv.Value)) _stale.Add(kv.Key);
            }
            for (int i = 0; i < _stale.Count; i++)
            {
                ActorActionShowHost h;
                if (_stale[i] != null && _hosts.TryGetValue(_stale[i], out h) && h != null) h.Attach(null);
                _hosts.Remove(_stale[i]);
            }
            _stale.Clear();
        }
    }

    /// <summary>
    /// 演出层回调的真实宿主：把时间轴事件翻成既有效果池/快门/压暗调用。
    /// 只读单位字段（current_position / move_jump_offset / position_height / current_scale /
    /// current_rotation / flip / visible_units + render_data 里的当前贴图），不写任何原版字段。
    /// </summary>
    internal sealed class ActorActionShowHost : IActionShowHost
    {
        public Actor Actor;

        public void Attach(Actor pActor)
        {
            if (!ReferenceEquals(Actor, pActor)) Actor = pActor;
        }

        public long Sid
        {
            get
            {
                if (Actor == null || Actor.data == null) return 0L;
                try { return Actor.data.id; } catch (Exception) { return 0L; }
            }
        }

        public bool Alive
        {
            get
            {
                if (Actor == null || Actor.data == null) return false;
                try { return Actor.isAlive(); } catch (Exception) { return false; }
            }
        }

        public void OnGhost(ActionGhost pGhost, float pDirX, float pDirY, int pTintRgb)
        {
            Actor a = Actor;
            if (a == null) return;
            Sprite spr = ActionSprite.Read(a);
            if (spr == null) return;

            Vector2 basePos = FxAnchors.Of(a, a.current_position);
            Vector2 pos = new Vector2(basePos.x - pDirX * pGhost.Back, basePos.y - pDirY * pGhost.Back + pGhost.Up);

            // 尺寸口径对齐「本体当前渲染尺寸」：宽 = sprite 世界宽 × 当前缩放 × 残影缩放；
            // 既有效果池的世界宽 = texW/ppu × Px×100×size（size=1），反解 Px。
            float sx = 1f, sy = 1f;
            try { Vector3 cs = a.current_scale; sx = cs.x; sy = cs.y; } catch (Exception) { }
            float texW = Mathf.Max(1f, spr.rect.width);
            float ppu = Mathf.Max(1f, spr.pixelsPerUnit);
            float w = Mathf.Max(0.02f, spr.bounds.size.x * Mathf.Abs(sx) * pGhost.Scale);
            float h = Mathf.Max(0.02f, spr.bounds.size.y * Mathf.Abs(sy) * pGhost.Scale);
            float px = w * ppu / (texW * 100f);

            CombatFxParticle p = CombatFxCore.Spawn(spr, pos, px, Mathf.Max(0.05f, pGhost.Life), FxLayer.Behind, 0);
            if (p == null) return;
            p.YRatio = Mathf.Clamp(h / w, 0.25f, 4f);
            Color tint = RgbOf(pTintRgb);
            // 起手不透明度 → 单调淡出到 0（之间只有平滑插值，没有任何逐帧跳变）
            p.Color(new Color(tint.r, tint.g, tint.b, Mathf.Clamp01(pGhost.Alpha)),
                    new Color(tint.r, tint.g, tint.b, 0f));
            p.BlendMode = FxBlend.Normal;
            try
            {
                p.R.flipX = a.flip;
                float rot = 0f;
                try { rot = a.current_rotation.z; } catch (Exception) { }
                p.Rot = rot;
            }
            catch (Exception) { }
        }

        public void OnHitStop(float pSeconds)
        {
            Actor a = Actor;
            if (a == null || pSeconds <= 0f) return;
            Vector2 at = FxAnchors.Of(a, a.current_position);
            CombatHitStop.ActionFreeze(at, pSeconds);
        }

        public void OnDim(float pAlpha, float pHold, float pFadeOut)
        {
            CombatFxCinema.DimPulse(Mathf.Clamp01(pAlpha), Color.black, 0.05f,
                Mathf.Max(0f, pHold), Mathf.Max(0.01f, pFadeOut));
        }

        private static Color RgbOf(int pRgb)
        {
            return new Color(
                ((pRgb >> 16) & 0xFF) / 255f,
                ((pRgb >> 8) & 0xFF) / 255f,
                (pRgb & 0xFF) / 255f,
                1f);
        }
    }

    /// <summary>
    /// 读取单位「当下这一帧」的渲染贴图（只读，不改单位、不改贴图）：
    ///   优先取原版本帧已算好的可见单位彩色贴图（visible_units[i] ↔ render_data.main_sprite_colored[i]）；
    ///   不在可见表里（屏外）时回退到公开的 calculateMainSprite()（当前帧主贴图）。
    /// 只在残影触发的那几帧查一次（每发影 O(可见单位数) 线性扫），不在每帧渲染路径里查。
    /// </summary>
    internal static class ActionSprite
    {
        public static Sprite Read(Actor pActor)
        {
            if (pActor == null) return null;
            try
            {
                ActorManager mgr = World.world != null ? World.world.units : null;
                if (mgr != null)
                {
                    ActorVisibleDataArray vis = mgr.visible_units;
                    ActorRenderData rd = mgr.render_data;
                    if (vis != null && rd != null && vis.array != null && rd.main_sprite_colored != null)
                    {
                        int n = vis.count;
                        if (n > vis.array.Length) n = vis.array.Length;
                        if (n > rd.main_sprite_colored.Length) n = rd.main_sprite_colored.Length;
                        for (int i = 0; i < n; i++)
                        {
                            if (!ReferenceEquals(vis.array[i], pActor)) continue;
                            Sprite s = rd.main_sprite_colored[i];
                            if (s != null) return s;
                            break;
                        }
                    }
                }
                return pActor.calculateMainSprite();
            }
            catch (Exception e) { Code.Core.Safe.Report("ActionShow", e); return null; }
        }
    }
}