using System;
using System.Collections.Generic;
using Code.Data;
using Code.Sect;
using UnityEngine;

namespace Code.UI
{
    public partial class AbilityCodexPanel
    {
        private void DrawOrgSelector(List<SectData> pOrgs, float pWidth)
        {
            int font = _currentFontSize - 2;
            float used = 0f;
            GUILayout.BeginHorizontal();
            foreach (SectData org in pOrgs)
            {
                float width = CosmicWidgets.PillW(font, org.Name, 92f);
                if (used > 0f && used + SpacingSmall + width > pWidth)
                {
                    GUILayout.EndHorizontal();
                    GUILayout.Space(SpacingSmall);
                    GUILayout.BeginHorizontal();
                    used = 0f;
                }
                if (used > 0f)
                {
                    GUILayout.Space(SpacingSmall);
                    used += SpacingSmall;
                }
                if (PillBtn(org.Name, font, org.Id == _selectedSectId, 92f))
                {
                    _selectedSectId = org.Id;
                    _orgSubTab = 0;
                }
                used += width;
            }
            GUILayout.EndHorizontal();
        }

        private void DrawOrgTabs(float pWidth)
        {
            GUIStyle style = DSGUIStylePool.Label(_currentFontSize - 2, FontStyle.Bold, true, TextAnchor.MiddleCenter);
            float gap = UIScale.Px(5f);
            float iconSize = Mathf.Round(UIScale.Px(22f));
            float minWidth = UIScale.Px(88f);
            var labels = new GUIContent[OrgSubTabKeys.Length];
            for (int i = 0; i < labels.Length; i++)
            {
                labels[i] = new GUIContent(UILocalization.Get(OrgSubTabKeys[i]));
                minWidth = Mathf.Max(minWidth, style.CalcSize(labels[i]).x + iconSize + 4f * gap);
            }
            // Layout 和 Repaint 依据同一个可用宽度选列，避免 GUILayout 的占位矩形影响行数。
            int columns = OrgTabLayout.Columns(pWidth, minWidth, gap);
            float cellWidth = (pWidth + gap) / columns - gap;
            float height = iconSize + 2f * gap;
            foreach (GUIContent label in labels)
                height = Mathf.Max(height, style.CalcHeight(label, Mathf.Max(1f, cellWidth - iconSize - 4f * gap)) + 2f * gap);
            float total = (height + gap) * (labels.Length / columns) - gap;
            Rect area = GUILayoutUtility.GetRect(10f, total, GUILayout.ExpandWidth(true), GUILayout.Height(total));
            float stride = (area.width + gap) / columns;
            for (int i = 0; i < labels.Length; i++)
            {
                Rect cell = new Rect(area.x + (i % columns) * stride, area.y + (i / columns) * (height + gap), stride - gap, height);
                if (Event.current.type == EventType.Repaint)
                    DrawOrgTab(cell, i, labels[i], style, iconSize, gap);
                if (GUI.Button(cell, GUIContent.none, GUIStyle.none)) _orgSubTab = i;
            }
        }

        private void DrawOrgTab(Rect pCell, int pIndex, GUIContent pLabel, GUIStyle pStyle, float pSize, float pGap)
        {
            string path = "ui/org_icons/" + OrgSubTabKeys[pIndex];
            Sprite icon = GeneIconCache.GetUiIcon(path);
            if (icon == null || icon.texture == null)
                throw new InvalidOperationException("组织页签图标缺失 " + path);
            bool active = _orgSubTab == pIndex;
            bool hover = pCell.Contains(Event.current.mousePosition);
            Color edge = active ? DSUITheme.AccentGold : hover ? DSUITheme.BorderLight : DSUITheme.BorderDark;
            Color fill = active ? DSUITheme.CardBgActive : hover ? DSUITheme.HoverBg : DSUITheme.InputBg;
            DSUIRoundArt.DrawRound(pCell, edge, pGap * 1.6f, 10);
            DSUIRoundArt.DrawRound(new Rect(pCell.x + 1f, pCell.y + 1f, pCell.width - 2f, pCell.height - 2f),
                fill, pGap * 1.6f - 1f, 10);
            float labelWidth = Mathf.Min(pStyle.CalcSize(pLabel).x + pGap, pCell.width - pSize - 3f * pGap);
            float x = Mathf.Round(pCell.center.x - (pSize + pGap + labelWidth) * 0.5f);
            DrawFieldIcon(new Rect(x, Mathf.Round(pCell.center.y - pSize * 0.5f), pSize, pSize), icon);
            Color saved = GUI.color;
            GUI.color = active ? DSUITheme.AccentGold : hover ? DSUITheme.TitleText : DSUITheme.BodyText;
            GUI.Label(new Rect(x + pSize + pGap, pCell.y, labelWidth, pCell.height), pLabel, pStyle);
            GUI.color = saved;
        }
    }
}
