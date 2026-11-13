// ============================================================
// 文件: GeneDetailPanel.cs
// 模组: 基因修炼 (GeneCultivation)
// 职责: 选中基因详情面板——用原版 KeyValueFieldStats 预制体画出整齐的属性列表
// 位置: 克隆的 GeneEditor 顶部（染色体列表上方）
// 原理: 选中基因后，在 GeneEditor 根下创建一个详情面板，
//       每行一个 KeyValueFieldStats 预制体，左边图标+属性名，右边属性值
// ============================================================

using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using Code.Realm.Genome;

namespace Code.UI
{
    /// <summary>选中基因详情面板（KeyValueFieldStats 风格）</summary>
    public static class GeneDetailPanel
    {
        private static GameObject _panelRoot;           // 详情面板根物体
        private static VerticalLayoutGroup _vlg;          // 垂直布局组
        private static GeneAsset _lastShownGene;          // 上一次显示的基因
        private static List<KeyValueField> _rows = new List<KeyValueField>();
        private static KeyValueField _rowPrefab;           // KeyValueFieldStats 预制体缓存

        /// <summary>每帧调用，检测选中基因变化并刷新详情面板</summary>
        public static void Tick(GeneEditor editor)
        {
            if (editor == null) return;
            try
            {
                // 获取当前选中的位点和基因
                var selLocus = AccessTools.Field(typeof(GeneEditor), "_selected_locus").GetValue(editor)
                               as LocusElement;
                if (selLocus == null)
                {
                    // 没有选中位点 → 隐藏详情面板
                    if (_panelRoot != null && _panelRoot.activeSelf)
                        _panelRoot.SetActive(false);
                    _lastShownGene = null;
                    return;
                }

                var gene = selLocus.getGeneAsset();
                if (gene == null)
                {
                    if (_panelRoot != null && _panelRoot.activeSelf)
                        _panelRoot.SetActive(false);
                    _lastShownGene = null;
                    return;
                }

                // 基因没变 → 不刷新
                if (gene == _lastShownGene && _panelRoot != null && _panelRoot.activeSelf)
                    return;

                // 刷新详情面板
                EnsurePanel(editor);
                RefreshRows(gene);
                _lastShownGene = gene;
                if (_panelRoot != null && !_panelRoot.activeSelf)
                    _panelRoot.SetActive(true);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[GeneCultivation][GeneDetail] Tick 失败: " + e.Message);
            }
        }

        /// <summary>确保详情面板已创建（在 GeneEditor 根下）</summary>
        private static void EnsurePanel(GeneEditor editor)
        {
            if (_panelRoot != null) return;
            try
            {
                // 加载 KeyValueFieldStats 预制体
                if (_rowPrefab == null)
                    _rowPrefab = Resources.Load<KeyValueField>("ui/KeyValueFieldStats");

                // 创建详情面板根物体
                _panelRoot = new GameObject("[GC]GeneDetailPanel", typeof(RectTransform));
                var rt = _panelRoot.GetComponent<RectTransform>();
                rt.SetParent(editor.transform, false);
                // 放在最前面（第一个子物体），显示在染色体列表上方
                rt.SetAsFirstSibling();

                // 添加背景
                var bg = _panelRoot.AddComponent<Image>();
                bg.color = new Color(0.1f, 0.1f, 0.15f, 0.9f);

                // 添加垂直布局组
                _vlg = _panelRoot.AddComponent<VerticalLayoutGroup>();
                _vlg.spacing = 2f;
                _vlg.padding = new RectOffset(6, 6, 6, 6);
                _vlg.childControlWidth = true;
                _vlg.childControlHeight = true;
                _vlg.childForceExpandWidth = true;
                _vlg.childForceExpandHeight = false;

                // 添加内容大小适配器
                var fitter = _panelRoot.AddComponent<ContentSizeFitter>();
                fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
                fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[GeneCultivation][GeneDetail] EnsurePanel 失败: " + e.Message);
            }
        }

        /// <summary>刷新属性行</summary>
        private static void RefreshRows(GeneAsset gene)
        {
            if (gene == null) return;
            if (_rowPrefab == null) return;

            // 获取基因的属性（half stats = 单个基因的属性加成）
            var stats = gene.getHalfStats();
            if (stats == null) return;

            // 收集非隐藏属性（正/负分开）
            var positives = new List<BaseStatsContainer>();
            var negatives = new List<BaseStatsContainer>();
            foreach (var c in stats.getList())
            {
                if (c.asset == null || c.asset.hidden) continue;
                if (c.value > 0f) positives.Add(c);
                else if (c.value < 0f) negatives.Add(c);
            }
            // 按 sort_rank 排序
            positives.Sort((a, b) => b.asset.sort_rank.CompareTo(a.asset.sort_rank));
            negatives.Sort((a, b) => b.asset.sort_rank.CompareTo(a.asset.sort_rank));

            // 计算需要的行数
            int need = positives.Count + negatives.Count;
            // 确保行数足够
            while (_rows.Count < need)
            {
                var row = UnityEngine.Object.Instantiate(_rowPrefab, _vlg.transform, false);
                _rows.Add(row);
            }
            // 隐藏多余的行
            for (int i = 0; i < _rows.Count; i++)
            {
                _rows[i].gameObject.SetActive(i < need);
            }

            // 填充属性行
            int idx = 0;
            foreach (var c in positives) SetRow(_rows[idx++], c);
            foreach (var c in negatives) SetRow(_rows[idx++], c);
        }

        /// <summary>设置一行属性</summary>
        private static void SetRow(KeyValueField row, BaseStatsContainer c)
        {
            try
            {
                var asset = c.asset;
                string id = asset.getLocaleID();
                string name = LocalizedTextManager.getText(id);
                if (asset.show_as_percents) name += " %";

                float val = c.value;
                if (asset.tooltip_multiply_for_visual_number != 1f)
                    val *= asset.tooltip_multiply_for_visual_number;
                string valStr = val.ToText();
                if (asset.show_as_percents) valStr += "%";
                if (val > 0f) valStr = "+" + valStr;

                // 颜色：正绿负红
                string color = val > 0f ? "#43FF43" : "#FB2C21";
                row.name_text.text = Toolbox.coloredText(name, color);
                row.value.text = Toolbox.coloredText(valStr, color);

                // 设置图标（先简化：隐藏图标，只显示文字）
                if (row.icon != null)
                {
                    row.icon.enabled = false;
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[GeneCultivation][GeneDetail] SetRow 失败: " + e.Message);
            }
        }

        /// <summary>隐藏面板（会话结束时调用）</summary>
        public static void Hide()
        {
            if (_panelRoot != null) _panelRoot.SetActive(false);
            _lastShownGene = null;
        }
    }
}
