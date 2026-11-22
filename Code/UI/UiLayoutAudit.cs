// ============================================================
// 文件: UiLayoutAudit.cs
// 职责: 字体倍率适配的「运行期检测器」——把"文字塞不进矩形"变成可见日志。
//
// 为什么需要它：
//   UiFontScale 只放大 fontSize，不会自动放大任何 rect。只要某处还用写死的
//   高度/宽度装文字，倍率一调就会截断；这类问题是静默的——不崩、不报错，
//   只有玩家把倍率拉到 2× 才看见。靠人肉 grep 只能查字面量，
//   查不出「r.height 来自某处计算但算错了」这种情况。
//
// 做法：
//   在两个绘制收敛点（DSUIText.Draw / CosmicWidgets.Label）里，对每个
//   「调用点」只测一次（CallerFilePath+Line 去重），超限就 Warning 一条。
//   每个调用点最多一条日志 → 整局开销 = 调用点数量 × 一次 CalcSize，可忽略。
//
// 用法：
//   游戏里把字体倍率调到目标值，走一遍各窗口，日志搜 "[UI-LAYOUT]"。
//   日志里的 文件:行 就是需要把写死尺寸换成 UIScale 的位置。
// ============================================================
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Code.UI
{
    public static class UiLayoutAudit
    {
        /// <summary>总开关（排查时保持 true；每个调用点只报一次，平时留着也无压力）。</summary>
        public static bool Enabled = true;

        /// <summary>累计发现的问题点数（供调试面板显示）。</summary>
        public static int Hits { get; private set; }

        // 按「文件 → 行号」两级查表：file 是 CallerFilePath 的编译期常量（已驻留），
        // 拼 "file:line" 会每帧每个标签分配一个字符串——那违反 PERF.md 的零分配要求。
        private static readonly Dictionary<string, HashSet<int>> _seen =
            new Dictionary<string, HashSet<int>>();

        /// <summary>
        /// 检查一次文字绘制：垂直不足（会截断/压到下一行）或单行横向溢出都算问题。
        /// </summary>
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
            catch (System.Exception)
            {
                // 量算失败（样式/字体未就绪）不影响绘制，也不要刷日志
                if (seenLines != null) seenLines.Add(line);
            }
        }

        /// <summary>清空去重表（切换语言/字体倍率后可重新采样一轮）。</summary>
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
