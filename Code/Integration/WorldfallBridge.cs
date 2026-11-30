
using System;
using System.Reflection;
using UnityEngine;

namespace Code.Integration
{
    public static class WorldfallBridge
    {
        private const string WORLDFALL_MOD_TYPE = "FirstPerson.WorldBoxMod";
        private const float RETRY_INTERVAL = 2f;

        private static bool _loaded;
        private static bool _fatal;
        private static float _nextScanTime;

        private static PropertyInfo _instanceProp;
        private static PropertyInfo _hostProp;
        private static PropertyInfo _isFPProp;
        private static FieldInfo _craftField;
        private static FieldInfo _openField;
        private static FieldInfo _tabField;

        private const float DEFER_SECONDS = 6f;
        private static float _deferAt = -1f;
        private static Actor _ctrlCache;
        private static float _ctrlCacheUntil;

        public static bool IsLoaded
        {
            get { return _loaded; }
        }

        public static void DeferredTick()
        {
            if (_loaded || _fatal) return;
            float now = Time.unscaledTime;
            if (_deferAt < 0f) { _deferAt = now + DEFER_SECONDS; return; }
            if (now < _deferAt) return;
            Check();
        }

        public static bool UseWorldfallPanel
        {
            get { return IsLoaded; }
        }

        public static Actor GetControlledActor()
        {
            if (!IsLoaded) return null;
            float now = Time.unscaledTime;
            if (now < _ctrlCacheUntil) return _ctrlCache;

            Actor result = null;
            try
            {
                var inst = _instanceProp.GetValue(null);
                if (inst != null && (bool)_isFPProp.GetValue(inst))
                {
                    result = _hostProp.GetValue(inst) as Actor;
                }
            }
            catch { result = null; }

            _ctrlCache = result;
            _ctrlCacheUntil = now + 0.5f;
            return result;
        }

        public static void OpenMagicPanel()
        {
            if (!IsLoaded) return;
            try
            {
                var craft = GetCrafting();
                if (craft == null) return;
                _openField.SetValue(craft, true);
                _tabField.SetValue(craft, 3);
            }
            catch (Exception e)
            {
                Debug.LogError("[GeneCultivation] OpenMagicPanel failed: " + e.Message);
            }
        }

        public static void ClosePanel()
        {
            if (!IsLoaded) return;
            try
            {
                var craft = GetCrafting();
                if (craft == null) return;
                _openField.SetValue(craft, false);
            }
            catch { }
        }

        public static void Check()
        {
            if (_loaded || _fatal) return;
            _nextScanTime = Time.unscaledTime + RETRY_INTERVAL;

            try
            {
                var modType = FindModType();
                if (modType == null) return;

                _instanceProp = modType.GetProperty("Instance",
                    BindingFlags.Public | BindingFlags.Static);
                _hostProp = modType.GetProperty("Host",
                    BindingFlags.Public | BindingFlags.Instance);
                _isFPProp = modType.GetProperty("IsFirstPerson",
                    BindingFlags.Public | BindingFlags.Instance);
                _craftField = modType.GetField("Craft",
                    BindingFlags.NonPublic | BindingFlags.Instance);

                if (_instanceProp == null || _hostProp == null || _isFPProp == null || _craftField == null)
                {
                    _fatal = true;
                    Debug.LogError("[GeneCultivation] Worldfall detected but API mismatch");
                    return;
                }

                var craftType = _craftField.FieldType;
                _openField = craftType.GetField("Open", BindingFlags.Public | BindingFlags.Instance);
                _tabField = craftType.GetField("Tab", BindingFlags.Public | BindingFlags.Instance);
                if (_openField == null || _tabField == null)
                {
                    _fatal = true;
                    Debug.LogError("[GeneCultivation] Worldfall Crafting API mismatch (Open/Tab)");
                    return;
                }

                _loaded = true;
                Debug.Log("[GeneCultivation] Worldfall detected, skills will use its magic panel");

                try { WorldfallSkillRegistry.Init(); } catch { }
            }
            catch (Exception e)
            {
                _fatal = true;
                Debug.LogError("[GeneCultivation] Worldfall check failed: " + e.Message);
            }
        }

        private static Type FindModType()
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            for (int i = 0; i < assemblies.Length; i++)
            {
                var t = assemblies[i].GetType(WORLDFALL_MOD_TYPE);
                if (t != null) return t;
            }
            return null;
        }

        private static object GetCrafting()
        {
            var inst = _instanceProp.GetValue(null);
            if (inst == null) return null;
            return _craftField.GetValue(inst);
        }
    }
}
