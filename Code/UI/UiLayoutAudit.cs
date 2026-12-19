using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Code.UI
{
    public static class UiLayoutAudit
    {
        public static bool Enabled = true;

        public static int Hits { get; private set; }

        private static readonly Dictionary<string, HashSet<int>> _seen =
            new Dictionary<string, HashSet<int>>();

        public static void Check(Rect r, GUIStyle style, string text,
            [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
        {
            if (!Enabled || style == null || string.IsNullOrEmpty(text)) return;
            if (r.height <= 0f || r.width <= 0f) return;

            if (file == null) file = string.Empty;
            HashSet<int> seenLines;
            if (_seen.TryGetValue(file, out seenLines) && seenLines.Contains(line)) return;

            try
            {
                Vector2 need = style.CalcSize(new GUIContent(text));
                bool tall = need.y > r.height + 1.5f;
                bool wide = !style.wordWrap && need.x > r.width + 1.5f;

                if (seenLines == null)
                {
                    seenLines = new HashSet<int>();
                    _seen[file] = seenLines;
                }
                seenLines.Add(line);
                if (!tall && !wide) return;

                Hits++;
                Code.Core.DSDebug.Warning("[UI-LAYOUT] "
                    + (tall ? "高度不足 " : "") + (wide ? "宽度不足 " : "")
                    + ShortName(file) + ":" + line
                    + "  rect=" + r.width.ToString("F0") + "×" + r.height.ToString("F0")
                    + "  need=" + need.x.ToString("F0") + "×" + need.y.ToString("F0")
                    + "  «" + Clip(text) + "»"
                    + "  → 该处尺寸应走 UIScale.Lh/RowH/Px");
            }
            catch (System.Exception __safeEx)
            { Code.Core.Safe.Report("UiLayoutAudit", __safeEx); if (seenLines != null) seenLines.Add(line); }
        }

        public static void Reset()
        {
            _seen.Clear();
            Hits = 0;
        }

        private static string ShortName(string path)
        {
            if (string.IsNullOrEmpty(path)) return "?";
            int i = path.LastIndexOfAny(new[] { '/', '\\' });
            return i >= 0 && i + 1 < path.Length ? path.Substring(i + 1) : path;
        }

        private static string Clip(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            s = s.Replace("\n", " ");
            return s.Length <= 18 ? s : s.Substring(0, 18) + "…";
        }
    }
}
