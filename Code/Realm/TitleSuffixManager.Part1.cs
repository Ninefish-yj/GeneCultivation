// ============================================================
// 文件: TitleSuffixManager.Part1.cs
// 职责: TitleSuffixManager 称号渲染与命名清理分部（v0.48.1 机械拆分）
// ============================================================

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
        /// <summary>
        /// v0.47.1：把基因id的等级后缀（_1/_2/_3/_4）统一映射到词干表的 _2 key。
        /// 比如 gene_ess_psychic_4 → gene_ess_psychic_2，保证所有等级的基因都用同一套词干。
        /// </summary>
        private static string NormalizeGeneIdForStem(string geneId)
        {
            if (string.IsNullOrEmpty(geneId)) return geneId;
            // 找最后一个 _数字 的位置
            int lastUnderscore = geneId.LastIndexOf('_');
            if (lastUnderscore <= 0) return geneId;
            string suffix = geneId.Substring(lastUnderscore + 1);
            // 检查后缀是不是纯数字（1-4）
            int num;
            if (int.TryParse(suffix, out num) && num >= 1 && num <= 4)
            {
                // 把最后一个 _数字 替换成 _2
                return geneId.Substring(0, lastUnderscore) + "_2";
            }
            return geneId;
        }

        /// <summary>缓存基因称号</summary>
        private static void SetElementTitle(Actor actor, string title)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            try
            {
                if (ActorDataAccessor.GetData(actor).custom_data_string == null) return;
                ActorDataAccessor.GetData(actor).custom_data_string[ELEMENT_TITLE_KEY] = title ?? "";
                InvalidateDisplayName(actor);   // v0.47.0：称号变化 → 展示名失效
            }
            catch { }
        }

        /// <summary>组织职位称号词（队长及以上）</summary>

        // ============================================================
        //  内部方法
        // ============================================================

        /// <summary>剥掉我们的前缀和后缀（供 setName Prefix 调用，存档前清理）</summary>
        /// <remarks>兼容旧存档：旧存档里的名字可能带旧后缀，此方法能正确剥掉</remarks>
        public static string StripOurDecorations(string name)
        {
            if (string.IsNullOrEmpty(name)) return name;
            string result = name.Trim();

            // 1. 剥掉结尾的"-境界后缀"
            int lastDash = result.LastIndexOf('-');
            if (lastDash > 0)
            {
                string possibleSuffix = result.Substring(lastDash + 1).Trim();
                // 检查是否是已知的境界后缀
                for (int t = 1; t <= 13; t++)
                {
                    if (UILocalization.GetTierName(t) == possibleSuffix)
                    {
                        result = result.Substring(0, lastDash).Trim();
                        break;
                    }
                }
            }

            // 2. 剥掉开头的标签前缀（v0.28.49：可能是"称号 · 境界"或单个标签）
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

        /// <summary>
        /// v0.26.56：按"该单位当前的展示称号"精确剥掉名字里残留的称号前缀。
        /// 场景：getName() 返回的是展示名（"神名 - 本名-超限级"），一旦被外部 setName 写回存档，
        /// 旧逻辑只认"≤10 字符且不含空格的称号"，遇到含空格/较长的神名（如 Vine-Binder God）剥不掉，
        /// 下次展示再拼一次就变成"神名 - 神名 - 本名"，越叠越长。
        /// </summary>
        public static string StripOurDecorations(string name, Actor actor)
        {
            string result = StripOurDecorations(name);
            if (actor == null || string.IsNullOrEmpty(result)) return result;
            try
            {
                string title = GetDisplayTitle(actor);
                if (string.IsNullOrEmpty(title)) return result;
                // 反复剥：兼容已经被叠加过的旧名字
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
                    // v0.26.82：兼容"只写了称号的一部分"的脏名（如 神名东段 + · + 别的模组加的境界名）：
                    // 例 title="镇宇天王 · 镇宇之神"、name="镇宇天王 · 静念境" → 剥掉首段"镇宇天王 · " 只剩"静念境"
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
            catch { }
            return result;
        }
        /// <summary>从名称中提取基础名称（兼容旧存档，保留用于迁移）</summary>
        public static string ExtractBaseName(string fullName)
        {
            if (string.IsNullOrEmpty(fullName)) return fullName;
            // 直接调用 StripOurDecorations，逻辑统一
            return StripOurDecorations(fullName);
        }

        /// <summary>
        /// v0.26.57：读档后清洗"被外部写进存档的展示名"。
        /// 场景：其他模组读 getName() 拿到的是展示名（"称号 - 本名-境界名"），若它把该字符串
        /// setName 写进存档，名字就会被污染并逐次叠加。这里一次性把存档名剥回本名。
        /// 直接改 ActorData.name（不走 setName，避免递归与额外副作用）。
        /// </summary>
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
                    catch (Exception) { }
                }
                if (fixedCount > 0)
                {
                    DSDebug.Warning($"[GeneCultivation] 已清洗 {fixedCount} 个被写入存档的展示名（剥回本名）");
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[GeneCultivation] 名字清洗跳过: " + e.Message);
            }
            return fixedCount;
        }
        /// <summary>
        /// v0.26.77：清洗**亚种名**里被写入的展示装饰。
        /// 旧版用 actor.getName()（展示名）拼「XX之裔」，会得到
        /// "神名 - 本名-超神级之裔" 这种脏名字；这里统一剥回纯本名再拼。
        /// </summary>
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
                    // v0.26.79：亚种名应当只含「称号/神名」——旧脏名形如
                    // "东方神名 · 西方神名 - 本名-超神级"，取 " - " 之前那段作为称号保留
                    int sep = raw.IndexOf(" - ");
                    if (sep > 0)
                    {
                        string titlePart = raw.Substring(0, sep).Trim();
                        int dot = titlePart.IndexOf(" · ");
                        if (dot > 0) titlePart = titlePart.Substring(0, dot).Trim();   // 东西神名混用 → 只留东方名
                        clean = titlePart;
                    }
                    if (string.IsNullOrEmpty(clean)) clean = StripOurDecorations(raw);
                    if (string.IsNullOrEmpty(clean)) continue;
                    string rebuilt = clean + suffix;
                    if (rebuilt != sub.data.name)
                    {
                        try { Code.Data.SystemManagerExtensions.SetName(sub, rebuilt); fixedCount++; } catch (Exception) { }
                    }
                }
                if (fixedCount > 0)
                {
                    DSDebug.Warning($"[GeneCultivation] 已清洗 {fixedCount} 个亚种名（去掉写入的称号/境界装饰）");
                }
            }
            catch (Exception e) { DSDebug.Verbose("[GeneCultivation] 亚种名清洗跳过: " + e.Message); }
            return fixedCount;
        }
        /// <summary>取单位纯本名（剥掉称号/境界装饰；供列表/统计等需要本名的展示使用，不改存档）（v0.18.57）</summary>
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
            catch
            {
                return actor != null ? actor.getName() : "";
            }
        }
    }
}
