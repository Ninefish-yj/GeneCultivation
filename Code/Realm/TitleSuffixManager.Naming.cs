
using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using Code.Data;
using Code.Core;
using Code.UI;

namespace Code.Realm
{
    public static partial class TitleSuffixManager
    {
        private static string NormalizeGeneIdForStem(string geneId)
        {
            if (string.IsNullOrEmpty(geneId)) return geneId;
            int lastUnderscore = geneId.LastIndexOf('_');
            if (lastUnderscore <= 0) return geneId;
            string suffix = geneId.Substring(lastUnderscore + 1);
            int num;
            if (int.TryParse(suffix, out num) && num >= 1 && num <= 6)
            {
                return geneId.Substring(0, lastUnderscore) + "_2";
            }
            return geneId;
        }

        private static void SetElementTitle(Actor actor, string title)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            try
            {
                if (ActorDataAccessor.GetData(actor).custom_data_string == null) return;
                ActorDataAccessor.GetData(actor).custom_data_string[ELEMENT_TITLE_KEY] = title ?? "";
                InvalidateDisplayName(actor);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("TitleSuffix", __safeEx); }
        }



        public static string StripOurDecorations(string name)
        {
            if (string.IsNullOrEmpty(name)) return name;
            string result = name.Trim();

            int lastDash = result.LastIndexOf('-');
            if (lastDash > 0)
            {
                string possibleSuffix = result.Substring(lastDash + 1).Trim();
                for (int t = 1; t <= 13; t++)
                {
                    if (UILocalization.GetTierName(t) == possibleSuffix)
                    {
                        result = result.Substring(0, lastDash).Trim();
                        break;
                    }
                }
            }

            int sepIndex = result.IndexOf(" - ", StringComparison.Ordinal);
            if (sepIndex > 0 && sepIndex < result.Length - 3)
            {
                string prefix = result.Substring(0, sepIndex);
                bool isTierTag = false;
                for (int t = 1; t <= 13; t++)
                {
                    string tierName = UILocalization.GetTierName(t);
                    if (string.IsNullOrEmpty(tierName)) continue;
                    if (prefix == tierName || prefix.EndsWith(" · " + tierName, StringComparison.Ordinal)) { isTierTag = true; break; }
                }
                if (!string.IsNullOrEmpty(prefix) && (isTierTag || (prefix.Length <= 20 && !prefix.Contains(" - "))))
                {
                    result = result.Substring(sepIndex + 3).Trim();
                }
            }

            return result;
        }

        public static string StripOurDecorations(string name, Actor actor)
        {
            string result = StripOurDecorations(name);
            if (actor == null || string.IsNullOrEmpty(result)) return result;
            try
            {
                string title = GetDisplayTitle(actor);
                if (string.IsNullOrEmpty(title)) return result;
                for (int guard = 0; guard < 6; guard++)
                {
                    string trimmed = result.TrimStart();
                    if (trimmed.StartsWith(title + " - ", StringComparison.Ordinal))
                    {
                        result = trimmed.Substring(title.Length + 3).Trim();
                        continue;
                    }
                    if (trimmed.StartsWith(title + "-", StringComparison.Ordinal))
                    {
                        result = trimmed.Substring(title.Length + 1).Trim();
                        continue;
                    }
                    int segSep = title.IndexOf(" · ", StringComparison.Ordinal);
                    if (segSep > 0)
                    {
                        string firstSeg = title.Substring(0, segSep);
                        if (trimmed.StartsWith(firstSeg + " · ", StringComparison.Ordinal))
                        {
                            result = trimmed.Substring(firstSeg.Length + 3).Trim();
                            continue;
                        }
                    }
                    break;
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("TitleSuffix", __safeEx); }
            return result;
        }
        public static string ExtractBaseName(string fullName)
        {
            if (string.IsNullOrEmpty(fullName)) return fullName;
            return StripOurDecorations(fullName);
        }

        public static int SanitizeStoredNames()
        {
            int fixedCount = 0;
            try
            {
                if (World.world?.units == null) return 0;
                var units = World.world.units.units_only_alive;
                if (units == null) return 0;
                for (int i = 0; i < units.Count; i++)
                {
                    var actor = units[i];
                    if (actor == null || !actor.isAlive()) continue;
                    try
                    {
                        var data = ActorDataAccessor.GetData(actor);
                        if (data?.name == null) continue;
                        string clean = StripOurDecorations(data.name, actor);
                        if (!string.IsNullOrEmpty(clean) && clean != data.name)
                        {
                            Code.Data.SystemManagerExtensions.SetName(data, clean);
                            fixedCount++;
                        }
                    }
                    catch (System.Exception __safeEx) { Code.Core.Safe.Report("TitleSuffix", __safeEx); }
                }
                if (fixedCount > 0)
                {
                    DSDebug.Warning($"[GeneCultivation] 已清洗 {fixedCount} 个被写入存档的展示名（剥回本名）");
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("TitleSuffix", e); }
            return fixedCount;
        }
        public static int SanitizeSubspeciesNames()
        {
            int fixedCount = 0;
            try
            {
                if (World.world?.subspecies == null) return 0;
                foreach (var sub in World.world.subspecies)
                {
                    if (sub?.data?.name == null) continue;
                    string raw = sub.data.name;
                    string suffix = "";
                    if (raw.EndsWith("之裔")) { suffix = "之裔"; raw = raw.Substring(0, raw.Length - 2); }
                    string clean = null;
                    int sep = raw.IndexOf(" - ");
                    if (sep > 0)
                    {
                        string titlePart = raw.Substring(0, sep).Trim();
                        int dot = titlePart.IndexOf(" · ");
                        if (dot > 0) titlePart = titlePart.Substring(0, dot).Trim();
                        clean = titlePart;
                    }
                    if (string.IsNullOrEmpty(clean)) clean = StripOurDecorations(raw);
                    if (string.IsNullOrEmpty(clean)) continue;
                    string rebuilt = clean + suffix;
                    if (rebuilt != sub.data.name)
                    {
                        Code.Core.Safe.Run("TitleSuffix", () => { Code.Data.SystemManagerExtensions.SetName(sub, rebuilt); fixedCount++; });
                    }
                }
                if (fixedCount > 0)
                {
                    DSDebug.Warning($"[GeneCultivation] 已清洗 {fixedCount} 个亚种名（去掉写入的称号/境界装饰）");
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("TitleSuffix", e); }
            return fixedCount;
        }
        public static string GetBaseName(Actor actor)
        {
            try
            {
                if (actor == null) return "";
                var data = ActorDataAccessor.GetData(actor);
                if (data == null) return "";
                string baseName = StripOurDecorations(data.name);
                return string.IsNullOrEmpty(baseName) ? data.name : baseName;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("TitleSuffix", __safeEx); return actor != null ? actor.getName() : ""; }
        }
    }
}
