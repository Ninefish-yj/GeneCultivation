
using System;
using System.Collections.Generic;
using System.IO;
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
        private static Dictionary<string, string> _englishFallback;
        private static bool _englishFallbackTried;

        /// <summary>中文（简体或繁體）。</summary>
        public static bool IsChinese { get { TickLanguage(); return CurrentLanguage == "cz" || CurrentLanguage == "ch"; } }

        /// <summary>繁體中文。</summary>
        public static bool IsZhHant => CurrentLanguage == "ch";

        /// <summary>非中文界面：文案走英文兜底，避免德西法俄日韩玩家看到简体中文。</summary>
        public static bool IsEnglishUI => !IsChinese;

        /// <summary>
        /// 代码内双语短句：中文界面返回 pZh，其余任意语言统一返回 pEn。
        /// 用于不依赖语言包 key 的动态拼句与紧凑面板标签，保证非中文界面不出现中文。
        /// </summary>
        public static string Tr(string pZh, string pEn)
        {
            return IsEnglishUI ? (pEn ?? string.Empty) : (pZh ?? string.Empty);
        }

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
            { Code.Core.Safe.Report("UILocalization", e); _lastError = e.Message; }
            return CurrentLanguage;
        }

        /// <summary>供缓存键比较等直接读 CurrentLanguage 的调用方先做节流同步。</summary>
        public static void EnsureSynced() { TickLanguage(); }

        private static void TickLanguage()
        {
            float now = Time.realtimeSinceStartup;
            if (now < _nextLanguageCheck) return;
            _nextLanguageCheck = now + 0.25f;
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
                // 当前语言缺 key（例如 de/es/fr/ja/ko/ru 本轮未新增的 key）→ 回落英文 Locales/en.json
                string english = GetEnglishFallback(key);
                if (!string.IsNullOrEmpty(english)) return english;
                return key;
            }
            catch (Exception e)
            { Code.Core.Safe.Report("UILocalization", e); _lastError = e.Message; return key; }
        }

        /// <summary>缺 key 时的英文回落：懒加载一次 Locales/en.json（走 ModPaths 模组根解析，安卓/PC 通用）。</summary>
        private static string GetEnglishFallback(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            if (!_englishFallbackTried)
            {
                _englishFallbackTried = true;
                try
                {
                    string dir = Code.Core.ModPaths.ResolveDir("Locales");
                    if (!string.IsNullOrEmpty(dir))
                    {
                        string path = Path.Combine(dir, "en.json");
                        if (File.Exists(path))
                        {
                            string raw = File.ReadAllText(path, System.Text.Encoding.UTF8).TrimStart('\uFEFF');
                            var parsed = Code.Combat.Fx.PixelFx.MiniJson.Parse(raw) as Dictionary<string, object>;
                            if (parsed != null)
                            {
                                _englishFallback = new Dictionary<string, string>(parsed.Count, StringComparer.Ordinal);
                                foreach (var kv in parsed)
                                {
                                    if (kv.Value is string) _englishFallback[kv.Key] = (string)kv.Value;
                                }
                            }
                        }
                    }
                }
                catch (Exception e)
                { Code.Core.Safe.Report("UILocalization", e); }
            }
            string value;
            return _englishFallback != null && _englishFallback.TryGetValue(key, out value) ? value : null;
        }

        public static string Format(string key, params object[] args)
        {
            string raw = Get(key);
            if (string.IsNullOrEmpty(raw)) return raw;
            try
            {
                return string.Format(raw, args);
            }
            catch (System.Exception __safeEx)
            {
                Code.Core.Safe.Report("UILocalization", __safeEx);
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
