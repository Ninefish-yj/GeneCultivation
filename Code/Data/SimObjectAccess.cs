
using System.Reflection;
using UnityEngine;

namespace Code.Data
{
    public static class SimObjectAccess
    {
        private static FieldInfo _fieldA;
        private static bool _fieldASearched;

        private static FieldInfo _statsField;
        private static PropertyInfo _statsIndexer;

        public static bool TryAddStat(BaseSimObject pObject, string pKey, float pDelta, out float pResult)
        {
            pResult = 0f;
            if (pObject == null || string.IsNullOrEmpty(pKey)) return false;
            try
            {
                if (_statsField == null)
                    _statsField = typeof(BaseSimObject).GetField("stats",
                        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (_statsField == null) return false;

                object stats = _statsField.GetValue(pObject);
                if (stats == null) return false;

                if (_statsIndexer == null)
                    _statsIndexer = stats.GetType().GetProperty("Item", new[] { typeof(string) });
                if (_statsIndexer == null) return false;

                object cur = _statsIndexer.GetValue(stats, new object[] { pKey });
                float value = cur is float f2 ? f2 : System.Convert.ToSingle(cur);
                pResult = value + pDelta;
                _statsIndexer.SetValue(stats, pResult, new object[] { pKey });
                return true;
            }
            catch (System.Exception)
            {
                return false;
            }
        }
        public static bool TryGetStat(BaseSimObject pObject, string pKey, out float pValue)
        {
            pValue = 0f;
            if (pObject == null || string.IsNullOrEmpty(pKey)) return false;
            try
            {
                if (_statsField == null)
                    _statsField = typeof(BaseSimObject).GetField("stats",
                        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (_statsField == null) return false;

                object stats = _statsField.GetValue(pObject);
                if (stats == null) return false;

                if (_statsIndexer == null)
                    _statsIndexer = stats.GetType().GetProperty("Item", new[] { typeof(string) });
                if (_statsIndexer == null) return false;

                object cur = _statsIndexer.GetValue(stats, new object[] { pKey });
                pValue = cur is float f2 ? f2 : System.Convert.ToSingle(cur);
                return true;
            }
            catch (System.Exception)
            {
                return false;
            }
        }

        public static Actor GetActor(BaseSimObject pObject)
        {
            if (pObject == null) return null;
            if (pObject is Actor actor) return actor;
            try
            {
                if (!_fieldASearched)
                {
                    _fieldASearched = true;
                    _fieldA = typeof(BaseSimObject).GetField("a",
                        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                }
                if (_fieldA != null) return _fieldA.GetValue(pObject) as Actor;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[GeneCultivation] SimObjectAccess.GetActor 反射失败: " + e.Message);
            }
            return null;
        }
    }
}