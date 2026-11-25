// ============================================================
// 文件: FxGalleryWindow.cs
// 职责: 特效图库——图元库与超能演出的游戏内预览窗口。
// 入口: Shift+G；ESC 关闭。
// 数据: 图元取自三段规格表用到的全部 art / sub_art / 附加层键；
//       超能取自 AbilityCodexDb，演出按 AbilityCodexFxSpecs 参数实时模拟。
// ============================================================

using System;
using System.Collections.Generic;
using System.IO;
using Code.Combat.Fx;
using Code.Core;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.UI
{
    public partial class FxGalleryWindow : MonoBehaviour
    {
        private static FxGalleryWindow _instance;

        private static readonly string[] SeriesCn =
        {
            "全部", "元素系", "兽化系", "体质系", "感知系", "心灵系", "空间系",
            "时间系", "生命系", "死亡系", "命运系", "机械系", "概念系"
        };

        private static readonly string[] ShakeName = { "无", "轻", "中", "重" };
        private static readonly string[] TerrainName = { "不改地形", "焦土", "坑", "沟", "岩浆", "震裂", "腐蚀", "结霜", "水淹" };
        private static readonly string[] ResidueName = { "无残留", "裂纹", "符文残光", "灰烬", "余烬", "焦痕", "水渍" };
        private static readonly string[] AmbientName = { "无氛围", "虚空扭曲", "空气火花", "薄雾", "浮烬", "魂火" };

        private bool _visible;
        private Rect _rect;
        private bool _dragging;
        private Vector2 _dragOffset;

        private int _tab;                       // 0 图元库 / 1 超能演出
        private readonly List<string> _arts = new List<string>();
        private readonly List<AbilityCodexEntry> _entries = new List<AbilityCodexEntry>();
        private bool _catalogReady;

        private int _artIndex;
        private Vector2 _artScroll;
        private float _artStart;
        private string _exportMsg = "";

        private int _seriesFilter;              // 0 = 全部
        private int _entryIndex;
        private Vector2 _entryScroll;
        private int _stage = 1;
        private bool _autoPlay = true;
        private float _playStart;

        private GUIStyle _titleStyle;
        private GUIStyle _rowStyle;
        private GUIStyle _smallStyle;

        private static FxGalleryWindow Instance
        {
            get
            {
                if (_instance != null) return _instance;
                var go = new GameObject("[GeneCultivation] FxGallery");
                DontDestroyOnLoad(go);
                _instance = go.AddComponent<FxGalleryWindow>();
                return _instance;
            }
        }

        public static void Toggle()
        {
            FxGalleryWindow w = Instance;
            w._visible = !w._visible;
            w._playStart = Time.realtimeSinceStartup;
            if (w._visible) w.EnsureCatalog();
        }

        private void Awake()
        {
            _instance = this;
            float w = Mathf.Min(980f, Screen.width - 40f);
            float h = Mathf.Min(640f, Screen.height - 40f);
            _rect = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape) && _visible) _visible = false;
            if ((Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKeyDown(KeyCode.G))
                Toggle();
        }

        private void OnGUI()
        {
            if (!_visible) return;
            try
            {
                using (DSGUISkinInjector.Inject(14))
                {
                    DoGUI();
                }
            }
            catch (Exception e)
            {
                DSDebug.Error("[特效图库] 绘制异常，自动关闭: " + e.Message);
                _visible = false;
            }
        }

        private void EnsureStyles()
        {
            if (_titleStyle != null) return;
            _titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold };
            _titleStyle.normal.textColor = new Color(1f, 0.88f, 0.62f);
            _rowStyle = new GUIStyle(GUI.skin.button) { alignment = TextAnchor.MiddleLeft, fontSize = 13 };
            _rowStyle.normal.textColor = Color.white;
            _smallStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, wordWrap = true };
            _smallStyle.normal.textColor = new Color(0.78f, 0.82f, 0.9f);
            // v0.59.16：字体倍率放大后不再上下裁字
            DSGUISkinHelper.AllowOverflow(_titleStyle, _rowStyle, _smallStyle);
        }

        private void DoGUI()
        {
            EnsureStyles();
            HandleDrag();
            GUI.DrawTexture(_rect, DSUITheme.WindowBgTexture);

            Rect title = new Rect(_rect.x, _rect.y, _rect.width, 34f);
            GUI.DrawTexture(title, DSUITheme.TitleBarBgTexture);
            GUI.Label(new Rect(title.x + 12f, title.y + 7f, title.width - 60f, 22f), "特效图库", _titleStyle);
            if (GUI.Button(new Rect(title.xMax - 34f, title.y + 4f, 28f, 26f), "×"))
                _visible = false;

            if (GUI.Button(new Rect(_rect.x + 12f, _rect.y + 40f, 110f, 26f), _tab == 0 ? "图元库 ●" : "图元库")) _tab = 0;
            if (GUI.Button(new Rect(_rect.x + 128f, _rect.y + 40f, 110f, 26f), _tab == 1 ? "超能演出 ●" : "超能演出")) _tab = 1;
            if (GUI.Button(new Rect(_rect.x + 244f, _rect.y + 40f, 110f, 26f), _tab == 2 ? "外部帧书 ●" : "外部帧书")) _tab = 2;

            Rect body = new Rect(_rect.x + 10f, _rect.y + 72f, _rect.width - 20f, _rect.height - 82f);
            if (_tab == 0) DrawArtTab(body);
            else if (_tab == 1) DrawAbilityTab(body);
            else DrawExternalTab(body);
        }

        private void HandleDrag()
        {
            Event e = Event.current;
            if (e == null) return;
            Rect title = new Rect(_rect.x, _rect.y, _rect.width, 34f);
            if (e.type == EventType.MouseDown && title.Contains(e.mousePosition)
                && e.mousePosition.x < _rect.xMax - 40f)
            {
                _dragging = true;
                _dragOffset = e.mousePosition - _rect.position;
                e.Use();
            }
            else if (e.type == EventType.MouseDrag && _dragging)
            {
                _rect.position = e.mousePosition - _dragOffset;
                e.Use();
            }
            else if (e.type == EventType.MouseUp && _dragging)
            {
                _dragging = false;
            }
        }

        // ---------------------------------------------------------------- 图元库

        private void DrawArtTab(Rect body)
        {
            float listW = 300f;
            Rect listRect = new Rect(body.x, body.y, listW, body.height);
            Rect viewRect = new Rect(body.x + listW + 10f, body.y, body.width - listW - 10f, body.height);

            if (_arts.Count == 0)
            {
                GUI.Label(new Rect(listRect.x, listRect.y, listRect.width, 24f), "没有可用图元", _smallStyle);
                return;
            }
            if (Event.current != null && Event.current.type == EventType.ScrollWheel && listRect.Contains(Event.current.mousePosition))
            {
                _artScroll.y += Event.current.delta.y * 24f;
                Event.current.Use();
            }

            Rect content = new Rect(0f, 0f, listW - 20f, Mathf.Max(listRect.height, _arts.Count * 26f + 8f));
            _artScroll = GUI.BeginScrollView(listRect, _artScroll, content);
            for (int i = 0; i < _arts.Count; i++)
            {
                Rect row = new Rect(0f, i * 26f, content.width, 24f);
                if (i == _artIndex) GUI.backgroundColor = new Color(0.45f, 0.38f, 0.18f);
                if (GUI.Button(row, "  " + _arts[i], _rowStyle) && i != _artIndex)
                {
                    _artIndex = i;
                    _artStart = Time.realtimeSinceStartup;
                }
                GUI.backgroundColor = Color.white;
            }
            GUI.EndScrollView();

            DrawArtPreview(viewRect);
        }

        private void DrawArtPreview(Rect view)
        {
            if (_artIndex < 0 || _artIndex >= _arts.Count) return;
            string key = _arts[_artIndex];
            Sprite sp = AbilityCodexArt.TryResolve(key);
            // v0.59.32：帧书实播——元素类/剑弧/爆闪/落雷直接翻页播放，
            // 不再拿静态帧旋转假装"在动"。
            FxFlipbook flip;
            bool isFlip = Code.Combat.Fx.CombatFxArt.TryFlipAny(key, out flip) && flip.Ready;
            GUI.DrawTexture(new Rect(view.x, view.y, view.width, view.height), DSUITheme.WindowBgTexture);

            float box = Mathf.Min(view.width - 40f, view.height - 185f);
            Rect boxRect = new Rect(view.x + (view.width - box) * 0.5f, view.y + 16f, box, box);
            GUI.DrawTexture(boxRect, Texture2D.blackTexture);
            float t = Time.realtimeSinceStartup - _artStart;
            int flipFrame = -1;
            if (isFlip)
            {
                int len = flip.Frames.Length;
                flipFrame = flip.Loop ? (int)(t * flip.Fps) % len : Mathf.Min((int)(t * flip.Fps), len - 1);
                // 单次帧书播完后回到第 0 帧静止，选中其它图元或双击重播由 _artStart 重置
                DrawSprite(boxRect, flip.Frames[flipFrame], Color.white);
            }
            else if (sp != null)
            {
                float pulse = 0.86f + 0.06f * Mathf.Sin(t * 2.2f);
                Matrix4x4 old = GUI.matrix;
                GUIUtility.RotateAroundPivot((t * 24f) % 360f, boxRect.center);
                DrawSprite(boxRect, sp, new Color(1f, 1f, 1f, pulse));
                GUI.matrix = old;
            }
            else
            {
                GUI.Label(new Rect(boxRect.x, boxRect.center.y - 10f, boxRect.width, 24f), "未注册图元", _smallStyle);
            }

            float y = view.y + 20f + box;
            GUI.Label(new Rect(view.x + 20f, y, view.width - 40f, 24f), key, _titleStyle);
            y += 26f;
            if (isFlip)
            {
                GUI.Label(new Rect(view.x + 20f, y, view.width - 40f, 22f), string.Format(
                    "序列帧 {0} 帧 @ {1:0} fps · {2}", flip.Frames.Length, flip.Fps, flip.Loop ? "循环" : "单次"), _smallStyle);
                y += 22f;
            }
            else if (sp != null)
            {
                Texture2D tex = sp.texture;
                Rect tr = sp.textureRect;
                GUI.Label(new Rect(view.x + 20f, y, view.width - 40f,
                    22f), string.Format("贴图 {0}×{1}（所在图集 {2}×{3}）", (int)tr.width, (int)tr.height, tex.width, tex.height), _smallStyle);
                y += 22f;
            }
            GUI.Label(new Rect(view.x + 20f, y, view.width - 40f, 44f),
                "← → 切换图元；窗口可拖动标题栏移动。图元只存 alpha，颜色由粒子或技能主色染出。", _smallStyle);

            // 胶片条：帧书逐帧缩略图，当前帧高亮（静态图元不画）
            if (isFlip) DrawFilmstrip(new Rect(view.x + 16f, view.yMax - 74f, view.width - 190f, 48f), flip, flipFrame);

            if (GUI.Button(new Rect(view.x + 20f, view.yMax - 34f, 150f, 26f), "导出全部图元 PNG"))
                _exportMsg = ExportAll();
            if (!string.IsNullOrEmpty(_exportMsg))
                GUI.Label(new Rect(view.x + 178f, view.yMax - 32f, view.width - 198f, 40f), _exportMsg, _smallStyle);
        }

        /// <summary>v0.59.32：帧书胶片条——逐帧缩略 + 当前帧描金。</summary>
        private void DrawFilmstrip(Rect area, FxFlipbook pBook, int pCurrent)
        {
            int len = pBook.Frames.Length;
            float thumb = Mathf.Min(42f, area.height);
            float step = Mathf.Min(thumb + 4f, area.width / Mathf.Max(1, len));
            float x0 = area.x + Mathf.Max(0f, (area.width - len * step) * 0.5f);
            for (int i = 0; i < len; i++)
            {
                Rect r = new Rect(x0 + i * step, area.y, thumb, thumb);
                if (i == pCurrent)
                {
                    GUI.backgroundColor = new Color(0.45f, 0.38f, 0.18f);
                    GUI.Box(new Rect(r.x - 2f, r.y - 2f, r.width + 4f, r.height + 4f), GUIContent.none);
                    GUI.backgroundColor = Color.white;
                }
                GUI.DrawTexture(r, Texture2D.blackTexture);
                DrawSprite(r, pBook.Frames[i], Color.white);
            }
        }

        // ---------------------------------------------------------------- 超能演出

        private void DrawAbilityTab(Rect body)
        {
            EnsureCatalog();
            float listW = 320f;
            Rect filterRect = new Rect(body.x, body.y, body.width, 30f);
            Rect listRect = new Rect(body.x, body.y + 34f, listW, body.height - 34f);
            Rect viewRect = new Rect(body.x + listW + 10f, body.y + 34f, body.width - listW - 10f, body.height - 34f);

            GUI.BeginGroup(filterRect);
            for (int i = 0; i < SeriesCn.Length; i++)
            {
                Rect b = new Rect(i * 68f, 0f, 64f, 26f);
                if (i == _seriesFilter) GUI.backgroundColor = new Color(0.45f, 0.38f, 0.18f);
                if (GUI.Button(b, SeriesCn[i]) && i != _seriesFilter)
                {
                    _seriesFilter = i;
                    RebuildEntryList();
                }
                GUI.backgroundColor = Color.white;
            }
            GUI.EndGroup();

            if (Event.current != null && Event.current.type == EventType.ScrollWheel && listRect.Contains(Event.current.mousePosition))
            {
                _entryScroll.y += Event.current.delta.y * 24f;
                Event.current.Use();
            }

            Rect content = new Rect(0f, 0f, listW - 20f, Mathf.Max(listRect.height, _entries.Count * 26f + 8f));
            _entryScroll = GUI.BeginScrollView(listRect, _entryScroll, content);
            for (int i = 0; i < _entries.Count; i++)
            {
                AbilityCodexEntry e = _entries[i];
                Rect row = new Rect(0f, i * 26f, content.width, 24f);
                if (i == _entryIndex) GUI.backgroundColor = new Color(0.45f, 0.38f, 0.18f);
                GUI.color = DSUITheme.GetTierColor(e.Tier);
                if (GUI.Button(row, string.Format("  #{0} {1}  {2}级", NumberOf(e), e.Name, TierName(e.Tier)), _rowStyle) && i != _entryIndex)
                {
                    _entryIndex = i;
                    _playStart = Time.realtimeSinceStartup;
                }
                GUI.color = Color.white;
                GUI.backgroundColor = Color.white;
            }
            GUI.EndScrollView();

            DrawAbilityPreview(viewRect);
        }

        private void DrawAbilityPreview(Rect view)
        {
            if (_entryIndex < 0 || _entryIndex >= _entries.Count) return;
            AbilityCodexEntry entry = _entries[_entryIndex];
            CodexStageFx fx = AbilityCodexFxSpecs.Of(entry.Id, _stage);
            GUI.DrawTexture(new Rect(view.x, view.y, view.width, view.height), DSUITheme.WindowBgTexture);

            // 顶部：名称 / 品阶 / 三段切换
            GUI.Label(new Rect(view.x + 16f, view.y + 10f, view.width - 140f, 26f),
                "#" + NumberOf(entry) + " " + entry.Name, _titleStyle);
            GUI.color = DSUITheme.GetTierColor(entry.Tier);
            GUI.Label(new Rect(view.x + view.width - 190f, view.y + 10f, 170f, 24f),
                TierName(entry.Tier) + "级 · " + SeriesName((int)entry.Series), _smallStyle);
            GUI.color = Color.white;

            float bx = view.x + view.width - 178f;
            for (int k = 1; k <= 3; k++)
            {
                if (k == _stage) GUI.backgroundColor = new Color(0.45f, 0.38f, 0.18f);
                if (GUI.Button(new Rect(bx + (k - 1) * 46f, view.y + 38f, 42f, 24f), k + "段") && k != _stage)
                {
                    _stage = k;
                    _playStart = Time.realtimeSinceStartup;
                }
                GUI.backgroundColor = Color.white;
            }
            if (GUI.Button(new Rect(bx + 3 * 46f, view.y + 38f, 56f, 24f), _autoPlay ? "循环●" : "循环"))
                _autoPlay = !_autoPlay;

            if (fx == null)
            {
                GUI.Label(new Rect(view.x + 20f, view.y + 90f, view.width - 40f, 30f), "该段没有演出规格", _smallStyle);
                return;
            }

            // 画布：按相位实时模拟
            float box = Mathf.Min(view.width - 40f, view.height - 250f);
            Rect boxRect = new Rect(view.x + (view.width - box) * 0.5f, view.y + 74f, box, box);
            GUI.DrawTexture(boxRect, Texture2D.blackTexture);

            float tm = Mathf.Max(0.01f, fx.TimeMult);
            float lead = (fx.Windup + fx.Charge) * tm;
            float total = (fx.Windup + fx.Charge + fx.Release + fx.Impact + fx.Settle) * tm;
            float t = _autoPlay ? (Time.realtimeSinceStartup - _playStart) % total : 0f;
            float size, alpha;
            if (t < lead)
            {
                float k = t / Mathf.Max(0.01f, lead);
                size = Mathf.Lerp(fx.Size0 * 0.45f, fx.Size0, k);
                alpha = Mathf.Lerp(0.15f, fx.Alpha0, k);
            }
            else
            {
                float k = (t - lead) / Mathf.Max(0.01f, total - lead);
                size = Mathf.Lerp(fx.Size0, fx.Size1, k);
                alpha = Mathf.Lerp(fx.Alpha0, fx.Alpha1, k);
            }
            if (!_autoPlay) { size = fx.Size0; alpha = fx.Alpha0; }

            float px = Mathf.Clamp(size * 130f, 8f, box * 1.4f);
            Color tint = fx.Tint;
            Color draw = new Color(tint.r, tint.g, tint.b, Mathf.Clamp01(alpha));

            // 附加层（后画）
            if (fx.Extras != null)
            {
                for (int i = 0; i < Mathf.Min(2, fx.Extras.Length); i++)
                {
                    Sprite ex = AbilityCodexArt.TryResolve(fx.Extras[i]);
                    if (ex == null) continue;
                    float es = px * (0.55f + 0.1f * i);
                    Rect er = new Rect(boxRect.center.x - es * 0.5f, boxRect.center.y - es * 0.5f, es, es);
                    DrawSprite(er, ex, new Color(tint.r, tint.g, tint.b, draw.a * 0.45f));
                }
            }
            // v0.59.32：主图元若为帧书则实播（循环按帧率翻页 / 单次按相位归一），
            // 不再叠加假旋转；静态图元保留旋转脉动。
            FxFlipbook mainFlip;
            bool mainIsFlip = Code.Combat.Fx.CombatFxArt.TryFlipAny(fx.Art, out mainFlip) && mainFlip.Ready;
            Sprite main = AbilityCodexArt.TryResolve(fx.Art);
            if (mainIsFlip)
            {
                int len = mainFlip.Frames.Length;
                int f = mainFlip.Loop
                    ? (int)(t * mainFlip.Fps) % len
                    : Mathf.Min((int)(Mathf.Clamp01((t - lead) / Mathf.Max(0.01f, total - lead)) * len), len - 1);
                Rect r = new Rect(boxRect.center.x - px * 0.5f, boxRect.center.y - px * 0.5f, px, px);
                DrawSprite(r, mainFlip.Frames[f], draw);
            }
            else if (main != null)
            {
                Rect r = new Rect(boxRect.center.x - px * 0.5f, boxRect.center.y - px * 0.5f, px, px);
                Matrix4x4 old = GUI.matrix;
                GUIUtility.RotateAroundPivot((t * fx.Spin) % 360f, r.center);
                DrawSprite(r, main, draw);
                GUI.matrix = old;
            }
            Sprite sub = AbilityCodexArt.TryResolve(fx.SubArt);
            if (sub != null && sub != main)
            {
                float ss = px * 1.25f;
                Rect r = new Rect(boxRect.center.x - ss * 0.5f, boxRect.center.y - ss * 0.5f, ss, ss);
                DrawSprite(r, sub, new Color(tint.r, tint.g, tint.b, draw.a * 0.22f));
            }

            // 时间轴
            Rect bar = new Rect(boxRect.x, boxRect.yMax + 8f, boxRect.width, 6f);
            GUI.DrawTexture(bar, Texture2D.blackTexture);
            GUI.DrawTexture(new Rect(bar.x, bar.y, bar.width * Mathf.Clamp01(t / total), bar.height), DSUITheme.AccentBlueTexture);

            // 参数
            float y = bar.yMax + 10f;
            GUI.Label(new Rect(view.x + 16f, y, view.width - 32f, 22f), string.Format(
                "相位 起手 {0:0.00}s / 蓄力 {1:0.00}s / 释放 {2:0.00}s / 命中 {3:0.00}s / 余韵 {4:0.00}s   ×{5:0.00}",
                fx.Windup, fx.Charge, fx.Release, fx.Impact, fx.Settle, fx.TimeMult), _smallStyle);
            y += 20f;
            GUI.Label(new Rect(view.x + 16f, y, view.width - 32f, 22f), string.Format(
                "粒子 尺寸 {0:0.00}→{1:0.00}  透明 {2:0.00}→{3:0.00}  寿命 {4:0.00}s  自转 {5:0}°/s  数量 {6}",
                fx.Size0, fx.Size1, fx.Alpha0, fx.Alpha1, fx.Life, fx.Spin, fx.Count), _smallStyle);
            y += 20f;
            GUI.Label(new Rect(view.x + 16f, y, view.width - 32f, 22f), string.Format(
                "环境 {0} · {1} · {2}   震屏 {3}   停顿 {4:0.00}s",
                TerrainName[Mathf.Clamp(fx.Terrain, 0, TerrainName.Length - 1)],
                ResidueName[Mathf.Clamp(fx.Residue, 0, ResidueName.Length - 1)],
                AmbientName[Mathf.Clamp(fx.Ambient, 0, AmbientName.Length - 1)],
                ShakeName[Mathf.Clamp(fx.Shake, 0, ShakeName.Length - 1)],
                fx.HitStop), _smallStyle);
            y += 20f;
            string extras = (fx.Extras == null || fx.Extras.Length == 0) ? "无" : string.Join("、", fx.Extras);
            GUI.Label(new Rect(view.x + 16f, y, view.width - 32f, 22f), "附加层 " + extras, _smallStyle);
        }

        // ---------------------------------------------------------------- 数据与工具

        /// <summary>把图库里的全部图元导出成 PNG，便于美术直接替换（放回 GameResources/fx/ 即生效）。</summary>
        private string ExportAll()
        {
            try
            {
                string dir = Path.Combine(Application.persistentDataPath, "GeneCultivation", "fx_export");
                Directory.CreateDirectory(dir);
                int ok = 0, fail = 0;
                for (int i = 0; i < _arts.Count; i++)
                {
                    Sprite sp = AbilityCodexArt.TryResolve(_arts[i]);
                    if (sp == null) { fail++; continue; }
                    if (SaveSpritePng(sp, Path.Combine(dir, _arts[i] + ".png"))) ok++;
                    else fail++;
                }
                return string.Format("已导出 {0} 张（失败 {1}）：{2}", ok, fail, dir);
            }
            catch (Exception e)
            {
                return "导出失败: " + e.Message;
            }
        }

        private static bool SaveSpritePng(Sprite pSprite, string pPath)
        {
            try
            {
                Texture2D src = pSprite.texture;
                Rect tr = pSprite.textureRect;
                int w = Mathf.Max(1, (int)tr.width);
                int h = Mathf.Max(1, (int)tr.height);
                Color[] px = src.GetPixels((int)tr.x, (int)tr.y, w, h);
                Texture2D outTex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                outTex.SetPixels(px);
                outTex.Apply();
                File.WriteAllBytes(pPath, outTex.EncodeToPNG());
                UnityEngine.Object.Destroy(outTex);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void EnsureCatalog()
        {
            if (_catalogReady) return;
            _catalogReady = true;
            var set = new HashSet<string>();
            AddArt(set, "RuneRing");
            AddArt(set, "DivineCircle");
            AddArt(set, "DivineVision");
            AddArt(set, "Burst");
            string[] hand = { "HandCrack", "HandRuneGlow", "HandAsh", "HandEmber", "HandScorch",
                "HandWaterStain", "HandVoidWarp", "HandSparkAir", "HandMist", "HandEmbersFloat",
                "HandSoulWisp", "HandCultivatorMark" };
            for (int i = 0; i < hand.Length; i++) AddArt(set, hand[i]);
            // 效果图元（不在技能规格表里，手动登记）：位移落点断口环
            AddArt(set, "ShiftRing0");
            AddArt(set, "ShiftRing1");
            AddArt(set, "ShiftRing2");
            foreach (AbilityCodexEntry e in AbilityCodexDb.All)
            {
                for (int st = 1; st <= 3; st++)
                {
                    CodexStageFx fx = AbilityCodexFxSpecs.Of(e.Id, st);
                    if (fx == null) continue;
                    AddArt(set, fx.Art);
                    AddArt(set, fx.SubArt);
                    if (fx.Extras != null)
                        for (int i = 0; i < fx.Extras.Length; i++) AddArt(set, fx.Extras[i]);
                }
            }
            _arts.AddRange(set);
            _arts.Sort(StringComparer.Ordinal);
            RebuildEntryList();
        }

        private static void AddArt(HashSet<string> pSet, string pKey)
        {
            if (string.IsNullOrEmpty(pKey) || pKey == "—") return;
            if (AbilityCodexArt.TryResolve(pKey) != null) pSet.Add(pKey);
        }

        private void RebuildEntryList()
        {
            _entries.Clear();
            if (_seriesFilter == 0)
            {
                for (int i = 0; i < AbilityCodexDb.All.Count; i++) _entries.Add(AbilityCodexDb.All[i]);
            }
            else
            {
                IReadOnlyList<AbilityCodexEntry> list = AbilityCodexDb.BySeries((AbilitySeries)(_seriesFilter - 1));
                for (int i = 0; i < list.Count; i++) _entries.Add(list[i]);
            }
            _entryIndex = Mathf.Clamp(_entryIndex, 0, Mathf.Max(0, _entries.Count - 1));
            _entryScroll = Vector2.zero;
        }

        private static void DrawSprite(Rect pRect, Sprite pSprite, Color pColor)
        {
            if (pSprite == null) return;
            Texture2D tex = pSprite.texture;
            if (tex == null) return;
            Rect tr = pSprite.textureRect;
            Rect uv = new Rect(tr.x / tex.width, tr.y / tex.height, tr.width / tex.width, tr.height / tex.height);
            Color old = GUI.color;
            GUI.color = pColor;
            GUI.DrawTextureWithTexCoords(pRect, tex, uv);
            GUI.color = old;
        }

        private static string SeriesName(int pSeries)
        {
            int i = pSeries + 1;
            return i > 0 && i < SeriesCn.Length ? SeriesCn[i] : "未知";
        }

        private static string TierName(int pTier)
        {
            string[] names = { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS" };
            return pTier >= 1 && pTier <= names.Length ? names[pTier - 1] : (pTier + "阶");
        }

        private static string NumberOf(AbilityCodexEntry pEntry)
        {
            string id = pEntry.Id ?? "";
            int idx = id.LastIndexOf('_');
            if (idx >= 0 && idx + 1 < id.Length)
            {
                string s = id.Substring(idx + 1);
                if (s.Length > 3) s = s.Substring(s.Length - 3);
                return s;
            }
            return id;
        }
    }
}
