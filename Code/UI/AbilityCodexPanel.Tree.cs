// ============================================================
// 文件: AbilityCodexPanel.Tree.cs
// 职责: 「超能树」页签——按 体系 → 十二系 → 条目 → 三段进化 的层级浏览
// 说明: 取代旧 PrototypeWindow 的缩放画布；树形结构直接对应新图鉴数据。
// ============================================================

using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.UI
{
    public partial class AbilityCodexPanel
    {
        private readonly bool[] _treeSeriesOpen = new bool[12];
        private string _treeSelectedId;
        private Vector2 _treeScroll;

        /// <summary>左栏：树的阅读说明与当前展开状态</summary>
        private void DrawAbilityTreeInfoPanel()
        {
            DSGUIHelper.ColoredLabel(Bi("体系 → 十二系 → 条目 → 三段进化",
                "System → 12 series → entries → 3 stages"), DSUITheme.BodyText, _currentFontSize - 1);
            GUILayout.Space(6f);
            DSGUIHelper.ColoredLabel(Bi("每行依次显示一段、二段、三段名称；点击条目查看完整详情。",
                "Each row shows stage 1/2/3 names. Click an entry for full detail."),
                DSUITheme.SecondaryText, _currentFontSize - 2);
            GUILayout.Space(8f);
            int open = 0;
            for (int i = 0; i < _treeSeriesOpen.Length; i++)
                if (_treeSeriesOpen[i]) open++;
            DSGUIHelper.ColoredLabel(Bi("已展开：", "Expanded: ") + open + " / 12",
                DSUITheme.AccentBlue, _currentFontSize - 1);
            GUILayout.Space(6f);
            DSGUIHelper.ColoredLabel(Bi("条目 396 · 三段共 1188 形态",
                "396 entries · 1188 stages"), DSUITheme.SecondaryText, _currentFontSize - 2);
        }

        /// <summary>右栏：可折叠的十二系树</summary>
        private void DrawTabAbilityTree()
        {
            GUILayout.Space(4f);
            _treeScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_treeScroll,
                new GUILayoutOption[] { GUILayout.ExpandWidth(true), GUILayout.Height(ContentHeight - 24f) }), GenericScrollArea());

            for (int i = 0; i < 12; i++) DrawAbilityTreeSeries((AbilitySeries)i);

            Code.UI.DSUIScroll.End();
        }

        private void DrawAbilityTreeSeries(AbilitySeries pSeries)
        {
            int index = (int)pSeries;
            IReadOnlyList<AbilityCodexEntry> list = AbilityCodexDb.BySeries(pSeries);
            string label = (_treeSeriesOpen[index] ? "▼ " : "▶ ") + SeriesNameOf(pSeries) + "  (" + list.Count + ")";
            if (GUILayout.Button(label, GUILayout.ExpandWidth(true)))
                _treeSeriesOpen[index] = !_treeSeriesOpen[index];

            if (!_treeSeriesOpen[index]) return;
            for (int i = 0; i < list.Count; i++) DrawAbilityTreeRow(list[i], i == list.Count - 1);
            GUILayout.Space(4f);
        }

        private void DrawAbilityTreeRow(AbilityCodexEntry pEntry, bool pLast)
        {
            CodexSkillSet set = AbilityCodexSkills.Of(pEntry);
            string line = "　" + (pLast ? "└ " : "├ ") + "[" + TierNameOf(pEntry) + "] " + DisplayNameOf(pEntry);
            if (set != null)
            {
                line += "　" + set.StageAt(1).Name;
                if (!string.IsNullOrEmpty(set.StageAt(2).Name)) line += " ─ " + set.StageAt(2).Name;
                if (!string.IsNullOrEmpty(set.StageAt(3).Name)) line += " ─ " + set.StageAt(3).Name;
            }

            bool selected = _treeSelectedId == pEntry.Id;
            if (GUILayout.Button((selected ? "◆ " : "") + line, GUILayout.ExpandWidth(true)))
                _treeSelectedId = selected ? null : pEntry.Id;

            if (selected) DrawAbilityDetail(pEntry);
        }
    }
}
