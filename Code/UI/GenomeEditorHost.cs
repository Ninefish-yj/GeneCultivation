// ============================================================
// 文件: GenomeEditorHost.cs
// 模组: 基因修炼 (GeneCultivation)
// 职责: P3 渲染批2——单位窗基因页签宿主：克隆原版 GeneEditor 挂载到页签容器
// 克隆路径（P0 定稿 R1）：
//   - 克隆源 = WindowPreloader.getWindowPrefab("subspecies") → Genetics 页签
//     （WindowMetaTab.gameObject.name=="Genetics"）内含 GeneEditor 的 tab 元素根
//   - Instantiate 到页签容器 → 剥离 ScrollWindow/SubspeciesWindow/WindowMetaElementBase
//     （离开亚种窗会 NRE）→ 保持预制体 rect（210×0，pivot(0,1)）+ 占位元素 VLG 控高
//     → SetActive(true) 触发 OnEnable→load()
//   - 禁止重置 _initialized（否则 _dictionary_gene_buttons 重复 Add）
// 会话：挂载时 GenomeEditorSession.SetTarget(actor)；隐藏时 EndSession（门禁回归：亚种编辑器零污染）
// 回退：克隆失败时回退自绘视图（UnitGeneTabPanel.Render 保底，不空屏）
// ============================================================

using System;
using UnityEngine;
using UnityEngine.UI;
using Code.Core;
using Code.Realm.Genome;

namespace Code.UI
{
    /// <summary>原版 GeneEditor 克隆宿主（页签容器）</summary>
    public static class GenomeEditorHost
    {
        private static bool _sourcePrepared = false;
        private static Transform _cloneSource;      // Genetics 页签内含 GeneEditor 的元素根
        private static GeneEditor _hostedEditor;    // 当前宿主实例（克隆体）
        private static RectTransform _sourceContentRt;  // 原版亚种窗 transform_content（克隆体 rect 的基准坐标系，v0.25.41）
        private static RectTransform _sourceElementRt;  // 克隆源 el 的原版 rect（锚点/位置/尺寸全量，v0.25.43 位置对齐基准）
        // v0.25.75：挂载幂等/防重入状态——卡死与闪退的根因是"每次调用都重跑整条渲染链"
        private static long _mountedActorId = 0L;     // 已完成挂载并渲染的单位 id
        private static long _failedActorId = -1L;     // 挂载失败的单位 id（该单位回退自绘）
        private static bool _mounting = false;      // 协程执行中（重入保护）
        private static MonoBehaviour _runner;       // 协程宿主

        /// <summary>挂载原版 GeneEditor 并绑定会话到目标单位（幂等；失败返回 false）
        /// v0.25.75：本方法只做「判定 + 调度」，真正的克隆/剥离/激活/重建放到协程里下一帧执行。
        /// 原因：页签点击是 Unity UI 事件（Button.onClick → tab_action → showTab → ShowForActor
        /// → Render → 这里），在该调用栈里同步 Instantiate 并激活上千个 Graphic 的层级 =
        /// 手机原生闪退 / PC 长时间卡死（v0.25.28 的"OnEnable 时机克隆"同类）。</summary>
        public static bool EnsureHost(Actor actor, RectTransform container)
        {
            if (actor == null || container == null) return false;
            long actorId = 0L;
            try { actorId = actor.getID(); } catch { }

            // 热路径（幂等）：同单位、宿主已挂载且可见 → 直接返回，绝不再跑 load/ForceRebuild。
            // v0.25.75 关键修复：<=v0.25.74 此处的实现每次调用都会重跑整条激活段
            // （显式 load() + 3 次全树 ForceRebuild + Canvas.ForceUpdateCanvases），
            // 而窗口刷新/页签点击会让 ShowForActor→Render→EnsureHost 反复进来 → 卡死。
            if (_hostedEditor != null && _mountedActorId == actorId && _hostedEditor.gameObject.activeInHierarchy)
                return true;
            if (_mounting) return true;   // 挂载中：视为已接管（否则调用方每帧回退自绘、反复建行）
            if (_failedActorId == actorId) return false;   // 该单位已失败 → 调用方回退自绘

            _mounting = true;
            EnsureRunner().StartCoroutine(MountRoutine(actor, container, actorId));
            return true;
        }

        /// <summary>挂载协程：先让出一帧离开 UI 回调栈，再同步挂载（失败标记回退）</summary>
        private static System.Collections.IEnumerator MountRoutine(Actor actor, RectTransform container, long actorId)
        {
            yield return null;
            // v0.25.79：等页签容器真正激活再挂载。实测（v0.25.77 日志）
            // el=210x0 / host=232x0 / cont=232x10 / 三区全 0 但 Grid 参数正确：
            // 内容建出来了，可整棵树在"未激活"状态下没跑过布局（UGUI 只对 active 层级算布局），
            // 之后即使激活也没人再标脏 → 子项全停在预制体 (0,0)，观感就是"位置全不对"。
            int waited = 0;
            while (waited < 30 && (container == null || !container.gameObject.activeInHierarchy))
            {
                waited++;
                yield return null;
            }
            yield return null;
            bool ok = false;
            try { ok = MountSync(actor, container); }
            catch (Exception e) { DSDebug.Warning("[GeneCultivation][P3] 挂载协程异常: " + e.Message); }
            if (ok)
            {
                _mountedActorId = actorId;
                _failedActorId = -1;
                yield return null;          // 等布局系统本帧末算完，再读实时尺寸
                LogLayout(container);       // v0.25.77：一行布局真值写日志，供与原版逐项对齐
                // v0.25.82：GridLayoutGroupExtended 的 preferred 高是 DOTween 渐进到目标值的
                // （0.075s），挂载后一帧读到的是中间值；等 0.4s 再读一次，区分"没排完"与"真塌"。
                float t0 = UnityEngine.Time.realtimeSinceStartup;
                while (UnityEngine.Time.realtimeSinceStartup - t0 < 0.4f) yield return null;
                LogLayout(container);
                // v0.25.79：若布局仍没算出来（高度 0），补一次标脏 + 再等一帧复查（只做一次，不循环）
                var elRt0 = _hostedEditor != null ? _hostedEditor.GetComponent<RectTransform>() : null;
                if (elRt0 != null && elRt0.rect.height < 1f)
                {
                    UnityEngine.UI.LayoutRebuilder.MarkLayoutForRebuild(elRt0);
                    yield return null;
                    LogLayout(container);
                }
                Step(8, "LayoutLogged");
            }
            else { _failedActorId = actorId; }
            _mounting = false;
        }

        /// <summary>协程宿主（隐藏常驻，只承载 StartCoroutine，不做业务）</summary>
        private static MonoBehaviour EnsureRunner()
        {
            if (_runner != null) return _runner;
            var go = new GameObject("[GC]MountRunner");
            UnityEngine.Object.DontDestroyOnLoad(go);
            _runner = go.AddComponent<MountRunner>();
            return _runner;
        }

        /// <summary>协程宿主类型</summary>
        private class MountRunner : MonoBehaviour { }

        /// <summary>v0.25.76：读 GeneEditor 某区域 Transform 的实时高度（诊断用，-1=取不到）</summary>
        private static int SecH(string geneEditorField)
        {
            try
            {
                var f = HarmonyLib.AccessTools.Field(typeof(GeneEditor), geneEditorField);
                var t = f != null ? f.GetValue(_hostedEditor) as Transform : null;
                var rt = t as RectTransform;
                return rt != null ? (int)rt.rect.height : -1;
            }
            catch { return -1; }
        }

        /// <summary>v0.25.76：挂载步骤埋点——写 Debug.LogWarning（进 Player.log），
        /// 卡死/闪退时也能从日志看出"走到第几步"；同时写屏显诊断。</summary>
        private static void Step(int n, string what)
        {
            string s = "[P3] mount step " + n + " " + what + " t=" + (int)(UnityEngine.Time.realtimeSinceStartup * 1000f);
            try { Debug.Log("[GeneCultivation]" + s); } catch { }
            Code.Realm.Genome.GenomeBridgeDiag.P3Diag = s;
        }

        /// <summary>v0.25.77：把克隆体实时布局（el/占位/容器尺寸 + 三区高度 + 三个 Grid 的
        /// cellSize/spacing/padding）打成一行写进 Player.log——用于和原版预制体实测值逐项对齐，
        /// 不需要截图也能判断"哪里尺寸/间距不对"。</summary>
        private static void LogLayout(RectTransform container)
        {
            try
            {
                var elRt = _hostedEditor != null ? _hostedEditor.GetComponent<RectTransform>() : null;
                var hostRt = elRt != null ? elRt.parent as RectTransform : null;
                var sb = new System.Text.StringBuilder();
                sb.Append("[P3] layout");
                if (elRt != null) sb.Append(" el=").Append((int)elRt.rect.width).Append("x").Append((int)elRt.rect.height);
                if (hostRt != null) sb.Append(" host=").Append((int)hostRt.rect.width).Append("x").Append((int)hostRt.rect.height);
                if (container != null) sb.Append(" cont=").Append((int)container.rect.width).Append("x").Append((int)container.rect.height);
                sb.Append(" chromH=").Append(SecH("_transform_chromosomes"))
                  .Append(" lociH=").Append(SecH("_transform_loci"))
                  .Append(" selH=").Append(SecH("_transform_gene_selector"))
                  .Append(" G=").Append(Code.Realm.Genome.GenomeBridge_LoadGeneButtons.LastCreated);
                // v0.25.79：激活状态/布局组开关/子项数——定位"内容在但布局没算"
                sb.Append(" aEl=").Append(ActiveFlag(elRt))
                  .Append(" aH=").Append(ActiveFlag(hostRt))
                  .Append(" aC=").Append(ActiveFlag(container));
                var vlg = elRt != null ? elRt.GetComponent<UnityEngine.UI.VerticalLayoutGroup>() : null;
                sb.Append(" vlg=").Append(vlg == null ? "null" : (vlg.enabled ? "on" : "off"));
                sb.Append(" kids=").Append(ActiveKids(elRt))
                  .Append(" lociKids=").Append(SecKids("_transform_loci"))
                  .Append(" selKids=").Append(SecKids("_transform_gene_selector"));
                AppendGrid(sb, " C", "_transform_chromosomes");
                AppendGrid(sb, " L", "_transform_loci");
                AppendGrid(sb, " S", "_transform_gene_selector");
                AppendVlgFlags(sb, elRt);
                AppendElKids(sb, elRt);   // v0.25.82：每个子项 name:prefH/rectH，定位"区高被算成 21"的来源
                Debug.Log("[GeneCultivation]" + sb.ToString());
            }
            catch (Exception e) { Debug.LogWarning("[GeneCultivation][P3] LogLayout 失败: " + e.Message); }
        }

        /// <summary>v0.25.82：el 根 VLG 的实参（ctl/exp/spacing/padding）——判断"高度由谁算"</summary>
        private static void AppendVlgFlags(System.Text.StringBuilder sb, RectTransform elRt)
        {
            try
            {
                var vlg = elRt != null ? elRt.GetComponent<UnityEngine.UI.VerticalLayoutGroup>() : null;
                if (vlg == null) { sb.Append(" vlgFlags=null"); return; }
                var pad = vlg.padding;
                sb.Append(" vlgFlags=ctl").Append(vlg.childControlWidth ? 1 : 0).Append("/").Append(vlg.childControlHeight ? 1 : 0)
                  .Append(" exp").Append(vlg.childForceExpandWidth ? 1 : 0).Append("/").Append(vlg.childForceExpandHeight ? 1 : 0)
                  .Append(" sp=").Append(vlg.spacing.ToString("0.##"))
                  .Append(" pad=(").Append(pad.left).Append(",").Append(pad.right).Append(",").Append(pad.top).Append(",").Append(pad.bottom).Append(")");
            }
            catch { sb.Append(" vlgFlags=err"); }
        }

        /// <summary>v0.25.82：el 每个活跃子项 name:preferredHeight/rectHeight（最多 12 个）</summary>
        private static void AppendElKids(System.Text.StringBuilder sb, RectTransform elRt)
        {
            try
            {
                if (elRt == null) return;
                sb.Append(" kidsH=");
                int n = 0;
                for (int i = 0; i < elRt.childCount && n < 12; i++)
                {
                    var c = elRt.GetChild(i) as RectTransform;
                    if (c == null || !c.gameObject.activeSelf) continue;
                    if (n > 0) sb.Append(",");
                    string nm = c.name;
                    if (nm.Length > 14) nm = nm.Substring(0, 14);
                    sb.Append(nm).Append(":").Append((int)UnityEngine.UI.LayoutUtility.GetPreferredHeight(c))
                      .Append("/").Append((int)c.rect.height);
                    n++;
                }
            }
            catch { sb.Append("kidsH=err"); }
        }

        /// <summary>v0.25.79：诊断辅助——激活态/活跃子项数</summary>
        private static string ActiveFlag(RectTransform rt)
        {
            if (rt == null) return "null";
            return (rt.gameObject.activeSelf ? "1" : "0") + "/" + (rt.gameObject.activeInHierarchy ? "1" : "0");
        }

        private static string ActiveKids(RectTransform rt)
        {
            if (rt == null) return "null";
            int active = 0;
            for (int i = 0; i < rt.childCount; i++)
            {
                var c = rt.GetChild(i);
                if (c != null && c.gameObject.activeSelf) active++;
            }
            return active + "/" + rt.childCount;
        }

        private static string SecKids(string geneEditorField)
        {
            try
            {
                var f = HarmonyLib.AccessTools.Field(typeof(GeneEditor), geneEditorField);
                return ActiveKids(f != null ? f.GetValue(_hostedEditor) as RectTransform : null);
            }
            catch { return "err"; }
        }

        /// <summary>读某个区上 GridLayoutGroupExtended 的 cellSize/spacing/padding（反射，避免编译耦合）</summary>
        private static void AppendGrid(System.Text.StringBuilder sb, string tag, string geneEditorField)
        {
            try
            {
                var f = HarmonyLib.AccessTools.Field(typeof(GeneEditor), geneEditorField);
                var t = f != null ? f.GetValue(_hostedEditor) as Transform : null;
                if (t == null) { sb.Append(tag).Append("=null"); return; }
                Component grid = null;
                var comps = t.GetComponents<Component>();
                for (int i = 0; i < comps.Length; i++)
                {
                    if (comps[i] == null) continue;
                    if (comps[i].GetType().Name == "GridLayoutGroupExtended") { grid = comps[i]; break; }
                }
                if (grid == null) { sb.Append(tag).Append("=noGrid"); return; }
                var ty = grid.GetType();
                Vector2 cell = (Vector2)(ty.GetProperty("cellSize")?.GetValue(grid, null) ?? Vector2.zero);
                Vector2 sp = (Vector2)(ty.GetProperty("spacing")?.GetValue(grid, null) ?? Vector2.zero);
                sb.Append(tag).Append("cell=(").Append(cell.x).Append(",").Append(cell.y)
                  .Append(")sp=(").Append(sp.x).Append(",").Append(sp.y).Append(")");
            }
            catch { sb.Append(tag).Append("=err"); }
        }

        /// <summary>同步挂载主体（仅由协程调用，已脱离 UI 回调栈）</summary>
        private static bool MountSync(Actor actor, RectTransform container)
        {
            if (container == null) return false;
            Transform cloneRoot = null;
            try
            {
                // 会话绑定必须先于克隆体激活：克隆体 Instantiate 即激活 → OnEnable → load()。
                // 若此时 Session 未绑定（IsActive=false）会走原版 loadChromosomes/showGenes，
                // 读全局 _meta_object（未选中亚种为 null）/ null _window_subspecies → NRE
                // （v0.24.9 实机堆栈：GeneEditor.load ← EnsureHost ← 基因按钮，日志 NRE 先于会话绑定）
                Step(1, "SetTarget");
                if (!GenomeEditorSession.SetTarget(actor))
                {
                    Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] SetTarget失败";
                    return false;
                }

                Step(2, "PrepareCloneSource");
                if (!_sourcePrepared)
                {
                    _sourcePrepared = true;
                    PrepareCloneSource();
                }
                if (_cloneSource == null) return false;

                if (_hostedEditor == null)
                {
                    // 关键时序（v0.25.21 移植自 v0.25.2）：Instantiate 的瞬间克隆体内所有组件
                    // OnEnable 连锁执行。若直接实例化到容器，WindowMetaElement`2 等组件未剥离
                    // 即触发 OnEnable → 读亚种全局态 NRE（v0.25.1/v0.25.20 实机堆栈）。
                    // 因此：实例化到「非激活」临时父（OnEnable 不触发）→ 剥离 → 挂容器（保持 inactive）→ 由调用方 SetActive(true) 触发。
                    Step(3, "Instantiate");
                    var tmp = new GameObject("[GC]HostTmp", typeof(RectTransform));
                    tmp.SetActive(false);
                    GameObject inst = UnityEngine.Object.Instantiate(_cloneSource.gameObject, tmp.transform, false);
                    inst.SetActive(false);
                    UnityEngine.Object.Destroy(tmp);   // 帧末销毁；inst 已显式 inactive，脱离后不会激活
                    Step(4, "Strip");
                    StripWindowComponents(inst);
                    StripForeignUI(inst);
                    StripResidualWindowComps(inst);
                    // v0.25.65：移除白名单通用剥离（v0.25.64）——克隆源恢复 el 后白名单
                    // 会误删页签布局外壳组件；改用天人精准链（按钮监听清理 + ForcedGeneInput）
                    StripRaceOnlyBehaviours(inst);
                    StripForcedGeneInput(inst);
                    AlignToContainer(inst);
                    cloneRoot = inst.transform;
                    // v0.25.63：克隆体组件审计——激活前一次性输出克隆源路径与克隆体内
                    // 全部 MonoBehaviour 类型清单，主动验证"克隆体=原版页签"，不再靠
                    // NRE 堆栈逐个暴露带出的亚种窗残留
                    try
                    {
                        var srcPath = "null";
                        if (_cloneSource != null)
                        {
                            var cur = _cloneSource; var segs = new System.Collections.Generic.List<string>();
                            while (cur != null && cur.parent != null) { segs.Add(cur.name); cur = cur.parent; if (segs.Count > 8) break; }
                            segs.Reverse(); srcPath = string.Join("/", segs.ToArray());
                        }
                        var mbs = inst.GetComponentsInChildren<MonoBehaviour>(true);
                        var cnames = new System.Collections.Generic.List<string>();
                        foreach (var mb in mbs)
                        {
                            if (mb == null) continue;
                            var sn = mb.GetType().Name;
                            if (!cnames.Contains(sn)) cnames.Add(sn);
                        }
                        DSDebug.Verbose("[GeneCultivation][P3] 克隆源=" + srcPath +
                            " 组件(" + cnames.Count + ")=" + string.Join("/", cnames.ToArray()));
                    }
                    catch { }
                    // v0.25.74：克隆体挂 GeneEditorHost 占位元素——占位元素 = 原版 Content 同款
                    // VerticalLayoutGroup（ctlW=false 居中 / ctlH=true 取 preferred），
                    // 克隆体保持预制体 rect（210×0），高度由该 VLG 向 el 索取；
                    // 找不到占位（老容器/异常路径）回退直挂容器（容器 VLG 同样 ctlH=true）。
                    Transform hostAnchor = container.Find("GeneEditorHost");
                    if (hostAnchor == null) hostAnchor = container;
                    inst.transform.SetParent(hostAnchor, false);
                    // v0.25.74：克隆体 rect 保持预制体原值，不再自编高度（300/360）也不再 stretch。
                    var instRt = inst.GetComponent<RectTransform>();
                    if (instRt != null)
                    {
                        // 挂载契约 = 原版（UnityPy 解 resources.assets 实测）——
                        // 亚种窗 content_gene_editor 预制体 rect：anchorMin=anchorMax=(0,0)、
                        // pivot=(0,1)、pos=(0,0)、sizeDelta=(210,0)，高度由父级 Content 的 VLG
                        // （childControlHeight=true）按 el 自身 VLG 的 preferred 计算。
                        // 因此这里**不再改 rect**（v0.25.72 的 stretch 会让 el 变 224 宽 + 高原为 0；
                        // v0.25.51/360 是自编高度）：保持预制体 rect，宽 210 由占位元素的
                        // VLG(childControlWidth=false) 居中，高由该 VLG 向 el 索取 preferred。
                        // 只归零缩放/旋转，防克隆残留。
                        instRt.localScale = Vector3.one;
                        instRt.localRotation = Quaternion.identity;
                    }
                    _hostedEditor = inst.GetComponentInChildren<GeneEditor>(true);
                    if (_hostedEditor == null)
                    {
                        DSDebug.Warning("[GeneCultivation][P3] 克隆体未找到 GeneEditor，回退自绘");
                        Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] 克隆无GeneEditor";
                        return false;
                    }
                }

                try
                {
                    // v0.25.45：挂载诊断在渲染前设置——v0.25.42 把 rect/可见性诊断放在渲染后，
                    // 覆盖了渲染链 Prefix 的"chrom渲染/showGenes OK"诊断，无法判断渲染是否执行。
                    // 现在提前到渲染前；渲染链 Prefix 最后设置者胜出，截图直接显示渲染真实状态。
                    try
                    {
                        // v0.25.46：世界坐标+Canvas 诊断——showGenes OK（渲染已执行）但画面白板
                        // = 克隆体视觉不可见。打印克隆体/容器/scrollContent 世界坐标（Y 轴）判断
                        // 是否在窗口可视区内；Canvas/CanvasGroup 判断渲染层是否被禁用/透明。
                        var eRt0 = _hostedEditor.GetComponent<RectTransform>();
                        var sRt = container.transform.parent as RectTransform;
                        bool canvasOn = false, cgHidden = false;
                        var cnv = _hostedEditor.GetComponentInParent<Canvas>(true);
                        if (cnv != null) canvasOn = cnv.enabled;
                        var cg = _hostedEditor.GetComponentInParent<CanvasGroup>(true);
                        if (cg != null) cgHidden = cg.alpha < 0.05f || !cg.interactable && !cg.blocksRaycasts;
                        Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] 挂载 C=" +
                            (GenomeEditorSession.CurrentNucleus?.chromosomes.Count ?? 0) +
                            " cH=" + (int)container.rect.height +
                            " eH=" + (int)(eRt0 != null ? eRt0.rect.height : -1) +
                            " eW=" + (int)(eRt0 != null ? eRt0.position.y : 0) +
                            " cW=" + (int)container.position.y +
                            " sW=" + (sRt != null ? (int)sRt.position.y : -999) +
                            " cnv=" + (canvasOn ? 1 : 0) + " cgH=" + (cgHidden ? 1 : 0);
                    }
                    catch { }
                    // v0.25.76：不再依赖 OnEnable 是否触发——实测（截图 eH=0 且无 showGenes 诊断）
                    // 激活时父链若仍未激活，OnEnable 不会跑，load() 就永不执行 → 面板空白。
                    // 现在：先看 OnEnable 有没有渲染成功（诊断里有 chrom渲染），没有再显式补一次。
                    // 仍然只在"每次挂载/换单位"时执行一次，不是每次 EnsureHost 都跑（卡死根因已修）。
                    Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] 挂载中";
                    Step(5, "Activate");
                    bool wasActive = _hostedEditor.gameObject.activeInHierarchy;
                    _hostedEditor.enabled = true;
                    _hostedEditor.gameObject.SetActive(true);   // OnEnable → load() → 我方 Prefix 接管渲染（IsActive=true）
                    string afterActivate = Code.Realm.Genome.GenomeBridgeDiag.P3Diag ?? "";
                    if (wasActive || afterActivate.IndexOf("chrom渲染", StringComparison.Ordinal) < 0)
                    {
                        // OnEnable 没跑（或本来已激活）→ 显式补一次，保证渲染链执行
                        Step(6, "Load");
                        var loadMethod = HarmonyLib.AccessTools.Method(typeof(GeneEditor), "load");
                        if (loadMethod != null) loadMethod.Invoke(_hostedEditor, null);
                    }
                    Step(7, "LayoutDirty");
                    var rebuildRt = _hostedEditor.GetComponent<RectTransform>();
                    if (rebuildRt != null)
                    {
                        // v0.25.81（用户机实测补丁，并入主干）：el 根 VerticalLayoutGroup 在
                        // 克隆体里处于 disabled → host 的 VLG 向 el 要 preferred 时无 ILayoutElement
                        // 提供 → 0 → 全链塌缩（el=210×0 / host=232×0 / cont=232×10，vlg=off）。
                        // 修复：激活时补 enable el 根 VLG（存在且 off）；无 VLG 时挂静态
                        // LayoutElement 保底（不在运行中算/改尺寸，避开 v0.25.70/72 闪退路径）。
                        var elRootVlg81 = rebuildRt.GetComponent<UnityEngine.UI.VerticalLayoutGroup>();
                        if (elRootVlg81 != null)
                        {
                            if (!elRootVlg81.enabled) elRootVlg81.enabled = true;
                            var elRootFitter81 = rebuildRt.GetComponent<UnityEngine.UI.ContentSizeFitter>();
                            if (elRootFitter81 != null && !elRootFitter81.enabled) elRootFitter81.enabled = true;
                        }
                        else
                        {
                            var elLe81 = rebuildRt.GetComponent<UnityEngine.UI.LayoutElement>();
                            if (elLe81 == null) elLe81 = rebuildRt.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
                            if (elLe81.preferredHeight < 1f) elLe81.preferredHeight = 640f;
                            if (elLe81.minHeight < 1f) elLe81.minHeight = 320f;
                        }
                        // v0.25.76：改为「标记脏 + 交给布局系统在本帧末重建」。
                        // 立即重建（ForceRebuildLayoutImmediate）会在 LayoutGroupExtended 的
                        // DOTween/SetDirty 抖动中重入布局，是卡死（AppHang）的高风险点；
                        // 标记脏后 Unity 自己的重建只跑一次，等价且安全。
                        UnityEngine.UI.LayoutRebuilder.MarkLayoutForRebuild(rebuildRt);
                        // v0.25.47（移植天人武道 EnsureMainPanelsActive + ConfigureForTabPanel）：
                        // 1) 激活内部结构节点（_transform_chromosomes/_transform_loci/
                        //    _transform_gene_selector）及父链 + 重置 CanvasGroup（alpha/interactable/
                        //    raycast）——"showGenes OK 但画面白板"的最可能原因：位点画在未激活的
                        //    结构节点里，或节点被 CanvasGroup 隐藏。只 SetActive(editor) 不够。
                        // 2) Canvas.ForceUpdateCanvases() 强制刷新渲染层。
                        // 3) 内容 preferred 高度 → 容器高度（天人武道 ApplyScrollContentHeight 口径）。
                        Transform[] anchors =
                        {
                            _hostedEditor.transform,
                            HarmonyLib.AccessTools.Field(typeof(GeneEditor), "_transform_chromosomes")?.GetValue(_hostedEditor) as Transform,
                            HarmonyLib.AccessTools.Field(typeof(GeneEditor), "_transform_loci")?.GetValue(_hostedEditor) as Transform,
                            HarmonyLib.AccessTools.Field(typeof(GeneEditor), "_transform_gene_selector")?.GetValue(_hostedEditor) as Transform
                        };
                        for (int ai = 0; ai < anchors.Length; ai++)
                        {
                            Transform cur = anchors[ai];
                            while (cur != null)
                            {
                                try
                                {
                                    cur.gameObject.SetActive(true);
                                    UnityEngine.CanvasGroup cg = cur.GetComponent<UnityEngine.CanvasGroup>();
                                    if (cg != null)
                                    {
                                        cg.alpha = 1f;
                                        cg.interactable = true;
                                        cg.blocksRaycasts = true;
                                    }
                                }
                                catch { }
                                if (cloneRoot != null && cur == cloneRoot) break;
                                if (cur.parent == null) break;
                                cur = cur.parent;
                            }
                        }
                        // v0.25.66：重建整个 el 根（外壳 VerticalLayoutGroup/fitter）——
                        // 只 rebuild _hostedEditor 不够：el 外壳未重排时染色体/选择器被排到
                        // 不可见位置（用户实测"染色体、基因库都没有"）；重建 el 根后外壳按
                        // 360 容器重新排布，三个区域归位，位点容器高度（lociH=0）顺带恢复
                        // v0.25.76：整棵 el 根 + 父链改「标记脏」——高度链路
                        // （el → 占位 VLG → 容器 VLG → 滚动内容）由布局系统本帧末一次性重算，
                        // 不再在挂载栈里做 3 次立即重建（AppHang 高风险点）。
                        try
                        {
                            if (cloneRoot != null)
                            {
                                var rootRt = cloneRoot as RectTransform;
                                UnityEngine.UI.LayoutRebuilder.MarkLayoutForRebuild(rootRt);
                                if (rootRt != null && rootRt.parent is RectTransform parentRt)
                                    UnityEngine.UI.LayoutRebuilder.MarkLayoutForRebuild(parentRt);
                            }
                        }
                        catch { }
                        // v0.25.75：移除 Canvas.ForceUpdateCanvases()——它会强制整块 Canvas
                        // 同步重建（本层级 1000+ Graphic），在页签点击/挂载路径上既慢又易触发
                        // 引擎层崩溃；布局由 ForceRebuild + 布局系统的 EndOfFrame 重建接管。
                        // v0.25.73：移除 v0.25.72 运行中手动算高段（GetPreferredHeight+
                        // 改占位 sizeDelta——v0.25.70/72 实测闪退，运行中动态算高/改尺寸是
                        // 闪退源）。高度自适应改由占位元素 ContentSizeFitter 配置式驱动
                        // （UnitGeneTabPanel.BuildContainer，v0.25.73）：克隆体 el stretch
                        // 内容高 → 占位 CSF → 容器 VLG/fitter → 滚动内容，全程布局系统自动。
                        // v0.25.49：移除手动撑高容器——v0.25.47 设置 container.sizeDelta=preferred+28
                        // 撑大滚动内容导致滚动偏移（sW=935 白板根因之一）；容器高度交还
                        // BuildContainer 的 ContentSizeFitter 自然计算，滚动由 resetScroll 归位。
                    }
                }
                catch (Exception actEx)
                {
                    // v0.25.26：激活触发的渲染链异常在此兜底，不让其冒泡闪退；诊断记录位置
                    Code.Core.DSDebug.Warning("[GeneCultivation][P3] 宿主激活渲染异常: " + actEx.Message);
                    Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] 激活异常: " + actEx.Message;
                    return false;
                }
                // v0.25.41：rect 量化诊断——容器/原版源/克隆体锚点坐标一目了然

                // v0.25.48：可见性诊断追加到渲染诊断后（不覆盖）——v0.25.47 移植激活节点/
                // CanvasGroup 后仍白板，说明可见性问题不在激活链；必须拿到克隆体世界坐标判断
                // 是否渲染到窗口可视区外/被 Canvas 隐藏/在窗口底板之下。渲染链诊断（showGenes OK）
                // 保留为前缀，可见性数值追加在同一行，截图一次拿到全部信息。
                string last = Code.Realm.Genome.GenomeBridgeDiag.P3Diag;
                if (last == null || (!last.Contains("showGenes") && !last.Contains("chrom渲染") && !last.Contains("宿主挂载")))
                {
                    last = "[P3] 渲染未触发";
                }
                try
                {
                    var eRt2 = _hostedEditor.GetComponent<RectTransform>();
                    var sRt = container.transform.parent as RectTransform;
                    bool cnvOn = false, cgHid = false;
                    var cnv = _hostedEditor.GetComponentInParent<Canvas>(true);
                    if (cnv != null) cnvOn = cnv.enabled;
                    var cg = _hostedEditor.GetComponentInParent<CanvasGroup>(true);
                    if (cg != null) cgHid = cg.alpha < 0.05f;
                    last += " | eW=" + (int)(eRt2 != null ? eRt2.position.y : 0) +
                        " cW=" + (int)container.position.y +
                        " sW=" + (sRt != null ? (int)sRt.position.y : -999) +
                        " cnv=" + (cnvOn ? 1 : 0) + " cgH=" + (cgHid ? 1 : 0) +
                        " eH=" + (int)(eRt2 != null ? eRt2.rect.height : -1) +
                        " cH=" + (int)container.rect.height +
                        // v0.25.76：基因库按钮数 + 各区块高度，一次截图即可定位"库空/区塌"
                        " G=" + Code.Realm.Genome.GenomeBridge_LoadGeneButtons.LastCreated +
                        " secC=" + SecH("_transform_chromosomes") +
                        " secL=" + SecH("_transform_loci") +
                        " secS=" + SecH("_transform_gene_selector");
                }
                catch { }
                Code.Realm.Genome.GenomeBridgeDiag.P3Diag = last;
                return true;
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation][P3] GenomeEditorHost 挂载异常: " + e.Message);
                return false;
            }
        }

        /// <summary>隐藏宿主并结束会话</summary>
        public static void HideHost()
        {
            if (_hostedEditor != null)
            {
                try { _hostedEditor.gameObject.SetActive(false); } catch (Exception) { }
            }
            GenomeEditorSession.EndSession();
        }

        // ---------- 克隆源准备（懒加载一次） ----------

        private static void PrepareCloneSource()
        {
            try
            {
                // v0.25.69：彻底移除 live 克隆（v0.25.67/68 实测闪退——隐藏缓存克隆也崩，
                // 克隆运行时排布的 el 带 live 世界引用/已实例池元素，挂载后空引用）——
                // 回预制体 + el 克隆基线（v0.25.66 稳定不闪）；布局原版化后续另路处理
                // WindowPreloader.getWindowPrefab 是 private static → 反射调用
                var m = HarmonyLib.AccessTools.Method(typeof(WindowPreloader), "getWindowPrefab");
                if (m == null) return;
                var prefab = m.Invoke(null, new object[] { "subspecies" }) as ScrollWindow;
                if (prefab == null || prefab.tabs == null) return;
                // v0.25.41：克隆体原锚点/位置是「相对亚种 transform_content」定义的；
                // 记录原版内容区 rect，挂载时把我们的容器对齐到同一坐标系（否则位置偏移）。
                var srcContent = prefab.transform_content as RectTransform;
                if (srcContent != null) _sourceContentRt = srcContent;

                // 找 Genetics 页签（tab 元素根 = 含 GeneEditor 者）
                var tabs = prefab.tabs.transform.FindAllRecursive<WindowMetaTab>();
                foreach (var tab in tabs)
                {
                    if (tab == null || tab.name != "Genetics") continue;
                    foreach (var el in tab.tab_elements)
                    {
                        if (el == null) continue;
                        if (el.GetComponentInChildren<GeneEditor>(true) != null)
                        {
                            // v0.25.65：克隆源 = 含 GeneEditor 的 el 整体（对齐天人武道 PreferGeneEditorRoot）——
                            // el 含页签布局外壳（VG/fitter/间距容器）。v0.25.63 收窄到 GeneEditor 本体
                            // 丢失外壳 → 内部节点直接对 360 容器裸排 → 布局混乱（用户实测）；
                            // v0.25.57 的"内容根"（向上爬）会爬到 tab 容器带相邻区域（PopulationPyramid）。
                            // el 本身不带亚种窗背景（Background 在 tab 容器层外），残留由剥离链清。
                            _cloneSource = el;
                            _sourceElementRt = _cloneSource as RectTransform;
                            DSDebug.Verbose("[GeneCultivation][P3] 克隆源就绪: " + el.name);
                            return;
                        }
                    }
                }
                DSDebug.Warning("[GeneCultivation][P3] 未找到 Genetics 页签 GeneEditor 克隆源");
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation][P3] 克隆源准备失败: " + e.Message);
            }
        }

        /// <summary>v0.25.67：在窗口（live/prefab 通用）中找 Genetics 页签含 GeneEditor 的
        /// tab 元素（对齐天人 PreferGeneEditorRoot）</summary>
        private static Transform FindGeneticsPanel(Component window)
        {
            if (window == null) return null;
            try
            {
                var tabs = window.GetComponentsInChildren<WindowMetaTab>(true);
                for (int i = 0; i < tabs.Length; i++)
                {
                    var tab = tabs[i];
                    if (tab == null || tab.name != "Genetics") continue;
                    if (tab.tab_elements == null) continue;
                    for (int j = 0; j < tab.tab_elements.Count; j++)
                    {
                        var el = tab.tab_elements[j];
                        if (el == null) continue;
                        if (el.GetComponentInChildren<GeneEditor>(true) != null)
                            return el;
                    }
                }
            }
            catch { }
            return null;
        }

        // ---------- 克隆体处理 ----------

        /// <summary>克隆源收窄：从 GeneEditor 向上爬内容根（对照天人武道已验证逻辑）
        /// 遇 Background/ScrollWindow/SubspeciesWindow 停——内容区之外（亚种窗背景/头像）不进克隆体</summary>
        private static Transform ResolveGeneContentRoot(Transform editorTransform)
        {
            if (editorTransform == null) return null;
            // v0.25.63：克隆源收窄到 GeneEditor 本体（页签组件所在 GameObject + 子树）——
            // 反编译 GeneEditor 字段证明三个区域（_transform_chromosomes/_transform_loci/
            // _transform_gene_selector）+ 两计数文本 + 两选中框全部是其子物体，
            // 克隆本体 = 原版 Genetics 页签精确结构。之前爬到"内容根"（childCount>=2 上爬）
            // 会爬到页签内容容器，把相邻区域组件（PopulationPyramidController 人口金字塔等）
            // 一起包进克隆体 → 激活时 OnEnable 读亚种态 NRE（实测堆栈逐个暴露）。
            var ge = editorTransform.GetComponentInParent<GeneEditor>(true);
            if (ge != null) return ge.transform;
            return editorTransform;
        }

        /// <summary>兜底清理：克隆体残留的窗口级背景（异常路径回退整窗时防御）
        /// v0.25.74：收紧到**克隆体直接子节点**——原版页签内的棋盘底板叫
        /// image_group→mask→image（不叫 Background），而 unit 窗内部有大量合法的
        /// "Background"（血条底、心情条底…）；旧实现按名全树删，一旦克隆源回退到整窗
        /// 会把区内底板一起删掉（"背景图位置不对"的成因之一）。</summary>
        private static void StripForeignUI(GameObject inst)
        {
            if (inst == null) return;
            try
            {
                for (int i = inst.transform.childCount - 1; i >= 0; i--)
                {
                    var t = inst.transform.GetChild(i);
                    if (t == null) continue;
                    string n = t.name ?? "";
                    if (n.IndexOf("Background", System.StringComparison.OrdinalIgnoreCase) >= 0)
                        UnityEngine.Object.Destroy(t.gameObject);
                }
            }
            catch { }
        }

        /// <summary>v0.25.59-60：统一剥离克隆体里的原版"窗级残留组件"——
        /// 实测 NRE 堆栈逐个暴露：StatsRowsContainer.OnEnable→showStats→showTaxonomicRank
        /// （重复8次）→ MetaListNoItems.OnEnable→Cities.hasMetas→get_meta_object（重复3次）。
        /// 这类组件在克隆体激活（SetActive）时 OnEnable 读亚种/全局态，单位窗语境下空引用。
        /// 黑名单统一剥（含空态族基类 BaseEmptyListMono 防其他空态组件）；Destroy 组件后
        /// 激活链不再触发其 OnEnable</summary>
        private static readonly System.Type[] ResidualWindowTypes = new System.Type[]
        {
            typeof(ScrollWindow),
            typeof(SubspeciesWindow),
            typeof(WindowMetaElementBase),
            typeof(StatsRowsContainer),
            typeof(TaxonomyRowsContainer),
            typeof(MetaListNoItems),
            typeof(BaseEmptyListMono),
            typeof(GraphController),
            typeof(PopulationPyramidController)
        };
        private static void StripResidualWindowComps(GameObject inst)
        {
            if (inst == null) return;
            for (int i = 0; i < ResidualWindowTypes.Length; i++)
            {
                try
                {
                    var comps = inst.GetComponentsInChildren(ResidualWindowTypes[i], true);
                    for (int j = 0; j < comps.Length; j++)
                        if (comps[j] != null) UnityEngine.Object.Destroy(comps[j]);
                }
                catch { }
            }
        }

        /// <summary>v0.25.65（对齐天人武道 StripRaceOnlyBehaviours）：清理 el 上 random/shuffle/
        /// debug 按钮的监听——克隆进单位窗后这些按钮无意义且可能触发原版亚种操作</summary>
        private static void StripRaceOnlyBehaviours(GameObject host)
        {
            if (host == null) return;
            try
            {
                UnityEngine.UI.Button[] buttons = host.GetComponentsInChildren<UnityEngine.UI.Button>(true);
                for (int i = 0; i < buttons.Length; i++)
                {
                    UnityEngine.UI.Button b = buttons[i];
                    if (b == null) continue;
                    string n = b.gameObject.name ?? "";
                    if (n.IndexOf("random", StringComparison.OrdinalIgnoreCase) >= 0
                        || n.IndexOf("shuffle", StringComparison.OrdinalIgnoreCase) >= 0
                        || n.IndexOf("debug", StringComparison.OrdinalIgnoreCase) >= 0)
                        b.onClick.RemoveAllListeners();
                }
            }
            catch { }
        }

        /// <summary>v0.25.65（对齐天人武道 StripForeignGeneEditorExtras）：清除 el 内
        /// ForcedGeneInput（强制基因输入）残留物体——亚种窗专属，单位窗无意义</summary>
        private static void StripForcedGeneInput(GameObject host)
        {
            if (host == null) return;
            try
            {
                Transform[] all = host.GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < all.Length; i++)
                {
                    Transform t = all[i];
                    if (t == null) continue;
                    string n = t.name ?? "";
                    if (n.IndexOf("ForcedGeneInput", StringComparison.OrdinalIgnoreCase) < 0) continue;
                    UnityEngine.Object.Destroy(t.gameObject);
                }
            }
            catch { }
        }

        /// <summary>v0.25.64：白名单制通用剥离——静态审计（反编译 GeneEditor 引用链）确定
        /// 页签必需 WorldBox 组件集 = GeneEditor/ChromosomeElement/LocusElement/GeneButton/
        /// DraggableLayoutElement 五类，克隆体内其余所有 WorldBox（Assembly-CSharp）组件均为
        /// 亚种窗残留（PopulationPyramidController/GraphController/StatsRowsContainer/
        /// MetaListNoItems 等全部属此列），一律 DestroyImmediate 立即删除——激活链 SetActive
        /// 前已不存在，不再逐个暴露 NRE；Unity 内置组件（Image/Text/Layout/ScrollRect）保留</summary>
        private static readonly System.Type[] KeepPageTypes = new System.Type[]
        {
            typeof(GeneEditor),
            typeof(ChromosomeElement),
            typeof(LocusElement),
            typeof(GeneButton),
            typeof(DraggableLayoutElement)
        };
        private static void StripForeignBehaviours(GameObject inst)
        {
            if (inst == null) return;
            var mbs = inst.GetComponentsInChildren<MonoBehaviour>(true);
            for (int i = 0; i < mbs.Length; i++)
            {
                var mb = mbs[i];
                if (mb == null) continue;
                var t = mb.GetType();
                string asm;
                try { asm = t.Assembly.GetName().Name ?? ""; }
                catch { continue; }
                if (!asm.Equals("Assembly-CSharp", System.StringComparison.Ordinal)) continue;
                bool keep = false;
                for (int j = 0; j < KeepPageTypes.Length; j++)
                {
                    if (KeepPageTypes[j].IsAssignableFrom(t)) { keep = true; break; }
                }
                if (keep) continue;
                try { UnityEngine.Object.DestroyImmediate(mb); } catch { }
            }
        }

        /// <summary>剥离亚种窗专属组件（离开亚种窗会 NRE）；_initialized 禁止重置</summary>
        private static void StripWindowComponents(GameObject inst)
        {
            var scrolls = inst.GetComponentsInChildren<ScrollWindow>(true);
            foreach (var c in scrolls) UnityEngine.Object.Destroy(c);
            var subspecies = inst.GetComponentsInChildren<SubspeciesWindow>(true);
            foreach (var c in subspecies) UnityEngine.Object.Destroy(c);
            var metaBases = inst.GetComponentsInChildren<WindowMetaElementBase>(true);
            foreach (var c in metaBases) UnityEngine.Object.Destroy(c);
        }

        /// <summary>挂载对齐（v0.25.39 原版布局对齐）
        /// 反编译核对：原版 Genetics 页签内容元素直接挂 transform_content，不改造锚点/尺寸，
        /// 内容高度由 ScrollRectExtended 自行计算（原版不截断机制）。之前强制改克隆体锚点/
        /// 高度（300/700）触发内部布局重排破坏位点渲染——彻底移除强改，克隆体保持原版 rect，
        /// 仅强制重建布局（防标题/位点重叠），超高由 ScrollWindow 滚动查看。</summary>
        private static void AlignToContainer(GameObject inst)
        {
            var rt = inst.GetComponent<RectTransform>();
            if (rt != null) UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
        }
    }
}
