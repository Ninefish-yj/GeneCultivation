
using System;
using UnityEngine;

namespace Code.UI
{
    public static class UILocalization
    {
        // 当前语言（跟随游戏设置，默认中文cz）
        public static string CurrentLanguage = "cz";

        private static string _lastError = "";

        /// <summary>
        /// 获取本地化文本（使用游戏原生NML本地化系统）
        /// </summary>
        public static string Get(string key)
        {
            try
            {
                // NML自动加载Locales/cz.json和Locales/en.json
                // 第三个参数false表示不使用缓存，确保获取最新翻译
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

        /// <summary>
        /// v0.26.66：安全格式化——文案里的占位符数量与实参不匹配时（如缺 {1}{2}）不抛异常，
        /// 退回未格式化的原文并打一条 Verbose，避免"一条文案错误打断整条逻辑链"。
        /// </summary>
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
        /// <summary>
        /// 获取境界名称
        /// </summary>
        public static string GetTierName(int tier)
        {
            // 从本地化文件获取境界名称（统一key格式：Divine_{tier}_name）
            if (tier >= 1 && tier <= 13)
            {
                return Get($"Divine_{tier}_name");
            }
            // v0.59.28：越界回退不再硬编码中文，改走本地化键（英文界面此前会漏出"凡人"）
            return Get("graph_mortal");
        }


    }
}
