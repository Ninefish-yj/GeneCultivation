using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class UltimateDirector
    {
        private const int MaxConcurrent = 4;
        private static readonly List<UltimateSequence> _sequences = new List<UltimateSequence>(8);
        private static readonly List<UltimateSequence> _removeBuf = new List<UltimateSequence>(8);

        public static int LiveCount => _sequences.Count;

        public static void Play(Actor actor, Vector2 point, Color color, int tier, PhaseTrack[] tracks)
        {
            if (tracks == null || tracks.Length == 0) return;
            if (_sequences.Count >= MaxConcurrent) return;

            var seq = new UltimateSequence(actor, point, color, tier, tracks);
            _sequences.Add(seq);
            seq.Start();
        }

        public static void Tick()
        {
            if (_sequences.Count == 0) return;
            float dt = Time.unscaledDeltaTime;

            _removeBuf.Clear();
            for (int i = 0; i < _sequences.Count; i++)
            {
                if (!_sequences[i].Update(dt)) _removeBuf.Add(_sequences[i]);
            }
            for (int i = 0; i < _removeBuf.Count; i++) _sequences.Remove(_removeBuf[i]);
        }

        public static void Clear()
        {
            _sequences.Clear();
            _removeBuf.Clear();
        }
    }
}
