using System;
using UnityEngine;

namespace Code.UI
{
	/// <summary>
	/// v0.26.10：《超能协定》法典窗口（独立于超能图鉴）。
	/// Shift+P 开关；内容 = 标题 + 前言四幕（pact_act_1..4）+ 注脚（pact_note）。
	/// 纯叙事展示：不读不写任何数值/判定，文案全部来自 Locales。
	/// v0.27.46：改为《我的世界》帕秋莉手册式翻页书——封面页/目录页/四幕正文页/封底页，
	/// 双页展开（羊皮纸纸页），左右箭头与触屏横滑翻页，目录点击跳页，页脚页码。
	/// </summary>
	public class PactCodexWindow : MonoBehaviour
	{
		private static PactCodexWindow _instance;
		public static PactCodexWindow Instance => _instance;
		private bool _visible;
		private Rect _windowRect = new Rect(60f, 60f, 780f, 540f);   // v0.27.57：横长书形（摊开的书 1.44:1），双页/翻页/触屏横滑全部自适应
		private Rect _contentScreenRect;   // v0.26.95：内容区屏幕坐标（触屏滑动翻页判定）
		private bool _isDragging;
	private float _userW, _userH;
	private bool _resizing;
	private Vector2 _resizeStartMouse, _resizeStartSize;
		private Vector2 _dragStartMouse;
		private Vector2 _dragStartWindowPos;
		private int _fontSize = 15;   // v0.27.47：正文 15px 保证纸页上清晰可读
		// v0.28.17：翻页动画（纸张掠过）
		private float _turnStart = -99f;
		private int _turnDir = 1;
		private const float TurnDuration = 0.26f;
		private const float TitleBarH = 30f;
		private const float CloseBtnW = 40f;
		private const float CloseBtnH = 30f;

		// v0.59.3：正文改为按内容自动分页（页满续页），不再压缩字号硬塞
		private const int ModeCover = 0;
		private const int ModeInterior = 1;
		private const int ModeSupport = 2;
		private int _mode = ModeCover;
		private int _pageIndex;             // 内页左页索引（0 = 目录页）
		private float _touchStartX = -1f;   // 触屏横滑翻页起点（-1 表示未按下）

		// v0.27.45+46：法典书册外观色板（现实法典书籍 + 帕秋莉羊皮纸 + 原版世界盒子木色系）
		private static readonly Color BookCoverBg = new Color(0.15f, 0.09f, 0.06f, 1f);    // 封皮深棕
		private static readonly Color BookWood = new Color(0.27f, 0.18f, 0.11f, 1f);       // 木面板中棕
		private static readonly Color BookWoodDark = new Color(0.20f, 0.13f, 0.08f, 1f);   // 封皮加深（标题栏/书脊）
		private static readonly Color BookGold = new Color(0.92f, 0.78f, 0.45f, 1f);       // 烫金
		private static readonly Color BookGoldDim = new Color(0.62f, 0.47f, 0.22f, 1f);    // 暗金装饰线
		private static readonly Color BookPaper = new Color(0.83f, 0.77f, 0.63f, 1f);      // 羊皮纸纸页（旧书纸色，暗一档不刺眼）
		private static readonly Color BookPaperEdge = new Color(0.60f, 0.51f, 0.37f, 1f);  // 纸页边缘
		private static readonly Color BookInk = new Color(0.24f, 0.17f, 0.10f, 1f);        // 墨字（深棕墨，柔和清晰）
		private static readonly Color BookInkNote = new Color(0.38f, 0.30f, 0.20f, 1f);    // 注释行墨棕

		private sealed class BookPage
		{
			public string Title;
			public int TitleFont;
			public readonly System.Collections.Generic.List<string> Lines = new System.Collections.Generic.List<string>();
			public bool Toc;
			public bool Note;
		}

		private readonly System.Collections.Generic.List<BookPage> _pages = new System.Collections.Generic.List<BookPage>(32);
		private string[] _tocNames = new string[0];
		private int[] _tocPageNos = new int[0];
		private bool _pagesBuilt;
		private string _pagesLang;
		private int _pagesW, _pagesH, _pagesFont;

		private void Awake()
		{
			_instance = this;
		}

		/// <summary>v0.27.44：神力栏按钮入口——与 Shift+P 共用同一切换逻辑</summary>
		public static void Toggle()
		{
			if (Instance == null) return;
			Instance._visible = !Instance._visible;
		}

		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.Escape) && _visible)
			{
				_visible = false;
			}
			// Shift+P：切换《超能协定》法典窗口（独立入口，不占图鉴页签）
			if ((Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKeyDown(KeyCode.P))
			{
				Toggle();
			}
		}

		private void OnGUI()
		{
            // v0.33.9：超能协定不接入模组自己的字号缩放，直接用原版游戏窗口缩放
            bool oldSuppress = DSGUISkinHelper.SuppressFontScale;
            DSGUISkinHelper.SuppressFontScale = true;
            try
            {

            Code.UI.DSUIScroll.CloseAll();   // v0.26.115：清掉上一帧异常残留的滚动裁剪
            // v0.33.10：窗口大小跟着屏幕自适应，字号跟着窗口大小同步（不跟随模组 UiFontScale）
            {
                float wantW = Mathf.Min(780f, Screen.width - 40f);
                float wantH = wantW * (540f / 780f);
                if (wantH > Screen.height - 60f) { wantH = Screen.height - 60f; wantW = wantH * (780f / 540f); }
                // v0.39.4：取消配置缩放；用户拖过右下角就用用户的尺寸，否则按屏幕自适应
                if (_userW > 0f && _userH > 0f) { wantW = _userW; wantH = _userH; }
                _windowRect.width = wantW;
                _windowRect.height = wantH;
                float pageW = (_windowRect.width - 20f) * 0.5f - 41f;
                // v0.33.10：字号跟着窗口大小同步——窗口大字号大，窗口小字号小
                _fontSize = Mathf.Clamp(Mathf.FloorToInt(pageW / 17f), 12, 24);
            }
			if (!_visible)
			{
				return;
			}
			Event current = Event.current;
			// v0.39.4：右下角拖拽缩放
			try
			{
				Rect grip = new Rect(_windowRect.xMax - 18f, _windowRect.yMax - 18f, 18f, 18f);
				if (current != null && current.type == EventType.MouseDown && grip.Contains(current.mousePosition))
				{
					_resizing = true;
					_resizeStartMouse = current.mousePosition;
					_resizeStartSize = new Vector2(_windowRect.width, _windowRect.height);
					current.Use();
				}
				else if (current != null && current.type == EventType.MouseDrag && _resizing)
				{
					Vector2 d = current.mousePosition - _resizeStartMouse;
					_userW = Mathf.Clamp(_resizeStartSize.x + d.x, 420f, Screen.width - 20f);
					_userH = Mathf.Clamp(_resizeStartSize.y + d.y, 280f, Screen.height - 20f);
					_windowRect.width = _userW;
					_windowRect.height = _userH;
					current.Use();
				}
				else if (current != null && current.type == EventType.MouseUp && _resizing)
				{
					_resizing = false;
					current.Use();
				}
			}
			catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
			if (current != null && current.type == EventType.MouseDrag && _isDragging)
			{
				_windowRect.position = _dragStartWindowPos + (current.mousePosition - _dragStartMouse);
				current.Use();
			}
			else if (current != null && current.type == EventType.MouseUp && _isDragging)
			{
				_isDragging = false;
				current.Use();
			}
			// v0.27.45：书册化外观——封皮深棕底 + 四边烫金双线书封框（现实法典书籍）
			GUI.color = BookCoverBg;
			GUI.DrawTexture(_windowRect, Texture2D.whiteTexture);
			GUI.color = BookGoldDim;
			GUI.DrawTexture(new Rect(_windowRect.x + 4f, _windowRect.y + 4f, _windowRect.width - 8f, 2f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(_windowRect.x + 4f, _windowRect.yMax - 6f, _windowRect.width - 8f, 2f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(_windowRect.x + 4f, _windowRect.y + 4f, 2f, _windowRect.height - 8f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(_windowRect.xMax - 6f, _windowRect.y + 4f, 2f, _windowRect.height - 8f), Texture2D.whiteTexture);
			GUI.color = Color.white;
			// v0.26.44：标题栏高度按标题实测换行高算（大字不再被固定 30px 裁掉）
			GUIStyle pactTitleStyle = DSGUIStylePool.Label(16, FontStyle.Bold);
			float pactTitleH = Code.UI.DSUIText.Height(UILocalization.Get("pact_title"), pactTitleStyle, _windowRect.width - 60f);   // 量高/绘制同宽
			float pactBarH = Mathf.Max(TitleBarH, pactTitleH + 14f);
			Rect titleRect = new Rect(_windowRect.x, _windowRect.y, _windowRect.width, pactBarH);
			// 标题栏 = 封皮加深木纹 + 烫金书名《超能协定》 + 书脊金线
			GUI.color = BookWoodDark;
			GUI.DrawTexture(titleRect, Texture2D.whiteTexture);
			GUI.color = BookGold;
			GUI.DrawTexture(new Rect(titleRect.x + 4f, titleRect.yMax - 2f, titleRect.width - 8f, 2f), Texture2D.whiteTexture);
			Code.UI.DSUIText.Draw(new Rect(titleRect.x + 12f, titleRect.y + 7f, titleRect.width - 60f, pactTitleH),
				UILocalization.Get("pact_title"), pactTitleStyle);
			GUI.color = Color.white;
			GUI.color = new Color(0.9f, 0.3f, 0.3f);
			Rect closeRect = new Rect(_windowRect.xMax - CloseBtnW - 4f, _windowRect.y + 1f, CloseBtnW, Mathf.Max(CloseBtnH, pactBarH - 2f));
			if (GUI.Button(closeRect, "×", DSGUIStylePool.Button(18, FontStyle.Bold)))
			{
				_visible = false;
				Event.current.Use();
			}
			GUI.color = Color.white;
			Rect contentRect = new Rect(_windowRect.x, _windowRect.y + pactBarH, _windowRect.width, _windowRect.height - pactBarH);
			_contentScreenRect = contentRect;   // v0.26.95：触屏滑动判定区域
			// v0.27.46：触屏/鼠标横滑翻页（左滑=下一页，右滑=上一页；按钮条与纸页内点击不受影响）
			if (current != null && current.type == EventType.MouseDown && current.button == 0
			    && contentRect.Contains(current.mousePosition))
			{
				_touchStartX = current.mousePosition.x;
			}
			else if (current != null && current.type == EventType.MouseUp && _touchStartX >= 0f)
			{
				float dx = current.mousePosition.x - _touchStartX;
				_touchStartX = -1f;
				if (Mathf.Abs(dx) > 40f)
				{
					TurnPage(dx < 0f ? 1 : -1);
					current.Use();
				}
			}
			// v0.28.18：封面屏不画木衬——整屏就是那本书，不再有"书外面的框"
			if (_mode != ModeCover)
			{
				GUI.color = BookWood;
				GUI.DrawTexture(contentRect, Texture2D.whiteTexture);
				GUI.color = Color.white;
			}
			GUI.color = Color.white;
			// v0.28.5：恢复被 v0.28.3 误删的 GUILayout.BeginArea（当时把它替换成了缩放代码）
			GUILayout.BeginArea(contentRect);
			// v0.26.115：内容绘制异常隔离（同图鉴），异常时先关 Area
			try
			{
			using (DSGUISkinInjector.Inject(_fontSize))
			{
				DrawBookContent(new Rect(0f, 0f, contentRect.width, contentRect.height));
			}
			}
			catch (Exception ex)
			{
				Code.Core.DSDebug.Warning("[GeneCultivation] 协定图鉴绘制异常: " + ex.Message);
			}
			try { GUILayout.EndArea(); } catch (Exception) { }
			if (current != null && current.type == EventType.MouseDown && current.button == 0
			    && titleRect.Contains(current.mousePosition) && !closeRect.Contains(current.mousePosition))
			{
				_isDragging = true;
				_dragStartMouse = current.mousePosition;
				_dragStartWindowPos = _windowRect.position;
				current.Use();
			}

            // v0.33.9：恢复字号缩放开关
            }
            finally
            {
                DSGUISkinHelper.SuppressFontScale = oldSuppress;
            }
		}

		// ============ v0.27.46：帕秋莉手册式翻页书 ============

		/// <summary>翻页（dir=1 下一页，-1 上一页）：封面 → 目录 → 正文双页 → 支持作者</summary>
		private void TurnPage(int dir)
		{
			if (_mode == ModeCover)
			{
				if (dir > 0) { _mode = ModeInterior; _pageIndex = 0; }
				return;
			}
			if (_mode == ModeSupport)
			{
				if (dir < 0) { _mode = ModeInterior; _pageIndex = Mathf.Max(0, _pages.Count - 2); }
				return;
			}

			int next = _pageIndex + dir * 2;
			if (_pages.Count == 0) return;
			if (next < 0) { _mode = ModeCover; _pageIndex = 0; }
			else if (next >= _pages.Count) { _mode = ModeSupport; }
			else { _pageIndex = next; }
		}

		/// <summary>内容区（局部坐标）：书脊 + 双页纸页 + 封面屏/正文屏 + 翻页按钮条</summary>
		private void DrawBookContent(Rect contentRect)
		{
			float barH = 36f;
			// v0.28.19：封面屏整屏都是书皮（无外圈留白/木衬）
			bool isCover = _mode == ModeCover;
			Rect pageArea = isCover
				? new Rect(contentRect.x, contentRect.y, contentRect.width, contentRect.height - barH - 2f)
				: new Rect(contentRect.x + 10f, contentRect.y + 10f, contentRect.width - 20f, contentRect.height - 10f - barH - 4f);
			float spineX = pageArea.x + pageArea.width / 2f;
			Rect leftPage = new Rect(pageArea.x, pageArea.y, pageArea.width / 2f - 9f, pageArea.height);
			Rect rightPage = new Rect(spineX + 9f, pageArea.y, pageArea.width / 2f - 9f, pageArea.height);


			// v0.28.19：封面 = 整屏书皮（只保留封皮内的金框/饰角/书名）
			if (isCover)
			{
				DrawCoverFull(pageArea);
			}
			else if (_mode == ModeSupport)
			{
				DrawSupportPage(new Rect(pageArea.x, pageArea.y, pageArea.width, pageArea.height));
			}
			else
			{
				EnsurePages(leftPage.width - 48f, leftPage.height - 40f);
				// 内页：书脊（中间暗木条 + 两侧暗金线）
				GUI.color = BookWoodDark;
				GUI.DrawTexture(new Rect(spineX - 2f, pageArea.y, 4f, pageArea.height), Texture2D.whiteTexture);
				GUI.color = BookGoldDim;
				GUI.DrawTexture(new Rect(spineX - 4f, pageArea.y, 1f, pageArea.height), Texture2D.whiteTexture);
				GUI.DrawTexture(new Rect(spineX + 3f, pageArea.y, 1f, pageArea.height), Texture2D.whiteTexture);
				GUI.color = Color.white;
				DrawParchmentPage(leftPage, _pageIndex < _pages.Count ? _pages[_pageIndex] : null);
				DrawParchmentPage(rightPage, _pageIndex + 1 < _pages.Count ? _pages[_pageIndex + 1] : null);
			}
			// v0.28.17：翻页动画——纸张从一侧掠过（带阴影），内页才有
			{
				float k = (Time.unscaledTime - _turnStart) / TurnDuration;
				if (k >= 0f && k < 1f && _mode != ModeCover)
				{
					float e = 1f - (1f - k) * (1f - k);   // 缓出
					float w = Mathf.Lerp(pageArea.width * 0.5f, 2f, e);
					float x = _turnDir > 0
						? Mathf.Lerp(spineX - w * 0.02f, spineX + pageArea.width * 0.5f, e)
						: Mathf.Lerp(spineX - pageArea.width * 0.5f, spineX + w * 0.02f, e);
					Rect flip = new Rect(x, pageArea.y, Mathf.Max(2f, w), pageArea.height);
					// 阴影侧
					GUI.color = new Color(0f, 0f, 0f, 0.22f * (1f - e));
					GUI.DrawTexture(new Rect(flip.x + (_turnDir > 0 ? flip.width : -8f), pageArea.y, 8f, pageArea.height), Texture2D.whiteTexture);
					// 翻起的纸面
					GUI.color = new Color(BookPaper.r, BookPaper.g, BookPaper.b, 0.95f);
					GUI.DrawTexture(flip, Texture2D.whiteTexture);
					GUI.color = new Color(BookPaperEdge.r, BookPaperEdge.g, BookPaperEdge.b, 0.9f);
					GUI.DrawTexture(new Rect(_turnDir > 0 ? flip.xMax - 2f : flip.x, pageArea.y, 2f, pageArea.height), Texture2D.whiteTexture);
					GUI.color = Color.white;
				}
			}

			// 翻页按钮条（◀ 页码 ▶，帕秋莉式底部导航）
			Rect barRect = new Rect(pageArea.x, contentRect.yMax - barH - 6f, pageArea.width, barH);
			GUIStyle navStyle = DSGUIStylePool.Button(_fontSize, FontStyle.Bold);
			bool canPrev = _mode != ModeCover;
			bool canNext = _mode != ModeSupport;
			using (new GUIEnabledScope(canPrev))
			{
				if (GUI.Button(new Rect(barRect.x, barRect.y, 60f, barRect.height), "◀", navStyle)) TurnPage(-1);
			}
			using (new GUIEnabledScope(canNext))
			{
				if (GUI.Button(new Rect(barRect.xMax - 100f, barRect.y, 60f, barRect.height), "▶", navStyle)) TurnPage(1);
			}
			// v0.47.92：直达最后一页按钮
			using (new GUIEnabledScope(canNext))
			{
				if (GUI.Button(new Rect(barRect.xMax - 40f, barRect.y, 40f, barRect.height), ">>", navStyle))
				{
					_mode = ModeSupport;
					_isDragging = false;
				}
			}
			GUIStyle pageNoStyle = DSGUIStylePool.Label(_fontSize - 2, FontStyle.Normal, true, TextAnchor.MiddleCenter);
			GUI.color = BookGold;
			string pageLabel;
			if (isCover) pageLabel = "";   // v0.28.19：封面屏不显示"封面"字样
			else if (_mode == ModeSupport) pageLabel = UILocalization.CurrentLanguage == "en" ? "Support" : "支持作者";
			else pageLabel = (_pageIndex + 1) + " – " + Mathf.Min(_pageIndex + 2, _pages.Count) + " / " + _pages.Count;
			GUI.Label(new Rect(barRect.x + 60f, barRect.y, barRect.width - 160f, barRect.height), pageLabel, pageNoStyle);
			GUI.color = Color.white;
		}

		/// <summary>羊皮纸纸页 + 内容页绘制</summary>
		private void DrawParchmentPage(Rect r, BookPage page)
		{
			GUI.color = BookPaper;
			GUI.DrawTexture(r, Texture2D.whiteTexture);
			GUI.color = BookPaperEdge;
			GUI.DrawTexture(new Rect(r.x, r.y, r.width, 1f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x, r.yMax - 1f, r.width, 1f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x, r.y, 1f, r.height), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.xMax - 1f, r.y, 1f, r.height), Texture2D.whiteTexture);
			GUI.color = Color.white;

			GUILayout.BeginArea(new Rect(r.x + 24f, r.y + 20f, r.width - 48f, r.height - 40f));
			if (page != null)
			{
				if (page.Toc) DrawTocPage();
				else if (page.Note) DrawNotePage();
				else DrawFlowPage(page);
			}
			GUILayout.EndArea();
		}

		/// <summary>按当前页宽高把正文切页；wrap 后的行高参与计算，避免任何截断</summary>
		private void EnsurePages(float width, float height)
		{
			if (width < 20f || height < 20f) return;
			int wi = (int)width, hi = (int)height;
			string lang = UILocalization.CurrentLanguage;
			if (_pagesBuilt && _pagesLang == lang && _pagesW == wi && _pagesH == hi && _pagesFont == _fontSize) return;

			_pages.Clear();
			var tocNames = new System.Collections.Generic.List<string>();
			var tocNos = new System.Collections.Generic.List<int>();
			_pages.Add(new BookPage { Toc = true });
			_pagesW = wi;
			_pagesH = hi;

			for (int a = 1; a <= 4; a++)
			{
				string raw = UILocalization.Get("pact_act_" + a);
				if (string.IsNullOrEmpty(raw)) continue;
				string[] lines = raw.Split((char)10);
				string title = lines[0].Trim();
				string body = lines.Length > 1 ? string.Join("\n", lines, 1, lines.Length - 1) : "";
				int start = _pages.Count;
				AddFlowSection(title, body, _fontSize + 2, true);
				tocNames.Add(title);
				tocNos.Add(start + 1);
			}

			for (int ch = 1; ch <= 5; ch++)
			{
				string title = UILocalization.Get("pact_chapter_" + ch);
				string clauses = UILocalization.Get("pact_clauses_" + ch);
				if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(clauses)) continue;
				int start = _pages.Count;
				AddFlowSection(title, clauses, _fontSize + 1, false);
				if (ch == 1 || ch == 3)
				{
					tocNames.Add(title);
					tocNos.Add(start + 1);
				}
			}

			_pages.Add(new BookPage { Note = true });
			_tocNames = tocNames.ToArray();
			_tocPageNos = tocNos.ToArray();
			_pagesLang = lang;
			_pagesFont = _fontSize;
			_pagesBuilt = true;

			if (_pageIndex >= _pages.Count) _pageIndex = Mathf.Max(0, _pages.Count - 2);
		}

		private float TitleBlockHeight(string pTitle, int pFont)
		{
			if (string.IsNullOrEmpty(pTitle)) return 0f;
			GUIStyle st = DSGUIStylePool.Label(pFont, FontStyle.Bold);
			return DSUIText.Height(pTitle, st, _pagesW) + 40f;
		}

		private void AddFlowSection(string pTitle, string pBody, int pTitleFont, bool pNoteLines)
		{
			string[] lines = (pBody ?? "").Split((char)10);
			GUIStyle bodyStyle = DSGUIStylePool.Label(_fontSize, pNoteLines ? FontStyle.Italic : FontStyle.Normal);
			float used = TitleBlockHeight(pTitle, pTitleFont);
			var cur = new System.Collections.Generic.List<string>();
			bool first = true;

			for (int i = 0; i < lines.Length; i++)
			{
				string line = lines[i];
				float h = string.IsNullOrEmpty(line)
					? 8f
					: DSUIText.Height(line, bodyStyle, _pagesW) + 6f;

				if (used + h > _pagesH && cur.Count > 0)
				{
					AddFlowPage(first ? pTitle : Continuation(pTitle), pTitleFont, cur);
					first = false;
					cur = new System.Collections.Generic.List<string>();
					used = TitleBlockHeight(Continuation(pTitle), pTitleFont);
				}
				cur.Add(line);
				used += h;
			}
			AddFlowPage(first ? pTitle : Continuation(pTitle), pTitleFont, cur);
		}

		private void AddFlowPage(string pTitle, int pTitleFont, System.Collections.Generic.List<string> pLines)
		{
			var page = new BookPage { Title = pTitle, TitleFont = pTitleFont };
			page.Lines.AddRange(pLines);
			_pages.Add(page);
		}

		private static string Continuation(string pTitle)
		{
			if (string.IsNullOrEmpty(pTitle)) return "";
			return pTitle + (UILocalization.CurrentLanguage == "en" ? " (cont.)" : "（续）");
		}

		private void DrawFlowPage(BookPage pPage)
		{
			GUILayout.Space(8f);
			if (!string.IsNullOrEmpty(pPage.Title))
			{
				GUIStyle titleStyle = DSGUIStylePool.Label(pPage.TitleFont, FontStyle.Bold);
				GUI.color = BookInk;
				GUILayout.Label(pPage.Title, titleStyle);
				GUI.color = Color.white;
				GUILayout.Space(10f);
				DrawGoldRule();
				GUILayout.Space(14f);
			}

			for (int i = 0; i < pPage.Lines.Count; i++)
			{
				string line = pPage.Lines[i];
				if (string.IsNullOrEmpty(line))
				{
					GUILayout.Space(8f);
					continue;
				}
				bool isNote = line.StartsWith("▸");
				DSGUIHelper.ColoredLabel(line, isNote ? BookInkNote : BookInk,
					_fontSize, isNote ? FontStyle.Italic : FontStyle.Normal);
				GUILayout.Space(6f);
			}
		}

		/// <summary>v0.27.48：目录页（书卷式索引：章名 + 点线 + 页码，纸页文字全用深棕墨色）</summary>
		private void DrawTocPage()
		{
			GUILayout.Space(8f);
			GUIStyle tocTitle = DSGUIStylePool.Label(_fontSize + 2, FontStyle.Bold);
			GUI.color = BookInk;
			GUILayout.Label(UILocalization.Get("pact_toc_title"), tocTitle);
			GUI.color = Color.white;
			GUILayout.Space(12f);
			DrawGoldRule();
			GUILayout.Space(18f);
			string[] tocNames = _tocNames;
			int[] tocPages = _tocPageNos;
			GUIStyle nameStyle = DSGUIStylePool.Label(_fontSize, FontStyle.Bold);
			GUIStyle dotStyle = DSGUIStylePool.Label(_fontSize - 3, FontStyle.Normal, true, TextAnchor.MiddleRight);
			GUIStyle noStyle = DSGUIStylePool.Label(_fontSize - 1, FontStyle.Bold, true, TextAnchor.MiddleRight);
			for (int i = 0; i < tocNames.Length; i++)
			{
				GUILayout.BeginHorizontal();
				GUI.color = BookInk;
				GUILayout.Label(tocNames[i], nameStyle);
				GUI.color = BookInkNote;
				GUILayout.FlexibleSpace();
				GUILayout.Label("· · · · · · · · · ·", dotStyle);
				GUILayout.Label("  " + tocPages[i], noStyle);
				GUI.color = Color.white;
				GUILayout.EndHorizontal();
				GUILayout.Space(16f);
			}
			GUILayout.Space(14f);
			DrawGoldRule();
		}

		/// <summary>v0.27.47：封底页（版权页式：菱形 + 注脚居中斜体）</summary>
		private void DrawNotePage()
		{
			GUILayout.FlexibleSpace();
			GUIStyle markStyle = DSGUIStylePool.Label(16, FontStyle.Bold, true, TextAnchor.MiddleCenter);
			GUI.color = BookInk;
			GUILayout.Label("◆", markStyle);
			GUILayout.Space(16f);
			GUIStyle noteStyle = DSGUIStylePool.Label(_fontSize, FontStyle.Italic, true, TextAnchor.MiddleCenter);
			GUI.color = BookInk;
			GUILayout.Label(UILocalization.Get("pact_note"), noteStyle);
			GUI.color = Color.white;
			GUILayout.Space(20f);
			GUIStyle feedbackStyle = DSGUIStylePool.Label(_fontSize - 1, FontStyle.Normal, true, TextAnchor.MiddleCenter);
			GUI.color = BookInkNote;
			GUILayout.Label(UILocalization.Get("pact_feedback"), feedbackStyle);
			GUI.color = Color.white;
			GUILayout.Space(16f);
			GUIStyle mark2Style = DSGUIStylePool.Label(14, FontStyle.Normal, true, TextAnchor.MiddleCenter);
			GUI.color = BookInkNote;
			GUILayout.Label("◆ ◆ ◆", mark2Style);
			GUI.color = Color.white;
			GUILayout.FlexibleSpace();
		}

		/// <summary>v0.27.47：封面页（跨双页大封面：封皮 + 烫金双线框 + 大书名 + 副题 + 装饰）</summary>
/// <summary>v0.28.13：合上的一本书（封面屏专用）——书脊在左、封皮暗木、右/下露书页厚度</summary>
		private void DrawClosedBook(Rect r)
		{
			float spine = Mathf.Max(12f, r.width * 0.06f);
			// 书页厚度（右侧与底部露出的纸边）
			GUI.color = BookPaperEdge;
			GUI.DrawTexture(new Rect(r.x + spine + 2f, r.y + 5f, r.width - spine, r.height - 4f), Texture2D.whiteTexture);
			GUI.color = BookPaper;
			GUI.DrawTexture(new Rect(r.x + spine + 5f, r.y + 8f, r.width - spine - 8f, r.height - 8f), Texture2D.whiteTexture);
			// 封皮
			GUI.color = BookCoverBg;
			GUI.DrawTexture(new Rect(r.x, r.y, r.width - 6f, r.height - 8f), Texture2D.whiteTexture);
			// 书脊（左侧深色竖条 + 两道压印金线）
			GUI.color = BookWoodDark;
			GUI.DrawTexture(new Rect(r.x, r.y, spine, r.height - 8f), Texture2D.whiteTexture);
			GUI.color = BookGoldDim;
			GUI.DrawTexture(new Rect(r.x + spine - 3f, r.y + 6f, 1.5f, r.height - 20f), Texture2D.whiteTexture);
			// 封皮金色描边
			GUI.color = BookGold;
			GUI.DrawTexture(new Rect(r.x + spine + 8f, r.y + 8f, r.width - spine - 20f, 1.5f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x + spine + 8f, r.yMax - 18f, r.width - spine - 20f, 1.5f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x + spine + 8f, r.y + 8f, 1.5f, r.height - 26f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.xMax - 14f, r.y + 8f, 1.5f, r.height - 26f), Texture2D.whiteTexture);
			GUI.color = Color.white;

			// 封面文字（居中，竖排感：书名 → 副题 → 徽记）
			Rect inner = new Rect(r.x + spine + 14f, r.y + 14f, r.width - spine - 34f, r.height - 40f);
			// v0.28.17：皮革封面质感——内框双线 + 四角饰角（纯程序化，无贴图）
			float inset = Mathf.Max(10f, r.width * 0.035f);
			GUI.color = BookGoldDim;
			GUI.DrawTexture(new Rect(r.x + spine + inset, r.y + inset, r.width - spine - inset * 2f, 1.5f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x + spine + inset, r.yMax - inset - 10f, r.width - spine - inset * 2f, 1.5f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x + spine + inset, r.y + inset, 1.5f, r.height - inset * 2f - 10f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.xMax - inset - 6f, r.y + inset, 1.5f, r.height - inset * 2f - 10f), Texture2D.whiteTexture);
			GUI.color = BookGold;
			float corner = Mathf.Max(6f, r.width * 0.02f);
			Vector2[] cps = new Vector2[] {
				new Vector2(r.x + spine + inset, r.y + inset),
				new Vector2(r.xMax - inset - 12f, r.y + inset),
				new Vector2(r.x + spine + inset, r.yMax - inset - 12f),
				new Vector2(r.xMax - inset - 12f, r.yMax - inset - 12f) };
			for (int ci = 0; ci < cps.Length; ci++)
			{
				GUI.DrawTexture(new Rect(cps[ci].x, cps[ci].y, corner, 2f), Texture2D.whiteTexture);
				GUI.DrawTexture(new Rect(cps[ci].x, cps[ci].y, 2f, corner), Texture2D.whiteTexture);
			}
			GUI.color = Color.white;

			GUILayout.BeginArea(inner);
			GUILayout.FlexibleSpace();
			GUIStyle title = DSGUIStylePool.Label(Mathf.Max(18, _fontSize + 8), FontStyle.Bold, true, TextAnchor.MiddleCenter);
			GUI.color = BookGold;
			GUILayout.Label(UILocalization.Get("pact_title"), title);
			GUI.color = Color.white;
			GUILayout.Space(6f);
			GUIStyle sub = DSGUIStylePool.Label(_fontSize, FontStyle.Normal, true, TextAnchor.MiddleCenter);
			GUI.color = BookGoldDim;
			GUILayout.Label(UILocalization.Get("pact_cover_sub"), sub);
			GUI.color = Color.white;
			GUILayout.FlexibleSpace();
			GUIStyle mark = DSGUIStylePool.Label(Mathf.Max(12, _fontSize - 2), FontStyle.Bold, true, TextAnchor.MiddleCenter);
			GUI.color = BookGold;
			GUILayout.Label("◆", mark);
			GUI.color = Color.white;
			GUILayout.Space(10f);
			GUILayout.EndArea();
		}

		/// <summary>v0.28.19：整屏书皮——只有封皮设计本身（金框双线 + 四角饰角 + 书名/序言/徽记）</summary>
		private void DrawCoverFull(Rect r)
		{
			GUI.color = BookCoverBg;
			GUI.DrawTexture(r, Texture2D.whiteTexture);
			float inset = Mathf.Max(12f, r.width * 0.035f);
			GUI.color = BookGoldDim;
			GUI.DrawTexture(new Rect(r.x + inset, r.y + inset, r.width - inset * 2f, 1.5f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x + inset, r.yMax - inset, r.width - inset * 2f, 1.5f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x + inset, r.y + inset, 1.5f, r.height - inset * 2f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.xMax - inset, r.y + inset, 1.5f, r.height - inset * 2f), Texture2D.whiteTexture);
			float in2 = inset + 8f;
			GUI.color = BookGold;
			GUI.DrawTexture(new Rect(r.x + in2, r.y + in2, r.width - in2 * 2f, 1.5f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x + in2, r.yMax - in2, r.width - in2 * 2f, 1.5f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x + in2, r.y + in2, 1.5f, r.height - in2 * 2f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.xMax - in2, r.y + in2, 1.5f, r.height - in2 * 2f), Texture2D.whiteTexture);
			float corner = Mathf.Max(8f, r.width * 0.022f);
			Vector2[] cps = new Vector2[] { new Vector2(r.x + inset, r.y + inset), new Vector2(r.xMax - inset - corner, r.y + inset), new Vector2(r.x + inset, r.yMax - inset - corner), new Vector2(r.xMax - inset - corner, r.yMax - inset - corner) };
			for (int ci = 0; ci < cps.Length; ci++)
			{
				GUI.DrawTexture(new Rect(cps[ci].x, cps[ci].y, corner, 2.5f), Texture2D.whiteTexture);
				GUI.DrawTexture(new Rect(cps[ci].x, cps[ci].y, 2.5f, corner), Texture2D.whiteTexture);
			}
			GUI.color = Color.white;
			GUILayout.BeginArea(new Rect(r.x + inset + 18f, r.y + inset + 18f, r.width - (inset + 18f) * 2f, r.height - (inset + 18f) * 2f));
			GUILayout.FlexibleSpace();
			GUIStyle title = DSGUIStylePool.Label(Mathf.Max(22, _fontSize + 12), FontStyle.Bold, true, TextAnchor.MiddleCenter);
			GUI.color = BookGold;
			GUILayout.Label(UILocalization.Get("pact_title"), title);
			GUI.color = Color.white;
			GUILayout.Space(10f);
			GUIStyle sub = DSGUIStylePool.Label(_fontSize + 1, FontStyle.Normal, true, TextAnchor.MiddleCenter);
			GUI.color = BookGoldDim;
			GUILayout.Label(UILocalization.Get("pact_cover_sub"), sub);
			GUI.color = Color.white;
			GUILayout.FlexibleSpace();
			GUIStyle mk = DSGUIStylePool.Label(Mathf.Max(14, _fontSize), FontStyle.Bold, true, TextAnchor.MiddleCenter);
			GUI.color = BookGold;
			GUILayout.Label("◆", mk);
			GUI.color = Color.white;
			GUILayout.Space(10f);
			GUILayout.EndArea();
		}

		private void DrawCoverPage(Rect r)
		{
			GUI.color = BookCoverBg;
			GUI.DrawTexture(r, Texture2D.whiteTexture);
			GUI.color = BookGoldDim;
			GUI.DrawTexture(new Rect(r.x + 8f, r.y + 8f, r.width - 16f, 2f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x + 8f, r.yMax - 10f, r.width - 16f, 2f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x + 8f, r.y + 8f, 2f, r.height - 16f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.xMax - 10f, r.y + 8f, 2f, r.height - 16f), Texture2D.whiteTexture);
			GUI.color = BookGold;
			GUI.DrawTexture(new Rect(r.x + 14f, r.y + 14f, r.width - 28f, 1f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x + 14f, r.yMax - 16f, r.width - 28f, 1f), Texture2D.whiteTexture);
			GUI.color = Color.white;
			GUILayout.BeginArea(new Rect(r.x, r.y, r.width, r.height));
			GUILayout.FlexibleSpace();
			GUIStyle titleStyle = DSGUIStylePool.Label(26, FontStyle.Bold, true, TextAnchor.MiddleCenter);
			GUI.color = BookGold;
			GUILayout.Label(UILocalization.Get("pact_title"), titleStyle);
			GUI.color = Color.white;
			GUILayout.Space(8f);
			GUIStyle subStyle = DSGUIStylePool.Label(_fontSize, FontStyle.Normal, true, TextAnchor.MiddleCenter);
			GUI.color = BookGoldDim;
			GUILayout.Label(UILocalization.Get("pact_cover_sub"), subStyle);
			GUI.color = Color.white;
			GUILayout.FlexibleSpace();
			GUIStyle markStyle = DSGUIStylePool.Label(16, FontStyle.Bold, true, TextAnchor.MiddleCenter);
			GUI.color = BookGold;
			GUILayout.Label("◆ ◆ ◆", markStyle);
			GUI.color = Color.white;
			GUILayout.Space(40f);
			GUILayout.EndArea();
		}

		/// <summary>v0.27.64：支持作者页（跨双页全幅：羊皮纸底 + 赞赏码 + 致谢文案）</summary>
		private void DrawSupportPage(Rect r)
		{
			GUI.color = BookPaper;
			GUI.DrawTexture(r, Texture2D.whiteTexture);
			GUI.color = BookPaperEdge;
			GUI.DrawTexture(new Rect(r.x, r.y, r.width, 1f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x, r.yMax - 1f, r.width, 1f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x, r.y, 1f, r.height), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.xMax - 1f, r.y, 1f, r.height), Texture2D.whiteTexture);
			GUI.color = Color.white;

			GUILayout.BeginArea(new Rect(r.x + 24f, r.y + 20f, r.width - 48f, r.height - 40f));
			GUILayout.FlexibleSpace();
			GUIStyle titleStyle = DSGUIStylePool.Label(_fontSize + 2, FontStyle.Bold, true, TextAnchor.MiddleCenter);
			GUI.color = BookInk;
			GUILayout.Label(UILocalization.Get("pact_support_title"), titleStyle);
			GUI.color = Color.white;
			GUILayout.Space(10f);
			DrawGoldRule();
			GUILayout.Space(16f);

			// 赞赏码（GameResources/ui/qr_support.png，文件加载 + 缓存；缺失时优雅留白）
			Sprite qr = GeneIconCache.GetUiIcon("ui/qr_support");
			if (qr != null && qr.texture != null)
			{
				float qrMax = Mathf.Min(r.width - 96f, r.height * 0.52f);
				float side = Mathf.Min(qrMax, qr.texture.width);
				float qh = side * (qr.texture.height / (float)Mathf.Max(1, qr.texture.width));
				// v0.28.7：赞赏码水平居中（原来靠左，整页看着偏）
				Rect slot = GUILayoutUtility.GetRect(side, qh, GUILayout.Width(r.width - 48f), GUILayout.Height(qh));
				Rect qrRect = new Rect(slot.x + (slot.width - side) * 0.5f, slot.y, side, qh);
				GUI.DrawTexture(qrRect, qr.texture);
				GUILayout.Space(14f);
			}
			else
			{
				GUILayout.Space(40f);
				GUIStyle missingStyle = DSGUIStylePool.Label(_fontSize - 1, FontStyle.Italic, true, TextAnchor.MiddleCenter);
				GUI.color = BookInkNote;
				GUILayout.Label("qr_support.png", missingStyle);
				GUI.color = Color.white;
				GUILayout.Space(14f);
			}
			GUIStyle noteStyle = DSGUIStylePool.Label(_fontSize, FontStyle.Italic, true, TextAnchor.MiddleCenter);
			GUI.color = BookInkNote;
			GUILayout.Label(UILocalization.Get("pact_support_note"), noteStyle);
			GUI.color = Color.white;
			GUILayout.FlexibleSpace();
			GUILayout.EndArea();
		}

		/// <summary>装饰线（— — — 章题下分隔线，纸页上用深棕墨色保持柔和统一）</summary>
		private void DrawGoldRule()
		{
			GUIStyle ruleStyle = DSGUIStylePool.Label(_fontSize - 2, FontStyle.Normal, true, TextAnchor.MiddleCenter);
			GUI.color = BookInkNote;
			GUILayout.Label("— — — — — — —", ruleStyle);
			GUI.color = Color.white;
		}
	}

	/// <summary>局部 GUI 启用/禁用作用域（翻页边界按钮置灰）</summary>
	internal class GUIEnabledScope : IDisposable
	{
		private readonly bool _previous;
		public GUIEnabledScope(bool enabled)
		{
			_previous = GUI.enabled;
			GUI.enabled = enabled;
		}
		public void Dispose()
		{
			GUI.enabled = _previous;
		}
	}
}
