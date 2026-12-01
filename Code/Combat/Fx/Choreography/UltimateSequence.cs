using System;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public sealed class UltimateSequence
    {
        // 不可变快照：构造时定，运行期不变。
        public Actor AnchorActor;
        public Vector2 AnchorPoint;
        public Color Color;
        public int Tier;

        private readonly PhaseTrack[] _tracks;

        // 推进器状态：游标 / 阶段年龄 / 结束标记。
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

        public bool Update(float dt)
        {
            if (_done) return false;
            if (_tracks.Length == 0) { _done = true; return false; }
            if (AnchorActor != null && !AnchorActor.isAlive()) { FinishSequence(); return false; }

            PhaseTrack track = _tracks[_cursor];
            _phaseAge += dt;

            if (_phaseAge >= track.Duration)
            {
                _cursor++;
                if (_cursor >= _tracks.Length) { FinishSequence(); return false; }
                _phaseAge = 0f;
                PlayTrackCinema(_tracks[_cursor]);
            }
            return true;
        }

        public void Start()
        {
            if (_tracks.Length == 0) { _done = true; return; }
            PlayTrackCinema(_tracks[0]);
        }

        /// <summary>
        /// 消费方：单条 track 进入时的 cinema 副作用与 OnEnter 回调。
        /// </summary>
        private void PlayTrackCinema(PhaseTrack track)
        {
            try
            {
                // cinema 副作用与 OnEnter 回调仍由本方法执行；bus 仅在执行前广播 TrackEnter，
                // 不反向接管 cinema。
                FxTimelineBus.Publish(FxTimelinePhase.TrackEnter, new FxTimelineEvent(
                    AnchorActor, null, AnchorPos(), Color, 0f, 0f,
                    default(AbilityFxPattern), null, Tier, track));

                if (track.FreezeSeconds > 0f) CombatFxCinema.Freeze(track.FreezeSeconds);
                if (track.SlowMoRate > 0f && track.SlowMoSeconds > 0f)
                    CombatFxCinema.SlowMo(track.SlowMoRate, track.SlowMoSeconds);
                if (track.DimAlpha > 0f)
                    CombatFxCinema.Dim(track.DimAlpha, Color, track.DimFade, vignette: true);

                track.OnEnter?.Invoke(AnchorPos(), Color, Tier);
            }
            catch (Exception e) { Code.Core.DSDebug.Verbose("[UltimateSeq] " + e.Message); }
        }

        /// <summary>
        /// 消费方：序列结束时的 Undim 收尾。
        /// </summary>
        private void FinishSequence()
        {
            _done = true;
            try
            {
                // 收尾广播 Finish；Undim 收尾仍由序列自身执行，bus 只做事件广播。
                FxTimelineBus.Publish(FxTimelinePhase.Finish, new FxTimelineEvent(
                    AnchorActor, null, AnchorPoint, Color, 0f, 0f,
                    default(AbilityFxPattern), null, Tier, null));
                CombatFxCinema.Undim(0.5f);
            }
            catch (Exception e) { Code.Core.DSDebug.Verbose("[UltimateSeq] " + e.Message); }
        }
    }
}
