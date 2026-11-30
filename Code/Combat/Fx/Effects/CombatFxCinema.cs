using UnityEngine;

namespace Code.Combat.Fx
{
    public static class CombatFxCinema
    {
        private static float _freezeLeft;
        private static float _rate = 1f, _rateLeft, _acc;
        private static float _nextSlow;

        private static SpriteRenderer _veil;
        private static float _veilA, _veilTarget, _veilSpeed;
        private static Color _veilColor = Color.black;

        public static bool Frozen => _freezeLeft > 0f;

        public static float Rate => _rateLeft > 0f ? _rate : 1f;

        public static float Dt;

        public static void Freeze(float seconds)
        {
            _freezeLeft = Mathf.Max(_freezeLeft, seconds);
        }

        public static void SlowMo(float rate, float seconds)
        {
            float now = Time.unscaledTime;
            if (now < _nextSlow) return;
            _nextSlow = now + 0.6f;
            _rate = Mathf.Clamp(rate, 0.05f, 1f);
            _rateLeft = seconds;
        }

        public static bool SkipFrame()
        {
            if (Frozen) return true;
            if (_rateLeft <= 0f) return false;
            _acc += _rate;
            if (_acc >= 1f)
            {
                _acc -= 1f;
                return false;
            }
            return true;
        }

        public static void Dim(float alpha, Color color, float fade)
        {
            _veilTarget = Mathf.Clamp01(alpha);
            _veilColor = color;
            _veilSpeed = fade <= 0f ? 1000f : Mathf.Abs(_veilTarget - _veilA) / fade;
        }

        public static void Undim(float fade)
        {
            _veilTarget = 0f;
            _veilSpeed = fade <= 0f ? 1000f : Mathf.Max(0.01f, _veilA) / fade;
        }

        public static void Tick()
        {
            float real = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            bool paused = World.world == null || World.world.isPaused();
            Dt = paused ? 0f : real;
            if (!paused)
            {
                if (_freezeLeft > 0f) _freezeLeft -= real;
                if (_rateLeft > 0f) _rateLeft -= real;
            }
            _veilA = Mathf.MoveTowards(_veilA, _veilTarget, _veilSpeed * Mathf.Min(Time.unscaledDeltaTime, 0.05f));
            UpdateVeil();
        }

        private static void UpdateVeil()
        {
            if (_veilA <= 0.001f)
            {
                if (_veil != null && _veil.enabled) _veil.enabled = false;
                return;
            }
            Camera cam = Camera.main;
            if (cam == null || !MapBox.isRenderGameplay())
            {
                if (_veil != null) _veil.enabled = false;
                return;
            }
            EnsureVeil();
            float h = cam.orthographicSize * 2f;
            float w = h * cam.aspect;
            _veil.transform.position = new Vector3(cam.transform.position.x, cam.transform.position.y, 0f);
            Vector3 vs = _veil.sprite != null ? _veil.sprite.bounds.size : Vector3.one;
            _veil.transform.localScale = new Vector3((w + 2f) / Mathf.Max(0.0001f, vs.x),
                (h + 2f) / Mathf.Max(0.0001f, vs.y), 1f);
            Color c = _veilColor;
            c.a = _veilA;
            _veil.color = c;
            _veil.enabled = true;
        }

        private static void EnsureVeil()
        {
            if (_veil != null) return;
            GameObject go = new GameObject("GeneCultivationVeil");
            UnityEngine.Object.DontDestroyOnLoad(go);
            _veil = go.AddComponent<SpriteRenderer>();
            if (CombatFxArt.White != null) _veil.sprite = CombatFxArt.White;
            _veil.sortingLayerID = 0;
            _veil.sortingOrder = 29000;
        }

        public static void Clear()
        {
            _freezeLeft = 0f;
            _rateLeft = 0f;
            _acc = 0f;
            _nextSlow = 0f;
            _veilA = 0f;
            _veilTarget = 0f;
            if (_veil != null) _veil.enabled = false;
        }
    }
}
