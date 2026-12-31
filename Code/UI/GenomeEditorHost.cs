
using System;
using UnityEngine;
using UnityEngine.UI;
using Code.Core;
using Code.Realm.Genome;

namespace Code.UI
{
    public static class GenomeEditorHost
    {
        private static bool _sourcePrepared = false;
        private static Transform _cloneSource;
        private static GeneEditor _hostedEditor;
        private static RectTransform _sourceContentRt;
        private static RectTransform _sourceElementRt;
        private static long _mountedActorId = 0L;
        private static long _failedActorId = -1L;
        private static bool _mounting = false;
        private static MonoBehaviour _runner;

        public static bool EnsureHost(Actor actor, RectTransform container)
        {
            if (actor == null || container == null) return false;
            long actorId = 0L;
            Code.Core.Safe.Run("GenomeEditorHost", () => { actorId = actor.getID(); });

            if (_hostedEditor != null && _mountedActorId == actorId && _hostedEditor.gameObject.activeInHierarchy)
                return true;
            if (_mounting) return true;
            if (_failedActorId == actorId) return false;

            _mounting = true;
            EnsureRunner().StartCoroutine(MountRoutine(actor, container, actorId));
            return true;
        }

        private static System.Collections.IEnumerator MountRoutine(Actor actor, RectTransform container, long actorId)
        {
            yield return null;
            int waited = 0;
            while (waited < 30 && (container == null || !container.gameObject.activeInHierarchy))
            {
                waited++;
                yield return null;
            }
            yield return null;
            bool ok = false;
            try { ok = MountSync(actor, container); }
            catch (Exception e) { Code.Core.Safe.Report("GenomeEditorHost", e); }
            if (ok)
            {
                _mountedActorId = actorId;
                _failedActorId = -1;
                yield return null;
                LogLayout(container);
                float t0 = UnityEngine.Time.realtimeSinceStartup;
                while (UnityEngine.Time.realtimeSinceStartup - t0 < 0.4f) yield return null;
                LogLayout(container);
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

        private static MonoBehaviour EnsureRunner()
        {
            if (_runner != null) return _runner;
            var go = new GameObject("[GC]MountRunner");
            UnityEngine.Object.DontDestroyOnLoad(go);
            _runner = go.AddComponent<MountRunner>();
            return _runner;
        }

        private class MountRunner : MonoBehaviour { }

        private static int SecH(string geneEditorField)
        {
            try
            {
                var f = HarmonyLib.AccessTools.Field(typeof(GeneEditor), geneEditorField);
                var t = f != null ? f.GetValue(_hostedEditor) as Transform : null;
                var rt = t as RectTransform;
                return rt != null ? (int)rt.rect.height : -1;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GenomeEditorHost", __safeEx); return -1; }
        }

        private static void Step(int n, string what)
        {
            string s = "[P3] mount step " + n + " " + what + " t=" + (int)(UnityEngine.Time.realtimeSinceStartup * 1000f);
            Code.Core.Safe.Run("GenomeEditorHost", () => { if (Code.Core.GeneCultivationConfig.EnableVerboseLog) Debug.Log("[GeneCultivation]" + s); });
            Code.Realm.Genome.GenomeBridgeDiag.P3Diag = s;
        }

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
                AppendElKids(sb, elRt);
                if (Code.Core.GeneCultivationConfig.EnableVerboseLog) Debug.Log("[GeneCultivation]" + sb.ToString());
            }
            catch (Exception e) { Code.Core.Safe.Report("GenomeEditorHost", e); }
        }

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
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GenomeEditorHost", __safeEx); sb.Append(" vlgFlags=err"); }
        }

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
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GenomeEditorHost", __safeEx); sb.Append("kidsH=err"); }
        }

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
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GenomeEditorHost", __safeEx); return "err"; }
        }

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
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GenomeEditorHost", __safeEx); sb.Append(tag).Append("=err"); }
        }

        private static bool MountSync(Actor actor, RectTransform container)
        {
            if (container == null) return false;
            Transform cloneRoot = null;
            try
            {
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
                    Step(3, "Instantiate");
                    var tmp = new GameObject("[GC]HostTmp", typeof(RectTransform));
                    tmp.SetActive(false);
                    GameObject inst = UnityEngine.Object.Instantiate(_cloneSource.gameObject, tmp.transform, false);
                    inst.SetActive(false);
                    UnityEngine.Object.Destroy(tmp);
                    Step(4, "Strip");
                    StripWindowComponents(inst);
                    StripForeignUI(inst);
                    StripResidualWindowComps(inst);
                    ClearRandomShuffleDebugListeners(inst);
                    StripForcedGeneInput(inst);
                    AlignToContainer(inst);
                    cloneRoot = inst.transform;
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
                    catch (System.Exception __safeEx) { Code.Core.Safe.Report("GenomeEditorHost", __safeEx); }
                    Transform hostAnchor = container.Find("GeneEditorHost");
                    if (hostAnchor == null) hostAnchor = container;
                    inst.transform.SetParent(hostAnchor, false);
                    var instRt = inst.GetComponent<RectTransform>();
                    if (instRt != null)
                    {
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
                    try
                    {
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
                    catch (System.Exception __safeEx) { Code.Core.Safe.Report("GenomeEditorHost", __safeEx); }
                    Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] 挂载中";
                    Step(5, "Activate");
                    bool wasActive = _hostedEditor.gameObject.activeInHierarchy;
                    _hostedEditor.enabled = true;
                    _hostedEditor.gameObject.SetActive(true);
                    string afterActivate = Code.Realm.Genome.GenomeBridgeDiag.P3Diag ?? "";
                    if (wasActive || afterActivate.IndexOf("chrom渲染", StringComparison.Ordinal) < 0)
                    {
                        Step(6, "Load");
                        var loadMethod = HarmonyLib.AccessTools.Method(typeof(GeneEditor), nameof(GeneEditor.load));
                        if (loadMethod != null) loadMethod.Invoke(_hostedEditor, null);
                    }
                    Step(7, "LayoutDirty");
                    var rebuildRt = _hostedEditor.GetComponent<RectTransform>();
                    if (rebuildRt != null)
                    {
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
                        UnityEngine.UI.LayoutRebuilder.MarkLayoutForRebuild(rebuildRt);
                        Transform[] anchors =
                        {
                            _hostedEditor.transform,
                            HarmonyLib.AccessTools.Field(typeof(GeneEditor), nameof(GeneEditor._transform_chromosomes))?.GetValue(_hostedEditor) as Transform,
                            HarmonyLib.AccessTools.Field(typeof(GeneEditor), nameof(GeneEditor._transform_loci))?.GetValue(_hostedEditor) as Transform,
                            HarmonyLib.AccessTools.Field(typeof(GeneEditor), nameof(GeneEditor._transform_gene_selector))?.GetValue(_hostedEditor) as Transform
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
                                catch (System.Exception __safeEx) { Code.Core.Safe.Report("GenomeEditorHost", __safeEx); }
                                if (cloneRoot != null && cur == cloneRoot) break;
                                if (cur.parent == null) break;
                                cur = cur.parent;
                            }
                        }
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
                        catch (System.Exception __safeEx) { Code.Core.Safe.Report("GenomeEditorHost", __safeEx); }
                    }
                }
                catch (Exception actEx)
                {
                    Code.Core.Safe.Report("GenomeEditorHost", actEx);
                    Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] 激活异常: " + actEx.Message;
                    return false;
                }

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
                        " G=" + Code.Realm.Genome.GenomeBridge_LoadGeneButtons.LastCreated +
                        " secC=" + SecH("_transform_chromosomes") +
                        " secL=" + SecH("_transform_loci") +
                        " secS=" + SecH("_transform_gene_selector");
                }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("GenomeEditorHost", __safeEx); }
                Code.Realm.Genome.GenomeBridgeDiag.P3Diag = last;
                return true;
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("GenomeEditorHost", e);
                return false;
            }
        }

        public static void HideHost()
        {
            if (_hostedEditor != null)
            {
                Code.Core.Safe.Run("GenomeEditorHost", () => { _hostedEditor.gameObject.SetActive(false); });
            }
            GenomeEditorSession.EndSession();
        }


        private static void PrepareCloneSource()
        {
            try
            {
                var m = HarmonyLib.AccessTools.Method(typeof(WindowPreloader), nameof(WindowPreloader.getWindowPrefab));
                if (m == null) return;
                var prefab = m.Invoke(null, new object[] { "subspecies" }) as ScrollWindow;
                if (prefab == null || prefab.tabs == null) return;
                var srcContent = prefab.transform_content as RectTransform;
                if (srcContent != null) _sourceContentRt = srcContent;

                var tabs = prefab.tabs.transform.FindAllRecursive<WindowMetaTab>();
                foreach (var tab in tabs)
                {
                    if (tab == null || tab.name != "Genetics") continue;
                    foreach (var el in tab.tab_elements)
                    {
                        if (el == null) continue;
                        if (el.GetComponentInChildren<GeneEditor>(true) != null)
                        {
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
            { Code.Core.Safe.Report("GenomeEditorHost", e); }
        }



        private static Transform ResolveGeneContentRoot(Transform editorTransform)
        {
            if (editorTransform == null) return null;
            var ge = editorTransform.GetComponentInParent<GeneEditor>(true);
            if (ge != null) return ge.transform;
            return editorTransform;
        }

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
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GenomeEditorHost", __safeEx); }
        }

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
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("GenomeEditorHost", __safeEx); }
            }
        }

        private static void ClearRandomShuffleDebugListeners(GameObject host)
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
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GenomeEditorHost", __safeEx); }
        }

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
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("GenomeEditorHost", __safeEx); }
        }

        private static readonly System.Type[] KeepPageTypes = new System.Type[]
        {
            typeof(GeneEditor),
            typeof(ChromosomeElement),
            typeof(LocusElement),
            typeof(GeneButton),
            typeof(DraggableLayoutElement)
        };

        private static void StripWindowComponents(GameObject inst)
        {
            var scrolls = inst.GetComponentsInChildren<ScrollWindow>(true);
            foreach (var c in scrolls) UnityEngine.Object.Destroy(c);
            var subspecies = inst.GetComponentsInChildren<SubspeciesWindow>(true);
            foreach (var c in subspecies) UnityEngine.Object.Destroy(c);
            var metaBases = inst.GetComponentsInChildren<WindowMetaElementBase>(true);
            foreach (var c in metaBases) UnityEngine.Object.Destroy(c);
        }

        private static void AlignToContainer(GameObject inst)
        {
            var rt = inst.GetComponent<RectTransform>();
            if (rt != null) UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
        }
    }
}
