// ============================================================
// 单位窗口·头像旁基因加成小面板（v0.47.7：改成图片样式，图标+数字）
//
//  在单位头像右侧显示基因加成摘要，
//  风格和原版单位窗口一致：小图标 + 数字
// ============================================================

using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using Code.Core;
using Code.Realm;

namespace Code.UI
{
    /// <summary>单位窗口头像右侧基因加成小面板（图片样式：图标+数字）</summary>
    [HarmonyLib.HarmonyPatch(typeof(UnitWindow), "showStatsRows")]
    public static class UnitAvatarBoostPanel
    {
        private const string PanelName = "DS_AvatarBoostPanel_v2";
        private const string LegacyPanelName = "DS_AvatarBoostPanel";   // v0.47.40：旧自定义样式残留，加载时清掉
        private const float PanelWidth = 100f;
        private const float PanelHeight = 72f;
        private const float AvatarOffsetX = 6f;
        private const float AvatarOffsetY = -6f;

        private static RectTransform _panel;
        private static Sprite _rowSprite;   // v0.47.40：原版式深灰圆角行底
        private static Image[] _iconImages = new Image[5];
        private static Text[] _valueTexts = new Text[5];

        /// <summary>v0.26.22：只有单位窗的「基因」页签处于激活态时才显示</summary>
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

        /// <summary>页签激活态同步</summary>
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

        /// <summary>建/复用面板并刷新</summary>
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

        /// <summary>反射取原版头像元素</summary>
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
        private static void EnsureRowSprite()
        {
            if (_rowSprite == null)
            {
                Texture2D tex = UiTextures.RoundedRect(120, 16, 0.45f, Color.white);
                _rowSprite = Sprite.Create(tex, new Rect(0f, 0f, 120f, 16f), new Vector2(0.5f, 0.5f), 100f);
            }
        }


        private static void EnsurePanel(Transform avatarParent)
        {
            
            // v0.47.40：清掉旧样式残留节点
            try { var legacy = avatarParent.Find(LegacyPanelName); if (legacy != null) UnityEngine.Object.Destroy(legacy.gameObject); } catch (Exception) { }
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
            // v0.47.43：行高跟随真实字号（UI 缩放后 9pt 可能变 18px，固定 13px 会文字重叠）
            int fs = Code.Core.GeneCultivationConfig.ScaleFont(9);
            float rowH = fs + 5f;
            float panelH = rowH * 5f + 10f;
            _panel.sizeDelta = new Vector2(PanelWidth * Mathf.Max(1f, fs / 9f), panelH);
            _panel.anchoredPosition = new Vector2(avatarW + AvatarOffsetX, AvatarOffsetY);
            _panel.localScale = Vector3.one;

            Image bg = go.GetComponent<Image>();
            bg.enabled = false;   // v0.47.40：不再画自定义深蓝底，改由每行自己的圆角底
            bg.raycastTarget = false;
            EnsureRowSprite();

            // v0.47.40：原版式样——每行一条独立深灰圆角底 + 左侧色点 + 右侧橙色数值
            float[] yPos = new float[5];
            for (int i = 0; i < 5; i++) yPos[i] = -(5f + i * (rowH + 1f));
            Color[] iconColors = {
                new Color(0.90f, 0.40f, 0.40f),   // 攻击
                new Color(0.40f, 0.70f, 0.90f),   // 防御
                new Color(0.60f, 0.90f, 0.40f),   // 速度
                new Color(0.90f, 0.70f, 0.40f),   // 生命
                new Color(0.70f, 0.50f, 0.90f),   // 能量
            };

            for (int i = 0; i < 5; i++)
            {
                GameObject rowGo = new GameObject("row" + i, typeof(RectTransform), typeof(Image));
                rowGo.transform.SetParent(go.transform, false);
                RectTransform rowRt = rowGo.GetComponent<RectTransform>();
                rowRt.anchorMin = new Vector2(0f, 1f);
                rowRt.anchorMax = new Vector2(0f, 1f);
                rowRt.pivot = new Vector2(0f, 1f);
                rowRt.sizeDelta = new Vector2(_panel.sizeDelta.x, rowH);
                rowRt.anchoredPosition = new Vector2(0f, yPos[i]);
                rowRt.localScale = Vector3.one;
                Image rowBg = rowGo.GetComponent<Image>();
                rowBg.sprite = _rowSprite;
                rowBg.color = new Color(0.23f, 0.24f, 0.25f, 0.92f);
                rowBg.raycastTarget = false;

                GameObject iconGo = new GameObject("icon", typeof(RectTransform), typeof(Image));
                iconGo.transform.SetParent(rowGo.transform, false);
                RectTransform iconRt = iconGo.GetComponent<RectTransform>();
                iconRt.anchorMin = new Vector2(0f, 0.5f);
                iconRt.anchorMax = new Vector2(0f, 0.5f);
                iconRt.pivot = new Vector2(0f, 0.5f);
                iconRt.sizeDelta = new Vector2(fs - 2f, fs - 2f);
                iconRt.anchoredPosition = new Vector2(3f, 0f);
                iconRt.localScale = Vector3.one;
                _iconImages[i] = iconGo.GetComponent<Image>();
                _iconImages[i].color = iconColors[i];
                _iconImages[i].raycastTarget = false;

                GameObject textGo = new GameObject("text", typeof(RectTransform), typeof(Text));
                textGo.transform.SetParent(rowGo.transform, false);
                RectTransform textRt = textGo.GetComponent<RectTransform>();
                textRt.anchorMin = new Vector2(1f, 0f);
                textRt.anchorMax = new Vector2(1f, 1f);
                textRt.pivot = new Vector2(1f, 0.5f);
                textRt.sizeDelta = new Vector2(Mathf.Max(30f, _panel.sizeDelta.x * 0.45f), 0f);
                textRt.anchoredPosition = new Vector2(-3f, 0f);
                textRt.localScale = Vector3.one;
                _valueTexts[i] = textGo.GetComponent<Text>();
                _valueTexts[i].font = LocalizedTextManager.current_font;
                _valueTexts[i].fontSize = fs;
                _valueTexts[i].color = new Color(0.96f, 0.72f, 0.25f);
                _valueTexts[i].alignment = TextAnchor.MiddleRight;
                _valueTexts[i].horizontalOverflow = HorizontalWrapMode.Overflow;
                _valueTexts[i].verticalOverflow = VerticalWrapMode.Overflow;
                _valueTexts[i].raycastTarget = false;
                _valueTexts[i].supportRichText = true;
            };

            for (int i = 0; i < 5; i++)
            {
                // 小图标（色块代替）
                GameObject iconGo = new GameObject("icon" + i, typeof(RectTransform), typeof(Image));
                iconGo.transform.SetParent(go.transform, false);
                RectTransform iconRt = iconGo.GetComponent<RectTransform>();
                iconRt.anchorMin = new Vector2(0f, 1f);
                iconRt.anchorMax = new Vector2(0f, 1f);
                iconRt.pivot = new Vector2(0f, 1f);
                iconRt.sizeDelta = new Vector2(12f, 12f);
                iconRt.anchoredPosition = new Vector2(4f, yPos[i]);
                iconRt.localScale = Vector3.one;
                _iconImages[i] = iconGo.GetComponent<Image>();
                _iconImages[i].color = iconColors[i];
                _iconImages[i].raycastTarget = false;

                // 数值文字
                GameObject textGo = new GameObject("text" + i, typeof(RectTransform), typeof(Text));
                textGo.transform.SetParent(go.transform, false);
                RectTransform textRt = textGo.GetComponent<RectTransform>();
                textRt.anchorMin = new Vector2(0f, 1f);
                textRt.anchorMax = new Vector2(1f, 1f);
                textRt.pivot = new Vector2(0f, 1f);
                textRt.sizeDelta = new Vector2(-20f, 13f);
                textRt.anchoredPosition = new Vector2(18f, yPos[i] + 1f);
                textRt.localScale = Vector3.one;
                _valueTexts[i] = textGo.GetComponent<Text>();
                _valueTexts[i].font = LocalizedTextManager.current_font;
                _valueTexts[i].fontSize = fs;
                _valueTexts[i].color = new Color(0.9f, 0.85f, 0.6f);
                _valueTexts[i].alignment = TextAnchor.MiddleLeft;
                _valueTexts[i].horizontalOverflow = HorizontalWrapMode.Overflow;
                _valueTexts[i].verticalOverflow = VerticalWrapMode.Overflow;
                _valueTexts[i].raycastTarget = false;
                _valueTexts[i].supportRichText = true;
            }
        }

        private static void BindRows(Transform parent)
        {
            for (int i = 0; i < 5; i++)
            {
                Transform row = parent.Find("row" + i);
                Transform icon = row != null ? row.Find("icon") : null;
                Transform text = row != null ? row.Find("text") : null;
                _iconImages[i] = icon != null ? icon.GetComponent<Image>() : null;
                _valueTexts[i] = text != null ? text.GetComponent<Text>() : null;
            }
        }

        /// <summary>刷新五行：攻/防/速/生命/能量上限</summary>
        private static void Refresh(Actor actor)
        {
            float atk = GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.AttackBonus);
            float def = GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.DefenseBonus);
            float spd = GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.SpeedBonus);
            float hp = GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.HealthBonus);
            float enMax = GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.EnergyMaxBonus);

            float[] values = { atk, def, spd, hp, enMax };

            for (int i = 0; i < 5; i++)
            {
                _valueTexts[i].text = "+" + (values[i] * 100f).ToString("F0") + "%";
                // 数值为0的话变淡
                _valueTexts[i].color = values[i] > 0.0005f
                    ? new Color(0.96f, 0.72f, 0.25f)   // 原版数值橙
                    : new Color(0.55f, 0.55f, 0.55f);
                _iconImages[i].color = values[i] > 0.0005f 
                    ? new Color(_iconImages[i].color.r, _iconImages[i].color.g, _iconImages[i].color.b, 1f)
                    : new Color(_iconImages[i].color.r, _iconImages[i].color.g, _iconImages[i].color.b, 0.3f);
            }
        }

        private static void Hide()
        {
            if (_panel != null) _panel.gameObject.SetActive(false);
        }
    }

    /// <summary>页签切换钩子</summary>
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
