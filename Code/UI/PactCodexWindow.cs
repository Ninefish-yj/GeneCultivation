using System;
using UnityEngine;

namespace Code.UI
{
	/// <summary>
	/// v0.26.8：《超能协定》法典窗口（独立于超能图鉴）。
	/// Shift+P 开关；内容 = 标题 + 前言四幕（pact_act_1..4）+ 条款（pact_article_1..4）+ 注脚（pact_note）。
	/// 纯叙事展示：不读不写任何数值/判定，文案全部来自 Locales。
	/// </summary>
	public class PactCodexWindow : MonoBehaviour
	{
		private bool _visible;
		private Rect _windowRect = new Rect(60f, 60f, 620f, 560f);
		private Vector2 _scrollPosition = Vector2.zero;
		private bool _isDragging;
		private Vector2 _dragStartMouse;
		private Vector2 _dragStartWindowPos;
		private int _fontSize = 14;
		private const float TitleBarH = 30f;
		private const float CloseBtnW = 40f;
		private const float CloseBtnH = 30f;

		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.Escape) && _visible)
			{
				_visible = false;
			}
			// Shift+P：切换《超能协定》法典窗口（独立入口，不占图鉴页签）
			if ((Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKeyDown(KeyCode.P))
			{
				_visible = !_visible;
				if (_visible)
				{
					MouseOverlayBlocker.RequestBlock();
				}
				else
				{
					MouseOverlayBlocker.ReleaseBlock();
				}
			}
		}

		private void OnGUI()
		{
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
			GUI.DrawTexture(_windowRect, DSUITheme.WindowBgTexture);
			Rect titleRect = new Rect(_windowRect.x, _windowRect.y, _windowRect.width, TitleBarH);
			GUI.DrawTexture(titleRect, DSUITheme.TitleBarBgTexture);
			GUI.color = DSUITheme.TitleText;
			GUI.Label(new Rect(titleRect.x + 12f, titleRect.y + 7f, titleRect.width - 60f, 22f),
				UILocalization.Get("pact_title"), DSGUIStylePool.Label(16, FontStyle.Bold));
			GUI.color = Color.white;
			GUI.color = new Color(0.9f, 0.3f, 0.3f);
			Rect closeRect = new Rect(_windowRect.xMax - CloseBtnW - 4f, _windowRect.y + 1f, CloseBtnW, CloseBtnH);
			if (GUI.Button(closeRect, "×", DSGUIStylePool.Button(18, FontStyle.Bold)))
			{
				_visible = false;
				MouseOverlayBlocker.ReleaseBlock();
				Event.current.Use();
			}
			GUI.color = Color.white;
			Rect contentRect = new Rect(_windowRect.x, _windowRect.y + TitleBarH, _windowRect.width, _windowRect.height - TitleBarH);
			GUILayout.BeginArea(contentRect);
			using (DSGUISkinInjector.Inject(_fontSize))
			{
				DrawContent();
			}
			GUILayout.EndArea();
			if (current != null && current.type == EventType.MouseDown && current.button == 0
			    && _windowRect.Contains(current.mousePosition) && !closeRect.Contains(current.mousePosition))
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
			DSGUIHelper.Title(UILocalization.Get("pact_title"), _fontSize + 2);
			GUILayout.Space(4f);
			_scrollPosition = GUILayout.BeginScrollView(_scrollPosition,
				new GUILayoutOption[] { GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true) });
			// 前言：序言四幕（起源/混乱/协定/秩序）
			for (int act = 1; act <= 4; act++)
			{
				DrawPactAct(act);
				GUILayout.Space(10f);
			}
			DSGUIHelper.Separator();
			GUILayout.Space(6f);
			// 条款
			DSGUIHelper.ColoredLabel(UILocalization.Get("pact_articles_title"), DSUITheme.AccentGold, _fontSize, FontStyle.Bold);
			GUILayout.Space(6f);
			for (int a = 1; a <= 4; a++)
			{
				DrawArticle(a);
				GUILayout.Space(4f);
			}
			GUILayout.Space(8f);
			DSGUIHelper.ColoredLabel(UILocalization.Get("pact_note"), DSUITheme.SecondaryText, _fontSize - 1, FontStyle.Normal);
			GUILayout.Space(12f);
			GUILayout.EndScrollView();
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
			DSGUIHelper.ColoredLabel(lines[0].Trim(), DSUITheme.AccentGold, _fontSize, FontStyle.Bold);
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

		/// <summary>协定条款一行：编号（金色）+ 正文</summary>
		private void DrawArticle(int articleIndex)
		{
			string text = UILocalization.Get("pact_article_" + articleIndex);
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			bool en = UILocalization.CurrentLanguage == "en";
			string[] cnNums = new string[] { "第一条", "第二条", "第三条", "第四条" };
			string[] enNums = new string[] { "Article I", "Article II", "Article III", "Article IV" };
			string num = (en ? enNums : cnNums)[articleIndex - 1];
			int oldSize = GUI.skin.label.fontSize;
			bool oldRich = GUI.skin.label.richText;
			GUI.skin.label.fontSize = _fontSize;
			GUI.skin.label.richText = true;
			GUILayout.Label("<color=#E8C96A>" + num + "</color>　" + text, Array.Empty<GUILayoutOption>());
			GUI.skin.label.fontSize = oldSize;
			GUI.skin.label.richText = oldRich;
		}
	}
}
