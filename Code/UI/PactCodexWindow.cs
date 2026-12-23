using System;
using UnityEngine;

namespace Code.UI
{
	public partial class PactCodexWindow : MonoBehaviour
	{
		private static PactCodexWindow _instance;
		public static PactCodexWindow Instance => _instance;
		private bool _visible;
		private Rect _windowRect = new Rect(60f, 60f, 780f, 540f);
		private Rect _contentScreenRect;
		private bool _isDragging;
	private float _userW, _userH;
	private bool _resizing;
	private Vector2 _resizeStartMouse, _resizeStartSize;
		private Vector2 _dragStartMouse;
		private Vector2 _dragStartWindowPos;
		private int _fontSize = 15;
		private float _turnStart = -99f;
		private int _turnDir = 1;
		private const float TurnDuration = 0.26f;
		private const float TitleBarH = 30f;
		private const float CloseBtnW = 40f;
		private const float CloseBtnH = 30f;

		private const int ModeCover = 0;
		private const int ModeInterior = 1;
		private const int ModeSupport = 2;
		private int _mode = ModeCover;
		private int _pageIndex;
		private float _touchStartX = -1f;

		private static readonly Color BookCoverBg = new Color(0.15f, 0.09f, 0.06f, 1f);
		private static readonly Color BookWood = new Color(0.27f, 0.18f, 0.11f, 1f);
		private static readonly Color BookWoodDark = new Color(0.20f, 0.13f, 0.08f, 1f);
		private static readonly Color BookGold = new Color(0.92f, 0.78f, 0.45f, 1f);
		private static readonly Color BookGoldDim = new Color(0.62f, 0.47f, 0.22f, 1f);
		private static readonly Color BookPaper = new Color(0.83f, 0.77f, 0.63f, 1f);
		private static readonly Color BookPaperEdge = new Color(0.60f, 0.51f, 0.37f, 1f);
		private static readonly Color BookInk = new Color(0.24f, 0.17f, 0.10f, 1f);
		private static readonly Color BookInkNote = new Color(0.38f, 0.30f, 0.20f, 1f);

		private void Awake()
		{
			_instance = this;
		}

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
			if ((Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKeyDown(KeyCode.P))
			{
				Toggle();
			}
		}

		private void OnGUI()
		{
            bool oldSuppress = DSGUISkinHelper.SuppressFontScale;
            DSGUISkinHelper.SuppressFontScale = true;
            try
            {

            Code.UI.DSUIScroll.CloseAll();
            {
                float wantW = Mathf.Min(780f, Screen.width - 40f);
                float wantH = wantW * (540f / 780f);
                if (wantH > Screen.height - 60f) { wantH = Screen.height - 60f; wantW = wantH * (780f / 540f); }
                if (_userW > 0f && _userH > 0f) { wantW = _userW; wantH = _userH; }
                _windowRect.width = wantW;
                _windowRect.height = wantH;
                float pageW = (_windowRect.width - 20f) * 0.5f - 41f;
                float uiScale = Mathf.Clamp(Code.Core.GeneCultivationConfig.UiFontScale, 1f, Code.Core.GeneCultivationConfig.MaxFontScale);
                _fontSize = Mathf.Clamp(Mathf.FloorToInt(pageW / 17f * uiScale), 12, 32);
            }
			if (!_visible)
			{
				return;
			}
			Event current = Event.current;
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
			catch (System.Exception e) { Code.Core.Safe.Report("PactCodexWindow", e); }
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
			GUI.color = BookCoverBg;
			GUI.DrawTexture(_windowRect, Texture2D.whiteTexture);
			InputBlocker.ReportWindowRect(_windowRect);
			GUI.color = BookGoldDim;
			GUI.DrawTexture(new Rect(_windowRect.x + 4f, _windowRect.y + 4f, _windowRect.width - 8f, 2f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(_windowRect.x + 4f, _windowRect.yMax - 6f, _windowRect.width - 8f, 2f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(_windowRect.x + 4f, _windowRect.y + 4f, 2f, _windowRect.height - 8f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(_windowRect.xMax - 6f, _windowRect.y + 4f, 2f, _windowRect.height - 8f), Texture2D.whiteTexture);
			GUI.color = Color.white;
			GUIStyle pactTitleStyle = DSGUIStylePool.Label(16, FontStyle.Bold);
			float pactTitleH = Code.UI.DSUIText.Height(UILocalization.Get("pact_title"), pactTitleStyle, _windowRect.width - 60f);
			float pactBarH = Mathf.Max(TitleBarH, pactTitleH + 14f);
			Rect titleRect = new Rect(_windowRect.x, _windowRect.y, _windowRect.width, pactBarH);
			GUI.color = BookWoodDark;
			GUI.DrawTexture(titleRect, Texture2D.whiteTexture);
			GUI.color = BookGold;
			GUI.DrawTexture(new Rect(titleRect.x + 4f, titleRect.yMax - 2f, titleRect.width - 8f, 2f), Texture2D.whiteTexture);
			Code.UI.DSUIText.Draw(new Rect(titleRect.x + 12f, titleRect.y + 7f, titleRect.width - 60f, pactTitleH),
				UILocalization.Get("pact_title"), pactTitleStyle);
			GUI.color = Color.white;
			GUI.color = new Color(0.9f, 0.3f, 0.3f);
			Rect closeRect = new Rect(_windowRect.xMax - DSGUIStylePool.BtnWidth(CloseBtnW) - 4f, _windowRect.y + 1f, DSGUIStylePool.BtnWidth(CloseBtnW), Mathf.Max(CloseBtnH, pactBarH - 2f, DSGUIStylePool.BtnHeight(18)));
			if (GUI.Button(closeRect, "×", DSGUIStylePool.Button(18, FontStyle.Bold)))
			{
				_visible = false;
				Event.current.Use();
			}
			GUI.color = Color.white;
			Rect contentRect = new Rect(_windowRect.x, _windowRect.y + pactBarH, _windowRect.width, _windowRect.height - pactBarH);
			_contentScreenRect = contentRect;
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
			if (_mode != ModeCover)
			{
				GUI.color = BookWood;
				GUI.DrawTexture(contentRect, Texture2D.whiteTexture);
				GUI.color = Color.white;
			}
			GUI.color = Color.white;
			GUILayout.BeginArea(contentRect);
			try
			{
			using (DSGUISkinInjector.Inject(_fontSize))
			{
				DrawBookContent(new Rect(0f, 0f, contentRect.width, contentRect.height));
			}
			}
			catch (Exception ex)
			{ Code.Core.Safe.Report("PactCodexWindow", ex); }
			Code.Core.Safe.Run("PactCodexWindow", () => { GUILayout.EndArea(); });
			if (current != null && current.type == EventType.MouseDown && current.button == 0
			    && titleRect.Contains(current.mousePosition) && !closeRect.Contains(current.mousePosition))
			{
				_isDragging = true;
				_dragStartMouse = current.mousePosition;
				_dragStartWindowPos = _windowRect.position;
				current.Use();
			}

            }
            finally
            {
                DSGUISkinHelper.SuppressFontScale = oldSuppress;
            }
		}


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

		private void DrawBookContent(Rect contentRect)
		{
			// 底栏：前后翻页/目录按钮与页码行共用同一高度，取设计下限、按钮字号行高、页码字号行高三者较大者。
			int pageNoBase = Mathf.Max(9, _fontSize - 2);
			float barH = Mathf.Max(36f,
				DSGUIStylePool.BtnHeight(_fontSize),
				DSGUIStylePool.LineH(pageNoBase) + UIScale.Px(6f));
			bool isCover = _mode == ModeCover;
			Rect pageArea = isCover
				? new Rect(contentRect.x, contentRect.y, contentRect.width, contentRect.height - barH - 2f)
				: new Rect(contentRect.x + 10f, contentRect.y + 10f, contentRect.width - 20f, contentRect.height - 10f - barH - 4f);
			float spineX = pageArea.x + pageArea.width / 2f;
			Rect leftPage = new Rect(pageArea.x, pageArea.y, pageArea.width / 2f - 9f, pageArea.height);
			Rect rightPage = new Rect(spineX + 9f, pageArea.y, pageArea.width / 2f - 9f, pageArea.height);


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
				EnsurePages(leftPage.width - UIScale.Px(48f), leftPage.height - UIScale.Px(40f));
				GUI.color = BookWoodDark;
				GUI.DrawTexture(new Rect(spineX - 2f, pageArea.y, 4f, pageArea.height), Texture2D.whiteTexture);
				GUI.color = BookGoldDim;
				GUI.DrawTexture(new Rect(spineX - 4f, pageArea.y, 1f, pageArea.height), Texture2D.whiteTexture);
				GUI.DrawTexture(new Rect(spineX + 3f, pageArea.y, 1f, pageArea.height), Texture2D.whiteTexture);
				GUI.color = Color.white;
				DrawParchmentPage(leftPage, _pageIndex < _pages.Count ? _pages[_pageIndex] : null);
				DrawParchmentPage(rightPage, _pageIndex + 1 < _pages.Count ? _pages[_pageIndex + 1] : null);
			}
			{
				float k = (Time.unscaledTime - _turnStart) / TurnDuration;
				if (k >= 0f && k < 1f && _mode != ModeCover)
				{
					float e = 1f - (1f - k) * (1f - k);
					float w = Mathf.Lerp(pageArea.width * 0.5f, 2f, e);
					float x = _turnDir > 0
						? Mathf.Lerp(spineX - w * 0.02f, spineX + pageArea.width * 0.5f, e)
						: Mathf.Lerp(spineX - pageArea.width * 0.5f, spineX + w * 0.02f, e);
					Rect flip = new Rect(x, pageArea.y, Mathf.Max(2f, w), pageArea.height);
					GUI.color = new Color(0f, 0f, 0f, 0.22f * (1f - e));
					GUI.DrawTexture(new Rect(flip.x + (_turnDir > 0 ? flip.width : -8f), pageArea.y, 8f, pageArea.height), Texture2D.whiteTexture);
					GUI.color = new Color(BookPaper.r, BookPaper.g, BookPaper.b, 0.95f);
					GUI.DrawTexture(flip, Texture2D.whiteTexture);
					GUI.color = new Color(BookPaperEdge.r, BookPaperEdge.g, BookPaperEdge.b, 0.9f);
					GUI.DrawTexture(new Rect(_turnDir > 0 ? flip.xMax - 2f : flip.x, pageArea.y, 2f, pageArea.height), Texture2D.whiteTexture);
					GUI.color = Color.white;
				}
			}

			Rect barRect = new Rect(pageArea.x, contentRect.yMax - barH - 6f, pageArea.width, barH);
			GUIStyle navStyle = DSGUIStylePool.Button(_fontSize, FontStyle.Bold);
			bool canPrev = _mode != ModeCover;
			bool canNext = _mode != ModeSupport;
			using (new GUIEnabledScope(canPrev))
			{
				if (GUI.Button(new Rect(barRect.x, barRect.y, DSGUIStylePool.BtnWidth(60f), barRect.height), "◀", navStyle)) TurnPage(-1);
			}
			using (new GUIEnabledScope(canNext))
			{
				if (GUI.Button(new Rect(barRect.xMax - DSGUIStylePool.BtnWidth(100f), barRect.y, DSGUIStylePool.BtnWidth(60f), barRect.height), "▶", navStyle)) TurnPage(1);
			}
			using (new GUIEnabledScope(canNext))
			{
				if (GUI.Button(new Rect(barRect.xMax - DSGUIStylePool.BtnWidth(40f), barRect.y, DSGUIStylePool.BtnWidth(40f), barRect.height), ">>", navStyle))
				{
					_mode = ModeSupport;
					_isDragging = false;
				}
			}
			GUIStyle pageNoStyle = DSGUIStylePool.Label(_fontSize - 2, FontStyle.Normal, true, TextAnchor.MiddleCenter);
			GUI.color = BookGold;
			string pageLabel;
			if (isCover) pageLabel = "";
			else if (_mode == ModeSupport) pageLabel = UILocalization.IsEnglishUI ? "Support" : "支持作者";
			else pageLabel = (_pageIndex + 1) + " – " + Mathf.Min(_pageIndex + 2, _pages.Count) + " / " + _pages.Count;
			GUI.Label(new Rect(barRect.x + DSGUIStylePool.BtnWidth(60f), barRect.y, barRect.width - DSGUIStylePool.BtnWidth(160f), barRect.height), pageLabel, pageNoStyle);
			GUI.color = Color.white;
		}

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

			GUILayout.BeginArea(new Rect(r.x + UIScale.Px(24f), r.y + UIScale.Px(20f),
				r.width - UIScale.Px(48f), r.height - UIScale.Px(40f)));
			if (page != null)
			{
				if (page.Toc) DrawTocPage();
				else if (page.Note) DrawNotePage();
				else DrawFlowPage(page);
			}
			GUILayout.EndArea();
		}

		private void DrawFlowPage(BookPage pPage)
		{
			GUILayout.Space(8f);
			for (int b = 0; b < pPage.Blocks.Count; b++)
			{
				if (b > 0) GUILayout.Space(18f);
				BookBlock block = pPage.Blocks[b];
				if (!string.IsNullOrEmpty(block.Title))
				{
					GUIStyle titleStyle = DSGUIStylePool.Label(block.TitleFont, FontStyle.Bold);
					GUI.color = BookInk;
					GUILayout.Label(block.Title, titleStyle);
					GUI.color = Color.white;
					GUILayout.Space(10f);
					DrawGoldRule();
					GUILayout.Space(14f);
				}

				for (int i = 0; i < block.Lines.Count; i++)
				{
					string line = block.Lines[i];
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
		}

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

		private void DrawClosedBook(Rect r)
		{
			float spine = Mathf.Max(12f, r.width * 0.06f);
			GUI.color = BookPaperEdge;
			GUI.DrawTexture(new Rect(r.x + spine + 2f, r.y + 5f, r.width - spine, r.height - 4f), Texture2D.whiteTexture);
			GUI.color = BookPaper;
			GUI.DrawTexture(new Rect(r.x + spine + 5f, r.y + 8f, r.width - spine - 8f, r.height - 8f), Texture2D.whiteTexture);
			GUI.color = BookCoverBg;
			GUI.DrawTexture(new Rect(r.x, r.y, r.width - 6f, r.height - 8f), Texture2D.whiteTexture);
			GUI.color = BookWoodDark;
			GUI.DrawTexture(new Rect(r.x, r.y, spine, r.height - 8f), Texture2D.whiteTexture);
			GUI.color = BookGoldDim;
			GUI.DrawTexture(new Rect(r.x + spine - 3f, r.y + 6f, 1.5f, r.height - 20f), Texture2D.whiteTexture);
			GUI.color = BookGold;
			GUI.DrawTexture(new Rect(r.x + spine + 8f, r.y + 8f, r.width - spine - 20f, 1.5f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x + spine + 8f, r.yMax - 18f, r.width - spine - 20f, 1.5f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x + spine + 8f, r.y + 8f, 1.5f, r.height - 26f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.xMax - 14f, r.y + 8f, 1.5f, r.height - 26f), Texture2D.whiteTexture);
			GUI.color = Color.white;

			Rect inner = new Rect(r.x + spine + 14f, r.y + 14f, r.width - spine - 34f, r.height - 40f);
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

			Sprite qr = GeneIconCache.GetUiIcon("ui/qr_support");
			if (qr != null && qr.texture != null)
			{
				float qrMax = Mathf.Min(r.width - 96f, r.height * 0.52f);
				float side = Mathf.Min(qrMax, qr.texture.width);
				float qh = side * (qr.texture.height / (float)Mathf.Max(1, qr.texture.width));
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

		private void DrawGoldRule()
		{
			GUIStyle ruleStyle = DSGUIStylePool.Label(_fontSize - 2, FontStyle.Normal, true, TextAnchor.MiddleCenter);
			GUI.color = BookInkNote;
			GUILayout.Label("— — — — — — —", ruleStyle);
			GUI.color = Color.white;
		}
	}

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
