
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Moves
{
    public enum MoveTempo
    {
        Free = 0,
        Wind = 1,
        Act = 2,
        Follow = 3,
        Impact = 4,
        Recover = 5
    }

    public struct MoveCue
    {
        public float Delay;
        public MoveTempo Tempo;
        public Action Do;

        public MoveCue(float delay, MoveTempo tempo, Action action)
        {
            Delay = Mathf.Max(0f, delay);
            Tempo = tempo;
            Do = action;
        }
    }

    public static class MoveScript
    {
        private sealed class Track
        {
            public Actor By;
            public MoveCue[] Cues;
            public int Next;
            public float Timer;
            public float Age;
            public int Tier;
        }

        private static readonly Dictionary<Actor, Track> _tracks = new Dictionary<Actor, Track>(32);
        private static readonly List<Actor> _finished = new List<Actor>(8);


        public static void Play(Actor by, int tier, params MoveCue[] cues)
        {
            if (by == null || cues == null || cues.Length == 0) return;
            Track tr;
            if (!_tracks.TryGetValue(by, out tr))
            {
                tr = new Track();
                _tracks[by] = tr;
            }
            tr.By = by;
            tr.Cues = cues;
            tr.Next = 0;
            tr.Age = 0f;
            tr.Tier = Mathf.Clamp(tier, 1, 13);
            tr.Timer = cues[0].Delay * Scale(cues[0].Tempo, tr.Tier);
        }

        public static void Append(Actor by, int tier, params MoveCue[] cues)
        {
            if (by == null || cues == null || cues.Length == 0) return;
            Track tr;
            if (!_tracks.TryGetValue(by, out tr) || tr.Next >= tr.Cues.Length)
            {
                Play(by, tier, cues);
                return;
            }
            int remain = tr.Cues.Length - tr.Next;
            MoveCue[] merged = new MoveCue[remain + cues.Length];
            Array.Copy(tr.Cues, tr.Next, merged, 0, remain);
            Array.Copy(cues, 0, merged, remain, cues.Length);
            tr.Cues = merged;
            tr.Next = 0;
        }

        public static void Cancel(Actor by)
        {
            if (by != null) _tracks.Remove(by);
        }

        public static bool IsPlaying(Actor by)
        {
            Track tr;
            return by != null && _tracks.TryGetValue(by, out tr) && tr.Next < tr.Cues.Length;
        }


        public static void Tick(float dt)
        {
            if (_tracks.Count == 0 || dt <= 0f) return;
            _finished.Clear();

            foreach (var kv in _tracks)
            {
                Track tr = kv.Value;
                if (tr.By == null || !tr.By.isAlive())
                {
                    _finished.Add(kv.Key);
                    continue;
                }

                tr.Age += dt;
                tr.Timer -= dt;
                int guard = 0;
                while (tr.Timer <= 0f && tr.Next < tr.Cues.Length && guard++ < 16)
                {
                    MoveCue cue = tr.Cues[tr.Next];
                    tr.Next++;
                    try { if (cue.Do != null) cue.Do(); }
                    catch (Exception e) { Code.Core.DSDebug.Verbose("[MoveScript] cue: " + e.Message); }
                    if (tr.Next >= tr.Cues.Length) break;
                    tr.Timer += tr.Cues[tr.Next].Delay * Scale(tr.Cues[tr.Next].Tempo, tr.Tier);
                }

                if (tr.Next >= tr.Cues.Length && tr.Timer <= 0f)
                    _finished.Add(kv.Key);
            }

            for (int i = 0; i < _finished.Count; i++) _tracks.Remove(_finished[i]);
            _finished.Clear();
        }

        public static void ClearAll()
        {
            _tracks.Clear();
            _finished.Clear();
        }


        public static float Scale(MoveTempo tempo, int tier)
        {
            if (tempo == MoveTempo.Free) return 1f;
            float k = Mathf.Clamp01((tier - 1) / 12f);
            switch (tempo)
            {
                case MoveTempo.Wind: return Mathf.Lerp(1.10f, 0.62f, k);
                case MoveTempo.Act: return Mathf.Lerp(1.00f, 0.78f, k);
                case MoveTempo.Follow: return Mathf.Lerp(1.00f, 0.82f, k);
                case MoveTempo.Impact: return Mathf.Lerp(1.00f, 1.55f, k);
                case MoveTempo.Recover: return Mathf.Lerp(1.05f, 0.70f, k);
                default: return 1f;
            }
        }

        public static float BeatGap(MoveWeight weight)
        {
            switch (weight)
            {
                case MoveWeight.Ultimate: return 0.16f;
                case MoveWeight.Heavy: return 0.12f;
                default: return 0.09f;
            }
        }
    }
}
