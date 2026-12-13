using UnityEngine;

namespace Code.Combat.Fx
{
    public static class CombatFxCinema
    {
        private static float _freezeLeft;
        private static float _rate = 1f, _rateLeft, _acc;
        private static float _nextSlow;

        private static SpriteRenderer _veil;
        private static SpriteRenderer _vig;
        private static Sprite _vigSprite;
        private static float _veilA, _veilTarget, _veilSpeed;
        private static float _pulseLeft, _pulseFadeOut, _pulseTarget;
        private static Color _veilColor = Color.black;
        private static bool _vignette;

        /// <summary>高光聚焦演出总开关（聚光/压暗/慢放/定格/镜头推近统一门控）。</summary>
        internal static bool FocusEnabled => Code.Core.GeneCultivationConfig.EnableFocusCinema;

        public static bool Frozen => _freezeLeft > 0f;

        public static float Rate => _rateLeft > 0f ? _rate : 1f;

        public static float Dt;

        public static void Freeze(float seconds)
        {
            if (!FocusEnabled) return;
            _freezeLeft = Mathf.Max(_freezeLeft, seconds);
        }

        public static void SlowMo(float rate, float seconds)
        {
            if (!FocusEnabled) return;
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

        /// <summary>压暗背景。vignette=true 用径向暗角（边缘暗、中间主体亮）聚焦视线；
        /// gate=false 用于白幕闪光等非聚焦场景，由调用方自行门控，不纳入总开关。</summary>
        public static void Dim(float alpha, Color color, float fade, bool vignette = false, bool gate = true)
        {
            if (gate && !FocusEnabled) return;
            _vignette = vignette;
            _veilTarget = Mathf.Clamp01(alpha);
            _veilColor = color;
            _veilSpeed = fade <= 0f ? 1000f : Mathf.Abs(_veilTarget - _veilA) / fade;
        }

        public static void Undim(float fade)
        {
            _veilTarget = 0f;
            _veilSpeed = fade <= 0f ? 1000f : Mathf.Max(0.01f, _veilA) / fade;
            _pulseLeft = 0f;
        }

        /// <summary>
        /// 一次性压暗脉冲：亮起后驻留 hold 秒再自动退回，供招式命中聚焦用。
        /// 与 Dim / Undim 共享同一条 veil，重复调用以最后一次为准。
        /// </summary>
        public static void DimPulse(float alpha, Color color, float fadeIn, float hold, float fadeOut)
        {
            if (!FocusEnabled) return;
            Dim(alpha, color, fadeIn, true);
            _pulseLeft = Mathf.Max(0.01f, fadeIn) + Mathf.Max(0f, hold);
            _pulseFadeOut = fadeOut;
            _pulseTarget = Mathf.Clamp01(alpha);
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
                if (_pulseLeft > 0f)
                {
                    _pulseLeft -= real;
                    if (_pulseLeft <= 0f) Undim(_pulseFadeOut);
                }
            }
            _veilA = Mathf.MoveTowards(_veilA, _veilTarget, _veilSpeed * Mathf.Min(Time.unscaledDeltaTime, 0.05f));
            UpdateVeil();
        }

        private static void UpdateVeil()
        {
            if (_veilA <= 0.001f)
            {
                if (_veil != null && _veil.enabled) _veil.enabled = false;
                if (_vig != null && _vig.enabled) _vig.enabled = false;
                return;
            }
            Camera cam = Camera.main;
            if (cam == null || !MapBox.isRenderGameplay())
            {
                if (_veil != null && _veil.enabled) _veil.enabled = false;
                if (_vig != null && _vig.enabled) _vig.enabled = false;
                return;
            }
            EnsureVeil();
            float h = cam.orthographicSize * 2f;
            float w = h * cam.aspect;
            SpriteRenderer active = _vignette ? _vig : _veil;
            SpriteRenderer other = _vignette ? _veil : _vig;
            if (other != null) other.enabled = false;
            if (active == null) return;
            active.transform.position = new Vector3(cam.transform.position.x, cam.transform.position.y, 0f);
            float fill = _vignette ? 1.15f : 1.0f;
            Vector3 vs = active.sprite != null ? active.sprite.bounds.size : Vector3.one;
            active.transform.localScale = new Vector3((w * fill + 2f) / Mathf.Max(0.0001f, vs.x),
                (h * fill + 2f) / Mathf.Max(0.0001f, vs.y), 1f);
            Color c = _veilColor;
            c.a = _veilA;
            active.color = c;
            active.enabled = true;
        }

        private static void EnsureVeil()
        {
            if (_veil == null)
            {
                GameObject go = new GameObject("GeneCultivationVeil");
                UnityEngine.Object.DontDestroyOnLoad(go);
                _veil = go.AddComponent<SpriteRenderer>();
                if (CombatFxArt.White != null) _veil.sprite = CombatFxArt.White;
                _veil.sortingLayerID = 0;
                _veil.sortingOrder = 29000;
            }
            if (_vig == null)
            {
                GameObject vg = new GameObject("GeneCultivationVignette");
                UnityEngine.Object.DontDestroyOnLoad(vg);
                _vig = vg.AddComponent<SpriteRenderer>();
                _vigSprite = MakeVignette(96, 64);
                _vig.sprite = _vigSprite;
                _vig.sortingLayerID = 0;
                _vig.sortingOrder = 29000;
            }
        }

        /// <summary>程序化烘焙径向暗角：边缘不透明、中心透明，把视线聚到主体区域。</summary>
        private static Sprite MakeVignette(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x + 0.5f) / w * 2f - 1f;
                    float dy = (y + 0.5f) / h * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float t = Mathf.Clamp01((d - 0.42f) / 0.58f);
                    t = t * t * (3f - 2f * t);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, t));
                }
            }
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        public static void Clear()
        {
            _freezeLeft = 0f;
            _rateLeft = 0f;
            _acc = 0f;
            _nextSlow = 0f;
            _veilA = 0f;
            _veilTarget = 0f;
            _pulseLeft = 0f;
            _pulseFadeOut = 0f;
            if (_veil != null) _veil.enabled = false;
            if (_vig != null) _vig.enabled = false;
        }
    }
}
