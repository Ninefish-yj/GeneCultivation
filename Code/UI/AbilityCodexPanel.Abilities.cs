// ============================================================
// 文件: AbilityCodexPanel.Abilities.cs
// 职责: 「超能」页签——12 系筛选、396 条只读浏览、三段形态与七维度详情
// ============================================================

using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.UI
{
    public partial class AbilityCodexPanel
    {
        private int _abilitySeriesFilter = 1;   // 0=全部，1~12 对应 AbilitySeries 顺序
        private string _abilityExpandedId;
        private Vector2 _abilityScroll;
        /// <summary>v0.59.39：分页（每页 36 条），避免"全部"视图一次布局 396 行。</summary>
        private const int AbilityPageSize = 36;
        private int _abilityPage;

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

        // 超能阶 1~9（F~SSS 的视觉色）
        private static readonly Color[] AbilityTierColors =
        {
            new Color(0.62f, 0.66f, 0.72f), new Color(0.55f, 0.72f, 0.86f),
            new Color(0.52f, 0.78f, 0.66f), new Color(0.80f, 0.76f, 0.50f),
            new Color(0.84f, 0.62f, 0.48f), new Color(0.78f, 0.52f, 0.74f),
            new Color(0.94f, 0.80f, 0.38f), new Color(0.68f, 0.90f, 0.96f),
            new Color(0.92f, 0.56f, 0.98f)
        };

        private static bool IsEnglishUI => UILocalization.CurrentLanguage == "en";

        private static string Bi(string pZh, string pEn) => IsEnglishUI ? pEn : pZh;

        /// <summary>左栏：十二系筛选列表</summary>
        private void DrawAbilityFilterPanel()
        {
            DSGUIHelper.ColoredLabel(Bi("十二系 × 33 条，共 396 条", "12 series × 33 = 396 entries"),
                DSUITheme.BodyText, _currentFontSize - 1);
            GUILayout.Space(6f);
            DrawAbilityFilterButton(0, Bi("全部", "All"), AbilityCodexDb.Count);
            for (int i = 0; i < 12; i++)
            {
                int count = AbilityCodexDb.BySeries((AbilitySeries)i).Count;
                DrawAbilityFilterButton(i + 1, IsEnglishUI ? SeriesEn[i] : SeriesZh[i], count);
            }
            GUILayout.Space(8f);
            DSGUIHelper.ColoredLabel(Bi("选择条目查看三段形态、被动与代价", "Select an entry for stages, passive and cost"),
                DSUITheme.SecondaryText, _currentFontSize - 2);
        }

        private void DrawAbilityFilterButton(int pFilter, string pLabel, int pCount)
        {
            bool on = _abilitySeriesFilter == pFilter;
            string text = (on ? "● " : "") + pLabel + "  (" + pCount + ")";
            // v0.59.23：13 个筛选按钮改胶囊（选中为主金色底），原来全是默认皮肤
            if (PillBtnFill(text, _currentFontSize - 2, on))
            {
                if (_abilitySeriesFilter != pFilter)
                {
                    _abilitySeriesFilter = pFilter;
                    _abilityExpandedId = null;
                    _abilityScroll = Vector2.zero;
                    _abilityPage = 0;   // v0.59.39：换系列回到第一页，避免停在空页
                }
            }
        }

        /// <summary>右栏：当前系列的条目列表（点击展开详情）</summary>
        private void DrawTabAbilities()
        {
            GUILayout.Space(4f);
            IReadOnlyList<AbilityCodexEntry> list = _abilitySeriesFilter <= 0
                ? AbilityCodexDb.All
                : AbilityCodexDb.BySeries((AbilitySeries)(_abilitySeriesFilter - 1));

            // v0.59.39：分页。原来"全部"视图一次把 396 条全丢给 IMGUI 布局+绘制，
            // 手机上一开图鉴就掉帧。分页后每帧最多 36 行，绘制成本与条目总数解耦。
            int total = list.Count;
            int pages = total <= AbilityPageSize ? 1 : (total + AbilityPageSize - 1) / AbilityPageSize;
            if (_abilityPage >= pages) _abilityPage = pages - 1;
            if (_abilityPage < 0) _abilityPage = 0;
            int from = _abilityPage * AbilityPageSize;
            int to = Mathf.Min(total, from + AbilityPageSize);
            // v0.59.39：翻页条高度跟随字号倍率，避免大字号下压出面板底部
            float pagerH = pages > 1 ? CosmicWidgets.PillH(_currentFontSize - 2) + 10f : 0f;
            float listH = ContentHeight - 24f - pagerH;

            _abilityScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_abilityScroll,
                new GUILayoutOption[] { GUILayout.ExpandWidth(true), GUILayout.Height(listH) }), GenericScrollArea());

            for (int i = from; i < to; i++) DrawAbilityRow(list[i]);

            Code.UI.DSUIScroll.End();

            if (pages > 1) DrawAbilityPager(pages);
        }

        /// <summary>v0.59.39：翻页条（上一页 / 页码 / 下一页），只在总条数超过一页时出现。</summary>
        private void DrawAbilityPager(int pPages)
        {
            GUILayout.Space(4f);
            GUILayout.BeginHorizontal();
            if (PillBtnFill(Bi("‹ 上一页", "< Prev"), _currentFontSize - 2, false) && _abilityPage > 0)
            {
                _abilityPage--;
                _abilityScroll = Vector2.zero;
                _abilityExpandedId = null;
            }
            DSGUIHelper.ColoredLabel(
                Bi("第 " + (_abilityPage + 1) + "/" + pPages + " 页", "page " + (_abilityPage + 1) + "/" + pPages),
                DSUITheme.SecondaryText, _currentFontSize - 2);
            if (PillBtnFill(Bi("下一页 ›", "Next >"), _currentFontSize - 2, false) && _abilityPage < pPages - 1)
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
            float rowH = UIScale.AtLeast(36f, _currentFontSize, 12f);   // v0.59.17：行高跟随字体倍率
            Rect rowRect = GUILayoutUtility.GetRect(0f, rowH, GUILayout.ExpandWidth(true));

            // v0.59.22：无圆角纯色块 + 方角描边 → 与阶位图鉴/排行榜同源的圆角玻璃卡 + 左侧竖条
            CosmicWidgets.CardRow(rowRect, expanded);

            // 序号（荧光）
            GUIStyle idxStyle = DSGUIStylePool.Label(Mathf.Max(9, _currentFontSize - 3), FontStyle.Bold, false, TextAnchor.MiddleLeft);
            GUI.color = DSUITheme.AccentLime;
            GUI.Label(new Rect(rowRect.x + UIScale.Px(10f), rowRect.y, UIScale.Px(46f), rowRect.height), "#" + NumberOf(pEntry).ToString("000"), idxStyle);

            // 名称
            GUIStyle nameStyle = DSGUIStylePool.Label(_currentFontSize, expanded ? FontStyle.Bold : FontStyle.Normal, false, TextAnchor.MiddleLeft);
            GUI.color = DSUITheme.TitleText;
            GUI.Label(new Rect(rowRect.x + UIScale.Px(60f), rowRect.y, Mathf.Max(UIScale.Px(60f), rowRect.width - UIScale.Px(170f)), rowRect.height), DisplayNameOf(pEntry), nameStyle);

            // 阶位标签（右）
            GUIStyle tierStyle = DSGUIStylePool.Label(Mathf.Max(9, _currentFontSize - 3), FontStyle.Normal, false, TextAnchor.MiddleRight);
            GUI.color = DSUITheme.SecondaryText;
            GUI.Label(new Rect(rowRect.xMax - UIScale.Px(104f), rowRect.y, UIScale.Px(84f), rowRect.height), "[" + tierName + "]", tierStyle);

            // 展开三角（最右）
            GUIStyle triStyle = DSGUIStylePool.Label(_currentFontSize, FontStyle.Bold, false, TextAnchor.MiddleRight);
            GUI.color = DSUITheme.AccentLime;
            GUI.Label(new Rect(rowRect.xMax - UIScale.Px(16f), rowRect.y, UIScale.Px(12f), rowRect.height), expanded ? "▼" : "▶", triStyle);
            GUI.color = Color.white;

            if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && rowRect.Contains(Event.current.mousePosition))
            {
                _abilityExpandedId = expanded ? null : pEntry.Id;
                Event.current.Use();
            }

            if (expanded) DrawAbilityDetail(pEntry);
            GUILayout.Space(3f);
        }

        private void DrawAbilityDetail(AbilityCodexEntry pEntry)
        {
            GUILayout.BeginVertical(CosmicWidgets.PanelStyle());
            // v0.59.22：详情标题改区块标题（左金色竖条 + 加粗），与其它页签层级一致
            float __dh = Mathf.Max(20f, DSGUIStylePool.LineH(13));
            Rect __dr = GUILayoutUtility.GetRect(10f, __dh, GUILayout.ExpandWidth(true), GUILayout.Height(__dh));
            CosmicWidgets.BlockTitle(__dr, "#" + NumberOf(pEntry).ToString("000") + "  " + DisplayNameOf(pEntry)
                + "  ·  " + SeriesNameOf(pEntry.Series) + "  ·  " + TierNameOf(pEntry), CosmicCanvas.Gold);

            DrawAbilityField(Bi("机制", "Mechanism"), pEntry.Mechanism);
            DrawAbilityField(Bi("画面", "Scene"), pEntry.Scene);
            DrawAbilityField(Bi("代价", "Cost"), pEntry.CostText);
            DrawAbilityField(Bi("克制", "Counter"), pEntry.Counter);
            DrawAbilityField(Bi("注", "Note"), pEntry.Note);

            CodexSkillSet set = AbilityCodexSkills.Of(pEntry);
            if (set == null) { GUILayout.EndVertical(); return; }

            DSGUIHelper.Separator();
            for (int order = 1; order <= 3; order++) DrawSkillStage(set.StageAt(order));

            DSGUIHelper.Separator();
            DrawAbilityField(Bi("被动", "Passive"), set.Passive);
            DrawAbilityField(Bi("被动说明", "Passive detail"), set.PassiveDesc);
            DrawAbilityField(Bi("触发", "Trigger"), set.Trigger);
            DrawAbilityField(Bi("连携", "Combo"), set.Combo);
            DrawAbilityField(Bi("连携说明", "Combo detail"), set.ComboDesc);
            DrawAbilityField(Bi("机制读数", "Mechanism read"), set.MechanismRead);

            GUILayout.EndVertical();
        }

        private void DrawSkillStage(CodexSkillStage pStage)
        {
            Color color = AbilityTierColors[Mathf.Clamp(pStage.TargetTier - 1, 0, AbilityTierColors.Length - 1)];
            string order = pStage.Order == 1 ? Bi("一段", "Stage 1")
                : pStage.Order == 2 ? Bi("二段", "Stage 2") : Bi("三段", "Stage 3");
            DSGUIHelper.ColoredLabel(order + " · " + pStage.TierName + "  " + pStage.Name,
                color, _currentFontSize, FontStyle.Bold);
            if (!string.IsNullOrEmpty(pStage.Desc))
                DSGUIHelper.ColoredLabel(pStage.Desc, DSUITheme.BodyText, _currentFontSize - 2);
            string gate = pStage.RealmGate;
            if (!string.IsNullOrEmpty(pStage.YearsGate) && pStage.YearsGate != "—")
                gate = string.IsNullOrEmpty(gate) ? pStage.YearsGate : gate + " / " + pStage.YearsGate;
            if (!string.IsNullOrEmpty(gate))
                DSGUIHelper.ColoredLabel(gate, DSUITheme.SecondaryText, _currentFontSize - 3);
            GUILayout.Space(4f);
        }

        private void DrawAbilityField(string pLabel, string pValue)
        {
            if (string.IsNullOrEmpty(pValue)) return;
            DSGUIHelper.ColoredLabel(pLabel + "：" + pValue, DSUITheme.BodyText, _currentFontSize - 2);
            GUILayout.Space(2f);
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
            CodexSkillSet set = AbilityCodexSkills.Of(pEntry);
            if (set != null && !string.IsNullOrEmpty(set.TierName)) return set.TierName;
            return pEntry != null ? pEntry.Tier + Bi("阶", "T") : string.Empty;
        }

        private static string SeriesNameOf(AbilitySeries pSeries)
        {
            int index = (int)pSeries;
            if (index < 0 || index >= SeriesZh.Length) return string.Empty;
            return IsEnglishUI ? SeriesEn[index] : SeriesZh[index];
        }
    }
}
