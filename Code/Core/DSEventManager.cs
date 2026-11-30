
using System;
using Code.UI;
using Code.Core;
using System.Collections.Generic;
using UnityEngine;
using Code.Data;

namespace Code.Core
{
    public enum DSEventType
    {
        Breakthrough,
        Evolution,
        RuleBacklash,
        Awakening,
        Disaster,
        Faction,
        Divine,
        System,
        Warning,
        Error
    }

    public class DSEventRecord
    {
        public int Year;
        public DSEventType Type;
        public string Title;
        public string Description;
        public string ActorName;
        public long ActorId;
    }

    public static class DSEventManager
    {
        private static readonly List<DSEventRecord> _events = new List<DSEventRecord>();
        private const int MAX_EVENTS = 200;

        private static bool _logToConsole = true;
        private static bool _logDetailed = false;

        public static void Init()
        {
            _events.Clear();
            DSDebug.Verbose("事件管理器初始化完成");
        }

        public static void RecordEvent(DSEventType type, string title, string description, string actorName = null, long actorId = 0, int tier = 0, Actor actor = null, bool suppressNotification = false)
        {
            string eventColor = null;
            if (actor != null)
            {
                try
                {
                    if (Code.Compat.ZergCompat.IsZerg(actor)) eventColor = "#b388ff";
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            }

            int year = GetCurrentYear();
            var record = new DSEventRecord
            {
                Year = year,
                Type = type,
                Title = title,
                Description = description,
                ActorName = actorName,
                ActorId = actorId
            };

            _events.Add(record);

            if (_events.Count > MAX_EVENTS)
            {
                _events.RemoveRange(0, _events.Count - MAX_EVENTS);
            }

            try
            {
                switch (type)
                {
                    case DSEventType.Breakthrough:
                        DSGlobalStats.IncrementBreakthroughCount();
                        break;
                    case DSEventType.Disaster:
                        DSGlobalStats.IncrementDisasterCount();
                        break;
                    case DSEventType.Awakening:
                        DSGlobalStats.IncrementAwakeningCount();
                        break;
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] RecordEvent 异常: " + dsEx.Message); }

            if (_logToConsole && ShouldLogToConsole(type, tier))
            {
                string prefix = GetEventPrefix(type);
                DSDebug.Verbose($"{prefix} [第{year}年] {title}: {description}");
            }

            WriteToHistory(type, title, description, actorName, tier, actor, eventColor);

            TriggerNotification(type, title, description, tier, suppressNotification, eventColor);
        }

        private static void WriteToHistory(DSEventType type, string title, string description, string actorName, int tier, Actor actor = null, string color = null)
        {
            try
            {
                string category = EventTypeToHistoryCategory(type, tier);
                if (string.IsNullOrEmpty(category)) return;

                if (!ShouldWriteToHistory(type, tier, title)) return;

                if (actor != null)
                {
                    DSHistoryManager.LogEventWithActor(category, title, description, actor, color);
                }
                else
                {
                    DSHistoryManager.LogEvent(category, title, description, actorName, color);
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning("[事件管理器] 写入历史失败: " + e.Message);
            }
        }

        private static bool ShouldWriteToHistory(DSEventType type, int tier, string title = null)
        {
            switch (type)
            {
                case DSEventType.Breakthrough:
                    if (tier >= 6) return true;
                    if (TitleContains(title, UILocalization.Get("event_label_first"))) return true;
                    if (TitleContains(title, UILocalization.Get("skip_breakthrough_label"))) return true;
                    return false;
                case DSEventType.Evolution:
                    return true;
                case DSEventType.Faction:
                case DSEventType.Disaster:
                case DSEventType.Divine:
                    return true;
                case DSEventType.Awakening:
                case DSEventType.RuleBacklash:
                case DSEventType.Warning:
                case DSEventType.Error:
                case DSEventType.System:
                default:
                    return false;
            }
        }

        private static bool TitleContains(string title, string key)
        {
            return !string.IsNullOrEmpty(title) && !string.IsNullOrEmpty(key)
                && title.IndexOf(key, System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string EventTypeToHistoryCategory(DSEventType type, int tier)
        {
            switch (type)
            {
                case DSEventType.Breakthrough: return "Breakthrough";
                case DSEventType.Evolution:    return "Breakthrough";
                case DSEventType.Awakening:    return "Awakening";
                case DSEventType.Faction:       return "Faction";
                case DSEventType.Disaster:      return "Anomaly";
                case DSEventType.Divine:        return "Divine";
                case DSEventType.System:        return "System";
                default:                         return null;
            }
        }

        private static void TriggerNotification(DSEventType type, string title, string description, int tier, bool suppressNotification = false, string color = null)
        {
            try
            {
                if (!DSConfigManager.EnableGlobalNotifications) return;
                switch (type)
                {
                    case DSEventType.Breakthrough:
                        if (tier >= 8 && !suppressNotification)
                        {
                            DSNotificationManager.NotifyMajor(title, description, color);
                        }
                        break;

                    case DSEventType.Disaster:
                        DSNotificationManager.NotifyMajor(title, description, color);
                        break;

                    case DSEventType.Divine:
                        if (title.Contains(UILocalization.Get("event_label_god")) || title.Contains(UILocalization.Get("event_label_divine_punishment")) || title.Contains(UILocalization.Get("event_label_divine_blessing")) || title.Contains(UILocalization.Get("event_label_disciple")) || title.Contains(UILocalization.Get("event_label_religion")) || title.Contains(UILocalization.Get("event_label_era")))
                        {
                            DSNotificationManager.NotifyMajor(title, description, color);
                        }
                        break;

                    case DSEventType.RuleBacklash:
                    case DSEventType.Error:
                    case DSEventType.Warning:
                    case DSEventType.Awakening:
                    case DSEventType.Faction:
                    case DSEventType.System:
                    case DSEventType.Evolution:
                    default:
                        break;
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning("[事件管理器] 触发通知失败: " + e.Message);
            }
        }

        private static bool ShouldLogToConsole(DSEventType type, int tier = 0)
        {
            switch (type)
            {
                case DSEventType.Breakthrough:
                    return tier >= 6;
                case DSEventType.RuleBacklash:
                case DSEventType.Disaster:
                case DSEventType.Warning:
                case DSEventType.Error:
                case DSEventType.System:
                    return true;
                case DSEventType.Awakening:
                    return false;
                default:
                    return _logDetailed;
            }
        }

        private static string GetEventPrefix(DSEventType type)
        {
            switch (type)
            {
                case DSEventType.Breakthrough: return "";
                case DSEventType.RuleBacklash: return "";
                case DSEventType.Awakening: return "";
                case DSEventType.Disaster: return "";
                case DSEventType.Faction: return "";
                case DSEventType.Divine: return "";
                case DSEventType.System: return "";
                case DSEventType.Warning: return "";
                case DSEventType.Error: return "";
                default: return "";
            }
        }

        private static int GetCurrentYear()
        {
            if (World.world == null) return 0;
            return (int)(World.world.getCurWorldTime() / 365.0);
        }
    }
}







