
using System;
using UnityEngine;

namespace Code.UI
{
    public static class UILocalization
    {
        public static string CurrentLanguage = "cz";

        private static string _lastError = "";

        public static string Get(string key)
        {
            try
            {
                string result = LocalizedTextManager.getText(key, null, false);
                if (!string.IsNullOrEmpty(result) && result != key)
                {
                    return result;
                }
                return key;
            }
            catch (Exception e)
            {
                _lastError = e.Message;
                return key;
            }
        }

        public static string Format(string key, params object[] args)
        {
            string raw = Get(key);
            if (string.IsNullOrEmpty(raw)) return raw;
            try
            {
                return string.Format(raw, args);
            }
            catch (FormatException)
            {
                Code.Core.DSDebug.Warning($"[本地化] 占位符不匹配: {key}（原文: {raw}）");
                return raw;
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose($"[本地化] Format 异常 {key}: {e.Message}");
                return raw;
            }
        }
        public static string GetTierName(int tier)
        {
            if (tier >= 1 && tier <= 13)
            {
                return Get($"Divine_{tier}_name");
            }
            return Get("graph_mortal");
        }


    }
}
