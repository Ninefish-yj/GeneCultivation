using System.Collections.Generic;
using UnityEngine;

namespace Code.UI
{
	/// <summary>《超能协定》分页排版：以「标题 + 正文」为区块，整块放不下才顺延到下一页。</summary>
	public partial class PactCodexWindow : MonoBehaviour
	{
		private sealed class BookBlock
		{
			public string Title;
			public int TitleFont;
			public bool NoteLines;
			public readonly List<string> Lines = new List<string>();
		}

		private sealed class BookPage
		{
			public readonly List<BookBlock> Blocks = new List<BookBlock>();
			public bool Toc;
			public bool Note;
		}

		private readonly List<BookPage> _pages = new List<BookPage>(32);
		private BookPage _buildPage;   // 分页过程中的当前页（可继续追加区块）
		private float _buildUsed;
		private string[] _tocNames = new string[0];
		private int[] _tocPageNos = new int[0];
		private bool _pagesBuilt;
		private string _pagesLang;
		private int _pagesW, _pagesH, _pagesFont;

		/// <summary>按“标题 + 正文”为区块分页：区块放不下整块顺延；能挤下两三个区块就同页排列</summary>
		private void EnsurePages(float width, float height)
		{
			if (width < 20f || height < 20f) return;
			int wi = (int)width, hi = (int)height;
			string lang = UILocalization.CurrentLanguage;
			if (_pagesBuilt && _pagesLang == lang && _pagesW == wi && _pagesH == hi && _pagesFont == _fontSize) return;

			_pages.Clear();
			_buildPage = null;
			_buildUsed = 0f;
			var tocNames = new List<string>();
			var tocNos = new List<int>();
			_pages.Add(new BookPage { Toc = true });
			_pagesW = wi;
			_pagesH = hi;

			for (int a = 1; a <= 4; a++)
			{
				string raw = UILocalization.Get("pact_act_" + a);
				if (string.IsNullOrEmpty(raw)) continue;
				string[] lines = raw.Split((char)10);
				string title = lines[0].Trim();
				var block = NewBlock(title, _fontSize + 2, true);
				for (int i = 1; i < lines.Length; i++) block.Lines.Add(lines[i]);
				int start = PushBlock(block);
				tocNames.Add(title);
				tocNos.Add(start + 1);
			}

			for (int ch = 1; ch <= 5; ch++)
			{
				string title = UILocalization.Get("pact_chapter_" + ch);
				string clauses = UILocalization.Get("pact_clauses_" + ch);
				if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(clauses)) continue;
				var block = NewBlock(title, _fontSize + 1, false);
				block.Lines.AddRange(clauses.Split((char)10));
				int start = PushBlock(block);
				if (ch == 1 || ch == 3)
				{
					tocNames.Add(title);
					tocNos.Add(start + 1);
				}
			}

			FlushBuildPage();
			_pages.Add(new BookPage { Note = true });
			_tocNames = tocNames.ToArray();
			_tocPageNos = tocNos.ToArray();
			_pagesLang = lang;
			_pagesFont = _fontSize;
			_pagesBuilt = true;

			if (_pageIndex >= _pages.Count) _pageIndex = Mathf.Max(0, _pages.Count - 2);
		}

		private BookBlock NewBlock(string pTitle, int pFont, bool pNoteLines)
		{
			return new BookBlock { Title = pTitle, TitleFont = pFont, NoteLines = pNoteLines };
		}

		/// <summary>把区块放进当前页；放不下则另起一页。返回区块起始页索引（0 基）</summary>
		private int PushBlock(BookBlock pBlock)
		{
			float blockH = BlockHeight(pBlock);
			if (blockH > _pagesH)
			{
				FlushBuildPage();
				int oversizeStart = _pages.Count;
				SplitBlock(pBlock);
				return oversizeStart;
			}

			if (_buildUsed > 0f && _buildUsed + blockH > _pagesH) FlushBuildPage();
			int start = _pages.Count;
			if (_buildPage == null) _buildPage = new BookPage();
			_buildPage.Blocks.Add(pBlock);
			_buildUsed += blockH + 18f;
			return start;
		}

		/// <summary>整块超过一页时才按行切开，续页标题带「（续）」</summary>
		private void SplitBlock(BookBlock pBlock)
		{
			GUIStyle bodyStyle = DSGUIStylePool.Label(_fontSize, pBlock.NoteLines ? FontStyle.Italic : FontStyle.Normal);
			var part = NewBlock(pBlock.Title, pBlock.TitleFont, pBlock.NoteLines);
			float used = TitleBlockHeight(part.Title, part.TitleFont);

			for (int i = 0; i < pBlock.Lines.Count; i++)
			{
				string line = pBlock.Lines[i];
				float h = string.IsNullOrEmpty(line)
					? 8f
					: DSUIText.Height(line, bodyStyle, _pagesW) + 6f;

				if (used + h > _pagesH && part.Lines.Count > 0)
				{
					var page = new BookPage();
					page.Blocks.Add(part);
					_pages.Add(page);
					string nextTitle = Continuation(pBlock.Title);
					part = NewBlock(nextTitle, pBlock.TitleFont, pBlock.NoteLines);
					used = TitleBlockHeight(nextTitle, part.TitleFont);
				}
				part.Lines.Add(line);
				used += h;
			}

			_buildPage = new BookPage();
			_buildPage.Blocks.Add(part);
			_buildUsed = used;
		}

		private void FlushBuildPage()
		{
			if (_buildPage != null && _buildPage.Blocks.Count > 0) _pages.Add(_buildPage);
			_buildPage = null;
			_buildUsed = 0f;
		}

		private float BlockHeight(BookBlock pBlock)
		{
			float h = TitleBlockHeight(pBlock.Title, pBlock.TitleFont);
			GUIStyle st = DSGUIStylePool.Label(_fontSize, pBlock.NoteLines ? FontStyle.Italic : FontStyle.Normal);
			for (int i = 0; i < pBlock.Lines.Count; i++)
			{
				string line = pBlock.Lines[i];
				h += string.IsNullOrEmpty(line) ? 8f : DSUIText.Height(line, st, _pagesW) + 6f;
			}
			return h;
		}

		private float TitleBlockHeight(string pTitle, int pFont)
		{
			if (string.IsNullOrEmpty(pTitle)) return 0f;
			GUIStyle st = DSGUIStylePool.Label(pFont, FontStyle.Bold);
			return DSUIText.Height(pTitle, st, _pagesW) + 40f;
		}

		private static string Continuation(string pTitle)
		{
			if (string.IsNullOrEmpty(pTitle)) return "";
			return pTitle + (UILocalization.CurrentLanguage == "en" ? " (cont.)" : "（续）");
		}
	}
}
