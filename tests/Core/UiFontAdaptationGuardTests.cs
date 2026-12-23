#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Xunit;

namespace GeneCultivation.Tests.Core
{
    /// <summary>
    /// 字号适配静态自检（不依赖 Unity，纯源码扫描）。
    ///
    /// 背景：模组 IMGUI 的字号由 <c>GeneCultivationConfig.UiFontScale</c>（1.0~2.0）统一放大，
    /// 但"字变大、框没变大"的老写法会直接表现为文字被裁/被压。靠人肉走查会漏，所以把三条硬规则
    /// 固化成用例，改一次跑一次：
    ///   1. 文本绘制（GUI.Label / DSUIText.Draw）的矩形高度不许是纯字面量——必须由 Lh/RowH/Px/
    ///      AtLeast/FitRow/CalcHeight/DSUIText.Height 之类推算；
    ///   2. GUILayout.Button / GUILayout.Label 的调用里不许用 GUILayout.Height(字面量) 定高；
    ///   3. 不许把原版 GUI.skin.label / GUI.skin.button 当样式参数传给文本绘制（原版 skin 不跟倍率）。
    ///
    /// 确有不含文字的装饰框/1px 分隔线等合理例外时，在该行加注释 <c>// ui-font-ok: 理由</c> 放行，
    /// 这样例外也会在评审里看得见，而不是悄悄漏过。
    /// </summary>
    public class UiFontAdaptationGuardTests
    {
        private const string OptOutMarker = "ui-font-ok";

        private static readonly Regex LiteralNumber =
            new Regex(@"^[0-9]+(\.[0-9]+)?f?$", RegexOptions.Compiled);

        private static readonly Regex RectCall =
            new Regex(@"(GUI\.Label|DSUIText\.Draw)\s*\(\s*new Rect\(", RegexOptions.Compiled);

        private static readonly Regex GuiLayoutTextCall =
            new Regex(@"GUILayout\.(Button|Label)\s*\(", RegexOptions.Compiled);

        private static readonly Regex GuiLayoutLiteralHeight =
            new Regex(@"GUILayout\.(Height|MinHeight)\s*\(\s*[0-9]+(\.[0-9]+)?f?\s*\)", RegexOptions.Compiled);

        private static readonly Regex SkinAsStyleArg =
            new Regex(@"(GUI\.Label|GUILayout\.Button|GUILayout\.Label|DSUIText\.Draw|DSUIText\.Height)\([^;]*GUI\.skin\.(label|button)\b",
                RegexOptions.Compiled);

        [Fact]
        public void NoTextRectUsesLiteralHeight()
        {
            List<string> bad = new List<string>();
            ForEachUiSource((file, text) =>
            {
                foreach (Match m in RectCall.Matches(text))
                {
                    int open = text.IndexOf('(', m.Index + m.Length - 1);
                    List<string> rectArgs = ReadArgs(text, open + 1);
                    if (rectArgs == null || rectArgs.Count < 4) continue;
                    if (!LiteralNumber.IsMatch(rectArgs[3].Trim())) continue;
                    int line = LineOf(text, m.Index);
                    if (IsOptedOut(text, line)) continue;
                    bad.Add(Where(file, line) + "  高度被写死成字面量：" + Short(text, m.Index));
                }
            });
            AssertTrue(bad, "文本矩形高度必须是字面量与字号无关的固定值（放大字号会裁字）");
        }

        [Fact]
        public void NoGuiLayoutTextCallUsesLiteralHeight()
        {
            List<string> bad = new List<string>();
            ForEachUiSource((file, text) =>
            {
                foreach (Match m in GuiLayoutTextCall.Matches(text))
                {
                    int open = text.IndexOf('(', m.Index);
                    List<string> args = ReadArgs(text, open + 1);
                    if (args == null) continue;
                    string call = string.Join(",", args);
                    if (!GuiLayoutLiteralHeight.IsMatch(call)) continue;
                    int line = LineOf(text, m.Index);
                    if (IsOptedOut(text, line)) continue;
                    bad.Add(Where(file, line) + "  GUILayout 文本控件定高写死：" + Short(text, m.Index));
                }
            });
            AssertTrue(bad, "带文字的 GUILayout.Button/Label 不许用 GUILayout.Height(字面量) 定高");
        }

        [Fact]
        public void NoVanillaSkinAsTextStyle()
        {
            List<string> bad = new List<string>();
            ForEachUiSource((file, text) =>
            {
                foreach (Match m in SkinAsStyleArg.Matches(text))
                {
                    int line = LineOf(text, m.Index);
                    if (IsOptedOut(text, line)) continue;
                    bad.Add(Where(file, line) + "  借用原版 skin 当文本样式：" + Short(text, m.Index));
                }
            });
            AssertTrue(bad, "原版 GUI.skin.label/button 不跟 UiFontScale，文本绘制必须用 DSGUIStylePool.Label/Button 或 ScaleFont");
        }

        [Fact]
        public void ScannerFindsUiSources()
        {
            int count = 0;
            ForEachUiSource((file, text) => count++);
            Assert.True(count >= 50, "Code/UI 源文件数量异常（" + count + "），路径解析可能失效");
        }

        #region 基础设施

        private static void ForEachUiSource(Action<string, string> pVisit)
        {
            string root = RepoRoot();
            string uiDir = Path.Combine(root, "Code", "UI");
            foreach (string file in Directory.GetFiles(uiDir, "*.cs", SearchOption.AllDirectories))
                pVisit(file, File.ReadAllText(file, Encoding.UTF8));
        }

        private static string RepoRoot()
        {
            DirectoryInfo dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Code", "UI", "UIScale.cs"))) return dir.FullName;
                dir = dir.Parent;
            }
            throw new DirectoryNotFoundException("找不到仓库根（Code/UI/UIScale.cs）");
        }

        /// <summary>从开括号后的第一个字符起读顶层参数列表；失败返回 null。</summary>
        private static List<string> ReadArgs(string pText, int pStart)
        {
            List<string> args = new List<string>();
            StringBuilder cur = new StringBuilder();
            int depth = 0;
            for (int i = pStart; i < pText.Length; i++)
            {
                char c = pText[i];
                if (c == '(' || c == '[' || c == '{') depth++;
                else if (c == ')' || c == ']' || c == '}')
                {
                    if (depth == 0)
                    {
                        args.Add(cur.ToString());
                        return args;
                    }
                    depth--;
                }
                else if (c == ',' && depth == 0)
                {
                    args.Add(cur.ToString());
                    cur.Length = 0;
                    continue;
                }
                else if (c == '"')
                {
                    // 跳过字符串字面量，避免里面的逗号/括号打乱计数
                    i++;
                    while (i < pText.Length && pText[i] != '"')
                    {
                        if (pText[i] == '\\') i++;
                        i++;
                    }
                }
                cur.Append(c);
            }
            return null;
        }

        private static bool IsOptedOut(string pText, int pLine)
        {
            string[] lines = pText.Replace("\r\n", "\n").Split('\n');
            if (pLine - 1 < 0 || pLine - 1 >= lines.Length) return false;
            if (lines[pLine - 1].IndexOf(OptOutMarker, StringComparison.Ordinal) >= 0) return true;
            // 允许把放行标记写在上一行（多行调用时注释常挂在语句首行）
            return pLine - 2 >= 0 && lines[pLine - 2].IndexOf(OptOutMarker, StringComparison.Ordinal) >= 0;
        }

        private static int LineOf(string pText, int pIndex)
        {
            int line = 1;
            for (int i = 0; i < pIndex && i < pText.Length; i++) if (pText[i] == '\n') line++;
            return line;
        }

        private static string Where(string pFile, int pLine)
        {
            return Path.GetFileName(pFile) + ":" + pLine;
        }

        private static string Short(string pText, int pIndex)
        {
            int end = pText.IndexOf('\n', pIndex);
            if (end < 0) end = pText.Length;
            string s = pText.Substring(pIndex, Math.Min(120, end - pIndex)).Replace("\t", " ").Trim();
            return s.Length >= 120 ? s + "…" : s;
        }

        private static void AssertTrue(List<string> pBad, string pWhat)
        {
            if (pBad.Count == 0) return;
            StringBuilder sb = new StringBuilder();
            sb.Append(pWhat).Append("；命中 ").Append(pBad.Count).Append(" 处：\n");
            for (int i = 0; i < pBad.Count && i < 40; i++) sb.Append("  · ").Append(pBad[i]).Append('\n');
            Assert.Fail(sb.ToString());
        }

        #endregion
    }
}
#endif
