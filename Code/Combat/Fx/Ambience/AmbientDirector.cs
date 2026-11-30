using UnityEngine;

namespace Code.Combat.Fx
{
    public static class AmbientDirector
    {
        private sealed class ActiveAmbient
        {
            public AmbientPreset Preset;
            public Vector2 Anchor;
            public float Age;
        }

        private static ActiveAmbient _active;

        public static bool IsActive => _active != null;

        public static void Push(AmbientPreset preset, Vector2 anchor)
        {
            if (preset == null) return;
            _active = new ActiveAmbient { Preset = preset, Anchor = anchor, Age = 0f };
            ApplyPreset(preset, anchor);
        }

        public static void Release()
        {
            if (_active == null) return;
            RestorePreset(_active.Preset);
            _active = null;
        }

        public static void Tick()
        {
            if (_active == null) return;
            if (_active.Preset.Duration < 0f) return;

            _active.Age += Time.unscaledDeltaTime;
            if (_active.Age >= _active.Preset.Duration) Release();
        }

        public static void Clear()
        {
            if (_active != null) RestorePreset(_active.Preset);
            _active = null;
        }


        private static void ApplyPreset(AmbientPreset preset, Vector2 anchor)
        {
        }

        private static void RestorePreset(AmbientPreset preset)
        {
        }
    }
}
