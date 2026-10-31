// ============================================================
// 单位窗·基因页签内容面板（v0.18.5 重构）——uGUI 渲染
//
//  数据全部来自只读缓存（与基因图谱窗口同源），页面是纯视图：
//    - 状态行：境界/能量/失控/掌握度
//    - 染色体亲和条：原版基因 → 8 染色体（桥A 生效缓存）
//    - 基因属性加成总览：五类来源实时汇总（与 GeneBoostSummary 同口径）
//    - 原版基因来源：当前染色体的支撑基因明细
//    - 入口按钮：打开基因图谱/超能树
//
//  软工检查后重构：
//    - AddElement/CreateText 工厂消除 6 处创建样板（单一职责）
//    - UnitGeneTabLayout 常量类集中魔法数（布局与业务分离）
//    - 分隔条 raycastTarget=false（修复点击射线拦截）
//    - ShowForActor(actor, render)：懒渲染，仅激活页签时重建内容
//  只克隆 UI 对象，不碰原版基因/存档结构。
// ============================================================

using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using Code.Core;
using Code.Data;
using Code.Realm;
using Code.Realm.Prototype;

namespace Code.UI
{
    /// <summary>基因页签布局常量（集中管理，避免魔法数散落）</summary>
    internal static class UnitGeneTabLayout
    {
        public const float GroupSpacing = 3f;
        public const int GroupPaddingL = 6;
        public const int GroupPaddingR = 6;
        public const int GroupPaddingT = 4;
        public const int GroupPaddingB = 10;

        public const int TitleFont = 11;
        public const int HeadFont = 10;
        public const int BodyFont = 9;
        public const int HintFont = 8;

        public const float RowHeight = 14f;
        public const float ButtonHeight = 24f;
        public const float ButtonHeightMin = 22f;
        public const float DividerHeight = 6f;
        public const float AffinityCap = 8f;
        public const int AffinityLabelWidth = 44;
        public const int AffinityValueWidth = 34;
        public const int BoostValueWidth = 70;
        public const int BoostValueWidthMin = 60;
        public const int BoostMaxRows = 14;
        public const int SourceMaxRows = 8;

        // v0.26.6：原素基因库行尺寸（图标 / 标题行 / 效果行 / 描述行）
        public const float GeneIconSize = 14f;
        public const float GeneTitleHeight = 16f;
        public const float GeneLineHeight = 12f;
        public const float GeneDescHeight = 13f;

        public static readonly Color TitleColor = new Color(0.95f, 0.85f, 0.5f);
        public static readonly Color BodyColor = new Color(0.85f, 0.9f, 0.95f);
        public static readonly Color MasteryColor = new Color(0.75f, 0.85f, 0.8f);
        public static readonly Color HeadColor = new Color(0.6f, 0.9f, 0.85f);
        public static readonly Color AffinityNameColor = new Color(0.8f, 0.9f, 1f);
        public static readonly Color SourceHeadColor = new Color(0.75f, 0.8f, 0.9f);
        public static readonly Color SourceColor = new Color(0.65f, 0.9f, 0.7f);
        public static readonly Color BoostLabelColor = new Color(0.8f, 0.85f, 0.9f);
        public static readonly Color BoostValueColor = new Color(0.9f, 0.75f, 0.4f);
        public static readonly int BoostLabelMinWidth = 60;
        public static readonly Color HintColor = new Color(0.5f, 0.5f, 0.5f);
        public static readonly Color HintAltColor = new Color(0.5f, 0.55f, 0.5f);
        public static readonly Color DescColor = new Color(0.62f, 0.66f, 0.72f);
        // 原素配色（本质=金 / 机制=浅蓝；仅区分基因分组）
        public static readonly Color EssenceColor = new Color(0.95f, 0.85f, 0.5f);
        public static readonly Color MechanismColor = new Color(0.62f, 0.82f, 1f);
        public static readonly Color DividerColor = new Color(1f, 1f, 1f, 0.12f);
        public static readonly Color BarBackColor = new Color(0.2f, 0.2f, 0.25f, 0.9f);
        public static readonly Color BarFillColor = new Color(0.35f, 0.8f, 0.6f, 0.95f);
        public static readonly Color ButtonColor = new Color(0.25f, 0.3f, 0.35f, 0.9f);
        public static readonly Color ButtonTextColor = new Color(1f, 1f, 1f, 0.95f);
    }

    /// <summary>单位窗基因页签的内容渲染（uGUI 静态组件，无状态）</summary>
    public static class UnitGeneTabPanel
    {
        private const string ContainerName = "DS_GeneTabContent";

        private static RectTransform _container;
        private static Actor _boundActor;
        private static ScrollWindow _scrollRef;   // v0.25.49：渲染后滚回顶部用

        internal static void Ensure(UnitWindow window, WindowMetaTab tab, ScrollWindow scroll)
        {
            try
            {
                if (window == null || tab == null || scroll == null) return;

                _scrollRef = scroll;
                RectTransform scrollContent = scroll.transform_content;
                if (scrollContent == null) return;

                Transform existing = scrollContent.Find(ContainerName);
                if (existing != null)
                {
                    _container = existing as RectTransform ?? existing.GetComponent<RectTransform>();
                }
                else
                {
                    _container = BuildContainer(scrollContent);
                }

                if (_container != null && !tab.tab_elements.Contains(_container.transform))
                {
                    tab.tab_elements.Add(_container.transform);
                    // v0.25.20：内容容器挂进 tab_elements 后再触发 refillTabsWithContent——
                    // 原版过滤条件（activeSelf && getState() && tab_elements.Count != 0）此刻才满足，
                    // 基因页签正式进入 _tabs_with_content（"有效页签"列表）
                    try
                    {
                        var mi = AccessTools.Method(typeof(WindowMetaTabButtonsContainer), "refillTabsWithContent");
                        mi?.Invoke(scroll.tabs, null);
                    }
                    catch { }
                }

                // 激活态由原版 startTabAction 接管（tab_elements 统一显隐）；
                // 此处只对齐初始状态，避免容器残留显示在默认页签里。
                bool onTab = scroll.tabs != null && scroll.tabs.isActiveTab(tab);
                if (_container != null) _container.gameObject.SetActive(onTab);
            }
            catch (System.Exception ex)
            {
                Code.Core.DSDebug.Verbose("[GeneCultivation] UnitGeneTabPanel.Ensure 异常: " + ex.Message);
            }
        }

        /// <summary>记录目标单位；仅在 render=true（页签激活）时重建内容——懒渲染</summary>
        internal static void ShowForActor(Actor actor, bool render)
        {
            _boundActor = actor;
            if (_container == null) return;
            // v0.25.28：懒渲染恢复（点基因页签才渲染）——v0.25.27 实测"打开单位窗瞬间原生闪退"：
            // OnEnable 时机（窗口初始化未完成）克隆+激活渲染在 Android 上是引擎层冲突，托管 try-catch
            // 挡不住（游戏直接退出）。v0.25.1 成功=点页签/按钮时渲染（窗口已稳定）；v0.25.24 不闪=
            // 懒渲染未触发。两点共同指向：渲染必须等窗口稳定后触发。打开单位窗只建页签按钮，
            // 点基因页签（Refresh 传 render=onTab=true）才渲染。
            if (!render)
            {
                Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] 待激活渲染（点基因页签显示）";
                return;
            }
            try { Render(); }
            catch (System.Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] UnitGeneTabPanel.Render 异常: " + ex.Message); }
        }

        internal static void Hide()
        {
            _boundActor = null;
            GenomeEditorHost.HideHost();   // P3 渲染批2：结束会话并隐藏宿主（门禁回归）
            if (_container != null) _container.gameObject.SetActive(false);
        }

        // ---------- 容器构建 ----------

        private static RectTransform BuildContainer(RectTransform scrollContent)
        {
            GameObject go = new GameObject(ContainerName, typeof(RectTransform));
            go.transform.SetParent(scrollContent, false);

            RectTransform rt = go.GetComponent<RectTransform>();
            // v0.25.74：容器宽度显式 = 滚动内容宽 —— 原版/单位的 Content 布局组是
            // VLG(childControlWidth=false, UpperCenter)，它会把子项锚点改写成 (0,1) 并按
            // sizeDelta.x 定位；此前容器用 stretch 锚点（sizeDelta=0）→ 布局重排后宽度被算成 0，
            // 克隆体被摆到内容区左边界之外（"染色体/基因库都没有"的另一根因）。
            // 显式宽度在 ctlW=true 的容器下也无副作用（会被覆盖成同一值）。
            float contentW = scrollContent.rect.width;
            if (contentW < 1f) contentW = 232f;   // 未排版/折叠时用亚种窗 Content 宽（预制体实测 232）兜底
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(contentW, 0f);
            rt.anchoredPosition = Vector2.zero;
            rt.localScale = Vector3.one;

            // v0.25.51：对齐天人武道已验证容器结构（ContentSizeFitter + VerticalLayoutGroup +
            // GeneEditorHost 占位元素）。克隆体不再直挂容器——挂占位元素下；VLG 只按占位元素
            // 的高度控高，不触碰克隆体内部布局——避开 v0.25.35"改克隆体高度丢位点"的坑。
            // v0.25.74：占位元素改为**原版 Content 同款 VerticalLayoutGroup**（不再用 CSF）——
            // UnityPy 解 resources.assets 实测：亚种窗 Content 的布局组 =
            // VLG(padding bottom 10, spacing 2.6, UpperCenter, childControlWidth=false,
            // childControlHeight=true, forceExpandWidth=false, forceExpandHeight=true) + CSF(v=Preferred)；
            // 由它向 tab 元素（content_gene_editor）要 preferred 高。CSF 在占位元素上自身没有
            // ILayoutElement → preferred=0 → 克隆体高 0（v0.25.73 克隆体高 0 的根因）。
            // 改成同款 VLG 后：el 保持预制体 210 宽（ctlW=false 居中），高度=el 自身 VLG preferred。
            ContentSizeFitter fitter = go.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            VerticalLayoutGroup layout = go.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            // v0.25.77：容器边距/间距改成**原版 Content 实测值**（padding bottom 10、spacing 2.6）——
            // 旧值 (4,4,2,8)/4 是给自绘回退行留的边距，会让克隆体整体比原版低 2px、底部少 2px。
            // 横向不变：容器 232 → 占位 232 → el 210 居中 = 左右各 11px（与原版一致）。
            layout.spacing = 2.6f;
            layout.padding = new RectOffset(0, 0, 0, 10);

            // GeneEditorHost 占位元素：容器布局的稳定锚点，克隆体挂它下面（EnsureHost 按名找）
            GameObject host = new GameObject("GeneEditorHost", typeof(RectTransform));
            host.transform.SetParent(go.transform, false);
            RectTransform hostRt = host.GetComponent<RectTransform>();
            hostRt.anchorMin = new Vector2(0f, 1f);
            hostRt.anchorMax = new Vector2(1f, 1f);
            hostRt.pivot = new Vector2(0.5f, 1f);
            hostRt.sizeDelta = Vector2.zero;

            // v0.25.74：占位元素 = 原版 Content 布局组（反编译 + 预制体实测参数原样复制）：
            //   padding(0,0,0,0) 由容器 padding 负责留白；spacing=2.6（原版 Content）；
            //   childControlWidth=false → 克隆体保持预制体 210 宽并被 UpperCenter 居中
            //   （原版 Content 232 → el 210，左右各 11px；本容器 232 → 占位 232 → 同值 11px）；
            //   childControlHeight=true → 向克隆体要 preferred 高（克隆体自带 VLG 提供）。
            VerticalLayoutGroup hostLayout = host.AddComponent<VerticalLayoutGroup>();
            hostLayout.childAlignment = TextAnchor.UpperCenter;
            hostLayout.childControlWidth = false;
            hostLayout.childControlHeight = true;
            hostLayout.childForceExpandWidth = false;
            hostLayout.childForceExpandHeight = true;
            hostLayout.spacing = 2.6f;
            hostLayout.padding = new RectOffset(0, 0, 0, 0);

            return rt;
        }

        // ---------- 渲染 ----------

        private static void Render()
        {
            Actor actor = _boundActor;
            if (actor == null) return;

            // P3 渲染批2：优先挂载原版 GeneEditor 宿主（真实基因组渲染，A 路）；
            // 克隆失败/结构异常时回退自绘视图（保底不空屏）
            bool en = UILocalization.CurrentLanguage == "en";
            bool hostMounted = _container != null && GenomeEditorHost.EnsureHost(actor, _container);
            if (hostMounted)
            {
                // v0.25.49：渲染后强制滚回顶部——v0.25.48 诊断 sW=935 证实滚动内容被推到
                // 屏幕底部（克隆体 eW=717 随之下移到可视区外=白板）。原版 showTab 的
                // resetScroll 在渲染前执行（content 高度未撑大），渲染后滚动偏移残留；
                // 渲染完成后再次 resetScroll，克隆体回到窗口内容区顶部（标题下方）。
                // v0.25.51：v0.25.49 实测 sW 仍 935=resetScroll 未生效（可能被 ScrollRectExtended
                // 布局重算覆盖）；追加 content.anchoredPosition 直接归零兜底。
                try
                {
                    // v0.25.75：清掉可能残留的自绘行（此前某次挂载失败时画过），只留占位元素
                    ClearFallbackChildren();
                    _scrollRef?.resetScroll();
                    var sc = _scrollRef != null ? _scrollRef.transform_content as RectTransform : null;
                    if (sc != null) sc.anchoredPosition = Vector2.zero;
                }
                catch { }
                // v0.26.6：原素基因库接在克隆体下方（原「谱系表」并入基因系统）
                DrawGeneLibrary(en);
                return;
            }

            ClearChildren();

            int tier = CultivationData.GetRealmTier(actor);
            float energy = CultivationData.GetEnergy(actor);
            float turb = CultivationData.GetTurbulence(actor);
            float mastery = CultivationData.GetMastery(actor);

            // 标题
            MakeText("title", en ? "GENE PANEL" : UILocalization.Get("unit_gene_tab_title"),
                UnitGeneTabLayout.TitleFont, FontStyle.Bold, UnitGeneTabLayout.TitleColor, TextAnchor.MiddleCenter);

            // 状态行
            string tierName = UnitWindowIntegration.GetTierName(tier);
            MakeText("status", string.Format("{0} {1} · {2} {3:F0} · {4} {5:F1}/100",
                en ? "Realm" : UILocalization.Get("unit_realm"), tierName,
                en ? "Energy" : UILocalization.Get("unit_qi"), energy,
                en ? "Turb" : UILocalization.Get("unit_turbulence"), turb),
                UnitGeneTabLayout.BodyFont, FontStyle.Normal, UnitGeneTabLayout.BodyColor, TextAnchor.MiddleLeft);

            if (tier > 0 && tier < 13)
            {
                MakeText("mastery", string.Format("{0} {1:F0}/100",
                    en ? "Mastery" : UILocalization.Get("unit_mastery"), mastery),
                    UnitGeneTabLayout.BodyFont, FontStyle.Normal, UnitGeneTabLayout.MasteryColor, TextAnchor.MiddleLeft);
            }

            MakeDivider(UnitGeneTabLayout.DividerHeight);

            // 染色体亲和（桥A）
            MakeText("aff_head", en ? "CHROMOSOME AFFINITY (vanilla gene -> 8)" : UILocalization.Get("bridge_section_title"),
                UnitGeneTabLayout.HeadFont, FontStyle.Bold, UnitGeneTabLayout.HeadColor, TextAnchor.MiddleLeft);
            bool anyAff = false;
            for (int i = 0; i < 8; i++)
            {
                float aff = GeneAffinityBridge.GetChromosomeAffinity(actor, i);
                if (aff <= 0.01f) continue;
                anyAff = true;
                string name = i < GeneVanillaMapping.ChromosomeNames.Length ? GeneVanillaMapping.ChromosomeNames[i] : ("C" + i);
                MakeAffinityRow("aff_" + i, name, aff, UnitGeneTabLayout.AffinityCap);
            }
            if (!anyAff)
            {
                MakeText("aff_none", en ? "No active affinity yet (awaken & cultivate)" : UILocalization.Get("bridge_no_genes"),
                    UnitGeneTabLayout.BodyFont, FontStyle.Normal, UnitGeneTabLayout.HintColor, TextAnchor.MiddleLeft);
            }

            MakeDivider(UnitGeneTabLayout.DividerHeight);

            // 基因属性加成总览
            MakeText("boost_head", en ? "GENE BOOST SUMMARY (live)" : UILocalization.Get("boost_title"),
                UnitGeneTabLayout.HeadFont, FontStyle.Bold, UnitGeneTabLayout.TitleColor, TextAnchor.MiddleLeft);
            var boosts = GeneBoostSummary.Summarize(actor);
            if (boosts.Count == 0)
            {
                MakeText("boost_none", en ? "No active gene boosts (awaken first)" : UILocalization.Get("boost_none"),
                    UnitGeneTabLayout.BodyFont, FontStyle.Normal, UnitGeneTabLayout.HintColor, TextAnchor.MiddleLeft);
            }
            else
            {
                int show = Mathf.Min(UnitGeneTabLayout.BoostMaxRows, boosts.Count);
                for (int i = 0; i < show; i++)
                {
                    MakeBoostRow("boost_" + i, boosts[i].Label, boosts[i].Value);
                }
                if (boosts.Count > show)
                {
                    MakeText("boost_more", "+" + (boosts.Count - show) + (en ? " more" : UILocalization.Get("boost_more")),
                        UnitGeneTabLayout.HintFont, FontStyle.Normal, UnitGeneTabLayout.HintAltColor, TextAnchor.MiddleLeft);
                }
            }

            MakeDivider(UnitGeneTabLayout.DividerHeight);

            // 原版基因来源
            var contributions = GeneContributionCollector.Collect(actor);
            if (contributions != null && contributions.Count > 0)
            {
                MakeText("src_head", en ? "VANILLA GENE SOURCES" : UILocalization.Get("proto_sources_line"),
                    UnitGeneTabLayout.HeadFont, FontStyle.Bold, UnitGeneTabLayout.SourceHeadColor, TextAnchor.MiddleLeft);
                int showSrc = Mathf.Min(UnitGeneTabLayout.SourceMaxRows, contributions.Count);
                for (int i = 0; i < showSrc; i++)
                {
                    var c = contributions[i];
                    string tagText = "";
                    if (c.Tags != null && c.Tags.Count > 0)
                    {
                        var names = new List<string>();
                        foreach (var t in c.Tags) names.Add(t.ToString());
                        tagText = " [" + string.Join("/", names.ToArray()) + "]";
                    }
                    MakeText("src_" + i, c.GeneId + "  Lv" + c.Level + "  +" + c.Weight.ToString("F1") + tagText,
                        UnitGeneTabLayout.BodyFont, FontStyle.Normal, UnitGeneTabLayout.SourceColor, TextAnchor.MiddleLeft);
                }
                if (contributions.Count > showSrc)
                {
                    MakeText("src_more", "+" + (contributions.Count - showSrc) + (en ? " more" : UILocalization.Get("bridge_more")),
                        UnitGeneTabLayout.HintFont, FontStyle.Normal, UnitGeneTabLayout.HintAltColor, TextAnchor.MiddleLeft);
                }
            }

            MakeDivider(UnitGeneTabLayout.DividerHeight + 2f);

            // v0.25.29：基因图谱按钮移除（用户否决）；超能树保留
            Actor bound = actor;
            MakeButton("btn_proto", en ? "Open Ability Tree" : UILocalization.Get("unit_prototype"), () =>
            {
                if (bound != null && bound.isAlive()) PrototypeWindow.Show(bound);
            });

            // v0.26.6：原素基因库（原「谱系表」并入基因系统）
            DrawGeneLibrary(en);
        }

        // ---------- v0.26.6：原素基因库（谱系表并入基因系统） ----------

        /// <summary>
        /// 35 原素基因全量展示（编号 / 分组 / 位点 / 效果类型+数值 / 解锁条件 / 描述 / 图标）。
        /// 纯视图：只读 ElementDef + GeneIconCache，不写任何数值。
        /// </summary>
        private static void DrawGeneLibrary(bool en)
        {
            MakeDivider(UnitGeneTabLayout.DividerHeight + 2f);
            MakeText("lib_head", en ? "ESSENCE GENE LIBRARY (35)" : "原素基因库（35）",
                UnitGeneTabLayout.HeadFont, FontStyle.Bold, UnitGeneTabLayout.TitleColor, TextAnchor.MiddleLeft);
            MakeText("lib_hint", en
                    ? "Essence 22 + Source 1 (medium chromosome) · Mechanism 12 (small chromosome)"
                    : "本质 22 + 本源 1（中型染色体）· 机制 12（小型染色体）",
                UnitGeneTabLayout.HintFont, FontStyle.Normal, UnitGeneTabLayout.HintColor, TextAnchor.MiddleLeft);

            IReadOnlyList<ElementDef.ElementInfo> all = ElementDef.AllElements;
            for (int i = 0; i < all.Count; i++) MakeGeneRow(all[i], en);
        }

        private static void MakeGeneRow(ElementDef.ElementInfo e, bool en)
        {
            int number = ElementDef.GetNumber(e);
            bool essence = e.Group == ElementDef.EssenceGroup;
            Color groupColor = essence ? UnitGeneTabLayout.EssenceColor : UnitGeneTabLayout.MechanismColor;

            // 行1：图标 + 编号/名称/分组/位点
            RectTransform row = AddElement<RectTransform>("lib_" + number,
                UnitGeneTabLayout.GeneTitleHeight, UnitGeneTabLayout.GeneTitleHeight);
            HorizontalLayoutGroup hlg = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;   // 图标/标题都撑满标题行高（否则文本高 0 不可见）
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.spacing = 4f;
            hlg.padding = new RectOffset(1, 1, 0, 0);

            // 图标（GameResources/ui/gene_icons/<id>.png）；缺失时 Image 关闭，占位保持缩进对齐
            GameObject iconGo = new GameObject("i", typeof(RectTransform), typeof(Image));
            iconGo.transform.SetParent(row, false);
            Image icon = iconGo.GetComponent<Image>();
            Sprite sp = GeneIconCache.Get(e.Id);
            icon.sprite = sp;
            icon.enabled = sp != null;
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            LayoutElement iconLe = iconGo.AddComponent<LayoutElement>();
            iconLe.preferredWidth = UnitGeneTabLayout.GeneIconSize;
            iconLe.preferredHeight = UnitGeneTabLayout.GeneIconSize;
            iconLe.minWidth = UnitGeneTabLayout.GeneIconSize;
            iconLe.minHeight = UnitGeneTabLayout.GeneIconSize;

            Text title = CreateText(row, "t",
                "[" + number + "] " + (en ? e.NameEn : e.NameZh) + " · "
                    + (essence ? (en ? "Essence" : "本质") : (en ? "Mechanism" : "机制"))
                    + (en ? " #" : "·位点") + e.Period,
                UnitGeneTabLayout.BodyFont, TextAnchor.MiddleLeft, groupColor);
            title.fontStyle = FontStyle.Bold;
            title.verticalOverflow = VerticalWrapMode.Truncate;
            LayoutElement titleLe = title.gameObject.AddComponent<LayoutElement>();
            titleLe.flexibleWidth = 1f;

            // 行2：效果类型 + 数值（机制基因显示 6 档区间）
            MakeFixedText("lib_e_" + number,
                (en ? "Effect " : "效果 ") + EffectTypeName(e.EffectType, en) + " " + EffectText(e, en),
                UnitGeneTabLayout.HintFont, UnitGeneTabLayout.HintAltColor, UnitGeneTabLayout.GeneLineHeight);

            // 行3：解锁条件（类型 + 参数阈值）
            MakeFixedText("lib_u_" + number,
                (en ? "Unlock " : "解锁 ") + UnlockTypeName(e.UnlockType, en) + "(" + e.UnlockParam.ToString("0.#") + ")",
                UnitGeneTabLayout.HintFont, UnitGeneTabLayout.HintAltColor, UnitGeneTabLayout.GeneLineHeight);

            // 行4：描述
            MakeFixedText("lib_d_" + number, en ? e.DescEn : e.DescZh,
                UnitGeneTabLayout.HintFont, UnitGeneTabLayout.DescColor, UnitGeneTabLayout.GeneDescHeight);
        }

        /// <summary>效果数值：有 6 档曲线的机制基因显示区间（+6→16），其余显示单值</summary>
        private static string EffectText(ElementDef.ElementInfo e, bool en)
        {
            if (e.EffectValues != null && e.EffectValues.Length > 0)
            {
                float lo = e.EffectValues[0];
                float hi = e.EffectValues[e.EffectValues.Length - 1];
                return "+" + lo.ToString("0.#") + (en ? "->" : "→") + hi.ToString("0.#");
            }
            return "+" + e.EffectValue.ToString("0.#");
        }

        /// <summary>效果类型短名（展示用，枚举原样不动）</summary>
        private static string EffectTypeName(GeneEffectType t, bool en)
        {
            if (en) return t.ToString();
            switch (t)
            {
                case GeneEffectType.AttackBonus: return "攻击加成";
                case GeneEffectType.DefenseBonus: return "防御加成";
                case GeneEffectType.SpeedBonus: return "速度加成";
                case GeneEffectType.HealthBonus: return "生命加成";
                case GeneEffectType.DamageReduction: return "伤害减免";
                case GeneEffectType.Lifesteal: return "吸取";
                case GeneEffectType.SpecialAbility: return "特殊能力";
                default: return t.ToString();
            }
        }

        /// <summary>解锁条件短名（展示用）</summary>
        private static string UnlockTypeName(GeneUnlockType t, bool en)
        {
            if (en) return t.ToString();
            switch (t)
            {
                case GeneUnlockType.CombatDefense: return "战斗坚守";
                case GeneUnlockType.CombatKills: return "战斗击破";
                case GeneUnlockType.ContinuousCultivation: return "持续修炼";
                case GeneUnlockType.LowCorruption: return "低失控";
                case GeneUnlockType.DeepEnlightenment: return "深度觉醒";
                case GeneUnlockType.Ritual: return "至高仪式";
                case GeneUnlockType.AbilityUses: return "超能施放";
                case GeneUnlockType.EnergyThreshold: return "能量阈值";
                case GeneUnlockType.AgeRequirement: return "岁月淬炼";
                case GeneUnlockType.DomainMaintain: return "领域维持";
                case GeneUnlockType.SourceUnknown: return "本源";
                default: return t.ToString();
            }
        }

        private static void ClearChildren()
        {
            if (_container == null) return;
            for (int i = _container.childCount - 1; i >= 0; i--)
            {
                UnityEngine.Object.Destroy(_container.GetChild(i).gameObject);
            }
        }

        /// <summary>v0.25.75：只清自绘内容，保留 GeneEditorHost 占位元素（克隆宿主）</summary>
        private static void ClearFallbackChildren()
        {
            if (_container == null) return;
            for (int i = _container.childCount - 1; i >= 0; i--)
            {
                var c = _container.GetChild(i);
                if (c == null || c.name == "GeneEditorHost") continue;
                UnityEngine.Object.Destroy(c.gameObject);
            }
        }

        // ---------- 元素工厂（消除创建样板） ----------

        /// <summary>在容器下新建元素：GameObject + RectTransform + LayoutElement + 目标组件</summary>
        private static T AddElement<T>(string childName, float preferredHeight, float minHeight) where T : Component
        {
            GameObject go = new GameObject(childName, typeof(RectTransform));
            go.transform.SetParent(_container, false);
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.preferredHeight = preferredHeight;
            le.minHeight = minHeight;
            return go.AddComponent<T>();
        }

        /// <summary>创建文本（挂指定父级，无 LayoutElement）——供行内文本复用</summary>
        private static Text CreateText(Transform parent, string childName, string text, int size, TextAnchor anchor, Color color)
        {
            GameObject go = new GameObject(childName, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Text t = go.AddComponent<Text>();
            t.font = LocalizedTextManager.current_font;
            t.fontSize = size;
            t.color = color;
            t.alignment = anchor;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.text = text;
            return t;
        }

        private static Text MakeText(string childName, string text, int size, FontStyle style, Color color, TextAnchor anchor)
        {
            Text t = AddElement<Text>(childName, size + 8f, size + 6f);
            t.font = LocalizedTextManager.current_font;
            t.fontSize = size;
            t.fontStyle = style;
            t.color = color;
            t.alignment = anchor;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.text = text;
            return t;
        }

        /// <summary>v0.26.6：固定高度文本（超出截断，避免行高塌陷/串行）——基因库明细行用</summary>
        private static Text MakeFixedText(string childName, string text, int size, Color color, float height)
        {
            Text t = AddElement<Text>(childName, height, height);
            t.font = LocalizedTextManager.current_font;
            t.fontSize = size;
            t.fontStyle = FontStyle.Normal;
            t.color = color;
            t.alignment = TextAnchor.MiddleLeft;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.raycastTarget = false;
            t.text = text;
            return t;
        }

        private static void MakeDivider(float height)
        {
            Image img = AddElement<Image>("divider", height, height);
            img.color = UnitGeneTabLayout.DividerColor;
            img.raycastTarget = false; // P0修复：分隔条不得拦截点击射线
        }

        private static void MakeAffinityRow(string childName, string name, float value, float cap)
        {
            RectTransform row = AddElement<RectTransform>(childName, UnitGeneTabLayout.RowHeight, UnitGeneTabLayout.RowHeight);

            HorizontalLayoutGroup hlg = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;
            hlg.spacing = 6f;
            hlg.padding = new RectOffset(2, 2, 1, 1);

            Text nameText = CreateText(row, "n", name, UnitGeneTabLayout.BodyFont, TextAnchor.MiddleLeft, UnitGeneTabLayout.AffinityNameColor);
            LayoutElement nameLe = nameText.gameObject.AddComponent<LayoutElement>();
            nameLe.preferredWidth = UnitGeneTabLayout.AffinityLabelWidth;
            nameLe.minWidth = UnitGeneTabLayout.AffinityLabelWidth;

            // 进度条（底 + 填充）
            GameObject barGo = new GameObject("bar", typeof(RectTransform), typeof(Image));
            barGo.transform.SetParent(row, false);
            Image barImg = barGo.GetComponent<Image>();
            barImg.color = UnitGeneTabLayout.BarBackColor;
            barImg.raycastTarget = false;
            LayoutElement barLe = barGo.AddComponent<LayoutElement>();
            barLe.flexibleWidth = 1f;
            barLe.preferredHeight = 10f;

            float pct = Mathf.Clamp01(value / cap);
            if (pct > 0.01f)
            {
                GameObject fillGo = new GameObject("fill", typeof(RectTransform), typeof(Image));
                fillGo.transform.SetParent(barGo.transform, false);
                RectTransform fillRt = fillGo.GetComponent<RectTransform>();
                fillRt.anchorMin = Vector2.zero;
                fillRt.anchorMax = new Vector2(pct, 1f);
                fillRt.offsetMin = Vector2.zero;
                fillRt.offsetMax = Vector2.zero;
                Image fillImg = fillGo.GetComponent<Image>();
                fillImg.color = UnitGeneTabLayout.BarFillColor;
                fillImg.raycastTarget = false;
            }

            Text valueText = CreateText(row, "v", value.ToString("F1"), UnitGeneTabLayout.BodyFont, TextAnchor.MiddleRight, UnitGeneTabLayout.BodyColor);
            LayoutElement valueLe = valueText.gameObject.AddComponent<LayoutElement>();
            valueLe.preferredWidth = UnitGeneTabLayout.AffinityValueWidth;
            valueLe.minWidth = UnitGeneTabLayout.AffinityValueWidth;
        }

        private static void MakeBoostRow(string childName, string label, string value)
        {
            RectTransform row = AddElement<RectTransform>(childName, UnitGeneTabLayout.RowHeight, UnitGeneTabLayout.RowHeight);

            HorizontalLayoutGroup hlg = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;
            hlg.spacing = 6f;
            hlg.padding = new RectOffset(2, 2, 1, 1);

            Text labelText = CreateText(row, "l", label, UnitGeneTabLayout.BodyFont, TextAnchor.MiddleLeft, UnitGeneTabLayout.BoostLabelColor);
            LayoutElement labelLe = labelText.gameObject.AddComponent<LayoutElement>();
            labelLe.flexibleWidth = 1f;
            labelLe.minWidth = UnitGeneTabLayout.BoostLabelMinWidth;

            Text valueText = CreateText(row, "v", value, UnitGeneTabLayout.BodyFont, TextAnchor.MiddleRight, UnitGeneTabLayout.BoostValueColor);
            LayoutElement valueLe = valueText.gameObject.AddComponent<LayoutElement>();
            valueLe.preferredWidth = UnitGeneTabLayout.BoostValueWidth;
            valueLe.minWidth = UnitGeneTabLayout.BoostValueWidthMin;
        }

        private static void MakeButton(string childName, string label, UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = AddElement<RectTransform>(childName, UnitGeneTabLayout.ButtonHeight, UnitGeneTabLayout.ButtonHeightMin).gameObject;
            Image img = go.AddComponent<Image>();
            img.color = UnitGeneTabLayout.ButtonColor;
            img.raycastTarget = true;

            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(onClick);

            Text t = CreateText(go.transform, "label", label, UnitGeneTabLayout.BodyFont, TextAnchor.MiddleCenter, UnitGeneTabLayout.ButtonTextColor);
            RectTransform tRt = t.GetComponent<RectTransform>();
            tRt.anchorMin = Vector2.zero;
            tRt.anchorMax = Vector2.one;
            tRt.offsetMin = Vector2.zero;
            tRt.offsetMax = Vector2.zero;
        }
    }
}
