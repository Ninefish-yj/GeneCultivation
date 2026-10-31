// ============================================================
// 单位窗口·头像旁基因加成小面板（v0.26.16 新增）
//
//  在单位头像右侧显示基因加成摘要（攻/防/速/生命/能量上限），
//  数值口径与 GeneExpressionSystem 个体效果一致（GeneBoostSummary
//  行 1~5 同源），只读不写。凡人（未觉醒）与无加成时隐藏。
//  每次 showStatsRows 刷新时更新文本，切单位自动重绑。
// ============================================================

using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using Code.Core;
using Code.Realm;

namespace Code.UI
{
    /// <summary>单位窗口头像右侧基因加成小面板（uGUI 静态组件，无状态）</summary>
    [HarmonyLib.HarmonyPatch(typeof(UnitWindow), "showStatsRows")]
    public static class UnitAvatarBoostPanel
    {
        private const string PanelName = "DS_AvatarBoostPanel";
        private const float PanelWidth = 118f;
        private const float PanelHeight = 48f;
        private const float AvatarOffsetX = 6f;
        private const float AvatarOffsetY = -6f;

        private static RectTransform _panel;
        private static Text[] _rows = new Text[3];
        /// <summary>v0.26.22：只有单位窗的「基因」页签处于激活态时才显示（用户要求：别的位置不要露）</summary>
        private static bool _tabActive;

        [HarmonyLib.HarmonyPostfix]
        public static void Postfix(UnitWindow __instance)
        {
            try
            {
                if (!_tabActive)
                {
                    Hide();
                    return;
                }
                Show(__instance);
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 头像加成面板异常: " + e.Message);
            }
        }

        /// <summary>
        /// 页签激活态同步（由 UnitGeneTab.Refresh 调用）：只有「基因」页签激活才显示。
        /// 换单位/切页签/关窗都会走到这里，保证面板不会在其它页签残留。
        /// </summary>
        public static void SetTabActive(UnitWindow window, bool active)
        {
            _tabActive = active;
            try
            {
                if (!active)
                {
                    Hide();
                    return;
                }
                Show(window);
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 头像加成面板页签同步异常: " + e.Message);
            }
        }

        /// <summary>建/复用面板并刷新三行（调用方负责页签门禁）</summary>
        private static void Show(UnitWindow window)
        {
            Actor actor = UnitWindowIntegration.GetUnitActor(window);
            if (actor == null || !actor.isAlive() || Data.CultivationData.GetRealmTier(actor) <= 0)
            {
                Hide();
                return;
            }
            var avatar = GetAvatar(window);
            if (avatar == null)
            {
                Hide();
                return;
            }
            EnsurePanel(avatar.transform);
            if (_panel == null)
            {
                Hide();
                return;
            }
            _panel.gameObject.SetActive(true);
            Refresh(actor);
        }

        /// <summary>反射取原版头像元素（UiUnitAvatarElement，私有字段）</summary>
        private static UiUnitAvatarElement GetAvatar(UnitWindow window)
        {
            try
            {
                var f = typeof(UnitWindow).GetField("_avatar_element",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                return f?.GetValue(window) as UiUnitAvatarElement;
            }
            catch
            {
                return null;
            }
        }

        private static void EnsurePanel(Transform avatarParent)
        {
            if (_panel != null) return;
            Transform existing = avatarParent.Find(PanelName);
            if (existing != null)
            {
                _panel = existing as RectTransform ?? existing.GetComponent<RectTransform>();
                BindRows(existing);
                return;
            }

            GameObject go = new GameObject(PanelName, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(avatarParent, false);
            _panel = go.GetComponent<RectTransform>();

            RectTransform avatarRt = avatarParent as RectTransform;
            float avatarW = avatarRt != null && avatarRt.rect.width > 1f ? avatarRt.rect.width : 64f;
            _panel.anchorMin = new Vector2(0f, 0.5f);
            _panel.anchorMax = new Vector2(0f, 0.5f);
            _panel.pivot = new Vector2(0f, 0.5f);
            _panel.sizeDelta = new Vector2(PanelWidth, PanelHeight);
            _panel.anchoredPosition = new Vector2(avatarW + AvatarOffsetX, AvatarOffsetY);
            _panel.localScale = Vector3.one;

            Image bg = go.GetComponent<Image>();
            bg.color = new Color(0.08f, 0.09f, 0.12f, 0.82f);
            bg.raycastTarget = false;

            float[] yPos = { -7f, -21f, -35f };
            for (int i = 0; i < 3; i++)
            {
                _rows[i] = CreateText(go.transform, "row" + i, yPos[i]);
            }
        }

        private static void BindRows(Transform parent)
        {
            for (int i = 0; i < 3; i++)
            {
                Transform row = parent.Find("row" + i);
                _rows[i] = row != null ? row.GetComponent<Text>() : null;
            }
        }

        private static Text CreateText(Transform parent, string name, float y)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(-8f, 13f);
            rt.anchoredPosition = new Vector2(0f, y);
            rt.localScale = Vector3.one;

            Text t = go.GetComponent<Text>();
            t.font = LocalizedTextManager.current_font;
            t.fontSize = 9;
            t.color = new Color(0.82f, 0.87f, 0.92f);
            t.alignment = TextAnchor.MiddleLeft;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.supportRichText = true;
            return t;
        }

        /// <summary>刷新三行：攻/防、速/生命、能量上限（个体效果，与 GeneBoostSummary 同口径）</summary>
        private static void Refresh(Actor actor)
        {
            bool en = UILocalization.CurrentLanguage == "en";
            float atk = GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.AttackBonus);
            float def = GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.DefenseBonus);
            float spd = GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.SpeedBonus);
            float hp = GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.HealthBonus);
            float enMax = GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.EnergyMaxBonus);

            string gA = en ? "ATK" : UILocalization.Get("boost_gene_atk");
            string gD = en ? "DEF" : UILocalization.Get("boost_gene_def");
            string gS = en ? "SPD" : UILocalization.Get("boost_gene_spd");
            string gH = en ? "HP" : UILocalization.Get("boost_gene_hp");
            string gE = en ? "EN" : UILocalization.Get("boost_gene_enmax");

            if (atk + def + spd + hp + enMax <= 0.0005f)
            {
                string none = en ? "Gene dormant" : UILocalization.Get("boost_none");
                _rows[0].text = none;
                _rows[1].text = "";
                _rows[2].text = "";
                return;
            }

            _rows[0].text = Cell(gA, atk) + "  " + Cell(gD, def);
            _rows[1].text = Cell(gS, spd) + "  " + Cell(gH, hp);
            _rows[2].text = Cell(gE, enMax);
        }

        private static string Cell(string label, float v)
        {
            return label + " <color=#E6C94F>+" + (v * 100f).ToString("F0") + "%</color>";
        }

        private static void Hide()
        {
            if (_panel != null) _panel.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// v0.26.22：页签切换钩子——切到别的页签立刻收起头像加成面板。
    /// 只靠 showStatsRows/Refresh 无法感知"切走页签"（它们只在开窗/换单位时触发）。
    /// </summary>
    [HarmonyLib.HarmonyPatch(typeof(WindowMetaTabButtonsContainer), "startTabAction")]
    public static class UnitAvatarBoostPanelTabSyncPatch
    {
        [HarmonyLib.HarmonyPostfix]
        public static void Postfix(WindowMetaTabButtonsContainer __instance, WindowMetaTab pTab)
        {
            try
            {
                if (__instance == null) return;
                var window = __instance.GetComponentInParent<UnitWindow>();
                if (window == null) return;
                UnitAvatarBoostPanel.SetTabActive(window, pTab != null && pTab.name == UnitGeneTab.TabName);
            }
            catch { }
        }
    }
}
