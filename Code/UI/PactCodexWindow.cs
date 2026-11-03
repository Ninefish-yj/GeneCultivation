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
		private Rect _windowRect = new Rect(60f, 60f, 620f, 560f);
		private Rect _contentScreenRect;   // v0.26.95：内容区屏幕坐标（触屏滑动翻页判定）
		private bool _isDragging;
		private Vector2 _dragStartMouse;
		private Vector2 _dragStartWindowPos;
		private int _fontSize = 14;
		private const float TitleBarH = 30f;
		private const float CloseBtnW = 40f;
		private const float CloseBtnH = 30f;

		// v0.27.46：翻页书页码规划
		private const int PageCover = 0;    // 封面（封皮+烫金书名，独占右页）
		private const int PageToc = 1;      // 目录（章节索引，点击跳页）
		private const int PageAct1 = 2;     // 起源
		private const int PageAct2 = 3;     // 混乱
		private const int PageAct3 = 4;     // 协定
		private const int PageAct4 = 5;     // 秩序
		private const int PageBack = 6;     // 封底（注脚）
		private const int MaxPage = 6;
		private int _pageIndex;             // 当前展开左页号：0=封面屏；1,3,5=双页左页
		private float _touchStartX = -1f;   // 触屏横滑翻页起点（-1 表示未按下）

		// v0.27.45+46：法典书册外观色板（现实法典书籍 + 帕秋莉羊皮纸 + 原版世界盒子木色系）
		private static readonly Color BookCoverBg = new Color(0.15f, 0.09f, 0.06f, 1f);    // 封皮深棕
		private static readonly Color BookWood = new Color(0.27f, 0.18f, 0.11f, 1f);       // 木面板中棕
		private static readonly Color BookWoodDark = new Color(0.20f, 0.13f, 0.08f, 1f);   // 封皮加深（标题栏/书脊）
		private static readonly Color BookGold = new Color(0.92f, 0.78f, 0.45f, 1f);       // 烫金
		private static readonly Color BookGoldDim = new Color(0.62f, 0.47f, 0.22f, 1f);    // 暗金装饰线
		private static readonly Color BookPaper = new Color(0.90f, 0.85f, 0.72f, 1f);      // 羊皮纸纸页
		private static readonly Color BookPaperEdge = new Color(0.72f, 0.63f, 0.47f, 1f);  // 纸页边缘
		private static readonly Color BookInk = new Color(0.16f, 0.12f, 0.08f, 1f);        // 墨字
		private static readonly Color BookInkNote = new Color(0.34f, 0.27f, 0.18f, 1f);    // 注释行墨灰

		private void Awake()
		{
			_instance = this;
		}

		/// <summary>v0.27.44：神力栏按钮入口——与 Shift+P 共用同一切换逻辑</summary>
		public static void Toggle()
		{
			if (Instance == null) return;
			Instance._visible = !Instance._visible;
			if (Instance._visible) MouseOverlayBlocker.RequestBlock();
			else MouseOverlayBlocker.ReleaseBlock();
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
            Code.UI.DSUIScroll.CloseAll();   // v0.26.115：清掉上一帧异常残留的滚动裁剪
			if (!_visible)
			{
				return;
			}
			Event current = Event.current;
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
				MouseOverlayBlocker.ReleaseBlock();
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
			// v0.27.45：书页区 = 木面板底（书内衬）
			GUI.color = BookWood;
			GUI.DrawTexture(contentRect, Texture2D.whiteTexture);
			GUI.color = Color.white;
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
		}

		// ============ v0.27.46：帕秋莉手册式翻页书 ============

		/// <summary>翻页（dir=1 下一页，-1 上一页）；封面屏独立，正文双页 ±2</summary>
		private void TurnPage(int dir)
		{
			if (_pageIndex == PageCover)
			{
				if (dir > 0) _pageIndex = PageToc;
			}
			else
			{
				_pageIndex = Mathf.Clamp(_pageIndex + dir * 2, 0, PageAct4);
			}
		}

		/// <summary>内容区（局部坐标）：书脊 + 双页纸页 + 封面屏/正文屏 + 翻页按钮条</summary>
		private void DrawBookContent(Rect contentRect)
		{
			float barH = 36f;
			Rect pageArea = new Rect(contentRect.x + 10f, contentRect.y + 10f,
				contentRect.width - 20f, contentRect.height - 10f - barH - 4f);
			float spineX = pageArea.x + pageArea.width / 2f;
			Rect leftPage = new Rect(pageArea.x, pageArea.y, pageArea.width / 2f - 9f, pageArea.height);
			Rect rightPage = new Rect(spineX + 9f, pageArea.y, pageArea.width / 2f - 9f, pageArea.height);

			// 书脊（中间暗木条 + 两侧暗金线）
			GUI.color = BookWoodDark;
			GUI.DrawTexture(new Rect(spineX - 2f, pageArea.y, 4f, pageArea.height), Texture2D.whiteTexture);
			GUI.color = BookGoldDim;
			GUI.DrawTexture(new Rect(spineX - 4f, pageArea.y, 1f, pageArea.height), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(spineX + 3f, pageArea.y, 1f, pageArea.height), Texture2D.whiteTexture);
			GUI.color = Color.white;

			if (_pageIndex == PageCover)
			{
				DrawParchmentPage(leftPage, -1);   // 左页空白衬页
				DrawCoverPage(rightPage);           // 封面独占右页
			}
			else
			{
				DrawParchmentPage(leftPage, _pageIndex);
				DrawParchmentPage(rightPage, _pageIndex + 1);
			}

			// 翻页按钮条（◀ 页码 ▶，帕秋莉式底部导航）
			Rect barRect = new Rect(pageArea.x, contentRect.yMax - barH - 6f, pageArea.width, barH);
			GUIStyle navStyle = DSGUIStylePool.Button(_fontSize, FontStyle.Bold);
			bool canPrev = _pageIndex != PageCover;
			bool canNext = _pageIndex < PageAct4;
			using (new GUIEnabledScope(canPrev))
			{
				if (GUI.Button(new Rect(barRect.x, barRect.y, 60f, barRect.height), "◀", navStyle)) TurnPage(-1);
			}
			using (new GUIEnabledScope(canNext))
			{
				if (GUI.Button(new Rect(barRect.xMax - 60f, barRect.y, 60f, barRect.height), "▶", navStyle)) TurnPage(1);
			}
			GUIStyle pageNoStyle = DSGUIStylePool.Label(_fontSize - 2, FontStyle.Normal, true, TextAnchor.MiddleCenter);
			GUI.color = BookGold;
			string pageLabel = _pageIndex == PageCover
				? UILocalization.Get("pact_page_cover")
				: _pageIndex + " – " + Mathf.Min(_pageIndex + 1, MaxPage);
			GUI.Label(new Rect(barRect.x + 60f, barRect.y, barRect.width - 120f, barRect.height), pageLabel, pageNoStyle);
			GUI.color = Color.white;
		}

		/// <summary>羊皮纸纸页 + 按页码绘内容；pageIndex=-1 为空白衬页</summary>
		private void DrawParchmentPage(Rect r, int pageIndex)
		{
			GUI.color = BookPaper;
			GUI.DrawTexture(r, Texture2D.whiteTexture);
			GUI.color = BookPaperEdge;
			GUI.DrawTexture(new Rect(r.x, r.y, r.width, 1f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x, r.yMax - 1f, r.width, 1f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x, r.y, 1f, r.height), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.xMax - 1f, r.y, 1f, r.height), Texture2D.whiteTexture);
			GUI.color = Color.white;
			if (pageIndex < 0)
			{
				DrawCenteredMark(r);
				return;
			}
			GUILayout.BeginArea(new Rect(r.x + 14f, r.y + 12f, r.width - 28f, r.height - 24f));
			switch (pageIndex)
			{
				case PageToc: DrawTocPage(); break;
				case PageAct1:
				case PageAct2:
				case PageAct3:
				case PageAct4: DrawActPage(pageIndex - 1); break;   // pact_act_1..4
				case PageBack: DrawNotePage(); break;
				default: break;
			}
			GUILayout.EndArea();
		}

		/// <summary>目录页：章节索引（点击跳页）</summary>
		private void DrawTocPage()
		{
			GUILayout.Space(6f);
			GUIStyle tocTitle = DSGUIStylePool.Label(_fontSize + 2, FontStyle.Bold);
			GUILayout.Label(UILocalization.Get("pact_toc_title"), tocTitle);
			GUILayout.Space(10f);
			DrawGoldRule();
			GUILayout.Space(12f);
			string[] tocKeys = { "pact_act_1", "pact_act_2", "pact_act_3", "pact_act_4", "pact_note" };
			int[] tocTargets = { PageAct1, PageAct2, PageAct3, PageAct4, PageAct4 };   // 封底与秩序同屏
			GUIStyle itemStyle = DSGUIStylePool.Button(_fontSize, FontStyle.Normal);
			for (int i = 0; i < tocKeys.Length; i++)
			{
				string raw = UILocalization.Get(tocKeys[i]);
				string name = string.IsNullOrEmpty(raw) ? tocKeys[i] : raw.Split('\n')[0].Trim();
				if (GUILayout.Button(name, itemStyle, GUILayout.Height(30f)))
				{
					_pageIndex = tocTargets[i];
				}
				GUILayout.Space(6f);
			}
		}

		/// <summary>正文页：幕名（烫金章题）+ 金线 + 墨字正文（▸ 注释行斜体墨灰）</summary>
		private void DrawActPage(int pActIndex)
		{
			string raw = UILocalization.Get("pact_act_" + pActIndex);
			if (string.IsNullOrEmpty(raw))
			{
				return;
			}
			string[] lines = raw.Split('\n');
			GUILayout.Space(6f);
			GUIStyle actTitle = DSGUIStylePool.Label(_fontSize + 2, FontStyle.Bold);
			GUILayout.Label(lines[0].Trim(), actTitle);
			GUILayout.Space(8f);
			DrawGoldRule();
			GUILayout.Space(10f);
			for (int i = 1; i < lines.Length; i++)
			{
				string line = lines[i];
				if (string.IsNullOrEmpty(line))
				{
					continue;
				}
				bool isNote = line.StartsWith("▸");
				DSGUIHelper.ColoredLabel(line, isNote ? BookInkNote : BookInk,
					_fontSize, isNote ? FontStyle.Italic : FontStyle.Normal);
				GUILayout.Space(3f);
			}
		}

		/// <summary>封底页：注脚（墨字斜体）+ 底部装饰</summary>
		private void DrawNotePage()
		{
			GUILayout.Space(6f);
			GUIStyle noteTitle = DSGUIStylePool.Label(_fontSize + 2, FontStyle.Bold);
			GUILayout.Label(UILocalization.Get("pact_note").Split('\n')[0].Trim(), noteTitle);
			GUILayout.Space(8f);
			DrawGoldRule();
			GUILayout.Space(10f);
			string raw = UILocalization.Get("pact_note");
			string[] lines = raw.Split('\n');
			for (int i = 1; i < lines.Length; i++)
			{
				if (!string.IsNullOrEmpty(lines[i]))
				{
					DSGUIHelper.ColoredLabel(lines[i], BookInkNote, _fontSize, FontStyle.Italic);
					GUILayout.Space(3f);
				}
			}
			GUILayout.Space(20f);
			// 预留：赞助支持位（v0.27.47 接入后在此渲染二维码）
			GUILayout.FlexibleSpace();
			GUIStyle markStyle = DSGUIStylePool.Label(_fontSize, FontStyle.Normal, true, TextAnchor.MiddleCenter);
			GUILayout.Label("◆", markStyle);
		}

		/// <summary>封面页：深棕封皮 + 烫金双线框 + 大书名 + 副题</summary>
		private void DrawCoverPage(Rect r)
		{
			GUI.color = BookCoverBg;
			GUI.DrawTexture(r, Texture2D.whiteTexture);
			GUI.color = BookGoldDim;
			GUI.DrawTexture(new Rect(r.x + 6f, r.y + 6f, r.width - 12f, 2f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x + 6f, r.yMax - 8f, r.width - 12f, 2f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x + 6f, r.y + 6f, 2f, r.height - 12f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.xMax - 8f, r.y + 6f, 2f, r.height - 12f), Texture2D.whiteTexture);
			GUI.color = BookGold;
			GUI.DrawTexture(new Rect(r.x + 10f, r.y + 10f, r.width - 20f, 1f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x + 10f, r.yMax - 12f, r.width - 20f, 1f), Texture2D.whiteTexture);
			GUI.color = Color.white;
			GUILayout.BeginArea(new Rect(r.x, r.y, r.width, r.height));
			GUILayout.Space(40f);
			GUIStyle titleStyle = DSGUIStylePool.Label(24, FontStyle.Bold, true, TextAnchor.MiddleCenter);
			GUI.color = BookGold;
			GUILayout.Label(UILocalization.Get("pact_title"), titleStyle);
			GUI.color = Color.white;
			GUILayout.Space(6f);
			GUIStyle subStyle = DSGUIStylePool.Label(_fontSize, FontStyle.Normal, true, TextAnchor.MiddleCenter);
			GUI.color = BookGoldDim;
			GUILayout.Label(UILocalization.Get("pact_cover_sub"), subStyle);
			GUI.color = Color.white;
			GUILayout.FlexibleSpace();
			GUIStyle markStyle = DSGUIStylePool.Label(16, FontStyle.Bold, true, TextAnchor.MiddleCenter);
			GUI.color = BookGold;
			GUILayout.Label("◆ ◆ ◆", markStyle);
			GUI.color = Color.white;
			GUILayout.Space(30f);
			GUILayout.EndArea();
		}

		/// <summary>空白衬页：羊皮纸 + 居中菱形装饰</summary>
		private void DrawCenteredMark(Rect r)
		{
			GUIStyle markStyle = DSGUIStylePool.Label(16, FontStyle.Bold, true, TextAnchor.MiddleCenter);
			GUI.color = BookGoldDim;
			GUI.Label(new Rect(r.x, r.y + r.height * 0.4f, r.width, 40f), "◆", markStyle);
			GUI.color = Color.white;
		}

		/// <summary>金线装饰（— — — 章题下分隔线）</summary>
		private void DrawGoldRule()
		{
			GUIStyle ruleStyle = DSGUIStylePool.Label(_fontSize - 2, FontStyle.Normal, true, TextAnchor.MiddleCenter);
			GUI.color = BookGoldDim;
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
