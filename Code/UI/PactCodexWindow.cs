using System;
using UnityEngine;

namespace Code.UI
{
	/// <summary>
	/// v0.26.10：《超能协定》法典窗口（独立于超能图鉴）。
	/// Shift+P 开关；内容 = 标题 + 前言四幕（pact_act_1..4）+ 注脚（pact_note）。
	/// 纯叙事展示：不读不写任何数值/判定，文案全部来自 Locales。
	/// </summary>
	public class PactCodexWindow : MonoBehaviour
	{
		private static PactCodexWindow _instance;
		public static PactCodexWindow Instance => _instance;
		private bool _visible;
		private Rect _windowRect = new Rect(60f, 60f, 620f, 560f);
		private Vector2 _scrollPosition = Vector2.zero;
		private Rect _contentScreenRect;   // v0.26.95：内容区屏幕坐标（触控滚动判定）
		private bool _isDragging;
		private Vector2 _dragStartMouse;
		private Vector2 _dragStartWindowPos;
		private int _fontSize = 14;
		private const float TitleBarH = 30f;
		private const float CloseBtnW = 40f;
		private const float CloseBtnH = 30f;

		// v0.27.45：书册化外观色板（现实法典书籍 + 原版世界盒子木色系）
		private static readonly Color BookCoverBg = new Color(0.15f, 0.09f, 0.06f, 1f);    // 封皮深棕
		private static readonly Color BookWood = new Color(0.27f, 0.18f, 0.11f, 1f);       // 木面板中棕
		private static readonly Color BookWoodDark = new Color(0.20f, 0.13f, 0.08f, 1f);   // 封皮加深（标题栏）
		private static readonly Color BookGold = new Color(0.92f, 0.78f, 0.45f, 1f);       // 烫金
		private static readonly Color BookGoldDim = new Color(0.62f, 0.47f, 0.22f, 1f);    // 暗金装饰线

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
			_contentScreenRect = contentRect;   // v0.26.95：触控滚动判定区域
			// v0.27.45：书页 = 木面板中棕底 + 内侧烫金细框
			GUI.color = BookWood;
			GUI.DrawTexture(contentRect, Texture2D.whiteTexture);
			GUI.color = BookGoldDim;
			GUI.DrawTexture(new Rect(contentRect.x + 1f, contentRect.y, contentRect.width - 2f, 1f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(contentRect.x + 1f, contentRect.yMax - 1f, contentRect.width - 2f, 1f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(contentRect.x, contentRect.y + 1f, 1f, contentRect.height - 2f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(contentRect.xMax - 1f, contentRect.y + 1f, 1f, contentRect.height - 2f), Texture2D.whiteTexture);
			GUI.color = Color.white;
			GUILayout.BeginArea(contentRect);
			// v0.26.115：内容绘制异常隔离（同图鉴），异常时先关滚动再关 Area
			try
			{
			using (DSGUISkinInjector.Inject(_fontSize))
			{
				DrawContent();
			}
			}
			catch (Exception ex)
			{
				Code.UI.DSUIScroll.CloseAll();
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

		private void DrawContent()
		{
			GUILayout.Space(4f);
			_scrollPosition = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_scrollPosition,
				new GUILayoutOption[] { GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true) }), _contentScreenRect);
			// 前言：序言四幕（起源/混乱/协定/秩序）
			for (int act = 1; act <= 4; act++)
			{
				DrawPactAct(act);
				GUILayout.Space(10f);
			}
			DSGUIHelper.Separator();
			GUILayout.Space(6f);
			DSGUIHelper.ColoredLabel(UILocalization.Get("pact_note"), DSUITheme.SecondaryText, _fontSize - 1, FontStyle.Normal);
			GUILayout.Space(12f);
			Code.UI.DSUIScroll.End();
		}

		/// <summary>序言一幕：幕名（金色小标题）+ 原文/解说段落（▸ 行斜体灰）</summary>
		private void DrawPactAct(int pActIndex)
		{
			string raw = UILocalization.Get("pact_act_" + pActIndex);
			if (string.IsNullOrEmpty(raw))
			{
				return;
			}
			string[] lines = raw.Split('\n');
			// v0.27.45：幕名用烫金（法典书章题），正文暖白、▸ 注释行斜体灰
			DSGUIHelper.ColoredLabel(lines[0].Trim(), BookGold, _fontSize, FontStyle.Bold);
			GUILayout.Space(4f);
			for (int i = 1; i < lines.Length; i++)
			{
				string line = lines[i];
				if (string.IsNullOrEmpty(line))
				{
					continue;
				}
				bool isNote = line.StartsWith("▸");
				DSGUIHelper.ColoredLabel(line, isNote ? DSUITheme.SecondaryText : DSUITheme.BodyText,
					_fontSize - 1, isNote ? FontStyle.Italic : FontStyle.Normal);
				GUILayout.Space(2f);
			}
		}
	}
}
