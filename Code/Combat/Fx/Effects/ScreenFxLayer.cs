using UnityEngine;

namespace Code.Combat.Fx
{
    internal static class ScreenFxLayer
    {
        private static SpriteRenderer _flash;
        private static SpriteRenderer _lines;
        private static Sprite _lineSprite;

        private static float _flashLeft, _flashDur, _flashPeak;
        private static Color _flashColor = Color.white;
        private static float _linesLeft, _linesDur, _linesSpin;
        private static Color _linesColor = Color.black;

        internal static void Impact(Color pTint, int pLevel)
        {
            if (pLevel <= 0) return;
            int allow = AllowedLevel();
            if (allow <= 0) return;
            int level = Mathf.Min(pLevel, allow);
            float white = Mathf.Clamp01(0.20f + 0.18f * level);
            Color flash = Color.Lerp(pTint, Color.white, 0.65f);
            flash.a = white;
            Flash(flash, 0.10f + 0.03f * level);
            if (level >= 2) Lines(new Color(0.02f, 0.02f, 0.04f, 0.62f), 0.16f + 0.04f * level);
        }

        internal static void Flash(Color pColor, float pDur)
        {
            if (AllowedLevel() <= 0) return;
            _flashColor = pColor;
            _flashPeak = Mathf.Clamp01(pColor.a);
            _flashDur = Mathf.Max(0.03f, pDur);
            _flashLeft = _flashDur;
        }

        internal static void Lines(Color pColor, float pDur)
        {
            if (AllowedLevel() < 2) return;
            _linesColor = pColor;
            _linesDur = Mathf.Max(0.05f, pDur);
            _linesLeft = _linesDur;
            _linesSpin = 0f;
        }

        private static int AllowedLevel()
        {
            if (!Code.Core.GeneCultivationConfig.EnableScreenFlash) return 0;
            if (Code.Compat.WorldfallCompat.SkipScreenFx) return 0;
            if (World.world == null || World.world.isPaused()) return 0;
            if (!MapBox.isRenderGameplay()) return 0;
            Camera cam = Camera.main;
            float limit = CombatFxDirector.WideGateActive ? CombatFxDirector.MaxCoreZoom : 60f;
            if (cam == null || cam.orthographicSize > limit) return 0;
            switch (Code.Core.PerfGovernor.Current)
            {
                case Code.Core.PerfGovernor.Tier.UltraLow: return 0;
                case Code.Core.PerfGovernor.Tier.Minimal: return 1;
                case Code.Core.PerfGovernor.Tier.Balanced: return 2;
                default: return 3;
            }
        }

        internal static void Tick()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            if (_flashLeft > 0f) _flashLeft = Mathf.Max(0f, _flashLeft - dt);
            if (_linesLeft > 0f) _linesLeft = Mathf.Max(0f, _linesLeft - dt);
            if (_flashLeft <= 0f && _linesLeft <= 0f)
            {
                if (_flash != null && _flash.enabled) _flash.enabled = false;
                if (_lines != null && _lines.enabled) _lines.enabled = false;
                return;
            }
            Camera cam = Camera.main;
            if (cam == null) return;

            if (_flashLeft > 0f)
            {
                EnsureFlash();
                float k = _flashLeft / _flashDur;
                Color c = _flashColor;
                c.a = _flashPeak * k * k;
                _flash.color = c;
                Fit(_flash, cam, 2f, 2f);
                _flash.enabled = true;
            }
            else if (_flash != null) _flash.enabled = false;

            if (_linesLeft > 0f)
            {
                EnsureLines();
                float k = _linesLeft / _linesDur;
                Color c = _linesColor;
                c.a *= Mathf.Clamp01(k * 1.4f);
                _lines.color = c;
                _linesSpin += dt * 24f;
                Fit(_lines, cam, 0f, 0f);
                _lines.transform.rotation = Quaternion.Euler(0f, 0f, _linesSpin);
                _lines.enabled = true;
            }
            else if (_lines != null) _lines.enabled = false;
        }

        private static void Fit(SpriteRenderer pSr, Camera pCam, float pPadX, float pPadY)
        {
            if (pSr == null || pSr.sprite == null) return;
            float h = pCam.orthographicSize * 2f;
            float w = h * pCam.aspect;
            Vector3 sz = pSr.sprite.bounds.size;
            pSr.transform.position = new Vector3(pCam.transform.position.x, pCam.transform.position.y, 0f);
            pSr.transform.localScale = new Vector3(
                (w + pPadX) / Mathf.Max(0.0001f, sz.x),
                (h + pPadY) / Mathf.Max(0.0001f, sz.y), 1f);
        }

        private static void EnsureFlash()
        {
            if (_flash != null) return;
            GameObject go = new GameObject("GeneCultivationScreenFlash");
            Object.DontDestroyOnLoad(go);
            _flash = go.AddComponent<SpriteRenderer>();
            _flash.sprite = CombatFxArt.White;
            _flash.sharedMaterial = CombatFxCore.AdditiveMaterial;
            _flash.sortingLayerID = CombatFxCore.ScreenLayerId;
            _flash.sortingOrder = 31500;
            _flash.enabled = false;
        }

        internal static void Warmup()
        {
            if (_lineSprite == null) _lineSprite = BuildLineSprite(256);
        }

        private static void EnsureLines()
        {
            if (_lines != null) return;
            GameObject go = new GameObject("GeneCultivationScreenLines");
            Object.DontDestroyOnLoad(go);
            _lines = go.AddComponent<SpriteRenderer>();
            if (_lineSprite == null) _lineSprite = BuildLineSprite(256);
            _lines.sprite = _lineSprite;
            _lines.sharedMaterial = CombatFxCore.NormalMaterial;
            _lines.sortingLayerID = CombatFxCore.ScreenLayerId;
            _lines.sortingOrder = 31501;
            _lines.enabled = false;
        }

        private static Sprite BuildLineSprite(int pSize)
        {
            return CombatFxArt.BuildSprite(pSize, pSize, delegate (int x, int y)
            {
                float cx = (pSize - 1) * 0.5f, cy = (pSize - 1) * 0.5f;
                float dx = x - cx, dy = y - cy;
                float rr = Mathf.Sqrt(dx * dx + dy * dy) / (pSize * 0.5f);
                if (rr < 0.20f || rr > 1.02f) return 0f;
                float ang = Mathf.Atan2(dy, dx);
                float k = ang * 18f / Mathf.PI;
                float frac = Mathf.Abs(k - Mathf.Round(k));
                float thickness = 0.030f + 0.045f * Hash01(Mathf.Round(k) + 7f);
                float spoke = Mathf.Clamp01(1f - frac / thickness);
                float taper = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.18f, 0.95f, rr));
                return Mathf.Clamp01(spoke * taper);
            }, 100f, FilterMode.Bilinear);
        }

        private static float Hash01(float pSeed)
        {
            float n = Mathf.Sin(pSeed * 127.1f + 311.7f) * 43758.5453f;
            return n - Mathf.Floor(n);
        }

        internal static void Clear()
        {
            _flashLeft = 0f;
            _linesLeft = 0f;
            if (_flash != null) _flash.enabled = false;
            if (_lines != null) _lines.enabled = false;
        }
    }
}
