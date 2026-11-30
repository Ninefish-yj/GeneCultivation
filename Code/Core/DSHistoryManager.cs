
using System;
using Code.UI;
using UnityEngine;
using Code.Core;

namespace Code.Core
{
    public static class DSHistoryManager
    {
        private static bool _initialized = false;

        private const string GROUP_DS = "GeneCultivation";
        private const string GROUP_ICON_PATH = "ui/iconBook";

        public static WorldLogAsset BreakthroughLog;
        public static WorldLogAsset AwakeningLog;
        public static WorldLogAsset ElementLog;
        public static WorldLogAsset FactionLog;
        public static WorldLogAsset DisasterLog;
                public static WorldLogAsset DivineLog;
        public static WorldLogAsset AnomalyLog;
        public static WorldLogAsset SystemLog;

        public static void Init()
        {
            if (_initialized) return;
            try
            {
                RegisterHistoryGroup();

                RegisterAllLogAssets();

                _initialized = true;
                DSDebug.Verbose("[GeneCultivation] History system log");
            }
            catch (Exception)
            {
                DSDebug.Warning("[GeneCultivation] History system warning");
            }
        }

        private static void RegisterHistoryGroup()
        {
            try
            {
                if (AssetManager.history_groups == null)
                {
                DSDebug.Verbose("[GeneCultivation] History system verbose");
                    return;
                }

                bool groupExists = false;
                foreach (HistoryGroupAsset group in AssetManager.history_groups.list)
                {
                    if (group.id == GROUP_DS)
                    {
                        groupExists = true;
                        break;
                    }
                }

                if (!groupExists)
                {
                    HistoryGroupAsset dsGroup = new HistoryGroupAsset
                    {
                        id = GROUP_DS,
                        icon_path = GROUP_ICON_PATH
                    };
                    AssetManager.history_groups.add(dsGroup);
                DSDebug.Verbose("[GeneCultivation] History system log");
                }
            }
            catch (Exception)
            {
                DSDebug.Warning("[GeneCultivation] History system warning");
            }
        }

        private static void RegisterAllLogAssets()
        {
            BreakthroughLog = RegisterLogAsset("ds_log_breakthrough", UILocalization.Get("history_category_breakthrough"), "#C9A86A");
            AwakeningLog    = RegisterLogAsset("ds_log_awakening",    UILocalization.Get("history_category_awakening"), "#7BA7BC");
            ElementLog       = RegisterLogAsset("ds_log_element",       UILocalization.Get("history_category_element"), "#B87A9E");
            FactionLog       = RegisterLogAsset("ds_log_faction",       UILocalization.Get("history_category_sect"), "#7BA67B");
            DisasterLog      = RegisterLogAsset("ds_log_disaster",      UILocalization.Get("history_category_disaster"), "#BC7A5A");
                    DivineLog        = RegisterLogAsset("ds_log_divine",        UILocalization.Get("history_category_god"), "#9E8ABC");
        AnomalyLog       = RegisterLogAsset("ds_log_anomaly",       UILocalization.Get("history_category_anomaly"), "#6A9BC9");
            SystemLog        = RegisterLogAsset("ds_log_system",        UILocalization.Get("history_category_system"), "#8A9AAB");
        }

        private static WorldLogAsset RegisterLogAsset(string id, string localeId, string colorHex)
        {
            try
            {
                if (AssetManager.world_log_library.has(id))
                {
                    return AssetManager.world_log_library.get(id);
                }

                WorldLogAsset asset = new WorldLogAsset
                {
                    id = id,
                    group = GROUP_DS,
                    path_icon = "ui/iconBook",
                    color = ParseColor(colorHex),
                    text_replacer = delegate (WorldLogMessage pMessage, ref string pText)
                    {
                        if (!string.IsNullOrEmpty(pMessage.special1))
                        {
                            pText = pMessage.special1;
                        }
                    }
                };

                return AssetManager.world_log_library.add(asset);
            }
            catch (Exception)
            {
                DSDebug.Warning("[GeneCultivation] History system warning");
                return null;
            }
        }

        public static void LogEvent(string category, string title, string description, string actorName = null, string color = null)
        {
            try
            {
                if (World.world == null) return;

                WorldLogAsset asset = CategoryToAsset(category);
                if (asset == null)
                {
                DSDebug.Verbose("[GeneCultivation] History system verbose");
                    return;
                }

                string logText = title;
                if (!string.IsNullOrEmpty(description))
                {
                    logText = title + " " + description;
                }
                if (!string.IsNullOrEmpty(actorName))
                {
                    logText = actorName + " " + logText;
                }

                WorldLogMessage message = new WorldLogMessage(asset, "", null, null);
                message.special1 = logText;

                message.color_special1 = asset.color;
                if (!string.IsNullOrEmpty(color)) message.color_special_1 = color;

                message.add();

                DSDebug.Verbose("[GeneCultivation] History system verbose");
            }
            catch (Exception)
            {
                DSDebug.Warning("[GeneCultivation] History system warning");
            }
        }

        public static void LogEventWithActor(string category, string title, string description, Actor actor = null, string color = null)
        {
            try
            {
                if (World.world == null) return;

                WorldLogAsset asset = CategoryToAsset(category);
                if (asset == null) return;

                string logText = title;
                if (!string.IsNullOrEmpty(description))
                {
                    logText = title + " " + description;
                }

                WorldLogMessage message = new WorldLogMessage(asset, "", null, null);
                message.special1 = logText;

                if (actor != null)
                {
                    message.unit = actor;
                    message.unit_id = actor.getID();
                    message.location = actor.current_position;
                }

                message.color_special1 = asset.color;
                if (!string.IsNullOrEmpty(color)) message.color_special_1 = color;


                message.add();
            }
            catch (Exception)
            {
                DSDebug.Warning("[GeneCultivation] History system warning");
            }
        }

        private static WorldLogAsset CategoryToAsset(string category)
        {
            if (string.IsNullOrEmpty(category)) return SystemLog;
            switch (category.ToLowerInvariant())
            {
                case "breakthrough": return BreakthroughLog;
                case "awakening":    return AwakeningLog;
                case "element":      return ElementLog;
                case "faction":      return FactionLog;
                case "disaster":     return DisasterLog;
                                case "divine":       return DivineLog;
                case "anomaly":      return AnomalyLog;
                case "system":       return SystemLog;
                default:             return SystemLog;
            }
        }

        private static Color ParseColor(string hex)
        {
            try
            {
                if (ColorUtility.TryParseHtmlString(hex, out Color color))
                {
                    return color;
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] ParseColor 异常: " + dsEx.Message); }
            return Toolbox.color_log_neutral;
        }
    }
}




