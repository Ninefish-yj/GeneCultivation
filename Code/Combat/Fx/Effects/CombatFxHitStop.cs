using UnityEngine;

namespace Code.Combat.Fx
{
    public static class CombatFxHitStop
    {
        private const float WindowSeconds = 1.8f;
        private const float MaxReturnPerFrame = 0.05f;
        private const float FarCameraSize = 45f;

        private static float _creditLeft;
        private static float _windowEnd;

        public static bool Active => _creditLeft > 0f;

        public static void Request(Vector2 pWhere, float pSeconds)
        {
            if (World.world == null || pSeconds <= 0f) return;
            if (Code.Core.AnnualTickManager.IsHighSpeed) return;
            Camera view = Camera.main;
            if (view == null) return;
            if (view.orthographicSize > FarCameraSize) return;
            if (!CombatFxCore.OnScreen(pWhere, 0f)) return;

            float realNow = Time.unscaledTime;
            if (realNow < _windowEnd) return;

            _windowEnd = realNow + WindowSeconds;
            _creditLeft = pSeconds > _creditLeft ? pSeconds : _creditLeft;
        }

        public static void Tick()
        {
            if (_creditLeft <= 0f) return;
            float spend = Time.unscaledDeltaTime;
            if (spend > MaxReturnPerFrame) spend = MaxReturnPerFrame;
            _creditLeft -= spend;
            if (_creditLeft < 0f) _creditLeft = 0f;
        }

        public static void Clear()
        {
            _creditLeft = 0f;
            _windowEnd = 0f;
        }
    }
}