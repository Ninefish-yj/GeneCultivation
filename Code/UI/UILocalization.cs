
using System;
using UnityEngine;

namespace Code.UI
{
    public static class UILocalization
    {
        private const string GameLanguageOptionKey = "language";

        /// <summary>当前语言码（与原版一致：cz 简体、ch 繁體、en 英文、de/es/fr/ja/ko/ru 等）。</summary>
        public static string CurrentLanguage = "cz";

        private static string _lastError = "";
        private static float _nextLanguageCheck;

        /// <summary>中文（简体或繁體）。</summary>
        public static bool IsChinese => CurrentLanguage == "cz" || CurrentLanguage == "ch";

        /// <summary>繁體中文。</summary>
        public static bool IsZhHant => CurrentLanguage == "ch";

        /// <summary>非中文界面：文案走英文兜底，避免德西法俄日韩玩家看到简体中文。</summary>
        public static bool IsEnglishUI => !IsChinese;

        /// <summary>
        /// 把当前语言状态同步到全局唯一数据源：其余模块的 CurrentLanguage 一律转发到这里。
        /// 游戏内切换语言后由 TickLanguage 按秒节流自动跟进。
        /// </summary>
        public static void SyncLanguage()
        {
            string lang = DetectGameLanguage();
            if (string.IsNullOrEmpty(lang)) return;
            CurrentLanguage = lang;
        }

        /// <summary>从原版玩家配置读取语言码，读不到则沿用当前值。</summary>
        public static string DetectGameLanguage()
        {
            try
            {
                System.Collections.Generic.Dictionary<string, PlayerOptionData> dict = PlayerConfig.dict;
                if (dict != null && dict.ContainsKey(GameLanguageOptionKey))
                {
                    PlayerOptionData opt = dict[GameLanguageOptionKey];
                    if (opt != null && !string.IsNullOrEmpty(opt.stringVal)) return opt.stringVal;
                }
            }
            catch (Exception e)
            {
                _lastError = e.Message;
            }
            return CurrentLanguage;
        }

        private static void TickLanguage()
        {
            float now = Time.realtimeSinceStartup;
            if (now < _nextLanguageCheck) return;
            _nextLanguageCheck = now + 1f;
            SyncLanguage();
        }

        public static string Get(string key)
        {
            TickLanguage();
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
