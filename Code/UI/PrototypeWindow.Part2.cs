// ============================================================
// 文件: PrototypeWindow.Part2.cs
// 职责: PrototypeWindow 机械拆分第 2 部分（v0.48.0）
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Realm.Prototype;

namespace Code.UI
{
    public partial class PrototypeWindow
    {

        #region 详情卡
        /// <summary>右下详情卡（v0.26.45）：内容可滚动、按文字实测高度顺序排版；卡体在树区内贴右下</summary>
        private void DrawDetailCard(Rect pTreeArea)
        {
            float cardW = Mathf.Min(430f, Screen.width * 0.34f);
            float cardH = Mathf.Min(360f, Mathf.Max(200f, pTreeArea.height - 32f));
            Rect card = new Rect(Screen.width - cardW - 16f, pTreeArea.yMax - cardH - 16f, cardW, cardH);
            GUI.DrawTexture(card, _cardBgTex);
            DrawBorder(card, DSUITheme.BorderLight);

            // 卡内滚动区：内容按字体倍率给足高度，滚动条负责其余
            Rect inner = new Rect(card.x + 8f, card.y + 8f, card.width - 16f, card.height - 16f);
            float contentH = Mathf.Max(inner.height, 260f * Mathf.Max(1f, Code.Core.GeneCultivationConfig.UiFontScale));
            // v0.26.95：触控滚动（GUI 版 BeginScrollView，inner 即屏幕坐标视口）
            _detailScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.BeginGui(inner, _detailScroll, new Rect(0f, 0f, inner.width - 16f, contentH)), inner);

            // 展示对象：点击选中的节点（无选中 → 当前超能）
            ProtoTreeNode shown = null;
            if (!string.IsNullOrEmpty(_focusNodeId)) shown = _layout != null ? _layout.GetNode(_focusNodeId) : null;
            if (shown == null || shown.Def == null)
            {
                var proto = PrototypeRegistry.GetForActor(_selectedActor);
                shown = proto != null && _layout != null ? _layout.GetNode(proto.Id) : null;
            }

            if (shown == null)
            {
                GUI.color = DSUITheme.SecondaryText;
                string noProto = GetText("proto_no_prototype", "尚未觉醒超能。觉醒时将根据原版基因定相超能。");
                Code.UI.DSUIText.Draw(new Rect(6f, 6f, inner.width - 20f,
                    Code.UI.DSUIText.Height(noProto, _descStyle, inner.width - 20f)), noProto, _descStyle);
                GUI.color = Color.white;
                Code.UI.DSUIScroll.End();
                return;
            }

            float x = 6f;
            float y = 6f;
            float w = inner.width - 20f;

            if (shown.Def != null)
            {
                // ---- 超能详情 ----
                var def = shown.Def;
                GUI.color = DSUITheme.AccentGold;
                Code.UI.DSUIText.Draw(new Rect(x, y, w - 210f, 26f), def.NameZh, _detailNameStyle);
                GUI.color = Color.white;
                // 品质徽章（超能等级 1凡~9神话；v0.25.100：9 档分色+深底白字，修复高品亮金底糊字）
                int tier = PrototypeEvolution.GetTier(def);
                Color tierColor = GetTierBadgeColor(tier);
                GUI.color = tierColor;
                GUI.DrawTexture(new Rect(x + w - 210f, y, 56f, 22f), _badgeRoundedTex != null ? _badgeRoundedTex : Texture2D.whiteTexture);
                GUI.color = Color.white;
                Code.UI.DSUIText.Draw(new Rect(x + w - 210f, y, 56f, 22f), TierNameText(tier), _badgeStyle);
                GUI.color = Color.white;
                DrawTagBadge(new Rect(x + w - 150f, y, 66f, 22f), def.MainTag, 1f);
                DrawTagBadge(new Rect(x + w - 78f, y, 66f, 22f), def.SubTag, 1f);

                y += 30f;
                GUI.color = DSUITheme.BodyText;
                y += Code.UI.DSUIText.Draw(new Rect(x, y, w, 48f), def.DescZh, _descStyle) + 8f;
                GUI.color = Color.white;

                GUI.color = DSUITheme.SecondaryText;
                y += Code.UI.DSUIText.Draw(new Rect(x, y, w, 22f),
                    GetText("proto_category_line", "分类：") + def.Category + " → " + def.SubCategory, _infoStyle) + 6f;
                GUI.color = Color.white;

                // 来源 · 进化链（God 视角：天生觉醒 vs 后天进阶；进化目标=该超能家族内上级）
                y += 24f;
                var ownProto = PrototypeRegistry.GetForActor(_selectedActor);
                bool isOwn = ownProto != null && ownProto.Id == def.Id;
                if (isOwn)
                {
                    bool evolved = PrototypeEvolution.IsEvolved(_selectedActor);
                    string originText = evolved
                        ? GetText("proto_origin_evolved", "进阶×{0}").Replace("{0}", PrototypeEvolution.GetEvolveCount(_selectedActor).ToString())
                        : GetText("proto_origin_awakened", "觉醒");
                    GUI.color = evolved ? new Color(0.72f, 0.60f, 1f, 1f) : new Color(0.55f, 0.80f, 1f, 1f);
                    Code.UI.DSUIText.Draw(new Rect(x, y, 100f, 22f), GetText("proto_origin_label", "来源: ") + originText, _infoStyle);
                    GUI.color = Color.white;
                }
                var evolveTarget = PrototypeEvolution.GetEvolveTarget(def);
                string evoText;
                if (evolveTarget != null)
                    evoText = GetText("proto_evolve_hint", "可进化→{0}（{1}）")
                        .Replace("{0}", evolveTarget.NameZh).Replace("{1}", TierNameText(PrototypeEvolution.GetTier(evolveTarget)));
                else
                    evoText = GetText("proto_evolve_peak", "已达{0}顶点").Replace("{0}", TierNameText(tier));
                GUI.color = new Color(0.95f, 0.70f, 0.45f, 1f);
                Code.UI.DSUIText.Draw(new Rect(x + (isOwn ? 102f : 0f), y, w - (isOwn ? 102f : 0f), 22f), evoText, _infoStyle);
                GUI.color = Color.white;

                // 亲和数值（桥联动证据：原版基因 → 标签亲和）
                y += 26f;
                float mainAff = GeneAffinityBridge.GetTagAffinity(_selectedActor, def.MainTag);
                float subAff = GeneAffinityBridge.GetTagAffinity(_selectedActor, def.SubTag);
                GUI.color = DSUITheme.SecondaryText;
                Code.UI.DSUIText.Draw(new Rect(x, y, w, 22f),
                    GetText("proto_affinity_line",
                        "标签亲和  {0} {1:F1} / {2} {3:F1}")
                    .Replace("{0}", PrototypeTags.GetName(def.MainTag)).Replace("{1:F1}", mainAff.ToString("F1"))
                    .Replace("{2}", PrototypeTags.GetName(def.SubTag)).Replace("{3:F1}", subAff.ToString("F1")),
                    _infoStyle);
                GUI.color = Color.white;

                // 原版基因支撑来源（三系统桥接显性层：原版基因 → 标签 → 本超能）
                y += 36f;
                var feedingKeywords = new System.Collections.Generic.List<string>();
                var mainGenes = GeneVanillaMapping.GetGenesForTag(def.MainTag);
                var subGenes = GeneVanillaMapping.GetGenesForTag(def.SubTag);
                if (mainGenes != null) foreach (var g in mainGenes) if (!feedingKeywords.Contains(g)) feedingKeywords.Add(g);
                if (subGenes != null) foreach (var g in subGenes) if (!feedingKeywords.Contains(g)) feedingKeywords.Add(g);
                if (feedingKeywords.Count > 0)
                {
                    string sourceText = GetText("proto_sources_line", "原版基因支撑: ") + string.Join(" / ", feedingKeywords.ToArray());
                    GUI.color = new Color(0.6f, 0.9f, 0.75f);
                    Code.UI.DSUIText.Draw(new Rect(x, y, w, 18f), sourceText, _tagStyle);
                    GUI.color = Color.white;
                }

                // v0.45.13：切换确认按钮（点节点只选中，点按钮才真正切换，避免误触）
                if (!isOwn && _selectedActor != null && _selectedActor.isAlive())
                {
                    y += 28f;
                    Rect btnRect = new Rect(x, y, w, 28f);
                    GUI.color = DSUITheme.AccentGold;
                    if (GUI.Button(btnRect, GetText("proto_switch_btn", "切换到此超能"), _buttonStyle))
                    {
                        PrototypeRegistry.SetForActor(_selectedActor, def.Id);
                    }
                    GUI.color = Color.white;
                }
            }
            else
            {
                // ---- 大类/小类/根 概览 ----
                GUI.color = DSUITheme.AccentCyan;
                Code.UI.DSUIText.Draw(new Rect(x, y, w, 26f), shown.Name, _detailNameStyle);
                GUI.color = Color.white;
                y += 32f;
                int count = CountDescendants(shown);
                GUI.color = DSUITheme.BodyText;
                Code.UI.DSUIText.Draw(new Rect(x, y, w, 48f),
                    shown.Level == 0
                        ? GetText("proto_cat_desc", "大类：") + shown.Name + "，含 " + count + " 个超能。觉醒时可能定相于此系超能。"
                        : shown.Level == 1
                            ? GetText("proto_sub_desc", "小类：") + shown.Name + "，含 " + count + " 个超能。"
                            : GetText("proto_root_desc", "超能体系：13 大类 × 小类 × 数百超能。每个超能由 30 种效果标签组合驱动。"),
                    _descStyle);
                GUI.color = Color.white;
            }
            Code.UI.DSUIScroll.End();
        }

        private int CountDescendants(ProtoTreeNode node)
        {
            if (_layout == null) return 0;
            int count = 0;
            foreach (var n in _layout.Nodes)
            {
                if (n.Level != 2) continue;   // 超能叶子（Level==2）
                var cur = n;
                while (cur != null && cur.Level > node.Level)
                {
                    if (cur.ParentId == node.Id) { count++; break; }
                    cur = _layout.GetNode(cur.ParentId);
                }
            }
            return count;
        }
        #endregion

        #region 绘制工具
        /// <summary>画矩形描边（1px）</summary>
        private static void DrawBorder(Rect rect, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, 1f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.x, rect.yMax - 1f, rect.width, 1f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.x, rect.y, 1f, rect.height), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.xMax - 1f, rect.y, 1f, rect.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        /// <summary>画任意角度线段（旋转 GUI.matrix，画完恢复）</summary>
        private static void DrawLine(Vector2 a, Vector2 b, Color color, float thickness)
        {
            Vector2 delta = b - a;
            float len = delta.magnitude;
            if (len < 0.01f) return;
            float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
            GUI.color = color;
            Matrix4x4 prev = GUI.matrix;
            GUIUtility.RotateAroundPivot(angle, a);
            GUI.DrawTexture(new Rect(a.x, a.y - thickness / 2f, len, thickness), Texture2D.whiteTexture);
            GUI.matrix = prev;
            GUI.color = Color.white;
        }

        /// <summary>品质徽章底色：9 档分色 + 深色化（白字高对比；v0.25.100 取代高品统一亮金）</summary>
        private static Color GetTierBadgeColor(int tier)
        {
            switch (tier)
            {
                case 9: return new Color(0.78f, 0.38f, 0.58f, 1f);   // SSS 神话 玫红紫
                case 8: return new Color(0.80f, 0.46f, 0.34f, 1f);   // SS  红金
                case 7: return new Color(0.78f, 0.62f, 0.26f, 1f);   // S   深金
                case 6: return new Color(0.62f, 0.48f, 0.24f, 1f);   // A   暗金
                case 5: return new Color(0.34f, 0.58f, 0.60f, 1f);   // B   青金
                case 4: return new Color(0.50f, 0.42f, 0.70f, 1f);   // C   紫
                case 3: return new Color(0.36f, 0.56f, 0.46f, 1f);   // D   绿
                case 2: return new Color(0.38f, 0.50f, 0.74f, 1f);   // E   蓝
                default: return new Color(0.42f, 0.42f, 0.46f, 1f);  // F   灰
            }
        }

        private void DrawTagBadge(Rect rect, PrototypeTag tag, float zoom)
        {
            if (rect.width < 8f || rect.height < 6f) return;
            GUI.color = GetTagColor(tag) * new Color(0.45f, 0.45f, 0.45f, 1f);
            GUI.DrawTexture(rect, _badgeRoundedTex != null ? _badgeRoundedTex : Texture2D.whiteTexture);
            GUI.color = Color.white;
            int fs = Mathf.Clamp(Mathf.RoundToInt(10 * Mathf.Max(0.8f, zoom)), 8, 12);
            GUIStyle st = _badgeStyles != null ? _badgeStyles[fs - 8] : _badgeStyle;
            GUI.Label(rect, PrototypeTags.GetName(tag), st);
            GUI.color = Color.white;
        }

        /// <summary>圆角矩形纹理（白色，GUI.color 染色；1px 抗锯齿圆角）</summary>
        

        /// <summary>实心圆形纹理（白色，GUI.color 染色；1px 抗锯齿边缘）</summary>
        

        /// <summary>30 标签配色（按组：灼烧/减速/眩晕/毒蚀/吸血/暴击/治疗/溅射/狂暴/护盾/闪避/反击/回复）</summary>
        private static Color GetTagColor(PrototypeTag tag)
        {
            switch (tag)
            {
                // 灼烧组
                case PrototypeTag.Burn: return new Color(0.85f, 0.45f, 0.35f, 1f);
                case PrototypeTag.Plasma: return new Color(0.95f, 0.55f, 0.30f, 1f);
                case PrototypeTag.Frost: return new Color(0.55f, 0.75f, 0.90f, 1f);
                // 减速组
                case PrototypeTag.Slow: return new Color(0.45f, 0.70f, 0.85f, 1f);
                case PrototypeTag.Frostbite: return new Color(0.55f, 0.85f, 0.90f, 1f);
                case PrototypeTag.TimeSlow: return new Color(0.60f, 0.70f, 0.95f, 1f);
                // 眩晕组
                case PrototypeTag.Stun: return new Color(0.88f, 0.75f, 0.40f, 1f);
                case PrototypeTag.Knockback: return new Color(0.80f, 0.60f, 0.35f, 1f);
                case PrototypeTag.Gravity: return new Color(0.70f, 0.55f, 0.85f, 1f);
                case PrototypeTag.Fear: return new Color(0.80f, 0.50f, 0.65f, 1f);
                // 毒蚀组
                case PrototypeTag.Poison: return new Color(0.45f, 0.75f, 0.45f, 1f);
                case PrototypeTag.Curse: return new Color(0.55f, 0.45f, 0.65f, 1f);
                // 吸血组
                case PrototypeTag.Lifesteal: return new Color(0.75f, 0.45f, 0.70f, 1f);
                case PrototypeTag.Drain: return new Color(0.65f, 0.50f, 0.75f, 1f);
                case PrototypeTag.Blood: return new Color(0.85f, 0.35f, 0.45f, 1f);
                // 暴击组
                case PrototypeTag.Crit: return new Color(0.90f, 0.80f, 0.50f, 1f);
                case PrototypeTag.Telekinesis: return new Color(0.65f, 0.60f, 0.90f, 1f);
                // 治疗组
                case PrototypeTag.Heal: return new Color(0.55f, 0.80f, 0.55f, 1f);
                case PrototypeTag.Soul: return new Color(0.50f, 0.70f, 0.90f, 1f);
                // 溅射/狂暴
                case PrototypeTag.Chain: return new Color(0.65f, 0.55f, 0.85f, 1f);
                case PrototypeTag.Berserk: return new Color(0.90f, 0.45f, 0.35f, 1f);
                // 护盾
                case PrototypeTag.Shield: return new Color(0.45f, 0.60f, 0.85f, 1f);
                // 闪避组
                case PrototypeTag.Dodge: return new Color(0.40f, 0.75f, 0.75f, 1f);
                case PrototypeTag.Illusion: return new Color(0.60f, 0.70f, 0.85f, 1f);
                case PrototypeTag.Invisibility: return new Color(0.55f, 0.65f, 0.80f, 1f);
                // 防守反击组
                case PrototypeTag.Magnetism: return new Color(0.55f, 0.70f, 0.90f, 1f);
                case PrototypeTag.Vibration: return new Color(0.75f, 0.65f, 0.55f, 1f);
                case PrototypeTag.Sound: return new Color(0.70f, 0.70f, 0.55f, 1f);
                // 防守回复组
                case PrototypeTag.Blessing: return new Color(0.85f, 0.75f, 0.55f, 1f);
                case PrototypeTag.Regeneration: return new Color(0.60f, 0.85f, 0.60f, 1f);
                default: return new Color(0.6f, 0.6f, 0.6f, 1f);
            }
        }


        /// <summary>超能品质名（汉化优先，兜底业务层默认名；与 PrototypeEvolution.TierName 一致，1F级~9SSS级）</summary>
        private static string TierNameText(int tier)
        {
            switch (tier)
            {
                case 1: return GetText("proto_tier_1", "F级");
                case 2: return GetText("proto_tier_2", "E级");
                case 3: return GetText("proto_tier_3", "D级");
                case 4: return GetText("proto_tier_4", "C级");
                case 5: return GetText("proto_tier_5", "B级");
                case 6: return GetText("proto_tier_6", "A级");
                case 7: return GetText("proto_tier_7", "S级");
                case 8: return GetText("proto_tier_8", "SS级");
                case 9: return GetText("proto_tier_9", "SSS级");
                default: return "";
            }
        }
        #endregion
    }
}
