// ============================================================
// 原版基因·桥接来源面板（v0.18.2 新增）——三系统桥接的显性展示层
//
//  让玩家直接看到：单位携带的原版基因 → 正在支撑的染色体/标签亲和，
//  不再只是隐性数值（原版基因系统"看得见摸得着"）。
//
//  纯展示：数据来自 GeneContributionCollector / GeneAffinityBridge 缓存，
//  全部只读；样式走 DSGUIStylePool + GUI.color（性能规范）。
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Realm.Prototype;

namespace Code.UI
{
    /// <summary>原版基因桥接来源的 UI 组件（静态绘制，无状态）</summary>
    public static class VanillaGenePanel
    {
        /// <summary>
        /// 左栏紧凑入口：原版基因总数 + 前3支撑标签（无基因显示占位提示）。
        /// 返回是否绘制了实际内容。
        /// </summary>
        public static bool DrawSourceLine(Actor actor)
        {
            var contributions = GeneContributionCollector.Collect(actor);
            bool en = UILocalization.CurrentLanguage == "en";
            if (contributions == null || contributions.Count == 0)
            {
                GUI.color = new Color(0.5f, 0.5f, 0.5f);
                GUILayout.Label(en ? "No vanilla genes on subspecies" : UILocalization.Get("bridge_no_genes"), DSGUIStylePool.Label(9, FontStyle.Normal, true));
                GUI.color = Color.white;
                return false;
            }

            string topTags = GeneContributionCollector.TopTagsSummary(contributions);
            GUI.color = new Color(0.6f, 0.85f, 0.75f);
            GUILayout.Label(en
                ? "Vanilla genes: " + contributions.Count + "  ->  " + topTags
                : string.Format(UILocalization.Get("bridge_source_line"), contributions.Count, topTags),
                DSGUIStylePool.Label(9, FontStyle.Normal, true));
            GUI.color = Color.white;
            return true;
        }
    }
}
