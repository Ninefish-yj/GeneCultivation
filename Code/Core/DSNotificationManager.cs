
using System;
using UnityEngine;

namespace Code.Core
{
    public static class DSNotificationManager
    {
        private static readonly System.Collections.Generic.List<string> _recent = new System.Collections.Generic.List<string>();
        private static readonly System.Collections.Generic.List<float> _recentTime = new System.Collections.Generic.List<float>();

        private static void Remember(string pText)
        {
            try
            {
                if (string.IsNullOrEmpty(pText)) return;
                _recent.Add(pText);
                _recentTime.Add(UnityEngine.Time.unscaledTime);
                while (_recent.Count > 8) { _recent.RemoveAt(0); _recentTime.RemoveAt(0); }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        public static System.Collections.Generic.List<string> GetRecent(int pCount, float pMaxAge = 60f)
        {
            var list = new System.Collections.Generic.List<string>();
            try
            {
                for (int i = _recent.Count - 1; i >= 0 && list.Count < pCount; i--)
                {
                    if (UnityEngine.Time.unscaledTime - _recentTime[i] > pMaxAge) break;
                    list.Add(_recent[i]);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return list;
        }
        private static float _lastMajorNotifyTime = -100f;
        private static float _lastInfoNotifyTime = -100f;
        private static float _lastWarningNotifyTime = -100f;

        private const float MAJOR_COOLDOWN = 1.5f;
        private const float INFO_COOLDOWN = 0.8f;
        private const float WARNING_COOLDOWN = 0.5f;

        private const float MAJOR_DURATION = 5.0f;
        private const float INFO_DURATION = 3.0f;
        private const float WARNING_DURATION = 4.0f;

        public static void Init()
        {
            try
            {
                DSDebug.Verbose("[通知系统] 初始化完成，WorldTip通知已就绪");
            }
            catch (Exception e)
            {
                DSDebug.Warning("[通知系统] 初始化失败: " + e.Message);
            }
        }

        public static void NotifyMajor(string title, string description, string color = null)
        {
            Remember(title + "：" + description);
            try
            {
                if (!Code.Core.GeneCultivationConfig.EnableGlobalNotifications) return;

                if (!CheckCooldown(ref _lastMajorNotifyTime, MAJOR_COOLDOWN)) return;

                WorldTip.showNow(title, false, "top", MAJOR_DURATION, color ?? "#F3961F");
            }
            catch (Exception e)
            {
                DSDebug.Warning("[通知系统] 大事件通知失败: " + e.Message);
            }
        }

        public static void NotifyInfo(string message, string color = null)
        {
            Remember(message);
            try
            {
                if (!Code.Core.GeneCultivationConfig.EnableGlobalNotifications) return;

                if (!CheckCooldown(ref _lastInfoNotifyTime, INFO_COOLDOWN)) return;

                WorldTip.showNow(message, false, "top", INFO_DURATION, color ?? "#F3961F");
            }
            catch (Exception e)
            {
                DSDebug.Warning("[通知系统] 信息通知失败: " + e.Message);
            }
        }

        public static void NotifyWarning(string message)
        {
            Remember("[警告] " + message);
            try
            {

                if (!CheckCooldown(ref _lastWarningNotifyTime, WARNING_COOLDOWN)) return;

                WorldTip.showNow(message, false, "top", WARNING_DURATION);
            }
            catch (Exception e)
            {
                DSDebug.Warning("[通知系统] 警告通知失败: " + e.Message);
            }
        }


        private static bool CheckCooldown(ref float lastTime, float cooldown)
        {
            float now = Time.realtimeSinceStartup;
            if (now - lastTime < cooldown)
                return false;
            lastTime = now;
            return true;
        }
    }
}
