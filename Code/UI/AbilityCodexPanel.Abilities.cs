
using System;
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.UI
{
    public partial class AbilityCodexPanel
    {
        private int _abilitySeriesFilter = 1;
        private string _abilityExpandedId;
        private Vector2 _abilityScroll;
        private const int AbilityPageSize = 36;
        private int _abilityPage;
        /// <summary>图鉴名称检索词（中文名 / 英文名 / 条目 id / 系列标签子串匹配，纯规则见 CodexQueryMatcher）。</summary>
        private string _abilityQuery = string.Empty;

        private static readonly string[] SeriesZh =
        {
            "元素系", "兽化系", "肉身系", "感知系", "心智系", "空间系",
            "时间系", "生命系", "死亡系", "命运系", "机械系", "概念系"
        };

        private static readonly string[] SeriesEn =
        {
            "Element", "Beast", "Body", "Perception", "Mind", "Space",
            "Time", "Life", "Death", "Fate", "Machine", "Concept"
        };

        private static readonly Color[] AbilityTierColors =
        {
            new Color(0.62f, 0.66f, 0.72f), new Color(0.55f, 0.72f, 0.86f),
            new Color(0.52f, 0.78f, 0.66f), new Color(0.80f, 0.76f, 0.50f),
            new Color(0.84f, 0.62f, 0.48f), new Color(0.78f, 0.52f, 0.74f),
            new Color(0.94f, 0.80f, 0.38f), new Color(0.68f, 0.90f, 0.96f),
            new Color(0.92f, 0.56f, 0.98f)
        };

        private static bool IsEnglishUI => UILocalization.IsEnglishUI;

        private static string Bi(string pZh, string pEn) => IsEnglishUI ? pEn : pZh;

        private void DrawAbilityFilterPanel()
        {
            DSGUIHelper.ColoredLabel(Bi("已登记传承条目 " + AbilityCodexDb.Count + " 条", AbilityCodexDb.Count + " entries"),
                DSUITheme.BodyText, _currentFontSize - 1);
            GUILayout.Space(SpacingMedium);

            // 名称检索：按中文名 / 英文名 / 条目 id / 系列标签子串过滤，纯规则见 CodexQueryMatcher。
            string clear = Bi("清除", "Clear");
            float clearWidth = Mathf.Min(FilterWidth, CosmicWidgets.PillW(_currentFontSize - 2, clear, 50f));
            bool inline = FilterWidth - clearWidth - SpacingSmall >= UIScale.Px(80f);
            if (inline) GUILayout.BeginHorizontal();
            string prevQuery = _abilityQuery;
            _abilityQuery = GUILayout.TextField(_abilityQuery,
                GUILayout.ExpandWidth(true), GUILayout.Height(UIScale.FitRow(_currentFontSize, 24f, 2f)));
            if (_abilityQuery == null) _abilityQuery = string.Empty;
            if (!string.Equals(prevQuery, _abilityQuery, StringComparison.Ordinal))
            {
                _abilityPage = 0;
                _abilityExpandedId = null;
                _abilityScroll = Vector2.zero;
            }
            GUILayout.Space(SpacingSmall);
            if (SizedButton(clear, _currentFontSize - 2, false, inline ? clearWidth : FilterWidth)
                && !string.IsNullOrEmpty(_abilityQuery))
            {
                _abilityQuery = string.Empty;
                _abilityPage = 0;
                _abilityExpandedId = null;
                _abilityScroll = Vector2.zero;
            }
            if (inline) GUILayout.EndHorizontal();
            GUILayout.Space(SpacingMedium);

            string[] labels = new string[SeriesZh.Length];
            GUIStyle probe = DSGUIStylePool.Label(_currentFontSize - 2, FontStyle.Bold, false);
            float cellMinimum = 0f;
            for (int i = 0; i < labels.Length; i++)
            {
                int count = AbilityCodexDb.BySeries((AbilitySeries)i).Count;
                labels[i] = (IsEnglishUI ? SeriesEn[i] : SeriesZh[i]) + "  (" + count + ")";
                cellMinimum = Mathf.Max(cellMinimum, probe.CalcSize(new GUIContent(labels[i])).x + UIScale.Px(20f));
            }
            int columns = RealmCodexLayout.SeriesColumns(FilterWidth, SpacingSmall, cellMinimum);
            float cellWidth = (FilterWidth - (columns - 1) * SpacingSmall) / columns;
            DrawAbilityFilterButton(0, Bi("全部", "All") + "  (" + AbilityCodexDb.Count + ")", FilterWidth);
            for (int i = 0; i < labels.Length; i += columns)
            {
                GUILayout.Space(SpacingSmall);
                GUILayout.BeginHorizontal();
                for (int j = 0; j < columns; j++)
                {
                    if (j > 0) GUILayout.Space(SpacingSmall);
                    DrawAbilityFilterButton(i + j + 1, labels[i + j], cellWidth);
                }
                GUILayout.EndHorizontal();
            }
            GUILayout.Space(SpacingMedium);
            DSGUIHelper.ColoredLabel(Bi("选择条目查看三段形态、被动与代价", "Select an entry for stages, passive and cost"),
                DSUITheme.SecondaryText, _currentFontSize - 2);
        }

        private void DrawAbilityFilterButton(int pFilter, string text, float width)
        {
            bool on = _abilitySeriesFilter == pFilter;
            if (SizedButton(text, _currentFontSize - 2, on, width))
            {
                if (_abilitySeriesFilter != pFilter)
                {
                    _abilitySeriesFilter = pFilter;
                    _abilityExpandedId = null;
                    _abilityScroll = Vector2.zero;
                    _abilityPage = 0;
                }
            }
        }

        private void DrawTabAbilities()
        {
            GUILayout.Space(4f);
            IReadOnlyList<AbilityCodexEntry> baseList = _abilitySeriesFilter <= 0
                ? AbilityCodexDb.All
                : AbilityCodexDb.BySeries((AbilitySeries)(_abilitySeriesFilter - 1));
            List<AbilityCodexEntry> list = CodexQueryMatcher.Filter(baseList,
                e => e.Name, e => e.NameEn, e => e.Id,
                e => new[] { SeriesNameOf(e.Series) }, _abilityQuery);

            int total = list.Count;
            int pages = total <= AbilityPageSize ? 1 : (total + AbilityPageSize - 1) / AbilityPageSize;
            if (_abilityPage >= pages) _abilityPage = pages - 1;
            if (_abilityPage < 0) _abilityPage = 0;
            int from = _abilityPage * AbilityPageSize;
            int to = Mathf.Min(total, from + AbilityPageSize);
            int font = _currentFontSize - 2;
            float pagerH = pages > 1 ? CosmicWidgets.PillH(font) + SpacingMedium : 0f;
            float listH = Mathf.Max(28f, ContentHeight - 6f - pagerH);

            _abilityScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_abilityScroll,
                new GUILayoutOption[] { GUILayout.ExpandWidth(true), GUILayout.Height(listH) }), GenericScrollArea());

            for (int i = from; i < to; i++) DrawAbilityRow(list[i]);

            if (total == 0)
            {
                DSGUIHelper.ColoredLabel(Bi("没有匹配「" + _abilityQuery + "」的条目", "No entries match \"" + _abilityQuery + "\""),
                    DSUITheme.SecondaryText, _currentFontSize - 2);
            }

            Code.UI.DSUIScroll.End();

            if (pages > 1) DrawAbilityPager(pages);
        }

        private void DrawAbilityPager(int pPages)
        {
            GUILayout.Space(SpacingMedium);
            int font = _currentFontSize - 2;
            string prev = Bi("‹ 上一页", "< Prev"), next = Bi("下一页 ›", "Next >");
            string count = (_abilityPage + 1) + "/" + pPages;
            GUIStyle style = DSGUIStylePool.Label(font, FontStyle.Normal, false, TextAnchor.MiddleCenter);
            float countW = style.CalcSize(new GUIContent(count)).x + 2f * SpacingSmall;
            float buttonW = (_listArea.width - countW) * 0.5f;
            bool compact = buttonW < Mathf.Max(CosmicWidgets.PillW(font, prev), CosmicWidgets.PillW(font, next));
            GUILayout.BeginHorizontal();
            if (PillBtnFill(compact ? "<" : prev, font) && _abilityPage > 0)
            {
                _abilityPage--;
                _abilityScroll = Vector2.zero;
                _abilityExpandedId = null;
            }
            GUILayout.Label(count, style, GUILayout.Width(countW), GUILayout.Height(CosmicWidgets.PillH(font)));
            if (PillBtnFill(compact ? ">" : next, font) && _abilityPage < pPages - 1)
            {
                _abilityPage++;
                _abilityScroll = Vector2.zero;
                _abilityExpandedId = null;
            }
            GUILayout.EndHorizontal();
        }

        private void DrawAbilityRow(AbilityCodexEntry pEntry)
        {
            bool expanded = _abilityExpandedId == pEntry.Id;
            string tierName = TierNameOf(pEntry);
            string number = "#" + NumberOf(pEntry).ToString("000");
            string name = DisplayNameOf(pEntry);
            string arrow = expanded ? "▼" : "▶";
            int small = Mathf.Max(9, _currentFontSize - 3);
            FontStyle weight = expanded ? FontStyle.Bold : FontStyle.Normal;
            GUIStyle indexStyle = DSGUIStylePool.Label(small, FontStyle.Bold, false, TextAnchor.MiddleLeft);
            GUIStyle nameStyle = DSGUIStylePool.Label(_currentFontSize, weight, true, TextAnchor.MiddleLeft);
            GUIStyle tierStyle = DSGUIStylePool.Label(small, FontStyle.Normal, true, TextAnchor.MiddleRight);
            float gap = Mathf.Min(12f, UIScale.Px(8f));
            // Layout 事件没有最终行宽，预留滚动条后按本页可用宽度决定行高。
            float available = ListWidth;
            float left = Mathf.Min(available * 0.28f, indexStyle.CalcSize(new GUIContent("#888")).x + gap * 2.5f);
            float right = Mathf.Min(available * 0.17f, gap * 2f + nameStyle.fontSize);
            float textWidth = available - left - right;
            RealmCodexLayout.SplitLabel(textWidth, gap,
                Mathf.Ceil(nameStyle.CalcSize(new GUIContent(name)).x), DSUIText.Height(name, nameStyle, textWidth) + 2f,
                Mathf.Ceil(tierStyle.CalcSize(new GUIContent(tierName)).x), DSUIText.Height(tierName, tierStyle, textWidth) + 2f,
                out UiBox title, out UiBox meta);
            float rowH = Mathf.Max(42f, meta.Bottom + 2f * SpacingMedium);
            Rect rowRect = GUILayoutUtility.GetRect(0f, rowH, GUILayout.ExpandWidth(true), GUILayout.Height(rowH));
            CosmicWidgets.CardRow(rowRect, expanded);
            float x = rowRect.x + left;
            float y = rowRect.center.y - meta.Bottom * 0.5f;
            float indexW = Mathf.Max(1f, left - gap * 1.5f);
            Label2(new Rect(rowRect.x + gap, rowRect.y, indexW, rowH), number,
                CosmicWidgets.FitLabel(small, FontStyle.Bold, TextAnchor.MiddleLeft, number, indexW),
                expanded ? CosmicCanvas.GoldBright : CosmicCanvas.GoldDim);
            Label2(new Rect(x, y, title.W, title.H), name, nameStyle, DSUITheme.TitleText);
            if (meta.Y > 0f) tierStyle = DSGUIStylePool.Label(small, FontStyle.Normal, true, TextAnchor.MiddleLeft);
            Label2(new Rect(x + meta.X, y + meta.Y, meta.W, meta.H), tierName, tierStyle, DSUITheme.SecondaryText);
            Label2(new Rect(rowRect.xMax - right, rowRect.y, right, rowH), arrow,
                CosmicWidgets.FitLabel(small, FontStyle.Normal, TextAnchor.MiddleCenter, arrow, right), CosmicCanvas.Gold);

            if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && rowRect.Contains(Event.current.mousePosition))
            {
                _abilityExpandedId = expanded ? null : pEntry.Id;
                Event.current.Use();
            }

            if (expanded)
            {
                GUILayout.Space(SpacingSmall);
                DrawAbilityDetail(pEntry);
            }
            GUILayout.Space(SpacingMedium);
        }

        private void DrawAbilityDetail(AbilityCodexEntry pEntry)
        {
            GUILayout.BeginVertical(CosmicWidgets.PanelStyle());
            DrawMetricPair(SeriesNameOf(pEntry.Series), AbilityQuality.QualityLabel(pEntry),
                CosmicCanvas.GoldBright, _currentFontSize);
            string hierarchy = AbilityHierarchy.SummaryLine(pEntry);
            if (!string.IsNullOrEmpty(hierarchy))
            {
                GUILayout.Space(SpacingSmall);
                DSGUIHelper.ColoredLabel(hierarchy, DSUITheme.SecondaryText, _currentFontSize - 2);
            }
            DrawSeparator();
            if (!IsEnglishUI)
            {
                if (!string.IsNullOrEmpty(pEntry.Appraisal))
                {
                    DSGUIHelper.ColoredLabel("「" + pEntry.Appraisal + "」", CosmicCanvas.Gold,
                        _currentFontSize, FontStyle.Italic);
                    GUILayout.Space(SpacingMedium);
                }

                DrawAbilityField(Bi("机制", "Mechanism"), pEntry.Mechanism);
                DrawAbilityField(Bi("画面", "Scene"), pEntry.Scene);
                DrawAbilityField(Bi("代价", "Cost"), pEntry.CostText);
                DrawAbilityField(Bi("克制", "Counter"), pEntry.Counter);
                DrawAbilityField(Bi("注", "Note"), pEntry.Note);
            }
            else
            {
                // 非中文界面：条目长文本仅中文源，改显英文数值摘要，避免界面漏出中文。
                DrawAbilityField("Stats", AbilityCodexDisplay.EnglishSummary(pEntry));
            }

            CodexSkillSet set = AbilityCodexSkills.Of(pEntry);
            if (set == null || IsEnglishUI) { GUILayout.EndVertical(); return; }

            DrawSeparator();
            string prevStageGate = null;
            for (int order = 1; order <= 3; order++)
            {
                if (order > 1) GUILayout.Space(SpacingLarge);
                DrawSkillStage(set.StageAt(order), ref prevStageGate);
            }

            DrawSeparator();
            Sprite passiveIcon = GeneIconCache.Get(AbilityCodexGenes.PrimaryGeneOf(pEntry));
            DrawAbilityField(Bi("被动", "Passive"), set.Passive, passiveIcon);
            DrawAbilityField(Bi("被动说明", "Passive detail"), set.PassiveDesc);
            DrawAbilityField(Bi("触发", "Trigger"), set.Trigger);
            DrawAbilityField(Bi("连携", "Combo"), set.Combo);
            DrawAbilityField(Bi("连携说明", "Combo detail"), set.ComboDesc);
            DrawAbilityField(Bi("机制读数", "Mechanism read"), set.MechanismRead);

            GUILayout.EndVertical();
        }

        private void DrawSkillStage(CodexSkillStage pStage, ref string pPrevGate)
        {
            Color color = AbilityTierColors[Mathf.Clamp(pStage.TargetTier - 1, 0, AbilityTierColors.Length - 1)];
            string order = pStage.Order == 1 ? Bi("一段", "Stage 1")
                : pStage.Order == 2 ? Bi("二段", "Stage 2") : Bi("三段", "Stage 3");
            DSGUIHelper.ColoredLabel(order + " · " + pStage.TierName + "  " + pStage.Name,
                color, _currentFontSize, FontStyle.Bold);
            if (!string.IsNullOrEmpty(pStage.Desc))
            {
                GUILayout.Space(SpacingSmall);
                DSGUIHelper.ColoredLabel(pStage.Desc, DSUITheme.BodyText, _currentFontSize - 2);
            }
            string gate = pStage.RealmGate;
            if (!string.IsNullOrEmpty(pStage.YearsGate) && pStage.YearsGate != "—")
                gate = string.IsNullOrEmpty(gate) ? pStage.YearsGate : gate + " / " + pStage.YearsGate;
            if (!string.IsNullOrEmpty(gate))
            {
                if (gate != pPrevGate)
                {
                    GUILayout.Space(SpacingSmall);
                    DSGUIHelper.ColoredLabel(gate, DSUITheme.SecondaryText, _currentFontSize - 3);
                }
                pPrevGate = gate;
            }
        }

        private void DrawAbilityField(string pLabel, string pValue, Sprite pIcon = null)
        {
            if (string.IsNullOrEmpty(pValue)) return;
            int font = _currentFontSize - 2;
            GUIStyle header = DSGUIStylePool.Label(font, FontStyle.Bold, true);
            float iconSize = UIScale.Px(14f);
            float iconSpace = pIcon == null ? 0f : iconSize + SpacingSmall;
            float column = Mathf.Max(5f * header.fontSize, header.CalcSize(new GUIContent(pLabel)).x + iconSpace);
            float width = CodexCardWidth;
            float bodyWidth = RealmCodexLayout.FieldBodyWidth(width, SpacingMedium, column, 12f * header.fontSize);
            bool inline = bodyWidth < width;
            if (inline) GUILayout.BeginHorizontal();
            if (pIcon != null)
            {
                if (!inline) GUILayout.BeginHorizontal();
                DrawFieldIcon(GUILayoutUtility.GetRect(iconSize, iconSize,
                    GUILayout.Width(iconSize), GUILayout.Height(iconSize)), pIcon);
                GUILayout.Space(SpacingSmall);
            }
            DSGUIHelper.ColoredLabel(pLabel, CosmicCanvas.Gold, font, FontStyle.Bold,
                GUILayout.Width(Mathf.Max(1f, (inline ? column : width) - iconSpace)));
            if (!inline && pIcon != null) GUILayout.EndHorizontal();
            GUILayout.Space(inline ? SpacingMedium : SpacingSmall);
            DSGUIHelper.ColoredLabel(pValue, DSUITheme.BodyText, font, FontStyle.Normal, GUILayout.Width(bodyWidth));
            if (inline) GUILayout.EndHorizontal();
            GUILayout.Space(SpacingMedium);
        }

        private static void DrawFieldIcon(Rect pRect, Sprite pSprite)
        {
            if (pSprite == null) return;
            Texture2D tex = pSprite.texture;
            if (tex == null) return;
            Rect tr = pSprite.textureRect;
            Rect uv = new Rect(tr.x / tex.width, tr.y / tex.height, tr.width / tex.width, tr.height / tex.height);
            Color old = GUI.color;
            GUI.color = Color.white;
            GUI.DrawTextureWithTexCoords(pRect, tex, uv);
            GUI.color = old;
        }

        private static string DisplayNameOf(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return string.Empty;
            if (IsEnglishUI && !string.IsNullOrEmpty(pEntry.NameEn)) return pEntry.NameEn;
            return pEntry.Name ?? string.Empty;
        }

        private static int NumberOf(AbilityCodexEntry pEntry)
        {
            if (pEntry == null || string.IsNullOrEmpty(pEntry.Id) || pEntry.Id.Length <= 7) return 0;
            int value;
            return int.TryParse(pEntry.Id.Substring(7), out value) ? value : 0;
        }

        private static string TierNameOf(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return string.Empty;
            // 图鉴条目静态信息：初始阶位（单位持有后可在品质封顶内自进化逐阶 +1）· 条目自带品质。
            string tierText = pEntry.Tier + Bi("阶", "T");
            return tierText + " · " + AbilityQuality.QualityLabel(pEntry);
        }

        private static string ChainNameOf(AbilityCodexEntry pEntry)
        {
            return pEntry != null ? AbilityQuality.GradeOf(pEntry) : string.Empty;
        }

        private static string SeriesNameOf(AbilitySeries pSeries)
        {
            int index = (int)pSeries;
            if (index < 0 || index >= SeriesZh.Length) return string.Empty;
            return IsEnglishUI ? SeriesEn[index] : SeriesZh[index];
        }
    }
}
