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
                    CombatFxCinema.Dim(track.DimAlpha, Color, track.DimFade, vignette: true);

                track.OnEnter?.Invoke(AnchorPos(), Color, Tier);
            }
            catch (Exception e) { Code.Core.DSDebug.Verbose("[UltimateSeq] " + e.Message); }
        }

        private void Finish()
        {
            _done = true;
            try { CombatFxCinema.Undim(0.5f); }
            catch (Exception e) { Code.Core.DSDebug.Verbose("[UltimateSeq] " + e.Message); }
        }
    }
}
