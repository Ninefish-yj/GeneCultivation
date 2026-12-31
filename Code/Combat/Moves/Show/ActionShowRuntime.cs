using System.Collections.Generic;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 演出层回调宿口（纯逻辑接口；Unity 侧实现见 ActorActionShowHost）。
    /// 运行时只按时间轴调这几个钩子，不关心单位、特效池、相机怎么实现——
    /// 便于用假宿主做单测，也保证帧循环里没有任何反射调用。
    /// </summary>
    public interface IActionShowHost
    {
        /// <summary>单位 id（对象池换人后会变；变了就丢槽，绝不把演出写到新单位上）。</summary>
        long Sid { get; }
        bool Alive { get; }
        /// <summary>发出一枚残影。</summary>
        void OnGhost(ActionGhost pGhost, float pDirX, float pDirY, int pTintRgb);
        /// <summary>命中瞬间的顿帧（秒）。</summary>
        void OnHitStop(float pSeconds);
        /// <summary>命中瞬间的局部压暗脉冲（强度 / 驻留 / 淡出）。</summary>
        void OnDim(float pAlpha, float pHold, float pFadeOut);
    }

    /// <summary>一条正在播放的演出时间轴（单位 ↔ 演出单 ↔ 进度）。</summary>
    public sealed class ActionShowSlot
    {
        public IActionShowHost Host;
        public ActionClip Clip;
        public long Sid;
        public float T;
        public float DirX, DirY;
        public int GhostCursor;
        public bool HitFired;
    }

    /// <summary>
    /// 演出时间轴运行时（纯逻辑，无 Unity 依赖）：
    ///   · 每次 <see cref="Play"/> 起一条槽，<see cref="Tick"/> 按 dt 推进；
    ///   · 到点的残影按 T 升序逐个触发；命中时刻只触发一次顿帧/压暗；
    ///   · 结束、死亡、取消、对象池换人（Sid 变了）都只丢槽，不残留状态（残影/脉冲各自有界，无需还原）。
    /// 不负责姿态：姿态写回仍由 ActorPosture / PostureRuntime 管，本运行时只排时间。
    /// </summary>
    public sealed class ActionShowRuntime
    {
        /// <summary>单帧步长上限（秒），与 PostureRuntime 同口径，防卡顿帧一次跳过整条演出。</summary>
        public const float MaxStep = 0.05f;
        private const int SlotCap = 64;

        private readonly List<ActionShowSlot> _slots = new List<ActionShowSlot>(16);
        private readonly List<ActionShowSlot> _done = new List<ActionShowSlot>(16);

        public int Count { get { return _slots.Count; } }

        public ActionShowSlot SlotOf(IActionShowHost pHost)
        {
            return pHost == null ? null : Find(pHost);
        }

        public bool IsPlaying(IActionShowHost pHost)
        {
            return pHost != null && Find(pHost) != null;
        }

        /// <summary>起一条演出时间轴；同一单位上一条未走完会被新单顶替（不补发旧单剩余事件）。</summary>
        public ActionShowSlot Play(IActionShowHost pHost, ActionClip pClip, float pDirX, float pDirY)
        {
            if (pHost == null || pClip == null) return null;
            if (pHost.Sid == 0L || !pHost.Alive) return null;
            ActionShowSlot existed = Find(pHost);
            if (existed != null)
            {
                existed.Clip = pClip;
                existed.Sid = pHost.Sid;
                existed.T = 0f;
                existed.DirX = pDirX;
                existed.DirY = pDirY;
                existed.GhostCursor = 0;
                existed.HitFired = false;
                return existed;
            }
            if (_slots.Count >= SlotCap) return null;
            ActionShowSlot s = new ActionShowSlot
            {
                Host = pHost,
                Clip = pClip,
                Sid = pHost.Sid,
                T = 0f,
                DirX = pDirX,
                DirY = pDirY,
                GhostCursor = 0,
                HitFired = false,
            };
            _slots.Add(s);
            return s;
        }

        public void Cancel(IActionShowHost pHost)
        {
            if (pHost == null) return;
            ActionShowSlot s = Find(pHost);
            if (s != null) _slots.Remove(s);
        }

        public void CancelAll()
        {
            _slots.Clear();
            _done.Clear();
        }

        /// <summary>帧推进：按时间轴触发到点的残影 / 顿帧 / 压暗，并回收走完或失效的槽。</summary>
        public void Tick(float pDt)
        {
            if (_slots.Count == 0) return;
            float step = pDt;
            if (float.IsNaN(step) || step < 0f) step = 0f;
            else if (step > MaxStep) step = MaxStep;

            _done.Clear();
            for (int i = 0; i < _slots.Count; i++)
            {
                ActionShowSlot s = _slots[i];
                if (s == null || s.Host == null || s.Clip == null) { _done.Add(s); continue; }
                // 死亡 / 对象池换人：只丢槽，不再往下发事件
                if (s.Host.Sid != s.Sid || !s.Host.Alive) { _done.Add(s); continue; }

                s.T += step;

                ActionGhost[] gs = s.Clip.Ghosts;
                if (gs != null)
                {
                    while (s.GhostCursor < gs.Length && gs[s.GhostCursor].T <= s.T)
                    {
                        try { s.Host.OnGhost(gs[s.GhostCursor], s.DirX, s.DirY, s.Clip.TintRgb); }
                        catch (System.Exception e) { Code.Core.Safe.Report("ActionShow", e); }
                        s.GhostCursor++;
                    }
                }

                if (!s.HitFired && s.T >= s.Clip.HitT)
                {
                    s.HitFired = true;
                    if (s.Clip.HitStop > 0f)
                    {
                        try { s.Host.OnHitStop(s.Clip.HitStop); }
                        catch (System.Exception e) { Code.Core.Safe.Report("ActionShow", e); }
                    }
                    if (s.Clip.Dim)
                    {
                        try { s.Host.OnDim(s.Clip.DimAlpha, s.Clip.DimHold, s.Clip.DimFade); }
                        catch (System.Exception e) { Code.Core.Safe.Report("ActionShow", e); }
                    }
                }

                if (s.T >= s.Clip.Duration) _done.Add(s);
            }

            for (int i = 0; i < _done.Count; i++) _slots.Remove(_done[i]);
            _done.Clear();
        }

        private ActionShowSlot Find(IActionShowHost pHost)
        {
            for (int i = 0; i < _slots.Count; i++)
            {
                ActionShowSlot s = _slots[i];
                if (s != null && ReferenceEquals(s.Host, pHost)) return s;
            }
            return null;
        }
    }
}