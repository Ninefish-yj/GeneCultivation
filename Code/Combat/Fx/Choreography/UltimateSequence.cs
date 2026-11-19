// ============================================================
// 文件: Code/Combat/Fx/Choreography/UltimateSequence.cs
// 归属: CombatFx（大招相位时间轴）
// 职责: 一条完整大招时间轴——按相位队列顺序推进状态机，进入相位时挂载
//       电影化指令与演出回调，相位计时结束自动切下一段；全部播完即收束暗幕。
// 说明: 自身不直接画图元，图元/粒子由 OnEnter 回调调用既有特效族完成；
//       电影化指令复用 CombatFxCinema，不另造冻结/慢镜/暗幕实现。
// ============================================================
using System;
using UnityEngine;

namespace Code.Combat.Fx
{
    public sealed class UltimateSequence
    {
        public Actor AnchorActor;
        public Vector2 AnchorPoint;
        public Color Color;
        public int Tier;

        private readonly PhaseTrack[] _tracks;
        private int _cursor;
        private float _phaseAge;
        private bool _done;

        public bool Done => _done;
        public UltimatePhase CurrentPhase => _cursor < _tracks.Length ? _tracks[_cursor].Phase : UltimatePhase.Release;

        public UltimateSequence(Actor actor, Vector2 point, Color color, int tier, PhaseTrack[] tracks)
        {
            AnchorActor = actor;
            AnchorPoint = point;
            Color = color;
            Tier = tier;
            _tracks = tracks ?? Array.Empty<PhaseTrack>();
        }

        public Vector2 AnchorPos()
        {
            if (AnchorActor != null && AnchorActor.isAlive()) return AnchorActor.current_position;
            return AnchorPoint;
        }

        /// <summary>每帧推进；返回 false 表示该移出注册表。</summary>
        public bool Update(float dt)
        {
            if (_done) return false;
            if (_tracks.Length == 0) { _done = true; return false; }
            if (AnchorActor != null && !AnchorActor.isAlive()) { Finish(); return false; }

            PhaseTrack track = _tracks[_cursor];
            _phaseAge += dt;

            if (_phaseAge >= track.Duration)
            {
                _cursor++;
                if (_cursor >= _tracks.Length) { Finish(); return false; }
                _phaseAge = 0f;
                EnterTrack(_tracks[_cursor]);
            }
            return true;
        }

        /// <summary>序列开始：进入第一轨。</summary>
        public void Start()
        {
            if (_tracks.Length == 0) { _done = true; return; }
            EnterTrack(_tracks[0]);
        }

        private void EnterTrack(PhaseTrack track)
        {
            try
            {
                if (track.FreezeSeconds > 0f) CombatFxCinema.Freeze(track.FreezeSeconds);
                if (track.SlowMoRate > 0f && track.SlowMoSeconds > 0f)
                    CombatFxCinema.SlowMo(track.SlowMoRate, track.SlowMoSeconds);
                if (track.DimAlpha > 0f)
                    CombatFxCinema.Dim(track.DimAlpha, Color, track.DimFade);

                track.OnEnter?.Invoke(AnchorPos(), Color, Tier);
            }
            catch (Exception e) { Code.Core.DSDebug.Verbose("[UltimateSeq] " + e.Message); }
        }

        private void Finish()
        {
            _done = true;
            // 收束：褪去暗幕；残留粒子由对应特效族 / 粒子场自行淡出。
            try { CombatFxCinema.Undim(0.5f); }
            catch (Exception e) { Code.Core.DSDebug.Verbose("[UltimateSeq] " + e.Message); }
        }
    }
}
